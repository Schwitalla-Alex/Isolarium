using System.IO;
using Isolarium.App.Features.SystemImage.Services;
using Isolarium.App.Features.SystemImage.ViewModels;
using Isolarium.SystemImage;
using Isolarium.Tests.Fakes;

namespace Isolarium.Tests.SystemImage;

internal sealed class FakeShell : ISystemImageShell
{
    public List<string> Urls { get; } = [];
    public List<string> WingetPackages { get; } = [];
    public string? Clipboard { get; private set; }
    public void OpenUrl(string url) => Urls.Add(url);
    public void StartWingetInstall(string packageId) => WingetPackages.Add(packageId);
    public void CopyToClipboard(string text) => Clipboard = text;
}

/// <summary>Attrappe des Abbild-Vorgangs: Es wird nie ein Hilfsprozess oder Disk2vhd gestartet.</summary>
internal sealed class FakeRunner : ISystemImageRunner
{
    public bool UacDeclined { get; set; }
    public FakeRun? Run { get; private set; }
    public (string Disk2Vhd, string Target, long Expected)? Started { get; private set; }

    public ISystemImageRun? Start(string disk2VhdPath, string targetPath, long expectedBytes)
    {
        Started = (disk2VhdPath, targetPath, expectedBytes);
        return UacDeclined ? null : Run = new FakeRun(targetPath, expectedBytes);
    }
}

internal sealed class FakeRun(string target, long expected) : ISystemImageRun
{
    public string TargetPath => target;
    public SystemImageProgress Progress { get; set; } = new(null, 0, expected, false, null, null);
    public bool CancelRequested { get; private set; }
    public SystemImageProgress GetProgress() => Progress;
    public void Cancel() => CancelRequested = true;
}

public class SystemImageViewModelTests
{
    private readonly FakeSystemInfo _system = new();
    private readonly FakeLocator _locator = new();
    private readonly FakeSignatureVerifier _signatures = new();
    private readonly FakeRunner _runner = new();
    private readonly FakeFilePicker _picker = new();
    private readonly FakeDialogService _dialogs = new();
    private readonly FakeShell _shell = new();

    private SystemImageViewModel Create() =>
        new(new SystemImageChecker(_system, _locator, _signatures), _locator, _runner, _picker, _dialogs, _shell, new DateTime(2026, 12, 8))
        {
            CheckDelay = TimeSpan.FromHours(1), // Prüfungen in den Tests nur ausdrücklich
            ProgressInterval = TimeSpan.FromHours(1),
        };

    private async Task<SystemImageViewModel> CreateReady()
    {
        var vm = Create();
        vm.TargetFolder = @"E:\Abbilder";
        await vm.RefreshChecksAsync();
        return vm;
    }

    [Fact]
    public async Task Vorgaben_UndVolumeListenAusDenEchtenVolumes()
    {
        var vm = Create();
        Assert.Equal("PC01-2026-12-08.vhdx", vm.FileName);

        await vm.RefreshChecksAsync();

        Assert.Equal(["C: Windows", "SYSTEM", "(ohne Bezeichnung)"], vm.VolumesToInclude.Select(v => v.DisplayName.Split(" – ")[0]));
        Assert.Equal(["SR_AED", "SR_IMAGE", "E: Extern", "G: Google Drive"], vm.VolumesToExclude.Select(v => v.DisplayName.Split(" – ")[0]));
        Assert.Contains("Use Vhdx", vm.Disk2VhdHint);
        Assert.Contains("Use Volume Shadow Copy", vm.Disk2VhdHint);
    }

    [Fact]
    public async Task OhneZiel_StartenGesperrt()
    {
        var vm = Create();
        await vm.RefreshChecksAsync();
        Assert.True(vm.HasCheckErrors);
        Assert.False(vm.StartCommand.CanExecute(null));
    }

    [Fact]
    public async Task AllesOk_StartenMoeglich_HinweisEnthaeltZielpfad()
    {
        var vm = await CreateReady();
        Assert.False(vm.HasCheckErrors);
        Assert.True(vm.StartCommand.CanExecute(null));
        Assert.Contains(@"E:\Abbilder\PC01-2026-12-08.vhdx", vm.Disk2VhdHint);

        vm.CopyTargetPathCommand.Execute(null);
        Assert.Equal(@"E:\Abbilder\PC01-2026-12-08.vhdx", _shell.Clipboard);
    }

