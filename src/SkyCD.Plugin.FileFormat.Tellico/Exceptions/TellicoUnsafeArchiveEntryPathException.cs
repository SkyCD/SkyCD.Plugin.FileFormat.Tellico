namespace SkyCD.Plugin.FileFormat.Tellico.Exceptions;

public sealed class TellicoUnsafeArchiveEntryPathException(string entryPath)
    : TellicoUnsafeArchiveException($"archive entry has an unsafe path: '{entryPath}'.");
