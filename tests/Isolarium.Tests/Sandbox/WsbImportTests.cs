using System.IO;
using Isolarium.App.Features.HyperV.ViewModels;
using Isolarium.App.Features.Sandbox.ViewModels;
using Isolarium.Core.Checks;
using Isolarium.Sandbox;
using Isolarium.Tests.ViewModels;

namespace Isolarium.Tests.Sandbox;

/// <summary>Prüfung fremder .wsb-Dateien vor dem Hinzufügen.</summary>
public class WsbImportAnalyzerTests
{
    private static PathState AllExist(string _) => PathState.Exists;

    private static CheckResult Single(WsbImportReport report, string title) => Assert.Single(report.Checks, c => c.Title == title);

    [Fact]
    public void Gueltig_NurLesbar_OhneStartbefehl_AllesOk()
    {
        const string wsb = """
            <Configuration>
              <vGPU>Disable</vGPU>
              <Networking>Disable</Networking>
              <MappedFolders>
                <MappedFolder>
                  <HostFolder>C:\Daten</HostFolder>
                  <SandboxFolder>C:\Users\WDAGUtilityAccount\Desktop\Daten</SandboxFolder>
                  <ReadOnly>true</ReadOnly>
                </MappedFolder>
              </MappedFolders>
              <MemoryInMB>2048</MemoryInMB>
            </Configuration>
            """;

        var report = WsbImportAnalyzer.Analyze(wsb, AllExist);

        Assert.False(report.HasErrors);
        Assert.All(report.Checks, c => Assert.Equal(CheckStatus.Ok, c.Status));
        Assert.Null(report.LogonCommand);
        Assert.False(report.Settings!.Networking);
        Assert.Equal(2048, report.Settings.MemoryMB);
        Assert.False(Assert.Single(report.Settings.Shares).AllowWrite);
    }

    [Fact]
    public void KeinXml_Fehler()
    {
        var report = WsbImportAnalyzer.Analyze("<Configuration><Networking>Disable</Configuration>", AllExist);

        Assert.True(report.HasErrors);
        Assert.Null(report.Settings);
        Assert.Contains("kein gültiges XML", Single(report, "Format").Details);
    }

    [Fact]
    public void FalschesWurzelelement_Fehler()
    {
        var report = WsbImportAnalyzer.Analyze("<Einstellungen><Networking>Disable</Networking></Einstellungen>", AllExist);

        Assert.True(report.HasErrors);
        Assert.Contains("„Einstellungen“", Single(report, "Format").Details);
    }

    [Fact]
    public void LeereDatei_Fehler() =>
        Assert.True(WsbImportAnalyzer.Analyze("", AllExist).HasErrors);

    [Fact]
    public void UnbekannteEintraegeUndWerte_Warnung()
    {
        const string wsb = """
            <Configuration>
              <Networking>Vielleicht</Networking>
              <Farbe>Blau</Farbe>
              <MemoryInMB>viel</MemoryInMB>
              <MappedFolders><MappedFolder><HostFolder>C:\Daten</HostFolder><Extra>1</Extra></MappedFolder></MappedFolders>
            </Configuration>
            """;

        var check = Single(WsbImportAnalyzer.Analyze(wsb, AllExist), "Unbekannte Einträge");

        Assert.Equal(CheckStatus.Warning, check.Status);
        Assert.Contains("„Farbe“", check.Details);
        Assert.Contains("„Networking“ mit unbekanntem Wert „Vielleicht“", check.Details);
        Assert.Contains("„MemoryInMB“ mit ungültigem Wert „viel“", check.Details);
        Assert.Contains("„Extra“ in „MappedFolder“", check.Details);
    }

    [Fact]
    public void ProtectedClient_WarnungNichtUebernommen()
    {
        var report = WsbImportAnalyzer.Analyze("<Configuration><ProtectedClient>Enable</ProtectedClient></Configuration>", AllExist);

        Assert.Equal(CheckStatus.Warning, Single(report, "Nicht übernommene Einstellungen").Status);
        Assert.DoesNotContain(report.Checks, c => c.Title == "Unbekannte Einträge");
    }

