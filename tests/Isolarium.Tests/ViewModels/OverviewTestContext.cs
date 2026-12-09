using System.IO;
using Isolarium.App.Features.HyperV.Services;
using Isolarium.App.Features.HyperV.ViewModels;
using Isolarium.App.Features.Migration.Services;
using Isolarium.Core;
using Isolarium.Core.Models;
using Isolarium.App.Features.Sandbox.ViewModels;
using Isolarium.App.Features.SystemImage.Services;
using Isolarium.Sandbox;
using Isolarium.SystemImage;
using Isolarium.Tests.Fakes;
using Isolarium.Tests.Sandbox;
using Isolarium.Tests.SystemImage;

namespace Isolarium.Tests.ViewModels;

/// <summary>Attrappe des Dialogs „Systemabbild erstellen“: liefert <see cref="Result"/> (VHDX für „VM anlegen“).</summary>
internal sealed class FakeSystemImageDialogService : ISystemImageDialogService
{
    public int Shown { get; private set; }
    public Action? OnShow { get; set; }
    public string? Result { get; set; }

    public string? ShowDialog()
    {
        Shown++;
        OnShow?.Invoke();
        return Result;
    }
}

/// <summary>Attrappe der Dialoge Import und Übernahme.</summary>
internal sealed class FakeMigrationDialogService : IMigrationDialogService
{
    public Func<VirtualMachineInfo?> Import { get; set; } = () => null;
    public Func<ForeignVmPreset?> Adopt { get; set; } = () => null;
    public IReadOnlyList<string>? ImportExistingNames { get; private set; }

    public VirtualMachineInfo? ImportVm(HostInfo host, IReadOnlyList<VirtualSwitchInfo> switches, IReadOnlyList<string> existingVmNames)
    {
        ImportExistingNames = existingVmNames;
        return Import();
    }

    public ForeignVmPreset? AdoptForeignVm(HostInfo host) => Adopt();
}

/// <summary>
/// Testumgebung der Übersicht: alle Dienste als Attrappen, Profile und Listen in einem eigenen
/// Ordner unter %TEMP% (wird danach gelöscht). Kein echtes Hyper-V, keine echte Sandbox, keine Abbilder.
/// </summary>
internal sealed class OverviewTestContext : IDisposable
{
    public string Folder { get; } = Path.Combine(Path.GetTempPath(), "Isolarium-Test-" + Guid.NewGuid().ToString("N"));

    public FakeHyperVService HyperV { get; } = new();
    public FakeDialogService Dialogs { get; } = new();
    public FakeHyperVDialogService HyperVDialogs { get; }
    public FakeConsoleLauncher Console { get; } = new();
    public FakeSandboxService Sandbox { get; } = new();
    public FakeDriveInfoProvider Drives { get; } = new() { Drives = [new('C', DriveKind.Fixed, "Windows", 900L << 30, true, false)] };
    public FakeDeviceInfoProvider Devices { get; } = new();
    public FakePathProbe Paths { get; } = new();
    public FakeSandboxDialogService SandboxDialogs { get; } = new();
    public FakeSystemImageFiles Files { get; } = new();
    public FakeFilePicker Picker { get; } = new();
    public FakeSystemImageDialogService SystemImageDialog { get; } = new();
    public FakeMigrationDialogService Migration { get; } = new();

    public SandboxProfileStore Profiles { get; }
    public SandboxRunRegistry Runs { get; }
    public SystemImageRegistry Images { get; }
    public SandboxStatusViewModel SandboxStatus { get; }
    public HyperVAreaViewModel Vm { get; }

    public OverviewTestContext(DisplayIdentity? identity = null)
    {
        HyperVDialogs = new FakeHyperVDialogService(HyperV);
        Profiles = new SandboxProfileStore(Path.Combine(Folder, "Sandbox"));
        Runs = new SandboxRunRegistry(Path.Combine(Folder, "Sandbox", "laufend.json"));
        Images = new SystemImageRegistry(Path.Combine(Folder, "systemabbilder.json"));
        Paths.Directories.Add(@"C:\");

        var probe = new SandboxEnvironmentProbe(Sandbox, Drives, Devices, new FakePolicyReader(), new FakeMemoryInfo(), Paths)
        {
            NetworkTimeout = TimeSpan.FromMilliseconds(300),
        };
        SandboxStatus = new SandboxStatusViewModel(Sandbox, Dialogs);
        var sandboxes = new SandboxEntryActions(Sandbox, Profiles, Runs, probe, SandboxDialogs, Dialogs);
        var images = new SystemImageEntryActions(Images, Files, Picker, Dialogs, HyperV);
        Vm = new HyperVAreaViewModel(HyperV, Dialogs, HyperVDialogs, Console, sandboxes, images, SystemImageDialog, SandboxStatus, Migration, identity)
        {
            AutoRefreshInterval = TimeSpan.FromHours(1),
        };
    }

    /// <summary>Aktualisiert die Liste und wartet, bis die Abbild-Prüfungen durch sind.</summary>
    public async Task RefreshAsync()
    {
        await SandboxStatus.RefreshAsync();
        await Vm.RefreshCommand.ExecuteAsync(null);
        await Task.Yield();
    }

    public T Select<T>(string name) where T : EntryItemViewModel
    {
        var entry = Vm.Entries.OfType<T>().Single(e => e.Name == name);
        Vm.SelectedEntry = entry;
        return entry;
    }

    public void Dispose()
    {
        Vm.Dispose();
        if (Directory.Exists(Folder))
            Directory.Delete(Folder, recursive: true);
    }
}