    [Fact]
    public async Task UeberlappendePruefungen_AeltereUeberschreibtNeuereNicht()
    {
        // Ältere Prüfung (halb eingegebener, nicht vorhandener Ordner) endet erst nach der neueren (richtiger Ordner):
        // Ihr Ergebnis darf das neuere nicht überschreiben und den Start nicht sperren.
        using var olderGate = new ManualResetEventSlim(false);
        _system.TargetGates[@"E:\Ab"] = olderGate;
        var vm = Create();

        vm.TargetFolder = @"E:\Ab";
        var older = vm.RefreshChecksAsync();
        vm.TargetFolder = @"E:\Abbilder";
        await vm.RefreshChecksAsync();
        // Die ältere läuft noch; maßgeblich ist aber die neuere – sie ist fertig und gibt den Start frei.
        Assert.False(older.IsCompleted);
        Assert.False(vm.IsChecking);
        Assert.False(vm.HasCheckErrors);
        Assert.True(vm.StartCommand.CanExecute(null));

        olderGate.Set();
        await older;

        Assert.False(vm.IsChecking);
        Assert.False(vm.HasCheckErrors);
        Assert.True(vm.StartCommand.CanExecute(null));
    }

    [Fact]
    public async Task BitLockerAn_StartenGesperrt()
    {
        _system.BitLocker["C:"] = BitLockerState.On;
        var vm = await CreateReady();
        Assert.True(vm.HasCheckErrors);
        Assert.False(vm.StartCommand.CanExecute(null));
    }

    [Fact]
    public async Task Disk2vhdFehlt_InstallierenUeberWinget_NurNachBestaetigung()
    {
        _locator.Path = null;
        var vm = await CreateReady();
        Assert.True(vm.IsDisk2VhdMissing);

        _dialogs.ConfirmAnswer = false;
        vm.InstallDisk2VhdCommand.Execute(null);
        Assert.Empty(_shell.WingetPackages);

        _dialogs.ConfirmAnswer = true;
        vm.InstallDisk2VhdCommand.Execute(null);
        Assert.Equal(["Microsoft.Sysinternals.Suite"], _shell.WingetPackages);

        vm.OpenDownloadPageCommand.Execute(null);
        Assert.Equal([Disk2VhdLocator.DownloadPage], _shell.Urls);
    }

    [Fact]
    public async Task Disk2vhdPfadWaehlen_WirdGemerkt_UndNeuGeprueft()
    {
        _locator.Path = null;
        var vm = await CreateReady();
        _picker.File = @"D:\Tools\disk2vhd64.exe";

        await vm.ChooseDisk2VhdCommand.ExecuteAsync(null);

        Assert.Equal(@"D:\Tools\disk2vhd64.exe", _locator.CustomPath);
        Assert.False(vm.IsDisk2VhdMissing);
        Assert.Contains(@"D:\Tools\disk2vhd64.exe", _signatures.Verified);
    }

    [Fact]
    public async Task Start_OhneBestaetigung_NichtsGestartet()
    {
        var vm = await CreateReady();
        _dialogs.ConfirmAnswer = false;

        await vm.StartCommand.ExecuteAsync(null);

        Assert.Equal([SystemImageViewModel.ConfirmTitle], _dialogs.Confirmations);
        Assert.Null(_runner.Started);
        Assert.True(vm.IsPreparing);
    }

    [Fact]
    public void Bestaetigung_EnthaeltAlleHinweise()
    {
        Assert.Contains("unverschlüsselt", SystemImageViewModel.ConfirmMessage);
        Assert.Contains("mit dem Arbeitgeber abzustimmen", SystemImageViewModel.ConfirmMessage);
        Assert.Contains("denselben Computernamen", SystemImageViewModel.ConfirmMessage);
        Assert.Contains("nicht ins selbe Netzwerk", SystemImageViewModel.ConfirmMessage);
    }

    [Fact]
    public async Task UacAbgelehnt_Hinweis_BleibtImVorbereiten()
    {
        var vm = await CreateReady();
        _runner.UacDeclined = true;

        await vm.StartCommand.ExecuteAsync(null);

        Assert.True(vm.IsPreparing);
        Assert.Contains("UAC-Abfrage wurde nicht bestätigt", vm.ErrorMessage);
    }

