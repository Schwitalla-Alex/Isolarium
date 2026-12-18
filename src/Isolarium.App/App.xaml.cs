using System.Windows;
using System.Windows.Threading;
using Isolarium.App.Services;
using Isolarium.App.Shell;
using Isolarium.App.Startup;
using Isolarium.Core;
using Isolarium.Core.Localization;
using Isolarium.Core.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Isolarium.App;

public partial class App : Application
{
    // Vor InitializeComponent (ThemeMode aus App.xaml): im Screenshot-Modus kein Mica, siehe ScreenshotBackground
    static App()
    {
        if (ScreenshotBackground.Requested())
            ScreenshotBackground.DisableBackdrop();
    }

    private IHost? _host;

    private readonly ErrorLog _errorLog = new(ErrorLog.DefaultFolder);

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Unerwartete Fehler nie kommentarlos: protokollieren und anzeigen.
        DispatcherUnhandledException += OnDispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += OnDomainUnhandledException;
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
        _errorLog.DeleteOld();
        // Verknüpfungen für qemu-img, die ein Absturz liegen gelassen hat (nur Verknüpfungen, nie die Daten dahinter)
        _ = Task.Run(() => Isolarium.Migration.AsciiPathBridge.CleanupLeftovers());

        // Entwickler-Schalter ISOLARIUM_THEME (Light/Dark) für einheitliche Bildschirmfotos; sonst wie Windows
        if (ThemeFor(UiTheme.FromEnvironment()) is { } theme)
            ThemeMode = theme;

        // Sprache vor allen Texten festlegen; jedes Fenster bekommt Schreibrichtung und Sprache der Oberfläche.
        var language = UiLanguageService.CreateForApp(DisplayIdentity.FromArgs(e.Args).UsePlaceholders);
        EventManager.RegisterClassHandler(typeof(Window), FrameworkElement.LoadedEvent, new RoutedEventHandler(OnWindowLoaded));
        foreach (var type in new[] { typeof(System.Windows.Controls.ContextMenu), typeof(System.Windows.Controls.ToolTip), typeof(System.Windows.Controls.Primitives.Popup) })
            EventManager.RegisterClassHandler(type, FrameworkElement.LoadedEvent, new RoutedEventHandler(OnPopupLoaded));

        // --screenshot: Platzhalter statt Rechner- und Benutzername. Der Schalter geht nicht an den
        // .NET-Host weiter, der ihn sonst als Konfigurationsschlüssel auslegen würde.
        var identity = DisplayIdentity.FromArgs(e.Args);
        var builder = Host.CreateApplicationBuilder(e.Args.Where(a => !DisplayIdentity.IsScreenshotSwitch(a)).ToArray());
        builder.Services.AddSingleton(identity);
        ScreenshotMasking.Enable(identity);
        if (identity.UsePlaceholders)
            ScreenshotValues.Enable();   // feste Uhrzeit, Datum und Version für die Handbuch-Bilder
        builder.Services.AddSingleton<IUiLanguageService>(language);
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

