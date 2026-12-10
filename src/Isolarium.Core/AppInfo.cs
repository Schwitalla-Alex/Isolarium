using System.Reflection;

namespace Isolarium.Core;

/// <summary>
/// Programminformationen zur Laufzeit. Die Version steht nur in Directory.Build.props (gilt für alle
/// Projekte) und wird hier aus der Assembly gelesen – sie darf nirgends fest im Code stehen.
/// </summary>
public static class AppInfo
{
    public const string ProductName = AppDataPaths.AppName;

    /// <summary>Quellcode auf GitHub („Über Isolarium“).</summary>
    public const string RepositoryUrl = "https://github.com/Schwitalla-Alex/Isolarium";

    /// <summary>Lizenztext (Apache 2.0) im Repository.</summary>
    public const string LicenseUrl = RepositoryUrl + "/blob/main/LICENSE";

    /// <summary>Version im Format „0.1.0“ (ohne Commit-Hash).</summary>
    public static string Version { get; } = ReadVersion(typeof(AppInfo).Assembly).Version;

    /// <summary>Version mit kurzem Commit-Hash, z. B. „0.1.0+2b1167e“ (ohne Git nur die Version).</summary>
    public static string FullVersion { get; } = ReadVersion(typeof(AppInfo).Assembly).Full;

    /// <summary>
    /// Adresse für „Übersetzungsfehler melden“: neues GitHub-Issue mit der Vorlage
    /// <c>.github/ISSUE_TEMPLATE/translation.yml</c>, vorausgefüllt nur mit Sprachcode der Oberfläche und
    /// App-Version – nie mit VM-, Datei-, Rechner- oder Benutzerdaten.
    /// </summary>
    public static string TranslationIssueUrl(string? languageCode)
    {
        // Nur Buchstaben, Ziffern und Bindestrich (Kulturname wie „pt-PT“) – alles andere fällt weg.
        var code = new string((languageCode ?? "").Where(c => char.IsAsciiLetterOrDigit(c) || c == '-').Take(16).ToArray());
        if (code.Length == 0) code = "unknown";
        return RepositoryUrl + "/issues/new?template=translation.yml&labels=translation"
            + "&title=" + Uri.EscapeDataString("[" + code + "] ")
            + "&language=" + Uri.EscapeDataString(code)
            + "&version=" + Uri.EscapeDataString(FullVersion);
    }

    /// <summary>Liest Version und Version mit Hash aus den Attributen einer Assembly.</summary>
    public static (string Version, string Full) ReadVersion(Assembly assembly)
    {
        var informational = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        if (!string.IsNullOrWhiteSpace(informational))
            return (informational.Split('+')[0], informational);

        var v = assembly.GetName().Version;
        var plain = v == null ? "0.0.0" : $"{v.Major}.{v.Minor}.{v.Build}";
        return (plain, plain);
    }
}
