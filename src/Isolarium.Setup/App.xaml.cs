using System.Globalization;
using System.IO;
using System.Reflection;
using System.Windows;
using Isolarium.Core;
using Isolarium.Core.Localization;
using Isolarium.Core.Settings;
using Isolarium.Setup.Core;
using Isolarium.Setup.Core.ViewModels;

namespace Isolarium.Setup;

/// <summary>
/// Startpunkt des Installationsprogramms. Aufrufe:
/// <list type="bullet">
/// <item><c>Isolarium-…-Setup.exe</c> – Installation oder Update (Assistent).</item>
/// <item><c>Isolarium.Setup.exe --uninstall</c> – Deinstallation (Eintrag unter „Apps“).</item>
/// <item><c>Isolarium.Setup.exe --hyperv-gruppe &lt;SID&gt;</c> – nur als Helfer mit Administratorrechten, ohne Fenster.</item>
/// </list>
/// </summary>
public partial class App : Application
{
    // Vor InitializeComponent (ThemeMode aus App.xaml): im Screenshot-Modus kein Mica, siehe ScreenshotBackground
    static App()
    {
        if (ScreenshotBackground.Requested())
            ScreenshotBackground.DisableBackdrop();
    }

    private SetupWindow? _setupWindow;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Helfer für die Gruppe „Hyper-V-Administratoren“: genau Schalter und SID, sonst nichts
        if (e.Args.Length > 0 && e.Args[0].Equals(HyperVAdminGroup.HelperSwitch, StringComparison.OrdinalIgnoreCase))
        {
            var sid = HyperVAdminGroup.ParseHelperArguments(e.Args);
            Shutdown(sid == null ? HyperVAdminGroup.ExitInvalidArguments : HyperVAdminGroup.AddMember(sid));
            return;
        }

        var uninstall = e.Args.Any(a => a.Equals("--uninstall", StringComparison.OrdinalIgnoreCase));
        var services = SetupServices.Create();

        // Sprache vor dem ersten Text: Vorgabe für Prüfungen, bei der Deinstallation die Sprache der App, sonst Windows
        var available = SetupLanguage.Available();
        var setting = Environment.GetEnvironmentVariable(UiLanguage.OverrideVariable);
        if (string.IsNullOrWhiteSpace(setting) && uninstall)
            setting = ReadAppLanguage(services.Paths.UserDataDirectory);
        var culture = SetupLanguage.Resolve(setting, CultureInfo.InstalledUICulture, available);
        // Ausdrücklich setzen: Unter WPF trägt der Ausführungskontext schon vor OnStartup eine feste Kultur, eine bloße
        // Vorgabe (ApplyDefaults) wirkte nie (wie in der App, siehe UiLanguageService.CreateForApp).
        UiLanguage.Apply(culture);

        // Entwickler-Schalter ISOLARIUM_THEME (Light/Dark) wie in der App; sonst wie Windows
        switch (UiTheme.FromEnvironment())
        {
            case UiThemeChoice.Light: ThemeMode = ThemeMode.Light; break;
            case UiThemeChoice.Dark: ThemeMode = ThemeMode.Dark; break;
        }

        // Screenshot-Modus (ISOLARIUM_SCREENSHOT=1): fester Hintergrund statt Mica, wie in der App
        if (ScreenshotValues.IsActive)
            EventManager.RegisterClassHandler(typeof(Window), FrameworkElement.LoadedEvent,
                new RoutedEventHandler((sender, _) => { if (sender is Window w) ScreenshotBackground.Apply(w); }));

        if (uninstall)
        {
            var vm = new UninstallViewModel(services.InstallService, services.Paths);
            vm.Initialize();
            var window = new UninstallWindow(vm);
            vm.CloseRequested += (_, _) => window.Close();
            window.Closed += (_, _) => Shutdown();
            MainWindow = window;
            window.Show();
            return;
        }

        var wizard = new SetupWizardViewModel(services.InstallService, services.Paths, services.Payload, services.Processes,
            services.Probe, services.Elevation, new FolderPicker(), new LicenseViewer(), available, culture);
        wizard.Initialize();
        wizard.CloseRequested += (_, _) => _setupWindow?.Close();
        wizard.LanguageChanged += (_, _) => Dispatcher.BeginInvoke(() => RebuildSetupWindow(wizard));
        ShowSetupWindow(new SetupWindow(wizard));
    }

    private void ShowSetupWindow(SetupWindow window)
    {
        _setupWindow = window;
        MainWindow = window;
        window.Closed += (_, _) =>
        {
            if (!window.IsBeingReplaced)
                Shutdown();
        };
        window.Show();
    }

    /// <summary>
    /// Nach einem Sprachwechsel: Fenster mit demselben ViewModel neu aufbauen, damit Texte (<c>x:Static</c>),
    /// Schreibrichtung und Sprachkennung zur neuen Sprache passen. Größe und Lage bleiben.
    /// </summary>
    private void RebuildSetupWindow(SetupWizardViewModel wizard)
    {
        if (_setupWindow is not { } old)
            return;
        var window = new SetupWindow(wizard)
        {
            WindowStartupLocation = WindowStartupLocation.Manual,
            Left = old.Left,
            Top = old.Top,
            Width = old.Width,
            Height = old.Height,
        };
        ShowSetupWindow(window);
        old.IsBeingReplaced = true;
        old.Close();
        window.Activate();
        window.LanguageBox.Focus();
    }

    /// <summary>Sprache aus den Einstellungen der App (nur lesen), damit die Deinstallation dieselbe Sprache spricht.</summary>
    private static string? ReadAppLanguage(string userDataDirectory)
    {
        var file = Path.Combine(userDataDirectory, Path.GetFileName(AppSettingsStore.DefaultFile));
        try
        {
            return File.Exists(file)
                ? System.Text.Json.JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(file))?.Language
                : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            return null;
        }
    }
}

