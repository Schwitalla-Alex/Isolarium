using System.IO;
using Isolarium.App.Features.HyperV.ViewModels;
using Isolarium.Sandbox;
using Isolarium.SystemImage;

namespace Isolarium.Tests.ViewModels;

/// <summary>Gemeinsame Liste der Übersicht: Sandbox-Profile und Abbilder neben den VMs.</summary>
public sealed class OverviewTests : IDisposable
{
    private const string ImageD = @"D:\Abbilder\TEST-PC-2026-12-09.vhdx";
    private readonly OverviewTestContext _c = new();

    public void Dispose() => _c.Dispose();

    private HyperVAreaViewModel Vm => _c.Vm;

    private void AddImage(string path, long size = 13_207_024_435, bool present = true)
    {
        _c.Images.Add(path, new DateTime(2026, 12, 9, 10, 0, 0));
        if (present)
            _c.Files.Files[path] = new ImageFileInfo(size, new DateTime(2026, 12, 9));
    }

    // ------------------------------------------------------------ Liste, Sortierung, Filter

    [Fact]
    public async Task Liste_MischtTypen_SortiertNachTypDannName()
    {
        _c.HyperV.AddVm("TEST-B");
        _c.HyperV.AddVm("TEST-A");
        _c.Profiles.Save("TEST-Zweites", new SandboxSettings());
        _c.Profiles.Save("TEST-Erstes", new SandboxSettings());
        AddImage(ImageD);

        await _c.RefreshAsync();

        Assert.Equal(["TEST-A", "TEST-B", "TEST-Erstes", "TEST-Zweites", "TEST-PC-2026-12-09.vhdx"], Vm.VisibleEntries.Select(e => e.Name));
        Assert.Equal([EntryKind.Vm, EntryKind.Vm, EntryKind.Sandbox, EntryKind.Sandbox, EntryKind.SystemImage], Vm.VisibleEntries.Select(e => e.Kind));
        Assert.Equal("Sandbox TEST-Erstes, Bereit", Vm.VisibleEntries[2].AccessibleName);
        Assert.Null(Vm.VisibleEntries[2].GenerationColumn); // VM-Spalten leer
        Assert.False(Vm.ShowEmptyHint);
    }

    [Fact]
    public async Task Filter_ZeigtNurTyp_UndHebtUnpassendeAuswahlAuf()
    {
        _c.HyperV.AddVm("TEST-A");
        _c.Profiles.Save("TEST-Profil", new SandboxSettings());
        AddImage(ImageD);
        await _c.RefreshAsync();
        _c.Select<VmItemViewModel>("TEST-A");

        Vm.Filter = EntryFilter.Sandboxes;
        Assert.Equal(["TEST-Profil"], Vm.VisibleEntries.Select(e => e.Name));
        Assert.Null(Vm.SelectedEntry);

        Vm.Filter = EntryFilter.SystemImages;
        Assert.Equal(EntryKind.SystemImage, Assert.Single(Vm.VisibleEntries).Kind);

        Vm.Filter = EntryFilter.All;
        Assert.Equal(3, Vm.VisibleEntries.Count);
    }

    [Fact]
    public async Task Aktualisieren_BehaeltAuswahlBeiSandboxUndAbbild()
    {
        _c.Profiles.Save("TEST-Profil", new SandboxSettings());
        AddImage(ImageD);
        await _c.RefreshAsync();

        var sandbox = _c.Select<SandboxProfileItemViewModel>("TEST-Profil");
        await _c.RefreshAsync();
        Assert.Same(sandbox, Vm.SelectedEntry);

        var image = _c.Select<SystemImageItemViewModel>("TEST-PC-2026-12-09.vhdx");
        await _c.RefreshAsync();
        Assert.Same(image, Vm.SelectedEntry);
        Assert.True(Vm.IsImageSelected);
        Assert.False(Vm.IsVmSelected); // Checkpoints nur bei VMs
    }

    // ------------------------------------------------------------ Aktionen je Typ

    [Fact]
    public async Task Aktionen_SandboxProfil()
    {
        _c.Profiles.Save("TEST-Profil", new SandboxSettings());
        await _c.RefreshAsync();
        _c.Select<SandboxProfileItemViewModel>("TEST-Profil");

        Assert.True(Vm.StartCommand.CanExecute(null));
        Assert.False(Vm.ShutDownCommand.CanExecute(null));
        Assert.False(Vm.PauseCommand.CanExecute(null));
        Assert.False(Vm.ResumeCommand.CanExecute(null));
        Assert.False(Vm.TurnOffCommand.CanExecute(null)); // läuft nicht
        Assert.False(Vm.ConnectCommand.CanExecute(null));
        Assert.True(Vm.EditCommand.CanExecute(null));
        Assert.False(Vm.CreateVmFromImageCommand.CanExecute(null));
        Assert.True(Vm.DeleteCommand.CanExecute(null));
        Assert.True(Vm.IsSandboxSelected);
    }

