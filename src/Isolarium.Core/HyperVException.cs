namespace Isolarium.Core;

/// <summary>
/// Fehler beim Zugriff auf Hyper-V. <see cref="Exception.Message"/> ist immer eine
/// verständliche deutsche Meldung, die direkt angezeigt werden kann.
/// </summary>
public class HyperVException : Exception
{
    public HyperVException(string message) : base(message) { }

    public HyperVException(string message, Exception? innerException) : base(message, innerException) { }

    /// <summary>Originalmeldung von Hyper-V/PowerShell (für Details), falls vorhanden.</summary>
    public string? TechnicalDetails { get; init; }
}
