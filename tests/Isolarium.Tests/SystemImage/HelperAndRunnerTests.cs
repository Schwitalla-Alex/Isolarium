using System.IO;
using Isolarium.SystemImage;

namespace Isolarium.Tests.SystemImage;

/// <summary>Attrappe eines Prozesses: endet, wenn <see cref="Exit"/> aufgerufen oder er beendet wird.</summary>
internal sealed class FakeProcess : IStartedProcess
{
    private readonly ManualResetEventSlim _exited = new();
    public bool Killed { get; private set; }
    public int ExitCode { get; private set; }
    public bool HasExited => _exited.IsSet;
    public Action? OnWait { get; set; }

    public void Exit(int code) { ExitCode = code; _exited.Set(); }
    public void Kill() { Killed = true; Exit(-1); }

    public bool WaitForExit(TimeSpan timeout)
    {
        OnWait?.Invoke();
        return _exited.Wait(TimeSpan.FromMilliseconds(Math.Min(timeout.TotalMilliseconds, 20)));
    }

    public void Dispose() { }
}

internal sealed class FakeStarter(FakeProcess process) : IProcessStarter
{
    public List<string> Started { get; } = [];
    public IStartedProcess Start(string fileName) { Started.Add(fileName); return process; }
}

public class Disk2VhdHelperTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "IsolariumTests-" + Guid.NewGuid().ToString("N"));
    private readonly string _run;
    private readonly string _exe;
    private readonly string _target;
    private readonly FakeSignatureVerifier _signatures = new();
    private readonly FakeProcess _process = new();
    private readonly FakeStarter _starter;

    public Disk2VhdHelperTests()
    {
        _run = Directory.CreateDirectory(Path.Combine(_dir, "lauf")).FullName;
        _exe = Path.Combine(_dir, "disk2vhd64.exe");
        File.WriteAllBytes(_exe, [1, 2, 3]);
        _target = Path.Combine(_dir, "abbild.vhdx");
        _starter = new FakeStarter(_process);
    }

    public void Dispose() => Directory.Delete(_dir, recursive: true);

    private Disk2VhdHelper Helper => new(_signatures, _starter) { PollInterval = TimeSpan.FromMilliseconds(10) };

    [Fact]
    public void UngueltigeSignatur_StartetNicht_UndMeldetVerstaendlich()
    {
        _signatures.Result = new(false, "Die Datei hat keine gültige Signatur (keine Signatur vorhanden).");

        var code = Helper.Run([_run, _exe, _target]);

        Assert.Equal(Disk2VhdHelper.ExitSignatureInvalid, code);
        Assert.Empty(_starter.Started);
        var status = HelperProtocol.ReadStatus(_run)!;
        Assert.Equal(HelperState.Failed, status.State);
        Assert.Contains("nicht gültig von Microsoft signiert", status.Message);
    }

    [Fact]
    public void DateiWaehrendDerPruefungGesperrt()
    {
        _signatures.Result = new(true, "ok");
        var verifier = new LockProbe(_exe);
        var helper = new Disk2VhdHelper(verifier, _starter) { PollInterval = TimeSpan.FromMilliseconds(10) };
        _process.Exit(0);

        helper.Run([_run, _exe, _target]);

        Assert.True(verifier.WriteWasBlocked);
    }

    [Fact]
    public void NormalerLauf_MeldetLaufendUndBeendetMitExitcode()
    {
        HelperState? whileRunning = null;
        _process.OnWait = () =>
        {
            whileRunning ??= HelperProtocol.ReadStatus(_run)?.State;
            _process.Exit(0);
        };

        var code = Helper.Run([_run, _exe, _target]);

        Assert.Equal(Disk2VhdHelper.ExitOk, code);
        Assert.Equal([_exe], _starter.Started);
        Assert.Equal(HelperState.Running, whileRunning);
        Assert.Equal(new HelperStatus(HelperState.Exited, null, 0), HelperProtocol.ReadStatus(_run));
    }

    [Fact]
    public void Abbruch_BeendetDisk2vhd_UndLoeschtUnvollstaendigeDatei()
    {
        var calls = 0;
        _process.OnWait = () =>
        {
            if (++calls == 2)
            {
                File.WriteAllText(_target, "halb fertig");
                File.WriteAllText(HelperProtocol.CancelFile(_run), "");
            }
        };

        var code = Helper.Run([_run, _exe, _target]);

        Assert.Equal(Disk2VhdHelper.ExitCancelled, code);
        Assert.True(_process.Killed);
        Assert.False(File.Exists(_target));
        var status = HelperProtocol.ReadStatus(_run)!;
        Assert.Equal(HelperState.Cancelled, status.State);
        Assert.Contains("gelöscht", status.Message);
    }

    [Fact]
    public void Abbruch_LaesstAlteDateiStehen()
    {
        File.WriteAllText(_target, "alt");
        File.SetCreationTime(_target, DateTime.Now.AddHours(-1));
        _process.OnWait = () => File.WriteAllText(HelperProtocol.CancelFile(_run), "");

        Helper.Run([_run, _exe, _target]);

        Assert.True(File.Exists(_target));
    }

    [Fact]
    public void FalscheArgumente()
    {
        Assert.Equal(Disk2VhdHelper.ExitInvalidArguments, Helper.Run([_run]));
        Assert.Equal(Disk2VhdHelper.ExitInvalidArguments, Helper.Run([Path.Combine(_dir, "fehlt"), _exe, _target]));
    }

    /// <summary>Prüft während der Signaturprüfung, ob jemand die Datei überschreiben könnte.</summary>
    private sealed class LockProbe(string path) : ISignatureVerifier
    {
        public bool WriteWasBlocked { get; private set; }

        public SignatureResult Verify(string p)
        {
            try
            {
                using var fs = new FileStream(path, FileMode.Open, FileAccess.Write, FileShare.ReadWrite);
            }
            catch (IOException)
            {
                WriteWasBlocked = true;
            }

            return new(true, "ok");
        }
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
    }

    private string Target => Path.Combine(_dir, "abbild.vhdx");

    [Fact]
    public void UacAbgelehnt_Null_UndKeinLaufordnerBleibt()
    {
        var runs = Path.Combine(_dir, "laeufe");
        var runner = new SystemImageRunner(new FakeLauncher(null), @"C:\App\Isolarium.exe", runs);

        Assert.Null(runner.Start(@"C:\Tools\disk2vhd64.exe", Target, 100));
        Assert.Empty(Directory.GetDirectories(runs));
    }

    [Fact]
    public void Start_UebergibtHelferArgumente_UndZeigtFortschritt()
    {
        var process = new FakeProcess();
        var launcher = new FakeLauncher(process);
        var runner = new SystemImageRunner(launcher, @"C:\App\Isolarium.exe", Path.Combine(_dir, "laeufe"));

        var run = runner.Start(@"C:\Tools\disk2vhd64.exe", Target, expectedBytes: 1000)!;

        Assert.Equal(@"C:\App\Isolarium.exe", launcher.FileName);
        Assert.Equal(HelperProtocol.Switch, launcher.Arguments![0]);
        var runFolder = launcher.Arguments[1];
        Assert.Equal([@"C:\Tools\disk2vhd64.exe", Target], launcher.Arguments.Skip(2));

        // Noch keine Meldung des Hilfsprozesses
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
    public void Abbrechen_LegtAbbruchDateiAn()
    {
        var launcher = new FakeLauncher(new FakeProcess());
        var run = new SystemImageRunner(launcher, "x.exe", Path.Combine(_dir, "laeufe")).Start("d.exe", Target, 1)!;

        run.Cancel();

        Assert.True(File.Exists(HelperProtocol.CancelFile(launcher.Arguments![1])));
    }

    [Fact]
    public void HilfsprozessAbgestuerzt_GiltAlsFehler()
    {
        var process = new FakeProcess();
        var launcher = new FakeLauncher(process);
        var run = new SystemImageRunner(launcher, "x.exe", Path.Combine(_dir, "laeufe")).Start("d.exe", Target, 1)!;
        HelperProtocol.WriteStatus(launcher.Arguments![1], new HelperStatus(HelperState.Running));

        process.Exit(-1073741819);
        var p = run.GetProgress();

        Assert.True(p.IsFinished);
        Assert.Equal(HelperState.Failed, p.State);
        Assert.Contains("unerwartet beendet", p.Message);
    }

    [Fact]
    public void Prozent_UnbekannteGroesse_Null() =>
        Assert.Null(new SystemImageProgress(HelperState.Running, 5, 0, false, null, null).Percent);
}
