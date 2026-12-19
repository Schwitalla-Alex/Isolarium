using System.IO.Compression;
using System.Text.Json;
using Isolarium.Core.Localization;
using Isolarium.Core.Settings;
using Isolarium.Setup.Core.Resources;

namespace Isolarium.Setup.Core;

/// <summary>
/// Installation, Update und Deinstallation (übernommen aus StudyScope, nur Windows) – für eine Installationsart
/// (<see cref="IPathProvider.Scope"/>): für das eigene Konto oder, im erhöhten Helfer, für alle Benutzer.
///
/// Sicherheitsregeln:
/// - Geschrieben wird nur in den Installationsordner; ZIP-Einträge mit „..“ oder absoluten Pfaden werden abgelehnt.
///   Für alle Benutzer ist der Ordner fest (%ProgramFiles%\Isolarium), ein anderer wird abgelehnt.
/// - Der Datenordner wird bei Installation und Update nicht angefasst und darf nicht im Installationsordner liegen.
///   Einzige Ausnahme: Bei einer Neuinstallation für das eigene Konto wird die im Setup gewählte Sprache in die
///   Einstellungen geschrieben, wenn es noch keine gibt.
/// - Läuft Isolarium noch (auch bei einem anderen Benutzer), wird nichts verändert. Ein Update entpackt erst alles in
///   einen Zwischenordner und tauscht dann die Dateien; scheitert der Tausch, kommen die alten Dateien zurück – nie
///   halb aktualisiert.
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

    /// <summary>Zwischenordner im Installationsordner: neue Dateien vor dem Tausch.</summary>
    internal const string StagingFolderName = ".setup-neu";

    /// <summary>Zwischenordner im Installationsordner: alte Dateien bis zum erfolgreichen Abschluss.</summary>
    internal const string BackupFolderName = ".setup-alt";

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private static readonly StringComparison PathComparison = StringComparison.OrdinalIgnoreCase;

    private IEnumerable<string> ProgramNames => [paths.AppExecutableName, paths.UninstallerExecutableName];

    public InstallScope Scope => paths.Scope;

    /// <summary>Vorschlag (eigenes Konto) bzw. fester Ordner (für alle Benutzer).</summary>
    public string DefaultInstallDirectory => paths.DefaultInstallDirectory;

    // ------------------------------------------------------------------ Vorhandene Installation

    public ExistingInstallation? FindExistingInstallation()
    {
        // Für alle Benutzer zählt nur der feste Ordner – kein Pfad aus der Registry
        IEnumerable<string?> candidates = paths.Scope == InstallScope.AllUsers
            ? [paths.AllUsersInstallDirectory]
            : [uninstallEntry.ReadInstallLocation(), paths.DefaultInstallDirectory];

        foreach (var dir in candidates.Where(d => !string.IsNullOrWhiteSpace(d)).Select(d => d!).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            // Eine Installation für das eigene Konto liegt nie im Ordner für alle Benutzer
            if (paths.Scope == InstallScope.CurrentUser && IsSameOrInside(dir, paths.AllUsersInstallDirectory))
                continue;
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

        var allUsers = Path.TrimEndingDirectorySeparator(Path.GetFullPath(paths.AllUsersInstallDirectory));
        if (paths.Scope == InstallScope.AllUsers)
        {
            // Für alle Benutzer gibt es nur den festen Ordner (der Helfer nimmt keinen Pfad entgegen)
            if (!string.Equals(full, allUsers, PathComparison))
                return SetupStrings.Folder_Invalid;
        }
        else if (IsSameOrInside(full, allUsers))
        {
            return Loc.Format(SetupStrings.Folder_IsAllUsersFolder, ("folder", DisplayPath.Format(allUsers)));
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

    // ------------------------------------------------------------------ Läuft Isolarium noch?

    /// <summary>
    /// Bricht ab, wenn Isolarium aus dem Ordner läuft – beim eigenen oder einem anderen Konto. Zwei Prüfungen: die
    /// Prozessliste (für eine genaue Meldung) und die Dateien selbst (ein laufendes Programm lässt sich nicht zum
    /// Schreiben öffnen – das erkennt auch Prozesse, deren Pfad ohne Administratorrechte nicht lesbar ist).
    /// </summary>
    private void EnsureNotRunning(string dir, IEnumerable<string> executableNames, IEnumerable<string> filesToCheck)
    {
        var state = processes.FindRunning(dir, executableNames);
        // Ohne lesbaren Pfad: Mit Administratorrechten (für alle Benutzer) ist das ein fremder Prozess, sonst entscheidet
        // die Dateiprüfung (Isolarium eines anderen Benutzers aus dessen eigenem Ordner stört hier nicht).
        if (state == RunningState.Unknown && paths.Scope == InstallScope.AllUsers)
            state = RunningState.OtherUser;

        switch (state)
        {
            case RunningState.CurrentUser:
                throw new InstallException(SetupStrings.Install_AppRunning, InstallErrorKind.AppRunning);
            case RunningState.OtherUser:
                throw new InstallException(SetupStrings.Install_AppRunningOtherUser, InstallErrorKind.AppRunningOtherUser);
        }

        if (FindLockedFiles(filesToCheck).Count > 0)
        {
            throw state == RunningState.Unknown
                ? new InstallException(SetupStrings.Install_AppRunningOtherUser, InstallErrorKind.AppRunningOtherUser)
                : new InstallException(SetupStrings.Install_AppRunning, InstallErrorKind.AppRunning);
        }
    }

    /// <summary>
    /// Dateien, die sich nicht zum Schreiben öffnen lassen, weil ein anderer Prozess sie benutzt (laufendes Programm,
    /// geladene DLL). Kurz gesperrte Dateien (Virenscanner) werden nach einer Pause erneut geprüft.
    /// </summary>
    internal static IReadOnlyList<string> FindLockedFiles(IEnumerable<string> files)
    {
        var candidates = files.Where(File.Exists).ToList();
        for (var attempt = 0; ; attempt++)
        {
            var locked = candidates.Where(IsLocked).ToList();
            if (locked.Count == 0 || attempt >= 2)
                return locked;
            Thread.Sleep(300);
            candidates = locked;
        }
    }

    private static bool IsLocked(string file)
    {
        try
        {
            using var _ = new FileStream(file, FileMode.Open, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete);
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            return false;   // keine Schreibrechte: meldet der Tausch selbst (und rollt zurück)
        }
        catch (IOException)
        {
            return true;
        }
    }

    // ------------------------------------------------------------------ Installation / Update

    public Task<InstallManifest> InstallAsync(InstallOptions options, IProgress<InstallProgress>? progress = null, CancellationToken cancellationToken = default)
        => Task.Run(() => Install(options, progress, cancellationToken), cancellationToken);

    public InstallManifest Install(InstallOptions options, IProgress<InstallProgress>? progress, CancellationToken ct)
    {
        if (ValidateInstallDirectory(options.InstallDirectory) is { } error)
            throw new InstallException(error, InstallErrorKind.InvalidFolder);

        var dir = Path.TrimEndingDirectorySeparator(Path.GetFullPath(options.InstallDirectory.Trim()));

        if (!payload.IsAvailable)
            throw new InstallException(SetupStrings.Install_NoPayload, InstallErrorKind.PackageMissing);

        var previous = TryReadManifest(dir);
        var isUpdate = previous != null;

        progress?.Report(new InstallProgress(0, SetupStrings.Progress_Preparing));
        EnsureNotRunning(dir, ProgramNames,
            (previous?.Files ?? []).Select(f => SafeCombine(dir, f)).OfType<string>());

        var dirExisted = Directory.Exists(dir);
        var staging = Path.Combine(dir, StagingFolderName);
        var backup = Path.Combine(dir, BackupFolderName);
        var swap = new FileSwap(dir, staging, backup);

        try
        {
            Directory.CreateDirectory(dir);
            DeleteOwnFolder(staging);   // Reste eines abgebrochenen Laufs
            DeleteOwnFolder(backup);

            using var stream = payload.OpenPayload();
            using var zip = new ZipArchive(stream, ZipArchiveMode.Read);

            // Erst alle Einträge prüfen, dann schreiben – ein manipuliertes Paket schreibt gar nichts
            var entries = zip.Entries.Where(e => !string.IsNullOrEmpty(e.Name)).ToList();
            foreach (var entry in entries)
            {
                var relative = NormalizeRelative(entry.FullName);
                if (SafeCombine(dir, entry.FullName) == null
                    || string.Equals(relative, ManifestFileName, PathComparison)
                    || relative.StartsWith(StagingFolderName + "/", PathComparison)
                    || relative.StartsWith(BackupFolderName + "/", PathComparison))
                    throw new InstallException(Loc.Format(SetupStrings.Install_InvalidPackagePath, ("path", DisplayPath.Format(entry.FullName))), InstallErrorKind.PackageCorrupt);
            }
            if (!entries.Any(e => string.Equals(NormalizeRelative(e.FullName), paths.AppExecutableName, PathComparison)))
                throw new InstallException(SetupStrings.Error_PackageCorrupt, InstallErrorKind.PackageCorrupt);

            // 1. Alles in den Zwischenordner entpacken – die vorhandene Installation bleibt dabei unberührt
            var files = new List<string>();
            for (var i = 0; i < entries.Count; i++)
            {
                ct.ThrowIfCancellationRequested();
                var entry = entries[i];
                var target = SafeCombine(staging, entry.FullName)!;
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                entry.ExtractToFile(target, overwrite: true);
                files.Add(NormalizeRelative(entry.FullName));
                progress?.Report(new InstallProgress(5 + (int)(65.0 * (i + 1) / entries.Count),
                    Loc.Format(SetupStrings.Progress_Copying, ("file", DisplayPath.Format(entry.FullName)))));
            }
            files = files.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            ct.ThrowIfCancellationRequested();

            // 2. Tauschen: alte Dateien (auch nicht mehr benötigte und das Manifest) in den Sicherungsordner, neue an
            //    ihren Platz. Ab hier kein Abbruch mehr – nur noch der Rücktausch bei einem Fehler.
            progress?.Report(new InstallProgress(72, SetupStrings.Progress_RemovingObsolete));
            if (previous != null)
            {
                var current = new HashSet<string>(files, StringComparer.OrdinalIgnoreCase);
                foreach (var old in previous.Files.Where(f => !current.Contains(f)))
                    swap.MoveAway(old);
            }
            swap.MoveAway(ManifestFileName);
            foreach (var file in files)
                swap.MoveIn(file);

            var manifest = new InstallManifest
            {
                Version = payload.Version,
                InstallDirectory = dir,
                InstalledAtUtc = DateTime.UtcNow,
                Files = files,
            };

            progress?.Report(new InstallProgress(88, SetupStrings.Progress_CreatingShortcuts));
            // Erst die neuen anlegen, dann die nicht mehr gewünschten alten entfernen – scheitert das Anlegen, bleiben
            // die alten (sie zeigen auf dieselbe Exe und funktionieren nach dem Rücktausch weiter)
            manifest.Shortcuts = shortcuts.CreateShortcuts(new ShortcutRequest
            {
                InstallDirectory = dir,
                AppExecutablePath = Path.Combine(dir, paths.AppExecutableName),
                CreateDesktopShortcut = options.CreateDesktopShortcut,
                CreateMenuShortcut = options.CreateMenuShortcut,
                Name = options.ShortcutName,
            }).ToList();
            if (previous != null)
                shortcuts.RemoveShortcuts(previous.Shortcuts.Except(manifest.Shortcuts, StringComparer.OrdinalIgnoreCase));

            File.WriteAllText(Path.Combine(dir, ManifestFileName), JsonSerializer.Serialize(manifest, JsonOptions));

            progress?.Report(new InstallProgress(94, SetupStrings.Progress_Registering));
            var size = manifest.Files
                .Select(f => SafeCombine(dir, f))
                .Where(f => f != null && File.Exists(f))
                .Sum(f => new FileInfo(f!).Length);
            uninstallEntry.Write(manifest, size,
                Path.Combine(dir, paths.UninstallerExecutableName),
                Path.Combine(dir, paths.AppExecutableName));

            // 3. Erfolgreich: Sicherung und Zwischenordner weg
            swap.Commit();
            DeleteEmptyDirectories(dir);

            if (!isUpdate && paths.Scope == InstallScope.CurrentUser)
                WriteAppLanguageIfNew(options.AppLanguage);

            progress?.Report(new InstallProgress(100, isUpdate ? SetupStrings.Progress_UpdateDone : SetupStrings.Progress_InstallDone));
            return manifest;
        }
        catch (Exception ex)
        {
            // Alte Dateien zurück, neue weg; bei einer Neuinstallation auch der Ordner
            swap.Rollback();
            DeleteEmptyDirectories(dir);
            if (!dirExisted)
                TryDeleteEmptyDirectory(dir);

            if (ex is OperationCanceledException or InstallException)
                throw;
            throw new InstallException(DescribeError(ex, isUpdate), ex, ErrorKindOf(ex));
        }
    }

    /// <summary>
    /// Sprache aus dem Setup an die App weitergeben – nur, wenn es noch keine Einstellungen gibt (Neuinstallation nach
    /// einer früheren Deinstallation behält die alten Einstellungen). Ein Fehler hier bricht die Installation nicht ab.
    /// Bei „für alle Benutzer“ ruft die Oberfläche das ohne Administratorrechte für das eigene Konto auf.
    /// </summary>
    public void WriteAppLanguageIfNew(string? language)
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

    /// <summary>
    /// Benennt die Verknüpfungen einer Installation für das eigene Konto um (z. B. „Isolarium (nur für mich)“, wenn es
    /// daneben eine Installation für alle Benutzer gibt) und trägt die neuen Pfade ins Manifest ein.
    /// </summary>
    public void RenameShortcuts(ExistingInstallation installation, string name)
    {
        var manifest = installation.Manifest;
        var renamed = new List<string>();
        foreach (var link in manifest.Shortcuts)
        {
            var folder = Path.GetDirectoryName(link);
            var target = folder == null ? link : Path.Combine(folder, WindowsShortcutService.SafeFileName(name) + ".lnk");
            try
            {
                if (File.Exists(link) && !string.Equals(link, target, PathComparison))
                    File.Move(link, target, overwrite: true);
                renamed.Add(File.Exists(target) ? target : link);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                renamed.Add(link);
            }
        }
        manifest.Shortcuts = renamed;
        try
        {
            File.WriteAllText(Path.Combine(installation.InstallDirectory, ManifestFileName), JsonSerializer.Serialize(manifest, JsonOptions));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Die alten Pfade im Manifest stören nur beim späteren Entfernen der Verknüpfungen
        }
    }

    private static InstallErrorKind ErrorKindOf(Exception ex) => ex switch
    {
        UnauthorizedAccessException => InstallErrorKind.NoWriteAccess,
        InvalidDataException => InstallErrorKind.PackageCorrupt,
        IOException io when io.HResult == unchecked((int)0x80070020) => InstallErrorKind.AppRunning,
        _ => InstallErrorKind.Other,
    };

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

    public UninstallResult Uninstall(UninstallOptions options, IProgress<InstallProgress>? progress, CancellationToken ct)
    {
        var dir = Path.TrimEndingDirectorySeparator(Path.GetFullPath(options.InstallDirectory));
        if (paths.Scope == InstallScope.AllUsers
            && !string.Equals(dir, Path.TrimEndingDirectorySeparator(Path.GetFullPath(paths.AllUsersInstallDirectory)), PathComparison))
            throw new InstallException(SetupStrings.Uninstall_NotFound, InstallErrorKind.NotInstalled);

        var manifest = TryReadManifest(dir)
            ?? throw new InstallException(SetupStrings.Uninstall_NotFound, InstallErrorKind.NotInstalled);

        // Nur das Programm selbst prüfen: Das Deinstallationsprogramm (und ggf. seine erhöhte zweite Instanz) läuft
        // aus demselben Ordner und nutzt dieselben Laufzeitdateien.
        var app = Path.Combine(dir, paths.AppExecutableName);
        EnsureNotRunning(dir, [paths.AppExecutableName], [app, Path.ChangeExtension(app, ".dll")]);

        progress?.Report(new InstallProgress(5, SetupStrings.Progress_RemovingShortcuts));
        shortcuts.RemoveShortcuts(manifest.Shortcuts);
        uninstallEntry.Remove();

        var running = processes.CurrentExecutablePath is { } p ? Path.GetFullPath(p) : null;
        // Läuft das Deinstallationsprogramm selbst aus diesem Ordner (auf der Laufzeit der App), lädt es Teile davon erst
        // später nach – WPF z. B. System.Diagnostics.Tracing beim Beenden. Dann alle Programmdateien erst nach seinem
        // Ende löschen; Verknüpfungen, Eintrag und Manifest sind schon jetzt weg.
        var selfHosted = running != null && running.StartsWith(dir + Path.DirectorySeparatorChar, PathComparison);
        var locked = new List<string>();
        for (var i = 0; i < manifest.Files.Count; i++)
        {
            ct.ThrowIfCancellationRequested();
            var file = SafeCombine(dir, manifest.Files[i]);
            if (file == null)
                continue;

            if (selfHosted || (running != null && string.Equals(file, running, PathComparison)))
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

    /// <summary>Löscht einen eigenen Zwischenordner samt Inhalt (folgt keinen Verknüpfungen).</summary>
    private static void DeleteOwnFolder(string path)
    {
        var info = new DirectoryInfo(path);
        if (!info.Exists)
            return;
        if (info.LinkTarget != null || info.Attributes.HasFlag(FileAttributes.ReparsePoint))
        {
            info.Delete();   // nur die Verknüpfung selbst
            return;
        }
        info.Delete(recursive: true);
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

    /// <summary>
    /// Tausch der Dateien mit Rücktausch: Jede Datei wird nur verschoben (im selben Laufwerk, sofort), nie halb
    /// geschrieben. <see cref="Rollback"/> stellt den Zustand vor dem Tausch wieder her.
    /// </summary>
    private sealed class FileSwap(string dir, string staging, string backup)
    {
        private readonly List<(string Target, string Saved)> _movedAway = [];
        private readonly List<string> _movedIn = [];

        public bool Touched => _movedAway.Count > 0 || _movedIn.Count > 0;

        /// <summary>Alte Datei in den Sicherungsordner (falls vorhanden).</summary>
        public void MoveAway(string relative)
        {
            var target = SafeCombine(dir, relative);
            if (target == null || !File.Exists(target))
                return;
            var saved = SafeCombine(backup, relative)!;
            Directory.CreateDirectory(Path.GetDirectoryName(saved)!);
            File.Move(target, saved);
            _movedAway.Add((target, saved));
        }

        /// <summary>Neue Datei aus dem Zwischenordner an ihren Platz; eine alte vorher in die Sicherung.</summary>
        public void MoveIn(string relative)
        {
            MoveAway(relative);
            var target = SafeCombine(dir, relative)!;
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Move(SafeCombine(staging, relative)!, target);
            _movedIn.Add(target);
        }

        public void Commit()
        {
            TryDeleteFolder(backup);
            TryDeleteFolder(staging);
        }

        public void Rollback()
        {
            // Vor dem Tausch liegt nur der Zwischenordner im Installationsordner – das Manifest bleibt dann unberührt
            if (Touched)
            {
                foreach (var file in _movedIn.AsEnumerable().Reverse())
                    TryDeleteFile(file);
                TryDeleteFile(Path.Combine(dir, ManifestFileName));
            }
            foreach (var (target, saved) in _movedAway.AsEnumerable().Reverse())
            {
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                    File.Move(saved, target, overwrite: true);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            }
            TryDeleteFolder(backup);
            TryDeleteFolder(staging);
        }

        private static void TryDeleteFolder(string path)
        {
            try { DeleteOwnFolder(path); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
    }
}
