using System.Management;
using System.Runtime.InteropServices;
using System.Text;

namespace Isolarium.Sandbox;

/// <summary>Ein Laufwerk dieses Rechners.</summary>
/// <param name="Letter">Laufwerksbuchstabe (groß).</param>
/// <param name="Kind">Art des Laufwerks.</param>
/// <param name="Label">Bezeichnung (bei Netzlaufwerken der Name der Freigabe).</param>
/// <param name="TotalBytes">Größe; null, wenn unbekannt (z. B. Netzlaufwerk nicht erreichbar).</param>
/// <param name="IsReady">False z. B. bei leerem CD-Laufwerk oder Kartenleser ohne Karte.</param>
/// <param name="IsReadOnly">True bei CD/DVD und schreibgeschützten Datenträgern.</param>
/// <param name="NetworkPath">UNC-Pfad bei Netzlaufwerken.</param>
public sealed record DriveEntry(
    char Letter,
    DriveKind Kind,
    string? Label,
    long? TotalBytes,
    bool IsReady,
    bool IsReadOnly,
    string? NetworkPath = null)
{
    public string Root => $"{Letter}:\\";
}

/// <summary>Liest die Laufwerke dieses Rechners; in Tests durch eine Attrappe ersetzt.</summary>
public interface IDriveInfoProvider
{
    /// <summary>
    /// Schnelle Liste ohne Netzwerkzugriff und ohne WMI (für die laufenden Prüfungen):
    /// Art aus dem Laufwerkstyp, Netzlaufwerke mit UNC-Pfad, aber ohne Größe.
    /// </summary>
    IReadOnlyList<DriveEntry> GetDrives();

    /// <summary>
    /// Ausführliche Liste für „Laufwerk hinzufügen“: USB-Festplatten und virtuelle Laufwerke
    /// erkannt, Größen auch von Netzlaufwerken (höchstens <paramref name="networkTimeout"/> je Laufwerk).
    /// </summary>
    Task<IReadOnlyList<DriveEntry>> GetDetailedDrivesAsync(TimeSpan networkTimeout, CancellationToken cancellationToken = default);
}

/// <summary>Echte Laufwerke über die Windows-API (ohne Administratorrechte).</summary>
public sealed class WindowsDriveInfoProvider : IDriveInfoProvider
{
    private const uint FileReadOnlyVolume = 0x00080000;

    public IReadOnlyList<DriveEntry> GetDrives()
    {
        var mask = GetLogicalDrives();
        var drives = new List<DriveEntry>();
        for (var i = 0; i < 26; i++)
        {
            if ((mask & (1u << i)) == 0)
                continue;
            var letter = (char)('A' + i);
            var entry = ReadDrive(letter);
            if (entry is not null)
                drives.Add(entry);
        }

        // Getrennte Netzlaufwerke (z. B. „Z:“ mit Status „Nicht verfügbar“) fehlen in der Maske,
        // sind aber für die Meldung „nicht verbunden“ wichtig.
        foreach (var (letter, unc) in ReadRememberedNetworkDrives())
        {
            if (drives.All(d => d.Letter != letter))
                drives.Add(new DriveEntry(letter, DriveKind.Network, ShareName(unc), null, IsReady: false, IsReadOnly: false, unc));
        }

        return drives.OrderBy(d => d.Letter).ToList();
    }

    public async Task<IReadOnlyList<DriveEntry>> GetDetailedDrivesAsync(TimeSpan networkTimeout, CancellationToken cancellationToken = default)
    {
        var drives = await Task.Run(GetDrives, cancellationToken);
        var disks = await Task.Run(ReadPartitionBusTypes, cancellationToken);

        var result = new List<DriveEntry>();
        foreach (var drive in drives)
        {
            var entry = drive;
            if (drive.Kind == DriveKind.Fixed)
            {
                if (!disks.TryGetValue(drive.Letter, out var busType))
                    entry = entry with { Kind = disks.Count > 0 ? DriveKind.Virtual : DriveKind.Fixed };
                else if (busType == BusTypeUsb)
                    entry = entry with { Kind = DriveKind.Usb };
            }
            else if (drive.Kind == DriveKind.Network && drive.IsReady)
            {
                // Größe eines Netzlaufwerks: Server kann hängen – daher mit Zeitlimit.
                var size = await RunWithTimeout(() => GetTotalBytes(drive.Root), networkTimeout, cancellationToken);
                entry = entry with { TotalBytes = size, IsReady = size is not null };
            }

            result.Add(entry);
        }

        return result;
    }

    private const ushort BusTypeUsb = 7;

    private static async Task<long?> RunWithTimeout(Func<long?> read, TimeSpan timeout, CancellationToken cancellationToken)
    {
        try
        {
            return await Task.Run(read, CancellationToken.None).WaitAsync(timeout, cancellationToken);
        }
        catch (TimeoutException)
        {
            return null;
        }
    }

