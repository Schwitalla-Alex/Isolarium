using System.Globalization;
using System.Reflection;
using Isolarium.Core;
using Isolarium.Core.Localization;
using Isolarium.Setup.Core.Resources;

namespace Isolarium.Setup.Core;

/// <summary>Auftrag der stillen Installation (Befehlszeile).</summary>
public sealed record SilentRequest
{
    public bool Uninstall { get; init; }
    public bool AllUsers { get; init; }
    public bool MenuShortcut { get; init; } = true;
    public bool DesktopShortcut { get; init; } = true;
    public string? Language { get; init; }
    public string? LogFile { get; init; }
}

/// <summary>
/// Stille Installation für IT-Abteilungen, ohne Fenster, mit Rückgabecode (<see cref="SetupExitCodes"/>):
/// <code>
/// Isolarium-Setup.exe --silent [--all-users] [--no-start-menu-shortcut] [--no-desktop-shortcut] [--language de] [--log Datei]
/// Isolarium.Setup.exe --uninstall --silent [--all-users] [--log Datei]
/// </code>
/// „Für alle Benutzer“ braucht hier bereits Administratorrechte (keine UAC-Abfrage ohne Fenster) und läuft im selben
/// Prozess wie der erhöhte Helfer (<see cref="AllUsersHelper.Execute"/>). <c>--language</c> gilt nur für das eigene
/// Konto: Es setzt die Sprache der App, wenn es noch keine Einstellungen gibt. Daten der Benutzer werden still nie
/// gelöscht.
/// </summary>
public static class SilentSetup
{
    public const string SilentSwitch = "--silent";
    public const string UninstallSwitch = "--uninstall";
    public const string AllUsersSwitch = "--all-users";
    public const string NoMenuSwitch = "--no-start-menu-shortcut";
    public const string NoDesktopSwitch = "--no-desktop-shortcut";
    public const string LanguageSwitch = "--language";
    public const string LogSwitch = "--log";

    /// <summary>Ist die stille Installation gewünscht?</summary>
    public static bool IsRequested(IReadOnlyList<string> args) =>
        args.Any(a => string.Equals(a, SilentSwitch, StringComparison.OrdinalIgnoreCase));

    /// <summary>Liest den Auftrag; null bei unbekannten, doppelten oder unzulässigen Optionen.</summary>
    public static SilentRequest? Parse(IReadOnlyList<string> args, IReadOnlyList<string> availableLanguages)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var request = new SilentRequest();
        for (var i = 0; i < args.Count; i++)
        {
            var arg = args[i];
            if (!seen.Add(arg.ToLowerInvariant()))
                return null;   // doppelt

            switch (arg.ToLowerInvariant())
            {
                case SilentSwitch:
                    break;
                case UninstallSwitch:
                    request = request with { Uninstall = true };
                    break;
                case AllUsersSwitch:
                    request = request with { AllUsers = true };
                    break;
                case NoMenuSwitch:
                    request = request with { MenuShortcut = false };
                    break;
                case NoDesktopSwitch:
                    request = request with { DesktopShortcut = false };
                    break;
                case LanguageSwitch:
                    if (i + 1 >= args.Count || FindLanguage(args[i + 1], availableLanguages) is not { } language)
                        return null;
                    request = request with { Language = language };
                    i++;
                    break;
                case LogSwitch:
                    if (i + 1 >= args.Count || string.IsNullOrWhiteSpace(args[i + 1]) || args[i + 1].StartsWith("--", StringComparison.Ordinal))
                        return null;
                    request = request with { LogFile = args[i + 1] };
                    i++;
                    break;
                default:
                    return null;
            }
        }

