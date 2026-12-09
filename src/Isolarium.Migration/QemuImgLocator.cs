using System.Text.Json;

namespace Isolarium.Migration;

/// <summary>Sucht qemu-img.exe (in Tests durch eine Attrappe ersetzt).</summary>
public interface IQemuImgLocator
{
    /// <summary>Selbst gewählter Pfad (wird gespeichert); null = automatisch suchen.</summary>
    string? CustomPath { get; set; }

    /// <summary>Pfad zu qemu-img.exe oder null.</summary>
    string? Find();
}

/// <summary>
/// Sucht qemu-img: selbst gewählter Pfad, Suchpfad (PATH), Installationsordner der QEMU-Pakete
/// für Windows und winget-Verknüpfungen. qemu-img wird nicht mitgeliefert (Lizenz GPL-2,
/// der Benutzer installiert es selbst).
/// </summary>
public sealed class QemuImgLocator : IQemuImgLocator
{
    /// <summary>
    /// winget-Paket mit aktuellen QEMU-Builds für Windows (enthält qemu-img.exe). Das Paket
    /// „cloudbase.qemu-img“ wird bewusst nicht angeboten: Version 2.3.0 von 2015.
    /// </summary>
    public const string WingetPackageId = "SoftwareFreedomConservancy.QEMU";

    public const string DownloadPage = "https://www.qemu.org/download/#windows";

    private const string FileName = "qemu-img.exe";

    private readonly string _settingsFile;
    private string? _customPath;

    public QemuImgLocator() : this(Path.Combine(
        global::Isolarium.Core.AppDataPaths.Root, "uebernahme.json"))
    {
    }

    public QemuImgLocator(string settingsFile)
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
        folders.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "qemu"));
        folders.Add(Path.Combine(localAppData, "Programs", "qemu"));
        folders.Add(Path.Combine(localAppData, "Microsoft", "WinGet", "Links"));

        foreach (var folder in folders)
        {
            var candidate = Path.Combine(folder, FileName);
            if (IsRealFile(candidate))
                return ResolveLink(candidate);
        }

        return null;
    }

    /// <summary>Nur echte Dateien zählen (keine leeren App-Ausführungsaliase).</summary>
    private static bool IsRealFile(string path)
    {
        try
        {
            var info = new FileInfo(path);
            if (!info.Exists)
                return false;
            var target = info.LinkTarget is null ? info : (FileInfo?)info.ResolveLinkTarget(returnFinalTarget: true);
            return target is { Exists: true, Length: > 0 };
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return false;
        }
    }

    private static string ResolveLink(string path)
    {
        var info = new FileInfo(path);
        return info.LinkTarget is null ? path : info.ResolveLinkTarget(returnFinalTarget: true)?.FullName ?? path;
    }

    private string? LoadCustomPath()
    {
        try
        {
            if (!File.Exists(_settingsFile))
                return null;
            using var doc = JsonDocument.Parse(File.ReadAllText(_settingsFile));
            return doc.RootElement.TryGetProperty("QemuImgPath", out var p) ? p.GetString() : null;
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
            File.WriteAllText(_settingsFile, JsonSerializer.Serialize(new { QemuImgPath = _customPath }));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Nicht gespeichert – gilt dann nur bis zum Beenden der App.
        }
    }
}
