using Isolarium.Core.Formatting;
using Isolarium.Core.Localization;
using Isolarium.Migration.Resources;

namespace Isolarium.Migration;

/// <summary>Was übernommen werden soll.</summary>
/// <param name="VmName">Name der neuen VM (bestimmt die Namen der VHDX-Dateien).</param>
/// <param name="TargetFolder">Ordner für die VHDX-Dateien.</param>
/// <param name="Generation">Gewählte Generation; null = noch nicht gewählt (Firmware unbekannt).</param>
public sealed record ForeignVmRequest(string VmName, string TargetFolder, int? Generation)
{
    /// <summary>Zielpfade in Plattenreihenfolge: Name.vhdx, Name-2.vhdx, …</summary>
    public IReadOnlyList<string> TargetPaths(int diskCount) =>
        Enumerable.Range(1, diskCount)
            .Select(i => Path.Combine(TargetFolder.Trim(), VmName.Trim() + (i == 1 ? "" : "-" + i) + ".vhdx"))
            .ToList();
}

/// <summary>Ermittelte Umgebung (Dateizugriffe), getrennt von der Bewertung.</summary>
public sealed record ForeignVmEnvironment
{
    /// <summary>Pfad zu qemu-img.exe; null = nicht gefunden.</summary>
    public string? QemuImgPath { get; init; }

    /// <summary>Quelldateien, die ein anderes Programm zum Schreiben geöffnet hat.</summary>
    public IReadOnlyList<string> LockedFiles { get; init; } = [];

    /// <summary>VMware-Sperrordner (*.lck): die VM läuft oder wurde nicht sauber beendet.</summary>
    public IReadOnlyList<string> LockFolders { get; init; } = [];

    /// <summary>VMware-Datei des gespeicherten Zustands (*.vmss) gefunden.</summary>
    public bool HasVmwareSuspendFile { get; init; }

    /// <summary>Freier Platz am Ziel; null = nicht ermittelbar (z. B. Laufwerk fehlt).</summary>
    public long? FreeBytes { get; init; }

    public bool TargetFolderExists { get; init; }

    /// <summary>Darf das Konto im Zielordner schreiben? null = nicht geprüft (Ordner fehlt).</summary>
    public bool? TargetWritable { get; init; }

    /// <summary>Zieldateien, die es schon gibt.</summary>
    public IReadOnlyList<string> ExistingTargets { get; init; } = [];
}

/// <summary>Ergebnis der Prüfung.</summary>
public sealed record ForeignVmCheckReport(IReadOnlyList<CheckResult> Checks)
{
    public bool HasErrors => Checks.Any(c => c.Status == CheckStatus.Error);
}

/// <summary>
/// Bewertet, ob eine fremde VM übernommen werden kann (reine Logik, ohne Dateizugriff).
/// Fehler sperren die Umwandlung, Warnungen nicht.
/// </summary>
public static class ForeignVmChecker
{
    /// <summary>Feste Reserve am Ziel zusätzlich zu 10 % der Quelle.</summary>
    public const long FixedReserveBytes = 2L * 1024 * 1024 * 1024;

    public static long RequiredWithReserve(long bytes) => bytes + bytes / 10 + FixedReserveBytes;

    /// <summary>Braucht die Umwandlung qemu-img? (VHD geht mit Convert-VHD, alles andere nicht.)</summary>
    public static bool NeedsQemuImg(ForeignVmInfo info) => info.Disks.Any(d => d.Format != DiskFormat.Vhd);

    public static ForeignVmCheckReport Check(ForeignVmInfo info, ForeignVmRequest request, ForeignVmEnvironment env)
    {
        var checks = new List<CheckResult>();
        AddSource(info, checks);
        AddDisks(info, checks);
        AddTool(info, env, checks);
        AddSnapshots(info, checks);
        AddRunning(info, env, checks);
        AddTarget(info, request, env, checks);
        AddGeneration(info, request, checks);
        AddGuest(info, request, checks);
        return new ForeignVmCheckReport(checks);
    }

