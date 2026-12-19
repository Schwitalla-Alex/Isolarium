namespace Isolarium.Setup.Core;

/// <summary>Pfade und Dateinamen einer Installationsart.</summary>
public interface IPathProvider
{
    /// <summary>Für wen diese Pfade gelten.</summary>
    InstallScope Scope { get; }

    /// <summary>
    /// Installationsordner: für das eigene Konto der Vorschlag %LOCALAPPDATA%\Programs\Isolarium, für alle Benutzer
    /// fest <see cref="AllUsersInstallDirectory"/>.
    /// </summary>
    string DefaultInstallDirectory { get; }

    /// <summary>Fester Ordner der Installation für alle Benutzer: %ProgramFiles%\Isolarium.</summary>
    string AllUsersInstallDirectory { get; }

    /// <summary>Datenordner der App (%LOCALAPPDATA%\Isolarium) – bei Installation und Update tabu.</summary>
    string UserDataDirectory { get; }

    /// <summary>Programm im Installationsordner (Isolarium.exe).</summary>
    string AppExecutableName { get; }

    /// <summary>Deinstallationsprogramm im Installationsordner (Isolarium.Setup.exe, kommt mit dem Paket).</summary>
    string UninstallerExecutableName { get; }
}

/// <summary>Das eingebettete Installationspaket (ZIP mit den Programmdateien).</summary>
public interface IPayloadProvider
{
    bool IsAvailable { get; }
    string Version { get; }
    Stream OpenPayload();
}

/// <summary>Verknüpfungen im Startmenü und auf dem Desktop.</summary>
public interface IShortcutService
{
    /// <summary>Legt die gewünschten Verknüpfungen an und liefert ihre Pfade (für das Manifest).</summary>
    IReadOnlyList<string> CreateShortcuts(ShortcutRequest request);

    void RemoveShortcuts(IEnumerable<string> shortcutPaths);
}

/// <summary>Eintrag unter „Apps“ (Registry-Schlüssel Uninstall unter HKCU bzw. HKLM).</summary>
public interface IUninstallEntry
{
    string? ReadInstallLocation();
    void Write(InstallManifest manifest, long sizeBytes, string uninstallerPath, string iconPath);
    void Remove();
}

/// <summary>Läuft Isolarium noch – und bei wem?</summary>
public enum RunningState
{
    NotRunning,

    /// <summary>Ein Prozess des eigenen Kontos läuft aus dem Ordner.</summary>
    CurrentUser,

    /// <summary>Ein Prozess eines anderen Kontos läuft aus dem Ordner.</summary>
    OtherUser,

    /// <summary>
    /// Ein Prozess mit passendem Namen, dessen Pfad sich nicht lesen ließ (ohne Administratorrechte typisch für Prozesse
    /// anderer Benutzer).
    /// </summary>
    Unknown,
}

/// <summary>Prozesse prüfen und starten.</summary>
public interface IProcessService
{
    /// <summary>Läuft eines der Programme aus diesem Ordner (außer dem eigenen Prozess)?</summary>
    RunningState FindRunning(string installDirectory, IEnumerable<string> executableNames);

    void Start(string executablePath, string workingDirectory);

    /// <summary>Pfad des eigenen Programms (null in Tests).</summary>
    string? CurrentExecutablePath { get; }
}

/// <summary>Löscht Dateien, die erst nach dem Ende des eigenen Prozesses frei werden.</summary>
public interface IDeferredDeleter
{
    void ScheduleAfterExit(IReadOnlyList<string> files, string directory);
}

/// <summary>Startet den Helfer für die Gruppe „Hyper-V-Administratoren“ mit Administratorrechten (UAC).</summary>
public interface IElevationService
{
    GroupJoinOutcome JoinHyperVAdministrators(string userSid);
}

/// <summary>Ergebnis der Aufnahme in die Gruppe „Hyper-V-Administratoren“.</summary>
public enum GroupJoinOutcome
{
    NotRequested,
    Joined,
    Cancelled,
    Failed,
}

/// <summary>
/// Installation für alle Benutzer aus Sicht der Oberfläche (ohne Administratorrechte): Lesen geht direkt, Installieren
/// und Entfernen erledigt eine erhöhte Instanz des Setups mit festen Aktionen (<see cref="AllUsersHelper"/>).
/// </summary>
public interface IAllUsersSetup
{
    /// <summary>Fester Ordner: %ProgramFiles%\Isolarium.</summary>
    string InstallDirectory { get; }

    ExistingInstallation? FindExisting();

    /// <summary>Installiert oder aktualisiert (UAC-Abfrage). Rückgabe: Rückgabecode (<see cref="SetupExitCodes"/>).</summary>
    int Install(bool menuShortcut, bool desktopShortcut);

    /// <summary>Entfernt die Installation für alle Benutzer (UAC-Abfrage). Rückgabe: Rückgabecode.</summary>
    int Uninstall();
}

/// <summary>Ordnerauswahl (wird im WPF-Fenster umgesetzt).</summary>
public interface IFolderPicker
{
    string? PickFolder(string? initialDirectory);
}

/// <summary>Öffnet den Lizenztext (wird im WPF-Fenster umgesetzt).</summary>
public interface ILicenseViewer
{
    void Show();
}
