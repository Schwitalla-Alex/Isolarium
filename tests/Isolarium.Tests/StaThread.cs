using System.Threading;
using Isolarium.Tests.Localization;

namespace Isolarium.Tests;

/// <summary>WPF-Elemente brauchen einen STA-Thread; xUnit startet Tests auf MTA-Threads.</summary>
internal static class StaThread
{
    private static readonly object AppLock = new();

    /// <summary>
    /// Die eine <see cref="System.Windows.Application"/> des Testprozesses mit den Stilen der App – gesperrt, weil
    /// Testklassen parallel laufen und zwei gleichzeitige Erstellungen scheitern („nicht mehr als eine Application“).
    /// Nur ausdrücklich beenden: Mit der Vorgabe OnLastWindowClose begann beim Schließen eines Testfensters das Beenden,
    /// und WPF zeigte im ganzen Testprozess kein Fenster mehr an.
    /// </summary>
    public static void EnsureApplication()
    {
        lock (AppLock)
        {
            var app = System.Windows.Application.Current
                ?? new System.Windows.Application { ShutdownMode = System.Windows.ShutdownMode.OnExplicitShutdown };
            if (!app.Resources.MergedDictionaries.Any(d => d.Source?.OriginalString.EndsWith("Styles.xaml") == true))
                app.Resources.MergedDictionaries.Add(new System.Windows.ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Isolarium;component/Themes/Styles.xaml"),
                });
        }
    }

    /// <summary>Führt <paramref name="action"/> auf einem eigenen STA-Thread mit deutscher Oberfläche aus.</summary>
    public static void Run(Action action)
    {
        Exception? error = null;
        var thread = new Thread(() =>
        {
            try
            {
                using var _ = new CultureScope("de-DE");
                action();
            }
            catch (Exception ex)
            {
                error = ex;
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (error is not null)
            throw new Xunit.Sdk.XunitException("Fehler im STA-Thread: " + error);
    }
}
