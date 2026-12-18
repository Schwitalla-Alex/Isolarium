using System.Globalization;
using Isolarium.Core.Localization;

namespace Isolarium.Core.Formatting;

/// <summary>
/// Abkürzungen der Speichereinheiten je Oberflächensprache, so wie Windows 11 sie in der Sprache schreibt (belegt mit den
/// Microsoft-Seiten „Windows 11 – Systemanforderungen“ der Sprache, Dezember 2026): Französisch „Mo/Go/To“, Finnisch
/// „Mt/Gt/Tt“, Bulgarisch, Ukrainisch und Russisch „МБ/ГБ/ТБ“, Arabisch ausgeschrieben; alle anderen lateinisch
/// „MB/GB/TB“. Dieselben Einheiten stehen in den .resx-Texten (z. B. „Mémoire (Mo)“) und im Handbuch – ein Test prüft das.
/// </summary>
public static class ByteUnits
{
    /// <summary>Einheiten einer Sprache.</summary>
    public sealed record Names(string Megabyte, string Gigabyte, string Terabyte);

    /// <summary>Lateinisch, wie in den meisten Sprachen.</summary>
    public static readonly Names Latin = new("MB", "GB", "TB");

    private static readonly Dictionary<string, Names> ByLanguage = new(StringComparer.OrdinalIgnoreCase)
    {
        ["fr"] = new("Mo", "Go", "To"),
        ["fi"] = new("Mt", "Gt", "Tt"),
        ["bg"] = new("МБ", "ГБ", "ТБ"),
        ["uk"] = new("МБ", "ГБ", "ТБ"),
        ["ru"] = new("МБ", "ГБ", "ТБ"),
        ["ar"] = new("ميغابايت", "غيغابايت", "تيرابايت"),
    };

    /// <summary>Einheiten einer Kultur (nach der Sprache, ohne Region).</summary>
    public static Names For(CultureInfo culture) =>
        ByLanguage.TryGetValue(culture.TwoLetterISOLanguageName, out var names) ? names : Latin;

    /// <summary>Einheiten der Oberflächensprache (<see cref="UiLanguage.FormatCulture"/>).</summary>
    public static Names Current => For(UiLanguage.FormatCulture);
}
