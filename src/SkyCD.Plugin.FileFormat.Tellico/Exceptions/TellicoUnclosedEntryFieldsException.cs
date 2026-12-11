namespace SkyCD.Plugin.FileFormat.Tellico.Exceptions;

public sealed class TellicoUnclosedEntryFieldsException()
    : TellicoMalformedException("entry has unclosed field elements.");
