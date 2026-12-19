using Isolarium.Core.Localization;
using Isolarium.Setup.Core.Resources;

namespace Isolarium.Setup.Core;

/// <summary>
/// Rückgabecodes des Setups – gleich für die stille Installation (IT-Abteilungen) und den erhöhten Helfer für alle
/// Benutzer. Wo es passt, dieselben Werte wie Windows Installer (msiexec), damit Verteilwerkzeuge sie kennen.
/// Im Handbuch (Kapitel Installation, Abschnitt für Administratoren) aufgeführt – bei Änderungen dort nachziehen.
/// </summary>
public static class SetupExitCodes
{
    public const int Success = 0;

    /// <summary>Isolarium läuft noch (beim eigenen Konto).</summary>
    public const int AppRunning = 10;

    /// <summary>Isolarium läuft noch bei einem anderen Benutzerkonto.</summary>
    public const int AppRunningOtherUser = 11;

    /// <summary>Keine Installation gefunden (Deinstallation).</summary>
    public const int NotInstalled = 12;

    /// <summary>Kein oder beschädigtes Installationspaket (z. B. das Deinstallationsprogramm statt des Setups).</summary>
    public const int PackageMissing = 13;

    /// <summary>Kein Schreibzugriff auf den Installationsordner.</summary>
    public const int NoWriteAccess = 14;

    /// <summary>Der Installationsordner ist nicht verwendbar (z. B. fremder, nicht leerer Ordner).</summary>
    public const int InvalidFolder = 15;

    /// <summary>Die Setup-Datei hat sich zwischen UAC-Abfrage und Kopie verändert (Prüfsumme weicht ab).</summary>
    public const int SetupFileChanged = 16;
    /// <summary>ERROR_INVALID_PARAMETER: unbekannte oder unzulässige Befehlszeilenoptionen.</summary>
    public const int InvalidArguments = 87;

    /// <summary>ERROR_ELEVATION_REQUIRED: „für alle Benutzer“ ohne Administratorrechte.</summary>
    public const int ElevationRequired = 740;

    /// <summary>ERROR_CANCELLED: Die UAC-Abfrage wurde abgelehnt (nur in der Oberfläche).</summary>
    public const int Cancelled = 1223;

    /// <summary>ERROR_INSTALL_FAILURE: sonstiger Fehler.</summary>
    public const int Failed = 1603;

    /// <summary>ERROR_INSTALL_ALREADY_RUNNING: ein anderes Setup von Isolarium läuft gerade.</summary>
    public const int AnotherSetupRunning = 1618;

    public static int FromError(InstallErrorKind kind) => kind switch
    {
        InstallErrorKind.AppRunning => AppRunning,
        InstallErrorKind.AppRunningOtherUser => AppRunningOtherUser,
        InstallErrorKind.NotInstalled => NotInstalled,
        InstallErrorKind.PackageMissing or InstallErrorKind.PackageCorrupt => PackageMissing,
        InstallErrorKind.NoWriteAccess => NoWriteAccess,
        InstallErrorKind.InvalidFolder => InvalidFolder,
        _ => Failed,
    };

    /// <summary>Verständliche Meldung zu einem Rückgabecode (für die Oberfläche nach dem erhöhten Helfer).</summary>
    public static string Describe(int code) => code switch
    {
        AppRunning => SetupStrings.Install_AppRunning,
        AppRunningOtherUser => SetupStrings.Install_AppRunningOtherUser,
        NotInstalled => SetupStrings.Uninstall_NotFound,
        PackageMissing => SetupStrings.Install_NoPayload,
        NoWriteAccess => SetupStrings.Error_NoWriteAccess,
        InvalidFolder => SetupStrings.Folder_NotEmpty,
        SetupFileChanged => SetupStrings.Error_SetupFileChanged,
        Cancelled => SetupStrings.Error_ElevationCancelled,
        ElevationRequired => SetupStrings.Error_ElevationCancelled,
        AnotherSetupRunning => SetupStrings.Error_AnotherSetupRunning,
        _ => Loc.Format(SetupStrings.Error_HelperFailed, ("code", code)),
    };
}
