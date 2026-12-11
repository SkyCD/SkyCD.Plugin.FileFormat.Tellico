namespace SkyCD.Plugin.FileFormat.Tellico.Exceptions;

public sealed class TellicoEntityDeclarationUnsupportedException()
    : TellicoMalformedException("document type entity declarations are not supported.");
