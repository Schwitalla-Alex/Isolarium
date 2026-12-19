using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using Isolarium.Core;
using Isolarium.Core.Localization;
using Isolarium.Setup.Core.Resources;
using Microsoft.Win32;

namespace Isolarium.Setup.Core;

/// <summary>
/// Pfade unter Windows. Für das eigene Konto: %LOCALAPPDATA%\Programs\Isolarium (ohne Administratorrechte). Für alle
/// Benutzer: fest %ProgramFiles%\Isolarium – nur Administratoren können dort etwas ändern.
/// </summary>
public sealed class WindowsPathProvider(InstallScope scope = InstallScope.CurrentUser) : IPathProvider
{
    public const string AppExe = "Isolarium.exe";
    public const string UninstallerExe = "Isolarium.Setup.exe";

    public static string ProgramFilesDirectory { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), AppInfo.ProductName);

    public InstallScope Scope { get; } = scope;

    public string DefaultInstallDirectory => Scope == InstallScope.AllUsers
        ? AllUsersInstallDirectory
        : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", AppInfo.ProductName);

    public string AllUsersInstallDirectory => ProgramFilesDirectory;
    public string UserDataDirectory => AppDataPaths.Root;
    public string AppExecutableName => AppExe;
    public string UninstallerExecutableName => UninstallerExe;
}

/// <summary>
/// Eintrag unter „Apps“: für das eigene Konto unter HKCU (keine Administratorrechte), für alle Benutzer unter HKLM.
/// Anzeigename und Herausgeber bleiben sprachneutral.
/// </summary>
public sealed class RegistryUninstallEntry(string keyPath = RegistryUninstallEntry.DefaultKeyPath, InstallScope scope = InstallScope.CurrentUser) : IUninstallEntry
{
    public const string DefaultKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\Isolarium";

    public string KeyPath { get; } = keyPath;
    public InstallScope Scope { get; } = scope;

    private RegistryKey Hive => Scope == InstallScope.AllUsers ? Registry.LocalMachine : Registry.CurrentUser;

    public string? ReadInstallLocation()
    {
        using var key = Hive.OpenSubKey(KeyPath);
        return key?.GetValue("InstallLocation") as string;
    }