    [Fact]
    public void SchreibzugriffJeFreigabe_Warnung_OhneReadOnlyNurLesbar()
    {
        const string wsb = """
            <Configuration>
              <MappedFolders>
                <MappedFolder><HostFolder>C:\Schreiben</HostFolder><ReadOnly>false</ReadOnly></MappedFolder>
                <MappedFolder><HostFolder>C:\OhneAngabe</HostFolder></MappedFolder>
              </MappedFolders>
            </Configuration>
            """;

        var report = WsbImportAnalyzer.Analyze(wsb, AllExist);

        var write = Single(report, "Schreibzugriff");
        Assert.Equal(CheckStatus.Warning, write.Status);
        Assert.Contains(@"C:\Schreiben", write.Details);
        Assert.False(report.Settings!.Shares.Single(s => s.Path == @"C:\OhneAngabe").AllowWrite);
    }

    [Fact]
    public void Startbefehl_WirdAngezeigt()
    {
        const string wsb = """
            <Configuration>
              <LogonCommand><Command>powershell.exe -File C:\Users\WDAGUtilityAccount\Desktop\Daten\setup.ps1</Command></LogonCommand>
            </Configuration>
            """;

        var report = WsbImportAnalyzer.Analyze(wsb, AllExist);

        Assert.Equal(@"powershell.exe -File C:\Users\WDAGUtilityAccount\Desktop\Daten\setup.ps1", report.LogonCommand);
        var check = Single(report, "Startbefehl");
        Assert.Equal(CheckStatus.Info, check.Status);
        Assert.Contains("setup.ps1", check.Details);
        Assert.False(report.HasErrors);
    }

    [Fact]
    public void FehlendeUndNichtErreichbarePfade_Warnung()
    {
        const string wsb = """
            <Configuration>
              <MappedFolders>
                <MappedFolder><HostFolder>D:\GibtEsNicht</HostFolder></MappedFolder>
                <MappedFolder><HostFolder>\\server\haengt</HostFolder></MappedFolder>
                <MappedFolder><HostFolder>C:\Daten</HostFolder></MappedFolder>
              </MappedFolders>
            </Configuration>
            """;

        var report = WsbImportAnalyzer.Analyze(wsb, p => p switch
        {
            @"D:\GibtEsNicht" => PathState.Missing,
            @"\\server\haengt" => PathState.Unreachable,
            _ => PathState.Exists,
        });

        Assert.Contains(@"D:\GibtEsNicht", Single(report, "Pfad fehlt").Details);
        Assert.Contains(@"\\server\haengt", Single(report, "Pfad nicht erreichbar").Details);
        Assert.False(report.HasErrors); // lässt sich später anpassen
    }

    [Fact]
    public void GrossKleinschreibung_vGPU_WirdGelesen()
    {
        var report = WsbImportAnalyzer.Analyze("<Configuration><vGPU>Enable</vGPU><networking>Disable</networking></Configuration>", AllExist);

        Assert.True(report.Settings!.VGpu);
        Assert.False(report.Settings.Networking);
        Assert.DoesNotContain(report.Checks, c => c.Status == CheckStatus.Warning);
    }
}

