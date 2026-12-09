using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace Isolarium.Migration;

/// <summary>Ordnet Betriebssystem-Bezeichnungen (VirtualBox OSType, VMware guestOS, OVF) einer Familie zu.</summary>
public static class GuestOsClassifier
{
    private static readonly string[] LinuxWords =
    [
        "linux", "ubuntu", "debian", "fedora", "redhat", "rhel", "centos", "opensuse", "suse", "sles", "archlinux",
        "oracle", "gentoo", "mandriva", "mint", "rocky", "alma", "kali", "manjaro", "turbolinux", "xandros",
        "other3xlinux", "other4xlinux", "other5xlinux", "other6xlinux",
    ];

    public static GuestOsFamily Classify(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return GuestOsFamily.Unknown;
        var t = text.Trim().ToLowerInvariant();
        if (t.StartsWith("win", StringComparison.Ordinal) || t.Contains("windows", StringComparison.Ordinal))
            return GuestOsFamily.Windows;
        if (LinuxWords.Any(w => t.Contains(w, StringComparison.Ordinal)))
            return GuestOsFamily.Linux;
        return t is "other" or "other-64" or "otherguest" or "otherguest64" ? GuestOsFamily.Unknown : GuestOsFamily.Other;
    }
}

/// <summary>Liest eine VirtualBox-Konfiguration (.vbox).</summary>
public static class VirtualBoxConfigReader
{
    /// <param name="configPath">Pfad der .vbox-Datei (für relative Plattenpfade).</param>
    public static ForeignVmInfo Read(string configPath, string xml)
    {
        var root = ParseXml(xml, configPath);
        var machine = root.Descendants().FirstOrDefault(e => e.Name.LocalName == "Machine")
                      ?? throw new MigrationException($"„{Path.GetFileName(configPath)}“ enthält keine VirtualBox-Maschine.");
        return ReadMachine(machine, configPath, ForeignSourceKind.VirtualBox);
    }