        if (!seen.Contains(SilentSwitch))
            return null;
        // Sprache und Verknüpfungen gibt es nur bei der Installation, die Sprache nur für das eigene Konto
        if (request.Uninstall && (request.Language != null || !request.MenuShortcut || !request.DesktopShortcut))
            return null;
        if (request.AllUsers && request.Language != null)
            return null;
        return request;
    }

    private static string? FindLanguage(string value, IReadOnlyList<string> available) =>
        available.FirstOrDefault(c => string.Equals(c, value, StringComparison.OrdinalIgnoreCase))
        ?? available.FirstOrDefault(c => string.Equals(c, value.Split('-')[0], StringComparison.OrdinalIgnoreCase));

    /// <summary>Einstieg der stillen Installation. Rückgabe: Rückgabecode.</summary>
    public static int Run(IReadOnlyList<string> args, Assembly payloadAssembly, IReadOnlyList<string> availableLanguages)
    {
        var request = Parse(args, availableLanguages);
        if (request == null)
        {
            // Protokoll trotzdem schreiben, wenn es sich finden lässt – sonst sieht die IT-Abteilung nur den Code
            var index = args.ToList().FindIndex(a => string.Equals(a, LogSwitch, StringComparison.OrdinalIgnoreCase));
            if (index >= 0 && index + 1 < args.Count)
                Log(args[index + 1], SetupExitCodes.InvalidArguments, SetupStrings.Silent_InvalidArguments);
            return SetupExitCodes.InvalidArguments;
        }

        // Wie im Assistenten: Die gewählte Sprache gilt auch für das Setup selbst (Name der Verknüpfung, Protokoll)
        if (request.Language != null)
            Isolarium.Core.Localization.UiLanguage.Apply(SetupLanguage.Resolve(request.Language, CultureInfo.InstalledUICulture, availableLanguages));

        var (code, message) = Execute(request, payloadAssembly);
        if (request.LogFile != null)
            Log(request.LogFile, code, message);
        return code;
    }

    private static (int Code, string Message) Execute(SilentRequest request, Assembly payloadAssembly)
    {
        if (request.AllUsers)
        {
            if (!ProcessElevation.IsElevated())
                return (SetupExitCodes.ElevationRequired, SetupStrings.Silent_ElevationRequired);
            var code = AllUsersHelper.Execute(AllUsersHelper.CreateService(payloadAssembly),
                request.Uninstall
                    ? new AllUsersRequest(Install: false)
                    : new AllUsersRequest(Install: true, request.MenuShortcut, request.DesktopShortcut));
            return (code, code == SetupExitCodes.Success ? Done(request) : SetupExitCodes.Describe(code));
        }

        var service = CreateCurrentUserService(payloadAssembly);
        try
        {
            if (request.Uninstall)
            {
                var existing = service.FindExistingInstallation()
                    ?? throw new InstallException(SetupStrings.Uninstall_NotFound, InstallErrorKind.NotInstalled);
                service.Uninstall(new UninstallOptions { InstallDirectory = existing.InstallDirectory }, null, CancellationToken.None);
            }
            else
            {
                var paths = new WindowsPathProvider();
                var existing = service.FindExistingInstallation();
                var sharedExists = InstallService.TryReadManifest(paths.AllUsersInstallDirectory) != null;
                service.Install(new InstallOptions
                {
                    InstallDirectory = existing?.InstallDirectory ?? paths.DefaultInstallDirectory,
                    CreateMenuShortcut = request.MenuShortcut,
                    CreateDesktopShortcut = request.DesktopShortcut,
                    AppLanguage = request.Language,
                    ShortcutName = sharedExists ? SetupStrings.Shortcut_PersonalName : null,
                }, null, CancellationToken.None);
            }
            return (SetupExitCodes.Success, Done(request));
        }
        catch (InstallException ex)
        {
            return (SetupExitCodes.FromError(ex.Kind), ex.Message);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            return (SetupExitCodes.Failed, Loc.Format(SetupStrings.Error_Unexpected, ("error", ex.Message)));
        }
    }

    private static string Done(SilentRequest request) => request.Uninstall
        ? SetupStrings.Progress_Removed
        : SetupStrings.Progress_InstallDone;

    public static InstallService CreateCurrentUserService(Assembly payloadAssembly)
    {
        var paths = new WindowsPathProvider();
        return new InstallService(paths, new EmbeddedPayloadProvider(payloadAssembly), new WindowsShortcutService(),
            new ProcessService(), new RegistryUninstallEntry(), new DeferredDeleter());
    }

    /// <summary>Hängt eine Zeile an das Protokoll an (Fehler beim Schreiben ändern den Rückgabecode nicht).</summary>
    private static void Log(string file, int code, string message)
    {
        try
        {
            var line = string.Create(CultureInfo.InvariantCulture,
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {AppInfo.ProductName} Setup {AppInfo.Version}: {code} {message}{Environment.NewLine}");
            File.AppendAllText(Path.GetFullPath(file), line);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            // Kein Protokoll – der Rückgabecode bleibt maßgeblich
        }
    }
}

/// <summary>Nur ein Setup von Isolarium gleichzeitig – auch über Benutzerkonten hinweg.</summary>
public static class SetupMutex
{
    public const string Name = @"Global\Isolarium.Setup";

    /// <summary>Liefert die gehaltene Sperre oder null, wenn ein anderes Setup läuft.</summary>
    public static IDisposable? TryAcquire()
    {
        Mutex mutex;
        try
        {
            mutex = new Mutex(false, Name);
        }
        catch (UnauthorizedAccessException)
        {
            return null;   // von einem Setup mit Administratorrechten angelegt – es läuft also eines
        }

        try
        {
            if (mutex.WaitOne(0))
                return new Release(mutex);
        }
        catch (AbandonedMutexException)
        {
            return new Release(mutex);   // ein abgestürztes Setup – die Sperre gehört jetzt uns
        }
        mutex.Dispose();
        return null;
    }

    private sealed class Release(Mutex mutex) : IDisposable
    {
        public void Dispose()
        {
            mutex.ReleaseMutex();
            mutex.Dispose();
        }
    }
}
