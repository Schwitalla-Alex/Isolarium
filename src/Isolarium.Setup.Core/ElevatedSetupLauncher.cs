using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;

namespace Isolarium.Setup.Core;

/// <summary>
/// Startet eine erhöhte Instanz des Setups (Helfer „für alle Benutzer“, Helfer für die Gruppe „Hyper-V-Administratoren“),
/// ohne dass dabei etwas aus einem Ordner geladen wird, den der Benutzer ändern kann.
/// <para>
/// Das Einzeldatei-Setup liegt meist im Download-Ordner und entpackt Teile von sich in einen Ordner des Benutzers.
/// Direkt erhöht gestartet, könnte es Bibliotheken aus Ordnern laden, die der Benutzer ändern kann (CWE-427) – teils
/// bevor eigener Code läuft, daher hilft keine Einstellung im Prozess selbst. Deshalb wird erhöht zuerst die
/// Windows PowerShell aus System32 gestartet, mit einem festen Skript in der Befehlszeile (<c>-EncodedCommand</c>). Es
/// kopiert das Setup in einen neuen Ordner unter Program Files, auf den nur Administratoren und SYSTEM Zugriff haben,
/// legt den Entpackordner dort hinein (<c>DOTNET_BUNDLE_EXTRACT_BASE_DIR</c>), startet die Kopie mit den festen
/// Argumenten, gibt deren Rückgabecode weiter und löscht den Ordner wieder.
/// </para>
/// Ist das Setup keine Einzeldatei (installiertes Deinstallationsprogramm in Program Files, Debug-Build), startet es
/// sich direkt erhöht: Dann gibt es keinen Entpackordner, und in Program Files kann nur ein Administrator DLLs ablegen.
/// </summary>
public static class ElevatedSetupLauncher
{
    /// <summary>Windows PowerShell 5.1 aus System32 (nur für Administratoren beschreibbar).</summary>
    public static string PowerShellPath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "WindowsPowerShell", "v1.0", "powershell.exe");

    /// <summary>Präfix des Arbeitsordners unter Program Files (danach eine zufällige GUID).</summary>
    public const string StageFolderPrefix = "Isolarium-Setup-";

    /// <summary>Läuft dieser Prozess als Einzeldatei-Bundle (Assemblies ohne eigenen Pfad)?</summary>
#pragma warning disable IL3000 // gewollt: Der leere Pfad ist genau das Merkmal des Einzeldatei-Bundles.
    public static bool IsSingleFileBundle => string.IsNullOrEmpty(typeof(ElevatedSetupLauncher).Assembly.Location);
