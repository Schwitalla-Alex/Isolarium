using System.Xml.Linq;

namespace Isolarium.Sandbox;

/// <summary>Erzeugt die Konfiguration (Format der .wsb-Dateien) für eine Windows Sandbox.</summary>
public static class SandboxConfigBuilder
{
    /// <summary>Desktop des Benutzerkontos in der Sandbox.</summary>
    public const string SandboxDesktop = @"C:\Users\WDAGUtilityAccount\Desktop";

    /// <summary>Name, unter dem ein Ordner auf dem Desktop der Sandbox erscheint.</summary>
    public static string GetFolderName(string hostFolder)
    {
        var trimmed = hostFolder.Trim().TrimEnd('\\', '/');
        var name = Path.GetFileName(trimmed);
        if (string.IsNullOrEmpty(name))
        {
            // Ganzes Laufwerk („D:\“) oder Freigabe ohne Unterordner.
            var root = Path.GetPathRoot(hostFolder.Trim()) ?? "";
            name = root.Length >= 2 && root[1] == ':' ? $"Laufwerk {char.ToUpperInvariant(root[0])}" : "Freigabe";
        }

        return CleanName(name);
    }

    /// <summary>
    /// Name einer Freigabe auf dem Desktop: Ordnername bei Ordnern, bei ganzen Laufwerken z. B.
    /// „Laufwerk D (Daten)“, „USB E (Stick)“, „Netzlaufwerk S (Team)“.
    /// </summary>
    public static string GetDesktopName(SandboxShare share)
    {
        if (share.Kind != ShareKind.Drive || share.DriveLetter is not { } letter)
            return GetFolderName(share.Path);

        var prefix = share.DriveKind switch
        {
            DriveKind.Usb => "USB",
            DriveKind.Optical => "CD-DVD",
            DriveKind.Network => "Netzlaufwerk",
            _ => "Laufwerk",
        };
        var label = share.Label?.Trim();
        return CleanName(string.IsNullOrEmpty(label) ? $"{prefix} {letter}" : $"{prefix} {letter} ({label})");
    }

    /// <summary>Desktop-Namen aller Freigaben; doppelte Namen bekommen „ (2)“, „ (3)“ … angehängt.</summary>
    public static IReadOnlyList<string> GetDesktopNames(IReadOnlyList<SandboxShare> shares)
    {
        var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var names = new List<string>(shares.Count);
        foreach (var share in shares)
        {
            var name = GetDesktopName(share);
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
