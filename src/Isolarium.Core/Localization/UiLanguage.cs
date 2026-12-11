using System.Globalization;

namespace Isolarium.Core.Localization;

/// <summary>
/// Oberflächensprache: welche Sprachen es gibt, welche gilt und wie sie gesetzt wird.
/// Die Liste ergibt sich aus den Satellitenassemblies neben der App (Ordner je Kultur mit
/// <c>&lt;Assembly&gt;.resources.dll</c>), eine neue Sprache braucht daher keine Codeänderung.
/// Übernommen aus StudyScope (gleicher Urheber, Apache 2.0).
/// </summary>
public static class UiLanguage
{
    /// <summary>Sprache der neutralen Ressourcen (Original der Texte).</summary>
    public const string NeutralLanguage = "de";

    /// <summary>Rückfall, wenn die Systemsprache nicht unterstützt wird.</summary>
    public const string FallbackLanguage = "en";

    /// <summary>Einstellungswert „wie das System“.</summary>
    public const string SystemSetting = "system";

    /// <summary>Umgebungsvariable, die die Oberflächensprache für Tests und Prüfungen erzwingt (z. B. „en“).</summary>
    public const string OverrideVariable = "ISOLARIUM_UI_CULTURE";

    /// <summary>
    /// Pseudosprache für Oberflächenprüfungen (nur in Prüfbauten mit -p:IsolariumPseudo=true vorhanden): Akzente,
    /// [Klammern] und +40 % Länge. Keine vordefinierte Kultur, daher hier eigens zugelassen.
    /// </summary>
    public const string PseudoLanguage = "qps-ploc";

