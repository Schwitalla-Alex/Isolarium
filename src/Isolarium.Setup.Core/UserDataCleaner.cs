namespace Isolarium.Setup.Core;

/// <summary>Ergebnis von <see cref="UserDataCleaner.Delete"/>.</summary>
public sealed record UserDataCleanupResult(int DeletedFiles, IReadOnlyList<string> KeptDiskFiles);

/// <summary>
/// Löscht bei der Deinstallation – nur auf ausdrücklichen Wunsch – die Daten von Isolarium im Datenordner
/// (%LOCALAPPDATA%\Isolarium). Gelöscht werden ausschließlich bekannte Dateien und Ordner der App (Liste unten).
/// Virtuelle Festplatten, Checkpoints, VM-Konfigurationen und ISO-Abbilder bleiben immer liegen, auch wenn sie in
/// einem dieser Ordner stehen; Verknüpfungen auf andere Ordner (Junctions, symbolische Links) werden nicht verfolgt.
/// Virtuelle Maschinen selbst sind keine Dateien hier – Hyper-V wird nie aufgerufen.
/// </summary>
public static class UserDataCleaner
{
    /// <summary>Dateien der App direkt im Datenordner (samt „.tmp“/„.defekt“-Fassungen).</summary>
    public static readonly IReadOnlyList<string> KnownFiles =
    [
        "einstellungen.json",
        "uebernahme.json",
        "systemabbild.json",
        "systemabbilder.json",
        Path.Combine("Sandbox", "laufend.json"),
    ];

    /// <summary>Ordner der App: Sandbox-Profile (.wsb), Fehlerprotokolle, Statusdateien der Abbild-Läufe.</summary>
    public static readonly IReadOnlyList<string> KnownFolders =
    [
        Path.Combine("Sandbox", "Profile"),
        "Logs",
        "Systemabbild",
    ];

    /// <summary>Dateiendungen, die nie gelöscht werden (Festplatten, Checkpoints, VM-Dateien, Abbilder).</summary>
    public static readonly IReadOnlySet<string> ProtectedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        ".vhd", ".vhdx", ".avhd", ".avhdx", ".vmcx", ".vmrs", ".vmgs", ".vsv", ".bin", ".iso",
    };

    public static bool IsProtected(string path) => ProtectedExtensions.Contains(Path.GetExtension(path));

    public static UserDataCleanupResult Delete(string dataDirectory)
    {
        var root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(dataDirectory));
        if (!Directory.Exists(root))
            return new UserDataCleanupResult(0, []);

        var deleted = 0;

        // Bekannte Dateien und ihre Begleiter („einstellungen.json.tmp“, „systemabbilder.json.defekt“)
        foreach (var known in KnownFiles)
        {
            var path = Path.Combine(root, known);
            var folder = Path.GetDirectoryName(path)!;
            if (!Directory.Exists(folder) || IsReparsePoint(folder))
                continue;
            var name = Path.GetFileName(path);
            foreach (var file in Directory.EnumerateFiles(folder))
            {
                var fileName = Path.GetFileName(file);
                if ((fileName.Equals(name, StringComparison.OrdinalIgnoreCase)
                     || fileName.StartsWith(name + ".", StringComparison.OrdinalIgnoreCase))
                    && !IsProtected(file) && TryDelete(file))
                    deleted++;
            }
        }

        // Bekannte Ordner: alles außer geschützten Dateien, ohne Verknüpfungen zu folgen
        foreach (var known in KnownFolders)
        {
            var folder = Path.Combine(root, known);
            if (Directory.Exists(folder) && !IsReparsePoint(folder))
                deleted += DeleteContents(folder);
        }

        RemoveEmptyFolders(root);
        InstallService.TryDeleteEmptyDirectory(root);

        var kept = Directory.Exists(root) ? FindProtectedFiles(root) : [];
        return new UserDataCleanupResult(deleted, kept);
    }

    private static int DeleteContents(string folder)
    {
        var deleted = 0;
        foreach (var file in Directory.EnumerateFiles(folder))
        {
            if (!IsProtected(file) && !IsReparsePoint(file) && TryDelete(file))
                deleted++;
        }
        foreach (var sub in Directory.EnumerateDirectories(folder))
        {
            if (!IsReparsePoint(sub))
                deleted += DeleteContents(sub);
        }
        return deleted;
    }

    private static void RemoveEmptyFolders(string folder)
    {
        foreach (var sub in Directory.EnumerateDirectories(folder).ToList())
        {
            if (IsReparsePoint(sub))
                continue;
            RemoveEmptyFolders(sub);
            InstallService.TryDeleteEmptyDirectory(sub);
        }
    }

    /// <summary>Alle geschützten Dateien unter dem Ordner (für die Abschlussseite), ohne Verknüpfungen zu folgen.</summary>
    public static IReadOnlyList<string> FindProtectedFiles(string folder)
    {
        var result = new List<string>();
        Collect(folder, result);
        result.Sort(StringComparer.OrdinalIgnoreCase);
        return result;

        static void Collect(string dir, List<string> found)
        {
            try
            {
                found.AddRange(Directory.EnumerateFiles(dir).Where(IsProtected));
                foreach (var sub in Directory.EnumerateDirectories(dir))
                    if (!IsReparsePoint(sub))
                        Collect(sub, found);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
    }

    private static bool IsReparsePoint(string path)
    {
        try { return File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return true; }
    }

    private static bool TryDelete(string file)
    {
        try
        {
            File.SetAttributes(file, FileAttributes.Normal);
            File.Delete(file);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return false; }
    }
}
