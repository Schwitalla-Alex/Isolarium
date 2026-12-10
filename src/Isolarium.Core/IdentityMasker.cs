using System.Text.RegularExpressions;

namespace Isolarium.Core;

/// <summary>Echte Angaben dieses Rechners, die im Screenshot-Modus nicht erscheinen dürfen.</summary>
/// <param name="UserName">Anmeldename ohne Domäne („mmuster“).</param>
/// <param name="DomainName">NetBIOS-Name der Domäne bzw. des Rechners („FIRMA“), leer wenn unbekannt.</param>
/// <param name="DnsDomain">DNS-Domäne („firma.local“), leer außerhalb einer Domäne.</param>
/// <param name="MachineName">Rechnername („WS-0815“).</param>
/// <param name="ProfilePath">Benutzerprofil („C:\Users\mmuster.FIRMA“).</param>
public sealed record IdentityFacts(string UserName, string DomainName, string DnsDomain, string MachineName, string ProfilePath)
{
    /// <summary>Die Angaben des angemeldeten Benutzers auf diesem Rechner.</summary>
    public static IdentityFacts Current() => new(
        Environment.UserName,
        Environment.UserDomainName,
        Environment.GetEnvironmentVariable("USERDNSDOMAIN") ?? "",
        Environment.MachineName,
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));
}

/// <summary>
/// Ersetzt im Screenshot-Modus Benutzer-, Domänen-, Rechner- und Servernamen in beliebigen Texten der Oberfläche durch
/// neutrale Platzhalter: Profilpfad → „C:\Users\Benutzer“, „DOMÄNE\name“ und Profilordner „name.DOMÄNE“ → „Benutzer“,
/// Domäne → „DOMAIN“, Rechner → „PC01“, Server in UNC-Pfaden („\\server\freigabe“) → „SERVER“. Groß-/Kleinschreibung
/// spielt keine Rolle; Namen werden nur als ganze Wörter ersetzt („PC“ trifft nicht „PCI“).
/// </summary>
public sealed class IdentityMasker
{
    public const string PlaceholderDomain = "DOMAIN";
    public const string PlaceholderServer = "SERVER";

    private readonly List<(Regex Pattern, string Replacement)> _rules = [];
    private readonly string _realProfile;
    private readonly string _maskedProfile;
    private readonly string _placeholderUser;

    public IdentityMasker(IdentityFacts facts, string placeholderUser)
    {
        _placeholderUser = placeholderUser;
        _realProfile = facts.ProfilePath.TrimEnd('\\', '/');
        var profileFolder = Path.GetFileName(_realProfile);
        var profileParent = Path.GetDirectoryName(_realProfile);
        _maskedProfile = string.IsNullOrEmpty(profileParent) ? "" : Path.Combine(profileParent, placeholderUser);

        // Reihenfolge: zuerst die längsten, zusammengesetzten Formen, dann einzelne Namen.
        if (_realProfile.Length > 3 && profileParent is not null)
            Add(Regex.Escape(_realProfile) + @"(?=$|[\\/\s""'“”„»«)\],;:.])", _maskedProfile, wholeWord: false);
        foreach (var domain in Names(facts.DomainName, facts.DnsDomain))
            Add(Regex.Escape(domain) + @"\\" + Regex.Escape(facts.UserName), placeholderUser);
        Add(@"(?<=\\\\)(?!localhost\b|\?\\|\.\\|wsl(\.localhost|\$)\\)[A-Za-z0-9][\w.-]*(?=\\)", PlaceholderServer, wholeWord: false);
        // Rechner vor Benutzer: Sonst träfe der Benutzer „anna“ den Teil „ANNA“ im Rechner „PC-ANNA“ („-“ trennt Wörter).
        foreach (var machine in Names(facts.MachineName))
            Add(Regex.Escape(machine), DisplayIdentity.PlaceholderComputerName);
        foreach (var name in Names(profileFolder, facts.UserName))
            if (!string.Equals(name, "Public", StringComparison.OrdinalIgnoreCase))
                Add(Regex.Escape(name), placeholderUser);
        foreach (var domain in Names(facts.DnsDomain, facts.DomainName))
            if (!string.Equals(domain, facts.MachineName, StringComparison.OrdinalIgnoreCase))
                Add(Regex.Escape(domain), PlaceholderDomain);
    }

    /// <summary>Neutraler Profilpfad („C:\Users\Benutzer“).</summary>
    public string MaskedProfilePath => _maskedProfile;

    public string Mask(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return text ?? "";
        foreach (var (pattern, replacement) in _rules)
            text = pattern.Replace(text, replacement.Replace("$", "$$"));
        return text;
    }

    /// <summary>
    /// Für Eingabefelder: Was der Benutzer in einem maskierten Pfadfeld stehen lässt oder ergänzt, bezieht sich auf das
    /// echte Profil – „C:\Users\Benutzer\Desktop“ wird wieder zum echten Pfad. Alles andere bleibt, wie getippt.
    /// </summary>
    public string UnmaskPath(string? text)
    {
        if (string.IsNullOrEmpty(text) || _maskedProfile.Length == 0)
            return text ?? "";
        return Regex.Replace(text, Regex.Escape(_maskedProfile) + @"(?=$|[\\/])", _realProfile.Replace("$", "$$"), RegexOptions.IgnoreCase);
    }

    private void Add(string pattern, string replacement, bool wholeWord = true)
    {
        // Ganze Wörter: kein Buchstabe, keine Ziffer und kein „_“ direkt davor oder dahinter (Punkt und Bindestrich trennen).
        var full = wholeWord ? @"(?<![\p{L}\p{N}_])" + pattern + @"(?![\p{L}\p{N}_])" : pattern;
        _rules.Add((new Regex(full, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant), replacement));
    }

    /// <summary>Nicht leere, mindestens zwei Zeichen lange Namen, ohne doppelte und längere zuerst.</summary>
    private static IEnumerable<string> Names(params string?[] names) =>
        names.Where(n => !string.IsNullOrWhiteSpace(n) && n.Trim().Length >= 2)
            .Select(n => n!.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderByDescending(n => n.Length);
}