    /// <summary>
    /// Maschinell übersetzt (KI mit Glossar, nicht von Muttersprachlern durchgesehen) ist jede Sprache außer dem
    /// Original Deutsch und dem von Hand geprüften Englisch; die Pseudosprache ist keine Übersetzung.
    /// </summary>
    public static bool IsMachineTranslated(string cultureName)
    {
        if (string.IsNullOrWhiteSpace(cultureName)
            || cultureName.Equals(PseudoLanguage, StringComparison.OrdinalIgnoreCase)
            || cultureName.Equals(SystemSetting, StringComparison.OrdinalIgnoreCase))
            return false;
        var language = cultureName.Trim().Split('-')[0];   // „de-AT“ → „de“, „pt“ → „pt“
        return !language.Equals(NeutralLanguage, StringComparison.OrdinalIgnoreCase)
            && !language.Equals(FallbackLanguage, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Vorhandene Sprachen: die neutrale Sprache plus jede Kultur, für die neben <paramref name="baseDirectory"/>
    /// ein Ordner mit <c>&lt;assemblyName&gt;.resources.dll</c> liegt. Sortiert nach Kulturname.
    /// </summary>
    public static IReadOnlyList<string> AvailableCultures(string baseDirectory, string assemblyName)
    {
        var result = new SortedSet<string>(StringComparer.OrdinalIgnoreCase) { NeutralLanguage };
        if (!Directory.Exists(baseDirectory))
            return result.ToList();

        foreach (var dir in Directory.EnumerateDirectories(baseDirectory))
        {
            var name = Path.GetFileName(dir);
            if (TryGetCulture(name) is not { } culture)
                continue;
            if (File.Exists(Path.Combine(dir, assemblyName + ".resources.dll")))
                result.Add(culture.Name);
        }
        return result.ToList();
    }

    /// <summary>
    /// Bestimmt die Kultur aus der Einstellung: ein Kulturname, wenn er (oder seine Sprache) vorhanden ist,
    /// sonst bei „system“, leer oder unbekannt die Systemsprache, falls vorhanden, sonst <see cref="FallbackLanguage"/>
    /// bzw. die neutrale Sprache, wenn es nur diese gibt.
    /// </summary>
    public static CultureInfo Resolve(string? setting, CultureInfo installed, IReadOnlyCollection<string> available)
    {
        if (!string.IsNullOrWhiteSpace(setting)
            && !string.Equals(setting.Trim(), SystemSetting, StringComparison.OrdinalIgnoreCase)
            && Match(TryGetCulture(setting.Trim()), available) is { } chosen)
            return chosen;

        if (Match(installed, available) is { } system)
            return system;

        return CultureInfo.GetCultureInfo(
            available.Contains(FallbackLanguage, StringComparer.OrdinalIgnoreCase) ? FallbackLanguage : NeutralLanguage);
    }

    /// <summary>
    /// Kultur für Zahlen, Größen und Datumsangaben in der Anzeige: die Oberflächensprache (<see cref="CultureInfo.CurrentUICulture"/>,
    /// samt Region, z. B. de-AT), nicht <see cref="CultureInfo.CurrentCulture"/> – beide setzt <see cref="Apply"/> gleich, sie
    /// wandern aber getrennt mit dem Ausführungskontext; Texte und Zahlen folgen so immer derselben Quelle. Arabisch mit den
    /// Trennzeichen lateinischer Ziffern (<see cref="WithLatinDigitSymbols"/>), die Pseudosprache wie Englisch.
    /// </summary>
    public static CultureInfo FormatCulture =>
        CultureInfo.CurrentUICulture is var ui && ui.Name.Equals(PseudoLanguage, StringComparison.OrdinalIgnoreCase)
            ? CultureInfo.GetCultureInfo(FallbackLanguage)
            : WithLatinDigitSymbols(ui);

    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, CultureInfo> LatinDigitCultures =
        new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Isolarium zeigt Ziffern immer lateinisch (in der App per <c>NumberSubstitution</c>). .NET kombiniert für „ar“ aber
    /// lateinische Ziffern mit den arabischen Trennzeichen ٫ und ٬ – „4٫0 GB“, und Segoe UI zeichnet ٫ fast wie ein Komma:
    /// Es sah aus wie das deutsche „4,0 GB“. Zu lateinischen Ziffern gehören nach CLDR (Zahlensystem „latn“ für Arabisch)
    /// „.“ als Dezimal- und „,“ als Tausendertrenner, dazu „%“ und „-“ ohne Richtungsmarke: „4.0 GB“, „1,234.5“.
    /// Kulturen mit anderen Trennzeichen bleiben unverändert (dieselbe Instanz). Name und Datumsformat bleiben.
    /// </summary>
    public static CultureInfo WithLatinDigitSymbols(CultureInfo culture)
    {
        var format = culture.NumberFormat;
        if (format.NumberDecimalSeparator != "٫" && format.NumberGroupSeparator != "٬")
            return culture;
        return LatinDigitCultures.GetOrAdd(culture.Name, _ =>
        {
            var clone = (CultureInfo)culture.Clone();
            var n = clone.NumberFormat;
            n.NumberDecimalSeparator = n.CurrencyDecimalSeparator = n.PercentDecimalSeparator = ".";
            n.NumberGroupSeparator = n.CurrencyGroupSeparator = n.PercentGroupSeparator = ",";
            n.PercentSymbol = "%";
            n.PerMilleSymbol = "‰";
            n.NegativeSign = "-";
            n.PositiveSign = "+";
            return CultureInfo.ReadOnly(clone);
        });
    }

    /// <summary>Setzt Oberflächen- und Formatkultur für den aktuellen und alle künftigen Threads.</summary>
    public static void Apply(CultureInfo culture)
    {
        ApplyDefaults(culture);
        CultureInfo.CurrentUICulture = culture;
        CultureInfo.CurrentCulture = culture;
    }

    /// <summary>
    /// Setzt nur die Vorgabe für alle Threads, nicht die Kultur des aktuellen Ablaufs. So beim Start der App: Eine
    /// ausdrücklich gesetzte Kultur bliebe im Ausführungskontext des Hauptthreads hängen, alle Ereignisse der
    /// Oberfläche übernähmen ihn, und ein späterer Sprachwechsel (<see cref="Apply"/>) wirkte nur bis zum Ende des
    /// jeweiligen Ereignisses. Ohne ausdrückliche Kultur lesen alle Abläufe die Vorgabe.
    /// </summary>
    public static void ApplyDefaults(CultureInfo culture)
    {
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        CultureInfo.DefaultThreadCurrentCulture = culture;
    }

    /// <summary>
    /// Übernimmt die zuletzt gewählte Sprache (<see cref="Apply"/>) in den aktuellen asynchronen Ablauf. Die Kultur
    /// wandert in .NET mit dem Ausführungskontext: Eine beim Start begonnene Schleife (Aktualisierung alle 3 Sekunden)
    /// liefe sonst nach einem Sprachwechsel mit der Startsprache weiter und schriebe ihre Texte wieder in dieser.
    /// Jede langlebige Schleife ruft das deshalb zu Beginn jedes Durchlaufs auf.
    /// </summary>
    public static void FollowDefaults()
    {
        if (CultureInfo.DefaultThreadCurrentUICulture is { } ui)
            CultureInfo.CurrentUICulture = ui;
        if (CultureInfo.DefaultThreadCurrentCulture is { } format)
            CultureInfo.CurrentCulture = format;
    }

    /// <summary>
    /// Anzeigename einer Sprache in ihr selbst, mit großem Anfangsbuchstaben („Deutsch“, „English“, „Français“) –
    /// so findet jeder seine Sprache, auch wenn er die aktuelle Oberfläche nicht lesen kann.
    /// </summary>
    public static string NativeName(string cultureName)
    {
        var culture = TryGetCulture(cultureName);
        if (culture == null) return cultureName;
        if (culture.Name.Equals(PseudoLanguage, StringComparison.OrdinalIgnoreCase)) return "Pseudo (qps-ploc)";
        // Neutrales „zh“ ist hier vereinfachtes Chinesisch (wie in StudyScope) – so heißt es auch in der Auswahl
        if (culture.Name == "zh") culture = CultureInfo.GetCultureInfo("zh-Hans");
        var name = culture.NativeName;
        return name.Length == 0 ? cultureName : culture.TextInfo.ToUpper(name[0]) + name[1..];
    }

    /// <summary>
    /// Sprachkennung für Oberfläche und Schriftwahl: neutrales „zh“ wird „zh-Hans“ (vereinfachte Zeichen, wie das HTML von
    /// StudyScope), sonst die IETF-Kennung der Kultur („ja“, „de-AT“).
    /// </summary>
    public static string LanguageTag(CultureInfo culture) =>
        culture.Name == "zh" ? "zh-Hans" : culture.IetfLanguageTag;

    /// <summary>
    /// Passt die Kultur an die vorhandenen Sprachen an: genau vorhanden (de-AT, wenn es de-AT gibt),
    /// sonst die Sprache (de-AT → de). Bei der Sprache bleibt die regionale Formatkultur erhalten.
    /// </summary>
    private static CultureInfo? Match(CultureInfo? culture, IReadOnlyCollection<string> available)
    {
        if (culture == null || string.IsNullOrEmpty(culture.Name))
            return null;
        // Nur vereinfachtes Chinesisch (wie in StudyScope): traditionelle Systeme (zh-TW, zh-HK, zh-MO, zh-Hant) → Englisch;
        // 中文（简体） lässt sich von Hand wählen
        if (IsTraditionalChinese(culture))
            return null;
        if (available.Contains(culture.Name, StringComparer.OrdinalIgnoreCase))
            return culture;
        return available.Contains(culture.TwoLetterISOLanguageName, StringComparer.OrdinalIgnoreCase) ? culture : null;
    }

    /// <summary>Kultur des traditionellen Chinesisch (zh-Hant und alle Regionen darunter).</summary>
    public static bool IsTraditionalChinese(CultureInfo culture)
    {
        for (var c = culture; !string.IsNullOrEmpty(c.Name); c = c.Parent)
            if (string.Equals(c.Name, "zh-Hant", StringComparison.OrdinalIgnoreCase)
                || c.Name is "zh-TW" or "zh-HK" or "zh-MO" or "zh-CHT")
                return true;
        return false;
    }

    private static CultureInfo? TryGetCulture(string name)
    {
        try
        {
            if (name.Equals(PseudoLanguage, StringComparison.OrdinalIgnoreCase))
                return CultureInfo.GetCultureInfo(PseudoLanguage);
            var culture = CultureInfo.GetCultureInfo(name, predefinedOnly: true);
            return string.IsNullOrEmpty(culture.Name) ? null : culture;
        }
        catch (CultureNotFoundException)
        {
            return null;
        }
    }
}
