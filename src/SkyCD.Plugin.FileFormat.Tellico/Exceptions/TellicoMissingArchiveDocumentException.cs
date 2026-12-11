namespace SkyCD.Plugin.FileFormat.Tellico.Exceptions;

public sealed class TellicoMissingArchiveDocumentException(string entryName)
    : TellicoUnsupportedSchemaException($"archive has no '{entryName}' document entry.");
