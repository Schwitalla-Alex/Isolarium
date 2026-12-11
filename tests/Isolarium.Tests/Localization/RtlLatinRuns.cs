using System.Text;

namespace Isolarium.Tests.Localization;

/// <summary>
/// Lateinische Ausdrücke in rechts-nach-links-Texten (Arabisch), die mit einem schwachen oder neutralen Zeichen beginnen
/// oder enden („.wsb“, „C:\“, „D:“): Ohne Marke wandert das Randzeichen im Bidi-Algorithmus auf die andere Seite
/// („(wsb.)“). WPF kennt die Isolates U+2066…U+2069 nicht, deshalb steht dort eine LRM-Marke (U+200E) direkt davor bzw.
/// dahinter. Geprüft wird nur Literaltext, nicht die ICU-Syntax; Platzhalterwerte isoliert die App selbst (Loc.Format).
/// <see cref="Mark"/> setzt die fehlenden Marken (Einspielskript der Übersetzungen), <see cref="ResourceTests"/> verlangt
/// <c>Mark(text) == text</c>.
/// </summary>
public static class RtlLatinRuns
{
    private const char Lrm = '\u200E';
    private const string LeadingPunctuation = "(«[“\"";
    private const string TrailingPunctuation = ")»]”\".,،؛؟!;:";

    /// <summary>Setzt die fehlenden LRM-Marken im Literaltext eines ICU-Musters.</summary>
    public static string Mark(string pattern)
    {
        var result = new StringBuilder(pattern.Length + 8);
        var i = 0;
        CopyText(pattern, ref i, result, nested: false);
        return result.ToString();
    }

    private static void CopyText(string s, ref int i, StringBuilder result, bool nested)
    {
        var literal = new StringBuilder();
        while (i < s.Length)
        {
            var c = s[i];
            if (c == '\'' && i + 1 < s.Length && s[i + 1] is '{' or '}' or '#' or '|')
            {
                var end = s.IndexOf('\'', i + 1);
                var stop = end < 0 ? s.Length : end + 1;
                Flush(literal, result);
                result.Append(s, i, stop - i);
                i = stop;
                continue;
            }
            if (c == '{')
            {
                Flush(literal, result);
                CopyArgument(s, ref i, result);
                continue;
            }
            if (c == '}' && nested)
                break;
            if (c == '#' && nested)
            {
                Flush(literal, result);
                result.Append(c);
                i++;
                continue;
            }
            literal.Append(c);
            i++;
        }
        Flush(literal, result);
    }

    private static void CopyArgument(string s, ref int i, StringBuilder result)
    {
        // „{name}“ oder „{name, plural|select, sel {…} sel {…}}“
        var start = i;
        var close = s.IndexOf('}', i);
        var comma = s.IndexOf(',', i);
        if (comma < 0 || (close >= 0 && close < comma))
        {
            var stop = close < 0 ? s.Length : close + 1;
            result.Append(s, start, stop - start);
            i = stop;
            return;
        }
        var typeEnd = s.IndexOf(',', comma + 1);
        var type = s[(comma + 1)..(typeEnd < 0 ? s.Length : typeEnd)].Trim();
        if (type is not ("plural" or "select" or "selectordinal") || typeEnd < 0)
        {
            var stop = close < 0 ? s.Length : close + 1;
            result.Append(s, start, stop - start);
            i = stop;
            return;
        }
        i = typeEnd + 1;
        result.Append(s, start, i - start);
        while (i < s.Length)
        {
            var open = s.IndexOf('{', i);
            var end = s.IndexOf('}', i);
            if (end >= 0 && (open < 0 || end < open))
            {
                result.Append(s, i, end + 1 - i);
                i = end + 1;
                return;
            }
            if (open < 0)
            {
                result.Append(s, i, s.Length - i);
                i = s.Length;
                return;
            }
            result.Append(s, i, open + 1 - i);   // Auswahlwert samt „{“
            i = open + 1;
            CopyText(s, ref i, result, nested: true);
            if (i < s.Length)
            {
                result.Append('}');
                i++;
            }
        }
    }

    private static void Flush(StringBuilder literal, StringBuilder result)
    {
        if (literal.Length == 0)
            return;
        result.Append(MarkLiteral(literal.ToString()));
        literal.Clear();
    }

