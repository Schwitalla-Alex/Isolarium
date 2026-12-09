using System.Buffers.Binary;
using System.Text;
using System.Text.RegularExpressions;

namespace Isolarium.Migration;

/// <summary>
/// Liest die Kopfdaten von Festplattendateien (VDI, VMDK, VHD, VHDX): Format, Größe und ob es
/// ein Differenzdatenträger (Snapshot) ist. Öffnet die Dateien nur lesend.
/// </summary>
public static partial class DiskFileInspector
{
    private const uint VdiSignature = 0xBEDA107F;
    private const int VdiTypeDiff = 4;
    private const int VhdTypeDifferencing = 4;

    /// <summary>Größter VMDK-Descriptor, der als Text gelesen wird (Descriptor-Dateien sind wenige KB groß).</summary>
    private const int MaxDescriptorBytes = 64 * 1024;

    /// <summary>Format anhand der Endung (ohne Dateizugriff).</summary>
    public static DiskFormat FormatFromExtension(string path) => Path.GetExtension(path).ToLowerInvariant() switch
    {
        ".vdi" => DiskFormat.Vdi,
        ".vmdk" => DiskFormat.Vmdk,
        ".vhd" => DiskFormat.Vhd,
        ".vhdx" => DiskFormat.Vhdx,
        _ => DiskFormat.Unknown,
    };

    /// <summary>
    /// Liest die Kopfdaten und ergänzt Dateien und belegten Platz. Fehlt die Datei, ist
    /// <see cref="ForeignDisk.Exists"/> false. Wirft IOException/UnauthorizedAccessException bei Zugriffsproblemen.
    /// </summary>
    public static ForeignDisk Inspect(string path)
    {
        var format = FormatFromExtension(path);
        if (!File.Exists(path))
            return new ForeignDisk(path, format) { Exists = false, AllFiles = [path] };

        ForeignDisk disk;
        using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
        {
            disk = format switch
            {
                DiskFormat.Vdi => InspectVdi(path, stream),
                DiskFormat.Vmdk => InspectVmdk(path, stream),
                DiskFormat.Vhd => InspectVhd(path, stream),
                _ => new ForeignDisk(path, format),
            };
        }

        var files = disk.AllFiles.Count > 0 ? disk.AllFiles : [path];
        var missing = files.Where(f => !File.Exists(f)).ToList();
        return disk with
        {
            AllFiles = files,
            Exists = missing.Count == 0,
            FileSizeBytes = files.Where(File.Exists).Sum(f => new FileInfo(f).Length),
        };
    }

    // ---------------------------------------------------------------- VDI (VirtualBox)

    /// <summary>
    /// VDI-Kopf (Version 1.1): Signatur bei 64, Typ bei 76 (4 = Differenz), Größe bei 368,
    /// UUID der Elternplatte (uuidLinkage) bei 424.
    /// </summary>
    internal static ForeignDisk InspectVdi(string path, Stream stream)
    {
        var header = ReadAt(stream, 0, 512);
        if (header.Length < 440 || BinaryPrimitives.ReadUInt32LittleEndian(header.AsSpan(64)) != VdiSignature)
            return new ForeignDisk(path, DiskFormat.Vdi);

        var type = BinaryPrimitives.ReadUInt32LittleEndian(header.AsSpan(76));
        var size = (long)BinaryPrimitives.ReadUInt64LittleEndian(header.AsSpan(368));
        var linkage = header.AsSpan(424, 16);
        var hasParent = linkage.IndexOfAnyExcept((byte)0) >= 0;
        return new ForeignDisk(path, DiskFormat.Vdi, size > 0 ? size : null, type == VdiTypeDiff || hasParent,
            hasParent ? new Guid(linkage).ToString("B") : null);
    }

    // ---------------------------------------------------------------- VHD

    /// <summary>VHD-Fußzeile (letzte 512 Byte, big-endian): „conectix“, Größe bei 48, Typ bei 60 (4 = Differenz).</summary>
    internal static ForeignDisk InspectVhd(string path, Stream stream)
    {
        if (stream.Length < 512)
            return new ForeignDisk(path, DiskFormat.Vhd);
        var footer = ReadAt(stream, stream.Length - 512, 512);
        if (Encoding.ASCII.GetString(footer, 0, 8) != "conectix")
            footer = ReadAt(stream, 0, 512); // Kopie der Fußzeile am Anfang (dynamische VHD)
        if (Encoding.ASCII.GetString(footer, 0, 8) != "conectix")
            return new ForeignDisk(path, DiskFormat.Vhd);

        var size = (long)BinaryPrimitives.ReadUInt64BigEndian(footer.AsSpan(48));
        var type = BinaryPrimitives.ReadUInt32BigEndian(footer.AsSpan(60));
        return new ForeignDisk(path, DiskFormat.Vhd, size, type == VhdTypeDifferencing);
    }

    // ---------------------------------------------------------------- VMDK (VMware)

