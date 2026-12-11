using System.Globalization;
using System.Xml.Linq;
using Isolarium.Core.Localization;
using Isolarium.Sandbox.Resources;

namespace Isolarium.Sandbox;

/// <summary>Erzeugt die Konfiguration (Format der .wsb-Dateien) für eine Windows Sandbox.</summary>
public static class SandboxConfigBuilder
{
    /// <summary>Desktop des Benutzerkontos in der Sandbox.</summary>
    public const string SandboxDesktop = @"C:\Users\WDAGUtilityAccount\Desktop";

    /// <summary>
    /// Sprachen, in denen Desktop-Namen entstanden sein können: neutrale Sprache (Deutsch), Englisch und jede Sprache,
    /// für die neben der App Texte liegen. Damit erkennt die App den Standard-Startbefehl auch in Profilen, die unter
    /// einer anderen Oberflächensprache gespeichert wurden.
    /// </summary>
    public static IReadOnlyList<CultureInfo> KnownNameCultures { get; } = FindNameCultures();

    private static IReadOnlyList<CultureInfo> FindNameCultures()
    {
        var names = new SortedSet<string>(StringComparer.OrdinalIgnoreCase) { UiLanguage.NeutralLanguage, UiLanguage.FallbackLanguage };
        try
        {
            foreach (var name in UiLanguage.AvailableCultures(AppContext.BaseDirectory, typeof(SandboxConfigBuilder).Assembly.GetName().Name!))
                names.Add(name);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Ordner nicht lesbar – dann eben nur Deutsch und Englisch.
        }

        return names.Select(CultureInfo.GetCultureInfo).ToList();
    }

    private static string Text(string key, CultureInfo? culture) =>
        SandboxStrings.ResourceManager.GetString(key, culture ?? CultureInfo.CurrentUICulture) ?? key;

    /// <summary>Name, unter dem ein Ordner auf dem Desktop der Sandbox erscheint (Laufwerke/Freigaben in <paramref name="culture"/>, sonst Oberflächensprache).</summary>
    public static string GetFolderName(string hostFolder, CultureInfo? culture = null)
    {
        var trimmed = hostFolder.Trim().TrimEnd('\\', '/');
        var name = Path.GetFileName(trimmed);
        if (string.IsNullOrEmpty(name))
        {
            // Ganzes Laufwerk („D:\“) oder Freigabe ohne Unterordner.
            var root = Path.GetPathRoot(hostFolder.Trim()) ?? "";
            name = root.Length >= 2 && root[1] == ':' ? Loc.FormatName(Text(nameof(SandboxStrings.Desktop_Drive), culture), ("kind", "drive"), ("letter", char.ToUpperInvariant(root[0]).ToString()))
                : Text(nameof(SandboxStrings.Desktop_Share), culture);
        }

        return CleanName(name);
    }

    /// <summary>
    /// Name einer Freigabe auf dem Desktop: Ordnername bei Ordnern, bei ganzen Laufwerken z. B.
    /// „Laufwerk D (Daten)“, „USB E (Stick)“, „Netzlaufwerk S (Team)“.
    /// </summary>
    public static string GetDesktopName(SandboxShare share, CultureInfo? culture = null)
    {
        if (share.Kind != ShareKind.Drive || share.DriveLetter is not { } letter)
            return GetFolderName(share.Path, culture);

        var kind = share.DriveKind switch
        {
            DriveKind.Usb => "usb",
            DriveKind.Optical => "optical",
            DriveKind.Network => "network",
            _ => "drive",
        };
        var label = share.Label?.Trim();
        return CleanName(string.IsNullOrEmpty(label)
            ? Loc.FormatName(Text(nameof(SandboxStrings.Desktop_Drive), culture), ("kind", kind), ("letter", letter.ToString()))
            : Loc.FormatName(Text(nameof(SandboxStrings.Desktop_DriveWithLabel), culture), ("kind", kind), ("letter", letter.ToString()), ("label", label)));
    }

