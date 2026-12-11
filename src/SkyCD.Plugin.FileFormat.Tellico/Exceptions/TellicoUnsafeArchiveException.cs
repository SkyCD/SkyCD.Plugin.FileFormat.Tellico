using System;

namespace SkyCD.Plugin.FileFormat.Tellico.Exceptions;

public abstract class TellicoUnsafeArchiveException(string reason)
    : InvalidOperationException($"Tellico collection archive is unsafe and was not opened: {reason}")
{
}
