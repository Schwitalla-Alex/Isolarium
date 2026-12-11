using System.Collections.Concurrent;
using System.Globalization;
using System.Text.RegularExpressions;
using Isolarium.Core.Resources;
using Jeffijoe.MessageFormat;

namespace Isolarium.Core.Localization;

/// <summary>
/// Setzt Texte mit Platzhaltern im ICU-MessageFormat zusammen, z. B.
/// <c>{count, plural, one {# Checkpoint} other {# Checkpoints}}</c> oder <c>VM „{name}“ löschen</c>.
/// Die Pluralregeln stammen aus CLDR (Bibliothek MessageFormat) und richten sich nach der
/// Oberflächensprache (<see cref="CultureInfo.CurrentUICulture"/>), Zahlen ebenso (Arabisch mit <see cref="UiLanguage.WithLatinDigitSymbols"/>).
/// Texte ohne Platzhalter werden direkt aus der Ressourcenklasse gelesen, nicht über diese Klasse.
/// Übernommen aus StudyScope (gleicher Urheber, Apache 2.0).
/// </summary>
public static class Loc
{
    // Ein Formatierer je Sprache; MessageFormatter speichert die zerlegten Muster zwischen.
    // Die Bibliothek sagt nichts über Thread-Sicherheit, daher wird je Instanz gesperrt.
    private static readonly ConcurrentDictionary<string, MessageFormatter> Formatters = new(StringComparer.OrdinalIgnoreCase);

    // Argumente, die als Auswahl dienen ({x, select, …}, {n, plural, …}) – ihre Werte dürfen keine Marken bekommen
    private static readonly Regex ChoiceArgument = new(@"\{\s*(\w+)\s*,\s*(?:select|plural|selectordinal)\b", RegexOptions.Compiled);

    /// <summary>
    /// Setzt die Werte in das Muster ein. Namen ohne Wert bleiben als Fehler sichtbar (Ausnahme der Bibliothek).
    /// Nur für Anzeigen: Texte als Werte (Namen, Pfade, Befehle) werden in rechts-nach-links-Oberflächen – und bei Werten
    /// mit rechts-nach-links-Zeichen – mit <see cref="BidiText.Isolate(string?)"/> isoliert, damit ein Pfad mit „\“ am
    /// Ende oder ein Name mit „(2)“ im arabischen Satz zusammenbleibt. Für Namen, die Isolarium außerhalb der App
    /// speichert (Checkpoint-Name, Ordner auf dem Desktop der Sandbox), <see cref="FormatName"/> verwenden.
    /// </summary>
    public static string Format(string pattern, params (string Name, object? Value)[] args) =>
        Format(pattern, ToDictionary(args));

    /// <summary>Wie <see cref="Format(string, ValueTuple{string, object}[])"/>, mit Werten als Wörterbuch.</summary>
    public static string Format(string pattern, IReadOnlyDictionary<string, object?> values) =>
        FormatCore(pattern, IsolateTexts(pattern, values));

    /// <summary>
    /// Wie <see cref="Format(string, ValueTuple{string, object}[])"/>, aber ohne Richtungsmarken: für Namen, die in Hyper-V,
    /// in Dateien oder in .wsb-Profilen landen und dort keine unsichtbaren Zeichen tragen dürfen. Entfernt auch Marken, die
    /// schon in den Werten stehen (arabische Datumsformate von .NET enthalten U+200F).
    /// </summary>
    public static string FormatName(string pattern, params (string Name, object? Value)[] args) =>
        BidiText.RemoveMarks(FormatCore(pattern, ToDictionary(args)));

    private static Dictionary<string, object?> ToDictionary((string Name, object? Value)[] args)
    {
        var values = new Dictionary<string, object?>(args.Length, StringComparer.Ordinal);
        foreach (var (name, value) in args)
            values[name] = value;
        return values;
    }

    private static IReadOnlyDictionary<string, object?> IsolateTexts(string pattern, IReadOnlyDictionary<string, object?> values)
    {
        if (string.IsNullOrEmpty(pattern) || values.Count == 0)
            return values;
        var rtl = BidiText.IsRightToLeftUi;
        if (!rtl && !values.Values.Any(v => v is string s && BidiText.ContainsRightToLeft(s)))
            return values;
        var choices = ChoiceArgument.Matches(pattern).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);
        var result = new Dictionary<string, object?>(values.Count, StringComparer.Ordinal);
        foreach (var (name, value) in values)
            result[name] = value is string text && !choices.Contains(name) ? BidiText.Isolate(text, rtl) : value;
        return result;
    }

    private static string FormatCore(string pattern, IReadOnlyDictionary<string, object?> values)
    {
        if (string.IsNullOrEmpty(pattern))
            return string.Empty;

        var culture = UiLanguage.WithLatinDigitSymbols(PluralCulture(CultureInfo.CurrentUICulture));
        var formatter = Formatters.GetOrAdd(culture.Name, _ => new MessageFormatter(culture: culture));
        lock (formatter)
            return formatter.FormatMessage(pattern, values);
    }

    /// <summary>
    /// Aufzählung für die Anzeige (VM-Namen, Laufwerke, Sprachen) mit dem Trenner der Oberflächensprache
    /// (<c>CoreStrings.Common_ListSeparator</c>: „, “, Arabisch „، “). In rechts-nach-links-Oberflächen und bei Einträgen
    /// mit rechts-nach-links-Zeichen wird jeder Eintrag isoliert (<see cref="BidiText.Isolate(string?, bool)"/>), sonst
    /// würfelt die Bidi-Darstellung die Namen durcheinander. Links-nach-rechts-Texte ohne solche Zeichen bleiben
    /// unverändert. Nur für Anzeigen.
    /// </summary>
    public static string List(IEnumerable<string?> items)
    {
        var list = items.Where(i => !string.IsNullOrEmpty(i)).Select(i => i!).ToList();
        var rtl = BidiText.IsRightToLeftUi;
        var isolate = rtl || list.Any(BidiText.ContainsRightToLeft);
        return string.Join(CoreStrings.Common_ListSeparator, isolate ? list.Select(i => BidiText.Isolate(i, rtl)) : list);
    }

    /// <summary>
    /// Kultur für die Pluralregeln. Neutrales „pt“ ist (wie in StudyScope) europäisches Portugiesisch;
    /// CLDR führt unter „pt“ aber die brasilianischen Regeln (0 → one), daher gelten die von pt-PT.
    /// </summary>
    public static CultureInfo PluralCulture(CultureInfo culture) =>
        culture.Name.Equals("pt", StringComparison.OrdinalIgnoreCase) ? CultureInfo.GetCultureInfo("pt-PT")
        // Pseudosprache: Texte stammen aus dem Englischen, also englische Mehrzahlregeln.
        : culture.Name.Equals(UiLanguage.PseudoLanguage, StringComparison.OrdinalIgnoreCase) ? CultureInfo.GetCultureInfo("en")
        : culture;
}
