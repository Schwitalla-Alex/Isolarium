using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using Isolarium.Core.Localization;
using Isolarium.Migration.Resources;
using Microsoft.Win32.SafeHandles;

namespace Isolarium.Migration;

/// <summary>
/// qemu-img liest seine Argumente in der ANSI-Codepage: Pfade mit Zeichen, die es dort nicht gibt (Arabisch, Chinesisch,
/// Japanisch, auf westeuropäischem Windows auch Kyrillisch …), kommen als „?“ an. Die Brücke gibt qemu-img stattdessen
/// Pfade, die sich verlustfrei darstellen lassen.
/// </summary>
public interface IAsciiPathBridge
{
    /// <summary>Bereitet Quelle und Ziel vor. Ohne problematische Zeichen bleiben die Pfade unverändert.</summary>
    BridgedPaths Prepare(string sourceFile, string targetFile, DiskFormat format);
}

/// <summary>Pfade für qemu-img; räumt beim Dispose die Verknüpfungen weg (auch nach Fehler oder Abbruch).</summary>
public class BridgedPaths : IDisposable
{
    public BridgedPaths(string source, string target, string finalTarget)
    {
        Source = source;
        Target = target;
        FinalTarget = finalTarget;
    }

    /// <summary>Quelle so, wie qemu-img sie bekommt.</summary>
    public string Source { get; }

    /// <summary>Ziel so, wie qemu-img es bekommt.</summary>
    public string Target { get; }

    /// <summary>Gewünschtes Ziel (echter Pfad).</summary>
    public string FinalTarget { get; }

    /// <summary>
    /// Datei, die qemu-img im echten Zielordner tatsächlich schreibt – bei einem Dateinamen mit problematischen Zeichen
    /// zunächst ein ASCII-Name, der nach Erfolg umbenannt wird (<see cref="Complete"/>).
    /// </summary>
    public virtual string WrittenFile => FinalTarget;

    /// <summary>Prüft direkt vor dem Start, dass die Verknüpfungen noch auf die erwarteten Ordner zeigen.</summary>
    public virtual void Verify()
    {
    }

    /// <summary>Nach erfolgreicher Umwandlung: Zieldatei auf den gewünschten Namen bringen.</summary>
    public virtual void Complete()
    {
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
    }
}

/// <summary>
/// Echte Brücke: Ordner über Junctions mit ASCII-Namen in einem eigenen Ordner je Lauf (Zugriff nur für den aktuellen
/// Benutzer), Dateinamen über 8.3-Kurznamen, Hardlinks (gleiches Laufwerk) bzw. – beim Ziel – einen ASCII-Namen, der nach
/// Erfolg umbenannt wird. Junctions werden nie rekursiv gelöscht: Das entfernt nur die Verknüpfung, nie die Daten dahinter.
/// </summary>
public sealed class AsciiPathBridge : IAsciiPathBridge
{
    /// <summary>Präfix der Ordner je Lauf; <see cref="CleanupLeftovers"/> räumt nur solche Ordner auf.</summary>
    public const string RunFolderPrefix = "q-";

    private const string LockFileName = "lock";
    private readonly Func<string, bool> _isRepresentable;
    private readonly IReadOnlyList<string> _baseFolders;

    /// <param name="baseFolders">Kandidaten für den Ordner je Lauf (Tests); Standard: <see cref="DefaultBaseFolders"/>.</param>
    /// <param name="isRepresentable">Prüfung „lässt sich in der ANSI-Codepage darstellen“ (Tests); Standard: echte Codepage.</param>
    public AsciiPathBridge(IReadOnlyList<string>? baseFolders = null, Func<string, bool>? isRepresentable = null)
    {
        _isRepresentable = isRepresentable ?? IsAnsiRepresentable;
        _baseFolders = baseFolders ?? DefaultBaseFolders();
    }

