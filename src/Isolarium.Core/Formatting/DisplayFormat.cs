using System.Globalization;
using Isolarium.Core.Localization;
using Isolarium.Core.Resources;

namespace Isolarium.Core.Formatting;

/// <summary>
/// Formatierungen für die Anzeige im Format der Oberflächensprache (<see cref="UiLanguage.FormatCulture"/>) – unabhängig
/// von <see cref="CultureInfo.CurrentCulture"/> und von der Sprachkennung des Fensters.
/// </summary>
public static class DisplayFormat
{
    /// <summary>Trenner zusammengesetzter Angaben, z. B. „4 MB · 11.12.2026“.</summary>
    public const string Separator = " · ";

    /// <summary>
    /// Zwischen Zahl und Einheit: geschütztes Leerzeichen (U+00A0), damit „4,0 GB“ nie zwischen Zahl und Einheit umbricht
    /// (in den Details stand „(Start 4,0“ am Zeilenende und „GB)“ in der nächsten Zeile). Für die Schreibrichtung (Arabisch)
    /// verhält es sich wie ein normales Leerzeichen.
    /// </summary>
    public const string UnitSpace = "\u00A0";

    /// <summary>Speichergröße, z. B. "512 MB", "4,0 GB" (deutsch), "4.0 GB" (englisch), "4,0 Go" (französisch); Einheiten aus <see cref="ByteUnits"/>.</summary>
    public static string Bytes(long bytes)
    {
        if (bytes <= 0)
            return "–";

        const double mb = 1024d * 1024;
        const double gb = mb * 1024;
        const double tb = gb * 1024;

        var culture = UiLanguage.FormatCulture;
        var units = ByteUnits.For(culture);
        return bytes switch
        {
            >= (long)tb => (bytes / tb).ToString("0.0", culture) + UnitSpace + units.Terabyte,
            >= (long)gb => (bytes / gb).ToString("0.0", culture) + UnitSpace + units.Gigabyte,
            _ => (bytes / mb).ToString("0", culture) + UnitSpace + units.Megabyte,
        };
    }

    /// <summary>Laufzeit, z. B. "02:15:07" oder "3 Tg. 02:15:07"; "–" bei 0.</summary>
    public static string Uptime(TimeSpan uptime)
    {
        if (uptime <= TimeSpan.Zero)
            return "–";

        var time = $"{uptime.Hours:00}:{uptime.Minutes:00}:{uptime.Seconds:00}";
        return uptime.Days > 0 ? Loc.Format(CoreStrings.Format_UptimeWithDays, ("days", uptime.Days), ("time", time)) : time;
    }

    /// <summary>Datum und Uhrzeit mit Sekunden, z. B. "09.12.2026 10:35:00" (deutsch) oder "12/9/2026 10:35:00 AM" (englisch).</summary>
    public static string DateTime(DateTime value) => ScreenshotValues.Time(value).ToString("G", UiLanguage.FormatCulture);

    /// <summary>Kurzes Datum, z. B. "11.12.2026" (deutsch) oder "11/12/2026" mit Richtungsmarken (arabisch).</summary>
    public static string Date(DateTime value) => ScreenshotValues.Time(value).ToString("d", UiLanguage.FormatCulture);

    /// <summary>
    /// Verbindet Angaben mit <see cref="Separator"/>, z. B. Größe und Datum. In einer rechts-nach-links-Oberfläche wird
    /// jede Angabe für sich isoliert (<see cref="BidiText.Isolate(string?)"/>): Ohne das ordnete der Bidi-Algorithmus Ziffern,
    /// Einheit und die Schrägstriche des arabischen Datums über die Grenzen hinweg neu – aus „4 MB · 11/12/2026“ wurde
    /// „2026/12/MB · 11 4“. Leere Angaben entfallen. Nur für Anzeigen.
    /// </summary>
    public static string Join(params string?[] parts) =>
        string.Join(Separator, parts.Where(p => !string.IsNullOrEmpty(p)).Select(p => BidiText.Isolate(p)));
}
