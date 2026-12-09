using System.Globalization;

namespace Isolarium.Core.Formatting;

/// <summary>Formatierungen für die Anzeige (deutsch).</summary>
public static class DisplayFormat
{
    private static readonly CultureInfo German = CultureInfo.GetCultureInfo("de-DE");

    /// <summary>Speichergröße, z. B. "512 MB" oder "4,0 GB".</summary>
    public static string Bytes(long bytes)
    {
        if (bytes <= 0)
            return "–";

        const double mb = 1024d * 1024;
        const double gb = mb * 1024;
        const double tb = gb * 1024;

        return bytes switch
        {
            >= (long)tb => (bytes / tb).ToString("0.0", German) + " TB",
            >= (long)gb => (bytes / gb).ToString("0.0", German) + " GB",
            _ => (bytes / mb).ToString("0", German) + " MB",
        };
    }

    /// <summary>Laufzeit, z. B. "02:15:07" oder "3 Tg. 02:15:07"; "–" bei 0.</summary>
    public static string Uptime(TimeSpan uptime)
    {
        if (uptime <= TimeSpan.Zero)
            return "–";

        var time = $"{uptime.Hours:00}:{uptime.Minutes:00}:{uptime.Seconds:00}";
        return uptime.Days > 0 ? $"{uptime.Days} Tg. {time}" : time;
    }

    public static string DateTime(DateTime value) => value.ToString("dd.MM.yyyy HH:mm:ss", German);
}
