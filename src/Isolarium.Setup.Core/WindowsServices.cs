using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using Isolarium.Core;
using Isolarium.Core.Localization;
using Isolarium.Setup.Core.Resources;
using Microsoft.Win32;

namespace Isolarium.Setup.Core;

/// <summary>Pfade unter Windows: Installation nur für den eigenen Benutzer, ohne Administratorrechte.</summary>
public sealed class WindowsPathProvider : IPathProvider
{
    public const string AppExe = "Isolarium.exe";
    public const string UninstallerExe = "Isolarium.Setup.exe";

    public string DefaultInstallDirectory { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", AppInfo.ProductName);

    public string UserDataDirectory => AppDataPaths.Root;
    public string AppExecutableName => AppExe;
    public string UninstallerExecutableName => UninstallerExe;
}

/// <summary>
/// Eintrag unter „Apps“ (HKCU, keine Administratorrechte). Anzeigename und Herausgeber bleiben sprachneutral.
/// </summary>
public sealed class RegistryUninstallEntry(string keyPath = RegistryUninstallEntry.DefaultKeyPath) : IUninstallEntry
{
    public const string DefaultKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\Isolarium";

    public string KeyPath { get; } = keyPath;

    public string? ReadInstallLocation()
    {
        using var key = Registry.CurrentUser.OpenSubKey(KeyPath);
        return key?.GetValue("InstallLocation") as string;
    }

    public void Write(InstallManifest manifest, long sizeBytes, string uninstallerPath, string iconPath)
    {
        using var key = Registry.CurrentUser.CreateSubKey(KeyPath, writable: true);
        key.SetValue("DisplayName", AppInfo.ProductName);
        key.SetValue("DisplayVersion", manifest.Version);
        key.SetValue("Publisher", AppInfo.ProductName);
        key.SetValue("InstallLocation", manifest.InstallDirectory);
        key.SetValue("InstallDate", manifest.InstalledAtUtc.ToLocalTime().ToString("yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture));
        key.SetValue("DisplayIcon", iconPath);
        key.SetValue("UninstallString", $"\"{uninstallerPath}\" --uninstall");
        key.SetValue("URLInfoAbout", AppInfo.RepositoryUrl);
        key.SetValue("EstimatedSize", (int)Math.Min(int.MaxValue, sizeBytes / 1024), RegistryValueKind.DWord);
        key.SetValue("NoModify", 1, RegistryValueKind.DWord);
        key.SetValue("NoRepair", 1, RegistryValueKind.DWord);
    }

    public void Remove() => Registry.CurrentUser.DeleteSubKeyTree(KeyPath, throwOnMissingSubKey: false);
}

/// <summary>Verknüpfungen (.lnk) im Startmenü und auf dem Desktop über das COM-Objekt WScript.Shell.</summary>
public sealed class WindowsShortcutService(string? startMenuDirectory = null, string? desktopDirectory = null) : IShortcutService
{
    public const string ShortcutFileName = "Isolarium.lnk";

    private readonly string _startMenuDirectory = startMenuDirectory ?? Environment.GetFolderPath(Environment.SpecialFolder.Programs);
    private readonly string _desktopDirectory = desktopDirectory ?? Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);

    public IReadOnlyList<string> CreateShortcuts(ShortcutRequest request)
    {
        var created = new List<string>();
        if (request.CreateMenuShortcut)
            created.Add(CreateLink(Path.Combine(_startMenuDirectory, ShortcutFileName), request));
        if (request.CreateDesktopShortcut)
            created.Add(CreateLink(Path.Combine(_desktopDirectory, ShortcutFileName), request));
        return created;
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

/// <summary>Prozesse prüfen und starten.</summary>
public sealed class ProcessService : IProcessService
{
    public string? CurrentExecutablePath => Environment.ProcessPath;

    public bool IsRunningFrom(string installDirectory, IEnumerable<string> executableNames)
    {
        var self = Environment.ProcessId;
        foreach (var name in executableNames)
        {
            var expected = Path.GetFullPath(Path.Combine(installDirectory, name));
            foreach (var process in Process.GetProcessesByName(Path.GetFileNameWithoutExtension(name)))
            {
                using (process)
                {
                    if (process.Id == self)
                        continue;
                    try
                    {
                        var path = process.MainModule?.FileName;
                        if (path == null || string.Equals(Path.GetFullPath(path), expected, StringComparison.OrdinalIgnoreCase))
                            return true;
                    }
                    catch (Exception ex) when (ex is Win32Exception or InvalidOperationException)
                    {
                        // Pfad nicht lesbar (z. B. Isolarium mit Administratorrechten) → vorsichtshalber als laufend werten
                        return true;
                    }
                }
            }
        }
        return false;
    }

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