    private static void AddSource(ForeignVmInfo info, List<CheckResult> checks)
    {
        if (info.Kind == ForeignSourceKind.DiskOnly)
            checks.Add(new(MigrationStrings.Check_Title_Source, CheckStatus.Info,
                Loc.Format(MigrationStrings.Check_Source_DiskOnly, ("file", Path.GetFileName(info.SourceFile))),
                MigrationStrings.Check_Source_DiskOnly_Action));
        else
            checks.Add(new(MigrationStrings.Check_Title_Source, CheckStatus.Ok,
                Loc.Format(MigrationStrings.Check_Source_Read, ("kind", KindKey(info.Kind)), ("file", Path.GetFileName(info.ConfigFile)),
                    ("details", Loc.List(
                    [
                        info.MemoryMB is { } mb ? Loc.Format(MigrationStrings.Check_Source_Memory, ("size", DisplayFormat.Bytes(mb * 1024 * 1024))) : null,
                        info.ProcessorCount is { } n ? Loc.Format(MigrationStrings.Check_Source_Processors, ("count", n)) : null,
                        Loc.Format(MigrationStrings.Check_Source_Disks, ("count", info.Disks.Count)),
                    ])))));

        foreach (var warning in info.ReadWarnings)
            checks.Add(new(MigrationStrings.Check_Title_SourceHint, CheckStatus.Warning, warning));
    }

    private static void AddDisks(ForeignVmInfo info, List<CheckResult> checks)
    {
        if (info.Disks.Count == 0)
        {
            checks.Add(new(MigrationStrings.Check_Title_Disks, CheckStatus.Error, MigrationStrings.Check_Disks_None));
            return;
        }

        foreach (var disk in info.Disks.Where(d => !d.Exists))
            checks.Add(new(MigrationStrings.Check_Title_DiskMissing, CheckStatus.Error,
                Loc.Format(MigrationStrings.Check_DiskMissing, ("path", disk.Path)),
                MigrationStrings.Check_DiskMissing_Action));

        var unsupported = info.Disks.Where(d => d.Format == DiskFormat.Unknown).ToList();
        foreach (var disk in unsupported)
            checks.Add(new(MigrationStrings.Check_Title_Format, CheckStatus.Error, Loc.Format(MigrationStrings.Check_Format_Unknown, ("file", disk.FileName))));

        if (info.Disks.All(d => d.Exists) && unsupported.Count == 0)
        {
            var size = DisplayFormat.Bytes(info.Disks.Sum(d => d.FileSizeBytes ?? 0));
            checks.Add(new(MigrationStrings.Check_Title_Disks, CheckStatus.Ok, info.Disks.Count == 1
                ? Loc.Format(MigrationStrings.Check_Disks_One, ("file", info.Disks[0].FileName), ("size", size))
                : Loc.Format(MigrationStrings.Check_Disks_Several, ("count", info.Disks.Count), ("file", info.Disks[0].FileName), ("size", size))));
        }
    }

    /// <summary>Auswahlwert für die Texte je Quelle (ICU „select“).</summary>
    private static string KindKey(ForeignSourceKind kind) => kind switch
    {
        ForeignSourceKind.VirtualBox => "virtualbox",
        ForeignSourceKind.VMware => "vmware",
        _ => "other",
    };

    private static void AddTool(ForeignVmInfo info, ForeignVmEnvironment env, List<CheckResult> checks)
    {
        if (!NeedsQemuImg(info))
        {
            checks.Add(new(MigrationStrings.Check_Title_Tool, CheckStatus.Ok, MigrationStrings.Check_Tool_Vhd));
            return;
        }

        checks.Add(env.QemuImgPath is { } path
            ? new(MigrationStrings.Check_Title_Tool, CheckStatus.Ok, Loc.Format(MigrationStrings.Check_Tool_Found, ("path", path)))
            : new(MigrationStrings.Check_Title_Tool, CheckStatus.Error, MigrationStrings.Check_Tool_Missing, MigrationStrings.Check_Tool_Missing_Action));
    }