    /// <summary>%TEMP%\Isolarium\qemu, ersatzweise %ProgramData%\Isolarium\tmp (z. B. bei arabischem Benutzernamen).</summary>
    public static IReadOnlyList<string> DefaultBaseFolders() =>
    [
        Path.Combine(global::Isolarium.Core.AppDataPaths.TempRoot, "qemu"),
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Isolarium", "tmp"),
    ];

    public BridgedPaths Prepare(string sourceFile, string targetFile, DiskFormat format)
    {
        sourceFile = Path.GetFullPath(sourceFile);
        targetFile = Path.GetFullPath(targetFile);
        if (_isRepresentable(sourceFile) && _isRepresentable(targetFile))
            return new BridgedPaths(sourceFile, targetFile, targetFile);

        var run = new Run(CreateRunFolder(), targetFile);
        try
        {
            run.Source = BridgeSource(run, sourceFile, format);
            run.Target = BridgeTarget(run, targetFile);
            return run.ToPaths();
        }
        catch
        {
            run.Cleanup();
            throw;
        }
    }

    private string BridgeSource(Run run, string sourceFile, DiskFormat format)
    {
        var folder = Path.GetDirectoryName(sourceFile)!;
        var name = Path.GetFileName(sourceFile);
        if (!_isRepresentable(name))
        {
            // Kurzname (8.3) der Datei, sofern vorhanden; sonst ein Hardlink im Ordner je Lauf (nur gleiches Laufwerk und
            // nie bei VMDK: qemu-img sucht die Teildateien neben der Beschreibungsdatei).
            var shortName = Path.GetFileName(ShortPath(sourceFile) ?? "");
            if (shortName.Length > 0 && _isRepresentable(shortName) && !shortName.Equals(name, StringComparison.Ordinal))
            {
                name = shortName;
            }
            else if (format != DiskFormat.Vmdk && SameVolume(sourceFile, run.Folder))
            {
                var link = Path.Combine(run.Folder, "src" + AsciiExtension(sourceFile));
                if (!CreateHardLink(link, sourceFile, IntPtr.Zero))
                    throw Unsupported(sourceFile, new Win32Exception(Marshal.GetLastWin32Error()));
                run.HardLinks.Add(link);
                return link;
            }
            else
            {
                throw Unsupported(sourceFile);
            }
        }

        return Path.Combine(BridgeFolder(run, folder, "s"), name);
    }

    private string BridgeTarget(Run run, string targetFile)
    {
        var folder = BridgeFolder(run, Path.GetDirectoryName(targetFile)!, "t");
        var name = Path.GetFileName(targetFile);
        if (_isRepresentable(name))
            return Path.Combine(folder, name);

        // qemu-img schreibt unter einem ASCII-Namen in den echten Zielordner; nach Erfolg wird umbenannt.
        run.TemporaryTargetName = $"isolarium-{Path.GetFileName(run.Folder)}{AsciiExtension(targetFile)}";
        return Path.Combine(folder, run.TemporaryTargetName);
    }

    /// <summary>Ordner unverändert, über eine Junction oder über seinen Kurznamen.</summary>
    private string BridgeFolder(Run run, string folder, string junctionName)
    {
        if (_isRepresentable(folder))
            return folder;
        if (IsLocalPath(folder))
        {
            var junction = Path.Combine(run.Folder, junctionName);
            CreateJunction(junction, folder);
            run.Junctions[junction] = Path.GetFullPath(folder);
            return junction;
        }

        // Netzlaufwerk: keine Junction möglich – nur der Kurzname hilft.
        if (ShortPath(folder) is { } shortFolder && _isRepresentable(shortFolder))
            return shortFolder;
        throw Unsupported(folder);
    }

    private string CreateRunFolder()
    {
        foreach (var candidate in _baseFolders)
        {
            foreach (var basePath in BaseVariants(candidate))
            {
                if (!_isRepresentable(basePath))
                    continue;
                try
                {
                    Directory.CreateDirectory(basePath);
                    var folder = Path.Combine(basePath, RunFolderPrefix + Guid.NewGuid().ToString("N")[..12]);
                    CreatePrivateDirectory(folder);
                    return folder;
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    // nächster Kandidat
                }
            }
        }

        throw new MigrationException(MigrationStrings.Convert_NoAsciiFolder);
    }

