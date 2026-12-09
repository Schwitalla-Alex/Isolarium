using Isolarium.App.Features.HyperV.ViewModels;
using Isolarium.Core;
using Isolarium.Core.Models;
using Isolarium.Core.Validation;
using Isolarium.Tests.Core;
using Isolarium.Tests.Fakes;

namespace Isolarium.Tests.ViewModels;

public class NewVmViewModelTests
{
    private readonly FakeHyperVService _hyperV = new();
    private readonly FakeFileSystem _fs = new();
    private readonly FakeFilePicker _picker = new();

    private NewVmViewModel Create(params string[] existing) =>
        new(_hyperV, new NewVmRequestValidator(_fs), _picker, _hyperV.Host, _hyperV.Switches, existing);

    /// <summary>Dialog mit gültigen Eingaben: ISO-Datei ausgewählt.</summary>
    private NewVmViewModel CreateValid()
    {
        _fs.Files.Add(@"D:\ISO\setup.iso");
        var vm = Create();
        vm.IsoPath = @"D:\ISO\setup.iso";
        return vm;
    }

    [Fact]
    public void Vorgaben_SindSinnvollUndGueltig()
    {
        var vm = Create();

        Assert.Equal("Neue virtuelle Maschine", vm.Name);
        Assert.Equal(@"D:\Hyper-V", vm.Path);
        Assert.True(vm.IsGeneration2);
        Assert.Equal("Default Switch", vm.SelectedSwitch.SwitchName);
        Assert.False(vm.Errors.Any); // keine roten Meldungen beim Öffnen
        Assert.True(vm.InstallFromIso); // Voreinstellung: von ISO installieren
        Assert.False(vm.EnableTpm);     // TPM entscheidet der Benutzer selbst

        // Ohne ISO-Datei ist die Eingabe noch unvollständig – nur dieser Punkt fehlt.
        vm.IsoPath = "x";
        vm.IsoPath = "";
        Assert.False(vm.Validate());
        Assert.NotNull(vm.Errors[nameof(NewVmRequest.IsoPath)]);
        Assert.Single(vm.Errors.Messages);
    }

    [Fact]
    public void KeinInstallationsmedium_IstGueltigUndOhneIso()
    {
        var vm = Create();
        vm.IsoPath = @"D:\irgendwas.iso";
        vm.IsNoInstallMedia = true;

        Assert.True(vm.Validate());
        var r = vm.BuildRequest(out _);
        Assert.False(r.InstallFromIso);
        Assert.Null(r.IsoPath);
    }

    [Fact]
    public void IsoDurchsuchen_WaehltIsoAus()
    {
        _fs.Files.Add(@"D:\ISO\win11.iso");
        _picker.File = @"D:\ISO\win11.iso";
        var vm = Create();
        vm.IsNoInstallMedia = true;

        vm.BrowseIsoCommand.Execute(null);

        Assert.True(vm.InstallFromIso);
        Assert.True(vm.Validate());
    }

    [Fact]
    public void Standardspeicherort_WirdErkanntUndAnHyperVUebergeben()
    {
        var vm = Create();

        Assert.True(vm.IsDefaultLocation);
        var r = vm.BuildRequest(out _);
        Assert.True(r.UseHostDefaultLocation);
        Assert.Equal(@"D:\Hyper-V\Disks\Neue virtuelle Maschine.vhdx", r.GetNewDiskPath());
        Assert.Contains("Standardspeicherort", vm.LocationHint);

        vm.Path = @"E:\Eigene VMs";
        Assert.False(vm.IsDefaultLocation);
        Assert.False(vm.BuildRequest(out _).UseHostDefaultLocation);

        vm.UseDefaultPathCommand.Execute(null);
        Assert.True(vm.IsDefaultLocation);
    }

    [Fact]
    public async Task Erstellen_FehlerDetailsWerdenAngezeigt()
    {
        var vm = CreateValid();
        _hyperV.NextError = new HyperVException("Kurz.") { TechnicalDetails = "Lang und technisch." };

        await vm.CreateCommand.ExecuteAsync(null);

        Assert.Equal("Kurz.", vm.ErrorMessage);
        Assert.Equal("Lang und technisch.", vm.ErrorDetails);
    }

