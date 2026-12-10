using Isolarium.Core.Formatting;

namespace Isolarium.SystemImage;

/// <summary>Was der Benutzer im Dialog angegeben hat.</summary>
public sealed record SystemImageRequest(string TargetFolder, string FileName)
{
    /// <summary>Vollständiger Pfad der VHDX.</summary>
    public string TargetPath => Path.Combine(TargetFolder.Trim(), FileName.Trim());
}

/// <summary>Ergebnis aller Prüfungen vor dem Start.</summary>
public sealed record SystemImageCheckReport(
    IReadOnlyList<CheckResult> Checks,
    IReadOnlyList<VolumeChoice> Volumes,
    string? Disk2VhdPath,
    long RequiredBytes)
{
    /// <summary>Bei einem Fehler ist „Starten“ gesperrt.</summary>
    public bool HasErrors => Checks.Any(c => c.Status == CheckStatus.Error);
}

/// <summary>Prüft vor dem Start, ob ein Systemabbild mit Disk2vhd gelingen kann.</summary>
public sealed class SystemImageChecker(ISystemInfo system, IDisk2VhdLocator locator, ISignatureVerifier signatures)
{
    /// <summary>Feste Reserve zusätzlich zu 10 % des belegten Platzes.</summary>
    public const long FixedReserveBytes = 10L * 1024 * 1024 * 1024;

    private const string EfiSystemGpt = "c12a7328-f81f-11d2-ba4b-00a0c93ec93b";
    private const string RecoveryGpt = "de94bba4-06d1-4d40-a16a-bfd50179d6ac";
    private const int RecoveryMbr = 0x27;

    /// <summary>Vorgabe für den Dateinamen: &lt;Computername&gt;-&lt;Datum&gt;.vhdx.</summary>
    public string DefaultFileName(DateTime today) => $"{system.ComputerName}-{today:yyyy-MM-dd}.vhdx";

    /// <summary>Platz, der am Ziel frei sein sollte: belegter Platz + 10 % + 10 GB.</summary>
    public static long RequiredWithReserve(long usedBytes) => usedBytes + usedBytes / 10 + FixedReserveBytes;

    public SystemImageCheckReport Run(SystemImageRequest request)
    {
        var checks = new List<CheckResult>();

        // 1. Werkzeug und Signatur
        var disk2Vhd = locator.Find();
        if (disk2Vhd is null)
        {
            checks.Add(new(SystemImageStrings.Check_Disk2Vhd_Title, CheckStatus.Error, SystemImageStrings.Check_Disk2Vhd_Missing,
                SystemImageStrings.Check_Disk2Vhd_MissingAction));
        }
        else
        {
            checks.Add(new(SystemImageStrings.Check_Disk2Vhd_Title, CheckStatus.Ok, disk2Vhd));
            var signature = signatures.Verify(disk2Vhd);
            checks.Add(signature.IsValidMicrosoftSignature
                ? new(SystemImageStrings.Check_Signature_Title, CheckStatus.Ok, signature.Message)
                : new(SystemImageStrings.Check_Signature_Title, CheckStatus.Error, signature.Message,
                    SystemImageStrings.Check_Signature_Action));
        }

        // 2. Volumes
        var volumes = ClassifyVolumes(system.GetVolumes(), system.WindowsDrive);
        var included = volumes.Where(v => v.Include).ToList();
        checks.Add(CheckVolumes(volumes));

        // 3. BitLocker auf den zu kopierenden Laufwerken
        foreach (var choice in included.Where(v => v.Volume.DriveLetter is not null))
            checks.Add(CheckBitLocker(choice.Volume.DriveLetter!, system.GetBitLockerState(choice.Volume.DriveLetter!)));

        // 4. Ziel
        var used = included.Sum(v => v.Volume.UsedBytes);
        var required = RequiredWithReserve(used);
        checks.AddRange(CheckTarget(request, used, required));

        // 5. Administratorrechte
        checks.Add(system.GetElevationKind() switch
        {
            ElevationKind.AlreadyElevated => new(SystemImageStrings.Check_Admin_Title, CheckStatus.Ok, SystemImageStrings.Check_Admin_AlreadyElevated),
            ElevationKind.ConsentPrompt => new(SystemImageStrings.Check_Admin_Title, CheckStatus.Info,
                SystemImageStrings.Check_Admin_Consent),
            _ => new(SystemImageStrings.Check_Admin_Title, CheckStatus.Warning,
                SystemImageStrings.Check_Admin_Credentials),
        });

        return new SystemImageCheckReport(checks, volumes, disk2Vhd, required);
    }