/// <summary>Dialog „Vorhandenes Profil hinzufügen“ mit echten Dateien in einem Testordner unter %TEMP%.</summary>
public sealed class AddSandboxProfileViewModelTests : IDisposable
{
    private const string ValidWsb = "<Configuration><Networking>Disable</Networking></Configuration>";
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "TEST-WsbImport-" + Guid.NewGuid().ToString("N"));
    private readonly SandboxProfileStore _profiles;
    private readonly FakePathProbe _paths = new();

    public AddSandboxProfileViewModelTests()
    {
        Directory.CreateDirectory(Path.Combine(_folder, "Quelle"));
        _profiles = new SandboxProfileStore(Path.Combine(_folder, "Profile"));
    }

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    private string Source(string name, string content)
    {
        var path = Path.Combine(_folder, "Quelle", name + ".wsb");
        File.WriteAllText(path, content);
        return path;
    }

    [Fact]
    public async Task Hinzufuegen_KopiertUnveraendert_OriginalBleibt()
    {
        var content = "<!-- Kommentar -->\r\n<Configuration>\r\n  <Networking>Disable</Networking>\r\n</Configuration>";
        var source = Source("TEST-Profil", content);
        var before = File.GetLastWriteTimeUtc(source);
        var vm = new AddSandboxProfileViewModel(_profiles, _paths, source);
        bool? closed = null;
        vm.CloseRequested += (_, r) => closed = r;

        await vm.LoadAsync();
        Assert.Equal("TEST-Profil", vm.Name);
        Assert.True(vm.AddCommand.CanExecute(null));
        vm.AddCommand.Execute(null);

        Assert.True(closed);
        Assert.Equal("TEST-Profil", vm.SavedName);
        Assert.Equal(content, File.ReadAllText(_profiles.PathOf("TEST-Profil")));
        Assert.Equal(content, File.ReadAllText(source));
        Assert.Equal(before, File.GetLastWriteTimeUtc(source));
    }

    [Fact]
    public async Task Namenskonflikt_HinweisUndUmbenennen()
    {
        _profiles.Save("TEST-Profil", new SandboxSettings());
        var vm = new AddSandboxProfileViewModel(_profiles, _paths, Source("TEST-Profil", ValidWsb));

        await vm.LoadAsync();
        Assert.Contains("schon ein Profil", vm.NameError);
        Assert.False(vm.AddCommand.CanExecute(null));

        vm.Name = "TEST-Profil 2";
        Assert.Null(vm.NameError);
        vm.AddCommand.Execute(null);

        Assert.Equal("TEST-Profil 2", vm.SavedName);
        Assert.True(_profiles.Exists("TEST-Profil 2"));
        Assert.Equal(ValidWsb, File.ReadAllText(_profiles.PathOf("TEST-Profil 2")));
    }

    [Fact]
    public async Task UngueltigeDatei_HinzufuegenGesperrt()
    {
        var vm = new AddSandboxProfileViewModel(_profiles, _paths, Source("TEST-Kaputt", "<Configuration>"));

        await vm.LoadAsync();

        Assert.True(vm.Report!.HasErrors);
        Assert.False(vm.AddCommand.CanExecute(null));
        Assert.Contains("nicht als Profil verwenden", vm.Summary);
    }

    [Fact]
    public async Task HaengenderPfad_GiltNachZeitlimitAlsNichtErreichbar()
    {
        _paths.Hanging.Add(@"\\server\haengt");
        var source = Source("TEST-Netz", @"<Configuration><MappedFolders><MappedFolder><HostFolder>\\server\haengt</HostFolder></MappedFolder></MappedFolders></Configuration>");
        var vm = new AddSandboxProfileViewModel(_profiles, _paths, source) { PathTimeout = TestTimeouts.Hanging };

        try
        {
            await vm.LoadAsync();
        }
        finally
        {
            _paths.Release(); // auch bei Fehlschlag: sonst blockiert der Pool-Thread bis zu 10 s
        }

        Assert.Contains(vm.Checks, c => c.Title == "Pfad nicht erreichbar");
        Assert.True(vm.AddCommand.CanExecute(null));
    }
}

/// <summary>Menüeintrag in der Übersicht: neues Profil erscheint und wird ausgewählt.</summary>
public sealed class AddExistingSandboxProfileOverviewTests : IDisposable
{
    private readonly OverviewTestContext _c = new();

    public void Dispose() => _c.Dispose();

    [Fact]
    public async Task NachHinzufuegen_ProfilInListeUndAusgewaehlt_AuchBeiAnderemFilter()
    {
        await _c.RefreshAsync();
        _c.Vm.Filter = EntryFilter.Vms;
        _c.SandboxDialogs.AddExisting = () =>
        {
            _c.Profiles.Save("TEST-Importiert", new SandboxSettings());
            return "TEST-Importiert";
        };

        _c.Vm.AddExistingSandboxProfileCommand.Execute(null);

        Assert.Equal("TEST-Importiert", Assert.IsType<SandboxProfileItemViewModel>(_c.Vm.SelectedEntry).Name);
        Assert.Equal(EntryFilter.All, _c.Vm.Filter);
    }
}