    public void Write(InstallManifest manifest, long sizeBytes, string uninstallerPath, string iconPath)
    {
        var allUsers = Scope == InstallScope.AllUsers ? " " + SilentSetup.AllUsersSwitch : string.Empty;
        using var key = Hive.CreateSubKey(KeyPath, writable: true);
        key.SetValue("DisplayName", AppInfo.ProductName);
        key.SetValue("DisplayVersion", manifest.Version);
        key.SetValue("Publisher", AppInfo.ProductName);
        key.SetValue("InstallLocation", manifest.InstallDirectory);
        key.SetValue("InstallDate", manifest.InstalledAtUtc.ToLocalTime().ToString("yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture));
        key.SetValue("DisplayIcon", iconPath);
        key.SetValue("UninstallString", $"\"{uninstallerPath}\" {SilentSetup.UninstallSwitch}{allUsers}");
        key.SetValue("QuietUninstallString", $"\"{uninstallerPath}\" {SilentSetup.UninstallSwitch} {SilentSetup.SilentSwitch}{allUsers}");
        key.SetValue("URLInfoAbout", AppInfo.RepositoryUrl);
        key.SetValue("EstimatedSize", (int)Math.Min(int.MaxValue, sizeBytes / 1024), RegistryValueKind.DWord);
        key.SetValue("NoModify", 1, RegistryValueKind.DWord);
        key.SetValue("NoRepair", 1, RegistryValueKind.DWord);
    }

    public void Remove() => Hive.DeleteSubKeyTree(KeyPath, throwOnMissingSubKey: false);
}

/// <summary>
/// Verknüpfungen (.lnk) im Startmenü und auf dem Desktop über das COM-Objekt WScript.Shell – für das eigene Konto
/// oder (Ordner „Alle Benutzer“) für alle.
/// </summary>
public sealed class WindowsShortcutService(string? startMenuDirectory = null, string? desktopDirectory = null) : IShortcutService
{
    public const string ShortcutFileName = "Isolarium.lnk";

    private readonly string _startMenuDirectory = startMenuDirectory ?? Environment.GetFolderPath(Environment.SpecialFolder.Programs);
    private readonly string _desktopDirectory = desktopDirectory ?? Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);

    /// <summary>Startmenü und Desktop für alle Benutzer (nur mit Administratorrechten beschreibbar).</summary>
    public static WindowsShortcutService ForAllUsers() => new(
        Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms),
        Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory));

    public IReadOnlyList<string> CreateShortcuts(ShortcutRequest request)
    {
        var fileName = string.IsNullOrWhiteSpace(request.Name) ? ShortcutFileName : SafeFileName(request.Name) + ".lnk";
        var created = new List<string>();
        if (request.CreateMenuShortcut)
            created.Add(CreateLink(Path.Combine(_startMenuDirectory, fileName), request));
        if (request.CreateDesktopShortcut)
            created.Add(CreateLink(Path.Combine(_desktopDirectory, fileName), request));
        return created;
    }

    /// <summary>Unzulässige Zeichen eines Dateinamens (aus Übersetzungen) durch Leerzeichen ersetzen.</summary>
    internal static string SafeFileName(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var cleaned = new string(name.Select(c => invalid.Contains(c) ? ' ' : c).ToArray()).Trim();
        return cleaned.Length == 0 ? AppInfo.ProductName : cleaned;
    }

    public void RemoveShortcuts(IEnumerable<string> shortcutPaths)
    {
        foreach (var path in shortcutPaths.Where(p => p.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase)))
        {
            try { if (File.Exists(path)) File.Delete(path); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
    }

    private static string CreateLink(string linkPath, ShortcutRequest request)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(linkPath)!);

        var shellType = Type.GetTypeFromProgID("WScript.Shell")
            ?? throw new InstallException(SetupStrings.Shortcut_NoWScriptShell);
        dynamic shell = Activator.CreateInstance(shellType)!;
        try
        {
            dynamic link = shell.CreateShortcut(linkPath);
            link.TargetPath = request.AppExecutablePath;
            link.WorkingDirectory = request.InstallDirectory;
            link.IconLocation = request.AppExecutablePath + ",0";
            link.Description = SetupStrings.Shortcut_Description;
            link.Save();
        }
        finally
        {
            System.Runtime.InteropServices.Marshal.FinalReleaseComObject(shell);
        }
        return linkPath;
    }
}

/// <summary>
/// Prozesse prüfen und starten. Pfad und Konto eines Prozesses werden mit den geringsten Rechten gelesen
/// (PROCESS_QUERY_LIMITED_INFORMATION) – so auch bei Isolarium mit Administratorrechten. Prozesse anderer Benutzer sind
/// nur mit Administratorrechten lesbar (im Helfer für alle Benutzer); ohne gelten sie als <see cref="RunningState.Unknown"/>.
/// </summary>
public sealed partial class ProcessService : IProcessService
{
    private const uint ProcessQueryLimitedInformation = 0x1000;
    private const uint TokenQuery = 0x0008;

    public string? CurrentExecutablePath => Environment.ProcessPath;

    public RunningState FindRunning(string installDirectory, IEnumerable<string> executableNames)
    {
        var self = Environment.ProcessId;
        string? ownSid;
        using (var identity = System.Security.Principal.WindowsIdentity.GetCurrent())
            ownSid = identity.User?.Value;

        var result = RunningState.NotRunning;
        foreach (var name in executableNames)
        {
            var expected = Path.GetFullPath(Path.Combine(installDirectory, name));
            foreach (var process in Process.GetProcessesByName(Path.GetFileNameWithoutExtension(name)))
            {
                using (process)
                {
                    if (process.Id == self)
                        continue;
                    var (path, sid) = ReadProcess(process.Id);
                    if (path == null)
                    {
                        if (result == RunningState.NotRunning)
                            result = RunningState.Unknown;
                        continue;
                    }
                    if (!string.Equals(Path.GetFullPath(path), expected, StringComparison.OrdinalIgnoreCase))
                        continue;
                    // Das Konto eigener Prozesse ist immer lesbar (auch erhöhter); ein unlesbares gehört einem anderen
                    if (ownSid == null || (sid != null && string.Equals(sid, ownSid, StringComparison.OrdinalIgnoreCase)))
                        return RunningState.CurrentUser;
                    result = RunningState.OtherUser;
                }
            }
        }
        return result;
    }

