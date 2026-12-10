using System.Globalization;
using System.Runtime.CompilerServices;

namespace Isolarium.Tests.Localization;

/// <summary>
/// Alle Tests laufen mit deutscher Oberflächensprache (Original der Texte) und deutschem Format, unabhängig von der Sprache des Rechners.
/// Tests für andere Sprachen setzen die Kultur selbst über <see cref="CultureScope"/>.
/// </summary>
internal static class TestCulture
{
    public static readonly CultureInfo German = CultureInfo.GetCultureInfo("de-DE");
    public static readonly CultureInfo English = CultureInfo.GetCultureInfo("en-US");

    [ModuleInitializer]
    internal static void Initialize()
    {
        CultureInfo.DefaultThreadCurrentUICulture = German;
        CultureInfo.CurrentUICulture = German;
        // Wie in der App folgt das Format (Zahlen, Datum) der Oberflächensprache – auch auf Rechnern mit anderer Sprache.
        CultureInfo.DefaultThreadCurrentCulture = German;
        CultureInfo.CurrentCulture = German;
    }
}

/// <summary>
/// Vergleich formatierter Texte unabhängig von den ICU-Sprachdaten des Rechners: Neuere ICU-Fassungen setzen z. B. ein
/// schmales geschütztes Leerzeichen (U+202F) vor „AM/PM“ oder als Tausendertrenner, ältere ein normales bzw. U+00A0.
/// Alle Leerzeichenarten (Unicode-Kategorie „Space Separator“) werden vor dem Vergleich zu einem normalen Leerzeichen.
/// </summary>
internal static class FormatText
{
    public static string Spaces(string text)
    {
        var chars = text.ToCharArray();
        for (var i = 0; i < chars.Length; i++)
            if (char.GetUnicodeCategory(chars[i]) == UnicodeCategory.SpaceSeparator)
                chars[i] = ' ';
        return new string(chars);
    }

    /// <summary>Wie <see cref="Xunit.Assert.Equal(string, string)"/>, aber Leerzeichenarten gelten als gleich.</summary>
    public static void Equal(string expected, string actual) => Xunit.Assert.Equal(Spaces(expected), Spaces(actual));

    /// <summary>Datum („d“) und Uhrzeit („T“) im Format der aktuellen Kultur – so, wie die App sie selbst bildet.</summary>
    public static string Date(DateTime when) => when.ToString("d", CultureInfo.CurrentCulture);
    public static string Time(DateTime when) => when.ToString("T", CultureInfo.CurrentCulture);
}

/// <summary>Setzt Oberflächen- und Formatkultur für die Dauer eines Tests und stellt sie danach zurück.</summary>
internal sealed class CultureScope : IDisposable
{
    private readonly CultureInfo _ui = CultureInfo.CurrentUICulture;
    private readonly CultureInfo _format = CultureInfo.CurrentCulture;

    public CultureScope(CultureInfo culture)
    {
        CultureInfo.CurrentUICulture = culture;
        CultureInfo.CurrentCulture = culture;
    }

    public CultureScope(string culture) : this(CultureInfo.GetCultureInfo(culture)) { }

    public void Dispose()
    {
        CultureInfo.CurrentUICulture = _ui;
        CultureInfo.CurrentCulture = _format;
    }
}
