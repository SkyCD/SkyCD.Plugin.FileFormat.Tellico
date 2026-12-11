namespace SkyCD.Plugin.FileFormat.Tellico.Exceptions;

public sealed class TellicoEntryCountLimitException(long limit)
    : TellicoMalformedException($"collection exceeds the maximum supported entry count of {limit}.");
