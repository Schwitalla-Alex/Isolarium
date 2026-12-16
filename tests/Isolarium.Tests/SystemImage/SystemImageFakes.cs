using System.IO;
using Isolarium.SystemImage;

namespace Isolarium.Tests.SystemImage;

/// <summary>Attrappe des Rechners – Aufteilung wie ein typisches Notebook mit Hersteller-Partitionen.</summary>
internal sealed class FakeSystemInfo : ISystemInfo
{
    public const long GB = 1024L * 1024 * 1024;

    public string ComputerName { get; set; } = "PC01";
    public string WindowsDrive { get; set; } = "C:";

    public List<VolumeInfo> Volumes { get; } =
    [
        new() { DeviceId = @"\\?\Volume{a}\", Label = "SYSTEM", FileSystem = "FAT32", CapacityBytes = GB / 4, FreeBytes = GB / 8, DiskNumber = 0, GptType = "c12a7328-f81f-11d2-ba4b-00a0c93ec93b", IsSystemPartition = true },
        new() { DeviceId = @"\\?\Volume{c}\", DriveLetter = "C:", Label = "Windows", FileSystem = "NTFS", CapacityBytes = 920 * GB, FreeBytes = 285 * GB, DiskNumber = 0, GptType = "ebd0a0a2-b9e5-4433-87c0-68b6b72699c7", IsBootPartition = true },
        new() { DeviceId = @"\\?\Volume{r}\", Label = "", FileSystem = "NTFS", CapacityBytes = GB, FreeBytes = GB / 2, DiskNumber = 0, GptType = "de94bba4-06d1-4d40-a16a-bfd50179d6ac" },
        new() { DeviceId = @"\\?\Volume{s1}\", Label = "SR_AED", FileSystem = "FAT32", CapacityBytes = GB, FreeBytes = GB / 2, DiskNumber = 0, GptType = "ebd0a0a2-b9e5-4433-87c0-68b6b72699c7" },
        new() { DeviceId = @"\\?\Volume{s2}\", Label = "SR_IMAGE", FileSystem = "NTFS", CapacityBytes = 31 * GB, FreeBytes = GB, DiskNumber = 0, GptType = "ebd0a0a2-b9e5-4433-87c0-68b6b72699c7" },
        new() { DeviceId = @"\\?\Volume{g}\", DriveLetter = "G:", Label = "Google Drive", FileSystem = "FAT32", CapacityBytes = 920 * GB, FreeBytes = 285 * GB },
        new() { DeviceId = @"\\?\Volume{e}\", DriveLetter = "E:", Label = "Extern", FileSystem = "NTFS", CapacityBytes = 2000 * GB, FreeBytes = 1500 * GB, DiskNumber = 1 },
    ];

    public Dictionary<string, BitLockerState> BitLocker { get; } = new(StringComparer.OrdinalIgnoreCase) { ["C:"] = BitLockerState.Off };

    public Dictionary<string, TargetInfo> Targets { get; } = new(StringComparer.OrdinalIgnoreCase)
    {
        [@"E:\Abbilder"] = new() { Root = @"E:\", Exists = true, FileSystem = "NTFS", FreeBytes = 1500 * GB },
        [@"C:\Abbilder"] = new() { Root = @"C:\", Exists = true, FileSystem = "NTFS", FreeBytes = 285 * GB },
    };

    public HashSet<string> Files { get; } = new(StringComparer.OrdinalIgnoreCase);
    public ElevationKind Elevation { get; set; } = ElevationKind.ConsentPrompt;

    public IReadOnlyList<VolumeInfo> GetVolumes() => Volumes;
    public BitLockerState GetBitLockerState(string driveLetter) => BitLocker.GetValueOrDefault(driveLetter, BitLockerState.Unknown);
    /// <summary>Optional: Zielordner → Sperre, auf die die Prüfung dieses Ordners wartet (überlappende Prüfungen).</summary>
    public Dictionary<string, ManualResetEventSlim> TargetGates { get; } = new(StringComparer.OrdinalIgnoreCase);

    public TargetInfo GetTargetInfo(string folder)
    {
        if (TargetGates.TryGetValue(folder.TrimEnd('\\'), out var gate) && !gate.Wait(TimeSpan.FromSeconds(30)))
            throw new TimeoutException("TEST: Sperre nicht freigegeben");
        return Targets.GetValueOrDefault(folder.TrimEnd('\\')) ?? new TargetInfo { Root = Path.GetPathRoot(folder) ?? "", Exists = false };
    }
    public bool FileExists(string path) => Files.Contains(path);
    public ElevationKind GetElevationKind() => Elevation;
}

internal sealed class FakeLocator : IDisk2VhdLocator
{
    public string? Path { get; set; } = @"C:\Tools\disk2vhd64.exe";
    public string? CustomPath { get; set; }
    public string? Find() => CustomPath ?? Path;
}

internal sealed class FakeSignatureVerifier : ISignatureVerifier
{
    public SignatureResult Result { get; set; } = new(true, "Gültig signiert von Microsoft Corporation.", "Microsoft Corporation");
    public List<string> Verified { get; } = [];
    public SignatureResult Verify(string path) { Verified.Add(path); return Result; }
}
