using System.Text.Json;

namespace Isolarium.SystemImage;

/// <summary>
/// Sucht Sysinternals Disk2vhd: selbst gewählter Pfad, Suchpfad (PATH), winget-Verknüpfungen und
/// winget-Paketordner der Sysinternals Suite. Disk2vhd wird nicht mit ausgeliefert.
/// </summary>
public sealed class Disk2VhdLocator : IDisk2VhdLocator
{
    /// <summary>winget-Paket, das Disk2vhd enthält (als Einzelpaket gibt es Disk2vhd dort nicht).</summary>
    public const string WingetPackageId = "Microsoft.Sysinternals.Suite";

    public const string DownloadPage = "https://learn.microsoft.com/sysinternals/downloads/disk2vhd";

    private static readonly string[] FileNames = Environment.Is64BitOperatingSystem
        ? ["disk2vhd64.exe", "disk2vhd.exe"]
        : ["disk2vhd.exe"];

    private readonly string _settingsFile;
    private string? _customPath;

    public Disk2VhdLocator() : this(Path.Combine(
        global::Isolarium.Core.AppDataPaths.Root, "systemabbild.json"))
    {
    }

    public Disk2VhdLocator(string settingsFile)
    {
        _settingsFile = settingsFile;
        _customPath = LoadCustomPath();
    }

    public string? CustomPath
    {
        get => _customPath;
        set
        {
            _customPath = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
            SaveCustomPath();
        }
    }

    public string? Find()
    {
        if (_customPath is not null && IsRealFile(_customPath))
            return _customPath;

        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var folders = new List<string>();
        folders.AddRange((Environment.GetEnvironmentVariable("PATH") ?? "")
            .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
        folders.Add(Path.Combine(localAppData, "Microsoft", "WinGet", "Links"));

        var packages = Path.Combine(localAppData, "Microsoft", "WinGet", "Packages");
        if (Directory.Exists(packages))
            folders.AddRange(Directory.EnumerateDirectories(packages, WingetPackageId + "*"));

        foreach (var name in FileNames)
            foreach (var folder in folders)
            {
                var candidate = Path.Combine(folder, name);
                if (IsRealFile(candidate))
                    return ResolveLink(candidate);
            }

        return null;
    }

    /// <summary>App-Aliase (0 Byte) lassen sich nicht auf ihre Signatur prüfen – nur echte Dateien zählen.</summary>
    private static bool IsRealFile(string path)
    {
        try
        {
            var info = new FileInfo(path);
            if (!info.Exists) return false;
            var target = info.LinkTarget is null ? info : (FileInfo?)info.ResolveLinkTarget(returnFinalTarget: true);
            return target is { Exists: true, Length: > 0 };
        }
        catch (IOException)
        {
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            return false;
        }
    }

    /// <summary>winget legt in „Links“ symbolische Verknüpfungen an – geprüft und gestartet wird das Ziel.</summary>
    private static string ResolveLink(string path)
    {
        var info = new FileInfo(path);
        return info.LinkTarget is null ? path : info.ResolveLinkTarget(returnFinalTarget: true)?.FullName ?? path;
    }

    private string? LoadCustomPath()
    {
        try
        {
            if (!File.Exists(_settingsFile)) return null;
            using var doc = JsonDocument.Parse(File.ReadAllText(_settingsFile));
            return doc.RootElement.TryGetProperty("Disk2VhdPath", out var p) ? p.GetString() : null;
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    private void SaveCustomPath()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_settingsFile)!);
            File.WriteAllText(_settingsFile, JsonSerializer.Serialize(new { Disk2VhdPath = _customPath }));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Nicht gespeichert – gilt dann nur bis zum Beenden der App.
        }
    }
}
