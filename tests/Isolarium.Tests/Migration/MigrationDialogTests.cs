using System.Buffers.Binary;
using System.IO;
using Isolarium.App.Features.HyperV.ViewModels;
using Isolarium.App.Features.Migration.ViewModels;
using Isolarium.Core.Checks;
using Isolarium.Core.Models;
using Isolarium.Migration;
using Isolarium.SystemImage;
using Isolarium.Tests.Fakes;
using Isolarium.Tests.SystemImage;
using Isolarium.Tests.ViewModels;

namespace Isolarium.Tests.Migration;

internal sealed class FakeForeignVmProbe : IForeignVmProbe
{
    public Func<ForeignVmEnvironment> Environment { get; set; } = () => new ForeignVmEnvironment
    {
        QemuImgPath = @"C:\Programme\qemu\qemu-img.exe",
        FreeBytes = 500L << 30,
        TargetFolderExists = true,
        TargetWritable = true,
    };

    private int _calls;
    public int Calls => Volatile.Read(ref _calls);

    /// <summary>Optional: Aufrufnummer (ab 1) → worauf dieser Aufruf wartet, bevor er antwortet (überlappende Prüfungen).</summary>
    public Func<int, Task>? Gate { get; set; }

    public async Task<ForeignVmEnvironment> ProbeAsync(ForeignVmInfo info, ForeignVmRequest request, CancellationToken cancellationToken = default)
    {
        var call = Interlocked.Increment(ref _calls);
        if (Gate is { } gate)
            await gate(call);
        return Environment();
    }
}

