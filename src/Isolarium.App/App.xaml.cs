using System.Windows;
using System.Windows.Threading;
using Isolarium.App.Services;
using Isolarium.App.Shell;
using Isolarium.App.Startup;
using Isolarium.Core;
using Isolarium.Core.Services;
using Isolarium.SystemImage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Isolarium.App;

public partial class App : Application
{
    private IHost? _host;

    private readonly ErrorLog _errorLog = new(ErrorLog.DefaultFolder);
    private bool _isHelper;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Unerwartete Fehler nie kommentarlos: protokollieren und (außer im Hilfsmodus) anzeigen.
        _isHelper = e.Args.Length > 0 && e.Args[0] == HelperProtocol.Switch;
        DispatcherUnhandledException += OnDispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += OnDomainUnhandledException;
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
        _errorLog.DeleteOld();

        // Hilfsmodus für das Systemabbild: läuft mit Administratorrechten, ohne Fenster und ohne Host.
        if (_isHelper)
        {
            var helper = new Disk2VhdHelper(new AuthenticodeVerifier(), new ProcessStarter());
            Shutdown(helper.Run(e.Args[1..]));
            return;
        }

        // --screenshot: Platzhalter statt Rechner- und Benutzername. Der Schalter geht nicht an den
        // .NET-Host weiter, der ihn sonst als Konfigurationsschlüssel auslegen würde.
        var identity = DisplayIdentity.FromArgs(e.Args);
        var builder = Host.CreateApplicationBuilder(e.Args.Where(a => !DisplayIdentity.IsScreenshotSwitch(a)).ToArray());
        builder.Services.AddSingleton(identity);
        builder.Services.AddIsolarium();
        _host = builder.Build();
        _host.Start();

        // Rechte prüfen, bevor das Hauptfenster erscheint.
        var privileges = _host.Services.GetRequiredService<IPrivilegeService>();
        if (!PrivilegeWindow.EnsurePrivileges(privileges))
        {
            Shutdown();
            return;
        }

        var window = _host.Services.GetRequiredService<MainWindow>();
        MainWindow = window;
        ShutdownMode = ShutdownMode.OnMainWindowClose;
        window.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        if (_host is not null)
        {
            _host.StopAsync(TimeSpan.FromSeconds(2)).GetAwaiter().GetResult();
            _host.Dispose();
        }

        base.OnExit(e);
    }

    /// <summary>Fehler auf der Oberfläche: protokollieren, anzeigen, App läuft weiter.</summary>
    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        e.Handled = true;
        var file = _errorLog.Write("Oberfläche", e.Exception);
        if (!_isHelper)
            ShowError(ErrorLog.UserMessage(e.Exception, file, mustExit: false));
    }

    /// <summary>
    /// Fehler in einem eigenen Thread: Das beendet die App in jedem Fall (in .NET nicht
    /// abfangbar). Vorher wenigstens protokollieren und Bescheid geben.
    /// </summary>
    private void OnDomainUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        var exception = e.ExceptionObject as Exception ?? new Exception(e.ExceptionObject?.ToString() ?? "Unbekannter Fehler");
        var file = _errorLog.Write(e.IsTerminating ? "Hintergrund-Thread (App beendet)" : "Hintergrund-Thread", exception);
        if (!_isHelper)
            ShowError(ErrorLog.UserMessage(exception, file, mustExit: e.IsTerminating));
    }

    /// <summary>Fehler in einer nicht abgewarteten Task: protokollieren und auf der Oberfläche anzeigen.</summary>
    private void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        e.SetObserved();
        var file = _errorLog.Write("Hintergrundaufgabe", e.Exception);
        if (!_isHelper)
            Dispatcher.BeginInvoke(() => ShowError(ErrorLog.UserMessage(e.Exception, file, mustExit: false)));
    }

    /// <summary>Win32-Meldungsfenster: funktioniert aus jedem Thread, auch wenn die Oberfläche hängt.</summary>
    private static void ShowError(string message)
    {
        try
        {
            MessageBox.Show(message, "Isolarium", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch (Exception)
        {
            // Nichts mehr zu machen – der Fehler steht zumindest im Protokoll.
        }
    }
}
