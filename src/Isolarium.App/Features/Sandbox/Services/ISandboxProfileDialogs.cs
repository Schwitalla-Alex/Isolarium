using Isolarium.Sandbox;

namespace Isolarium.App.Features.Sandbox.Services;

/// <summary>Kleine Dialoge des Sandbox-Profil-Dialogs (in Tests durch eine Attrappe ersetzt).</summary>
public interface ISandboxProfileDialogs
{
    /// <summary>Ordner wählen; null bei Abbruch.</summary>
    string? PickFolder(string? initialFolder);

    /// <summary>Laufwerk aus der Liste wählen; null bei Abbruch.</summary>
    DriveEntry? PickDrive(IReadOnlyList<DriveEntry> drives);


    bool Confirm(string title, string message, string confirmText, bool isDangerous = false);

    void ShowError(string title, string message);
}
