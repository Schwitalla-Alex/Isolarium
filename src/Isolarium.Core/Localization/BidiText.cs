using System.Globalization;

namespace Isolarium.Core.Localization;

/// <summary>
/// Gemischte Schreibrichtungen in Anzeigetexten (Arabisch mit Pfaden, VM-Namen, Befehlen). WPF kennt die Unicode-Isolates
/// U+2066…U+2069 nicht (geprüft: sie bleiben ohne Wirkung, ein Pfad mit „\“ am Ende oder ein Name mit „(2)“ wird
/// zerrissen). Wirksam sind nur die Marken LRM (U+200E) und RLM (U+200F). <see cref="Isolate"/> bildet damit ein Isolat
/// nach: außen die Marke der Absatzrichtung (so sehen die Nachbarn eine starke Richtung, die zum Satz passt), innen die
/// Marke der Richtung des Werts (so bleiben Klammern, „\“ und Punkte am Rand des Werts bei ihm).
/// </summary>
public static class BidiText
{
    /// <summary>LEFT-TO-RIGHT MARK.</summary>
    public const char Lrm = '‎';

    /// <summary>RIGHT-TO-LEFT MARK.</summary>
    public const char Rlm = '‏';

    /// <summary>Die Oberflächensprache läuft von rechts nach links (Arabisch).</summary>
    public static bool IsRightToLeftUi => CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft;

    /// <summary>
    /// Isoliert einen Wert für die Anzeige in einem Absatz der Oberflächensprache. In links-nach-rechts-Oberflächen bleibt
    /// ein Wert ohne rechts-nach-links-Zeichen unverändert. Nur für Anzeigen – nie für Namen, die in Hyper-V, Dateien oder
    /// .wsb-Profile gelangen.
    /// </summary>
    public static string Isolate(string? text) => Isolate(text, IsRightToLeftUi);

    /// <summary>Wie <see cref="Isolate(string?)"/> mit ausdrücklicher Absatzrichtung.</summary>
    public static string Isolate(string? text, bool rightToLeftParagraph)
    {
        if (string.IsNullOrEmpty(text))
            return text ?? string.Empty;
        // Ohne starkes Zeichen (Zahlen, Uhrzeit, „–“) zusammenhalten wie links-nach-rechts-Text
        var contentRtl = FirstStrongIsRightToLeft(text) ?? false;
        if (!rightToLeftParagraph && !contentRtl)
            return text;
        var outer = rightToLeftParagraph ? Rlm : Lrm;
        var inner = contentRtl ? Rlm : Lrm;
        return outer == inner ? $"{outer}{text}{outer}" : $"{outer}{inner}{text}{inner}{outer}";
    }

    /// <summary>Richtung des ersten starken Zeichens: true = rechts nach links, false = links nach rechts, null = keins.</summary>
    public static bool? FirstStrongIsRightToLeft(string text)
    {
        foreach (var c in text)
        {
            if (IsRightToLeftChar(c) || c == Rlm)
                return true;
            if (c == Lrm || char.IsLetter(c))
                return false;
        }
        return null;
    }

    /// <summary>Enthält Zeichen einer rechts-nach-links-Schrift (Hebräisch, Arabisch und deren Darstellungsformen).</summary>
    public static bool ContainsRightToLeft(string? text) => text != null && text.Any(IsRightToLeftChar);

    /// <summary>Buchstabe einer rechts-nach-links-Schrift (ohne arabisch-indische Ziffern und die arabischen Dezimal- und Tausendertrenner ٫ ٬ – die sind im Bidi-Algorithmus schwach; „1٫0 TB“ bleibt so eine Einheit von links nach rechts).</summary>
    public static bool IsRightToLeftChar(char c) =>
        c is (>= '\u0590' and <= '\u08FF' or >= '\uFB1D' and <= '\uFDFF' or >= '\uFE70' and <= '\uFEFE')
            and not (>= '\u0660' and <= '\u066C' or >= '\u06F0' and <= '\u06F9');

    /// <summary>Entfernt die Richtungsmarken (z. B. bevor ein angezeigter Text weiterverwendet wird).</summary>
    public static string RemoveMarks(string? text) =>
        string.IsNullOrEmpty(text) ? text ?? string.Empty : text.Replace(Lrm.ToString(), "").Replace(Rlm.ToString(), "");
}
