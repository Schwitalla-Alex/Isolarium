using System.Globalization;
using System.Windows;
using Isolarium.Core.Localization;
using Isolarium.Setup.Core;
using Isolarium.Setup.Core.Resources;

namespace Isolarium.Setup;

/// <summary>
/// Einstieg des Setups. Die Helfer mit Administratorrechten und die stille Installation laufen hier, bevor WPF
/// startet: Im erhöhten Prozess wird so keine native Bibliothek von WPF geladen (die das Einzeldatei-Setup sonst nach
/// %TEMP% entpackt), und die stille Installation braucht keinen Desktop (z. B. als SYSTEM in einer Softwareverteilung).
/// </summary>
public static class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        // Helfer für die Gruppe „Hyper-V-Administratoren“: genau Schalter und SID, sonst nichts
        if (args.Length > 0 && args[0].Equals(HyperVAdminGroup.HelperSwitch, StringComparison.OrdinalIgnoreCase))
        {
            var sid = HyperVAdminGroup.ParseHelperArguments(args);
            return sid == null ? HyperVAdminGroup.ExitInvalidArguments : HyperVAdminGroup.AddMember(sid);
        }

        // Helfer für alle Benutzer: nur feste Aktionen, das Paket aus der eigenen Exe
        if (args.Length > 0 && args[0].Equals(AllUsersHelper.HelperSwitch, StringComparison.OrdinalIgnoreCase))
            return AllUsersHelper.Run(args, typeof(Program).Assembly);

        var available = SetupLanguage.Available();

        if (SilentSetup.IsRequested(args))
        {
            // Meldungen im Protokoll in der Sprache von Windows
            UiLanguage.Apply(SetupLanguage.Resolve(Environment.GetEnvironmentVariable(UiLanguage.OverrideVariable), CultureInfo.InstalledUICulture, available));
            using var silentLock = SetupMutex.TryAcquire();
            if (silentLock == null)
                return SetupExitCodes.AnotherSetupRunning;
            return SilentSetup.Run(args, typeof(Program).Assembly, available);
        }

        using var setupLock = SetupMutex.TryAcquire();
        if (setupLock == null)
        {
            UiLanguage.Apply(SetupLanguage.Resolve(Environment.GetEnvironmentVariable(UiLanguage.OverrideVariable), CultureInfo.InstalledUICulture, available));
            MessageBox.Show(SetupStrings.Error_AnotherSetupRunning, Isolarium.Core.AppInfo.ProductName, MessageBoxButton.OK, MessageBoxImage.Information);
            return SetupExitCodes.AnotherSetupRunning;
        }

        var app = new App();
        app.InitializeComponent();
        return app.Run();
    }
}
