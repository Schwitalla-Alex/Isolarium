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
}
