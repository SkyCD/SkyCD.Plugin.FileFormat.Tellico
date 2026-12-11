namespace SkyCD.Plugin.FileFormat.Tellico.Exceptions;

public sealed class TellicoMissingCollectionElementsException()
    : TellicoUnsupportedSchemaException("document contains no collection elements.");
