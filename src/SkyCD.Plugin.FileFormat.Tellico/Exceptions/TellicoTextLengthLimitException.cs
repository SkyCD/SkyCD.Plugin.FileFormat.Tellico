namespace SkyCD.Plugin.FileFormat.Tellico.Exceptions;

public sealed class TellicoTextLengthLimitException(string what)
    : TellicoMalformedException($"{what} text exceeds the maximum supported length.");
