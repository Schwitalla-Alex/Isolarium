using System.Globalization;
using Isolarium.Core.Localization;
using Isolarium.Core.Resources;

namespace Isolarium.Core.Formatting;

/// <summary>Formatierungen für die Anzeige im Format der aktuellen Kultur (<see cref="CultureInfo.CurrentCulture"/>, folgt der Oberflächensprache).</summary>
public static class DisplayFormat
{
    /// <summary>Speichergröße, z. B. "512 MB" oder "4,0 GB".</summary>
    public static string Bytes(long bytes)
    {
        if (bytes <= 0)
            return "–";

        const double mb = 1024d * 1024;
        const double gb = mb * 1024;
        const double tb = gb * 1024;

        var culture = CultureInfo.CurrentCulture;
        return bytes switch
        {
            >= (long)tb => (bytes / tb).ToString("0.0", culture) + " TB",
            >= (long)gb => (bytes / gb).ToString("0.0", culture) + " GB",
            _ => (bytes / mb).ToString("0", culture) + " MB",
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
    public static string DateTime(DateTime value) => value.ToString("G", CultureInfo.CurrentCulture);
}
