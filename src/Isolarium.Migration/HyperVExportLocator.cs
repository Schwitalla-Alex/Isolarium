namespace Isolarium.Migration;

/// <summary>Eine gefundene VM in einem Hyper-V-Export.</summary>
/// <param name="ConfigPath">Konfigurationsdatei (…\Virtual Machines\&lt;ID&gt;.vmcx).</param>
/// <param name="ExportFolder">Ordner der exportierten VM (enthält „Virtual Machines“ und „Virtual Hard Disks“).</param>
public sealed record HyperVExportEntry(string ConfigPath, string ExportFolder)
{
    /// <summary>Anzeige in der Auswahl: Ordnername.</summary>
    public string DisplayName => Path.GetFileName(ExportFolder.TrimEnd('\\'));

    public override string ToString() => DisplayName;
}

/// <summary>Sucht exportierte VMs (Export-VM bzw. „Exportieren“ im Hyper-V-Manager).</summary>
public static class HyperVExportLocator
{
    private const string VmFolder = "Virtual Machines";
    private static readonly string[] DiskExtensions = [".vhd", ".vhdx", ".avhd", ".avhdx"];

    /// <summary>
    /// Findet .vmcx-Dateien: im Ordner „Virtual Machines“ des gewählten Ordners, im gewählten Ordner
    /// selbst (wenn es „Virtual Machines“ ist) oder eine Ebene tiefer (Ordner mit mehreren Exporten).
    /// </summary>
    public static IReadOnlyList<HyperVExportEntry> Find(string folder)
    {
        var full = Path.GetFullPath(folder).TrimEnd('\\');
        var result = new List<HyperVExportEntry>();

        if (string.Equals(Path.GetFileName(full), VmFolder, StringComparison.OrdinalIgnoreCase))
            AddConfigs(full, Path.GetDirectoryName(full)!, result);
        else
        {
            AddConfigs(Path.Combine(full, VmFolder), full, result);
            if (result.Count == 0)
                foreach (var sub in SafeDirectories(full))
                    AddConfigs(Path.Combine(sub, VmFolder), sub, result);
        }

        return result;
    }

    private static void AddConfigs(string vmFolder, string exportFolder, List<HyperVExportEntry> result)
    {
        if (!Directory.Exists(vmFolder))
            return;
        foreach (var file in SafeFiles(vmFolder, "*.vmcx"))
            result.Add(new HyperVExportEntry(file, exportFolder));
    }

    /// <summary>Größe aller Festplattendateien eines Exports (für die Platzprüfung beim Kopieren).</summary>
    public static long DiskBytes(string exportFolder)
    {
        try
        {
            return Directory.EnumerateFiles(exportFolder, "*", SearchOption.AllDirectories)
                .Where(f => DiskExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
                .Sum(f => new FileInfo(f).Length);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return 0;
        }
    }

    private static IEnumerable<string> SafeDirectories(string folder)
    {
        try
        {
            return Directory.GetDirectories(folder);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return [];
        }
    }

    private static IEnumerable<string> SafeFiles(string folder, string pattern)
    {
        try
        {
            return Directory.GetFiles(folder, pattern);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return [];
        }
    }
}
