namespace SkyCD.Plugin.FileFormat.Tellico.Exceptions;

public sealed class TellicoUnexpectedDocumentRootException(string expected, string actual)
    : TellicoUnsupportedSchemaException($"expected {expected} root, found '{actual}'.");
