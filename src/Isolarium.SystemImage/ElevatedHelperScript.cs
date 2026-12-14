using System.Text;

namespace Isolarium.SystemImage;

/// <summary>
/// Der Teil des Systemabbilds, der mit Administratorrechten läuft: ein festes Skript für die Windows PowerShell aus
/// System32. Es prüft die Signatur von Disk2vhd, startet es, meldet den Zustand über „status.json“ und reagiert auf die
/// Abbruch-Datei der App. Aus dem (für den Benutzer beschreibbaren) Programmordner von Isolarium wird dabei nichts mit
/// Administratorrechten geladen: Das Skript steht in der Befehlszeile (-EncodedCommand), PowerShell lädt weder Profile
/// noch Module aus dem Benutzerprofil. Die Werte (Laufordner, Disk2vhd, Zieldatei) stehen als Zeichenkettenliterale im
/// Skript, nie als Code.
/// </summary>
public static class ElevatedHelperScript
{
    /// <summary>Windows PowerShell 5.1 aus System32 (nur für Administratoren beschreibbar).</summary>
    public static string PowerShellPath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "WindowsPowerShell", "v1.0", "powershell.exe");

    /// <summary>Exitcodes des Skripts.</summary>
    public const int ExitOk = 0, ExitSignatureInvalid = 2, ExitStartFailed = 3, ExitCancelled = 4, ExitStatusWriteFailed = 5;

    /// <summary>Gründe in „status.json“ (Feld „Reason“); den Text bildet die App in ihrer Sprache.</summary>
    public static class Reasons
    {
        public const string OpenFailed = "OpenFailed";
        public const string SignatureInvalid = "SignatureInvalid";
        public const string NotMicrosoft = "NotMicrosoft";
        public const string StartFailed = "StartFailed";
        public const string Cancelled = "Cancelled";
        public const string CancelledDeleted = "CancelledDeleted";
        public const string CancelledDeleteFailed = "CancelledDeleteFailed";
    }

    /// <summary>Höchstlänge der Befehlszeile (CreateProcess: 32 767 Zeichen, mit Reserve für den Programmpfad).</summary>
    public const int MaxCommandLineLength = 32_000;

    /// <summary>
    /// Befehlszeile für powershell.exe. Das Skript steht vollständig darin (-EncodedCommand) – es wird nie als Datei
    /// abgelegt und kann deshalb zwischen Schreiben und Start nicht ausgetauscht werden.
    /// </summary>
    /// <exception cref="ArgumentException">Die Pfade sind so lang, dass die Befehlszeile die Grenze von Windows überschreitet.</exception>
    public static IReadOnlyList<string> BuildArguments(string runFolder, string disk2VhdPath, string targetPath)
    {
        IReadOnlyList<string> args =
        [
            "-NoLogo", "-NoProfile", "-NonInteractive", "-WindowStyle", "Hidden",
            "-EncodedCommand", Convert.ToBase64String(Encoding.Unicode.GetBytes(Compact(Build(runFolder, disk2VhdPath, targetPath)))),
        ];
        var length = args.Sum(a => a.Length + 3) + PowerShellPath.Length + 3;
        if (length > MaxCommandLineLength)
            throw new ArgumentException($"command line too long ({length} > {MaxCommandLineLength})", nameof(targetPath));
        return args;
    }

    /// <summary>
    /// Kürzt das Skript für die Befehlszeile (UTF-16 in Base64 braucht fast das Dreifache): ohne Einrückung, Leer- und
    /// Kommentarzeilen. Zeilen in Zeichenketten gibt es in der Vorlage nicht; eingesetzte Werte stehen in einer Zeile.
    /// </summary>
    public static string Compact(string script) =>
        string.Join("\n", script.Split('\n')
            .Select(l => l.Trim())
            .Where(l => l.Length > 0 && !l.StartsWith('#')));

    /// <summary>Skript mit eingesetzten Werten.</summary>
    public static string Build(string runFolder, string disk2VhdPath, string targetPath) =>
        Template
            .Replace("__RUN__", Quote(runFolder), StringComparison.Ordinal)
            .Replace("__EXE__", Quote(disk2VhdPath), StringComparison.Ordinal)
            .Replace("__TARGET__", Quote(targetPath), StringComparison.Ordinal);

    /// <summary>
    /// Zeichenkettenliteral in einfachen Anführungszeichen. PowerShell wertet darin nichts aus; als Anführungszeichen gelten
    /// neben ' auch die typografischen ‘ ’ ‚ ‛ – jedes davon wird verdoppelt.
    /// </summary>
    public static string Quote(string value)
    {
        var sb = new StringBuilder("'", value.Length + 2);
        foreach (var c in value)
        {
            sb.Append(c);
            if (c is '\'' or '‘' or '’' or '‚' or '‛')
                sb.Append(c);
        }

        return sb.Append('\'').ToString();
    }

    // Windows PowerShell 5.1. Nur .NET-Aufrufe und Cmdlets aus System32 (Modulpfad wird zuerst festgelegt).
    // Die Prüfung entspricht AuthenticodeVerifier: gültige eingebettete Authenticode-Signatur, Signierer
    // „Microsoft Corporation“, Kette endet bei einer Microsoft-Stammzertifizierungsstelle.
    private const string Template = """
        $ErrorActionPreference = 'Stop'
        $ProgressPreference = 'SilentlyContinue'
        $sys = [Environment]::GetFolderPath('System')
        $env:PSModulePath = [IO.Path]::Combine($sys, 'WindowsPowerShell\v1.0\Modules')
        $run = __RUN__
        $exe = __EXE__
        $target = __TARGET__
        $utf8 = New-Object System.Text.UTF8Encoding $false

        function Get-Reason($err) {
            $e = $err.Exception
            while ($e.InnerException) { $e = $e.InnerException }
            return $e.Message
        }

        # Ein Fehler beim Melden wird nie verschluckt: Er landet in „fehler.log“ (bzw. auf stderr), und das Skript endet
        # mit Exitcode 5 – daran erkennt die App, dass sie dem Zustand nicht trauen kann, und zeigt das Protokoll an.
        $script:statusError = $null

        function Test-RunFolderRedirected {
            return (([IO.File]::GetAttributes($run) -band [IO.FileAttributes]::ReparsePoint) -ne 0)
        }

        function Write-Log($Text) {
            $line = [DateTime]::Now.ToString('yyyy-MM-dd HH:mm:ss') + ' ' + $Text
            [Console]::Error.WriteLine($line)
            # Nie durch einen umgelenkten Ordner schreiben (Verzeichnisverbindung im Laufordner).
            if (Test-RunFolderRedirected) { return }
            try { [IO.File]::AppendAllText([IO.Path]::Combine($run, 'fehler.log'), $line + "`r`n", $utf8) }
            catch { [Console]::Error.WriteLine('fehler.log: ' + (Get-Reason $_)) }
        }

        function Write-Status($State, $Reason = $null, $Details = $null, $ExitCode = $null) {
            if (Test-RunFolderRedirected) {
                $script:statusError = 'reparse point: ' + $run
                Write-Log "status.json ($State): $script:statusError"
                return
            }
            $json = ConvertTo-Json -Compress -InputObject ([ordered]@{ State = $State; Reason = $Reason; Details = $Details; ExitCode = $ExitCode })
            $file = [IO.Path]::Combine($run, 'status.json')
            $tmp = [IO.Path]::Combine($run, 'status-' + [Guid]::NewGuid().ToString('N') + '.tmp')
            $lastError = $null
            for ($i = 0; $i -lt 20; $i++) {
                try {
                    if (-not [IO.File]::Exists($tmp)) { [IO.File]::WriteAllText($tmp, $json, $utf8) }
                    # [NullString]::Value: $null käme bei einem string-Parameter als "" an (ungültiger Pfad).
                    if ([IO.File]::Exists($file)) { [IO.File]::Replace($tmp, $file, [NullString]::Value) } else { [IO.File]::Move($tmp, $file) }
                    return
                } catch {
                    # Meist liest die App die Datei gerade – kurz warten und erneut versuchen.
                    $lastError = Get-Reason $_
                    Start-Sleep -Milliseconds 50
                }
            }
            $script:statusError = $lastError
            Write-Log "status.json ($State), 20x: $lastError"
            try { [IO.File]::Delete($tmp) } catch { Write-Log ($tmp + ': ' + (Get-Reason $_)) }
        }

        function Exit-Script($Code) {
            if ($script:statusError) { exit 5 }
            exit $Code
        }

        function Get-Organization($cert) {
            foreach ($part in $cert.SubjectName.Decode([Security.Cryptography.X509Certificates.X500DistinguishedNameFlags]::UseNewLines).Split("`n")) {
                $p = $part.Trim()
                if ($p.StartsWith('O=')) { return $p.Substring(2).Trim('"') }
            }
            return $cert.GetNameInfo([Security.Cryptography.X509Certificates.X509NameType]::SimpleName, $false)
        }

        try {
            Write-Status 'Checking'
            # Kann die App nichts erfahren, Disk2vhd gar nicht erst starten.
            if ($script:statusError) { exit 5 }

            # Datei gegen Austausch sperren (Schreiben, Löschen, Umbenennen), solange geprüft und gestartet wird.
            try { $guard = [IO.File]::Open($exe, [IO.FileMode]::Open, [IO.FileAccess]::Read, [IO.FileShare]::Read) }
            catch { Write-Status 'Failed' 'OpenFailed' (Get-Reason $_); Exit-Script 3 }

            try {
                $sig = Microsoft.PowerShell.Security\Get-AuthenticodeSignature -LiteralPath $exe
                if ($sig.Status -ne [System.Management.Automation.SignatureStatus]::Valid) {
                    Write-Status 'Failed' 'SignatureInvalid' ([string]$sig.Status); Exit-Script 2
                }
                if ([string]$sig.SignatureType -ne 'Authenticode') {
                    Write-Status 'Failed' 'SignatureInvalid' 'NotEmbedded'; Exit-Script 2
                }
                $org = Get-Organization $sig.SignerCertificate
                $chain = New-Object System.Security.Cryptography.X509Certificates.X509Chain
                $chain.ChainPolicy.RevocationMode = [Security.Cryptography.X509Certificates.X509RevocationMode]::NoCheck
                [void]$chain.Build($sig.SignerCertificate)
                $root = ''
                if ($chain.ChainElements.Count -gt 0) { $root = $chain.ChainElements[$chain.ChainElements.Count - 1].Certificate.Subject }
                if ($org -cne 'Microsoft Corporation' -or $root -notlike '*Microsoft Root*') {
                    Write-Status 'Failed' 'NotMicrosoft' $org; Exit-Script 2
                }

                $psi = New-Object System.Diagnostics.ProcessStartInfo $exe
                $psi.UseShellExecute = $false
                $psi.WorkingDirectory = [IO.Path]::GetDirectoryName($exe)
                try { $p = [Diagnostics.Process]::Start($psi) }
                catch { Write-Status 'Failed' 'StartFailed' (Get-Reason $_); Exit-Script 3 }
                if (-not $p) { Write-Status 'Failed' 'StartFailed'; Exit-Script 3 }
            }
            finally { $guard.Dispose() }

            $start = [DateTime]::Now
            Write-Status 'Running'
            $cancel = [IO.Path]::Combine($run, 'abbrechen')
            while ($true) {
                if ([IO.File]::Exists($cancel)) {
                    if (-not $p.HasExited) {
                        # Disk2vhd samt Unterprozessen beenden. Als eigener Prozess gestartet: Eine Meldung von taskkill auf
                        # stderr würde in Windows PowerShell 5.1 sonst als Fehler das Skript abbrechen.
                        $kill = New-Object System.Diagnostics.ProcessStartInfo ([IO.Path]::Combine($sys, 'taskkill.exe')), ('/T /F /PID ' + $p.Id)
                        $kill.UseShellExecute = $false
                        $kill.CreateNoWindow = $true
                        try { $k = [Diagnostics.Process]::Start($kill); [void]$k.WaitForExit(30000) }
                        catch { Write-Log ('taskkill: ' + (Get-Reason $_)) }
                    }
                    [void]$p.WaitForExit(30000)
                    $reason = 'Cancelled'
                    $details = $null
                    try {
                        # Nur eine Datei löschen, die während dieses Laufs entstanden ist.
                        $info = New-Object System.IO.FileInfo $target
                        if ($info.Exists -and $info.CreationTime -ge $start.AddSeconds(-5)) { $info.Delete(); $reason = 'CancelledDeleted' }
                    } catch {
                        $reason = 'CancelledDeleteFailed'
                        $details = Get-Reason $_
                        Write-Log ($target + ': ' + $details)
                    }
                    Write-Status 'Cancelled' $reason $details
                    Exit-Script 4
                }
                if ($p.WaitForExit(500)) { break }
            }

            Write-Status 'Exited' $null $null $p.ExitCode
            Exit-Script 0
        }
        catch {
            $message = Get-Reason $_
            Write-Log ($_.Exception.GetType().FullName + ': ' + $message)
            Write-Status 'Failed' 'StartFailed' $message
            Exit-Script 3
        }
        """;
}
