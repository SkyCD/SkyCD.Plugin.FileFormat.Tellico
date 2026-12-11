using System;

namespace SkyCD.Plugin.FileFormat.Tellico.Exceptions;

public sealed class TellicoXmlReadException(Exception innerException)
    : TellicoMalformedException("the collection XML could not be read.", innerException);