    [Fact]
    public async Task Aktionen_Abbild()
    {
        AddImage(ImageD);
        await _c.RefreshAsync();
        _c.Select<SystemImageItemViewModel>("TEST-PC-2026-12-09.vhdx");

        Assert.False(Vm.StartCommand.CanExecute(null));
        Assert.Contains("nicht starten", Vm.StartToolTip);
        Assert.False(Vm.ShutDownCommand.CanExecute(null));
        Assert.False(Vm.TurnOffCommand.CanExecute(null));
        Assert.False(Vm.PauseCommand.CanExecute(null));
        Assert.False(Vm.ResumeCommand.CanExecute(null));
        Assert.False(Vm.ConnectCommand.CanExecute(null));
        Assert.False(Vm.EditCommand.CanExecute(null));
        Assert.True(Vm.CreateVmFromImageCommand.CanExecute(null));
        Assert.True(Vm.DeleteCommand.CanExecute(null));
    }

    // ------------------------------------------------------------ Sandbox: nur eine gleichzeitig

    [Fact]
    public async Task SandboxLaeuft_AlleProfileStartGesperrt_MitProfilnameImTooltip()
    {
        _c.Profiles.Save("TEST-A", new SandboxSettings());
        _c.Profiles.Save("TEST-B", new SandboxSettings());
        _c.Runs.Remember("TEST-A", "id-7", DateTime.Now);
        _c.Sandbox.Status = new SandboxStatus(true, "id-7", IsWindowOpen: false);
        await _c.RefreshAsync();

        var a = _c.Select<SandboxProfileItemViewModel>("TEST-A");
        Assert.Equal("Läuft (Fenster geschlossen)", a.StatusText);
        Assert.False(Vm.StartCommand.CanExecute(null));
        Assert.True(Vm.TurnOffCommand.CanExecute(null));
        Assert.True(Vm.ConnectCommand.CanExecute(null));
        Assert.False(Vm.DeleteCommand.CanExecute(null));
        Assert.Contains("erst die Sandbox beenden", Vm.DeleteToolTip);

        var b = _c.Select<SandboxProfileItemViewModel>("TEST-B");
        Assert.Equal("Bereit", b.StatusText);
        Assert.False(Vm.StartCommand.CanExecute(null));
        Assert.Equal("Es läuft schon eine Sandbox („TEST-A“) – erst beenden.", Vm.StartToolTip);
    }

    [Fact]
    public async Task FremdeSandboxLaeuft_TooltipNenntAusserhalbDerApp()
    {
        _c.Profiles.Save("TEST-A", new SandboxSettings());
        _c.Sandbox.Status = new SandboxStatus(true, "fremd", true);
        await _c.RefreshAsync();
        _c.Select<SandboxProfileItemViewModel>("TEST-A");

        Assert.False(Vm.StartCommand.CanExecute(null));
        Assert.Contains("außerhalb dieser App", Vm.StartToolTip);
    }

    [Fact]
    public async Task Starten_OhneMeldungen_StartetUndMerktProfil()
    {
        _c.Profiles.Save("TEST-Profil", new SandboxSettings { MemoryMB = 2048 });
        await _c.RefreshAsync();
        var item = _c.Select<SandboxProfileItemViewModel>("TEST-Profil");

        await Vm.StartCommand.ExecuteAsync(null);

        Assert.Equal(2048, _c.Sandbox.Started?.MemoryMB);
        Assert.Equal("TEST-Profil", _c.Runs.Get()?.Profile);
        Assert.Equal("Läuft", item.StatusText);
        Assert.False(Vm.StartCommand.CanExecute(null));
    }

    [Fact]
    public async Task Starten_MitFehler_MeldungMitBearbeiten_StartetNicht()
    {
        _c.Devices.Devices = new DeviceInfo(HasMicrophone: false, true, true, true);
        _c.Profiles.Save("TEST-Profil", new SandboxSettings { Microphone = true });
        await _c.RefreshAsync();
        _c.Select<SandboxProfileItemViewModel>("TEST-Profil");
        _c.Dialogs.ChoiceAnswer = true; // „Bearbeiten“

        await Vm.StartCommand.ExecuteAsync(null);

        Assert.Null(_c.Sandbox.Started);
        Assert.Contains("kein Mikrofon", Assert.Single(_c.Dialogs.Errors));
        Assert.Equal(["TEST-Profil"], _c.SandboxDialogs.Shown);
    }

