namespace SkyCD.Plugin.FileFormat.Tellico.Exceptions;

public sealed class TellicoSignatureMismatchException()
    : TellicoUnsupportedSchemaException("not a Tellico collection");
