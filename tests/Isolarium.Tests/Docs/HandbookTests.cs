using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Isolarium.Tests.Docs;

/// <summary>
/// Benutzerhandbuch (docs/handbuch): Jede Sprachfassung hat dieselben Kapitel und Bilder wie die deutsche
/// Ausgangsfassung, jeder Verweis auf ein Kapitel hat ein Ziel, und Namen von Menüs, Knöpfen und Feldern stehen
/// genau so im Handbuch wie in der Oberfläche der Sprache. Dieselbe Strukturprüfung macht scripts\New-Handbuch.ps1
/// vor dem Bauen.
/// </summary>
public class HandbookTests
{
    private static readonly string Book = Path.Combine(RepositoryRoot.Path, "docs", "handbuch");

    /// <summary>Alle Sprachfassungen (Ordner mit sprache.json).</summary>
    public static TheoryData<string> Languages()
    {
        var data = new TheoryData<string>();
        foreach (var dir in Directory.GetDirectories(Book).Where(d => File.Exists(Path.Combine(d, "sprache.json"))).Order())
            data.Add(Path.GetFileName(dir));
        return data;
    }

    private static string[] ChapterNames(string lang) =>
        Directory.GetFiles(Path.Combine(Book, lang), "*.md").Select(Path.GetFileName).Order().ToArray()!;

    private static string ReadChapter(string lang, string name) => File.ReadAllText(Path.Combine(Book, lang, name));

    /// <summary>Zeilen außerhalb von Codeblöcken.</summary>
    private static IEnumerable<string> ProseLines(string text)
    {
        var inCode = false;
        foreach (var line in text.Split('\n'))
        {
            if (Regex.IsMatch(line, @"^\s*(```|~~~)")) { inCode = !inCode; continue; }
            if (!inCode) yield return line.TrimEnd('\r');
        }
    }

    private static readonly Regex ImageLink = new(@"!\[[^\]]*\]\(([^)\s]+)");

    [Fact]
    public void Deutsch_IstVorhanden() =>
        Assert.True(File.Exists(Path.Combine(Book, "de", "sprache.json")), "docs/handbuch/de/sprache.json fehlt.");

    [Theory]
    [MemberData(nameof(Languages))]
    public void Sprache_HatDieselbenKapitelWieDeutsch(string lang) =>
        Assert.Equal(ChapterNames("de"), ChapterNames(lang));