    /// <summary>Marken in einem Stück Literaltext (ohne ICU-Syntax).</summary>
    internal static string MarkLiteral(string text)
    {
        var result = new StringBuilder(text.Length + 4);
        var i = 0;
        var previousLatin = false;
        var openLatinParen = false;
        while (i < text.Length)
        {
            if (char.IsWhiteSpace(text[i]))
            {
                result.Append(text[i++]);
                continue;
            }
            if (TagLength(text, i) is > 0 and var tag)
            {
                // Auszeichnung wie <b> … </b> gehört nicht zum Ausdruck
                result.Append(text, i, tag);
                i += tag;
                previousLatin = openLatinParen = false;
                continue;
            }
            var start = i;
            while (i < text.Length && !char.IsWhiteSpace(text[i]) && TagLength(text, i) == 0)
                i++;
            var token = text[start..i];
            var marked = MarkToken(token);
            var latin = IsLatinToken(token);
            if (latin)
            {
                // „Disk2vhd (winget)“: Die öffnende Klammer steht zwischen lateinischen Zeichen und läuft links nach rechts,
                // die schließende am Ende aber rechts nach links (WPF kennt die Klammerpaare von Unicode nicht) – eine LRM
                // hinter „)“ hält sie beim lateinischen Ausdruck.
                var open = token.IndexOf('(');
                if (open >= 0 && (open > 0 && char.IsLetterOrDigit(token[open - 1]) || open == token.TakeWhile(c => c == Lrm).Count() && previousLatin))
                    openLatinParen = true;
                var close = marked.LastIndexOf(')');
                if (openLatinParen && close > marked.IndexOf('('))
                {
                    if (close + 1 >= marked.Length || marked[close + 1] != Lrm)
                        marked = marked.Insert(close + 1, Lrm.ToString());
                    openLatinParen = false;
                }
            }
            else
                openLatinParen = false;
            previousLatin = latin;
            result.Append(marked);
        }
        return result.ToString();
    }

    private static bool IsLatinToken(string token) => token.Any(IsAsciiLetter) && !token.Any(IsRightToLeftLetter);

    /// <summary>Geschützter Bindestrich: kein Umbruch in „Compare‑VM“ (sonst stehen die Hälften in RTL-Zeilen falsch).</summary>
    private const char NonBreakingHyphen = '‑';

    private static string MarkToken(string token)
    {
        if (!token.Any(IsAsciiLetter) || token.Any(IsRightToLeftLetter))
            return token;
        token = string.Concat(token.Select((c, i) =>
            c == '-' && i > 0 && i < token.Length - 1 && char.IsLetterOrDigit(token[i - 1]) && char.IsLetterOrDigit(token[i + 1]) ? NonBreakingHyphen : c));
        var a = 0;
        var b = token.Length;
        while (a < b && (LeadingPunctuation.Contains(token[a]) || token[a] == Lrm)) a++;
        while (b > a && (TrailingPunctuation.Contains(token[b - 1]) || token[b - 1] == Lrm)) b--;
        // Laufwerk „C:“ bzw. „C:\“: der Doppelpunkt gehört zum Ausdruck
        if (b < token.Length && token[b] == ':' && b - a == 1 && IsAsciiLetter(token[a]))
            b++;
        if (a >= b)
            return token;
        var core = token[a..b];
        var before = token[..a];
        var after = token[b..];
        var needsStart = !char.IsLetterOrDigit(core[0]) && !(before.Length > 0 && before[^1] == Lrm);
        var needsEnd = !char.IsLetterOrDigit(core[^1]) && !(after.Length > 0 && after[0] == Lrm);
        if (!needsStart && !needsEnd)
            return token;
        return before + (needsStart ? Lrm.ToString() : "") + core + (needsEnd ? Lrm.ToString() : "") + after;
    }

    /// <summary>Länge eines Tags „&lt;b&gt;“ bzw. „&lt;/b&gt;“ an der Stelle, sonst 0.</summary>
    private static int TagLength(string text, int i)
    {
        if (text[i] != '<')
            return 0;
        var j = i + 1;
        if (j < text.Length && text[j] == '/') j++;
        var nameStart = j;
        while (j < text.Length && IsAsciiLetter(text[j])) j++;
        return j > nameStart && j < text.Length && text[j] == '>' ? j - i + 1 : 0;
    }

    private static bool IsAsciiLetter(char c) => c is >= 'A' and <= 'Z' or >= 'a' and <= 'z';

    // Nur Buchstaben: Satzzeichen wie „،“ oder „؛“ am Ausdruck machen ihn nicht arabisch.
    private static bool IsRightToLeftLetter(char c) =>
        char.IsLetter(c) && c is >= '\u0590' and <= '\u08FF' or >= '\uFB1D' and <= '\uFDFF' or >= '\uFE70' and <= '\uFEFE';
}
