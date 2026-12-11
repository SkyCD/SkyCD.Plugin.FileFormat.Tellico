namespace SkyCD.Plugin.FileFormat.Tellico.Exceptions;

public sealed class TellicoNonSeekableArchiveException()
    : TellicoMalformedException("collection archive stream must be seekable.");
