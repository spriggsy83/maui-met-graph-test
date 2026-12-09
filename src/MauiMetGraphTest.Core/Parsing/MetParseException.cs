namespace MauiMetGraphTest.Core.Parsing;

/// <summary>Indicates that a .met file is missing required structure or usable daily data.</summary>
public sealed class MetParseException(string message) : Exception(message);