    private static void AddSnapshots(ForeignVmInfo info, List<CheckResult> checks)
    {
        if (!info.HasSnapshots)
        {
            checks.Add(new(MigrationStrings.Check_Title_Snapshots, CheckStatus.Ok, MigrationStrings.Check_Snapshots_None));
            return;
        }

        var hints = info.SnapshotHints.ToList();
        hints.AddRange(info.Disks.Where(d => d.IsDifferencing)
            .Select(d => d.ParentHint is { } p
                ? Loc.Format(MigrationStrings.Check_Snapshots_DiffDiskWithParent, ("file", d.FileName), ("parent", p))
                : Loc.Format(MigrationStrings.Check_Snapshots_DiffDisk, ("file", d.FileName))));
        checks.Add(new(MigrationStrings.Check_Title_Snapshots, CheckStatus.Error,
            Loc.Format(MigrationStrings.Check_Snapshots_Found, ("hints", string.Join(" ", hints))),
            Loc.Format(MigrationStrings.Check_Snapshots_Action, ("kind", KindKey(info.Kind)))));
    }

    private static void AddRunning(ForeignVmInfo info, ForeignVmEnvironment env, List<CheckResult> checks)
    {
        if (env.LockedFiles.Count > 0 || env.LockFolders.Count > 0)
        {
            var reasons = env.LockedFiles.Select(f => Loc.Format(MigrationStrings.Check_SourceVm_LockedFile, ("file", Path.GetFileName(f))))
                .Concat(env.LockFolders.Select(f => Loc.Format(MigrationStrings.Check_SourceVm_LockFolder, ("folder", Path.GetFileName(f)))));
            checks.Add(new(MigrationStrings.Check_Title_SourceVm, CheckStatus.Error,
                Loc.Format(MigrationStrings.Check_SourceVm_Running, ("reasons", Loc.List(reasons))),
                MigrationStrings.Check_SourceVm_Running_Action));
        }
        else if (info.HasSavedState || env.HasVmwareSuspendFile)
            checks.Add(new(MigrationStrings.Check_Title_SourceVm, CheckStatus.Warning,
                MigrationStrings.Check_SourceVm_Saved, MigrationStrings.Check_SourceVm_Saved_Action));
        else
            checks.Add(new(MigrationStrings.Check_Title_SourceVm, CheckStatus.Ok, MigrationStrings.Check_SourceVm_Ok));
    }

    private static void AddTarget(ForeignVmInfo info, ForeignVmRequest request, ForeignVmEnvironment env, List<CheckResult> checks)
    {
        if (string.IsNullOrWhiteSpace(request.TargetFolder))
        {
            checks.Add(new(MigrationStrings.Check_Title_TargetFolder, CheckStatus.Error, MigrationStrings.Check_Target_Empty));
            return;
        }

        if (!env.TargetFolderExists && env.FreeBytes is null)
        {
            checks.Add(new(MigrationStrings.Check_Title_TargetFolder, CheckStatus.Error,
                Loc.Format(MigrationStrings.Check_Target_Unreachable, ("folder", request.TargetFolder))));
            return;
        }

        if (env.TargetWritable == false)
            checks.Add(new(MigrationStrings.Check_Title_TargetFolder, CheckStatus.Error,
                Loc.Format(MigrationStrings.Check_Target_NotWritable, ("folder", request.TargetFolder)),
                MigrationStrings.Check_Target_NotWritable_Action));
        else
            checks.Add(new(MigrationStrings.Check_Title_TargetFolder, CheckStatus.Ok,
                env.TargetFolderExists ? request.TargetFolder : Loc.Format(MigrationStrings.Check_Target_WillBeCreated, ("folder", request.TargetFolder))));

        foreach (var existing in env.ExistingTargets)
            checks.Add(new(MigrationStrings.Check_Title_TargetFile, CheckStatus.Error,
                Loc.Format(MigrationStrings.Convert_TargetExists, ("path", existing)),
                MigrationStrings.Check_TargetFile_Action));

        if (env.FreeBytes is not { } free)
            return;
        var used = info.Disks.Sum(d => d.FileSizeBytes ?? d.CapacityBytes ?? 0);
        var capacity = info.Disks.All(d => d.CapacityBytes is not null) ? info.Disks.Sum(d => d.CapacityBytes!.Value) : (long?)null;
        var required = RequiredWithReserve(used);
        if (free < required)
            checks.Add(new(MigrationStrings.Check_Title_Space, CheckStatus.Error,
                Loc.Format(MigrationStrings.Check_Space_TooLittle, ("free", DisplayFormat.Bytes(free)), ("required", DisplayFormat.Bytes(required))),
                MigrationStrings.Check_Space_TooLittle_Action));
        else if (info.Kind == ForeignSourceKind.Ovf && capacity is { } max && free < max + FixedReserveBytes)
            checks.Add(new(MigrationStrings.Check_Title_Space, CheckStatus.Warning,
                Loc.Format(MigrationStrings.Check_Space_OvfPacked, ("free", DisplayFormat.Bytes(free)), ("max", DisplayFormat.Bytes(max)))));
        else
            checks.Add(new(MigrationStrings.Check_Title_Space, CheckStatus.Ok,
                Loc.Format(MigrationStrings.Check_Space_Ok, ("free", DisplayFormat.Bytes(free)), ("required", DisplayFormat.Bytes(required)))));
    }

