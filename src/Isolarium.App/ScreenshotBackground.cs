using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace Isolarium;

/// <summary>
/// Screenshot-Modus: fester Fensterhintergrund statt Mica. Mit dem Fluent-Design legt WPF unter jedes Fenster den
/// Hintergrund „Mica“, durch den das Hintergrundbild des Desktops leicht durchscheint – jedes Bild des Handbuchs sähe
/// dadurch auf jedem Rechner und nach jedem Wechsel des Hintergrundbilds anders aus, und der Pixelvergleich von
/// <c>scripts\New-HandbuchBilder.ps1</c> hielte unveränderte Bilder für geändert. Hier wird Mica abgeschaltet und
/// die deckende Grundfarbe des Designs gemalt (dieselbe Farbe, die Mica ohne Hintergrundbild zeigt). Gilt für App und
/// Setup (die Datei ist im Setup verlinkt).
/// </summary>
internal static class ScreenshotBackground
{
    private const int DwmwaSystemBackdropType = 38;
    private const int DwmsbtNone = 1;

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    /// <summary>
    /// Schaltet den Fluent-Hintergrund (Mica) für alle Fenster ab – muss vor dem ersten Fenster und vor dem ersten
    /// <c>ThemeMode</c> laufen (statischer Konstruktor von <c>App</c>). Nur <see cref="Apply"/> reichte nicht: WPF setzte
    /// Mica bei manchen Fenstern später erneut (Dialoge, Rechte-Fenster), die Titelleiste war dann leicht eingefärbt.
    /// </summary>
    public static void DisableBackdrop() =>
        AppContext.SetSwitch("Switch.System.Windows.Appearance.DisableFluentThemeWindowBackdrop", true);

    /// <summary>Screenshot-Modus angefordert: Schalter <c>--screenshot</c> (App) oder <c>ISOLARIUM_SCREENSHOT=1</c>.</summary>
    public static bool Requested() =>
        Isolarium.Core.ScreenshotValues.IsActive
        || Environment.GetCommandLineArgs().Skip(1).Any(Isolarium.Core.DisplayIdentity.IsScreenshotSwitch);

    public static void Apply(Window window)
    {
        var handle = new WindowInteropHelper(window).Handle;
        if (handle != IntPtr.Zero)
        {
            var none = DwmsbtNone;
            _ = DwmSetWindowAttribute(handle, DwmwaSystemBackdropType, ref none, sizeof(int));
        }
        if (window.TryFindResource("SolidBackgroundFillColorBaseBrush") is Brush brush)
            window.Background = brush;
    }
}