        language.LanguageChanged += (_, _) => Dispatcher.BeginInvoke(RebuildMainWindow);
    }

    /// <summary>WPF-Design zum Schalter ISOLARIUM_THEME; <c>null</c> = wie in App.xaml (ThemeMode="System").</summary>
    internal static ThemeMode? ThemeFor(UiThemeChoice choice) => choice switch
    {
        UiThemeChoice.Light => ThemeMode.Light,
        UiThemeChoice.Dark => ThemeMode.Dark,
        _ => null,
    };

    /// <summary>Jedes Fenster: Schreibrichtung (Arabisch rechts nach links) und Sprache der aktuellen Oberfläche.</summary>
    private static void OnWindowLoaded(object sender, RoutedEventArgs e)
    {
        if (sender is not Window window)
            return;
        var culture = System.Globalization.CultureInfo.CurrentUICulture;
        window.FlowDirection = culture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        // Bei rechts-nach-links ohne Sprachkennung: Unter Language="ar" behandelt WPF lateinische Ziffern immer wie arabische
        // Zahlen – „TEST VM (2)“ erschien trotz Richtungsmarken als „(2) TEST VM“, „512 MB“ als „MB 512“. Ohne Kennung gilt
        // der Bidi-Algorithmus nach Unicode, auf den BidiText und die LRM-Marken der Übersetzungen ausgelegt sind.
        window.Language = UiXmlLanguage(culture);
        UseEuropeanDigits(window, e);
        if (ScreenshotValues.IsActive)
            ScreenshotBackground.Apply(window);   // gleiche Bilder unabhängig vom Hintergrundbild des Desktops
    }

    /// <summary>
    /// Menüs, Tooltips und Popups haben eigene Bäume und erben die Sprache des Fensters nicht zuverlässig: Ohne Kennung
    /// wählte WPF für chinesische Zeichen, die Segoe UI fehlen, Yu Gothic UI und Microsoft JhengHei UI (japanische bzw.
    /// traditionelle Formen) statt Microsoft YaHei UI. Deshalb dieselbe Sprache wie am Fenster.
    /// </summary>
    private static void OnPopupLoaded(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement element)
            element.Language = UiXmlLanguage(System.Globalization.CultureInfo.CurrentUICulture);
        UseEuropeanDigits(sender, e);
    }

    /// <summary>
    /// Sprachkennung für WPF: Sie wählt die Ersatzschrift für Zeichen, die Segoe UI fehlen (zh → Microsoft YaHei UI,
    /// ja → Yu Gothic UI). Bei rechts-nach-links ohne Kennung (siehe <see cref="OnWindowLoaded"/>).
    /// </summary>
    private static System.Windows.Markup.XmlLanguage UiXmlLanguage(System.Globalization.CultureInfo culture) =>
        culture.TextInfo.IsRightToLeft
            ? System.Windows.Markup.XmlLanguage.Empty
            : System.Windows.Markup.XmlLanguage.GetLanguage(UiLanguage.LanguageTag(culture));

    /// <summary>
    /// Ziffern immer lateinisch, wie .NET sie formatiert (auch „ar“: 1,234.5 über UiLanguage.FormatCulture, 9:40). WPF ersetzt sie in rechts-nach-links-
    /// Fenstern sonst je nach Umgebung durch arabisch-indische Ziffern – „٩:٤٠“ stand neben „PC01“. Gesetzt an jedem
    /// Fenster und an Menüs, Tooltips und Popups, die eigene Bäume haben (eine Vorgabe über die Metadaten lässt WPF nicht zu).
    /// </summary>
    private static void UseEuropeanDigits(object sender, RoutedEventArgs e)
    {
        if (sender is DependencyObject element)
            System.Windows.Media.NumberSubstitution.SetSubstitution(element, System.Windows.Media.NumberSubstitutionMethod.European);
    }

    /// <summary>
    /// Nach einem Sprachwechsel: Hauptfenster mit demselben ViewModel neu aufbauen (wie das Neuzeichnen in StudyScope).
    /// Texte aus XAML (<c>x:Static</c>) werden dabei neu gelesen; Auswahl, Listen und laufende Abläufe bleiben im ViewModel.
    /// Größe, Lage und Zustand des Fensters bleiben erhalten.
    /// </summary>
    private void RebuildMainWindow()
    {
        if (_host is null || MainWindow is not MainWindow old)
            return;

        _host.Services.GetRequiredService<MainWindowViewModel>().RefreshTexts();
        var bounds = old.WindowState == WindowState.Normal ? new Rect(old.Left, old.Top, old.Width, old.Height) : old.RestoreBounds;
        var fresh = _host.Services.GetRequiredService<MainWindow>();
        fresh.WindowStartupLocation = WindowStartupLocation.Manual;
        fresh.Left = bounds.Left;
        fresh.Top = bounds.Top;
        fresh.Width = bounds.Width;
        fresh.Height = bounds.Height;
        if (old.WindowState == WindowState.Maximized)
            fresh.WindowState = WindowState.Maximized;

        MainWindow = fresh;
        fresh.Show();
        fresh.Activate();
        old.Close();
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
        ShowError(ErrorLog.UserMessage(e.Exception, file, mustExit: false));
    }

    /// <summary>
    /// Fehler in einem eigenen Thread: Das beendet die App in jedem Fall (in .NET nicht
    /// abfangbar). Vorher wenigstens protokollieren und Bescheid geben.
    /// </summary>
    private void OnDomainUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        var exception = e.ExceptionObject as Exception ?? new Exception(e.ExceptionObject?.ToString() ?? Isolarium.App.Resources.AppStrings.Error_Unknown);
        var file = _errorLog.Write(e.IsTerminating ? "Hintergrund-Thread (App beendet)" : "Hintergrund-Thread", exception);
        ShowError(ErrorLog.UserMessage(exception, file, mustExit: e.IsTerminating));
    }

    /// <summary>Fehler in einer nicht abgewarteten Task: protokollieren und auf der Oberfläche anzeigen.</summary>
    private void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        e.SetObserved();
        var file = _errorLog.Write("Hintergrundaufgabe", e.Exception);
        Dispatcher.BeginInvoke(() => ShowError(ErrorLog.UserMessage(e.Exception, file, mustExit: false)));
    }

    /// <summary>Win32-Meldungsfenster: funktioniert aus jedem Thread, auch wenn die Oberfläche hängt.</summary>
    /// <remarks>
    /// Nie verschachtelt: Das Meldungsfenster lässt die Oberfläche weiterlaufen (Layout, Zeichnen). Wirft dabei derselbe
    /// Fehler erneut, käme sonst Meldung auf Meldung bis zum Stapelüberlauf. Weitere Fehler stehen dann nur im Protokoll.
    /// </remarks>
    private static void ShowError(string message)
    {
        if (Interlocked.Exchange(ref _showingError, 1) == 1)
            return;
        try
        {
            RtlMessageBox.ShowError(ScreenshotMasking.MaskText(message));
        }
        catch (Exception)
        {
            // Nichts mehr zu machen – der Fehler steht zumindest im Protokoll.
        }
        finally
        {
            Interlocked.Exchange(ref _showingError, 0);
        }
    }

    private static int _showingError;
}