    [Fact]
    public async Task Erfolg_TraegtAbbildInListeEin_AbbruchNicht()
    {
        var folder = Path.Combine(Path.GetTempPath(), "Isolarium-Test-" + Guid.NewGuid().ToString("N"));
        try
        {
            var registry = new SystemImageRegistry(Path.Combine(folder, "systemabbilder.json"));

            var vm = new SystemImageViewModel(new SystemImageChecker(_system, _locator, _signatures), _locator, _runner, _picker,
                _dialogs, _shell, new DateTime(2026, 12, 8), registry) { CheckDelay = TimeSpan.FromHours(1), ProgressInterval = TimeSpan.FromHours(1) };
            vm.TargetFolder = @"E:\Abbilder";
            await vm.RefreshChecksAsync();
            await vm.StartCommand.ExecuteAsync(null);
            _runner.Run!.Progress = new(HelperState.Cancelled, 0, 1, true, "Abgebrochen.", null);
            vm.UpdateProgress();
            Assert.Empty(registry.List());

            var vm2 = new SystemImageViewModel(new SystemImageChecker(_system, _locator, _signatures), _locator, _runner, _picker,
                _dialogs, _shell, new DateTime(2026, 12, 8), registry) { CheckDelay = TimeSpan.FromHours(1), ProgressInterval = TimeSpan.FromHours(1) };
            vm2.TargetFolder = @"E:\Abbilder";
            await vm2.RefreshChecksAsync();
            await vm2.StartCommand.ExecuteAsync(null);
            _runner.Run!.Progress = new(HelperState.Exited, 10, 10, true, null, 0);
            vm2.UpdateProgress();
            Assert.Equal(@"E:\Abbilder\PC01-2026-12-08.vhdx", Assert.Single(registry.List()).Path);
        }
        finally
        {
            if (Directory.Exists(folder))
                Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task Lauf_Fortschritt_Fertig_DannVmAnlegen()
    {
        var vm = await CreateReady();
        bool closed = false;
        vm.CloseRequested += (_, _) => closed = true;

        await vm.StartCommand.ExecuteAsync(null);

        var started = _runner.Started!.Value;
        Assert.Equal(@"C:\Tools\disk2vhd64.exe", started.Disk2Vhd);
        Assert.Equal(@"E:\Abbilder\PC01-2026-12-08.vhdx", started.Target);
        Assert.Equal(635 * FakeSystemInfo.GB + FakeSystemInfo.GB / 8 + FakeSystemInfo.GB / 2, started.Expected);
        Assert.True(vm.IsRunning);
        Assert.False(vm.CanClose()); // Fenster bleibt offen, solange es läuft

        var run = _runner.Run!;
        run.Progress = new(HelperState.Running, 0, started.Expected, false, null, null);
        Assert.False(vm.UpdateProgress());
        Assert.Contains("„Create“", vm.StateText);
        Assert.True(vm.IsProgressIndeterminate);

        run.Progress = run.Progress with { WrittenBytes = started.Expected / 2 };
        vm.UpdateProgress();
        Assert.False(vm.IsProgressIndeterminate);
        Assert.Equal(50, vm.ProgressPercent, 0);
        Assert.Contains("geschrieben", vm.ProgressText);

        run.Progress = new(HelperState.Exited, started.Expected, started.Expected, true, null, 0);
        Assert.True(vm.UpdateProgress());
        Assert.True(vm.IsFinished);
        Assert.True(vm.IsSuccess);
        Assert.Contains("Completed", vm.ResultText);
        Assert.True(vm.CanClose());

        vm.CreateVmCommand.Execute(null);
        Assert.True(closed);
        Assert.Equal(@"E:\Abbilder\PC01-2026-12-08.vhdx", vm.VmFromImagePath);
    }

    [Fact]
    public async Task Abbrechen_NachRueckfrage_UeberAbbruchDatei()
    {
        var vm = await CreateReady();
        await vm.StartCommand.ExecuteAsync(null);
        var run = _runner.Run!;

        _dialogs.ConfirmAnswer = false;
        vm.CancelRunCommand.Execute(null);
        Assert.False(run.CancelRequested);

        _dialogs.ConfirmAnswer = true;
        vm.CancelRunCommand.Execute(null);
        Assert.True(run.CancelRequested);
        Assert.False(vm.CancelRunCommand.CanExecute(null));
        Assert.Equal("Wird abgebrochen …", vm.StateText);

        run.Progress = new(HelperState.Cancelled, 0, 1, true, "Abgebrochen. Die unvollständige Datei wurde gelöscht.", null);
        vm.UpdateProgress();
        Assert.True(vm.IsFinished);
        Assert.False(vm.IsSuccess);
        Assert.Contains("gelöscht", vm.ResultText);
        Assert.False(vm.CreateVmCommand.CanExecute(null));
    }

    [Fact]
    public async Task SignaturFehlerImHilfsprozess_WirdAngezeigt()
    {
        var vm = await CreateReady();
        await vm.StartCommand.ExecuteAsync(null);

        _runner.Run!.Progress = new(HelperState.Failed, 0, 1, true,
            "Disk2vhd wurde nicht gestartet, weil die Programmdatei nicht gültig von Microsoft signiert ist.", null);
        vm.UpdateProgress();

        Assert.True(vm.IsFinished);
        Assert.Contains("nicht gültig von Microsoft signiert", vm.ErrorMessage);
        Assert.False(vm.CreateVmCommand.CanExecute(null));
    }

    [Fact]
    public async Task Disk2vhdOhneDatei_AndereVhdxWaehlbar()
    {
        var vm = await CreateReady();
        await vm.StartCommand.ExecuteAsync(null);
        _runner.Run!.Progress = new(HelperState.Exited, 0, 1, true, null, 0);
        vm.UpdateProgress();

        Assert.False(vm.IsSuccess);
        Assert.Contains("keine Datei", vm.ResultText);
        Assert.False(vm.CreateVmCommand.CanExecute(null));

        _picker.File = @"E:\Abbilder\anders.vhdx";
        vm.ChooseOtherVhdxCommand.Execute(null);
        Assert.True(vm.CreateVmCommand.CanExecute(null));
    }
}
