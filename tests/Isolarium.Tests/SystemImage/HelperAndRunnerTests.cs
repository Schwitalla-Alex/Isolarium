using System.Diagnostics;
using System.IO;
using System.Text;
using Isolarium.SystemImage;

namespace Isolarium.Tests.SystemImage;

/// <summary>Attrappe eines Prozesses: endet, wenn <see cref="Exit"/> aufgerufen oder er beendet wird.</summary>
internal sealed class FakeProcess : IStartedProcess
{
    private readonly ManualResetEventSlim _exited = new();
    public bool Killed { get; private set; }
    public int ExitCode { get; private set; }
    public bool HasExited => _exited.IsSet;

    public void Exit(int code) { ExitCode = code; _exited.Set(); }
    public void Kill() { Killed = true; Exit(-1); }

    public bool WaitForExit(TimeSpan timeout) =>
        _exited.Wait(TimeSpan.FromMilliseconds(Math.Min(timeout.TotalMilliseconds, 20)));

    public void Dispose() { }
}

/// <summary>Das feste Skript mit Administratorrechten: Aufbau und Befehlszeile.</summary>
public class ElevatedHelperScriptTests
{
    [Fact]
    public void PowerShell_KommtAusSystem32()
    {
        var system = Environment.GetFolderPath(Environment.SpecialFolder.System);

        Assert.Equal(Path.Combine(system, "WindowsPowerShell", "v1.0", "powershell.exe"), ElevatedHelperScript.PowerShellPath);
    }

    [Fact]
    public void Befehlszeile_OhneProfil_SkriptNurAlsEncodedCommand()
    {
        var args = ElevatedHelperScript.BuildArguments(@"C:\Daten\lauf", @"C:\Tools\disk2vhd64.exe", @"D:\abbild.vhdx");

        Assert.Equal(["-NoLogo", "-NoProfile", "-NonInteractive", "-WindowStyle", "Hidden", "-EncodedCommand"], args.Take(6));
        Assert.Equal(7, args.Count);
        var script = Encoding.Unicode.GetString(Convert.FromBase64String(args[6]));
        Assert.Equal(ElevatedHelperScript.Compact(ElevatedHelperScript.Build(@"C:\Daten\lauf", @"C:\Tools\disk2vhd64.exe", @"D:\abbild.vhdx")), script);
        Assert.Contains(@"$exe = 'C:\Tools\disk2vhd64.exe'", script);
        Assert.Contains(@"$target = 'D:\abbild.vhdx'", script);
        Assert.DoesNotContain("__", script);
    }

    [Fact]
    public void Befehlszeile_PasstAuchMitLangenPfadenInDieWindowsGrenze()
    {
        // Drei Pfade mit je 1 000 Zeichen – weit über MAX_PATH (260), wie sie nur mit „langen Pfaden“ vorkommen.
        var longPath = @"C:\" + string.Join('\\', Enumerable.Repeat(new string('x', 99), 10));

        var args = ElevatedHelperScript.BuildArguments(longPath, longPath + ".exe", longPath + ".vhdx");

        Assert.True(args.Sum(a => a.Length + 3) < ElevatedHelperScript.MaxCommandLineLength, $"{args.Sum(a => a.Length + 3)} Zeichen");
    }

    [Fact]
    public void Befehlszeile_ZuLang_KlareAusnahmeStattAbgeschnittenemSkript()
    {
        var hugePath = @"C:\" + new string('x', 20_000);

        Assert.Throws<ArgumentException>(() => ElevatedHelperScript.BuildArguments("C:\\lauf", hugePath, "C:\\a.vhdx"));
    }

    [Fact]
    public void Compact_OhneEinrueckungUndKommentare_WerteBleibenGleich()
    {
        var script = ElevatedHelperScript.Compact(ElevatedHelperScript.Build(@"C:\Lauf  mit  Leerzeichen ", "b", "c"));

        Assert.Contains(@"$run = 'C:\Lauf  mit  Leerzeichen '", script);
        Assert.DoesNotContain("\n ", script);
        Assert.DoesNotContain("\n#", script);
    }

