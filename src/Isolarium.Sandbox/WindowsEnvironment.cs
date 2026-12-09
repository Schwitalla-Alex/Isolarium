using System.Management;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace Isolarium.Sandbox;

/// <summary>Echtes Dateisystem (kann bei Netzlaufwerken hängen – daher nur über <see cref="SandboxEnvironmentProbe"/> mit Zeitlimit).</summary>
public sealed class PhysicalPathProbe : IPathProbe
{
    public bool DirectoryExists(string path) => Directory.Exists(path);
    public bool FileExists(string path) => File.Exists(path);
}

/// <summary>Liest die Sandbox-Gruppenrichtlinien aus der Registry (ohne Administratorrechte).</summary>
public sealed class RegistrySandboxPolicyReader : ISandboxPolicyReader
{
    public const string PolicyKey = @"SOFTWARE\Policies\Microsoft\Windows\Sandbox";

    public SandboxPolicy Read()
    {
        using var key = Registry.LocalMachine.OpenSubKey(PolicyKey);
        return FromValues(name => key?.GetValue(name));
    }

    /// <summary>Wertnamen laut WindowsSandbox.admx; 0 = gesperrt, fehlt/sonst = erlaubt.</summary>
    public static SandboxPolicy FromValues(Func<string, object?> getValue)
    {
        bool Allowed(string name) => getValue(name) is not int value || value != 0;
        return new SandboxPolicy
        {
            Networking = Allowed("AllowNetworking"),
            MappedFolders = Allowed("AllowMappedFolders"),
            WriteToMappedFolders = Allowed("AllowWriteToMappedFolders"),
            Clipboard = Allowed("AllowClipboardRedirection"),
            Printer = Allowed("AllowPrinterRedirection"),
            AudioInput = Allowed("AllowAudioInput"),
            VideoInput = Allowed("AllowVideoInput"),
            VGpu = Allowed("AllowVGPU"),
        };
    }
}

/// <summary>Arbeitsspeicher über GlobalMemoryStatusEx.</summary>
public sealed class WindowsMemoryInfo : IMemoryInfo
{
    public (long TotalBytes, long FreeBytes) Read()
    {
        var status = new MemoryStatusEx { Length = (uint)Marshal.SizeOf<MemoryStatusEx>() };
        return GlobalMemoryStatusEx(ref status) ? ((long)status.TotalPhys, (long)status.AvailPhys) : (0, 0);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MemoryStatusEx
    {
        public uint Length;
        public uint MemoryLoad;
        public ulong TotalPhys;
        public ulong AvailPhys;
        public ulong TotalPageFile;
        public ulong AvailPageFile;
        public ulong TotalVirtual;
        public ulong AvailVirtual;
        public ulong AvailExtendedVirtual;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx buffer);
}

/// <summary>Geräte über Registry und WMI (ohne Administratorrechte).</summary>
public sealed class WindowsDeviceInfoProvider : IDeviceInfoProvider
{
    public DeviceInfo GetDevices() => new(HasMicrophone(), HasCamera(), HasPrinter(), IsVGpuSupported());

    /// <summary>Aktive Aufnahmegeräte (DeviceState 1 = aktiv).</summary>
    private static bool HasMicrophone()
    {
        using var capture = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\MMDevices\Audio\Capture");
        if (capture is null)
            return true; // Unbekannt – lieber keine falsche Meldung.
        foreach (var name in capture.GetSubKeyNames())
        {
            using var device = capture.OpenSubKey(name);
            if (device?.GetValue("DeviceState") is int state && state == 1)
                return true;
        }

        return false;
    }

    private static bool HasCamera() =>
        Any(@"root\cimv2", "SELECT Name FROM Win32_PnPEntity WHERE (PNPClass = 'Camera' OR PNPClass = 'Image') AND Status = 'OK'") ?? true;

    private static bool HasPrinter() => Any(@"root\cimv2", "SELECT Name FROM Win32_Printer") ?? true;

    /// <summary>
    /// GPU-Partitionierung (Grundlage für vGPU). Null, wenn nicht abfragbar (z. B. ohne Rechte
    /// auf root\virtualization\v2) – dann keine Meldung.
    /// </summary>
    private static bool? IsVGpuSupported() => Any(@"root\virtualization\v2", "SELECT Name FROM Msvm_PartitionableGpu");

    private static bool? Any(string scope, string query)
    {
        try
        {
            using var searcher = new ManagementObjectSearcher(new ManagementScope(scope), new ObjectQuery(query));
            using var results = searcher.Get();
            foreach (var item in results)
            {
                item.Dispose();
                return true;
            }

            return false;
        }
        catch (Exception ex) when (ex is ManagementException or COMException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}
