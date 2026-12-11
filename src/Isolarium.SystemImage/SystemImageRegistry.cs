using System.Text.Json;
using Isolarium.Core.Formatting;

namespace Isolarium.SystemImage;

/// <summary>Ein Abbild in der Liste der App.</summary>
/// <param name="Path">Vollständiger Pfad der VHDX.</param>
/// <param name="AddedAt">Wann es in die Liste kam (erstellt oder hinzugefügt).</param>
public sealed record SystemImageEntry(string Path, DateTime AddedAt);

/// <summary>
/// Liste der Abbilder, die die App erstellt hat oder die hinzugefügt wurden
/// (%LOCALAPPDATA%\Isolarium\systemabbilder.json). Nur die Liste – die VHDX-Dateien
/// selbst werden hier nie angefasst.
/// </summary>
public sealed class SystemImageRegistry(string file)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static string DefaultFile => Path.Combine(
        global::Isolarium.Core.AppDataPaths.Root, "systemabbilder.json");

    public string File { get; } = file;

    /// <summary>Alle Einträge. Eine beschädigte Datei wird als „.defekt“ beiseitegelegt.</summary>
    public IReadOnlyList<SystemImageEntry> List()
    {
        if (!System.IO.File.Exists(File))
            return [];
        try
        {
            var entries = JsonSerializer.Deserialize<List<SystemImageEntry>>(System.IO.File.ReadAllText(File), JsonOptions) ?? [];
            return entries.Where(e => !string.IsNullOrWhiteSpace(e.Path)).ToList();
        }
        catch (JsonException)
        {
            // Nicht überschreiben, was vielleicht noch zu retten ist.
            System.IO.File.Move(File, File + ".defekt", overwrite: true);
            return [];
        }
    }

    public bool Contains(string path) => List().Any(e => SamePath(e.Path, path));

    /// <summary>Trägt ein Abbild ein. False, wenn es schon in der Liste steht.</summary>
    public bool Add(string path, DateTime now)
    {
        var entries = List().ToList();
        if (entries.Any(e => SamePath(e.Path, path)))
            return false;
        entries.Add(new SystemImageEntry(Normalize(path), now));
        Save(entries);
        return true;
    }

    /// <summary>Entfernt nur den Listeneintrag.</summary>
    public void Remove(string path)
    {
        var entries = List().ToList();
        if (entries.RemoveAll(e => SamePath(e.Path, path)) > 0)
            Save(entries);
    }

    /// <summary>Ordnet einen Eintrag einer verschobenen Datei zu. False, wenn die neue Datei schon ein anderer Eintrag ist.</summary>
    public bool Reassign(string oldPath, string newPath)
    {
        var entries = List().ToList();
        if (entries.Any(e => SamePath(e.Path, newPath) && !SamePath(e.Path, oldPath)))
            return false;
        var index = entries.FindIndex(e => SamePath(e.Path, oldPath));
        if (index < 0)
            return false;
        entries[index] = entries[index] with { Path = Normalize(newPath) };
        Save(entries);
        return true;
    }

    private void Save(List<SystemImageEntry> entries)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(File)!);
        var temp = File + ".tmp";
        System.IO.File.WriteAllText(temp, JsonSerializer.Serialize(entries, JsonOptions));
        System.IO.File.Move(temp, File, overwrite: true);
    }

    public static bool SamePath(string a, string b) =>
        string.Equals(Normalize(a), Normalize(b), StringComparison.OrdinalIgnoreCase);

    private static string Normalize(string path)
    {
        var p = path.Trim().Replace('/', '\\');
        try
        {
            return Path.GetFullPath(p);
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            return p;
        }
    }
}

/// <summary>Zustand eines Abbild-Eintrags.</summary>
public enum SystemImageState
{
    /// <summary>Datei ist da.</summary>
    Present,

    /// <summary>Laufwerk bzw. Freigabe erreichbar, die Datei aber nicht da (verschoben oder gelöscht).</summary>
    FileMissing,

    /// <summary>Laufwerk nicht angeschlossen bzw. Netzwerkpfad nicht erreichbar – die Datei gibt es vermutlich noch.</summary>
    DriveMissing,
}

