namespace SkyCD.Plugin.FileFormat.Tellico.Exceptions;

public sealed class TellicoMismatchedClosingElementException(string expected, string actual)
    : TellicoMalformedException($"mismatched element: expected closing '{expected}', found '{actual}'.");