    /// <summary>
    /// Ordnet jedes Volume ein und empfiehlt, ob es in Disk2vhd angehakt werden soll: Windows-Laufwerk,
    /// EFI-Systempartition und Wiederherstellung ja; alles andere nein.
    /// </summary>
    public static IReadOnlyList<VolumeChoice> ClassifyVolumes(IReadOnlyList<VolumeInfo> volumes, string windowsDrive)
    {
        var windows = volumes.FirstOrDefault(v => string.Equals(v.DriveLetter, windowsDrive, StringComparison.OrdinalIgnoreCase))
                      ?? volumes.FirstOrDefault(v => v.IsBootPartition);
        var systemDisk = windows?.DiskNumber;

        var result = volumes.Select(v =>
        {
            if (v.DiskNumber is null)
                return new VolumeChoice(v, VolumeRole.Virtual, false, SystemImageStrings.Volume_Reason_Virtual);
            if (ReferenceEquals(v, windows))
                return new VolumeChoice(v, VolumeRole.Windows, true, SystemImageStrings.Volume_Reason_Windows);
            if (v.DiskNumber != systemDisk)
                return new VolumeChoice(v, VolumeRole.OtherDisk, false, SystemImageStrings.Volume_Reason_OtherDisk);
            if (v.IsSystemPartition || string.Equals(v.GptType, EfiSystemGpt, StringComparison.OrdinalIgnoreCase))
                return new VolumeChoice(v, VolumeRole.System, true, SystemImageStrings.Volume_Reason_System);
            if (string.Equals(v.GptType, RecoveryGpt, StringComparison.OrdinalIgnoreCase) || v.MbrType == RecoveryMbr)
                return new VolumeChoice(v, VolumeRole.Recovery, true, SystemImageStrings.Volume_Reason_Recovery);
            return new VolumeChoice(v, VolumeRole.OtherOnSystemDisk, false,
                SystemImageStrings.Volume_Reason_OtherOnSystemDisk);
        });

        return result.OrderByDescending(c => c.Include).ThenBy(c => c.Role).ToList();
    }

    private static CheckResult CheckVolumes(IReadOnlyList<VolumeChoice> volumes)
    {
        var title = SystemImageStrings.Check_Volumes_Title;
        if (!volumes.Any(v => v.Role == VolumeRole.Windows))
            return new(title, CheckStatus.Error, SystemImageStrings.Check_Volumes_NoWindows);
        if (!volumes.Any(v => v.Role == VolumeRole.System))
            return new(title, CheckStatus.Warning,
                SystemImageStrings.Check_Volumes_NoEfi);

        var include = volumes.Count(v => v.Include);
        var exclude = volumes.Count - include;
        return new(title, CheckStatus.Ok,
            Loc.Format(SystemImageStrings.Check_Volumes_Ok, ("include", include), ("exclude", exclude)));
    }

    private static CheckResult CheckBitLocker(string drive, BitLockerState state)
    {
        var title = Loc.Format(SystemImageStrings.Check_BitLocker_Title, ("drive", drive));
        var action = SystemImageStrings.Check_BitLocker_Action;
        return state switch
        {
            BitLockerState.Off => new(title, CheckStatus.Ok, SystemImageStrings.Check_BitLocker_Off),
            BitLockerState.On => new(title, CheckStatus.Error, SystemImageStrings.Check_BitLocker_On, action),
            BitLockerState.Suspended => new(title, CheckStatus.Error,
                SystemImageStrings.Check_BitLocker_Suspended, action),
            BitLockerState.Encrypting => new(title, CheckStatus.Error, SystemImageStrings.Check_BitLocker_Encrypting, action),
            BitLockerState.Decrypting => new(title, CheckStatus.Error,
                SystemImageStrings.Check_BitLocker_Decrypting, SystemImageStrings.Check_BitLocker_DecryptingAction),
            _ => new(title, CheckStatus.Warning, SystemImageStrings.Check_BitLocker_Unknown,
                SystemImageStrings.Check_BitLocker_UnknownAction),
        };
    }

