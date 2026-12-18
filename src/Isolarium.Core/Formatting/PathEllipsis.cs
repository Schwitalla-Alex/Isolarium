namespace Isolarium.Core.Formatting;

/// <summary>
/// Kürzt einen Pfad für eine einzeilige Anzeige: zuerst in der Mitte („C:\Users\…\Shares\TEST-Projects“) – Laufwerk und
/// letzte Ordner bleiben lesbar –, und nur wenn selbst „Laufwerk\…\letzter Ordner“ nicht passt, am Ende („…“). Der Anfang
/// eines Pfads wird nie abgeschnitten. Die Breite misst der Aufrufer (in der Oberfläche mit der Schrift des Textblocks),
/// die Funktion bleibt so ohne WPF testbar.
/// </summary>
public static class PathEllipsis
{
    public const string Ellipsis = "…";

    /// <summary>
    /// Nur für die Anzeige: Enthält der Pfad Schrift von rechts nach links (z. B. arabische Ordnernamen), bekommt jeder
    /// Trenner „\“ bzw. „/“ beidseitig eine LEFT-TO-RIGHT MARK. Sonst sortiert Windows die Ordner samt Trennern als
    /// rechts-nach-links-Folge um: Zwischen zwei arabischen Ordnern ist der Trenner selbst rechts nach links, und
    /// „C:\مجلد\ملف“ erscheint als „C:\ملف\مجلد“, obwohl der Pfad links nach rechts steht.
    /// Tooltip, Screenreader und Kopieren nutzen den unveränderten Pfad.
    /// </summary>
    public static string KeepSegmentOrder(string? text)
    {
        if (string.IsNullOrEmpty(text) || !text.Any(IsRightToLeft))
            return text ?? "";
        return text.Replace("\\", "\u200E\\\u200E").Replace("/", "\u200E/\u200E");
    }

    /// <summary>Hebräisch, Arabisch, Syrisch, Thaana, N'Ko und die arabischen Darstellungsformen.</summary>
    private static bool IsRightToLeft(char c) =>
        c is >= '\u0590' and <= '\u08FF' or >= '\uFB1D' and <= '\uFDFF' or >= '\uFE70' and <= '\uFEFC';

    /// <summary>
    /// Liefert <paramref name="path"/> unverändert, wenn er in <paramref name="maxWidth"/> passt, sonst die längste
    /// gekürzte Form, die passt (mindestens das Auslassungszeichen).
    /// </summary>
    public static string Shorten(string? path, Func<string, double> measure, double maxWidth)
    {
        ArgumentNullException.ThrowIfNull(measure);
        if (string.IsNullOrEmpty(path) || double.IsInfinity(maxWidth) || double.IsNaN(maxWidth) || measure(path) <= maxWidth)
            return path ?? "";

        var separator = path.Contains('\\') ? '\\' : '/';
        var (root, segments) = Split(path, separator);

        // In der Mitte kürzen: Anfang + „…“ + möglichst viele der letzten Ordner
        if (segments.Count >= 2)
        {
            for (var keep = segments.Count - 1; keep >= 1; keep--)
            {
                var candidate = root + Ellipsis + separator + string.Join(separator, segments.Skip(segments.Count - keep));
                if (measure(candidate) <= maxWidth)
                    return candidate;
            }
        }

        // Am Ende kürzen: so viele Zeichen vom Anfang wie möglich, dann „…“
        var best = Ellipsis;
        int low = 0, high = path.Length;
        while (low <= high)
        {
            var mid = (low + high) / 2;
            var candidate = path[..mid].TrimEnd() + Ellipsis;
            if (measure(candidate) <= maxWidth)
            {
                best = candidate;
                low = mid + 1;
            }
            else
            {
                high = mid - 1;
            }
        }
        return best;
    }

    /// <summary>
    /// Anfang (Laufwerk „C:\“, Freigabe „\\server\freigabe\“ oder Umgebungsvariable „%LOCALAPPDATA%\“) und die übrigen
    /// Teile. Ein abschließender Trenner bleibt am letzten Teil.
    /// </summary>
    private static (string Root, List<string> Segments) Split(string path, char separator)
    {
        var parts = path.Split(separator).ToList();
        var rootCount = path.StartsWith(new string(separator, 2), StringComparison.Ordinal) ? 4 : 1;   // "", "", server, freigabe
        rootCount = Math.Min(rootCount, Math.Max(parts.Count - 1, 0));
        var root = string.Join(separator, parts.Take(rootCount)) + (rootCount > 0 ? separator.ToString() : "");
        var segments = parts.Skip(rootCount).ToList();
        if (segments.Count > 1 && segments[^1].Length == 0)
        {
            segments.RemoveAt(segments.Count - 1);
            segments[^1] += separator;
        }
        return (root, segments);
    }
}
