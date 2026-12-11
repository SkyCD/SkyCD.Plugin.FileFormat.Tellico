namespace SkyCD.Plugin.FileFormat.Tellico.Exceptions;

public sealed class TellicoArchiveEntrySizeLimitException()
    : TellicoUnsafeArchiveException("archive entry exceeds the maximum supported size.");
