namespace SkyCD.Plugin.FileFormat.Tellico.Exceptions;

public sealed class TellicoUnpackedArchiveSizeLimitException()
    : TellicoUnsafeArchiveException("archive exceeds the maximum supported unpacked size.");
