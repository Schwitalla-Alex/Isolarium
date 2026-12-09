namespace Isolarium.App.Services;

/// <summary>Dialoge, gekapselt für die ViewModels (in Tests durch eine Attrappe ersetzt).</summary>
public interface IDialogService
{
    /// <summary>Sicherheitsabfrage. True, wenn der Benutzer bestätigt.</summary>
    bool Confirm(string title, string message, string confirmText, bool isDangerous = false);

    /// <summary>Fragt einen Text ab (z. B. Name eines Checkpoints). Null bei Abbruch.</summary>
    string? AskText(string title, string prompt, string defaultValue);

    void ShowError(string title, string message);

    /// <summary>Fehlermeldung mit zwei Antworten (z. B. „Bearbeiten“ / „Schließen“). True bei der ersten.</summary>
    bool ShowErrorWithChoice(string title, string message, string actionText, string closeText);

    void ShowInfo(string title, string message);
}