    internal static ForeignDisk InspectVmdk(string path, Stream stream)
    {
        var head = ReadAt(stream, 0, 512);
        string? descriptor = null;
        long? capacity = null;

        if (head.Length >= 4 && Encoding.ASCII.GetString(head, 0, 4) == "KDMV")
        {
            // Einteilige VMDK (monolithicSparse/streamOptimized): Descriptor im Kopf eingebettet.
            capacity = (long)BinaryPrimitives.ReadUInt64LittleEndian(head.AsSpan(12)) * 512;
            var descOffset = (long)BinaryPrimitives.ReadUInt64LittleEndian(head.AsSpan(28));
            var descSize = (long)BinaryPrimitives.ReadUInt64LittleEndian(head.AsSpan(36));
            if (descOffset > 0 && descSize > 0 && descSize * 512 <= MaxDescriptorBytes)
                descriptor = Encoding.ASCII.GetString(ReadAt(stream, descOffset * 512, (int)(descSize * 512))).TrimEnd('\0');
        }
        else if (stream.Length <= MaxDescriptorBytes)
        {
            descriptor = Encoding.UTF8.GetString(ReadAt(stream, 0, (int)stream.Length));
            if (!descriptor.Contains("Disk DescriptorFile", StringComparison.OrdinalIgnoreCase)
                && !descriptor.Contains("createType", StringComparison.OrdinalIgnoreCase))
                descriptor = null;
        }

        if (descriptor is null)
            return new ForeignDisk(path, DiskFormat.Vmdk, capacity, IsDifferencingName(path));

        var info = ParseVmdkDescriptor(descriptor);
        var folder = Path.GetDirectoryName(Path.GetFullPath(path)) ?? "";
        var extents = info.Extents.Select(e => Path.Combine(folder, e))
            .Where(e => !string.Equals(Path.GetFullPath(e), Path.GetFullPath(path), StringComparison.OrdinalIgnoreCase))
            .ToList();
        return new ForeignDisk(path, DiskFormat.Vmdk, capacity ?? info.CapacityBytes,
            info.HasParent || IsDifferencingName(path), info.ParentHint)
        {
            AllFiles = [path, .. extents],
        };
    }

    /// <summary>Auswertung eines VMDK-Descriptors.</summary>
    internal sealed record VmdkDescriptor(bool HasParent, string? ParentHint, long? CapacityBytes, IReadOnlyList<string> Extents);

    internal static VmdkDescriptor ParseVmdkDescriptor(string text)
    {
        string? parentCid = null;
        string? parentHint = null;
        long sectors = 0;
        var extents = new List<string>();
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.Trim();
            if (line.StartsWith('#') || line.Length == 0)
                continue;
            if (KeyValue().Match(line) is { Success: true } kv)
            {
                var key = kv.Groups[1].Value;
                var value = kv.Groups[2].Value.Trim().Trim('"');
                if (key.Equals("parentCID", StringComparison.OrdinalIgnoreCase))
                    parentCid = value;
                else if (key.Equals("parentFileNameHint", StringComparison.OrdinalIgnoreCase))
                    parentHint = value;
            }
            else if (Extent().Match(line) is { Success: true } extent)
            {
                sectors += long.Parse(extent.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
                if (extent.Groups[2].Success)
                    extents.Add(extent.Groups[2].Value);
            }
        }

        var hasParent = parentCid is not null && !parentCid.Equals("ffffffff", StringComparison.OrdinalIgnoreCase)
                        || !string.IsNullOrEmpty(parentHint);
        return new VmdkDescriptor(hasParent, parentHint, sectors > 0 ? sectors * 512 : null, extents);
    }

    /// <summary>VMware benennt Snapshot-Platten „Name-000001.vmdk“.</summary>
    public static bool IsDifferencingName(string path) => SnapshotName().IsMatch(Path.GetFileName(path));

    private static byte[] ReadAt(Stream stream, long offset, int count)
    {
        if (offset >= stream.Length)
            return [];
        stream.Position = offset;
        var buffer = new byte[(int)Math.Min(count, stream.Length - offset)];
        stream.ReadExactly(buffer);
        return buffer;
    }

    [GeneratedRegex(@"^([A-Za-z][\w.]*)\s*=\s*(.*)$")]
    private static partial Regex KeyValue();

    /// <summary>Extent-Zeile: „RW 41943040 SPARSE "Name-s001.vmdk"“ (Größe in Sektoren).</summary>
    [GeneratedRegex(@"^(?:RW|RDONLY|NOACCESS)\s+(\d+)\s+\w+(?:\s+""([^""]+)"")?", RegexOptions.IgnoreCase)]
    private static partial Regex Extent();

    [GeneratedRegex(@"-\d{6}(-s\d{3}|-f\d{3}|-flat|-delta)?\.vmdk$", RegexOptions.IgnoreCase)]
    private static partial Regex SnapshotName();
}