    [Fact]
    public void Skript_LegtModulpfadVorJedemCmdletAufSystem32Fest()
    {
        var script = ElevatedHelperScript.Build("a", "b", "c");

        var modulePath = script.IndexOf("$env:PSModulePath = [IO.Path]::Combine($sys, 'WindowsPowerShell\\v1.0\\Modules')", StringComparison.Ordinal);
        Assert.True(modulePath > 0);
        Assert.True(modulePath < script.IndexOf("New-Object", StringComparison.Ordinal));
        Assert.True(modulePath < script.IndexOf("ConvertTo-Json", StringComparison.Ordinal));
        Assert.Contains("Microsoft.PowerShell.Security\\Get-AuthenticodeSignature", script);
    }

    [Theory]
    [InlineData("C:\\O'Brien", "'C:\\O''Brien'")]
    [InlineData("C:\\a\u2019b", "'C:\\a\u2019\u2019b'")]
    [InlineData("C:\\a\u2018\u201A\u201Bb", "'C:\\a\u2018\u2018\u201A\u201A\u201B\u201Bb'")]
    [InlineData("C:\\$(Remove-Item x)\\\"`n", "'C:\\$(Remove-Item x)\\\"`n'")]
    public void Quote_VerdoppeltAlleArtenEinfacherAnfuehrungszeichen(string value, string expected) =>
        Assert.Equal(expected, ElevatedHelperScript.Quote(value));
}

/// <summary>Meldungen aus „status.json“ bildet die App in ihrer Sprache.</summary>
public class HelperStatusTests
{
    [Fact]
    public void SignaturUngueltig_Verstaendlich() =>
        Assert.Equal("Disk2vhd wurde nicht gestartet, weil die Programmdatei nicht gültig von Microsoft signiert ist. Die Datei hat keine gültige Signatur (keine Signatur vorhanden).",
            new HelperStatus(HelperState.Failed, Reason: "SignatureInvalid", Details: "NotSigned").Describe());

    [Fact]
    public void NichtVonMicrosoft_NenntSignierer() =>
        Assert.Contains("Contoso", new HelperStatus(HelperState.Failed, Reason: "NotMicrosoft", Details: "Contoso").Describe());

    [Fact]
    public void Abbruch_MitUndOhneLoeschen()
    {
        Assert.Equal("Abgebrochen.", new HelperStatus(HelperState.Cancelled, Reason: "Cancelled").Describe());
        Assert.Contains("gelöscht", new HelperStatus(HelperState.Cancelled, Reason: "CancelledDeleted").Describe());
    }

    [Fact]
    public void Abbruch_LoeschenFehlgeschlagen_NenntGrund() =>
        Assert.Equal("Abgebrochen. Die unvollständige Datei konnte nicht gelöscht werden: Zugriff verweigert",
            new HelperStatus(HelperState.Cancelled, Reason: "CancelledDeleteFailed", Details: "Zugriff verweigert").Describe());

    [Fact]
    public void StartFehlgeschlagen_OhneAngabe() =>
        Assert.Contains("nicht gestartet", new HelperStatus(HelperState.Failed, Reason: "StartFailed").Describe());

    [Fact]
    public void OhneGrund_KeineMeldung() =>
        Assert.Null(new HelperStatus(HelperState.Running).Describe());
}