    [Fact]
    public void Vorgabename_IstEindeutig()
    {
        var vm = Create("Neue virtuelle Maschine");
        Assert.Equal("Neue virtuelle Maschine (2)", vm.Name);
    }

    [Fact]
    public void Windows11Vorgaben()
    {
        var vm = Create();
        vm.IsGeneration1 = true;
        vm.MemoryStartupMB = "1024";
        vm.AutomaticCheckpoints = true;

        vm.ApplyWindows11PresetCommand.Execute(null);

        var request = vm.BuildRequest(out _);
        Assert.Equal(2, request.Generation);
        Assert.True(request.SecureBoot);
        Assert.True(request.EnableTpm);
        Assert.Equal(4096, request.MemoryStartupMB);
        Assert.Equal(2, request.ProcessorCount);
        Assert.True(request.NewDiskSizeGB >= 64);
        Assert.False(request.AutomaticCheckpoints); // auch bei Windows 11 aus
    }

    [Fact]
    public void AutomatischeCheckpoints_StandardmaessigAus_UndWerdenUebergeben()
    {
        var vm = Create();
        Assert.False(vm.AutomaticCheckpoints);
        Assert.False(vm.BuildRequest(out _).AutomaticCheckpoints);

        vm.AutomaticCheckpoints = true;
        Assert.True(vm.BuildRequest(out _).AutomaticCheckpoints);
    }

    [Fact]
    public void Fehlermeldung_ErscheintNachEingabe()
    {
        var vm = Create();
        vm.Name = "";

        Assert.NotNull(vm.Errors[nameof(NewVmRequest.Name)]);
    }

    [Fact]
    public void UnlesbareZahl_WirdGemeldet()
    {
        var vm = Create();
        vm.MemoryStartupMB = "viel";

        Assert.False(vm.Validate());
        Assert.Equal("Bitte eine ganze Zahl in MB eingeben.", vm.Errors[nameof(NewVmRequest.MemoryStartupMB)]);
    }

    [Fact]
    public async Task Erstellen_MitFehlern_RuftDienstNichtAuf()
    {
        var vm = CreateValid();
        vm.ProcessorCount = "99";

        await vm.CreateCommand.ExecuteAsync(null);

        Assert.Null(_hyperV.LastCreateRequest);
        Assert.True(vm.HasError);
        Assert.NotNull(vm.Errors[nameof(NewVmRequest.ProcessorCount)]);
    }

    [Fact]
    public async Task Erstellen_UebergibtAlleEingaben()
    {
        _fs.Files.Add(@"D:\ISO\win11.iso");
        var vm = Create();
        bool? closed = null;
        vm.CloseRequested += (_, created) => closed = created;

        vm.Name = "TEST-Win11";
        vm.DynamicMemory = true;
        vm.MemoryStartupMB = "4096";
        vm.MemoryMinimumMB = "2048";
        vm.MemoryMaximumMB = "8192";
        vm.ProcessorCount = "4";
        vm.NewDiskSizeGB = "80";
        vm.IsoPath = @"D:\ISO\win11.iso";
        vm.EnableTpm = true;
        vm.IsLinuxTemplate = true;

        await vm.CreateCommand.ExecuteAsync(null);

        var r = _hyperV.LastCreateRequest!;
        Assert.Equal("TEST-Win11", r.Name);
        Assert.True(r.DynamicMemory);
        Assert.Equal((4096, 2048, 8192), (r.MemoryStartupMB, r.MemoryMinimumMB, r.MemoryMaximumMB));
        Assert.Equal(4, r.ProcessorCount);
        Assert.Equal(DiskMode.New, r.DiskMode);
        Assert.Equal(80, r.NewDiskSizeGB);
        Assert.Equal("Default Switch", r.SwitchName);
        Assert.Equal(@"D:\ISO\win11.iso", r.IsoPath);
        Assert.True(r.EnableTpm);
        Assert.Equal(SecureBootTemplate.UefiCertificateAuthority, r.SecureBootTemplate);
        Assert.True(closed);
        Assert.Equal("TEST-Win11", vm.CreatedVm?.Name);
    }

