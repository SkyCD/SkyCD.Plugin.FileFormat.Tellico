using System;

namespace SkyCD.Plugin.FileFormat.Tellico.Exceptions;

public abstract class TellicoMalformedException(string reason, Exception? innerException = null)
    : InvalidOperationException($"Tellico collection is malformed: {reason}", innerException)
{
}