/// <summary>Ergebnis der Prüfung eines Abbild-Eintrags.</summary>
/// <param name="Location">Laufwerk („E:“) oder Freigabe („\\server\freigabe“).</param>
public sealed record SystemImageStatus(SystemImageState State, string Location, long? SizeBytes = null, DateTime? ModifiedAt = null)
{
    public bool IsUnc => Location.StartsWith(@"\\", StringComparison.Ordinal);

    public string Text => State switch
    {
        SystemImageState.Present => DisplayFormat.Join(DisplayFormat.Bytes(SizeBytes ?? 0), ModifiedAt is { } modified ? DisplayFormat.Date(modified) : null),
        SystemImageState.FileMissing => SystemImageStrings.Status_FileMissing,
        _ when IsUnc => Loc.Format(SystemImageStrings.Status_NetworkUnreachable, ("location", Location)),
        _ => Loc.Format(SystemImageStrings.Status_DriveMissing, ("location", Location)),
    };
}

/// <summary>Größe und Datum einer Datei.</summary>
public sealed record ImageFileInfo(long SizeBytes, DateTime ModifiedAt);

/// <summary>Dateizugriff für die Abbild-Liste (in Tests durch eine Attrappe ersetzt).</summary>
public interface ISystemImageFiles
{
    /// <summary>Ist das Laufwerk bzw. die Freigabe (z. B. „E:\“, „\\server\freigabe“) erreichbar?</summary>
    bool IsRootAvailable(string root);

    /// <summary>Größe und Datum; null, wenn es die Datei nicht gibt.</summary>
    ImageFileInfo? GetFile(string path);

    void Delete(string path);

    /// <summary>Prüft einen Eintrag (die echte Umsetzung im Hintergrund und mit Zeitlimit).</summary>
    Task<SystemImageStatus> EvaluateAsync(string path) => Task.FromResult(SystemImageEvaluator.Evaluate(path, this));
}

/// <summary>Bewertet Abbild-Einträge: vorhanden, Datei fehlt oder Laufwerk fehlt.</summary>
public static class SystemImageEvaluator
{
    /// <summary>„E:“ bzw. „\\server\freigabe“ eines Pfads.</summary>
    public static string LocationOf(string path)
    {
        var root = Path.GetPathRoot(path.Trim()) ?? "";
        return root.TrimEnd('\\');
    }

    public static SystemImageStatus Evaluate(string path, ISystemImageFiles files)
    {
        var location = LocationOf(path);
        if (location.Length == 0 || !files.IsRootAvailable(location + "\\"))
            return new(SystemImageState.DriveMissing, location);

        return files.GetFile(path) is { } info
            ? new(SystemImageState.Present, location, info.SizeBytes, info.ModifiedAt)
            : new(SystemImageState.FileMissing, location);
    }
}

/// <summary>
/// Echte Dateien – mit Zeitlimit, damit ein hängendes Netzlaufwerk die Liste nicht einfriert.
/// Hängt eine Abfrage noch, startet für dieselbe Datei keine neue; sie gilt solange als nicht erreichbar.
/// </summary>
public sealed class PhysicalSystemImageFiles : ISystemImageFiles
{
    private readonly Dictionary<string, Task<SystemImageStatus>> _running = new(StringComparer.OrdinalIgnoreCase);
    private readonly object _lock = new();

    public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(3);

    public bool IsRootAvailable(string root) => Directory.Exists(root);

    public ImageFileInfo? GetFile(string path)
    {
        var info = new FileInfo(path);
        return info.Exists ? new ImageFileInfo(info.Length, info.LastWriteTime) : null;
    }

    public void Delete(string path) => System.IO.File.Delete(path);

    /// <summary>Prüft einen Eintrag im Hintergrund, höchstens <see cref="Timeout"/> lang.</summary>
    public async Task<SystemImageStatus> EvaluateAsync(string path)
    {
        Task<SystemImageStatus> task;
        lock (_lock)
        {
            if (!_running.TryGetValue(path, out task!))
            {
                task = Task.Run(() => SystemImageEvaluator.Evaluate(path, this));
                _running[path] = task;
                _ = task.ContinueWith(_ => { lock (_lock) _running.Remove(path); }, TaskScheduler.Default);
            }
        }

        try
        {
            return await task.WaitAsync(Timeout);
        }
        catch (TimeoutException)
        {
            return new(SystemImageState.DriveMissing, SystemImageEvaluator.LocationOf(path));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new(SystemImageState.DriveMissing, SystemImageEvaluator.LocationOf(path));
        }
    }
}
