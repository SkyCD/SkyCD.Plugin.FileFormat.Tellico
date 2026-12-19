using SkyCD.Testing;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Models;
using SkyCD.Plugin.FileFormat.Tellico.Exceptions;
using SkyCD.TestSupport;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.FileFormats;
using Xunit;
using SkyCD.Plugin.FileFormat.Tellico.Models;

namespace SkyCD.Plugin.FileFormat.Tellico.Tests;

public sealed class TellicoDetectionTests
{
    private readonly TellicoPlugin plugin = new(new RecordingTranslationService());

    private async Task<(IReadOnlyList<CatalogItem> Rows, TellicoImportSummary Summary)> ReadBytesAsync(byte[] bytes, string fileName)
    {
        using var workspace = new TestWorkspace();
        var path = workspace.GetPath(fileName);
        await File.WriteAllBytesAsync(path, bytes);
        using var result = new InMemoryCatalogRepository();
        await plugin.ReadAsync(path, result);
        var rows = await result.Items.GetAll().ToListAsync();
        return (rows, Assert.IsType<TellicoImportSummary>(result.Properties["importSummary"]));
    }

    [Fact]
    public void SupportedFormat_HasExpectedMetadata()
    {
        var format = plugin.SupportedFormat;

        Assert.Equal("tellico", format.FormatId);
        Assert.Equal("Tellico Collection (*.tc)", format.DisplayName);
        Assert.Contains(".tc", format.Extensions);
        Assert.Contains(".xml", format.Extensions);
        Assert.True(format.CanRead);
        Assert.False(format.CanWrite);
    }

    [Fact]
    public void CanHandleContent_ReturnsTrueForArchive()
    {
        using var stream = new MemoryStream(TellicoFixtureBuilder.BooksArchive());

        Assert.True(plugin.CanHandleContent(stream, "books.tc"));
        Assert.Equal(0, stream.Position);
    }

    [Fact]
    public void CanHandleContent_ReturnsTrueForXmlExport()
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(TellicoFixtureBuilder.BooksXml()));

        Assert.True(plugin.CanHandleContent(stream, "books.xml"));
        Assert.Equal(0, stream.Position);
    }

    [Fact]
    public void CanHandleContent_ReturnsFalseForOtherZip()
    {
        using var output = new MemoryStream();
        using (var archive = new System.IO.Compression.ZipArchive(output, System.IO.Compression.ZipArchiveMode.Create, leaveOpen: true))
        {
            var entry = archive.CreateEntry("readme.txt");
            using var writer = new StreamWriter(entry.Open());
            writer.Write("hello");
        }

        using var stream = new MemoryStream(output.ToArray());
        Assert.False(plugin.CanHandleContent(stream, "other.zip"));
    }

    [Fact]
    public void CanHandleContent_ReturnsFalseForOtherXml()
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(
            "<collection><item id=\"1\" name=\"x\" /></collection>"));

        Assert.False(plugin.CanHandleContent(stream, "other.xml"));
    }

    [Fact]
    public void CanHandleContent_ReturnsFalseForNonXml()
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes("definitely not a collection"));

        Assert.False(plugin.CanHandleContent(stream, "notes.tc"));
    }

    [Fact]
    public async Task ReadAsync_ArchivePreservesEntriesAndTheirMetadata()
    {
        var (rows, summary) = await ReadBytesAsync(TellicoFixtureBuilder.BooksArchive(), "books.tc");

        Assert.Equal(2, rows.Count);
        var entries = rows.ToArray();
        Assert.All(entries, row => Assert.Null(row.ParentId));
        Assert.All(entries, row => Assert.Equal("entry", row.Properties["Tellico.RecordKind"]));

        var dune = Assert.Single(entries, row => row.Name == "Dune");
        Assert.Equal(1965L, dune.Properties["Pub_year"]);
        Assert.Equal("Alice", dune.Properties["Borrower"]);
        Assert.Equal("cover1", dune.Properties["Cover"]);
        Assert.Equal("JPEG", dune.Properties["CoverFormat"]);
        var neuromancer = Assert.Single(entries, row => row.Name == "Neuromancer");
        Assert.Equal("kept verbatim", neuromancer.Properties["Tellico.unknown_field"]);

        Assert.Equal(1, summary.Collections);
        Assert.Equal(2, summary.Entries);
        Assert.Equal("11", summary.SyntaxVersion);
    }

    [Fact]
    public async Task ReadAsync_MusicXmlBuildsEntries()
    {
        var (rows, _) = await ReadBytesAsync(Encoding.UTF8.GetBytes(TellicoFixtureBuilder.MusicXml()), "music.xml");

        Assert.Equal(2, rows.Count);
        Assert.All(rows, row => Assert.Null(row.ParentId));
        Assert.Contains(rows, row => row.Name == "Blue");
    }

    [Fact]
    public async Task ReadAsync_MultipleCollectionsKeepEntryAssociationsWithoutWrappers()
    {
        const string xml = """
            <tellico syntaxVersion="11" xmlns="http://periapsis.org/tellico/">
              <collection title="Same" type="2">
                <fields><field name="title" title="Title" type="1"/></fields>
                <entry id="1"><title>First</title></entry>
              </collection>
              <collection title="Same" type="2">
                <fields><field name="title" title="Title" type="1"/></fields>
                <entry id="1"><title>Second</title></entry>
              </collection>
            </tellico>
            """;
        using var workspace = new TestWorkspace();
        var path = workspace.GetPath("multiple.xml");
        await File.WriteAllTextAsync(path, xml);
        using var result = new InMemoryCatalogRepository();
        await plugin.ReadAsync(path, result);
        var entries = await result.Items.GetAll().ToListAsync();
        var collections = Assert.IsAssignableFrom<IReadOnlyList<Dictionary<string, object?>>>(result.Properties["tellico.collections"]);

        Assert.Equal(2, entries.Count);
        Assert.All(entries, entry => Assert.Null(entry.ParentId));
        Assert.Equal(2, collections.Count);
        Assert.Equal([entries[0].Id], Assert.IsType<List<string>>(collections[0]["entryIds"]));
        Assert.Equal([entries[1].Id], Assert.IsType<List<string>>(collections[1]["entryIds"]));
        Assert.NotEqual(entries[0].Id, entries[1].Id);
    }

    [Fact]
    public Task ReadAsync_WrongRootPreservesTheSignatureError() =>
        Assert.ThrowsAsync<TellicoSignatureMismatchException>(() =>
            ReadBytesAsync(Encoding.UTF8.GetBytes("<catalog/>"), "wrong.xml"));
}
