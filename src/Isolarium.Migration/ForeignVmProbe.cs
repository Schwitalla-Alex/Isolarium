using System.Runtime.InteropServices;

namespace Isolarium.Migration;

/// <summary>Ermittelt die Umgebung für die Prüfung (Dateizugriffe; in Tests durch eine Attrappe ersetzt).</summary>
public interface IForeignVmProbe
{
    Task<ForeignVmEnvironment> ProbeAsync(ForeignVmInfo info, ForeignVmRequest request, CancellationToken cancellationToken = default);
}

/// <summary>Echte Ermittlung. Liest Quelldateien nur (Öffnen zum Lesen, um Sperren zu erkennen).</summary>
public sealed class ForeignVmProbe(IQemuImgLocator locator) : IForeignVmProbe
{
    private const int ErrorSharingViolation = 32;
    private const int ErrorLockViolation = 33;

    public Task<ForeignVmEnvironment> ProbeAsync(ForeignVmInfo info, ForeignVmRequest request, CancellationToken cancellationToken = default) =>
        Task.Run(() => Probe(info, request), cancellationToken);

    private ForeignVmEnvironment Probe(ForeignVmInfo info, ForeignVmRequest request)
    {
        var sourceFolders = info.Disks.Select(d => Path.GetDirectoryName(d.Path))
            .Append(info.ConfigFile is null ? null : Path.GetDirectoryName(info.ConfigFile))
            .OfType<string>()
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var target = request.TargetFolder.Trim();
        var targetExists = target.Length > 0 && SafeDirectoryExists(target);
        return new ForeignVmEnvironment
        {
            QemuImgPath = ForeignVmChecker.NeedsQemuImg(info) ? locator.Find() : null,
            LockedFiles = info.Disks.SelectMany(d => d.AllFiles.Count > 0 ? d.AllFiles : [d.Path]).Where(IsLocked).ToList(),
            LockFolders = info.Kind is ForeignSourceKind.VMware or ForeignSourceKind.DiskOnly
                ? sourceFolders.SelectMany(f => SafeGet(() => Directory.GetDirectories(f, "*.lck"))).ToList()
                : [],
            HasVmwareSuspendFile = info.Kind == ForeignSourceKind.VMware
                                   && sourceFolders.Any(f => SafeGet(() => Directory.GetFiles(f, "*.vmss")).Length > 0),
            FreeBytes = target.Length > 0 ? GetFreeBytes(target) : null,
            TargetFolderExists = targetExists,
            TargetWritable = targetExists ? CanWrite(target) : null,
            ExistingTargets = target.Length > 0 && !string.IsNullOrWhiteSpace(request.VmName)
                ? request.TargetPaths(info.Disks.Count).Where(File.Exists).ToList()
                : [],
        };
    }

    /// <summary>
    /// Gesperrt = ein anderes Programm hat die Datei zum Schreiben geöffnet (z. B. die laufende VM).
    /// Das Öffnen mit FileShare.Read schlägt dann fehl; gelesen wird dabei nichts.
    /// </summary>
    internal static bool IsLocked(string path)
    {
        try
        {
            if (!File.Exists(path))
                return false;
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            return false;
        }
        catch (IOException ex) when ((ex.HResult & 0xFFFF) is ErrorSharingViolation or ErrorLockViolation)
        {
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false; // anderer Fehler – meldet die Umwandlung verständlich
        }
    }

    private static bool CanWrite(string folder)
    {
        var test = Path.Combine(folder, $"~hvm-schreibtest-{Guid.NewGuid():N}.tmp");
        try
        {
            File.WriteAllBytes(test, []);
            File.Delete(test);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    /// <summary>Freier Platz des Laufwerks (auch UNC); der Ordner muss noch nicht existieren.</summary>
    public static long? GetFreeBytes(string folder)
    {
        string? current = Path.GetFullPath(folder);
        while (current is not null && !SafeDirectoryExists(current))
            current = Path.GetDirectoryName(current);
        if (current is null)
            return null;
        return GetDiskFreeSpaceEx(current.EndsWith('\\') ? current : current + "\\", out var free, out _, out _) ? (long)free : null;
    }

    private static bool SafeDirectoryExists(string path)
    {
        try
        {
            return Directory.Exists(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return false;
        }
    }

    private static string[] SafeGet(Func<string[]> query)
    {
        try
        {
            return query();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return [];
        }
    }

    [DllImport("kernel32.dll", EntryPoint = "GetDiskFreeSpaceExW", CharSet = CharSet.Unicode, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetDiskFreeSpaceEx(string directory, out ulong freeBytesAvailable, out ulong totalBytes, out ulong totalFreeBytes);
}