    /// <summary>Der Ordner selbst und – falls er Zeichen außerhalb der Codepage hat – sein Kurzname.</summary>
    private IEnumerable<string> BaseVariants(string folder)
    {
        yield return folder;
        if (_isRepresentable(folder))
            yield break;
        string? shortPath = null;
        try
        {
            Directory.CreateDirectory(folder);
            shortPath = ShortPath(folder);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
        }

        if (shortPath != null)
            yield return shortPath;
    }

    /// <summary>Ordner, auf den nur der aktuelle Benutzer zugreifen darf (keine geerbten Rechte).</summary>
    internal static void CreatePrivateDirectory(string folder)
    {
        using var identity = WindowsIdentity.GetCurrent();
        var security = new DirectorySecurity();
        security.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
        security.SetOwner(identity.User!);
        security.AddAccessRule(new FileSystemAccessRule(identity.User!, FileSystemRights.FullControl,
            InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
        if (Directory.Exists(folder))
            throw new IOException(folder);   // Ordner gibt es schon
        new DirectoryInfo(folder).Create(security);
    }

    /// <summary>
    /// Räumt Ordner je Lauf auf, die nach einem Absturz liegen geblieben sind: nur Ordner mit dem Präfix, deren Sperrdatei
    /// niemand mehr offen hält; darin nur Verknüpfungen (nicht rekursiv) und Dateien, nie Inhalte dahinter.
    /// </summary>
    public static void CleanupLeftovers(IReadOnlyList<string>? baseFolders = null)
    {
        foreach (var basePath in baseFolders ?? DefaultBaseFolders())
        {
            string[] runs;
            try
            {
                runs = Directory.Exists(basePath) ? Directory.GetDirectories(basePath, RunFolderPrefix + "*") : [];
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                continue;
            }

            foreach (var folder in runs)
            {
                try
                {
                    if (IsReparsePoint(folder))
                        continue;   // fremde Verknüpfung statt Ordner: nicht anfassen
                    var lockFile = Path.Combine(folder, LockFileName);
                    if (File.Exists(lockFile))
                    {
                        using (new FileStream(lockFile, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                        {
                            // Lauf ist vorbei – sonst wäre die Datei gesperrt (IOException).
                        }
                    }

                    new Run(folder, "").Cleanup();
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    // läuft noch oder gehört einem anderen Benutzer
                }
            }
        }
    }

    private static MigrationException Unsupported(string path, Exception? inner = null) =>
        new(Loc.Format(MigrationStrings.Convert_PathNotSupported, ("path", path)), inner);

    private static string AsciiExtension(string path)
    {
        var extension = Path.GetExtension(path);
        return extension.All(c => c < 128) ? extension : ".img";
    }

    private static bool SameVolume(string a, string b) =>
        string.Equals(Path.GetPathRoot(Path.GetFullPath(a)), Path.GetPathRoot(Path.GetFullPath(b)), StringComparison.OrdinalIgnoreCase);

    private static bool IsLocalPath(string folder)
    {
        var root = Path.GetPathRoot(Path.GetFullPath(folder));
        if (string.IsNullOrEmpty(root) || root.StartsWith(@"\\", StringComparison.Ordinal))
            return false;
        try
        {
            return new DriveInfo(root).DriveType is DriveType.Fixed or DriveType.Removable;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    internal static bool IsReparsePoint(string path) =>
        (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0;

    /// <summary>Lässt sich der Text in der ANSI-Codepage dieses Rechners ohne Ersatzzeichen darstellen?</summary>
    public static bool IsAnsiRepresentable(string text)
    {
        if (text.All(c => c < 128))
            return true;
        const uint wcNoBestFitChars = 0x00000400;
        var length = WideCharToMultiByte(0, wcNoBestFitChars, text, text.Length, null, 0, IntPtr.Zero, out var usedDefault);
        if (length <= 0)
            return false;
        var buffer = new byte[length];
        WideCharToMultiByte(0, wcNoBestFitChars, text, text.Length, buffer, length, IntPtr.Zero, out usedDefault);
        return !usedDefault;
    }

    /// <summary>8.3-Kurzname eines vorhandenen Pfads; null, wenn es keinen gibt.</summary>
    internal static string? ShortPath(string path)
    {
        var buffer = new char[1024];
        var length = GetShortPathName(path, buffer, buffer.Length);
        if (length == 0 || length >= buffer.Length)
            return null;
        return new string(buffer, 0, (int)length);
    }

    /// <summary>Legt <paramref name="junction"/> als leeren Ordner an und macht ihn zur Junction auf <paramref name="target"/>.</summary>
    internal static void CreateJunction(string junction, string target)
    {
        target = Path.GetFullPath(target).TrimEnd('\\') + "\\";
        Directory.CreateDirectory(junction);
        try
        {
            var substitute = @"\??\" + target;
            var print = target.TrimEnd('\\');
            var substituteBytes = Encoding.Unicode.GetBytes(substitute);
            var printBytes = Encoding.Unicode.GetBytes(print);
            // REPARSE_DATA_BUFFER (MountPointReparseBuffer): Kopf 8 Byte, Offsets 8 Byte, Pfade mit je 2 Byte Nullzeichen
            var pathBufferLength = substituteBytes.Length + 2 + printBytes.Length + 2;
            var data = new byte[8 + 8 + pathBufferLength];
            BitConverter.GetBytes(0xA0000003u).CopyTo(data, 0);                       // IO_REPARSE_TAG_MOUNT_POINT
            BitConverter.GetBytes((ushort)(8 + pathBufferLength)).CopyTo(data, 4);     // ReparseDataLength
            BitConverter.GetBytes((ushort)0).CopyTo(data, 8);                          // SubstituteNameOffset
            BitConverter.GetBytes((ushort)substituteBytes.Length).CopyTo(data, 10);    // SubstituteNameLength
            BitConverter.GetBytes((ushort)(substituteBytes.Length + 2)).CopyTo(data, 12); // PrintNameOffset
            BitConverter.GetBytes((ushort)printBytes.Length).CopyTo(data, 14);         // PrintNameLength
            substituteBytes.CopyTo(data, 16);
            printBytes.CopyTo(data, 16 + substituteBytes.Length + 2);

            using var handle = CreateFile(junction, 0x40000000 /* GENERIC_WRITE */, 0, IntPtr.Zero, 3 /* OPEN_EXISTING */,
                0x02000000 | 0x00200000 /* BACKUP_SEMANTICS | OPEN_REPARSE_POINT */, IntPtr.Zero);
            if (handle.IsInvalid)
                throw new Win32Exception(Marshal.GetLastWin32Error());
            if (!DeviceIoControl(handle, 0x000900A4 /* FSCTL_SET_REPARSE_POINT */, data, data.Length, IntPtr.Zero, 0, out _, IntPtr.Zero))
                throw new Win32Exception(Marshal.GetLastWin32Error());
        }
        catch
        {
            if (Directory.Exists(junction) && !IsReparsePoint(junction))
                Directory.Delete(junction, recursive: false);
            throw;
        }
    }

    /// <summary>Entfernt eine Junction, nie den Ordner dahinter (nicht rekursiv, vorher geprüft).</summary>
    internal static void RemoveJunction(string junction)
    {
        if (!Directory.Exists(junction))
            return;
        if (!IsReparsePoint(junction))
        {
            // Kein Reparse-Punkt (z. B. Anlegen unterbrochen): nur löschen, wenn leer.
            Directory.Delete(junction, recursive: false);
            return;
        }

        if (!RemoveDirectory(junction))
            throw new Win32Exception(Marshal.GetLastWin32Error());
    }

    /// <summary>Ziel einer Junction (normalisiert); null, wenn keine.</summary>
    internal static string? JunctionTarget(string junction)
    {
        if (!Directory.Exists(junction) || !IsReparsePoint(junction))
            return null;
        var target = new DirectoryInfo(junction).LinkTarget;
        if (target == null)
            return null;
        if (target.StartsWith(@"\??\", StringComparison.Ordinal))
            target = target[4..];
        return Path.GetFullPath(target).TrimEnd('\\');
    }

    /// <summary>Zustand eines Laufs.</summary>
    private sealed class Run(string folder, string finalTarget)
    {
        private FileStream? _lock = folder.Length > 0 && Directory.Exists(folder) && !File.Exists(Path.Combine(folder, LockFileName))
            ? new FileStream(Path.Combine(folder, LockFileName), FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None)
            : null;

        public string Folder { get; } = folder;
        public Dictionary<string, string> Junctions { get; } = new(StringComparer.OrdinalIgnoreCase);
        public List<string> HardLinks { get; } = [];
        public string? TemporaryTargetName { get; set; }
        public string Source { get; set; } = "";
        public string Target { get; set; } = "";

        public BridgedPaths ToPaths() => new Paths(this, finalTarget);

        /// <summary>Verknüpfungen, Hardlinks, Sperrdatei und Ordner entfernen; die Daten dahinter bleiben.</summary>
        public void Cleanup()
        {
            _lock?.Dispose();
            _lock = null;
            if (!Directory.Exists(Folder))
                return;
            foreach (var entry in Directory.EnumerateFileSystemEntries(Folder).ToList())
            {
                if (Directory.Exists(entry))
                    RemoveJunction(entry);   // nie rekursiv
                else
                    File.Delete(entry);      // Hardlink oder Sperrdatei: entfernt nur diesen Namen
            }

            Directory.Delete(Folder, recursive: false);
        }

        private sealed class Paths(Run run, string finalTarget) : BridgedPaths(run.Source, run.Target, finalTarget)
        {
            public override string WrittenFile => run.TemporaryTargetName == null
                ? FinalTarget
                : Path.Combine(Path.GetDirectoryName(FinalTarget)!, run.TemporaryTargetName);

            public override void Verify()
            {
                foreach (var (junction, expected) in run.Junctions)
                {
                    var actual = JunctionTarget(junction);
                    if (actual == null || !string.Equals(actual, expected.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase))
                        throw new MigrationException(Loc.Format(MigrationStrings.Convert_BridgeChanged, ("path", junction)));
                }
            }

            public override void Complete()
            {
                if (run.TemporaryTargetName != null)
                    File.Move(WrittenFile, FinalTarget);
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                    run.Cleanup();
            }
        }
    }

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern int WideCharToMultiByte(uint codePage, uint flags, string text, int textLength, byte[]? buffer,
        int bufferLength, IntPtr defaultChar, [MarshalAs(UnmanagedType.Bool)] out bool usedDefaultChar);

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode, EntryPoint = "GetShortPathNameW")]
    private static extern uint GetShortPathName(string longPath, [Out] char[] shortPath, int bufferLength);

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode, EntryPoint = "CreateHardLinkW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CreateHardLink(string fileName, string existingFileName, IntPtr securityAttributes);

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode, EntryPoint = "CreateFileW")]
    private static extern SafeFileHandle CreateFile(string fileName, uint access, uint share, IntPtr security, uint creation,
        uint flags, IntPtr template);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool DeviceIoControl(SafeFileHandle device, uint code, byte[] inBuffer, int inSize, IntPtr outBuffer,
        int outSize, out int returned, IntPtr overlapped);

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode, EntryPoint = "RemoveDirectoryW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool RemoveDirectory(string path);
}
