using System.ComponentModel;
using System.Management;
using System.Runtime.InteropServices;
using System.Security.Principal;

namespace Isolarium.SystemImage;

/// <summary>Echte Angaben zum Rechner (WMI, Shell, Win32) – alles ohne Administratorrechte lesbar.</summary>
/// <param name="identity">Im Screenshot-Modus Platzhalter statt des echten Rechnernamens (Vorschlag für den Dateinamen).</param>
public sealed class WindowsSystemInfo(Isolarium.Core.DisplayIdentity? identity = null) : ISystemInfo
{
    public string ComputerName => (identity ?? Isolarium.Core.DisplayIdentity.Real).ComputerName(Environment.MachineName);

    public string WindowsDrive => Path.GetPathRoot(Environment.SystemDirectory)!.TrimEnd('\\');

    public IReadOnlyList<VolumeInfo> GetVolumes()
    {
        var partitions = new List<(int Disk, string[] AccessPaths, string? Gpt, int? Mbr, bool IsSystem, bool IsBoot)>();
        using (var searcher = new ManagementObjectSearcher(@"root\Microsoft\Windows\Storage",
                   "SELECT DiskNumber, AccessPaths, GptType, MbrType, IsSystem, IsBoot FROM MSFT_Partition"))
        {
            foreach (ManagementObject p in searcher.Get())
            {
                using (p)
                {
                    partitions.Add((
                        Convert.ToInt32(p["DiskNumber"]),
                        p["AccessPaths"] as string[] ?? [],
                        (p["GptType"] as string)?.Trim('{', '}').ToLowerInvariant(),
                        p["MbrType"] is null ? null : Convert.ToInt32(p["MbrType"]),
                        p["IsSystem"] is true,
                        p["IsBoot"] is true));
                }
            }
        }

        var volumes = new List<VolumeInfo>();
        // DriveType: 2 = Wechseldatenträger, 3 = Festplatte; 4 (Netzwerk) und 5 (CD/DVD) bietet Disk2vhd nicht an.
        using (var searcher = new ManagementObjectSearcher(
                   "SELECT DeviceID, DriveLetter, Label, FileSystem, Capacity, FreeSpace FROM Win32_Volume WHERE DriveType = 2 OR DriveType = 3"))
        {
            foreach (ManagementObject v in searcher.Get())
            {
                using (v)
                {
                    var deviceId = v["DeviceID"] as string ?? "";
                    var partition = partitions.FirstOrDefault(p =>
                        p.AccessPaths.Any(a => string.Equals(a, deviceId, StringComparison.OrdinalIgnoreCase)));
                    var hasPartition = partition.AccessPaths is { Length: > 0 };

                    volumes.Add(new VolumeInfo
                    {
                        DeviceId = deviceId,
                        DriveLetter = v["DriveLetter"] as string,
                        Label = v["Label"] as string ?? "",
                        FileSystem = v["FileSystem"] as string ?? "",
                        CapacityBytes = Convert.ToInt64(v["Capacity"] ?? 0L),
                        FreeBytes = Convert.ToInt64(v["FreeSpace"] ?? 0L),
                        DiskNumber = hasPartition ? partition.Disk : null,
                        GptType = hasPartition ? partition.Gpt : null,
                        MbrType = hasPartition ? partition.Mbr : null,
                        IsSystemPartition = hasPartition && partition.IsSystem,
                        IsBootPartition = hasPartition && partition.IsBoot,
                    });
                }
            }
        }

        return volumes;
    }

    /// <summary>
    /// Liest die Shell-Eigenschaft „System.Volume.BitLockerProtection“ (wie der Explorer, ohne
    /// Administratorrechte). Werte: 0/2 aus, 1 an, 3 wird verschlüsselt, 4 wird entschlüsselt,
    /// 5 angehalten, 6 an (gesperrt), 8 wartet auf Aktivierung (Daten mit offenem Schlüssel verschlüsselt).
    /// </summary>
    private static readonly object BitLockerGate = new();

