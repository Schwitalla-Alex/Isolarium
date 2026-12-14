using Isolarium.Core.Models;

namespace Isolarium.Core.Services;

/// <summary>Prüft die Rechte des Prozesses und kann die Anwendung mit Administratorrechten neu starten.</summary>
public interface IPrivilegeService
{
    PrivilegeStatus GetStatus();

    /// <summary>
    /// Startet die Anwendung mit Administratorrechten neu (UAC-Abfrage).
    /// Gibt false zurück, wenn der Benutzer die Abfrage abbricht.
    /// </summary>
    bool TryRestartElevated();

    /// <summary>
    /// True, wenn Programme ohne Administratorrechte den Programmordner von Isolarium ändern können (z. B. bei der
    /// Installation für das eigene Benutzerkonto). Ein Neustart als Administrator führte dann Dateien aus diesem Ordner
    /// mit vollen Rechten aus – die Gruppe „Hyper-V-Administratoren“ ist dann die bessere Wahl.
    /// </summary>
    bool IsProgramFolderWritableByUser();
}
