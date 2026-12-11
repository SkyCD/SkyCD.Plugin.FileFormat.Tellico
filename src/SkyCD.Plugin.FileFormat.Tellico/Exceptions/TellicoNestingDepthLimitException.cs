namespace SkyCD.Plugin.FileFormat.Tellico.Exceptions;

public sealed class TellicoNestingDepthLimitException(int limit)
    : TellicoMalformedException($"collection nesting exceeds the maximum supported depth of {limit}.");