    /// <summary>Desktop-Namen aller Freigaben; doppelte Namen bekommen „ (2)“, „ (3)“ … angehängt.</summary>
    public static IReadOnlyList<string> GetDesktopNames(IReadOnlyList<SandboxShare> shares, CultureInfo? culture = null)
    {
        var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var names = new List<string>(shares.Count);
        foreach (var share in shares)
        {
            var name = GetDesktopName(share, culture);
            var candidate = name;
            for (var i = 2; !used.Add(candidate); i++)
                candidate = $"{name} ({i})";
            names.Add(candidate);
        }

        return names;
    }

    /// <summary>Pfad eines Desktop-Ordners in der Sandbox.</summary>
    public static string GetSandboxFolder(string desktopName) => Path.Combine(SandboxDesktop, desktopName);

    /// <summary>Konfiguration als XML-Element (für „wsb start --config“ und für .wsb-Dateien).</summary>
    public static XElement BuildElement(SandboxSettings settings)
    {
        var names = GetDesktopNames(settings.Shares);
        var config = new XElement("Configuration");

        if (settings.Shares.Count > 0)
        {
            config.Add(new XElement("MappedFolders",
                settings.Shares.Select((share, i) => new XElement("MappedFolder",
                    new XElement("HostFolder", NormalizeHostFolder(share.HostFolder)),
                    new XElement("SandboxFolder", GetSandboxFolder(names[i])),
                    new XElement("ReadOnly", share.AllowWrite ? "false" : "true")))));
        }

        config.Add(
            new XElement("Networking", OnOff(settings.Networking)),
            new XElement("MemoryInMB", settings.MemoryMB),
            new XElement("ClipboardRedirection", OnOff(settings.Clipboard)),
            new XElement("PrinterRedirection", OnOff(settings.Printer)),
            new XElement("AudioInput", OnOff(settings.Microphone)),
            new XElement("VideoInput", OnOff(settings.Camera)),
            new XElement("VGpu", OnOff(settings.VGpu)));

        var command = GetLogonCommand(settings, names);
        if (command is not null)
            config.Add(new XElement("LogonCommand", new XElement("Command", command)));
        return config;
    }

    /// <summary>Konfiguration als XML-Text in einer Zeile (für „wsb start --config“).</summary>
    public static string BuildXml(SandboxSettings settings) => BuildElement(settings).ToString(SaveOptions.DisableFormatting);

    /// <summary>Eigener Startbefehl oder – ohne ihn – den ersten freigegebenen Ordner im Explorer öffnen.</summary>
    public static string? GetLogonCommand(SandboxSettings settings, IReadOnlyList<string> desktopNames)
    {
        if (!string.IsNullOrWhiteSpace(settings.LogonCommand))
            return settings.LogonCommand.Trim();
        return desktopNames.Count > 0 ? $"explorer.exe \"{GetSandboxFolder(desktopNames[0])}\"" : null;
    }

    /// <summary>
    /// Ist <paramref name="command"/> der Standard-Startbefehl (Explorer mit dem ersten freigegebenen Ordner) –
    /// in irgendeiner der <see cref="KnownNameCultures"/> (bzw. der angegebenen Sprachen)?
    /// </summary>
    public static bool IsDefaultLogonCommand(string? command, IReadOnlyList<SandboxShare> shares, IEnumerable<CultureInfo>? cultures = null)
    {
        if (string.IsNullOrWhiteSpace(command) || shares.Count == 0)
            return false;
        var settings = new SandboxSettings { Shares = shares };
        return (cultures ?? KnownNameCultures).Any(c =>
            string.Equals(GetLogonCommand(settings, GetDesktopNames(shares, c)), command.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    private static string OnOff(bool value) => value ? "Enable" : "Disable";

    /// <summary>Laufwerkswurzeln behalten ihren „\“ („D:\“), sonst ohne abschließenden „\“.</summary>
    private static string NormalizeHostFolder(string path)
    {
        var p = path.Trim();
        if (SandboxShare.IsUncPath(p))
            return p.TrimEnd('\\', '/');
        var full = Path.GetFullPath(p);
        return full.Length > 3 ? full.TrimEnd('\\', '/') : full;
    }

    private static string CleanName(string name)
    {
        // Zeichen, die in Ordnernamen nicht erlaubt sind, ersetzen (bei Laufwerken/Freigaben möglich).
        foreach (var c in Path.GetInvalidFileNameChars())
            name = name.Replace(c, '_');
        return name.Trim().TrimEnd('.');
    }
}