    public BitLockerState GetBitLockerState(string driveLetter)
    {
        object? value = null;
        // Shell.Application im eigenen STA-Thread ansprechen.
        var thread = new Thread(() =>
        {
            object? shell = null, folder = null, self = null;
            try
            {
                var type = Type.GetTypeFromProgID("Shell.Application");
                if (type is null) return;
                shell = Activator.CreateInstance(type)!;
                folder = ((dynamic)shell).NameSpace(driveLetter.TrimEnd('\\') + "\\");
                if (folder is null) return;
                self = ((dynamic)folder).Self;
                value = ((dynamic)self!).ExtendedProperty("System.Volume.BitLockerProtection");
            }
            catch (Exception)
            {
                // Ein eigener Thread darf nie eine Ausnahme durchlassen – das beendet die App
                // (Absturz am 09.12.2026: InvalidComObjectException, siehe docs\Entscheidungen.md).
                // BitLocker gilt dann als „unbekannt“.
                value = null;
            }
            finally
            {
                // Shell-Objekte sofort freigeben. Sonst kann ein späterer Aufruf in einem neuen
                // Thread denselben (zwischengespeicherten) Shell-Ordner als Wrapper aus dem schon
                // beendeten Thread bekommen → InvalidComObjectException.
                Release(self);
                Release(folder);
                Release(shell);
            }
        }) { IsBackground = true, Name = "BitLocker-Abfrage" };
        thread.SetApartmentState(ApartmentState.STA);

        // Nur eine Abfrage gleichzeitig: Parallele Prüfungen (Dialog öffnet, Zielordner ändert
        // sich) teilen sich sonst die zwischengespeicherten Shell-Objekte.
        lock (BitLockerGate)
        {
            thread.Start();
            thread.Join(TimeSpan.FromSeconds(10));
        }

        try
        {
            return MapBitLocker(value is null ? null : Convert.ToInt32(value));
        }
        catch (Exception ex) when (ex is InvalidCastException or FormatException or OverflowException)
        {
            return BitLockerState.Unknown;
        }
    }

    private static void Release(object? comObject)
    {
        if (comObject is not null && Marshal.IsComObject(comObject))
        {
            try
            {
                Marshal.FinalReleaseComObject(comObject);
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidComObjectException)
            {
                // Schon getrennt – nichts mehr freizugeben.
            }
        }
    }

    public static BitLockerState MapBitLocker(int? value) => value switch
    {
        0 or 2 => BitLockerState.Off,
        1 or 6 or 8 => BitLockerState.On,
        3 => BitLockerState.Encrypting,
        4 => BitLockerState.Decrypting,
        5 => BitLockerState.Suspended,
        _ => BitLockerState.Unknown,
    };

    public TargetInfo GetTargetInfo(string folder)
    {
        var full = Path.GetFullPath(folder);
        var root = Path.GetPathRoot(full) ?? "";
        if (!root.EndsWith('\\')) root += "\\";
        var isUnc = full.StartsWith(@"\\", StringComparison.Ordinal);

        var info = new TargetInfo
        {
            Root = root,
            Exists = Directory.Exists(full),
            IsUncPath = isUnc,
            IsMappedNetworkDrive = !isUnc && GetDriveType(root) == DriveRemote,
        };
        if (!info.Exists)
            return info;

        var fs = new char[64];
        var fileSystem = GetVolumeInformation(root, null, 0, out _, out _, out _, fs, fs.Length)
            ? new string(fs).TrimEnd('\0')
            : "";
        var free = GetDiskFreeSpaceEx(full, out var available, out _, out _) ? (long)available : 0;
        return info with { FileSystem = fileSystem, FreeBytes = free };
    }

    public bool FileExists(string path) => File.Exists(path);

    public ElevationKind GetElevationKind()
    {
        using var identity = WindowsIdentity.GetCurrent();
        if (new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator))
            return ElevationKind.AlreadyElevated;

        // „Limited“: Administrator mit Benutzerkontensteuerung (geteiltes Token) → UAC fragt nur „Ja/Nein“.
        if (GetTokenInformation(identity.AccessToken.DangerousGetHandle(), TokenElevationTypeClass, out var type, sizeof(int), out _)
            && type == TokenElevationTypeLimited)
            return ElevationKind.ConsentPrompt;
        return ElevationKind.CredentialsPrompt;
    }

    // ------------------------------------------------------------------ Win32

    private const uint DriveRemote = 4;
    private const int TokenElevationTypeClass = 18;
    private const int TokenElevationTypeLimited = 3;

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern uint GetDriveType(string rootPathName);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetVolumeInformation(string rootPathName, char[]? volumeNameBuffer, int volumeNameSize,
        out uint serialNumber, out uint maxComponentLength, out uint fileSystemFlags, char[] fileSystemNameBuffer, int fileSystemNameSize);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetDiskFreeSpaceEx(string directoryName, out ulong freeBytesAvailable, out ulong totalBytes, out ulong totalFreeBytes);

    [DllImport("advapi32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetTokenInformation(IntPtr tokenHandle, int tokenInformationClass, out int tokenInformation, int length, out int returnLength);
}
