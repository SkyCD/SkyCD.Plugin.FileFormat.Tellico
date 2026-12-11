namespace SkyCD.Plugin.FileFormat.Tellico.Exceptions;

public sealed class TellicoNestedFieldDefinitionException()
    : TellicoMalformedException("Nested field definitions are not supported.");