/// <summary>Dialog „Von VirtualBox/VMware übernehmen“ mit winzigen Testdateien unter %TEMP% (wird gelöscht).</summary>
public sealed class AdoptForeignVmViewModelTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "TEST-Uebernahme-Dialog-" + Guid.NewGuid().ToString("N"));
    private readonly FakeToolRunner _tools = new();
    private readonly FakeForeignVmProbe _probe = new();
    private readonly FakeHyperVService _hyperV = new();
    private readonly FakeDialogService _dialogs = new();
    private readonly FakeShell _shell = new();
    private readonly SystemImageRegistry _registry;

    public AdoptForeignVmViewModelTests()
    {
        Directory.CreateDirectory(_folder);
        _registry = new SystemImageRegistry(Path.Combine(_folder, "abbilder.json"));
        // qemu-img-Attrappe: legt die Zieldatei an und meldet Fortschritt.
        _tools.Handler = (_, args, onLine, _) =>
        {
            File.WriteAllBytes(args[^1], [1]);
            onLine?.Invoke("    (100.00/100%)");
            return Task.FromResult(new ToolResult(0, "", ""));
        };
    }

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    private string Target => Path.Combine(_folder, "Ziel");

    private AdoptForeignVmViewModel Create(string source, IQemuImgLocator? locator = null)
    {
        locator ??= new FakeQemuLocator();
        var host = new HostInfo { ComputerName = "PC", VirtualMachinePath = @"C:\Hyper-V", VirtualHardDiskPath = Target, LogicalProcessorCount = 8 };
        return new AdoptForeignVmViewModel(
            new ForeignVmAnalyzer(_tools, Path.Combine(_folder, "temp")), _probe,
            new DiskConversionRunner(_tools, locator, _hyperV) { DeleteRetryTime = TimeSpan.FromSeconds(1) },
            locator, new FakeFilePicker(), _dialogs, _shell, _registry, host, source)
        {
            CheckDelay = TimeSpan.FromMilliseconds(1),
        };
    }

    private string WriteVbox(string? firmware = "EFI")
    {
        var header = new byte[1024];
        BinaryPrimitives.WriteUInt32LittleEndian(header.AsSpan(64), 0xBEDA107F);
        BinaryPrimitives.WriteUInt32LittleEndian(header.AsSpan(76), 1);
        BinaryPrimitives.WriteUInt64LittleEndian(header.AsSpan(368), 64UL << 20);
        File.WriteAllBytes(Path.Combine(_folder, "TEST-VM.vdi"), header);
        var firmwareElement = firmware is null ? "" : $"<Firmware type=\"{firmware}\"/>";
        var vbox = Path.Combine(_folder, "TEST-VM.vbox");
        File.WriteAllText(vbox, $"""
            <VirtualBox><Machine name="TEST-VM" OSType="Ubuntu_64">
              <MediaRegistry><HardDisks><HardDisk uuid="{"{"}e0000000-0000-0000-0000-000000000001{"}"}" location="TEST-VM.vdi" format="VDI"/></HardDisks></MediaRegistry>
              <Hardware><CPU count="2"/><Memory RAMSize="1536"/>{firmwareElement}</Hardware>
              <StorageControllers><StorageController name="SATA">
                <AttachedDevice type="HardDisk" port="0" device="0"><Image uuid="{"{"}e0000000-0000-0000-0000-000000000001{"}"}"/></AttachedDevice>
              </StorageController></StorageControllers>
            </Machine></VirtualBox>
            """);
        return vbox;
    }

    [Fact]
    public async Task Laden_Umwandeln_LiefertVorgabenUndTraegtInAbbildListeEin()
    {
        var vbox = WriteVbox();
        var sourceBytes = File.ReadAllBytes(Path.Combine(_folder, "TEST-VM.vdi"));
        using var vm = Create(vbox);
        bool? closed = null;
        vm.CloseRequested += (_, r) => closed = r;

        await vm.LoadAsync();
        Assert.True(vm.IsPreparing);
        Assert.Equal("TEST-VM", vm.VmName);
        Assert.Equal(2, vm.Generation);
        Assert.False(vm.Report!.HasErrors);
        Assert.Contains(vm.SourceLines, l => l.Contains("VirtualBox"));
        Assert.True(vm.StartCommand.CanExecute(null));

        await vm.StartCommand.ExecuteAsync(null);

        Assert.True(closed);
        var preset = vm.ResultPreset!;
        var target = Path.Combine(Target, "TEST-VM.vhdx");
        Assert.Equal([target], preset.DiskPaths);
        Assert.Equal(1536, preset.MemoryMB);
        Assert.Equal(2, preset.ProcessorCount);
        Assert.Equal(2, preset.Generation);
        Assert.Equal(GuestOsFamily.Linux, preset.GuestOs);
        Assert.Equal("TEST-VM.vbox", preset.Source);
        Assert.True(_registry.Contains(target));
        Assert.Equal(sourceBytes, File.ReadAllBytes(Path.Combine(_folder, "TEST-VM.vdi"))); // Quelle unverändert
    }

    [Fact]
    public async Task FirmwareUnbekannt_GenerationMussGewaehltWerden()
    {
        // Nur die Platte, keine Konfiguration daneben: Firmware unbekannt.
        WriteVbox();
        File.Delete(Path.Combine(_folder, "TEST-VM.vbox"));
        using var vm = Create(Path.Combine(_folder, "TEST-VM.vdi"));
        await vm.LoadAsync();

        Assert.Null(vm.Generation);
        Assert.False(vm.StartCommand.CanExecute(null));
        Assert.Contains("unbekannt", vm.GenerationHint);
        Assert.Contains(vm.Report!.Checks, c => c.Title == "Generation" && c.Status == CheckStatus.Warning);

        // Die Auswahl plant eine verzögerte Prüfung – auf genau diese warten statt zusätzlich selbst zu prüfen (zwei
        // gleichzeitige Prüfungen ließen IsChecking beim Assert sonst gelegentlich noch gesetzt).
        var calls = _probe.Calls;
        vm.IsGeneration1 = true;
        await WaitUntil(() => _probe.Calls > calls && !vm.IsChecking);
        Assert.Equal(1, vm.Generation);
        // Die Prüfung hat die Wahl gesehen (der Hinweis auf die unbekannte Firmware bleibt als Warnung)
        Assert.Contains(vm.Report!.Checks, c => c.Title == "Generation" && c.Details.Contains("Generation 1"));
        Assert.True(vm.StartCommand.CanExecute(null));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task UeberlappendePruefungen_NeuesteGibtStartFrei(bool newestFinishesFirst)
    {
        using var vm = Create(WriteVbox());
        await vm.LoadAsync();
        Assert.True(vm.StartCommand.CanExecute(null));

        var olderGate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var newerGate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var first = _probe.Calls + 1;
        _probe.Gate = call => call == first ? olderGate.Task : call == first + 1 ? newerGate.Task : Task.CompletedTask;

        var older = vm.RefreshChecksAsync();
        var newer = vm.RefreshChecksAsync();
        Assert.True(vm.IsChecking);
        Assert.False(vm.StartCommand.CanExecute(null));

        if (newestFinishesFirst)
        {
            newerGate.SetResult();
            await newer;
            Assert.False(vm.IsChecking);
            olderGate.SetResult();
            await older;   // die ältere ändert danach nichts mehr
        }
        else
        {
            olderGate.SetResult();
            await older;
            Assert.True(vm.IsChecking);   // die neueste läuft noch
            Assert.False(vm.StartCommand.CanExecute(null));
            newerGate.SetResult();
            await newer;
        }

        Assert.False(vm.IsChecking);
        Assert.True(vm.StartCommand.CanExecute(null));
    }

    [Fact]
    public async Task PruefungMitAusnahme_GibtStartWiederFrei()
    {
        using var vm = Create(WriteVbox());
        await vm.LoadAsync();
        _probe.Gate = _ => Task.FromException(new InvalidOperationException("TEST: Ermittlung fehlgeschlagen"));

        await Assert.ThrowsAsync<InvalidOperationException>(vm.RefreshChecksAsync);

        _probe.Gate = null;
        Assert.False(vm.IsChecking);
        Assert.True(vm.StartCommand.CanExecute(null));
    }

    [Fact]
    public async Task EingabeUndSofortigePruefung_StartBleibtNieGesperrt()
    {
        // Das Muster des einst wackligen Tests, gehäuft: Eine Eingabe plant eine verzögerte Prüfung (1 ms), gleich danach
        // wird ausdrücklich geprüft. Die ausdrückliche Prüfung ersetzt die wartende; läuft diese schon, ist die
        // ausdrückliche die neueste. Danach darf IsChecking nie hängen bleiben.
        using var vm = Create(WriteVbox());
        await vm.LoadAsync();
        for (var i = 0; i < 50; i++)
        {
            vm.VmName = "TEST-VM-" + i;
            await vm.RefreshChecksAsync();
            await WaitUntil(() => !vm.IsChecking);
            Assert.True(vm.StartCommand.CanExecute(null), $"Durchgang {i}");
        }
    }

    [Fact]
    public async Task Abbruch_LoeschtZieldatei_DialogBleibtOffen()
    {
        _tools.Handler = async (_, args, onLine, ct) =>
        {
            File.WriteAllBytes(args[^1], [1, 2, 3]);
            onLine?.Invoke("    (10.00/100%)");
            await Task.Delay(Timeout.Infinite, ct);
            return new ToolResult(0, "", "");
        };
        using var vm = Create(WriteVbox());
        bool? closed = null;
        vm.CloseRequested += (_, r) => closed = r;
        await vm.LoadAsync();

        var run = vm.StartCommand.ExecuteAsync(null);
        await WaitUntil(() => File.Exists(Path.Combine(Target, "TEST-VM.vhdx")));
        Assert.True(vm.IsConverting);
        Assert.False(vm.CloseCommand.CanExecute(null));
        Assert.False(vm.CanClose()); // fragt nach und bricht ab
        await run;

        Assert.Null(closed);
        Assert.True(vm.IsPreparing);
        Assert.Contains("abgebrochen", vm.ErrorMessage);
        Assert.False(File.Exists(Path.Combine(Target, "TEST-VM.vhdx")));
        Assert.Null(vm.ResultPreset);
        Assert.Empty(_registry.List());
    }

    [Fact]
    public async Task Abbruch_GesperrteZieldatei_WirdGenanntStattAlsGeloeschtGemeldet()
    {
        FileStream? locked = null;
        _tools.Handler = async (_, args, onLine, ct) =>
        {
            File.WriteAllBytes(args[^1], [1, 2, 3]);
            // Ein anderes Programm hält die Datei offen – Löschen scheitert auch nach den Wiederholungen.
            locked = new FileStream(args[^1], FileMode.Open, FileAccess.Read, FileShare.Read);
            onLine?.Invoke("    (10.00/100%)");
            await Task.Delay(Timeout.Infinite, ct);
            return new ToolResult(0, "", "");
        };
        try
        {
            using var vm = Create(WriteVbox());
            await vm.LoadAsync();

            var run = vm.StartCommand.ExecuteAsync(null);
            await WaitUntil(() => File.Exists(Path.Combine(Target, "TEST-VM.vhdx")));
            Assert.False(vm.CanClose()); // fragt nach und bricht ab
            await run;

            var target = Path.Combine(Target, "TEST-VM.vhdx");
            Assert.True(File.Exists(target));
            Assert.Contains("abgebrochen", vm.ErrorMessage);
            Assert.DoesNotContain("wurden gelöscht", vm.ErrorMessage);
            Assert.Contains(target, vm.ErrorMessage);
            Assert.Contains(target, vm.ErrorDetails);
        }
        finally
        {
            locked?.Dispose();
        }
    }

    [Fact]
    public async Task QemuFehlt_KnopfInstalliertPerWinget()
    {
        _probe.Environment = () => new ForeignVmEnvironment { FreeBytes = 500L << 30, TargetFolderExists = true, TargetWritable = true };
        using var vm = Create(WriteVbox(), new FakeQemuLocator(path: null));
        await vm.LoadAsync();

        Assert.True(vm.IsQemuMissing);
        Assert.True(vm.Report!.HasErrors);
        Assert.False(vm.StartCommand.CanExecute(null));

        vm.InstallQemuCommand.Execute(null);
        Assert.Equal([QemuImgLocator.WingetPackageId], _shell.WingetPackages);
        Assert.Equal("QEMU installieren", _dialogs.Confirmations.Single());
    }

    [Fact]
    public async Task UnlesbareQuelle_ZeigtFehler()
    {
        var file = Path.Combine(_folder, "kaputt.vbox");
        File.WriteAllText(file, "kein xml");
        using var vm = Create(file);

        await vm.LoadAsync();

        Assert.True(vm.IsFailed);
        Assert.NotNull(vm.ErrorMessage);
        Assert.False(vm.StartCommand.CanExecute(null));
    }

    [Theory]
    [InlineData("TEST-VM", null)]
    [InlineData("", "Bitte einen Namen eingeben.")]
    [InlineData("a:b", "Der Name bestimmt")]
    public void Name_Pruefung(string name, string? error)
    {
        var result = AdoptForeignVmViewModel.ValidateName(name);
        if (error is null) Assert.Null(result);
        else Assert.StartsWith(error, result);
    }

    private static async Task WaitUntil(Func<bool> condition)
    {
        for (var i = 0; i < 200 && !condition(); i++)
            await Task.Delay(10);
        Assert.True(condition());
    }
}