    /// <summary>Programmpfad und Konto (SID) eines Prozesses; null, wo es sich nicht lesen lässt.</summary>
    private static (string? Path, string? Sid) ReadProcess(int processId)
    {
        var handle = OpenProcess(ProcessQueryLimitedInformation, false, (uint)processId);
        if (handle == IntPtr.Zero)
            return (null, null);
        try
        {
            var buffer = new StringBuilder(1024);
            var size = (uint)buffer.Capacity;
            var path = QueryFullProcessImageName(handle, 0, buffer, ref size) ? buffer.ToString(0, (int)size) : null;

            string? sid = null;
            if (OpenProcessToken(handle, TokenQuery, out var token))
            {
                try
                {
                    using var identity = new System.Security.Principal.WindowsIdentity(token);
                    sid = identity.User?.Value;
                }
                catch (Exception ex) when (ex is ArgumentException or System.Security.SecurityException or UnauthorizedAccessException)
                {
                    sid = null;
                }
                finally
                {
                    CloseHandle(token);
                }
            }
            return (path, sid);
        }
        finally
        {
            CloseHandle(handle);
        }
    }

    [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr OpenProcess(uint access, bool inheritHandle, uint processId);

    [System.Runtime.InteropServices.DllImport("kernel32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode, SetLastError = true)]
    private static extern bool QueryFullProcessImageName(IntPtr process, uint flags, StringBuilder exeName, ref uint size);

    [System.Runtime.InteropServices.DllImport("advapi32.dll", SetLastError = true)]
    private static extern bool OpenProcessToken(IntPtr process, uint access, out IntPtr token);

    [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool CloseHandle(IntPtr handle);

    public void Start(string executablePath, string workingDirectory)
    {
        Process.Start(new ProcessStartInfo(executablePath)
        {
            WorkingDirectory = workingDirectory,
            UseShellExecute = false,
        })?.Dispose();
    }
}

/// <summary>
/// Installationspaket als eingebettete Ressource „payload.zip“ (vom Release-Skript per -p:PayloadZip=… eingebunden).
/// Setup und App haben über Directory.Build.props dieselbe Version.
/// </summary>
public sealed class EmbeddedPayloadProvider(Assembly assembly) : IPayloadProvider
{
    public const string ResourceName = "payload.zip";

    public bool IsAvailable => assembly.GetManifestResourceInfo(ResourceName) != null;
    public string Version => AppInfo.Version;

    public Stream OpenPayload() =>
        assembly.GetManifestResourceStream(ResourceName) ?? throw new InstallException(SetupStrings.Install_NoPayload);
}

/// <summary>Installationspaket aus einer Datei (nur für Prüfungen im Debug-Build, siehe Isolarium.Setup).</summary>
public sealed class FilePayloadProvider(string zipPath) : IPayloadProvider
{
    public bool IsAvailable => File.Exists(zipPath);
    public string Version => AppInfo.Version;
    public Stream OpenPayload() => File.OpenRead(zipPath);
}

/// <summary>
/// Ein laufendes Programm kann sich unter Windows nicht selbst löschen, und das Deinstallationsprogramm läuft aus dem
/// Installationsordner (es nutzt die .NET-Laufzeit der App). Ein verstecktes Windows-PowerShell-Skript in %TEMP% wartet
/// deshalb auf das Ende dieses Prozesses, löscht dann genau die übrig gebliebenen Dateien aus dem Manifest, leere
/// Ordner und zuletzt sich selbst.
/// </summary>
public sealed class DeferredDeleter : IDeferredDeleter
{
    public void ScheduleAfterExit(IReadOnlyList<string> files, string directory)
    {
        var script = Path.Combine(Path.GetTempPath(), $"Isolarium-Deinstallation-{Guid.NewGuid():N}.ps1");
        // Mit BOM, damit Windows PowerShell 5.1 Pfade mit Umlauten richtig liest
        File.WriteAllText(script, BuildScript(Environment.ProcessId, files, directory, LogFile), new UTF8Encoding(true));

        var system = Environment.GetFolderPath(Environment.SpecialFolder.System);
        var powershell = Path.Combine(system, "WindowsPowerShell", "v1.0", "powershell.exe");
        Process.Start(new ProcessStartInfo(powershell)
        {
            ArgumentList = { "-NoProfile", "-NonInteractive", "-ExecutionPolicy", "Bypass", "-WindowStyle", "Hidden", "-File", script },
            CreateNoWindow = true,
            UseShellExecute = false,
            WindowStyle = ProcessWindowStyle.Hidden,
        })?.Dispose();
    }

    /// <summary>Liste der Dateien, die sich nicht löschen ließen (nur vorhanden, wenn etwas übrig blieb).</summary>
    public static string LogFile => Path.Combine(Path.GetTempPath(), "Isolarium-Deinstallation.log");

    /// <summary>
    /// Zeichenkettenliteral in einfachen Anführungszeichen. Als Anführungszeichen gelten in PowerShell neben ' auch die
    /// typografischen ‘ ’ ‚ ‛ (z. B. in „O’Brien“) – jedes davon wird verdoppelt.
    /// </summary>
    public static string Quote(string s)
    {
        var sb = new StringBuilder("'", s.Length + 2);
        foreach (var c in s)
        {
            sb.Append(c);
            if (c is '\'' or '\u2018' or '\u2019' or '\u201A' or '\u201B')
                sb.Append(c);
        }

        return sb.Append('\'').ToString();
    }

    /// <summary>
    /// Inhalt des Skripts. Was sich auch nach den Wiederholungen nicht löschen lässt, bleibt nicht still liegen: Das Skript
    /// schreibt die Dateien nach <paramref name="logFile"/> und zeigt einen Hinweis in der Sprache der Deinstallation.
    /// </summary>
    public static string BuildScript(int processId, IReadOnlyList<string> files, string directory, string logFile)
    {
        var rightToLeft = System.Globalization.CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft;
        var message = Loc.Format(SetupStrings.Uninstall_LeftoverFiles, ("log", DisplayPath.Format(logFile)));

        var sb = new StringBuilder();
        sb.AppendLine("$ErrorActionPreference = 'SilentlyContinue'");
        sb.AppendLine($"Wait-Process -Id {processId} -Timeout 300");
        sb.AppendLine("Start-Sleep -Milliseconds 500");
        sb.AppendLine("$files = @(");
        sb.AppendLine(string.Join(",\r\n", files.Select(f => "  " + Quote(f))));
        sb.AppendLine(")");
        sb.AppendLine("foreach ($f in $files) {");
        sb.AppendLine("  for ($i = 0; $i -lt 20 -and (Test-Path -LiteralPath $f); $i++) {");
        sb.AppendLine("    Remove-Item -LiteralPath $f -Force");
        sb.AppendLine("    if (Test-Path -LiteralPath $f) { Start-Sleep -Milliseconds 500 }");
        sb.AppendLine("  }");
        sb.AppendLine("}");
        sb.AppendLine($"$dir = {Quote(directory)}");
        sb.AppendLine("if (Test-Path -LiteralPath $dir) {");
        sb.AppendLine("  Get-ChildItem -LiteralPath $dir -Directory -Recurse -Force | Sort-Object { $_.FullName.Length } -Descending | ForEach-Object {");
        sb.AppendLine("    if (-not (Get-ChildItem -LiteralPath $_.FullName -Force)) { Remove-Item -LiteralPath $_.FullName -Force }");
        sb.AppendLine("  }");
        sb.AppendLine("  if (-not (Get-ChildItem -LiteralPath $dir -Force)) { Remove-Item -LiteralPath $dir -Force }");
        sb.AppendLine("}");
        sb.AppendLine("$left = @($files | Where-Object { Test-Path -LiteralPath $_ })");
        sb.AppendLine("if ($left.Count -gt 0) {");
        sb.AppendLine($"  $log = {Quote(logFile)}");
        sb.AppendLine("  [IO.File]::WriteAllLines($log, [string[]](@((Get-Date -Format 'yyyy-MM-dd HH:mm:ss')) + $left))");
        sb.AppendLine("  Add-Type -AssemblyName PresentationFramework");
        sb.AppendLine(rightToLeft
            ? "  $options = [System.Windows.MessageBoxOptions]'RtlReading, RightAlign'"
            : "  $options = [System.Windows.MessageBoxOptions]::None");
        sb.AppendLine($"  [void][System.Windows.MessageBox]::Show({Quote(message)}, {Quote(SetupStrings.Window_UninstallTitle)}, 'OK', 'Warning', 'OK', $options)");
        sb.AppendLine("}");
        sb.AppendLine("Remove-Item -LiteralPath $PSCommandPath -Force");
        return sb.ToString();
    }
}

/// <summary>
/// Wie <see cref="DeferredDeleter"/>, aber für die Deinstallation für alle Benutzer im erhöhten Helfer: Das Skript läuft
/// mit Administratorrechten und darf deshalb nie als Datei in einem Ordner liegen, den der Benutzer ändern kann
/// (%TEMP%). Es wird als <c>-EncodedCommand</c> an die Windows PowerShell aus System32 übergeben und wartet, bis kein
/// Programm mehr aus dem Ordner läuft – das Deinstallationsfenster ohne Administratorrechte und der Helfer selbst nutzen
/// dieselben Dateien. Ohne Meldungsfenster (der Helfer kann in einer Sitzung ohne Desktop laufen, z. B. als SYSTEM);
/// was übrig bleibt, entfernt Windows beim nächsten Neustart.
/// </summary>
public sealed class ElevatedDeferredDeleter : IDeferredDeleter
{
    /// <summary>
    /// Liste der zu löschenden Dateien (relativ, eine je Zeile) im Programmordner selbst: Den können nur Administratoren
    /// ändern, und mit ein paar hundert Dateien wäre die Befehlszeile (höchstens 32 767 Zeichen) zu kurz.
    /// </summary>
    public const string RemovalListName = ".setup-entfernen.txt";

    public void ScheduleAfterExit(IReadOnlyList<string> files, string directory)
    {
        var root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(directory));
        try
        {
            WriteRemovalList(files, root);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            DeleteOnReboot(files, directory);
            return;
        }

        var encoded = Encode(BuildScript(root));

        var system = Environment.GetFolderPath(Environment.SpecialFolder.System);
        var powershell = Path.Combine(system, "WindowsPowerShell", "v1.0", "powershell.exe");
        Process.Start(new ProcessStartInfo(powershell)
        {
            ArgumentList = { "-NoProfile", "-NonInteractive", "-WindowStyle", "Hidden", "-EncodedCommand", encoded },
            CreateNoWindow = true,
            UseShellExecute = false,
            WindowStyle = ProcessWindowStyle.Hidden,
        })?.Dispose();
    }

    /// <summary>Schreibt die Dateien relativ zum Ordner in <see cref="RemovalListName"/>; fremde Pfade bleiben draußen.</summary>
    internal static void WriteRemovalList(IReadOnlyList<string> files, string root)
    {
        var relative = files.Select(f => RelativeTo(root, f)).Where(r => !Path.IsPathRooted(r) && !r.Contains("..", StringComparison.Ordinal));
        File.WriteAllLines(Path.Combine(root, RemovalListName), relative, new UTF8Encoding(true));
    }

    internal static string Encode(string script) => Convert.ToBase64String(Encoding.Unicode.GetBytes(script));

    /// <summary>
    /// Skript: warten (höchstens 5 Minuten), bis kein Prozess mehr aus dem Ordner läuft; dann die Dateien, leere Ordner
    /// und den Ordner löschen. Was sich nicht löschen lässt, wird für den nächsten Neustart vorgemerkt.
    /// </summary>
    public static string BuildScript(string directory)
    {
        var root = Path.TrimEndingDirectorySeparator(directory);
        var sb = new StringBuilder();
        sb.AppendLine("$ErrorActionPreference = 'SilentlyContinue'");
        sb.AppendLine($"$dir = {DeferredDeleter.Quote(root)}");
        sb.AppendLine("$prefix = $dir + '\\'");
        sb.AppendLine("$deadline = (Get-Date).AddMinutes(5)");
        sb.AppendLine("do {");
        sb.AppendLine("  Start-Sleep -Milliseconds 500");
        sb.AppendLine("  $busy = @(Get-Process | Where-Object { $_.Id -ne $PID -and $_.Path -and $_.Path.StartsWith($prefix, [StringComparison]::OrdinalIgnoreCase) })");
        sb.AppendLine("} while ($busy.Count -gt 0 -and (Get-Date) -lt $deadline)");
        sb.AppendLine($"$list = Join-Path $dir {DeferredDeleter.Quote(RemovalListName)}");
        sb.AppendLine("$files = @(Get-Content -LiteralPath $list -Encoding UTF8)");
        sb.AppendLine("Remove-Item -LiteralPath $list -Force");
        sb.AppendLine("$sig = '[DllImport(\"kernel32.dll\", CharSet = CharSet.Unicode)] public static extern bool MoveFileEx(string a, string b, int f);'");
        sb.AppendLine("foreach ($f in $files) {");
        // Nur Pfade innerhalb des Ordners (die Liste schreibt das Setup selbst; trotzdem nichts außerhalb anfassen)
        sb.AppendLine("  if (-not $f -or $f.Contains('..') -or $f.Contains(':') -or $f.StartsWith('\\')) { continue }");
        sb.AppendLine("  $p = Join-Path $dir $f");
        sb.AppendLine("  for ($i = 0; $i -lt 20 -and (Test-Path -LiteralPath $p); $i++) {");
        sb.AppendLine("    Remove-Item -LiteralPath $p -Force");
        sb.AppendLine("    if (Test-Path -LiteralPath $p) { Start-Sleep -Milliseconds 500 }");
        sb.AppendLine("  }");
        sb.AppendLine("  if (Test-Path -LiteralPath $p) {");
        sb.AppendLine("    if (-not ('Isolarium.Reboot' -as [type])) { Add-Type -Namespace Isolarium -Name Reboot -MemberDefinition $sig }");
        sb.AppendLine("    [void][Isolarium.Reboot]::MoveFileEx($p, $null, 4)");
        sb.AppendLine("  }");
        sb.AppendLine("}");
        sb.AppendLine("if (Test-Path -LiteralPath $dir) {");
        sb.AppendLine("  Get-ChildItem -LiteralPath $dir -Directory -Recurse -Force | Sort-Object { $_.FullName.Length } -Descending | ForEach-Object {");
        sb.AppendLine("    if (-not (Get-ChildItem -LiteralPath $_.FullName -Force)) { Remove-Item -LiteralPath $_.FullName -Force }");
        sb.AppendLine("  }");
        sb.AppendLine("  if (-not (Get-ChildItem -LiteralPath $dir -Force)) { Remove-Item -LiteralPath $dir -Force }");
        sb.AppendLine("}");
        return sb.ToString();
    }

    private static string RelativeTo(string root, string file)
    {
        var full = Path.GetFullPath(file);
        return full.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
            ? full[(root.Length + 1)..]
            : full;
    }

    /// <summary>Ersatzweg bei sehr vielen Dateien: Windows löscht sie beim nächsten Neustart (MoveFileEx).</summary>
    private static void DeleteOnReboot(IReadOnlyList<string> files, string directory)
    {
        foreach (var file in files)
            MoveFileEx(file, null, MoveFileDelayUntilReboot);
        MoveFileEx(directory, null, MoveFileDelayUntilReboot);
    }

    private const int MoveFileDelayUntilReboot = 4;

    [System.Runtime.InteropServices.DllImport("kernel32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode, SetLastError = true)]
    private static extern bool MoveFileEx(string existingFileName, string? newFileName, int flags);
}

/// <summary>Läuft der eigene Prozess mit Administratorrechten?</summary>
public static class ProcessElevation
{
    public static bool IsElevated()
    {
        using var identity = System.Security.Principal.WindowsIdentity.GetCurrent();
        return new System.Security.Principal.WindowsPrincipal(identity).IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);
    }
}