/// <summary>
/// Führt das echte Skript aus – ohne Administratorrechte und ohne Disk2vhd. Als Attrappen dienen eine unsignierte Datei,
/// cmd.exe (nur per Katalog signiert) und dotnet.exe (eingebettet von Microsoft signiert, endet ohne Argumente sofort).
/// </summary>
public class ElevatedHelperScriptRunTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "IsolariumTests-" + Guid.NewGuid().ToString("N"));
    private readonly string _run;
    private readonly string _target;

    public ElevatedHelperScriptRunTests()
    {
        _run = Directory.CreateDirectory(Path.Combine(_dir, "lauf")).FullName;
        _target = Path.Combine(_dir, "abbild.vhdx");
    }

    public void Dispose() => Directory.Delete(_dir, recursive: true);

    private static string? DotNet
    {
        get
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "dotnet", "dotnet.exe");
            return File.Exists(path) ? path : null;
        }
    }

    private (int ExitCode, HelperStatus? Status) RunScript(string exe)
    {
        var info = new ProcessStartInfo(ElevatedHelperScript.PowerShellPath)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        foreach (var argument in ElevatedHelperScript.BuildArguments(_run, exe, _target))
            info.ArgumentList.Add(argument);
        using var process = Process.Start(info)!;
        var output = process.StandardOutput.ReadToEndAsync();
        var error = process.StandardError.ReadToEndAsync();
        Assert.True(process.WaitForExit(TimeSpan.FromSeconds(60)), "Skript hängt");
        Assert.True(error.Result.Length == 0 || process.ExitCode != 0, error.Result);
        return (process.ExitCode, HelperProtocol.ReadStatus(_run));
    }

    [Fact]
    public void UnsignierteDatei_StartetNicht()
    {
        var exe = Path.Combine(_dir, "disk2vhd64.exe");
        File.WriteAllBytes(exe, [0x4D, 0x5A, 1, 2, 3]);

        var (code, status) = RunScript(exe);

        Assert.Equal(ElevatedHelperScript.ExitSignatureInvalid, code);
        Assert.Equal(HelperState.Failed, status!.State);
        Assert.Equal("SignatureInvalid", status.Reason);
        Assert.Contains("nicht gültig von Microsoft signiert", status.Describe());
    }

    [Fact]
    public void NurKatalogSigniert_StartetNicht()
    {
        var cmd = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "cmd.exe");

        var (code, status) = RunScript(cmd);

        Assert.Equal(ElevatedHelperScript.ExitSignatureInvalid, code);
        Assert.Equal(new HelperStatus(HelperState.Failed, Reason: "SignatureInvalid", Details: "NotEmbedded"), status);
    }

    [Fact]
    public void DateiFehlt_MeldetOeffnenFehlgeschlagen()
    {
        var (code, status) = RunScript(Path.Combine(_dir, "fehlt", "disk2vhd64.exe"));

        Assert.Equal(ElevatedHelperScript.ExitStartFailed, code);
        Assert.Equal(HelperState.Failed, status!.State);
        Assert.Equal("OpenFailed", status.Reason);
        Assert.False(string.IsNullOrEmpty(status.Details));
    }

    [Fact]
    public void PfadMitAnfuehrungszeichen_WirdNichtAusgefuehrt()
    {
        var marker = Path.Combine(_dir, "ausgefuehrt");
        var exe = Path.Combine(_dir, $"x'; New-Item '{marker}'; '.exe");

        var (_, status) = RunScript(exe);

        Assert.False(File.Exists(marker));
        Assert.Equal("OpenFailed", status!.Reason);
    }

    [Fact]
    public void StatusNichtSchreibbar_StartetNicht_ProtokolliertUndEndetMitCode5()
    {
        // Ein Ordner mit dem Namen der Statusdatei: Jeder Schreibversuch scheitert.
        Directory.CreateDirectory(HelperProtocol.StatusFile(_run));
        var cmd = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "cmd.exe");

        var (code, _) = RunScript(cmd);

        Assert.Equal(ElevatedHelperScript.ExitStatusWriteFailed, code);
        var line = HelperProtocol.ReadLastErrorLogLine(_run);
        Assert.NotNull(line);
        Assert.Contains("status.json (Checking)", line);
    }

    [Fact]
    public void MicrosoftSigniert_StartetUndMeldetEnde()
    {
        if (DotNet is not { } dotnet)
            return;

        var (code, status) = RunScript(dotnet);

        Assert.Equal(ElevatedHelperScript.ExitOk, code);
        Assert.Equal(HelperState.Exited, status!.State);
        Assert.NotNull(status.ExitCode);
    }

    [Fact]
    public void Abbruch_LoeschtNeueZieldatei()
    {
        if (DotNet is not { } dotnet)
            return;
        File.WriteAllText(HelperProtocol.CancelFile(_run), "");
        File.WriteAllText(_target, "halb fertig");

        var (code, status) = RunScript(dotnet);

        Assert.Equal(ElevatedHelperScript.ExitCancelled, code);
        Assert.Equal(new HelperStatus(HelperState.Cancelled, Reason: "CancelledDeleted"), status);
        Assert.False(File.Exists(_target));
    }

    [Fact]
    public void Abbruch_LaesstAlteZieldateiStehen()
    {
        if (DotNet is not { } dotnet)
            return;
        File.WriteAllText(HelperProtocol.CancelFile(_run), "");
        File.WriteAllText(_target, "alt");
        File.SetCreationTime(_target, DateTime.Now.AddHours(-1));

        var (_, status) = RunScript(dotnet);

        Assert.Equal("Cancelled", status!.Reason);
        Assert.True(File.Exists(_target));
    }
}