    [Fact]
    public async Task Erstellen_Generation1_SchaltetTpmAb()
    {
        var vm = CreateValid();
        vm.EnableTpm = true;
        vm.IsGeneration1 = true;

        // TPM ist bei Gen. 1 nicht möglich; die Anfrage enthält es deshalb nicht.
        Assert.False(vm.BuildRequest(out _).EnableTpm);
        await vm.CreateCommand.ExecuteAsync(null);
        Assert.NotNull(_hyperV.LastCreateRequest);
    }

    [Fact]
    public async Task Erstellen_FehlerVonHyperV_BleibtImDialog()
    {
        var vm = CreateValid();
        bool? closed = null;
        vm.CloseRequested += (_, created) => closed = created;
        _hyperV.NextError = new HyperVException("Die VM konnte nicht angelegt werden. Zugriff verweigert.");

        await vm.CreateCommand.ExecuteAsync(null);

        Assert.Null(closed);
        Assert.Equal("Die VM konnte nicht angelegt werden. Zugriff verweigert.", vm.ErrorMessage);
        Assert.False(vm.IsCreating);
    }

    [Fact]
    public async Task Erstellen_Erfolgreich_SchliesstErstNachEndeDesAnlegens()
    {
        // Das Fenster verweigert das Schließen, solange IsCreating gesetzt ist.
        var vm = CreateValid();
        bool? creatingWhenClosed = null;
        vm.CloseRequested += (_, _) => creatingWhenClosed = vm.IsCreating;

        await vm.CreateCommand.ExecuteAsync(null);

        Assert.False(creatingWhenClosed);
        Assert.NotNull(vm.CreatedVm);
    }

    [Fact]
    public async Task Sammelmeldung_VerschwindetSobaldEingabenStimmen()
    {
        var vm = Create(); // ISO fehlt noch
        await vm.CreateCommand.ExecuteAsync(null);
        Assert.True(vm.HasError);

        vm.IsNoInstallMedia = true;

        Assert.False(vm.HasError);
        Assert.Null(_hyperV.LastCreateRequest);
    }

    [Fact]
    public void SystemabbildVorgaben_Gen2_VorhandeneVhdx_Tpm_KeinNetzwerk()
    {
        _fs.Files.Add(@"E:\Abbilder\PC01-2026-12-08.vhdx");
        var vm = Create();

        vm.ApplySystemImagePreset(@"E:\Abbilder\PC01-2026-12-08.vhdx");
        var r = vm.BuildRequest(out _);

        Assert.Equal("PC01-2026-12-08", r.Name);
        Assert.Equal(2, r.Generation);
        Assert.Equal(DiskMode.Existing, r.DiskMode);
        Assert.Equal(@"E:\Abbilder\PC01-2026-12-08.vhdx", r.ExistingDiskPath);
        Assert.True(r.EnableTpm);
        Assert.True(r.SecureBoot);
        Assert.Equal(SecureBootTemplate.Windows, r.SecureBootTemplate);
        Assert.True(r.NoNetworkAdapter);
        Assert.Null(r.SwitchName);
        Assert.False(r.InstallFromIso);
        Assert.False(r.AutomaticCheckpoints);
        Assert.True(vm.Validate());
    }

