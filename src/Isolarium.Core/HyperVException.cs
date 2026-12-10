namespace Isolarium.Core;

/// <summary>
/// Fehler beim Zugriff auf Hyper-V. <see cref="Exception.Message"/> ist immer eine
/// verständliche Meldung in der Oberflächensprache, die direkt angezeigt werden kann.
/// </summary>
public class HyperVException : Exception
{
    public HyperVException(string message) : base(message) { }

    public HyperVException(string message, Exception? innerException) : base(message, innerException) { }

    /// <summary>Originalmeldung von Hyper-V/PowerShell (für Details), falls vorhanden.</summary>
    public string? TechnicalDetails { get; init; }

    /// <summary>
    /// Nummern der Einträge aus den Hyper-V-Ereignisprotokollen, die zu diesem Fehler gehören.
    /// Sprachunabhängig – damit lassen sich Ursachen erkennen, ohne Meldungstexte auszuwerten
    /// (z. B. 18072 = „VM mit diesem Bezeichner ist bereits vorhanden“).
    /// </summary>
    public IReadOnlyList<int> EventIds { get; init; } = [];
}
