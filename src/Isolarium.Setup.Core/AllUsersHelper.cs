using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;

namespace Isolarium.Setup.Core;

/// <summary>Auftrag an den erhöhten Helfer: installieren (mit Verknüpfungswünschen) oder entfernen.</summary>
public sealed record AllUsersRequest(bool Install, bool MenuShortcut = false, bool DesktopShortcut = false);

/// <summary>
/// Erhöhte Instanz des Setups für die Installation für alle Benutzer (wie der Helfer für die Gruppe
/// „Hyper-V-Administratoren“). Sicherheitsregeln:
/// - Über die Befehlszeile kommen nur feste Aktionen: <c>--alle-benutzer installieren [--startmenue] [--desktop]</c>
///   oder <c>--alle-benutzer entfernen</c> – keine Pfade, keine Sprache, nichts sonst. Alles andere wird abgelehnt.
/// - Der Ordner ist fest (%ProgramFiles%\Isolarium), Verknüpfungen nur in den Ordnern für alle Benutzer, der Eintrag
///   unter HKLM.
/// - Das Paket entpackt der Helfer selbst aus seiner eigenen Exe (eingebettete Ressource); nichts wird aus Ordnern
///   kopiert, in die der Benutzer schreiben kann (%TEMP% usw.).
/// - Alles, was zum angemeldeten Benutzer gehört (Spracheinstellung, Datenordner, Gruppe), bleibt in der Instanz ohne
///   Administratorrechte – bestätigt ein anderes Konto die UAC-Abfrage, läuft der Helfer unter diesem Konto.
/// - Ergebnis nur als Rückgabecode (<see cref="SetupExitCodes"/>).
/// </summary>
public static class AllUsersHelper
{
    public const string HelperSwitch = "--alle-benutzer";
    public const string InstallAction = "installieren";
    public const string UninstallAction = "entfernen";
    public const string MenuFlag = "--startmenue";
    public const string DesktopFlag = "--desktop";

    /// <summary>Liest den Auftrag aus den Argumenten; null bei allem, was nicht genau dem festen Aufbau entspricht.</summary>
    public static AllUsersRequest? Parse(IReadOnlyList<string> args)
    {
        if (args.Count < 2 || !string.Equals(args[0], HelperSwitch, StringComparison.Ordinal))
            return null;

        if (string.Equals(args[1], UninstallAction, StringComparison.Ordinal))
            return args.Count == 2 ? new AllUsersRequest(Install: false) : null;

        if (!string.Equals(args[1], InstallAction, StringComparison.Ordinal))
            return null;

        bool menu = false, desktop = false;
        foreach (var flag in args.Skip(2))
        {
            if (string.Equals(flag, MenuFlag, StringComparison.Ordinal) && !menu)
                menu = true;
            else if (string.Equals(flag, DesktopFlag, StringComparison.Ordinal) && !desktop)
                desktop = true;
            else
                return null;   // unbekannt oder doppelt
        }
        return new AllUsersRequest(Install: true, menu, desktop);
    }

    /// <summary>Befehlszeile für den Helfer (nur feste Wörter – Anführungszeichen sind nicht nötig).</summary>
    public static string BuildArguments(AllUsersRequest request)
    {
        if (!request.Install)
            return HelperSwitch + " " + UninstallAction;
        var parts = new List<string> { HelperSwitch, InstallAction };
        if (request.MenuShortcut) parts.Add(MenuFlag);
        if (request.DesktopShortcut) parts.Add(DesktopFlag);
        return string.Join(' ', parts);
    }

    /// <summary>
    /// Dienste für alle Benutzer. Das Paket kommt aus der übergebenen Assembly (der eigenen Exe), nie aus einer Datei.
    /// </summary>
    public static InstallService CreateService(Assembly payloadAssembly, IDeferredDeleter? deleter = null)
    {
        var paths = new WindowsPathProvider(InstallScope.AllUsers);
        return new InstallService(paths, new EmbeddedPayloadProvider(payloadAssembly), WindowsShortcutService.ForAllUsers(),
            new ProcessService(), new RegistryUninstallEntry(RegistryUninstallEntry.DefaultKeyPath, InstallScope.AllUsers),
            deleter ?? new ElevatedDeferredDeleter());
    }

    /// <summary>Einstieg des Helfers. Rückgabe: Rückgabecode.</summary>
    public static int Run(IReadOnlyList<string> args, Assembly payloadAssembly)
    {
        if (Parse(args) is not { } request)
            return SetupExitCodes.InvalidArguments;
        if (!ProcessElevation.IsElevated())
            return SetupExitCodes.ElevationRequired;

        return Execute(CreateService(payloadAssembly), request);
    }

    /// <summary>Führt den Auftrag mit Administratorrechten aus (auch für die stille Installation).</summary>
    public static int Execute(InstallService service, AllUsersRequest request)
    {
        try
        {
            if (request.Install)
            {
                service.Install(new InstallOptions
                {
                    InstallDirectory = service.DefaultInstallDirectory,
                    CreateMenuShortcut = request.MenuShortcut,
                    CreateDesktopShortcut = request.DesktopShortcut,
                }, null, CancellationToken.None);
            }
            else
            {
                service.Uninstall(new UninstallOptions { InstallDirectory = service.DefaultInstallDirectory }, null, CancellationToken.None);
            }
            return SetupExitCodes.Success;
        }
        catch (InstallException ex)
        {
            return SetupExitCodes.FromError(ex.Kind);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or Win32Exception)
        {
            return SetupExitCodes.Failed;
        }
    }
}

/// <summary>
/// Installation für alle Benutzer aus der Oberfläche ohne Administratorrechte: Lesen direkt, Installieren und Entfernen
/// über die erhöhte Instanz des eigenen Programms (UAC-Abfrage).
/// </summary>
public sealed class ElevatedAllUsersSetup(InstallService readOnlyService, string? executablePath = null) : IAllUsersSetup
{
    private const int ErrorCancelled = 1223;

    public string InstallDirectory => WindowsPathProvider.ProgramFilesDirectory;

    public ExistingInstallation? FindExisting() => readOnlyService.FindExistingInstallation();

    public int Install(bool menuShortcut, bool desktopShortcut) =>
        RunElevated(new AllUsersRequest(Install: true, menuShortcut, desktopShortcut));

    public int Uninstall() => RunElevated(new AllUsersRequest(Install: false));

    private int RunElevated(AllUsersRequest request)
    {
        var exe = executablePath ?? Environment.ProcessPath;
        if (exe == null)
            return SetupExitCodes.Failed;
        try
        {
            using var process = Process.Start(new ProcessStartInfo(exe)
            {
                UseShellExecute = true,
                Verb = "runas",
                Arguments = AllUsersHelper.BuildArguments(request),
                WindowStyle = ProcessWindowStyle.Hidden,
            });
            if (process == null)
                return SetupExitCodes.Failed;
            process.WaitForExit();
            return process.ExitCode;
        }
        catch (Win32Exception ex) when (ex.NativeErrorCode == ErrorCancelled)
        {
            return SetupExitCodes.Cancelled;
        }
        catch (Win32Exception)
        {
            return SetupExitCodes.Failed;
        }
    }
}
