namespace Isolarium.App.Shell;

/// <summary>
/// Ein Bereich der Anwendung (z. B. "Hyper-V", später "Windows Sandbox").
/// Die Ansicht wird über ein DataTemplate zum Typ des Bereichs gefunden.
/// </summary>
public interface IFeatureArea
{
    /// <summary>Anzeigename in der Navigation.</summary>
    string Title { get; }

    /// <summary>Symbol aus "Segoe Fluent Icons".</summary>
    string IconGlyph { get; }

    /// <summary>Reihenfolge in der Navigation.</summary>
    int Order { get; }

    /// <summary>Wird aufgerufen, wenn der Bereich sichtbar wird.</summary>
    Task ActivateAsync();

    /// <summary>Wird aufgerufen, wenn ein anderer Bereich gewählt wird.</summary>
    void Deactivate();

    /// <summary>Nach einem Sprachwechsel: Texte, die der Bereich gespeichert hat, in der neuen Sprache neu bilden.</summary>
    void RefreshTexts() { }
}
