using System.Collections.Concurrent;
using System.Globalization;
using Isolarium.Core.Resources;
using Jeffijoe.MessageFormat;

namespace Isolarium.Core.Localization;

/// <summary>
/// Setzt Texte mit Platzhaltern im ICU-MessageFormat zusammen, z. B.
/// <c>{count, plural, one {# Checkpoint} other {# Checkpoints}}</c> oder <c>VM „{name}“ löschen</c>.
/// Die Pluralregeln stammen aus CLDR (Bibliothek MessageFormat) und richten sich nach der
/// Oberflächensprache (<see cref="CultureInfo.CurrentUICulture"/>), Zahlen nach <see cref="CultureInfo.CurrentCulture"/>.
/// Texte ohne Platzhalter werden direkt aus der Ressourcenklasse gelesen, nicht über diese Klasse.
/// Übernommen aus StudyScope (gleicher Urheber, Apache 2.0).
/// </summary>
public static class Loc
{
    // Ein Formatierer je Sprache; MessageFormatter speichert die zerlegten Muster zwischen.
    // Die Bibliothek sagt nichts über Thread-Sicherheit, daher wird je Instanz gesperrt.
    private static readonly ConcurrentDictionary<string, MessageFormatter> Formatters = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Setzt die Werte in das Muster ein. Namen ohne Wert bleiben als Fehler sichtbar (Ausnahme der Bibliothek).</summary>
    public static string Format(string pattern, params (string Name, object? Value)[] args)
    {
        var values = new Dictionary<string, object?>(args.Length, StringComparer.Ordinal);
        foreach (var (name, value) in args)
            values[name] = value;
        return Format(pattern, values);
    }

    /// <summary>Wie <see cref="Format(string, ValueTuple{string, object}[])"/>, mit Werten als Wörterbuch.</summary>
    public static string Format(string pattern, IReadOnlyDictionary<string, object?> values)
    {
        if (string.IsNullOrEmpty(pattern))
            return string.Empty;

        var culture = PluralCulture(CultureInfo.CurrentUICulture);
        var formatter = Formatters.GetOrAdd(culture.Name, _ => new MessageFormatter(culture: culture));
        lock (formatter)
            return formatter.FormatMessage(pattern, values);
    }

    /// <summary>
    /// Aufzählung für die Anzeige (VM-Namen, Laufwerke, Sprachen) mit dem Trenner der Oberflächensprache
    /// (<c>CoreStrings.Common_ListSeparator</c>: „, “, Arabisch „، “). In rechts-nach-links-Oberflächen und bei Einträgen
    /// mit rechts-nach-links-Zeichen wird jeder Eintrag isoliert (U+2068 … U+2069), sonst würfelt die Bidi-Darstellung
    /// die Namen durcheinander. Links-nach-rechts-Texte ohne solche Zeichen bleiben unverändert. Nur für Anzeigen.
    /// </summary>
    public static string List(IEnumerable<string?> items)
    {
        var list = items.Where(i => !string.IsNullOrEmpty(i)).Select(i => i!).ToList();
        var isolate = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft || list.Any(ContainsRightToLeft);
        return string.Join(CoreStrings.Common_ListSeparator, isolate ? list.Select(i => "⁨" + i + "⁩") : list);
    }

    private static bool ContainsRightToLeft(string text)
    {
        foreach (var c in text)
            if (c is >= '֐' and <= 'ࣿ' or >= 'יִ' and <= '﷿' or >= 'ﹰ' and <= '﻿')
                return true;
        return false;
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
