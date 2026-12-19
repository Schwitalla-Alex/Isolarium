namespace Isolarium.Setup.Core;

/// <summary>Was das Setup beim Start tun soll (über Befehlszeilenargumente gewählt).</summary>
public enum SetupMode
{
    Install,
    Uninstall,
}

/// <summary>Für wen installiert wird.</summary>
public enum InstallScope
{
    /// <summary>Nur für das eigene Konto: %LOCALAPPDATA%\Programs\Isolarium, Eintrag unter HKCU, ohne Administratorrechte.</summary>
    CurrentUser,

    /// <summary>Für alle Benutzer: fest %ProgramFiles%\Isolarium, Eintrag unter HKLM, nur mit Administratorrechten.</summary>
    AllUsers,
}

/// <summary>Entscheidungen für eine Installation oder ein Update.</summary>
public sealed class InstallOptions
{
    public required string InstallDirectory { get; init; }
    public bool CreateDesktopShortcut { get; init; } = true;
    public bool CreateMenuShortcut { get; init; } = true;

    /// <summary>
    /// Im Setup gewählte Sprache, wenn sie von der Windows-Sprache abweicht (sonst null). Wird nur bei einer
    /// Neuinstallation für das eigene Konto und nur dann in die Einstellungen der App geschrieben, wenn es noch keine gibt.
    /// </summary>
    public string? AppLanguage { get; init; }

    /// <summary>Dateiname der Verknüpfungen ohne „.lnk“ (null = „Isolarium“).</summary>
    public string? ShortcutName { get; init; }
}

/// <summary>Entscheidungen für die Deinstallation.</summary>
public sealed class UninstallOptions
{
    public required string InstallDirectory { get; init; }

    /// <summary>Sandbox-Profile, Abbild-Liste und Einstellungen mitlöschen. Standard: nein.</summary>
    public bool DeleteUserData { get; init; }
}

/// <summary>Ergebnis der Deinstallation (für die Abschlussseite).</summary>
public sealed class UninstallResult
{
    public bool UserDataDeleted { get; init; }

    /// <summary>Virtuelle Festplatten und VM-Dateien im Datenordner, die bewusst liegen geblieben sind.</summary>
    public IReadOnlyList<string> KeptDiskFiles { get; init; } = [];
}

/// <summary>Fortschritt eines Schritts (0–100 %).</summary>
public sealed record InstallProgress(int Percent, string Message);

/// <summary>Eingaben für das Anlegen der Verknüpfungen.</summary>
public sealed class ShortcutRequest
{
    public required string InstallDirectory { get; init; }
    public required string AppExecutablePath { get; init; }
    public bool CreateDesktopShortcut { get; init; }
    public bool CreateMenuShortcut { get; init; }

    /// <summary>Dateiname ohne „.lnk“ (null = „Isolarium“).</summary>
    public string? Name { get; init; }
}

/// <summary>Eine gefundene Installation (für Update und Deinstallation).</summary>
public sealed record ExistingInstallation(string InstallDirectory, InstallManifest Manifest);

/// <summary>
/// Inhalt von install.json im Installationsordner. Die Deinstallation entfernt ausschließlich die hier aufgeführten
/// Dateien und Verknüpfungen – fremde Dateien im Ordner bleiben unangetastet.
/// </summary>
public sealed class InstallManifest
{
    public string Version { get; set; } = string.Empty;
    public string InstallDirectory { get; set; } = string.Empty;
    public DateTime InstalledAtUtc { get; set; }

    /// <summary>Installierte Dateien relativ zum Installationsordner, mit "/" getrennt.</summary>
    public List<string> Files { get; set; } = [];

    /// <summary>Angelegte Verknüpfungen (absolute Pfade, auch außerhalb des Installationsordners).</summary>
    public List<string> Shortcuts { get; set; } = [];
}

/// <summary>Art eines Fehlers – für Rückgabecodes (Helfer, stille Installation) und die passende Meldung.</summary>
public enum InstallErrorKind
{
    Other,
    AppRunning,
    AppRunningOtherUser,
    NotInstalled,
    PackageMissing,
    PackageCorrupt,
    NoWriteAccess,
    InvalidFolder,
}

/// <summary>Fehler mit einer Meldung, die direkt in der Oberfläche angezeigt werden kann.</summary>
public sealed class InstallException(string message, Exception? inner = null, InstallErrorKind kind = InstallErrorKind.Other)
    : Exception(message, inner)
{
    public InstallException(string message, InstallErrorKind kind) : this(message, null, kind) { }

    public InstallErrorKind Kind { get; } = kind;
}
