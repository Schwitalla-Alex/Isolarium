using Isolarium.Core.Localization;
using Isolarium.Migration.Resources;

namespace Isolarium.Migration;

/// <summary>Ergebnis der Analyse; räumt beim Dispose den temporären Ordner (entpackte .ova) auf.</summary>
public sealed class ForeignVmAnalysis : IDisposable
{
    public required ForeignVmInfo Info { get; init; }

    /// <summary>Temporärer Ordner der entpackten .ova; null bei anderen Quellen.</summary>
    public string? TempFolder { get; init; }

    public void Dispose() => ForeignVmAnalyzer.DeleteTempFolder(TempFolder);
}

/// <summary>
/// Wertet die gewählte Datei aus: Konfiguration (.vbox, .vmx, .ovf) lesen, bei einer einzelnen
/// Festplatte die passende Konfiguration im selben Ordner suchen, eine .ova entpacken und die
/// Kopfdaten aller Platten lesen. Die Quelle wird nur gelesen.
/// </summary>
public sealed class ForeignVmAnalyzer(IToolRunner tools, string tempRoot)
{
    /// <summary>Standard für temporäre Ordner: %TEMP%\Isolarium.</summary>
    public static string DefaultTempRoot => global::Isolarium.Core.AppDataPaths.TempRoot;

    /// <summary>Dateifilter für die Dateiauswahl (in der Oberflächensprache).</summary>
    public static string FileFilter => MigrationStrings.Analyze_FileFilter;

    private static readonly string[] DiskExtensions = [".vdi", ".vmdk", ".vhd"];
    private static readonly string[] ConfigExtensions = [".vbox", ".vmx", ".ovf"];

    /// <summary>Höchstens so viele Konfigurationsdateien werden bei der Suche gelesen.</summary>
    private const int MaxConfigCandidates = 20;