    /// <summary>Liest ein &lt;Machine&gt;-Element (auch eingebettet in eine OVF-Datei).</summary>
    internal static ForeignVmInfo ReadMachine(XElement machine, string configPath, ForeignSourceKind kind)
    {
        var folder = Path.GetDirectoryName(Path.GetFullPath(configPath)) ?? "";

        // Nur der aktuelle Zustand: Elemente innerhalb von <Snapshot> beschreiben alte Stände.
        var current = machine.Descendants().Where(e => !e.Ancestors().Any(a => a.Name.LocalName == "Snapshot")).ToList();
        XElement? First(string name) => current.FirstOrDefault(e => e.Name.LocalName == name);

        var cpu = First("CPU");
        var memory = First("Memory");
        var firmware = First("Firmware");
        var osType = (string?)machine.Attribute("OSType");

        // Platten: Medienregister (verschachtelte HardDisk = Differenzplatte) und angehängte Geräte.
        var hardDisks = machine.Descendants().Where(e => e.Name.LocalName == "HardDisk" && e.Attribute("uuid") is not null)
            .GroupBy(e => NormalizeUuid((string)e.Attribute("uuid")!))
            .ToDictionary(g => g.Key, g => g.First());

        var disks = new List<ForeignDisk>();
        var warnings = new List<string>();
        foreach (var device in current.Where(e => e.Name.LocalName == "AttachedDevice"
                                                  && string.Equals((string?)e.Attribute("type"), "HardDisk", StringComparison.OrdinalIgnoreCase)))
        {
            var uuid = device.Elements().FirstOrDefault(e => e.Name.LocalName == "Image")?.Attribute("uuid")?.Value;
            if (uuid is null)
                continue;
            if (!hardDisks.TryGetValue(NormalizeUuid(uuid), out var disk))
            {
                warnings.Add($"Eine angehängte Platte ({uuid}) steht nicht in dieser Konfiguration (vermutlich in der globalen Medienliste von VirtualBox) und wird nicht übernommen.");
                continue;
            }

            var location = (string?)disk.Attribute("location") ?? "";
            var isDiff = disk.Parent?.Name.LocalName == "HardDisk";
            var parent = isDiff ? (string?)disk.Parent!.Attribute("location") : null;
            disks.Add(new ForeignDisk(Resolve(folder, location), FormatOf((string?)disk.Attribute("format"), location), null, isDiff,
                parent is null ? null : Path.GetFileName(parent)));
        }

        // Mehrere Controller: SATA/IDE/SCSI in Dateireihenfolge, innerhalb nach Port und Gerät.
        var ordered = disks; // AttachedDevice-Reihenfolge der Datei entspricht der Anzeige in VirtualBox

        var snapshots = new List<string>();
        if (machine.Elements().Any(e => e.Name.LocalName == "Snapshot") || machine.Attribute("currentSnapshot") is not null)
        {
            var count = machine.Descendants().Count(e => e.Name.LocalName == "Snapshot");
            snapshots.Add(count == 1 ? "Die VM hat einen Snapshot." : $"Die VM hat {count} Snapshots.");
        }

        return new ForeignVmInfo
        {
            Kind = kind,
            SourceFile = configPath,
            ConfigFile = configPath,
            Name = (string?)machine.Attribute("name"),
            MemoryMB = long.TryParse((string?)memory?.Attribute("RAMSize"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var mb) ? mb : null,
            ProcessorCount = int.TryParse((string?)cpu?.Attribute("count"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) ? n : 1,
            // Ohne <Firmware> verwendet VirtualBox BIOS.
            Firmware = ((string?)firmware?.Attribute("type"))?.StartsWith("EFI", StringComparison.OrdinalIgnoreCase) == true
                ? FirmwareType.Efi
                : FirmwareType.Bios,
            GuestOs = GuestOsClassifier.Classify(osType),
            GuestOsText = osType,
            Disks = ordered,
            SnapshotHints = snapshots,
            ReadWarnings = warnings,
            HasSavedState = !string.IsNullOrEmpty((string?)machine.Attribute("stateFile")),
        };
    }

    private static string NormalizeUuid(string uuid) => uuid.Trim().Trim('{', '}').ToLowerInvariant();

    private static DiskFormat FormatOf(string? format, string location) => format?.ToUpperInvariant() switch
    {
        "VDI" => DiskFormat.Vdi,
        "VMDK" => DiskFormat.Vmdk,
        "VHD" => DiskFormat.Vhd,
        _ => DiskFileInspector.FormatFromExtension(location),
    };

    internal static string Resolve(string folder, string location)
    {
        var normalized = location.Replace('/', Path.DirectorySeparatorChar);
        return Path.IsPathRooted(normalized) ? normalized : Path.GetFullPath(Path.Combine(folder, normalized));
    }

    internal static XElement ParseXml(string xml, string path)
    {
        try
        {
            return XElement.Parse(xml);
        }
        catch (XmlException ex)
        {
            throw new MigrationException($"„{Path.GetFileName(path)}“ ist beschädigt und lässt sich nicht lesen.", ex) { TechnicalDetails = ex.Message };
        }
    }
}

/// <summary>Liest eine VMware-Konfiguration (.vmx: Zeilen „Schlüssel = "Wert"“).</summary>
public static partial class VmxConfigReader
{
    public static ForeignVmInfo Read(string configPath, string text)
    {
        var folder = Path.GetDirectoryName(Path.GetFullPath(configPath)) ?? "";
        var values = Parse(text);
        string? Get(string key) => values.GetValueOrDefault(key);
        bool IsFalse(string key) => string.Equals(Get(key), "FALSE", StringComparison.OrdinalIgnoreCase);

        // Platten: <bus><n>:<m>.fileName, nur .vmdk, ohne CD/DVD und abgeschaltete Geräte.
        var disks = new List<ForeignDisk>();
        foreach (var (key, value) in values)
        {
            var match = DiskKey().Match(key);
            if (!match.Success || !value.EndsWith(".vmdk", StringComparison.OrdinalIgnoreCase))
                continue;
            var device = match.Groups[1].Value;
            if (IsFalse(device + ".present") || (Get(device + ".deviceType")?.Contains("cdrom", StringComparison.OrdinalIgnoreCase) ?? false))
                continue;
            var path = VirtualBoxConfigReader.Resolve(folder, value);
            disks.Add(new ForeignDisk(path, DiskFormat.Vmdk, null, DiskFileInspector.IsDifferencingName(path)));
        }

        var firmware = Get("firmware");
        var guest = Get("guestOS");
        return new ForeignVmInfo
        {
            Kind = ForeignSourceKind.VMware,
            SourceFile = configPath,
            ConfigFile = configPath,
            Name = Get("displayName"),
            MemoryMB = long.TryParse(Get("memsize"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var mb) ? mb : null,
            ProcessorCount = int.TryParse(Get("numvcpus"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) ? n : 1,
            // Ohne „firmware“ verwendet VMware BIOS.
            Firmware = string.Equals(firmware, "efi", StringComparison.OrdinalIgnoreCase) ? FirmwareType.Efi : FirmwareType.Bios,
            GuestOs = GuestOsClassifier.Classify(guest),
            GuestOsText = guest,
            Disks = disks,
        };
    }

    /// <summary>Snapshots laut .vmsd-Datei („snapshot.numSnapshots = "2"“).</summary>
    public static int SnapshotCount(string vmsdText) =>
        int.TryParse(Parse(vmsdText).GetValueOrDefault("snapshot.numSnapshots"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) ? n : 0;

    /// <summary>Schlüssel ohne Rücksicht auf Groß-/Kleinschreibung, in Dateireihenfolge.</summary>
    internal static IReadOnlyDictionary<string, string> Parse(string text)
    {
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var order = new List<string>();
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith('#'))
                continue;
            var eq = line.IndexOf('=');
            if (eq <= 0)
                continue;
            var key = line[..eq].Trim();
            var value = line[(eq + 1)..].Trim();
            if (value.Length >= 2 && value[0] == '"' && value[^1] == '"')
                value = value[1..^1];
            if (!values.ContainsKey(key))
                order.Add(key);
            values[key] = value;
        }

        return new OrderedView(order, values);
    }

    [GeneratedRegex(@"^((?:ide|sata|scsi|nvme)\d+:\d+)\.fileName$", RegexOptions.IgnoreCase)]
    private static partial Regex DiskKey();

    /// <summary>Wörterbuch, das in Dateireihenfolge aufzählt (Startplatte zuerst).</summary>
    private sealed class OrderedView(List<string> order, Dictionary<string, string> values) : IReadOnlyDictionary<string, string>
    {
        public string this[string key] => values[key];
        public IEnumerable<string> Keys => order;
        public IEnumerable<string> Values => order.Select(k => values[k]);
        public int Count => order.Count;
        public bool ContainsKey(string key) => values.ContainsKey(key);
        public bool TryGetValue(string key, out string value) => values.TryGetValue(key, out value!);
        public IEnumerator<KeyValuePair<string, string>> GetEnumerator() =>
            order.Select(k => new KeyValuePair<string, string>(k, values[k])).GetEnumerator();
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }
}

/// <summary>Liest eine OVF-Beschreibung (.ovf, auch aus einer .ova).</summary>
public static partial class OvfReader
{
    // CIM-Ressourcentypen (DMTF DSP0243).
    private const string ResourceCpu = "3";
    private const string ResourceMemory = "4";
    private const string ResourceDisk = "17";

    public static ForeignVmInfo Read(string ovfPath, string xml)
    {
        var folder = Path.GetDirectoryName(Path.GetFullPath(ovfPath)) ?? "";
        var root = VirtualBoxConfigReader.ParseXml(xml, ovfPath);
        static string? Attr(XElement? e, string localName) =>
            e?.Attributes().FirstOrDefault(a => a.Name.LocalName == localName)?.Value;
        static IEnumerable<XElement> Named(XElement e, string localName) => e.Descendants().Where(d => d.Name.LocalName == localName);

        var system = Named(root, "VirtualSystem").FirstOrDefault()
                     ?? throw new MigrationException($"„{Path.GetFileName(ovfPath)}“ enthält keine virtuelle Maschine (VirtualSystem).");

        var files = Named(root, "File").Where(f => Attr(f, "id") is not null)
            .ToDictionary(f => Attr(f, "id")!, f => Attr(f, "href") ?? "", StringComparer.Ordinal);
        var diskDefs = Named(root, "Disk").Where(d => Attr(d, "diskId") is not null)
            .ToDictionary(d => Attr(d, "diskId")!, d => d, StringComparer.Ordinal);

        var items = Named(system, "Item").Concat(Named(system, "StorageItem")).ToList();
        string? Value(XElement item, string name) => item.Elements().FirstOrDefault(e => e.Name.LocalName == name)?.Value.Trim();

        int? cpus = null;
        long? memoryMB = null;
        var disks = new List<ForeignDisk>();
        var warnings = new List<string>();
        foreach (var item in items)
        {
            switch (Value(item, "ResourceType"))
            {
                case ResourceCpu when long.TryParse(Value(item, "VirtualQuantity"), out var count):
                    cpus = (int)count;
                    break;
                case ResourceMemory when long.TryParse(Value(item, "VirtualQuantity"), out var quantity):
                    memoryMB = ToBytes(quantity, Value(item, "AllocationUnits") ?? "byte * 2^20") / (1024 * 1024);
                    break;
                case ResourceDisk:
                    var resource = Value(item, "HostResource") ?? "";
                    var diskId = resource.Split('/').Last();
                    if (!diskDefs.TryGetValue(diskId, out var disk))
                    {
                        warnings.Add($"Die Platte „{resource}“ ist in der OVF-Datei nicht beschrieben und wird nicht übernommen.");
                        break;
                    }

                    var href = Attr(disk, "fileRef") is { } fileRef && files.TryGetValue(fileRef, out var h) ? h : null;
                    if (href is null)
                    {
                        warnings.Add($"Zur Platte „{diskId}“ gehört keine Datei (leere Platte) – sie wird nicht übernommen.");
                        break;
                    }

                    long? capacity = long.TryParse(Attr(disk, "capacity"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var cap)
                        ? ToBytes(cap, Attr(disk, "capacityAllocationUnits") ?? "byte")
                        : null;
                    var path = VirtualBoxConfigReader.Resolve(folder, href);
                    disks.Add(new ForeignDisk(path, DiskFileInspector.FormatFromExtension(path), capacity));
                    break;
            }
        }

        // Firmware: VMware (vmw:Config key="firmware") oder eingebettete VirtualBox-Maschine.
        var firmware = FirmwareType.Unknown;
        var vmwFirmware = Named(system, "Config").FirstOrDefault(c => Attr(c, "key") == "firmware");
        var vboxMachine = Named(system, "Machine").FirstOrDefault();
        if (vmwFirmware is not null)
            firmware = string.Equals(Attr(vmwFirmware, "value"), "efi", StringComparison.OrdinalIgnoreCase) ? FirmwareType.Efi : FirmwareType.Bios;
        else if (vboxMachine is not null)
            firmware = VirtualBoxConfigReader.ReadMachine(vboxMachine, ovfPath, ForeignSourceKind.Ovf).Firmware;

        var os = Named(system, "OperatingSystemSection").FirstOrDefault();
        var osText = Attr(os, "osType")
                     ?? (string?)vboxMachine?.Attribute("OSType")
                     ?? os?.Elements().FirstOrDefault(e => e.Name.LocalName == "Description")?.Value.Trim();

        var name = system.Elements().FirstOrDefault(e => e.Name.LocalName == "Name")?.Value.Trim()
                   ?? Named(system, "VirtualSystemIdentifier").FirstOrDefault()?.Value.Trim()
                   ?? Attr(system, "id");

        return new ForeignVmInfo
        {
            Kind = ForeignSourceKind.Ovf,
            SourceFile = ovfPath,
            ConfigFile = ovfPath,
            Name = string.IsNullOrWhiteSpace(name) ? null : name,
            MemoryMB = memoryMB,
            ProcessorCount = cpus,
            Firmware = firmware,
            GuestOs = GuestOsClassifier.Classify(osText),
            GuestOsText = osText,
            Disks = disks,
            ReadWarnings = warnings,
        };
    }

    /// <summary>Rechnet „byte * 2^20“, „MegaBytes“, „GB“ usw. in Byte um.</summary>
    internal static long ToBytes(long value, string units)
    {
        var u = units.Replace(" ", "").ToLowerInvariant();
        if (Power().Match(u) is { Success: true } m)
            return value * (1L << int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture));
        return u switch
        {
            "kilobytes" or "kb" or "kib" => value * 1024,
            "megabytes" or "mb" or "mib" => value * 1024 * 1024,
            "gigabytes" or "gb" or "gib" => value * 1024 * 1024 * 1024,
            _ => value,
        };
    }

    [GeneratedRegex(@"^byte\*2\^(\d+)$")]
    private static partial Regex Power();
}
