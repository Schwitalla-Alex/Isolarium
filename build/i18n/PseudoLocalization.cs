// Pseudosprache „qps-ploc“ für Oberflächenprüfungen (nur mit -p:IsolariumPseudo=true, nie im Release).
//
// Aus jedem englischen Text <Satz>.en.resx entsteht unter obj/ ein <Satz>.qps-ploc.resx: Buchstaben mit Akzenten
// („Ñéŵ ṽîŕţûåļ ɱåçĥîñé“), in eckigen Klammern und um mindestens 40 % verlängert. So fallen auf einen Blick auf:
// fest verdrahtete Texte (ohne Akzente), abgeschnittene Texte (fehlende „]“) und zu knapp bemessene Felder.
// Platzhalter, Auswahlwerte (one, other, usb …) und gequotete Teile des ICU-MessageFormat bleiben unverändert.
//
// Die Klasse PseudoText ist auch Teil der Tests (Isolarium.Tests linkt diese Datei mit ISOLARIUM_PSEUDO_TEXT_ONLY);
// die Build-Aufgabe darunter braucht MSBuild und wird dort ausgeblendet.
#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
#if !ISOLARIUM_PSEUDO_TEXT_ONLY
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;
#endif

public static class PseudoText
{
    /// <summary>Kulturname der Pseudosprache (Windows-Pseudolokalisierung).</summary>
    public const string CultureName = "qps-ploc";

    /// <summary>Verlängerung gegenüber dem Original (mindestens).</summary>
    public const double Expansion = 0.4;

    private const string Lower = "åƀçðéƒĝĥîĵķļɱñöþǫŕšţûṽŵẋýž";
    private const string Upper = "ÅƁÇÐÉƑĜĤÎĴĶĻṀÑÖÞǪŔŠŢÛṼŴẊÝŽ";
    private const char Padding = '·';

    /// <summary>
    /// Wandelt einen Text (ICU-MessageFormat) in die Pseudosprache um. Texte ohne Buchstaben (Trenner wie „, “) und
    /// Adressen bleiben unverändert.
    /// </summary>
    public static string Transform(string pattern)
    {
        if (string.IsNullOrEmpty(pattern) || !pattern.Any(char.IsLetter) || pattern.Contains("://"))
            return pattern;

        var sb = new StringBuilder(pattern.Length * 2);
        sb.Append('[');
        var i = 0;
        Text(pattern, ref i, sb, nested: false);
        if (i < pattern.Length)
            sb.Append(pattern, i, pattern.Length - i); // unausgeglichene „}“: Rest unverändert

        var padding = Math.Max(1, (int)Math.Ceiling(pattern.Length * (1 + Expansion)) - sb.Length - 1);
        sb.Append(Padding, padding);
        sb.Append(']');
        return sb.ToString();
    }

    private static char Map(char c)
    {
        if (c >= 'a' && c <= 'z') return Lower[c - 'a'];
        if (c >= 'A' && c <= 'Z') return Upper[c - 'A'];
        return c;
    }

    /// <summary>Text bis zum Ende bzw. (verschachtelt) bis zur schließenden „}“, die nicht mitgelesen wird.</summary>
    private static void Text(string s, ref int i, StringBuilder sb, bool nested)
    {
        while (i < s.Length)
        {
            var c = s[i];
            if (c == '\'')
            {
                if (i + 1 < s.Length && s[i + 1] == '\'')
                {
                    sb.Append("''");
                    i += 2;
                    continue;
                }
                if (i + 1 < s.Length && (s[i + 1] is '{' or '}' or '#' or '|'))
                {
                    var end = s.IndexOf('\'', i + 1);
                    end = end < 0 ? s.Length : end + 1;
                    sb.Append(s, i, end - i);
                    i = end;
                    continue;
                }
                sb.Append(c);
                i++;
                continue;
            }
            if (c == '{')
            {
                Argument(s, ref i, sb);
                continue;
            }
            if (c == '}')
            {
                if (nested) return;
                sb.Append(c);
                i++;
                continue;
            }
            sb.Append(Map(c));
            i++;
        }
    }

