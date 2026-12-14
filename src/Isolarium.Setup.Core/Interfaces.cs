namespace Isolarium.Setup.Core;

/// <summary>Pfade und Dateinamen der Installation.</summary>
public interface IPathProvider
{
    /// <summary>Vorschlag für den Installationsordner: %LOCALAPPDATA%\Programs\Isolarium.</summary>
    string DefaultInstallDirectory { get; }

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

/// <summary>Eintrag unter „Apps“ (Registry-Schlüssel Uninstall unter HKCU).</summary>
public interface IUninstallEntry
{
    string? ReadInstallLocation();
    void Write(InstallManifest manifest, long sizeBytes, string uninstallerPath, string iconPath);
    void Remove();
}

/// <summary>Prozesse prüfen und starten.</summary>
public interface IProcessService
{
    /// <summary>Läuft eines der Programme aus diesem Ordner (außer dem eigenen Prozess)?</summary>
    bool IsRunningFrom(string installDirectory, IEnumerable<string> executableNames);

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
