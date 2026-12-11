namespace SkyCD.Plugin.FileFormat.Tellico.Exceptions;

public sealed class TellicoUnsupportedSyntaxVersionException(int version, int minimum)
    : TellicoUnsupportedSchemaException($"syntax version {version} predates the supported element/field layout (minimum {minimum}).");