    private static void AddGeneration(ForeignVmInfo info, ForeignVmRequest request, List<CheckResult> checks)
    {
        var why = MigrationStrings.Check_Generation_Why;
        var title = MigrationStrings.Check_Title_Generation;
        switch (info.SuggestedGeneration, request.Generation)
        {
            case (null, null):
                checks.Add(new(title, CheckStatus.Warning, Loc.Format(MigrationStrings.Check_Generation_Unknown, ("why", why)),
                    MigrationStrings.Check_Generation_Unknown_Action));
                break;
            case (null, { } chosen):
                checks.Add(new(title, CheckStatus.Warning, Loc.Format(MigrationStrings.Check_Generation_UnknownChosen, ("chosen", chosen), ("why", why)),
                    MigrationStrings.Check_Generation_UnknownChosen_Action));
                break;
            case ({ } suggested, { } chosen) when chosen != suggested:
                checks.Add(new(title, CheckStatus.Warning, Loc.Format(MigrationStrings.Check_Generation_Mismatch,
                    ("firmware", FirmwareText(info.Firmware)), ("suggested", suggested), ("chosen", chosen), ("why", why))));
                break;
            case ({ } suggested, _):
                checks.Add(new(title, CheckStatus.Ok, Loc.Format(MigrationStrings.Check_Generation_Ok,
                    ("firmware", FirmwareText(info.Firmware)), ("suggested", suggested))));
                break;
        }
    }

    /// <summary>Name der Firmware (in allen Sprachen gleich).</summary>
    private static string FirmwareText(FirmwareType firmware) => firmware == FirmwareType.Efi ? "UEFI" : "BIOS";

    private static void AddGuest(ForeignVmInfo info, ForeignVmRequest request, List<CheckResult> checks)
    {
        var title = MigrationStrings.Check_Title_Guest;
        var os = info.GuestOsText;
        switch (info.GuestOs)
        {
            case GuestOsFamily.Windows:
                var kind = KindKey(info.Kind);
                checks.Add(new(title, CheckStatus.Warning,
                    os is null
                        ? Loc.Format(MigrationStrings.Check_Guest_Windows, ("kind", kind))
                        : Loc.Format(MigrationStrings.Check_Guest_WindowsWithOs, ("kind", kind), ("os", os)),
                    MigrationStrings.Check_Guest_Windows_Action));
                break;
            case GuestOsFamily.Linux:
                var secureBoot = request.Generation == 2 || (request.Generation is null && info.SuggestedGeneration == 2) ? "true" : "false";
                checks.Add(new(title, CheckStatus.Info, os is null
                    ? Loc.Format(MigrationStrings.Check_Guest_Linux, ("secureBoot", secureBoot))
                    : Loc.Format(MigrationStrings.Check_Guest_LinuxWithOs, ("secureBoot", secureBoot), ("os", os))));
                break;
            default:
                checks.Add(new(title, CheckStatus.Info, os is null
                    ? MigrationStrings.Check_Guest_Unknown
                    : Loc.Format(MigrationStrings.Check_Guest_UnknownWithOs, ("os", os))));
                break;
        }
    }
}