/// <summary>
/// Dienste des Setups. Nur in Debug-Builds: Ist ISOLARIUM_SETUP_SANDBOX gesetzt, landen Installation, Verknüpfungen,
/// Datenordner und der Eintrag unter „Apps“ in einem Testordner bzw. Testschlüssel – für Oberflächenprüfungen, ohne
/// Startmenü, Desktop oder „Apps“ des Entwicklers zu verändern (wie in StudyScope). ISOLARIUM_SETUP_PAYLOAD nennt
/// dann ein Paket als Datei; die Aufnahme in die Gruppe wird im Testordner nie ausgeführt.
/// </summary>
internal sealed class SetupServices
{
    public required IPathProvider Paths { get; init; }
    public required IPayloadProvider Payload { get; init; }
    public required IProcessService Processes { get; init; }
    public required ISystemProbe Probe { get; init; }
    public required IElevationService Elevation { get; init; }
    public required InstallService InstallService { get; init; }

    public static SetupServices Create()
    {
        IPathProvider paths = new WindowsPathProvider();
        IPayloadProvider payload = new EmbeddedPayloadProvider(Assembly.GetExecutingAssembly());
        IShortcutService shortcuts = new WindowsShortcutService();
        IUninstallEntry entry = new RegistryUninstallEntry();
        IElevationService elevation = new ElevationService();

#if DEBUG
        var sandbox = Environment.GetEnvironmentVariable("ISOLARIUM_SETUP_SANDBOX");
        if (!string.IsNullOrWhiteSpace(sandbox))
        {
            var root = Path.GetFullPath(sandbox);
            paths = new SandboxPaths(root);
            shortcuts = new WindowsShortcutService(Path.Combine(root, "Startmenue"), Path.Combine(root, "Desktop"));
            entry = new RegistryUninstallEntry(@"Software\Isolarium.Sandbox\Uninstall\Isolarium");
            elevation = new NoElevation();
            if (Environment.GetEnvironmentVariable("ISOLARIUM_SETUP_PAYLOAD") is { Length: > 0 } zip)
                payload = new FilePayloadProvider(zip);
        }
#endif

        ISystemProbe probe = new WindowsSystemProbe();
#if DEBUG
        // Oberflächenprüfung der Systemprüfung mit vier Hinweisen (Pro ohne Hyper-V, Sandbox und Gruppenmitgliedschaft)
        if (!string.IsNullOrWhiteSpace(sandbox) && Environment.GetEnvironmentVariable("ISOLARIUM_SETUP_WARNINGS") == "1")
            probe = new WarningProbe();
#endif

        var processes = new ProcessService();
        return new SetupServices
        {
            Paths = paths,
            Payload = payload,
            Processes = processes,
            Probe = probe,
            Elevation = elevation,
            InstallService = new InstallService(paths, payload, shortcuts, processes, entry, new DeferredDeleter()),
        };
    }

#if DEBUG
    private sealed class SandboxPaths(string root) : IPathProvider
    {
        public string DefaultInstallDirectory { get; } = Path.Combine(root, "Programme", "Isolarium");
        public string UserDataDirectory { get; } = Path.Combine(root, "Daten", "Isolarium");
        public string AppExecutableName => WindowsPathProvider.AppExe;
        public string UninstallerExecutableName => WindowsPathProvider.UninstallerExe;
    }

    private sealed class WarningProbe : ISystemProbe
    {
        public string? EditionId => "Professional";
        public bool IsServer => false;
        public ServiceState HyperVService => ServiceState.Missing;
        public bool SandboxInstalled => false;
        public bool WsbAvailable => false;
        public bool HyperVGroupExists => true;
        public bool IsGroupMemberInToken => false;
        public bool IsGroupMemberInAccount => false;
        public string? UserSid => "S-1-5-21-1000000000-1000000000-1000000000-1001";
    }

    private sealed class NoElevation : IElevationService
    {
        public GroupJoinOutcome JoinHyperVAdministrators(string userSid) => GroupJoinOutcome.Cancelled;
    }
#endif
}
