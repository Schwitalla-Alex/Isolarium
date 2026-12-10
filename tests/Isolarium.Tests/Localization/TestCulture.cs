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