    [Fact]
    public void FremdeVm_Linux_Gen2_MehrerePlatten_KeinNetzwerk_UefiCa()
    {
        _fs.Files.Add(@"C:\Hyper-V\Festplatten\TEST-Ubuntu.vhdx");
        _fs.Files.Add(@"C:\Hyper-V\Festplatten\TEST-Ubuntu-2.vhdx");
        var vm = Create();

        vm.ApplyForeignVmPreset(new ForeignVmPreset("TEST-Ubuntu", 3072, 64, 2,
            [@"C:\Hyper-V\Festplatten\TEST-Ubuntu.vhdx", @"C:\Hyper-V\Festplatten\TEST-Ubuntu-2.vhdx"],
            Isolarium.Migration.GuestOsFamily.Linux, "TEST-Ubuntu.vbox"));
        var r = vm.BuildRequest(out _);

        Assert.Equal("TEST-Ubuntu", r.Name);
        Assert.Equal(2, r.Generation);
        Assert.Equal(3072, r.MemoryStartupMB);
        Assert.Equal(vm.MaxProcessorCount, r.ProcessorCount); // 64 auf die Zahl des Hosts begrenzt
        Assert.Equal(DiskMode.Existing, r.DiskMode);
        Assert.Equal(@"C:\Hyper-V\Festplatten\TEST-Ubuntu.vhdx", r.ExistingDiskPath);
        Assert.Equal([@"C:\Hyper-V\Festplatten\TEST-Ubuntu-2.vhdx"], r.AdditionalDiskPaths);
        Assert.True(r.NoNetworkAdapter);
        Assert.False(r.InstallFromIso);
        Assert.True(r.SecureBoot);
        Assert.Equal(SecureBootTemplate.UefiCertificateAuthority, r.SecureBootTemplate);
        Assert.False(r.EnableTpm);
        Assert.True(vm.HasAdditionalDisks);
        Assert.Contains("TEST-Ubuntu.vbox", vm.PresetHint);
        Assert.True(vm.Validate());
    }

    [Fact]
    public void FremdeVm_WindowsGen1_UnbekanntGen2_Hinweis()
    {
        _fs.Files.Add(@"C:\x\TEST-W.vhdx");
        var vm = Create();

        vm.ApplyForeignVmPreset(new ForeignVmPreset("TEST-W", null, null, 1, [@"C:\x\TEST-W.vhdx"], Isolarium.Migration.GuestOsFamily.Windows, "TEST-W.vmx"));
        var r = vm.BuildRequest(out _);
        Assert.Equal(1, r.Generation);
        Assert.Equal(2048, r.MemoryStartupMB);
        Assert.Equal(2, r.ProcessorCount);
        Assert.Empty(r.AdditionalDiskPaths);

        var unknown = Create();
        unknown.ApplyForeignVmPreset(new ForeignVmPreset("TEST-U", 1024, 1, 2, [@"C:\x\TEST-W.vhdx"], Isolarium.Migration.GuestOsFamily.Unknown, "TEST-U.vdi"));
        Assert.Contains("Gastsystem ist unbekannt", unknown.PresetHint);
    }

    [Fact]
    public void FremdeVm_WeiterePlatteFehlt_Fehler()
    {
        _fs.Files.Add(@"C:\x\TEST.vhdx");
        var vm = Create();
        vm.ApplyForeignVmPreset(new ForeignVmPreset("TEST", 1024, 1, 2, [@"C:\x\TEST.vhdx", @"C:\x\Fehlt.vhdx"], Isolarium.Migration.GuestOsFamily.Linux, "x"));

        Assert.False(vm.Validate());
    }

    [Fact]
    public void NichtVerbunden_NetzwerkkarteOhneSwitch()
    {
        var vm = Create();
        vm.SelectedSwitch = SwitchOption.NotConnected;
        var r = vm.BuildRequest(out _);
        Assert.Null(r.SwitchName);
        Assert.False(r.NoNetworkAdapter);
    }

    [Fact]
    public void KeinNetzwerk_OhneNetzwerkkarte()
    {
        var vm = Create();
        Assert.Contains(SwitchOption.NoNetwork, vm.SwitchOptions);
        Assert.Equal("Default Switch", vm.SelectedSwitch.SwitchName); // Vorgabe bleibt der Default Switch

        vm.SelectedSwitch = SwitchOption.NoNetwork;
        var r = vm.BuildRequest(out _);
        Assert.True(r.NoNetworkAdapter);
        Assert.Null(r.SwitchName);
    }

    [Fact]
    public void VorhandeneFestplatte_UeberDurchsuchen()
    {
        _fs.Files.Add(@"D:\Disks\alt.vhdx");
        _picker.File = @"D:\Disks\alt.vhdx";
        var vm = CreateValid();

        vm.BrowseExistingDiskCommand.Execute(null);

        Assert.True(vm.IsExistingDisk);
        var r = vm.BuildRequest(out _);
        Assert.Equal(DiskMode.Existing, r.DiskMode);
        Assert.Equal(@"D:\Disks\alt.vhdx", r.ExistingDiskPath);
        Assert.True(vm.Validate());
    }
}
