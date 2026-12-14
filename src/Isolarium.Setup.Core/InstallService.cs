using System.IO.Compression;
using System.Text.Json;
using Isolarium.Core.Localization;
using Isolarium.Core.Settings;
using Isolarium.Setup.Core.Resources;

namespace Isolarium.Setup.Core;

/// <summary>
/// Installation, Update und Deinstallation (übernommen aus StudyScope, nur Windows).
///
/// Sicherheitsregeln:
/// - Geschrieben wird nur in den Installationsordner; ZIP-Einträge mit „..“ oder absoluten Pfaden werden abgelehnt.
/// - Der Datenordner wird bei Installation und Update nicht angefasst und darf nicht im Installationsordner liegen.
///   Einzige Ausnahme: Bei einer Neuinstallation wird die im Setup gewählte Sprache in die Einstellungen geschrieben,
///   wenn es noch keine Einstellungen gibt.
/// - Die Deinstallation löscht nur Dateien aus dem Manifest, den Datenordner nur auf ausdrücklichen Wunsch – und auch
///   dann nur bekannte Dateien von Isolarium, nie virtuelle Festplatten (<see cref="UserDataCleaner"/>).
/// - Hyper-V wird nie aufgerufen.
/// </summary>
public sealed class InstallService(
    IPathProvider paths,
    IPayloadProvider payload,
    IShortcutService shortcuts,
    IProcessService processes,
    IUninstallEntry uninstallEntry,
    IDeferredDeleter deferredDeleter)
{
    public const string ManifestFileName = "install.json";

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private static readonly StringComparison PathComparison = StringComparison.OrdinalIgnoreCase;

    private IEnumerable<string> ProgramNames => [paths.AppExecutableName, paths.UninstallerExecutableName];

    // ------------------------------------------------------------------ Vorhandene Installation

    public ExistingInstallation? FindExistingInstallation()
    {
        var candidates = new[] { uninstallEntry.ReadInstallLocation(), paths.DefaultInstallDirectory }
            .Where(d => !string.IsNullOrWhiteSpace(d))
            .Select(d => d!)
            .Distinct(StringComparer.OrdinalIgnoreCase);

        foreach (var dir in candidates)
        {
            if (TryReadManifest(dir) is { } manifest)
                return new ExistingInstallation(dir, manifest);
        }
        return null;
    }

    public static InstallManifest? TryReadManifest(string installDirectory)
    {
        try
        {
            var path = Path.Combine(installDirectory, ManifestFileName);
            return File.Exists(path) ? JsonSerializer.Deserialize<InstallManifest>(File.ReadAllText(path)) : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or ArgumentException or NotSupportedException)
        {
            return null;
        }
    }

    // ------------------------------------------------------------------ Prüfung des Installationsordners

    /// <summary>Liefert eine verständliche Fehlermeldung oder null, wenn der Ordner verwendet werden kann.</summary>
    public string? ValidateInstallDirectory(string? installDirectory)
    {
        if (string.IsNullOrWhiteSpace(installDirectory))
            return SetupStrings.Folder_Empty;

        var dir = installDirectory.Trim();
        if (dir.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
            return SetupStrings.Folder_InvalidChars;

        if (!Path.IsPathFullyQualified(dir))
            return Loc.Format(SetupStrings.Folder_NotFullyQualified, ("example", DisplayPath.Format(paths.DefaultInstallDirectory)));

        string full;
        try { full = Path.TrimEndingDirectorySeparator(Path.GetFullPath(dir)); }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            return SetupStrings.Folder_Invalid;
        }

        var root = Path.GetPathRoot(full);
        if (root != null && string.Equals(Path.TrimEndingDirectorySeparator(root), full, PathComparison))
            return SetupStrings.Folder_DriveRoot;

        var home = Path.TrimEndingDirectorySeparator(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));
        if (!string.IsNullOrEmpty(home) && string.Equals(full, home, PathComparison))
            return SetupStrings.Folder_HomeDirectory;

        var userData = Path.TrimEndingDirectorySeparator(Path.GetFullPath(paths.UserDataDirectory));
        if (IsSameOrInside(full, userData) || IsSameOrInside(userData, full))
            return Loc.Format(SetupStrings.Folder_OverlapsUserData, ("path", DisplayPath.Format(userData)));

        if (File.Exists(full))
            return SetupStrings.Folder_IsFile;

        // Ein fremder, nicht leerer Ordner würde mit Programmdateien vermischt
        try
        {
            if (Directory.Exists(full) && TryReadManifest(full) == null && Directory.EnumerateFileSystemEntries(full).Any())
                return SetupStrings.Folder_NotEmpty;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return SetupStrings.Error_NoWriteAccess;
        }

        return null;
    }

    internal static bool IsSameOrInside(string path, string folder)
    {
        var p = Path.TrimEndingDirectorySeparator(path);
        var f = Path.TrimEndingDirectorySeparator(folder);
        return string.Equals(p, f, PathComparison)
               || p.StartsWith(f + Path.DirectorySeparatorChar, PathComparison)
               || p.StartsWith(f + Path.AltDirectorySeparatorChar, PathComparison);
    }

    /// <summary>Verbindet einen relativen Pfad mit dem Installationsordner und stellt sicher, dass er darin bleibt.</summary>
    internal static string? SafeCombine(string installDirectory, string relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath) || Path.IsPathRooted(relativePath) || relativePath.Contains(':'))
            return null;

        var root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(installDirectory));
        var full = Path.GetFullPath(Path.Combine(root, relativePath.Replace('/', Path.DirectorySeparatorChar)));
        return full.StartsWith(root + Path.DirectorySeparatorChar, PathComparison) ? full : null;
    }

    // ------------------------------------------------------------------ Installation / Update

    public Task<InstallManifest> InstallAsync(InstallOptions options, IProgress<InstallProgress>? progress = null, CancellationToken cancellationToken = default)
        => Task.Run(() => Install(options, progress, cancellationToken), cancellationToken);

    private InstallManifest Install(InstallOptions options, IProgress<InstallProgress>? progress, CancellationToken ct)
    {
        if (ValidateInstallDirectory(options.InstallDirectory) is { } error)
            throw new InstallException(error);

        var dir = Path.TrimEndingDirectorySeparator(Path.GetFullPath(options.InstallDirectory.Trim()));

        if (!payload.IsAvailable)
            throw new InstallException(SetupStrings.Install_NoPayload);

        if (processes.IsRunningFrom(dir, ProgramNames))
            throw new InstallException(SetupStrings.Install_AppRunning);

        progress?.Report(new InstallProgress(0, SetupStrings.Progress_Preparing));

        var previous = TryReadManifest(dir);
        var isUpdate = previous != null;
        var written = new List<string>();

        try
        {
            Directory.CreateDirectory(dir);

            using var stream = payload.OpenPayload();
            using var zip = new ZipArchive(stream, ZipArchiveMode.Read);

            // Erst alle Einträge prüfen, dann schreiben – ein manipuliertes Paket schreibt gar nichts
            var entries = zip.Entries.Where(e => !string.IsNullOrEmpty(e.Name)).ToList();
            foreach (var entry in entries)
            {
                if (SafeCombine(dir, entry.FullName) == null
                    || string.Equals(NormalizeRelative(entry.FullName), ManifestFileName, PathComparison))
                    throw new InstallException(Loc.Format(SetupStrings.Install_InvalidPackagePath, ("path", DisplayPath.Format(entry.FullName))));
            }
            if (!entries.Any(e => string.Equals(NormalizeRelative(e.FullName), paths.AppExecutableName, PathComparison)))
                throw new InstallException(SetupStrings.Error_PackageCorrupt);

            var files = new List<string>();
            for (var i = 0; i < entries.Count; i++)
            {
                ct.ThrowIfCancellationRequested();
                var entry = entries[i];
                var target = SafeCombine(dir, entry.FullName)!;

                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                var existedBefore = File.Exists(target);
                entry.ExtractToFile(target, overwrite: true);
                if (!existedBefore)
                    written.Add(target);

                files.Add(NormalizeRelative(entry.FullName));
                progress?.Report(new InstallProgress(5 + (int)(75.0 * (i + 1) / entries.Count),
                    Loc.Format(SetupStrings.Progress_Copying, ("file", DisplayPath.Format(entry.FullName)))));
            }

            // Update: Dateien der alten Version entfernen, die es nicht mehr gibt (nur aus dem alten Manifest)
            if (previous != null)
            {
                progress?.Report(new InstallProgress(82, SetupStrings.Progress_RemovingObsolete));
                var current = new HashSet<string>(files, StringComparer.OrdinalIgnoreCase);
                foreach (var old in previous.Files.Where(f => !current.Contains(f)))
                    TryDeleteFile(SafeCombine(dir, old));
                DeleteEmptyDirectories(dir);
            }

            var manifest = new InstallManifest
            {
                Version = payload.Version,
                InstallDirectory = dir,
                InstalledAtUtc = DateTime.UtcNow,
                Files = files.Distinct(StringComparer.OrdinalIgnoreCase).ToList(),
            };

            progress?.Report(new InstallProgress(88, SetupStrings.Progress_CreatingShortcuts));
            if (previous != null)
                shortcuts.RemoveShortcuts(previous.Shortcuts);
            manifest.Shortcuts = shortcuts.CreateShortcuts(new ShortcutRequest
            {
                InstallDirectory = dir,
                AppExecutablePath = Path.Combine(dir, paths.AppExecutableName),
                CreateDesktopShortcut = options.CreateDesktopShortcut,
                CreateMenuShortcut = options.CreateMenuShortcut,
            }).ToList();

            File.WriteAllText(Path.Combine(dir, ManifestFileName), JsonSerializer.Serialize(manifest, JsonOptions));

            progress?.Report(new InstallProgress(94, SetupStrings.Progress_Registering));
            var size = manifest.Files
                .Select(f => SafeCombine(dir, f))
                .Where(f => f != null && File.Exists(f))
                .Sum(f => new FileInfo(f!).Length);
            uninstallEntry.Write(manifest, size,
                Path.Combine(dir, paths.UninstallerExecutableName),
                Path.Combine(dir, paths.AppExecutableName));

            if (!isUpdate)
                WriteAppLanguage(options.AppLanguage);

            progress?.Report(new InstallProgress(100, isUpdate ? SetupStrings.Progress_UpdateDone : SetupStrings.Progress_InstallDone));
            return manifest;
        }
        catch (Exception ex)
        {
            // Bei einer Neuinstallation alles wieder entfernen, was dieses Setup angelegt hat
            if (!isUpdate)
            {
                foreach (var file in written)
                    TryDeleteFile(file);
                TryDeleteFile(Path.Combine(dir, ManifestFileName));
                DeleteEmptyDirectories(dir);
                TryDeleteEmptyDirectory(dir);
            }

            if (ex is OperationCanceledException or InstallException)
                throw;
            throw new InstallException(DescribeError(ex, isUpdate), ex);
        }
    }

    /// <summary>
    /// Sprache aus dem Setup an die App weitergeben – nur, wenn es noch keine Einstellungen gibt (Neuinstallation nach
    /// einer früheren Deinstallation behält die alten Einstellungen). Ein Fehler hier bricht die Installation nicht ab.
    /// </summary>
    private void WriteAppLanguage(string? language)
    {
        if (string.IsNullOrWhiteSpace(language))
            return;
        try
        {
            var store = new AppSettingsStore(Path.Combine(paths.UserDataDirectory, Path.GetFileName(AppSettingsStore.DefaultFile)));
            if (!File.Exists(store.File))
                store.Save(new AppSettings(language.Trim()));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Die App startet dann in der Windows-Sprache; die Sprache lässt sich dort jederzeit ändern.
        }
    }

    private static string DescribeError(Exception ex, bool isUpdate) => ex switch
    {
        UnauthorizedAccessException => SetupStrings.Error_NoWriteAccess,
        IOException io when io.HResult == unchecked((int)0x80070020) => SetupStrings.Error_FileInUse,
        IOException when isUpdate => Loc.Format(SetupStrings.Error_CopyFailedUpdate, ("error", ex.Message)),
        IOException => Loc.Format(SetupStrings.Error_CopyFailed, ("error", ex.Message)),
        InvalidDataException => SetupStrings.Error_PackageCorrupt,
        _ => Loc.Format(SetupStrings.Error_Unexpected, ("error", ex.Message)),
    };

    // ------------------------------------------------------------------ Deinstallation

    public Task<UninstallResult> UninstallAsync(UninstallOptions options, IProgress<InstallProgress>? progress = null, CancellationToken cancellationToken = default)
        => Task.Run(() => Uninstall(options, progress, cancellationToken), cancellationToken);

    private UninstallResult Uninstall(UninstallOptions options, IProgress<InstallProgress>? progress, CancellationToken ct)
    {
        var dir = Path.TrimEndingDirectorySeparator(Path.GetFullPath(options.InstallDirectory));
        var manifest = TryReadManifest(dir)
            ?? throw new InstallException(SetupStrings.Uninstall_NotFound);

        if (processes.IsRunningFrom(dir, ProgramNames))
            throw new InstallException(SetupStrings.Install_AppRunning);

        progress?.Report(new InstallProgress(5, SetupStrings.Progress_RemovingShortcuts));
        shortcuts.RemoveShortcuts(manifest.Shortcuts);
        uninstallEntry.Remove();

        var running = processes.CurrentExecutablePath is { } p ? Path.GetFullPath(p) : null;
        var locked = new List<string>();
        for (var i = 0; i < manifest.Files.Count; i++)
        {
            ct.ThrowIfCancellationRequested();
            var file = SafeCombine(dir, manifest.Files[i]);
            if (file == null)
                continue;

            if (running != null && string.Equals(file, running, PathComparison))
                locked.Add(file);
            else if (!TryDeleteFile(file) && File.Exists(file))
                locked.Add(file);

            progress?.Report(new InstallProgress(10 + (int)(70.0 * (i + 1) / Math.Max(1, manifest.Files.Count)),
                Loc.Format(SetupStrings.Progress_Removing, ("file", DisplayPath.Format(manifest.Files[i])))));
        }

        TryDeleteFile(Path.Combine(dir, ManifestFileName));
        DeleteEmptyDirectories(dir);
        TryDeleteEmptyDirectory(dir);

        IReadOnlyList<string> keptDisks = [];
        if (options.DeleteUserData)
        {
            progress?.Report(new InstallProgress(90, SetupStrings.Progress_RemovingUserData));
            keptDisks = UserDataCleaner.Delete(paths.UserDataDirectory).KeptDiskFiles;
        }

        // Das laufende Deinstallationsprogramm und die von ihm geladenen Dateien werden nach seinem Ende entfernt
        if (locked.Count > 0)
            deferredDeleter.ScheduleAfterExit(locked, dir);

        progress?.Report(new InstallProgress(100, SetupStrings.Progress_Removed));
        return new UninstallResult { UserDataDeleted = options.DeleteUserData, KeptDiskFiles = keptDisks };
    }

    // ------------------------------------------------------------------ Hilfsmethoden

    private static string NormalizeRelative(string path) => path.Replace('\\', '/').TrimStart('/');

    private static bool TryDeleteFile(string? path)
    {
        if (string.IsNullOrEmpty(path) || !File.Exists(path))
            return false;
        try
        {
            File.SetAttributes(path, FileAttributes.Normal);
            File.Delete(path);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return false; }
    }

    internal static void TryDeleteEmptyDirectory(string path)
    {
        try
        {
            if (Directory.Exists(path) && !Directory.EnumerateFileSystemEntries(path).Any())
                Directory.Delete(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }

    /// <summary>Entfernt leere Unterordner (tiefste zuerst), nie den Ordner selbst.</summary>
    internal static void DeleteEmptyDirectories(string root)
    {
        if (!Directory.Exists(root))
            return;
        foreach (var sub in Directory.GetDirectories(root, "*", SearchOption.AllDirectories).OrderByDescending(d => d.Length))
            TryDeleteEmptyDirectory(sub);
    }
}