    private IEnumerable<CheckResult> CheckTarget(SystemImageRequest request, long usedBytes, long requiredBytes)
    {
        var folder = (request.TargetFolder ?? "").Trim();
        var fileName = (request.FileName ?? "").Trim();

        // Zielordner
        if (folder.Length == 0)
        {
            yield return new(SystemImageStrings.Check_TargetFolder_Title, CheckStatus.Error, SystemImageStrings.Check_TargetFolder_Empty);
            yield break;
        }

        if (!Path.IsPathFullyQualified(folder))
        {
            yield return new(SystemImageStrings.Check_TargetFolder_Title, CheckStatus.Error, SystemImageStrings.Check_TargetFolder_NotFull);
            yield break;
        }

        var target = system.GetTargetInfo(folder);
        if (target.IsMappedNetworkDrive)
        {
            yield return new(SystemImageStrings.Check_TargetFolder_Title, CheckStatus.Error,
                SystemImageStrings.Check_TargetFolder_MappedDrive,
                SystemImageStrings.Check_TargetFolder_MappedDriveAction);
            yield break;
        }

        if (!target.Exists)
        {
            yield return new(SystemImageStrings.Check_TargetFolder_Title, CheckStatus.Error, SystemImageStrings.Check_TargetFolder_Missing);
            yield break;
        }

        yield return new(SystemImageStrings.Check_TargetFolder_Title, CheckStatus.Ok, folder);

        // Dateiname
        if (fileName.Length == 0)
            yield return new(SystemImageStrings.Check_FileName_Title, CheckStatus.Error, SystemImageStrings.Check_FileName_Empty);
        else if (fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            yield return new(SystemImageStrings.Check_FileName_Title, CheckStatus.Error, SystemImageStrings.Check_FileName_InvalidChars);
        else if (!fileName.EndsWith(".vhdx", StringComparison.OrdinalIgnoreCase))
            yield return new(SystemImageStrings.Check_FileName_Title, CheckStatus.Error, SystemImageStrings.Check_FileName_NotVhdx);
        else if (system.FileExists(request.TargetPath))
            yield return new(SystemImageStrings.Check_FileName_Title, CheckStatus.Error, SystemImageStrings.Check_FileName_Exists, SystemImageStrings.Check_FileName_ExistsAction);
        else
            yield return new(SystemImageStrings.Check_FileName_Title, CheckStatus.Ok, fileName);

        // Gleiches Laufwerk wie Windows
        var windowsRoot = system.WindowsDrive.TrimEnd('\\') + "\\";
        if (string.Equals(target.Root, windowsRoot, StringComparison.OrdinalIgnoreCase))
            yield return new(SystemImageStrings.Check_OwnDrive_Title, CheckStatus.Warning,
                Loc.Format(SystemImageStrings.Check_OwnDrive_Same, ("drive", system.WindowsDrive)),
                SystemImageStrings.Check_OwnDrive_SameAction);
        else
            yield return new(SystemImageStrings.Check_OwnDrive_Title, CheckStatus.Ok, Loc.Format(SystemImageStrings.Check_OwnDrive_Ok, ("drive", system.WindowsDrive)));

        // Dateisystem
        yield return CheckFileSystem(target);

        // Platz
        var (free, used, required) = (DisplayFormat.Bytes(target.FreeBytes), DisplayFormat.Bytes(usedBytes), DisplayFormat.Bytes(requiredBytes));
        if (target.FreeBytes < requiredBytes)
            yield return new(SystemImageStrings.Check_Space_Title, CheckStatus.Error,
                Loc.Format(SystemImageStrings.Check_Space_TooLittle, ("free", free), ("used", used), ("required", required)),
                SystemImageStrings.Check_Space_TooLittleAction);
        else
            yield return new(SystemImageStrings.Check_Space_Title, CheckStatus.Ok,
                Loc.Format(SystemImageStrings.Check_Space_Ok, ("free", free), ("used", used), ("required", required)));
    }

    private static CheckResult CheckFileSystem(TargetInfo target)
    {
        var title = SystemImageStrings.Check_FileSystem_Title;
        var fs = target.FileSystem.ToUpperInvariant();
        return fs switch
        {
            "NTFS" or "REFS" => new(title, CheckStatus.Ok, target.FileSystem),
            "EXFAT" => new(title, CheckStatus.Warning,
                SystemImageStrings.Check_FileSystem_ExFat,
                SystemImageStrings.Check_FileSystem_UseNtfsIfPossible),
            "FAT32" or "FAT" or "FAT16" or "FAT12" => new(title, CheckStatus.Error,
                Loc.Format(SystemImageStrings.Check_FileSystem_Fat, ("fileSystem", target.FileSystem)), SystemImageStrings.Check_FileSystem_UseNtfs),
            "" when target.IsUncPath => new(title, CheckStatus.Info, SystemImageStrings.Check_FileSystem_Network),
            _ => new(title, CheckStatus.Warning, Loc.Format(SystemImageStrings.Check_FileSystem_Unknown, ("fileSystem", target.FileSystem)), SystemImageStrings.Check_FileSystem_UseNtfsIfPossible),
        };
    }
}
