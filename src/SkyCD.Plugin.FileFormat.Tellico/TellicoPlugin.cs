using SkyCD.SDK.Localization;
using SkyCD.SDK.Database.Catalog;
using SkyCD.SDK.Database.Catalog.Items;

using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.FileFormats;
using SkyCD.SDK.FileFormats.Detection;
using SkyCD.SDK.FileFormats.Reading;
using SkyCD.Plugin.FileFormat.Tellico.Import;
using SkyCD.Plugin.FileFormat.Tellico.Parsing;

namespace SkyCD.Plugin.FileFormat.Tellico;

/// <summary>
/// File format capability plugin for importing Tellico collections:
/// native <c>.tc</c> archives and plain Tellico XML exports (read-only).
/// Collection items retain their source entry classification as a catalog property.
/// </summary>
public sealed class TellicoPlugin : IFileReaderCapability, IContentAwareFileFormatCapability
{
    public TellicoPlugin(ITranslationService registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.RegisterCatalog(new EmbeddedTranslationCatalog(typeof(TellicoPlugin).Assembly,
            "SkyCD.Plugin.FileFormat.Tellico.Translations."));
    }

    public FileFormatDescriptor SupportedFormat =>
        new(
            FormatId: "tellico",
            DisplayName: "Tellico Collection (*.tc)",
            Extensions: [".tc", ".xml"],
            MimeTypes: ["text/xml", "application/xml", "application/x-tellico", "application/zip"],
            CanRead: true,
            CanWrite: false);

    /// <summary>
    /// Inspects the stream content to verify if it represents a Tellico collection.
    /// Preserves the stream position.
    /// </summary>
    public bool CanHandleContent(Stream stream, string? fileName = null)
    {
        if (!stream.CanRead)
        {
            return false;
        }

        var initialPosition = stream.CanSeek ? stream.Position : -1;
        try
        {
            return TellicoRecognizer.IsTellico(stream, fileName);
        }
        catch
        {
            return false;
        }
        finally
        {
            if (initialPosition >= 0 && stream.CanSeek)
            {
                stream.Position = initialPosition;
            }
        }
    }

    public async Task ReadAsync(string sourcePath, ICatalog catalog, CancellationToken cancellationToken = default)
    {
        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal);
        await catalog.Items.ReplaceAsync(ReadRecordsAsync(sourcePath, metadata, cancellationToken), cancellationToken);
        foreach (var (name, value) in metadata)
        {
            catalog.Properties[name] = value;
        }
    }

    private static async IAsyncEnumerable<CatalogItem> ReadRecordsAsync(
        string sourcePath, Dictionary<string, object?> metadata, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await using var stream = File.OpenRead(sourcePath);
        if (!TellicoRecognizer.IsTellico(stream, Path.GetFileName(sourcePath)))
            throw new Exceptions.TellicoSignatureMismatchException();

        stream.Position = 0;
        var parsed = await Task.Run(() => TellicoParser.Parse(stream, cancellationToken), cancellationToken);
        var document = TellicoHierarchyBuilder.Compose(parsed);
        metadata["importSummary"] = document.Summary;
        metadata["tellico.collections"] = document.CollectionsMetadata;
        foreach (var row in document.Rows)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var properties = new Dictionary<string, object?>(
                (IReadOnlyDictionary<string, object?>)row["properties"]!, StringComparer.OrdinalIgnoreCase)
            {
                ["Tellico.RecordKind"] = "entry"
            };

            yield return new CatalogItem((string)row["nodeId"]!, (string)row["name"]!, CatalogItemKind.File)
            {
                ParentId = (string?)row["parentId"],
                Size = (long)row["sizeBytes"]!,
                ChildrenCount = (long?)row.GetValueOrDefault("childrenCount") ?? 0,
                Properties = new SkyCD.SDK.Database.Catalog.Properties.PropertiesCollection(properties)
            };
        }
    }
}