public class SystemImageRunnerTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "IsolariumTests-" + Guid.NewGuid().ToString("N"));

    public SystemImageRunnerTests() => Directory.CreateDirectory(_dir);

    public void Dispose() => Directory.Delete(_dir, recursive: true);

    private sealed class FakeLauncher(FakeProcess? process) : IElevatedLauncher
    {
        public IReadOnlyList<string>? Arguments { get; private set; }
        public string? FileName { get; private set; }

        public IStartedProcess? StartElevated(string fileName, IReadOnlyList<string> arguments)
        {
            FileName = fileName;
            Arguments = arguments;
            return process;
        }

        /// <summary>Laufordner aus dem Skript der Befehlszeile.</summary>
        public string RunFolder
        {
            get
            {
                var script = Encoding.Unicode.GetString(Convert.FromBase64String(Arguments![^1]));
                var line = script.Split('\n').Single(l => l.TrimStart().StartsWith("$run = ", StringComparison.Ordinal));
                return line.Trim()["$run = ".Length..].Trim('\'');
            }
        }
    }

    private string Target => Path.Combine(_dir, "abbild.vhdx");

    [Fact]
    public void UacAbgelehnt_Null_UndKeinLaufordnerBleibt()
    {
        var runs = Path.Combine(_dir, "laeufe");
        var runner = new SystemImageRunner(new FakeLauncher(null), runs);

        Assert.Null(runner.Start(@"C:\Tools\disk2vhd64.exe", Target, 100));
        Assert.Empty(Directory.GetDirectories(runs));
    }

    [Fact]
    public void Start_ErhoehtNurPowerShellAusSystem32_UndZeigtFortschritt()
    {
        var process = new FakeProcess();
        var launcher = new FakeLauncher(process);
        var runner = new SystemImageRunner(launcher, Path.Combine(_dir, "laeufe"));

        var run = runner.Start(@"C:\Tools\disk2vhd64.exe", Target, expectedBytes: 1000)!;

        Assert.Equal(ElevatedHelperScript.PowerShellPath, launcher.FileName);
        var runFolder = launcher.RunFolder;
        Assert.True(Directory.Exists(runFolder));
        Assert.Equal(ElevatedHelperScript.BuildArguments(runFolder, @"C:\Tools\disk2vhd64.exe", Target), launcher.Arguments);

        // Noch keine Meldung des Skripts
        var p0 = run.GetProgress();
        Assert.Null(p0.State);
        Assert.False(p0.IsFinished);

        HelperProtocol.WriteStatus(runFolder, new HelperStatus(HelperState.Running));
        File.WriteAllBytes(Target, new byte[250]);
        var p1 = run.GetProgress();
        Assert.Equal(HelperState.Running, p1.State);
        Assert.Equal(250, p1.WrittenBytes);
        Assert.Equal(25, p1.Percent);

        File.WriteAllBytes(Target, new byte[1200]);
        Assert.Equal(99, run.GetProgress().Percent); // nie 100 %, solange Disk2vhd läuft

        HelperProtocol.WriteStatus(runFolder, new HelperStatus(HelperState.Exited, null, 0));
        process.Exit(0);
        var done = run.GetProgress();
        Assert.True(done.IsFinished);
        Assert.Equal(100, done.Percent);
    }

    [Fact]
    public void Meldung_AusGrundDesSkripts()
    {
        var launcher = new FakeLauncher(new FakeProcess());
        var run = new SystemImageRunner(launcher, Path.Combine(_dir, "laeufe")).Start("d.exe", Target, 1)!;

        HelperProtocol.WriteStatus(launcher.RunFolder, new HelperStatus(HelperState.Cancelled, Reason: "CancelledDeleted"));

        Assert.Equal("Abgebrochen. Die unvollständige Datei wurde gelöscht.", run.GetProgress().Message);
    }

    [Fact]
    public void Abbrechen_LegtAbbruchDateiAn()
    {
        var launcher = new FakeLauncher(new FakeProcess());
        var run = new SystemImageRunner(launcher, Path.Combine(_dir, "laeufe")).Start("d.exe", Target, 1)!;

        run.Cancel();

        Assert.True(File.Exists(HelperProtocol.CancelFile(launcher.RunFolder)));
    }

    [Fact]
    public void HilfsprozessAbgestuerzt_GiltAlsFehler()
    {
        var process = new FakeProcess();
        var launcher = new FakeLauncher(process);
        var run = new SystemImageRunner(launcher, Path.Combine(_dir, "laeufe")).Start("d.exe", Target, 1)!;
        HelperProtocol.WriteStatus(launcher.RunFolder, new HelperStatus(HelperState.Running));

        process.Exit(-1073741819);
        var p = run.GetProgress();

        Assert.True(p.IsFinished);
        Assert.Equal(HelperState.Failed, p.State);
        Assert.Contains("unerwartet beendet", p.Message);
    }

    [Fact]
    public void StatusNichtMeldbar_FehlerMitProtokollStattStillemEnde()
    {
        var process = new FakeProcess();
        var launcher = new FakeLauncher(process);
        var run = new SystemImageRunner(launcher, Path.Combine(_dir, "laeufe")).Start("d.exe", Target, 1)!;
        File.WriteAllText(HelperProtocol.ErrorLogFile(launcher.RunFolder), "2026-12-14 10:00:00 status.json (Checking), 20x: Zugriff verweigert\r\n");

        process.Exit(ElevatedHelperScript.ExitStatusWriteFailed);
        var p = run.GetProgress();

        Assert.True(p.IsFinished);
        Assert.Equal(HelperState.Failed, p.State);
        Assert.Contains("Zugriff verweigert", p.Message);
        Assert.Contains(HelperProtocol.ErrorLogFile(launcher.RunFolder), p.Message);
    }

    [Fact]
    public void StatusNichtImmerMeldbar_FertigesAbbildBleibtFertig_MitHinweis()
    {
        var process = new FakeProcess();
        var launcher = new FakeLauncher(process);
        var run = new SystemImageRunner(launcher, Path.Combine(_dir, "laeufe")).Start("d.exe", Target, 1)!;
        HelperProtocol.WriteStatus(launcher.RunFolder, new HelperStatus(HelperState.Exited, null, 0));

        process.Exit(ElevatedHelperScript.ExitStatusWriteFailed);
        var p = run.GetProgress();

        Assert.Equal(HelperState.Exited, p.State);
        Assert.Contains("nicht zuverlässig melden", p.Message);
    }

    [Fact]
    public void Prozent_UnbekannteGroesse_Null() =>
        Assert.Null(new SystemImageProgress(HelperState.Running, 5, 0, false, null, null).Percent);
}
