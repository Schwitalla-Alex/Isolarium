using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Isolarium.Core.Formatting;
using Isolarium.Core.Localization;
using Isolarium.SystemImage;

namespace Isolarium.Tests.Core;

/// <summary>
/// Zahlen, Größen und Datum folgen der Oberflächensprache, nicht <see cref="CultureInfo.CurrentCulture"/>; zusammengesetzte
/// Angaben bleiben in der arabischen Oberfläche in der richtigen Reihenfolge.
/// </summary>
public class DisplayFormatCultureTests
{
    private const char Lrm = '\u200E';
    private const char Rlm = '\u200F';
    private static readonly CultureInfo Arabic = CultureInfo.GetCultureInfo("ar");

    /// <summary>Wie in der App nach einem Sprachwechsel: Texte schon arabisch, die Formatkultur des Ablaufs noch deutsch.</summary>
    private static Isolarium.Tests.Localization.CultureScope ArabicUiGermanFormat()
    {
        var scope = new Isolarium.Tests.Localization.CultureScope(Arabic);
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");
        return scope;
    }

    [Fact]
    public void Arabisch_GroesseImFormatDerOberflaeche_AuchWennDieFormatkulturDeutschIst()
    {
        using var scope = ArabicUiGermanFormat();
        // Trennzeichen lateinischer Ziffern, kein Komma, kein ٫; Einheit ausgeschrieben wie im arabischen Windows
        Assert.Equal("4.0\u00A0غيغابايت", DisplayFormat.Bytes(4L * 1024 * 1024 * 1024));
        Assert.Equal("512\u00A0ميغابايت", DisplayFormat.Bytes(512L * 1024 * 1024));
        Assert.DoesNotContain(",", DisplayFormat.Bytes(1536L * 1024 * 1024));
    }

    [Fact]
    public void Arabisch_DatumImFormatDerOberflaeche()
    {
        using var scope = ArabicUiGermanFormat();
        var date = new DateTime(2026, 12, 11, 9, 40, 0);
        Assert.Equal(date.ToString("d", Arabic), DisplayFormat.Date(date));
        Assert.Equal(date.ToString("G", Arabic), DisplayFormat.DateTime(date));
        Assert.Equal("ar", UiLanguage.FormatCulture.Name);
    }

    [Fact]
    public void Arabisch_TrennzeichenLateinischerZiffern_NameUndDatumBleiben()
    {
        using var scope = ArabicUiGermanFormat();
        var culture = UiLanguage.FormatCulture;
        Assert.Equal("1,234,567", 1234567.ToString("N0", culture));
        Assert.Equal("-1.5", (-1.5).ToString("0.0", culture));
        Assert.DoesNotContain(culture.NumberFormat.NumberDecimalSeparator, "٫٬");
        Assert.Equal(Arabic.DateTimeFormat.ShortDatePattern, culture.DateTimeFormat.ShortDatePattern);
        // Andere Sprachen bleiben dieselbe Instanz
        var german = CultureInfo.GetCultureInfo("de-DE");
        Assert.Same(german, UiLanguage.WithLatinDigitSymbols(german));
    }

    [Fact]
    public void Englisch_UndRegionBleiben()
    {
        using var scope = new Isolarium.Tests.Localization.CultureScope("de-AT");
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
        Assert.Equal("de-AT", UiLanguage.FormatCulture.Name);
        Assert.Equal("4,0\u00A0GB", DisplayFormat.Bytes(4L * 1024 * 1024 * 1024));
    }

    [Fact]
    public void Arabisch_StatusDesAbbilds_GroesseUndDatumJeEinzelnIsoliert()
    {
        using var scope = ArabicUiGermanFormat();
        var modified = new DateTime(2026, 12, 11);
        var status = new SystemImageStatus(SystemImageState.Present, "E:", 4L * 1024 * 1024, modified);

        var date = modified.ToString("d", Arabic);
        // Absatz rechts nach links: außen RLM; Größe mit arabischer Einheit („ميغابايت“ wie im arabischen Windows) ohne LRM,
        // Datum innen RLM (arabisches Format)
        var expected = $"{Rlm}4\u00A0ميغابايت{Rlm} · {Rlm}{date}{Rlm}";
        Assert.Equal(expected, status.Text);
        // Der Trenner steht außerhalb beider Isolate – sonst ordnete der Bidi-Algorithmus über ihn hinweg neu
        Assert.Equal(2, status.Text.Split(DisplayFormat.Separator).Length);
    }

    [Fact]
    public void Deutsch_StatusDesAbbilds_OhneMarken()
    {
        var status = new SystemImageStatus(SystemImageState.Present, "E:", 4L * 1024 * 1024, new DateTime(2026, 12, 11));
        Assert.Equal("4\u00A0MB · 11.12.2026", status.Text);
    }

    [Fact]
    public void Join_LaesstLeereAngabenWeg()
    {
        Assert.Equal("4 MB", DisplayFormat.Join("4 MB", null, ""));
    }

    /// <summary>
    /// Zusammengesetzte Anzeigen aus Zahl, Einheit und Datum entstehen nur über <see cref="DisplayFormat.Join"/> bzw.
    /// Loc.Format (isoliert jeden Wert) – nie per Interpolation mit „ · “. Und keine Anzeige formatiert nach
    /// <see cref="CultureInfo.CurrentCulture"/> statt nach <see cref="UiLanguage.FormatCulture"/>.
    /// </summary>
    [Fact]
    public void Quelltext_KeineSelbstZusammengesetztenAngabenUndKeineFormatkulturDesAblaufs()
    {
        var src = Path.Combine(RepositoryRoot.Path, "src");
        var interpolatedJoin = new Regex(@"\$""[^""\r\n]*\}\s*·\s*\{");
        var problems = new List<string>();
        foreach (var file in Directory.EnumerateFiles(src, "*.cs", SearchOption.AllDirectories))
        {
            if (file.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}"))
                continue;
            var name = Path.GetFileName(file);
            var lines = File.ReadAllLines(file);
            for (var i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                if (line.TrimStart().StartsWith("///", StringComparison.Ordinal) || line.TrimStart().StartsWith("//", StringComparison.Ordinal))
                    continue;
                // Protokolldatei (keine Anzeige) darf so zusammensetzen
                if (name != "ErrorLog.cs" && interpolatedJoin.IsMatch(line))
                    problems.Add($"{name}:{i + 1}: zusammengesetzt ohne DisplayFormat.Join");
                if (name != "UiLanguage.cs" && line.Contains("CultureInfo.CurrentCulture", StringComparison.Ordinal))
                    problems.Add($"{name}:{i + 1}: CultureInfo.CurrentCulture statt UiLanguage.FormatCulture");
            }
        }
        Assert.Empty(problems);
    }
}