/// <summary>Dialog „Hyper-V-Export importieren“ mit einem nachgebauten Exportordner unter %TEMP%.</summary>
public sealed class ImportVmViewModelTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "TEST-Import-" + Guid.NewGuid().ToString("N"));
    private readonly FakeHyperVService _hyperV = new();
    private readonly HostInfo _host;

    public ImportVmViewModelTests()
    {
        Directory.CreateDirectory(Path.Combine(_folder, "TEST-Export", "Virtual Machines"));
        Directory.CreateDirectory(Path.Combine(_folder, "TEST-Export", "Virtual Hard Disks"));
        File.WriteAllBytes(Path.Combine(_folder, "TEST-Export", "Virtual Machines", "1234.vmcx"), [1]);
        File.WriteAllBytes(Path.Combine(_folder, "TEST-Export", "Virtual Hard Disks", "TEST-Export.vhdx"), new byte[4096]);
        _host = new HostInfo { ComputerName = "PC", VirtualMachinePath = Path.Combine(_folder, "VMs"), VirtualHardDiskPath = Path.Combine(_folder, "Platten") };
    }

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    private ImportVmViewModel Create(string? folder = null, IReadOnlyList<string>? existing = null, long? free = 500L << 30) =>
        new(_hyperV, _host, _hyperV.Switches, existing ?? [], folder ?? Path.Combine(_folder, "TEST-Export"), _ => free);

    [Fact]
    public void Locator_FindetExportImOrdnerUndEineEbeneTiefer()
    {
        Assert.Single(HyperVExportLocator.Find(Path.Combine(_folder, "TEST-Export")));
        Assert.Single(HyperVExportLocator.Find(Path.Combine(_folder, "TEST-Export", "Virtual Machines")));
        var entry = Assert.Single(HyperVExportLocator.Find(_folder));
        Assert.Equal("TEST-Export", entry.DisplayName);
        Assert.Equal(4096, HyperVExportLocator.DiskBytes(entry.ExportFolder));
    }

    [Fact]
    public async Task Kopieren_NameVergeben_FreierNameUndZielordner()
    {
        var vm = Create(existing: ["TEST-Export"]);
        await vm.CompareAsync();

        Assert.True(vm.HasNameConflict);
        Assert.Equal("TEST-Export (2)", vm.VmName);
        Assert.DoesNotContain(vm.Checks, c => c.Status == CheckStatus.Error);
        Assert.True(vm.ImportCommand.CanExecute(null));

        await vm.ImportCommand.ExecuteAsync(null);

        var request = _hyperV.ImportRequests[^1];
        Assert.Equal(ImportMode.CopyWithNewId, request.Mode);
        Assert.Equal("TEST-Export (2)", request.NewName);
        Assert.Equal(Path.Combine(_folder, "VMs", "TEST-Export (2)"), request.VirtualMachinePath);
        Assert.Equal(Path.Combine(_folder, "Platten", "TEST-Export (2)"), request.VhdDestinationPath);
        Assert.Equal("TEST-Export (2)", vm.ImportedVm!.Name);
    }

    [Fact]
    public async Task NameVonHandAufVorhandenen_Fehler()
    {
        var vm = Create(existing: ["Server"]);
        await vm.CompareAsync();
        vm.VmName = "server";

        Assert.Contains(vm.Checks, c => c.Title == "Name" && c.Status == CheckStatus.Error);
        Assert.False(vm.ImportCommand.CanExecute(null));
    }

    [Fact]
    public async Task SwitchFehlt_KeinNetzwerkVorgewaehlt_AndererSwitchWaehlbar()
    {
        _hyperV.Preview = _hyperV.Preview with { Adapters = [new ImportAdapter(0, "Netzwerkkarte", "Externes-LAN", SwitchMissing: true)] };
        var vm = Create();
        await vm.CompareAsync();

        var adapter = Assert.Single(vm.Adapters);
        Assert.IsType<AdapterChoice.Remove>(adapter.Selected.Choice);
        Assert.Contains(vm.Checks, c => c.Title == "Netzwerk" && c.Status == CheckStatus.Info);

        adapter.Selected = adapter.Options.Single(o => o.Choice is AdapterChoice.Connect { SwitchName: "Default Switch" });
        await vm.ImportCommand.ExecuteAsync(null);

        Assert.Equal([new AdapterChoice.Connect("Default Switch")], _hyperV.ImportRequests[^1].Adapters);
    }

    [Fact]
    public async Task AndereProblemeVonCompareVm_SperrenImport()
    {
        _hyperV.Preview = _hyperV.Preview with { Issues = [new ImportIssue(14420, "Prozessor nicht kompatibel.", null)] };
        var vm = Create();
        await vm.CompareAsync();

        Assert.Contains(vm.Checks, c => c.Title == "Hyper-V meldet" && c.Status == CheckStatus.Error);
        Assert.False(vm.ImportCommand.CanExecute(null));
    }

    [Fact]
    public async Task Registrieren_OhneZielordner_MitWarnung()
    {
        var vm = Create();
        await vm.CompareAsync();
        vm.IsRegister = true;
        await vm.CompareAsync();

        Assert.Contains(vm.Checks, c => c.Title == "Speicherort" && c.Status == CheckStatus.Warning);
        await vm.ImportCommand.ExecuteAsync(null);
        var request = _hyperV.ImportRequests[^1];
        Assert.Equal(ImportMode.RegisterInPlace, request.Mode);
        Assert.Null(request.VirtualMachinePath);
        Assert.Null(request.VhdDestinationPath);
    }

    [Fact]
    public async Task ZuWenigPlatz_Fehler()
    {
        var vm = Create(free: 1L << 30);
        await vm.CompareAsync();

        Assert.Contains(vm.Checks, c => c.Title == "Speicherplatz" && c.Status == CheckStatus.Error);
        Assert.False(vm.ImportCommand.CanExecute(null));
    }

    [Fact]
    public async Task KeinExport_Fehler()
    {
        var empty = Path.Combine(_folder, "leer");
        Directory.CreateDirectory(empty);
        var vm = Create(folder: empty);
        await vm.CompareAsync();

        Assert.False(vm.HasEntries);
        Assert.Contains(vm.Checks, c => c.Status == CheckStatus.Error);
        Assert.False(vm.ImportCommand.CanExecute(null));
    }

    [Fact]
    public async Task ImportFehlgeschlagen_FehlermeldungDialogBleibtOffen()
    {
        var vm = Create();
        bool? closed = null;
        vm.CloseRequested += (_, r) => closed = r;
        await vm.CompareAsync();
        _hyperV.NextError = new Isolarium.Core.HyperVException("Import fehlgeschlagen.");

        await vm.ImportCommand.ExecuteAsync(null);

        Assert.Null(closed);
        Assert.Equal("Import fehlgeschlagen.", vm.ErrorMessage);
        Assert.False(vm.IsImporting);
    }
}