    /// <summary>Platzhalter ab „{“: Name und Art unverändert; bei plural/select/selectordinal die Zweige umwandeln.</summary>
    private static void Argument(string s, ref int i, StringBuilder sb)
    {
        var start = i;
        var firstComma = IndexOfAny(s, i + 1, ',', '}');
        if (firstComma < 0 || s[firstComma] == '}')
        {
            CopyBalanced(s, ref i, sb);
            return;
        }

        var secondStop = IndexOfAny(s, firstComma + 1, ',', '}');
        var type = secondStop < 0 ? "" : s.Substring(firstComma + 1, secondStop - firstComma - 1).Trim();
        if (secondStop < 0 || s[secondStop] != ',' || type is not ("plural" or "select" or "selectordinal"))
        {
            i = start;
            CopyBalanced(s, ref i, sb);
            return;
        }

        sb.Append(s, start, secondStop + 1 - start);
        i = secondStop + 1;
        while (i < s.Length)
        {
            while (i < s.Length && char.IsWhiteSpace(s[i])) sb.Append(s[i++]);
            if (i >= s.Length) return;
            if (s[i] == '}')
            {
                sb.Append('}');
                i++;
                return;
            }

            // Auswahlwert (one, other, =0, offset:1, usb …) unverändert
            while (i < s.Length && !char.IsWhiteSpace(s[i]) && s[i] != '{' && s[i] != '}') sb.Append(s[i++]);
            while (i < s.Length && char.IsWhiteSpace(s[i])) sb.Append(s[i++]);
            if (i < s.Length && s[i] == '{')
            {
                sb.Append('{');
                i++;
                Text(s, ref i, sb, nested: true);
                if (i < s.Length && s[i] == '}')
                {
                    sb.Append('}');
                    i++;
                }
            }
        }
    }

    private static int IndexOfAny(string s, int from, char a, char b)
    {
        for (var k = from; k < s.Length; k++)
            if (s[k] == a || s[k] == b)
                return k;
        return -1;
    }

    private static void CopyBalanced(string s, ref int i, StringBuilder sb)
    {
        var depth = 0;
        while (i < s.Length)
        {
            var c = s[i++];
            sb.Append(c);
            if (c == '{') depth++;
            else if (c == '}' && --depth == 0) return;
        }
    }

    /// <summary>Pseudo-Fassung einer englischen .resx: jeder Text umgewandelt, Kommentare und Kopf bleiben.</summary>
    public static XDocument TransformResx(XDocument english)
    {
        var result = new XDocument(english);
        foreach (var value in result.Root!.Elements("data")
                     .Where(d => d.Attribute("type") == null && d.Attribute("mimetype") == null)
                     .Select(d => d.Element("value"))
                     .Where(v => v != null))
            value!.Value = Transform(value.Value);
        return result;
    }
}

#if !ISOLARIUM_PSEUDO_TEXT_ONLY
public class CreatePseudoResources : Task
{
    /// <summary>Englische Übersetzungen (&lt;Satz&gt;.en.resx) mit ihren Metadaten.</summary>
    [Required] public ITaskItem[] EnglishResources { get; set; } = Array.Empty<ITaskItem>();
    [Required] public string OutputDirectory { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;

    [Output] public ITaskItem[] Created { get; set; } = Array.Empty<ITaskItem>();

    public override bool Execute()
    {
        var created = new List<ITaskItem>();
        foreach (var item in EnglishResources)
        {
            var path = item.GetMetadata("FullPath");
            var stem = Path.GetFileNameWithoutExtension(path);
            if (!stem.EndsWith(".en", StringComparison.OrdinalIgnoreCase) || !File.Exists(path)) continue;
            var name = stem.Substring(0, stem.Length - 3);

            XDocument pseudo;
            try
            {
                pseudo = PseudoText.TransformResx(XDocument.Load(path));
            }
            catch (Exception ex)
            {
                Log.LogError("Isolarium Pseudosprache: {0} konnte nicht umgewandelt werden: {1}", path, ex.Message);
                return false;
            }

            var target = Path.Combine(OutputDirectory, Path.GetFileName(Path.GetDirectoryName(path)!), name + "." + PseudoText.CultureName + ".resx");
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            var text = pseudo.Declaration + Environment.NewLine + pseudo.ToString();
            if (!File.Exists(target) || File.ReadAllText(target, Encoding.UTF8) != text)
                File.WriteAllText(target, text, new UTF8Encoding(false));

            var output = new TaskItem(target);
            item.CopyMetadataTo(output);
            output.SetMetadata("Culture", PseudoText.CultureName);
            output.SetMetadata("WithCulture", "true");
            var manifest = item.GetMetadata("ManifestResourceName");
            if (manifest.EndsWith(".en", StringComparison.OrdinalIgnoreCase))
                output.SetMetadata("ManifestResourceName", manifest.Substring(0, manifest.Length - 3) + "." + PseudoText.CultureName);
            created.Add(output);
        }

        if (created.Count > 0)
            Log.LogMessage(MessageImportance.High, "Isolarium Pseudosprache: {0} – {1} Textsätze als {2}", ProjectName, created.Count, PseudoText.CultureName);
        Created = created.ToArray();
        return !Log.HasLoggedErrors;
    }
}
#endif
