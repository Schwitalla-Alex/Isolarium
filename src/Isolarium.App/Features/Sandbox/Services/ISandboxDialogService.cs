namespace Isolarium.App.Features.Sandbox.Services;

/// <summary>Dialoge der Windows Sandbox (in Tests durch eine Attrappe ersetzt).</summary>
public interface ISandboxDialogService
{
    /// <summary>
    /// Zeigt den Profil-Dialog: neu (<paramref name="profileName"/> null) oder zum Bearbeiten.
    /// Gibt den Namen zurück, unter dem gespeichert wurde, sonst null.
    /// </summary>
    string? ShowProfileDialog(string? profileName);

    /// <summary>
    /// „Vorhandenes Profil hinzufügen (.wsb)“: Datei wählen, prüfen und in den Profilordner kopieren.
    /// Gibt den Namen des neuen Profils zurück, sonst null.
    /// </summary>
    string? AddExistingProfile();
}