/// <summary>Menü „+ Neu ▾ → Virtuelle Maschine“ in der Übersicht.</summary>
public sealed class MigrationOverviewTests : IDisposable
{
    private readonly OverviewTestContext _ctx = new();

    public void Dispose() => _ctx.Dispose();

    [Fact]
    public async Task Import_WaehltImportierteVmAus()
    {
        _ctx.HyperV.AddVm("Vorhanden");
        await _ctx.RefreshAsync();
        _ctx.Migration.Import = () => _ctx.HyperV.AddVm("TEST-Import");

        await _ctx.Vm.ImportVmCommand.ExecuteAsync(null);

        Assert.Equal(["Vorhanden"], _ctx.Migration.ImportExistingNames);
        Assert.Equal("TEST-Import", _ctx.Vm.SelectedVm?.Name);
    }

    [Fact]
    public async Task Uebernahme_OeffnetNeueVmMitVorgaben()
    {
        var preset = new ForeignVmPreset("TEST-VM", 1024, 1, 2, [@"C:\Hyper-V\TEST-VM.vhdx"], GuestOsFamily.Linux, "TEST-VM.vbox");
        _ctx.Migration.Adopt = () => preset;
        _ctx.HyperVDialogs.NewVmName = "TEST-VM";

        await _ctx.Vm.AdoptForeignVmCommand.ExecuteAsync(null);

        Assert.Same(preset, _ctx.HyperVDialogs.ShownForeignPreset);
        Assert.Equal("TEST-VM", _ctx.Vm.SelectedVm?.Name);
    }

    [Fact]
    public async Task Uebernahme_Abgebrochen_KeinNeueVmDialog()
    {
        await _ctx.Vm.AdoptForeignVmCommand.ExecuteAsync(null);
        Assert.Null(_ctx.HyperVDialogs.ShownForeignPreset);
    }
}
