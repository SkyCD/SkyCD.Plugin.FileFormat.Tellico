namespace SkyCD.Plugin.FileFormat.Tellico.Exceptions;

public sealed class TellicoMissingCollectionRootException()
    : TellicoMalformedException("XML document has no collection root element.");