#pragma warning restore IL3000

    /// <summary>
    /// Startet <paramref name="setupExe"/> erhöht mit <paramref name="arguments"/> (nur feste Schalter und geprüfte Werte,
    /// keine Pfade) und wartet auf das Ende. Rückgabe: Rückgabecode des Setups.
    /// </summary>
    /// <exception cref="System.ComponentModel.Win32Exception">UAC-Abfrage abgelehnt (1223) oder Start nicht möglich.</exception>
    public static int Run(string setupExe, string arguments)
    {
        ProcessStartInfo info;
        if (IsSingleFileBundle)
        {
            // Prüfsumme jetzt (vor der UAC-Abfrage) bilden: Das erhöhte Skript vergleicht damit seine Kopie und erkennt
            // so einen Austausch der Datei zwischen Abfrage und Kopie.
            info = new ProcessStartInfo(PowerShellPath)
            {
                Arguments = string.Join(" ", BuildPowerShellArguments(setupExe, arguments, ComputeSha256(setupExe))),
                // Arbeitsordner System32: nicht der (beschreibbare) Ordner des Aufrufers
                WorkingDirectory = Environment.GetFolderPath(Environment.SpecialFolder.System),
            };
        }
        else
        {
            info = new ProcessStartInfo(setupExe) { Arguments = arguments };
        }

        info.UseShellExecute = true;
        info.Verb = "runas";
        info.WindowStyle = ProcessWindowStyle.Hidden;

        using var process = Process.Start(info) ?? throw new System.ComponentModel.Win32Exception();
        process.WaitForExit();
        return process.ExitCode;
    }

    /// <summary>SHA-256 einer Datei als Hex-Zeichenkette in Großbuchstaben (wie im Skript).</summary>
    public static string ComputeSha256(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
        return Convert.ToHexString(SHA256.HashData(stream));
    }

    /// <summary>Argumente für powershell.exe; das Skript steht vollständig darin, nie als Datei.</summary>
    public static IReadOnlyList<string> BuildPowerShellArguments(string setupExe, string arguments, string expectedSha256,
        string? stageParent = null, string? testUserSid = null) =>
    [
        "-NoLogo", "-NoProfile", "-NonInteractive", "-WindowStyle", "Hidden", "-ExecutionPolicy", "Bypass",
        "-EncodedCommand",
        Convert.ToBase64String(Encoding.Unicode.GetBytes(BuildScript(setupExe, arguments, expectedSha256, stageParent, testUserSid))),
    ];

    /// <summary>
    /// Skript mit eingesetzten Werten (als Zeichenkettenliterale, nie als Code). <paramref name="stageParent"/> und
    /// <paramref name="testUserSid"/> nur für Tests ohne Administratorrechte: anderer Elternordner statt Program Files
    /// und ein zusätzliches Konto mit Zugriff auf den Arbeitsordner. Im Setup bleiben beide leer.
    /// </summary>
    public static string BuildScript(string setupExe, string arguments, string expectedSha256,
        string? stageParent = null, string? testUserSid = null)
    {
        if (expectedSha256.Length != 64 || !expectedSha256.All(Uri.IsHexDigit))
            throw new ArgumentException("SHA-256 expected (64 hex digits)", nameof(expectedSha256));
        if (testUserSid != null && !HyperVAdminGroup.IsValidUserSid(testUserSid))
            throw new ArgumentException("invalid SID", nameof(testUserSid));

        var sids = "'S-1-5-32-544', 'S-1-5-18'" + (testUserSid == null ? "" : ", " + DeferredDeleter.Quote(testUserSid));
        return Template
            .Replace("__SRC__", DeferredDeleter.Quote(Path.GetFullPath(setupExe)), StringComparison.Ordinal)
            .Replace("__ARGS__", DeferredDeleter.Quote(arguments), StringComparison.Ordinal)
            .Replace("__HASH__", DeferredDeleter.Quote(expectedSha256.ToUpperInvariant()), StringComparison.Ordinal)
            .Replace("__PARENT__", stageParent == null ? "[Environment]::GetFolderPath('ProgramFiles')" : DeferredDeleter.Quote(Path.GetFullPath(stageParent)), StringComparison.Ordinal)
            .Replace("__SIDS__", sids, StringComparison.Ordinal)
            .Replace("__CHANGED__", SetupExitCodes.SetupFileChanged.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal)
            .Replace("__PREFIX__", DeferredDeleter.Quote(StageFolderPrefix), StringComparison.Ordinal);
    }

    // Windows PowerShell 5.1, nur .NET-Aufrufe (keine Cmdlets, die aus Modulordnern geladen würden; der Modulpfad wird
    // trotzdem auf System32 festgelegt). 1603 = allgemeiner Fehler wie SetupExitCodes.Failed. Die Kopie wird gegen die
    // Prüfsumme aus dem Aufruf geprüft; erst danach wird sie gestartet. Der Arbeitsordner wird in jedem Fall gelöscht.
    private const string Template = """
        $ErrorActionPreference = 'Stop'
        $sys = [Environment]::GetFolderPath('System')
        $env:PSModulePath = [IO.Path]::Combine($sys, 'WindowsPowerShell\v1.0\Modules')
        $src = __SRC__
        $arguments = __ARGS__
        $expected = __HASH__
        $dir = [IO.Path]::Combine(__PARENT__, __PREFIX__ + [Guid]::NewGuid().ToString('N'))
        $code = 1603
        try {
            # Nur Administratoren (S-1-5-32-544) und SYSTEM (S-1-5-18), ohne geerbte Rechte
            $sec = [System.Security.AccessControl.DirectorySecurity]::new()
            $sec.SetAccessRuleProtection($true, $false)
            foreach ($sid in __SIDS__) {
                $id = [System.Security.Principal.SecurityIdentifier]::new($sid)
                $sec.AddAccessRule([System.Security.AccessControl.FileSystemAccessRule]::new($id, 'FullControl', 'ContainerInherit, ObjectInherit', 'None', 'Allow'))
            }
            [void][IO.Directory]::CreateDirectory($dir, $sec)
            $exe = [IO.Path]::Combine($dir, 'Isolarium-Setup.exe')
            [IO.File]::Copy($src, $exe)
            $sha = [Security.Cryptography.SHA256]::Create()
            $fs = [IO.File]::OpenRead($exe)
            try { $actual = [BitConverter]::ToString($sha.ComputeHash($fs)).Replace('-', '') } finally { $fs.Dispose(); $sha.Dispose() }
            if ($actual -ne $expected) {
                $code = __CHANGED__
            } else {
                $extract = [IO.Path]::Combine($dir, 'x')
                [void][IO.Directory]::CreateDirectory($extract)
                $psi = [Diagnostics.ProcessStartInfo]::new($exe)
                $psi.Arguments = $arguments
                $psi.UseShellExecute = $false
                $psi.CreateNoWindow = $true
                $psi.WorkingDirectory = $dir
                $psi.EnvironmentVariables['DOTNET_BUNDLE_EXTRACT_BASE_DIR'] = $extract
                $p = [Diagnostics.Process]::Start($psi)
                $p.WaitForExit()
                $code = $p.ExitCode
            }
        } catch {
            $code = 1603
        } finally {
            for ($i = 0; $i -lt 40 -and [IO.Directory]::Exists($dir); $i++) {
                try { [IO.Directory]::Delete($dir, $true) } catch { [Threading.Thread]::Sleep(250) }
            }
        }
        exit $code
        """;
}