    private static DriveEntry? ReadDrive(char letter)
    {
        var root = $"{letter}:\\";
        var type = GetDriveTypeW(root);
        switch (type)
        {
            case DriveRemote:
            {
                var unc = GetNetworkPath(letter);
                // Keine Abfrage beim Server – die kann hängen. Erreichbarkeit prüft die Prüfung mit Zeitlimit.
                return new DriveEntry(letter, DriveKind.Network, unc is null ? null : ShareName(unc), null, IsReady: true, IsReadOnly: false, unc);
            }
            case DriveFixed or DriveRemovable or DriveCdRom or DriveRamDisk:
            {
                var kind = type switch
                {
                    DriveRemovable => DriveKind.Usb,
                    DriveCdRom => DriveKind.Optical,
                    _ => DriveKind.Fixed,
                };
                var label = new StringBuilder(261);
                var fs = new StringBuilder(261);
                var ready = GetVolumeInformationW(root, label, label.Capacity, out _, out _, out var flags, fs, fs.Capacity);
                var readOnly = kind == DriveKind.Optical || (ready && (flags & FileReadOnlyVolume) != 0);
                return new DriveEntry(letter, kind, ready ? label.ToString() : null, ready ? GetTotalBytes(root) : null, ready, readOnly);
            }
            default:
                return null;
        }
    }

    private static long? GetTotalBytes(string root) =>
        GetDiskFreeSpaceExW(root, out _, out var total, out _) ? (long)total : null;

    /// <summary>Name der Freigabe aus dem UNC-Pfad („\\server\Team“ → „Team“).</summary>
    public static string ShareName(string unc)
    {
        var parts = unc.Trim('\\').Split('\\', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length >= 2 ? parts[^1] : unc;
    }

    private static string? GetNetworkPath(char letter)
    {
        var length = 512;
        var buffer = new StringBuilder(length);
        return WNetGetConnectionW($"{letter}:", buffer, ref length) == 0 ? buffer.ToString() : null;
    }

    /// <summary>Dauerhaft verbundene Netzlaufwerke aus HKCU\Network (auch wenn gerade getrennt).</summary>
    private static IEnumerable<(char Letter, string Unc)> ReadRememberedNetworkDrives()
    {
        using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey("Network");
        if (key is null)
            yield break;
        foreach (var name in key.GetSubKeyNames())
        {
            if (name.Length != 1 || !char.IsAsciiLetter(name[0]))
                continue;
            using var sub = key.OpenSubKey(name);
            if (sub?.GetValue("RemotePath") is string unc && unc.Length > 0)
                yield return (char.ToUpperInvariant(name[0]), unc);
        }
    }

    /// <summary>Laufwerksbuchstabe → Bustyp des Datenträgers (WMI-Speicherverwaltung, ohne Adminrechte).</summary>
    private static Dictionary<char, ushort> ReadPartitionBusTypes()
    {
        var result = new Dictionary<char, ushort>();
        try
        {
            var scope = new ManagementScope(@"root\Microsoft\Windows\Storage");
            var busTypes = new Dictionary<uint, ushort>();
            using (var disks = new ManagementObjectSearcher(scope, new ObjectQuery("SELECT Number, BusType FROM MSFT_Disk")))
            {
                foreach (var disk in disks.Get())
                {
                    using (disk)
                    {
                        if (disk["Number"] is uint number && disk["BusType"] is ushort bus)
                            busTypes[number] = bus;
                    }
                }
            }

            using var partitions = new ManagementObjectSearcher(scope, new ObjectQuery("SELECT DriveLetter, DiskNumber FROM MSFT_Partition"));
            foreach (var partition in partitions.Get())
            {
                using (partition)
                {
                    var letter = partition["DriveLetter"] switch
                    {
                        char c => c,
                        ushort u => (char)u,
                        _ => '\0',
                    };
                    if (letter != '\0' && char.IsAsciiLetter(letter) && partition["DiskNumber"] is uint diskNumber)
                        result[char.ToUpperInvariant(letter)] = busTypes.GetValueOrDefault(diskNumber);
                }
            }
        }
        catch (Exception ex) when (ex is ManagementException or COMException or UnauthorizedAccessException)
        {
            // Ohne Speicherverwaltung bleibt es bei der einfachen Einteilung.
            result.Clear();
        }

        return result;
    }

    private const uint DriveRemovable = 2, DriveFixed = 3, DriveRemote = 4, DriveCdRom = 5, DriveRamDisk = 6;

    [DllImport("kernel32.dll")]
    private static extern uint GetLogicalDrives();

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern uint GetDriveTypeW(string root);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool GetVolumeInformationW(string root, StringBuilder volumeName, int volumeNameSize,
        out uint serialNumber, out uint maxComponentLength, out uint flags, StringBuilder fileSystemName, int fileSystemNameSize);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool GetDiskFreeSpaceExW(string directory, out ulong freeBytesAvailable, out ulong totalBytes, out ulong totalFreeBytes);

    [DllImport("mpr.dll", CharSet = CharSet.Unicode)]
    private static extern int WNetGetConnectionW(string localName, StringBuilder remoteName, ref int length);
}