    [Fact]
    public async Task Starten_NurWarnungen_RueckfrageTrotzdemStarten()
    {
        _c.Profiles.Save("TEST-Profil", new SandboxSettings { MemoryMB = 20000 }); // mehr als frei → Warnung
        await _c.RefreshAsync();
        _c.Select<SandboxProfileItemViewModel>("TEST-Profil");

        _c.Dialogs.ConfirmAnswer = false;
        await Vm.StartCommand.ExecuteAsync(null);
        Assert.Null(_c.Sandbox.Started);
        Assert.Contains("Trotzdem starten?", _c.Dialogs.ConfirmMessages.Single());

        _c.Dialogs.ConfirmAnswer = true;
        await Vm.StartCommand.ExecuteAsync(null);
        Assert.NotNull(_c.Sandbox.Started);
    }

    [Fact]
    public async Task Ausschalten_BeendetSandboxNachRueckfrage()
    {
        _c.Profiles.Save("TEST-Profil", new SandboxSettings());
        _c.Runs.Remember("TEST-Profil", "id-3", DateTime.Now);
        _c.Sandbox.Status = new SandboxStatus(true, "id-3", true);
        await _c.RefreshAsync();
        var item = _c.Select<SandboxProfileItemViewModel>("TEST-Profil");

        await Vm.TurnOffCommand.ExecuteAsync(null);

        Assert.Equal(["id-3"], _c.Sandbox.Stopped);
        Assert.Equal("Bereit", item.StatusText);
        Assert.Null(_c.Runs.Get());
    }

    [Fact]
    public async Task Profil_Loeschen_NachRueckfrage()
    {
        _c.Profiles.Save("TEST-Profil", new SandboxSettings());
        await _c.RefreshAsync();
        _c.Select<SandboxProfileItemViewModel>("TEST-Profil");

        await Vm.DeleteCommand.ExecuteAsync(null);

        Assert.False(_c.Profiles.Exists("TEST-Profil"));
        Assert.Empty(Vm.Entries);
        Assert.Null(Vm.SelectedEntry);
    }

    [Fact]
    public async Task Bearbeiten_Umbenannt_WaehltNeuenNamen()
    {
        _c.Profiles.Save("TEST-Alt", new SandboxSettings());
        await _c.RefreshAsync();
        _c.Select<SandboxProfileItemViewModel>("TEST-Alt");
        _c.SandboxDialogs.Show = name =>
        {
            _c.Profiles.Save("TEST-Neu", _c.Profiles.Load(name!));
            _c.Profiles.Delete(name!);
            return "TEST-Neu";
        };

        await Vm.EditCommand.ExecuteAsync(null);

        Assert.Equal("TEST-Neu", Vm.SelectedEntry?.Name);
        Assert.Equal(["TEST-Neu"], Vm.Entries.Select(e => e.Name));
    }

    [Fact]
    public async Task NeueSandbox_WirdAusgewaehlt_FilterSpringtAufAlle()
    {
        await _c.RefreshAsync();
        Vm.Filter = EntryFilter.Vms;
        _c.SandboxDialogs.Show = _ =>
        {
            _c.Profiles.Save("TEST-Neu", new SandboxSettings());
            return "TEST-Neu";
        };

        await Vm.NewSandboxCommand.ExecuteAsync(null);

        Assert.Equal([null], _c.SandboxDialogs.Shown);
        Assert.Equal(EntryFilter.All, Vm.Filter);
        Assert.Equal("TEST-Neu", Vm.SelectedEntry?.Name);
    }

    // ------------------------------------------------------------ Abbilder: Zustände

    [Fact]
    public async Task Abbild_DreiZustaende_MitTextUndDarstellung()
    {
        AddImage(ImageD);
        AddImage(@"D:\Abbilder\TEST-weg.vhdx", present: false);
        AddImage(@"E:\Abbilder\TEST-extern.vhdx", present: false);
        AddImage(@"\\fileserver\Abbilder\TEST-netz.vhdx", present: false);
        await _c.RefreshAsync();

        var images = Vm.Entries.OfType<SystemImageItemViewModel>().ToDictionary(i => i.Name);
        var present = images["TEST-PC-2026-12-09.vhdx"];
        Assert.True(present.IsPresent);
        Assert.Equal("12,3\u00A0GB · 09.12.2026", present.StatusText);
        Assert.False(present.IsStruckThrough || present.IsDimmed);

        var missing = images["TEST-weg.vhdx"];
        Assert.Equal("Datei nicht gefunden", missing.StatusText);
        Assert.True(missing.IsStruckThrough);
        Assert.True(missing.IsFileMissing); // Zeilen-Buttons sichtbar
        Assert.False(missing.IsDimmed);

        var drive = images["TEST-extern.vhdx"];
        Assert.Equal("Laufwerk E: nicht angeschlossen", drive.StatusText);
        Assert.True(drive.IsDimmed);
        Assert.False(drive.IsStruckThrough || drive.IsFileMissing); // kein X-Button

        Assert.Equal(@"Netzwerkpfad \\fileserver\Abbilder nicht erreichbar", images["TEST-netz.vhdx"].StatusText);
    }