    /// <summary>tar.exe aus Windows (seit Windows 10 1803 enthalten).</summary>
    public static string TarPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "tar.exe");

    public async Task<ForeignVmAnalysis> AnalyzeAsync(string path, CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(path).ToLowerInvariant();
        if (extension == ".ova")
            return await AnalyzeOvaAsync(path, cancellationToken);

        var info = extension switch
        {
            ".vbox" or ".vmx" or ".ovf" => ReadConfig(path),
            _ when DiskExtensions.Contains(extension) => FromDisk(path),
            _ => throw new MigrationException(Loc.Format(MigrationStrings.Analyze_UnsupportedType, ("extension", extension))),
        };
        return new ForeignVmAnalysis { Info = Complete(info) };
    }

    // ---------------------------------------------------------------- Konfiguration

    private static ForeignVmInfo ReadConfig(string path)
    {
        var text = ReadText(path);
        return Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".vbox" => VirtualBoxConfigReader.Read(path, text),
            ".vmx" => VmxConfigReader.Read(path, text),
            _ => OvfReader.Read(path, text),
        };
    }

    private static string ReadText(string path)
    {
        try
        {
            var info = new FileInfo(path);
            if (info.Length > 16 * 1024 * 1024)
                throw new MigrationException(Loc.Format(MigrationStrings.Analyze_ConfigTooLarge, ("file", info.Name)));
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new MigrationException(Loc.Format(MigrationStrings.Analyze_CannotRead, ("file", Path.GetFileName(path)), ("reason", ex.Message)), ex);
        }
    }

    /// <summary>Nur eine Platte gewählt: passende Konfiguration im selben Ordner suchen.</summary>
    private static ForeignVmInfo FromDisk(string diskPath)
    {
        var full = Path.GetFullPath(diskPath);
        var folder = Path.GetDirectoryName(full)!;
        IEnumerable<string> candidates;
        try
        {
            candidates = Directory.EnumerateFiles(folder)
                .Where(f => ConfigExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
                .Take(MaxConfigCandidates)
                .ToList();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            candidates = [];
        }

        foreach (var candidate in candidates)
        {
            try
            {
                var info = ReadConfig(candidate);
                if (info.Disks.Any(d => SamePath(d.Path, full)))
                    return info with { SourceFile = diskPath };
            }
            catch (MigrationException)
            {
                // Andere oder beschädigte Konfiguration – weitersuchen.
            }
        }

        return new ForeignVmInfo
        {
            Kind = ForeignSourceKind.DiskOnly,
            SourceFile = diskPath,
            Name = Path.GetFileNameWithoutExtension(diskPath),
            Disks = [new ForeignDisk(full, DiskFileInspector.FormatFromExtension(full))],
        };
    }

    // ---------------------------------------------------------------- OVA

    private async Task<ForeignVmAnalysis> AnalyzeOvaAsync(string ovaPath, CancellationToken cancellationToken)
    {
        var temp = Path.Combine(tempRoot, "ova-" + Guid.NewGuid().ToString("N"));
        try
        {
            // Erst den Inhalt ansehen: keine absoluten Pfade und kein „..“ (Schutz vor Dateien außerhalb des Ordners).
            var list = await tools.RunAsync(TarPath, ["-tf", ovaPath], null, cancellationToken);
            if (list.ExitCode != 0)
                throw new MigrationException(Loc.Format(MigrationStrings.Analyze_OvaInvalid, ("file", Path.GetFileName(ovaPath)))) { TechnicalDetails = list.Combined };
            var entries = list.Output.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (entries.FirstOrDefault(e => !IsSafeEntry(e)) is { } unsafeEntry)
                throw new MigrationException(Loc.Format(MigrationStrings.Analyze_OvaUnsafePath, ("entry", unsafeEntry)));
            if (!entries.Any(e => e.EndsWith(".ovf", StringComparison.OrdinalIgnoreCase)))
                throw new MigrationException(Loc.Format(MigrationStrings.Analyze_OvaNoOvf, ("file", Path.GetFileName(ovaPath))));

            Directory.CreateDirectory(temp);
            var extract = await tools.RunAsync(TarPath, ["-xf", ovaPath, "-C", temp], null, cancellationToken);
            if (extract.ExitCode != 0)
                throw new MigrationException(Loc.Format(MigrationStrings.Analyze_OvaExtractFailed, ("file", Path.GetFileName(ovaPath)))) { TechnicalDetails = extract.Combined };

            var ovf = Directory.EnumerateFiles(temp, "*.ovf", SearchOption.AllDirectories).First();
            var info = OvfReader.Read(ovf, ReadText(ovf)) with { SourceFile = ovaPath };
            return new ForeignVmAnalysis { Info = Complete(info), TempFolder = temp };
        }
        catch
        {
            DeleteTempFolder(temp);
            throw;
        }
    }

    internal static bool IsSafeEntry(string entry)
    {
        var e = entry.Replace('\\', '/');
        return e.Length > 0 && !e.StartsWith('/') && !e.Contains(':') && !e.Split('/').Contains("..");
    }

    /// <summary>Löscht einen temporären Ordner der App (nur unterhalb von %TEMP%).</summary>
    public static void DeleteTempFolder(string? folder)
    {
        if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder))
            return;
        if (!Path.GetFullPath(folder).StartsWith(Path.GetFullPath(Path.GetTempPath()), StringComparison.OrdinalIgnoreCase))
            return;
        try
        {
            Directory.Delete(folder, recursive: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Bleibt liegen; %TEMP% räumt Windows auf.
        }
    }

    // ---------------------------------------------------------------- Platten und Snapshots

    /// <summary>Kopfdaten aller Platten lesen und Snapshot-Hinweise aus dem Ordner ergänzen.</summary>
    private static ForeignVmInfo Complete(ForeignVmInfo info)
    {
        var disks = new List<ForeignDisk>();
        var warnings = info.ReadWarnings.ToList();
        foreach (var disk in info.Disks)
        {
            try
            {
                var inspected = DiskFileInspector.Inspect(disk.Path);
                disks.Add(inspected with
                {
                    // Angaben aus der Konfiguration haben Vorrang, wenn der Kopf nichts liefert.
                    CapacityBytes = inspected.CapacityBytes ?? disk.CapacityBytes,
                    IsDifferencing = inspected.IsDifferencing || disk.IsDifferencing,
                    ParentHint = inspected.ParentHint ?? disk.ParentHint,
                });
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                disks.Add(disk);
                warnings.Add(Loc.Format(MigrationStrings.Analyze_HeaderUnreadable, ("file", disk.FileName), ("reason", ex.Message)));
            }
        }

        return info with
        {
            Disks = disks,
            SnapshotHints = [.. info.SnapshotHints, .. FindSnapshotHints(info)],
            ReadWarnings = warnings,
        };
    }

    private static IEnumerable<string> FindSnapshotHints(ForeignVmInfo info)
    {
        var baseFile = info.ConfigFile ?? info.Disks.FirstOrDefault()?.Path;
        if (baseFile is null || info.Kind == ForeignSourceKind.Ovf)
            yield break; // Ein OVF-Export enthält keine Snapshots.
        var folder = Path.GetDirectoryName(Path.GetFullPath(baseFile))!;

        // VirtualBox: Differenzplatten im Unterordner „Snapshots“.
        var snapshotFolder = Path.Combine(folder, "Snapshots");
        var vboxSnapshots = SafeFiles(snapshotFolder, "*.*")
            .Count(f => DiskExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()));
        if (vboxSnapshots > 0 && info.Kind is ForeignSourceKind.VirtualBox or ForeignSourceKind.DiskOnly)
            yield return Loc.Format(MigrationStrings.Analyze_VirtualBoxSnapshotDisks, ("count", vboxSnapshots));

        // VMware: .vmsd mit Snapshot-Zahl und Platten „Name-000001.vmdk“.
        if (info.Kind is ForeignSourceKind.VMware or ForeignSourceKind.DiskOnly)
        {
            foreach (var vmsd in SafeFiles(folder, "*.vmsd"))
            {
                int count;
                try
                {
                    count = VmxConfigReader.SnapshotCount(File.ReadAllText(vmsd));
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    continue;
                }

                if (count > 0)
                    yield return Loc.Format(MigrationStrings.Analyze_VmsdSnapshots, ("count", count), ("file", Path.GetFileName(vmsd)));
            }

            var deltas = SafeFiles(folder, "*.vmdk").Count(DiskFileInspector.IsDifferencingName);
            if (deltas > 0)
                yield return Loc.Format(MigrationStrings.Analyze_VmwareSnapshotDisks, ("count", deltas));
        }
    }

    private static IReadOnlyList<string> SafeFiles(string folder, string pattern)
    {
        try
        {
            return Directory.Exists(folder) ? Directory.GetFiles(folder, pattern) : [];
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return [];
        }
    }

    internal static bool SamePath(string a, string b) =>
        string.Equals(Path.GetFullPath(a).TrimEnd('\\'), Path.GetFullPath(b).TrimEnd('\\'), StringComparison.OrdinalIgnoreCase);
}
