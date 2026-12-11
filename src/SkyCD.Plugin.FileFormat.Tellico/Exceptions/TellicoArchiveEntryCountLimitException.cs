namespace SkyCD.Plugin.FileFormat.Tellico.Exceptions;

public sealed class TellicoArchiveEntryCountLimitException(int limit)
    : TellicoUnsafeArchiveException($"archive exceeds the maximum supported entry count of {limit}.");
