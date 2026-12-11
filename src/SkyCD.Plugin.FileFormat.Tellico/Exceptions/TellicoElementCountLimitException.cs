namespace SkyCD.Plugin.FileFormat.Tellico.Exceptions;

public sealed class TellicoElementCountLimitException()
    : TellicoMalformedException("collection exceeds the maximum supported element count.");