    [Theory]
    [MemberData(nameof(Languages))]
    public void Sprache_HatDieselbenBildnamenWieDeutsch_UndAlleBilderSindVorhanden(string lang)
    {
        HashSet<string> Names(string l) => ChapterNames(l)
            .SelectMany(n => ImageLink.Matches(ReadChapter(l, n)).Select(m => Path.GetFileName(m.Groups[1].Value)))
            .ToHashSet();

        Assert.Equal(Names("de").Order(), Names(lang).Order());
        foreach (var name in ChapterNames(lang))
            foreach (Match m in ImageLink.Matches(ReadChapter(lang, name)))
                Assert.True(File.Exists(Path.Combine(Book, lang, m.Groups[1].Value)), $"{lang}/{name}: Bild {m.Groups[1].Value} fehlt.");
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public void Sprache_VerweiseAufKapitelHabenEinZiel(string lang)
    {
        var anchors = new HashSet<string>();
        var links = new List<string>();
        foreach (var name in ChapterNames(lang))
            foreach (var line in ProseLines(ReadChapter(lang, name)))
            {
                var heading = Regex.Match(line, @"^#{1,6}\s+(.+?)\s*$");
                if (heading.Success)
                {
                    var explicitId = Regex.Match(heading.Groups[1].Value, @"\{#([^}\s]+)");
                    if (explicitId.Success) anchors.Add(explicitId.Groups[1].Value);
                    anchors.Add(HeadingId(heading.Groups[1].Value));
                }
                links.AddRange(Regex.Matches(line, @"\]\(#([^)\s]+)\)").Select(m => m.Groups[1].Value));
            }
        var missing = links.Distinct().Where(l => !anchors.Contains(l)).ToList();
        Assert.True(missing.Count == 0, $"{lang}: Verweise ohne Ziel: {string.Join(", ", missing)}");
    }

    /// <summary>
    /// Zahlen wie „25 Sprachen“ / „25 languages“ stimmen mit den Sprachen der App überein (Satellitenordner + Deutsch).
    /// Eine Angabe wie „und 23 weitere“ war missverständlich – das Handbuch nennt immer die Gesamtzahl.
    /// </summary>
    [Theory]
    [MemberData(nameof(Languages))]
    public void Sprache_NenntDieRichtigeZahlDerSprachen(string lang)
    {
        var count = Isolarium.Core.Localization.UiLanguage.AvailableCultures(AppContext.BaseDirectory, "Isolarium").Count;
        var wrong = ChapterNames(lang)
            .SelectMany(n => Regex.Matches(ReadChapter(lang, n), @"(\d+)\s+(?:weitere\w*\s+)?(?:Sprachen|languages|more)\b")
                .Select(m => (Chapter: n, Text: m.Value, Number: int.Parse(m.Groups[1].Value))))
            .Where(x => x.Number != count || x.Text.Contains("weitere") || x.Text.EndsWith("more"))
            .Select(x => $"{x.Chapter}: „{x.Text}“")
            .ToList();
        Assert.True(wrong.Count == 0, $"Erwartet {count} Sprachen: " + string.Join(", ", wrong));
    }

    /// <summary>
    /// Die Gesamtzahl der Sprachen steht in jeder Fassung in „Sprachen“ und in den häufigen Fragen – auch in Sprachen,
    /// deren Wort für „Sprachen“ der Test oben nicht kennt.
    /// </summary>
    [Theory]
    [MemberData(nameof(Languages))]
    public void Sprache_NenntDieZahlDerSprachenInSprachenUndFaq(string lang)
    {
        var count = Isolarium.Core.Localization.UiLanguage.AvailableCultures(AppContext.BaseDirectory, "Isolarium").Count;
        foreach (var name in new[] { "11-sprachen.md", "15-faq.md" })
            Assert.True(Regex.IsMatch(string.Join("\n", ProseLines(ReadChapter(lang, name))), $@"(?<!\d){count}(?!\d)"),
                $"{lang}/{name}: Die Zahl der Sprachen ({count}) fehlt.");
    }

    private static JsonElement Settings(string lang) =>
        JsonDocument.Parse(File.ReadAllText(Path.Combine(Book, lang, "sprache.json"))).RootElement.Clone();

    private static string? Setting(string lang, string key) =>
        Settings(lang).TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    /// <summary>
    /// Sprachen ohne eigene Bilder (kein Ordner images/&lt;Sprache&gt;) nehmen die Bilder einer anderen Sprache
    /// („images“ in sprache.json, die englischen) und sagen das am Anfang von Kapitel 1 im Abschnitt „Über dieses
    /// Handbuch“ mit dem Satz aus „imagesNotice“ (englische Oberfläche, rote Nummern helfen beim Zuordnen). Alle
    /// Bildverweise zeigen in den Ordner dieser Sprache oder nach images/alle.
    /// </summary>
    [Theory]
    [MemberData(nameof(Languages))]
    public void Sprache_OhneEigeneBilder_NimmtEnglischeBilderUndSagtDas(string lang)
    {
        var ownImages = Directory.Exists(Path.Combine(Book, "images", lang));
        var images = Setting(lang, "images") ?? lang;
        if (!ownImages)
            Assert.True(images != lang, $"{lang}: Es gibt keine eigenen Bilder – in sprache.json fehlt \"images\" (z. B. \"en\").");
        foreach (var name in ChapterNames(lang))
            foreach (Match m in ImageLink.Matches(ReadChapter(lang, name)))
                Assert.Matches($@"^\.\./images/({Regex.Escape(images)}|alle)/", m.Groups[1].Value);
        if (images == lang)
            return;

        var notice = Setting(lang, "imagesNotice");
        Assert.False(string.IsNullOrWhiteSpace(notice), $"{lang}/sprache.json: \"imagesNotice\" fehlt.");
        // Abschnitt „Über dieses Handbuch“: von der Überschrift {#about-this-manual} bis zur nächsten Überschrift
        var chapter = ReadChapter(lang, "01-einfuehrung.md").Replace("\r", "");
        var section = Regex.Match(chapter, @"(?ms)^#+ [^\n]*\{#about-this-manual\}\s*\n(.*?)(?=^#|\z)");
        Assert.True(section.Success, $"{lang}/01-einfuehrung.md: Abschnitt {{#about-this-manual}} fehlt.");
        Assert.Contains(notice!, section.Groups[1].Value);
    }

    /// <summary>
    /// Anführungszeichen „quotes“ und „nestedQuotes“ aus sprache.json, außerhalb von Code. Nicht dabei: „›“ (trennt
    /// Menüschritte) und „’“ (Apostroph).
    /// </summary>
    private const string QuoteChars = "\"„“”«»‚‘";

    /// <summary>Text ohne Code und Linkziele (dort sind gerade Anführungszeichen und Doppelpunkte richtig).</summary>
    private static string ProseText(string text) =>
        Regex.Replace(Regex.Replace(string.Join("\n", ProseLines(text)), "`[^`]*`", " "), @"\]\([^)]*\)", "]");

    [Theory]
    [MemberData(nameof(Languages))]
    public void Sprache_NurAnfuehrungszeichenDerSprache(string lang)
    {
        if (Setting(lang, "quotes") is not { } quotes)
            return;
        var allowed = quotes + (Setting(lang, "nestedQuotes") ?? "");
        var wrong = ChapterNames(lang)
            .SelectMany(n => ProseText(ReadChapter(lang, n)).Select((c, i) => (Name: n, Char: c, Index: i)))
            .Where(x => QuoteChars.Contains(x.Char) && !allowed.Contains(x.Char))
            .Select(x => $"{x.Name}: „{x.Char}“ (U+{(int)x.Char:X4})")
            .Distinct()
            .ToList();
        Assert.True(wrong.Count == 0, $"{lang}: erlaubt sind nur {allowed}:\n" + string.Join("\n", wrong));
    }

    /// <summary>
    /// Französisch („frenchSpacing“): Vor ; : ! ? und innerhalb « » steht in den Quellen ein Leerzeichen, aus dem
    /// vorlage\abbildungen.lua ein schmales geschütztes macht. Fehlt es, setzt der Filter auch keins.
    /// </summary>
    [Theory]
    [MemberData(nameof(Languages))]
    public void Sprache_FranzoesischeLeerzeichenVorSatzzeichen(string lang)
    {
        if (!(Settings(lang).TryGetProperty("frenchSpacing", out var f) && f.GetBoolean()))
            return;
        var wrong = ChapterNames(lang)
            .SelectMany(n => Regex.Matches(ProseText(ReadChapter(lang, n)), @"[\p{L}\p{N}\)»*][;!?]|\p{L}\**:(?!//)|«[^\s]|[^\s]»")
                .Select(m => $"{n}: „{m.Value}“"))
            .ToList();
        Assert.True(wrong.Count == 0, $"{lang}: Leerzeichen vor ; : ! ? bzw. innerhalb « » fehlt:\n" + string.Join("\n", wrong));
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public void Sprache_HatAlleAngabenInSpracheJson(string lang)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(Book, lang, "sprache.json")));
        foreach (var key in new[] { "language", "direction", "subtitle", "title", "versionLine", "dateLine", "dateFormat",
                     "coverImageAlt", "contents", "contentsPlaceholder", "figure" })
            Assert.True(json.RootElement.TryGetProperty(key, out var v) && v.GetString() is { Length: > 0 }, $"{lang}/sprache.json: '{key}' fehlt.");
        // Text vor der Seitenzahl darf leer sein, wenn er dahinter steht (Ungarisch „5. oldal“)
        var page = json.RootElement.TryGetProperty("page", out var p) ? p.GetString() : null;
        var suffix = json.RootElement.TryGetProperty("pageSuffix", out var s) ? s.GetString() : null;
        Assert.True(page is not null && (page.Length > 0 || suffix is { Length: > 0 }), $"{lang}/sprache.json: 'page' fehlt.");
        Assert.StartsWith(lang, json.RootElement.GetProperty("language").GetString());
    }

    /// <summary>
    /// Keine unsichtbaren Zeichen in den Quellen (Word Joiner, Zero Width Space, Richtungsmarken, Isolate, weiches
    /// Trennzeichen): Sie kämen beim Kopieren eines Pfads oder Befehls aus .docx/.odt mit. Umbruchhilfen und
    /// Richtungsmarken setzt allein vorlage\abbildungen.lua beim Bauen; Handbuch-Export.py entfernt die Umbruchhilfen
    /// aus .docx/.odt wieder, New-Handbuch.ps1 prüft die fertigen Dateien.
    /// </summary>
    [Theory]
    [MemberData(nameof(Languages))]
    public void Sprache_QuellenOhneUnsichtbareZeichen(string lang)
    {
        var found = ChapterNames(lang)
            .SelectMany(n => ReadChapter(lang, n).Select((c, i) => (Name: n, Char: c, Index: i)))
            .Where(x => x.Char is '­' or '﻿' or (>= '​' and <= '‏') or (>= '‪' and <= '‮')
                or (>= '⁠' and <= '⁤') or (>= '⁦' and <= '⁩') or '‑')
            .Select(x => $"{x.Name}: U+{(int)x.Char:X4} an Stelle {x.Index}")
            .ToList();
        Assert.True(found.Count == 0, string.Join("\n", found));
    }

    /// <summary>
    /// Chinesisch und Japanisch ohne Leerzeichen: Steht ein fetter Begriff der Oberfläche direkt neben denselben Zeichen,
    /// liest man sie doppelt („使用**使用动态内存**“, „在**在 Disk2vhd 中选择**下“, „单击**保存**保存“). Solche Begriffe
    /// stehen zusätzlich in Anführungszeichen („启用“**使用动态内存**”时“).
    /// </summary>
    [Theory]
    [MemberData(nameof(Languages))]
    public void Sprache_KeineDoppeltenZeichenAnFettgrenzen(string lang)
    {
        var doubled = new System.Text.RegularExpressions.Regex(@"([\u3040-\u30FF\u3400-\u9FFF\uFF66-\uFF9F]{1,4})\*\*\1");
        var found = ChapterNames(lang)
            .SelectMany(n => doubled.Matches(ReadChapter(lang, n)).Select(m => $"{n}: „{m.Value}“"))
            .ToList();
        Assert.True(found.Count == 0, string.Join("\n", found));
    }

    /// <summary>
    /// Maschinell übersetzte Fassungen haben einen Hinweis mit Link ({url} → Vorlage translation.yml); der englische
    /// Hinweis steht zusätzlich auf jedem solchen Handbuch und muss deshalb immer vorhanden sein.
    /// </summary>
    [Theory]
    [MemberData(nameof(Languages))]
    public void Sprache_MaschinellUebersetzt_HatHinweisMitLink(string lang)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(Book, lang, "sprache.json")));
        var root = json.RootElement;
        var machine = root.TryGetProperty("machineTranslated", out var m) && m.GetBoolean();
        if (machine || lang == "en")
            Assert.Contains("]({url})", root.GetProperty("machineNotice").GetString());
        Assert.True(File.Exists(Path.Combine(RepositoryRoot.Path, ".github", "ISSUE_TEMPLATE", "translation.yml")));
    }

    /// <summary>
    /// Datum auf dem Titelblatt mit denselben Monatsnamen wie die Oberfläche: Steht „monthNames“ in sprache.json
    /// (Arabisch – Windows PowerShell 5.1 kennt für „ar“ nur den Hijri-Kalender), müssen es die gregorianischen
    /// Monatsnamen der Kultur der Oberfläche unter .NET sein.
    /// </summary>
    [Theory]
    [MemberData(nameof(Languages))]
    public void Sprache_MonatsnamenWieDieOberflaeche(string lang)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(Book, lang, "sprache.json")));
        if (!json.RootElement.TryGetProperty("monthNames", out var names))
            return;
        var culture = System.Globalization.CultureInfo.GetCultureInfo(lang);
        Assert.IsType<System.Globalization.GregorianCalendar>(culture.Calendar);
        Assert.Equal(culture.DateTimeFormat.MonthNames.Take(12), names.EnumerateArray().Select(e => e.GetString()));
    }

    /// <summary>
    /// Namen der Oberfläche: Jeder fett gesetzte Begriff des deutschen Kapitels, der ein Text der Oberfläche ist
    /// (Wert in einer neutralen .resx), muss im Kapitel der anderen Sprache fett und genau wie in deren .resx stehen
    /// (derselbe Schlüssel; Zugriffstaste, Anführungszeichen, „:“ und „…“ am Ende und Groß-/Kleinschreibung zählen
    /// nicht – im englischen Fließtext steht „a **system image**“). Andere fette Wörter (Hervorhebungen, Namen aus
    /// Windows) prüft der Test nicht, ebenso wenig die Stichwörter des Glossars und die Hervorhebungen aus
    /// <see cref="Emphasis"/>, die zufällig wie ein Text der Oberfläche lauten.
    /// </summary>
    [Theory]
    [MemberData(nameof(Languages))]
    public void Sprache_NenntMenueKnopfUndFeldGenauWieDieOberflaeche(string lang)
    {
        if (lang == "de")
            return;
        var german = ReadResx("");
        var target = ReadResx("." + lang);
        var missing = new List<string>();
        foreach (var name in ChapterNames("de").Where(n => !n.EndsWith("-glossar.md")))
        {
            var targetBold = BoldTerms(ReadChapter(lang, name)).Select(Normalize).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var windows = WindowsTerms.TryGetValue(name, out var w) ? w : [];
            foreach (var term in BoldTerms(ReadChapter("de", name)).Select(Normalize).Distinct().Where(t => !Emphasis.Contains(t) && !windows.Contains(t)))
            {
                var keys = german.Where(kv => Normalize(kv.Value) == term).Select(kv => kv.Key).ToList();
                if (keys.Count == 0)
                    continue;   // keine Beschriftung der App
                var expected = keys.Where(target.ContainsKey).Select(k => Normalize(target[k])).Distinct().ToList();
                if (expected.Count > 0 && !expected.Any(targetBold.Contains))
                    missing.Add($"{name}: „{term}“ → {string.Join(" / ", expected)}");
            }
        }
        Assert.True(missing.Count == 0, $"{lang}: Begriffe der Oberfläche fehlen oder weichen ab:\n" + string.Join("\n", missing));
    }

    /// <summary>Deutsche Hervorhebungen, die keine Beschriftung meinen (z. B. „sammelt **keine** Nutzungsdaten“).</summary>
    private static readonly HashSet<string> Emphasis = ["keine"];

    /// <summary>
    /// Begriffe aus Windows, nicht aus der App, je Kapitel: Sie stehen so, wie Windows der Sprache sie zeigt (Ukrainisch
    /// „Настройки“, die App sagt für ihre Optionen „Параметри“). Gleiche deutsche Wörter in der .resx sind Zufall.
    /// </summary>
    private static readonly Dictionary<string, HashSet<string>> WindowsTerms = new()
    {
        ["13-deinstallation.md"] = ["Einstellungen", "Apps", "Installierte Apps", "Deinstallieren"],
    };

    private static IEnumerable<string> BoldTerms(string text) =>
        ProseLines(text).SelectMany(line => Regex.Matches(line, @"\*\*([^*]+)\*\*").Select(m => m.Groups[1].Value));

    private static string Normalize(string s)
    {
        // Richtungsmarken und geschützter Bindestrich der RTL-Texte in den .resx (siehe RtlLatinRuns) zählen nicht: Das
        // Handbuch schreibt sie nicht (Sprache_QuellenOhneUnsichtbareZeichen).
        s = s.Replace("‑", "-").Replace("‎", "").Replace("‏", "").Replace("؜", "");
        // Französisch: Die .resx schreibt « » und „ :“ mit schmalem geschütztem Leerzeichen (U+202F), das Handbuch mit
        // normalem – vorlage\abbildungen.lua setzt es beim Bauen.
        s = s.Replace('\u202F', ' ').Replace('\u00A0', ' ');
        // Chinesisch/Japanisch: Zugriffstaste hinter dem Text in Klammern („新規作成(_C)…“) – Handbücher nennen sie nicht
        s = Regex.Replace(s, @"\(_[A-Za-z0-9]\)", "");
        var t = Regex.Replace(s.Replace("__", "\u0001"), @"_(?=\S)", "").Replace("\u0001", "_");
        t = t.Trim().Trim('„', '“', '”', '"', '«', '»', '「', '」', ' ');
        t = Regex.Replace(t, @"[\s:：…]+$", "");
        return t.Trim();
    }

    /// <summary>Alle Texte der Oberfläche einer Sprache (Suffix "" = neutral/Deutsch, ".en" …), Schlüssel → Wert.</summary>
    private static Dictionary<string, string> ReadResx(string suffix)
    {
        var result = new Dictionary<string, string>();
        var neutral = Directory.GetFiles(Path.Combine(RepositoryRoot.Path, "src"), "*Strings.resx", SearchOption.AllDirectories)
            .Where(f => f.Contains($"{Path.DirectorySeparatorChar}Resources{Path.DirectorySeparatorChar}")
                        && !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}")
                        && !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}"))
            .OrderBy(f => Path.GetFileName(f).StartsWith("AppStrings") ? 0 : 1);
        foreach (var file in neutral)
        {
            var path = Path.Combine(Path.GetDirectoryName(file)!, Path.GetFileNameWithoutExtension(file) + suffix + ".resx");
            if (!File.Exists(path))
                continue;
            foreach (var data in XDocument.Load(path).Root!.Elements("data"))
                if (data.Element("value")?.Value is { Length: > 0 } value)
                    result.TryAdd((string)data.Attribute("name")!, value);
        }
        return result;
    }

    /// <summary>Kennung einer Überschrift wie bei pandoc (auto_identifiers).</summary>
    internal static string HeadingId(string heading)
    {
        var t = Regex.Replace(heading, @"\s*\{[^}]*\}\s*$", "");
        t = Regex.Replace(t, @"!?\[([^\]]*)\]\([^)]*\)", "$1");
        t = t.Replace("*", "").Replace("`", "");
        t = new string(t.Where(c => char.IsLetterOrDigit(c) || c is '_' or '-' or '.' or ' ').ToArray());
        t = Regex.Replace(t.Trim(), @"\s+", "-").ToLowerInvariant();
        return Regex.Replace(t, @"^[^\p{L}]+", "");
    }

    [Theory]
    [InlineData("Erster Start und Rechte", "erster-start-und-rechte")]
    [InlineData("Hilfe und Unterstützung", "hilfe-und-unterstützung")]
    [InlineData("Lizenz, Datenschutz und Kontakt", "lizenz-datenschutz-und-kontakt")]
    [InlineData("3 Steps to **your** first VM", "steps-to-your-first-vm")]
    public void HeadingId_WieBeiPandoc(string heading, string id) => Assert.Equal(id, HeadingId(heading));
}