    [Theory]
    [InlineData(@"D:\Abbilder\TEST-weg.vhdx", "nicht gefunden")]
    [InlineData(@"E:\Abbilder\TEST-extern.vhdx", "Laufwerk anschließen")]
    public async Task Abbild_Fehlt_LoeschenUndVmErstellenGesperrt_MitGrund(string path, string reason)
    {
        AddImage(path, present: false);
        await _c.RefreshAsync();
        _c.Select<SystemImageItemViewModel>(Path.GetFileName(path));

        Assert.False(Vm.DeleteCommand.CanExecute(null));
        Assert.False(Vm.CreateVmFromImageCommand.CanExecute(null));
        Assert.Contains(reason, Vm.DeleteToolTip);
        Assert.Contains(reason, Vm.CreateVmFromImageToolTip);
    }

    [Fact]
    public async Task Abbild_LaufwerkWiederDa_GeraetemeldungMachtEsVorhanden()
    {
        AddImage(@"E:\Abbilder\TEST-extern.vhdx", present: false);
        _c.Files.Files[@"E:\Abbilder\TEST-extern.vhdx"] = new ImageFileInfo(1 << 20, DateTime.Today);
        await _c.RefreshAsync();
        var item = Vm.Entries.OfType<SystemImageItemViewModel>().Single();
        Assert.True(item.IsDriveMissing);

        _c.Files.Roots.Add(@"E:\");
        Vm.OnDevicesChanged();

        Assert.True(item.IsPresent);
    }

    [Fact]
    public async Task Abbild_Suchen_OrdnetNeuZu()
    {
        AddImage(@"D:\alt\TEST-a.vhdx", present: false);
        await _c.RefreshAsync();
        var item = Vm.Entries.OfType<SystemImageItemViewModel>().Single();
        _c.Files.Files[@"D:\neu\TEST-a.vhdx"] = new ImageFileInfo(1 << 20, DateTime.Today);
        _c.Picker.File = @"D:\neu\TEST-a.vhdx";

        item.LocateCommand.Execute(null);

        var moved = Assert.IsType<SystemImageItemViewModel>(Vm.SelectedEntry);
        Assert.Equal(@"D:\neu\TEST-a.vhdx", moved.FilePath);
        Assert.True(moved.IsPresent);
        Assert.Equal(@"D:\neu\TEST-a.vhdx", Assert.Single(_c.Images.List()).Path);
    }

    [Fact]
    public async Task Abbild_Suchen_AbbruchOderSchonVorhanden_AendertNichts()
    {
        AddImage(@"D:\alt\TEST-a.vhdx", present: false);
        AddImage(@"D:\TEST-b.vhdx");
        await _c.RefreshAsync();
        var item = Vm.Entries.OfType<SystemImageItemViewModel>().Single(i => i.Name == "TEST-a.vhdx");

        _c.Picker.File = null;
        item.LocateCommand.Execute(null);
        Assert.Equal([@"D:\alt\TEST-a.vhdx", @"D:\TEST-b.vhdx"], _c.Images.List().Select(e => e.Path));

        _c.Picker.File = @"D:\TEST-b.vhdx";
        item.LocateCommand.Execute(null);
        Assert.Contains("schon als anderer Eintrag", Assert.Single(_c.Dialogs.Infos));
        Assert.Equal([@"D:\alt\TEST-a.vhdx", @"D:\TEST-b.vhdx"], _c.Images.List().Select(e => e.Path));
    }

    [Fact]
    public async Task Abbild_EintragEntfernen_OhneRueckfrage_KeineDateiAngefasst()
    {
        AddImage(@"D:\TEST-weg.vhdx", present: false);
        await _c.RefreshAsync();
        var item = Vm.Entries.OfType<SystemImageItemViewModel>().Single();

        item.RemoveEntryCommand.Execute(null);

        Assert.Empty(_c.Dialogs.Confirmations);
        Assert.Empty(_c.Files.Deleted);
        Assert.Empty(Vm.Entries);
        Assert.Empty(new SystemImageRegistry(_c.Images.File).List()); // auch nach neuem Laden weg
    }

    [Fact]
    public async Task Abbild_Loeschen_RueckfrageMitPfadUndGroesse()
    {
        AddImage(ImageD);
        await _c.RefreshAsync();
        _c.Select<SystemImageItemViewModel>("TEST-PC-2026-12-09.vhdx");

        _c.Dialogs.ConfirmAnswer = false;
        await Vm.DeleteCommand.ExecuteAsync(null);
        Assert.Empty(_c.Files.Deleted);
        var message = _c.Dialogs.ConfirmMessages.Single();
        Assert.Contains(ImageD, message);
        Assert.Contains("12,3\u00A0GB", message);

        _c.Dialogs.ConfirmAnswer = true;
        await Vm.DeleteCommand.ExecuteAsync(null);
        Assert.Equal([ImageD], _c.Files.Deleted);
        Assert.Empty(Vm.Entries);
        Assert.Empty(_c.Images.List());
    }

    [Fact]
    public async Task Abbild_Loeschen_VmBenutztDatei_WirdNichtGeloescht()
    {
        var vm = _c.HyperV.AddVm("TEST-AusAbbild");
        _c.HyperV.DiskFiles[vm.Id] = [ImageD.ToLowerInvariant()];
        AddImage(ImageD);
        await _c.RefreshAsync();
        var image = _c.Select<SystemImageItemViewModel>("TEST-PC-2026-12-09.vhdx");

        await Vm.DeleteCommand.ExecuteAsync(null);

        Assert.Empty(_c.Files.Deleted);
        Assert.Empty(_c.Dialogs.Confirmations);
        Assert.Contains("„TEST-AusAbbild“", Assert.Single(_c.Dialogs.Errors));
        Assert.Equal("TEST-AusAbbild", image.UsedByVm);
    }

    [Fact]
    public async Task Abbild_VmDarausErstellen_OeffnetNeueVmMitPfad()
    {
        AddImage(ImageD);
        await _c.RefreshAsync();
        _c.Select<SystemImageItemViewModel>("TEST-PC-2026-12-09.vhdx");

        await Vm.CreateVmFromImageCommand.ExecuteAsync(null);

        Assert.Equal(ImageD, _c.HyperVDialogs.ShownSystemImagePath);
    }

    // ------------------------------------------------------------ „+ Neu“

    [Fact]
    public async Task VorhandenesAbbildHinzufuegen_NurEintragen_UndAuswaehlen()
    {
        _c.Files.Files[ImageD] = new ImageFileInfo(1 << 30, DateTime.Today);
        await _c.RefreshAsync();
        Vm.Filter = EntryFilter.Vms;
        _c.Picker.File = ImageD;

        Vm.AddExistingImageCommand.Execute(null);

        Assert.Equal(ImageD, Assert.Single(_c.Images.List()).Path);
        Assert.Equal(EntryFilter.All, Vm.Filter);
        Assert.Equal(ImageD, Assert.IsType<SystemImageItemViewModel>(Vm.SelectedEntry).FilePath);
        Assert.Empty(_c.Files.Deleted); // Datei unverändert

        // Doppelt: kein zweiter Eintrag, nur Hinweis.
        Vm.AddExistingImageCommand.Execute(null);
        Assert.Single(_c.Images.List());
        Assert.Contains("schon in der Liste", Assert.Single(_c.Dialogs.Infos));

        // Abbruch: nichts.
        _c.Picker.File = null;
        Vm.AddExistingImageCommand.Execute(null);
        Assert.Single(_c.Images.List());
    }

    [Fact]
    public async Task NeuesSystemabbild_TraegtEinUndOeffnetNeueVm()
    {
        await _c.RefreshAsync();
        _c.SystemImageDialog.OnShow = () => _c.Images.Add(ImageD, DateTime.Now); // wie nach erfolgreichem Lauf
        _c.SystemImageDialog.Result = ImageD;

        await Vm.NewSystemImageCommand.ExecuteAsync(null);

        Assert.Equal(1, _c.SystemImageDialog.Shown);
        Assert.Single(Vm.Entries.OfType<SystemImageItemViewModel>());
        Assert.Equal(ImageD, _c.HyperVDialogs.ShownSystemImagePath);
    }

    [Fact]
    public async Task LeereListe_HinweisNenntNeu()
    {
        await _c.RefreshAsync();
        Assert.True(Vm.ShowEmptyHint);
        Assert.Equal("Übersicht", Vm.Title);
    }
}
