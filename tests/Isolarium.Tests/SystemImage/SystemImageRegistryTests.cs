using System.IO;
using Isolarium.SystemImage;

namespace Isolarium.Tests.SystemImage;

/// <summary>Attrappe: Laufwerke und Dateien frei vorgebbar, zählt Löschaufrufe.</summary>
internal sealed class FakeSystemImageFiles : ISystemImageFiles
{
    public HashSet<string> Roots { get; } = new(StringComparer.OrdinalIgnoreCase) { @"C:\", @"D:\" };
    public Dictionary<string, ImageFileInfo> Files { get; } = new(StringComparer.OrdinalIgnoreCase);
    public List<string> Deleted { get; } = [];

    public bool IsRootAvailable(string root) => Roots.Contains(root);
    public ImageFileInfo? GetFile(string path) => Files.TryGetValue(path, out var info) ? info : null;

    public void Delete(string path)
    {
        Deleted.Add(path);
        Files.Remove(path);
    }
}

public sealed class SystemImageRegistryTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "Isolarium-Test-" + Guid.NewGuid().ToString("N"));
    private static readonly DateTime Now = new(2026, 12, 9, 11, 0, 0);

    private SystemImageRegistry Create() => new(Path.Combine(_folder, "systemabbilder.json"));

    public void Dispose()
    {
        if (Directory.Exists(_folder))
            Directory.Delete(_folder, recursive: true);
    }

    [Fact]
    public void OhneDatei_LeereListe() => Assert.Empty(Create().List());

    [Fact]
    public void Hinzufuegen_Speichern_Laden()
    {
        var registry = Create();
        Assert.True(registry.Add(@"D:\Abbilder\PC-2026-12-09.vhdx", Now));
        var entry = Assert.Single(Create().List());
        Assert.Equal(@"D:\Abbilder\PC-2026-12-09.vhdx", entry.Path);
        Assert.Equal(Now, entry.AddedAt);
    }

    [Fact]
    public void Doppelt_WirdNichtZweimalEingetragen()
    {
        var registry = Create();
        registry.Add(@"D:\Abbilder\a.vhdx", Now);
        Assert.False(registry.Add(@"d:\abbilder\A.VHDX", Now));
        Assert.Single(registry.List());
    }

    [Fact]
    public void Entfernen_NurEintrag()
    {
        var registry = Create();
        registry.Add(@"D:\a.vhdx", Now);
        registry.Add(@"D:\b.vhdx", Now);
        registry.Remove(@"D:\a.vhdx");
        Assert.Equal(@"D:\b.vhdx", Assert.Single(Create().List()).Path);
    }

    [Fact]
    public void NeuZuordnen_AendertPfad()
    {
        var registry = Create();
        registry.Add(@"D:\alt\a.vhdx", Now);
        Assert.True(registry.Reassign(@"D:\alt\a.vhdx", @"D:\neu\a.vhdx"));
        var entry = Assert.Single(Create().List());
        Assert.Equal(@"D:\neu\a.vhdx", entry.Path);
        Assert.Equal(Now, entry.AddedAt);
    }

    [Fact]
    public void NeuZuordnen_AufAnderenEintrag_Abgelehnt()
    {
        var registry = Create();
        registry.Add(@"D:\a.vhdx", Now);
        registry.Add(@"D:\b.vhdx", Now);
        Assert.False(registry.Reassign(@"D:\a.vhdx", @"D:\b.vhdx"));
        Assert.Equal([@"D:\a.vhdx", @"D:\b.vhdx"], Create().List().Select(e => e.Path));
    }

    [Fact]
    public void BeschaedigteDatei_LeereListeUndSicherung()
    {
        Directory.CreateDirectory(_folder);
        var registry = Create();
        File.WriteAllText(registry.File, "{ kaputt");
        Assert.Empty(registry.List());
        Assert.True(File.Exists(registry.File + ".defekt"));
    }

    // ------------------------------------------------------------ Zustände

    [Fact]
    public void Zustand_Vorhanden()
    {
        var files = new FakeSystemImageFiles();
        files.Files[@"D:\a.vhdx"] = new ImageFileInfo(13_207_024_435, new DateTime(2026, 12, 9));
        var status = SystemImageEvaluator.Evaluate(@"D:\a.vhdx", files);
        Assert.Equal(SystemImageState.Present, status.State);
        Assert.Contains("09.12.2026", status.Text);
        Assert.Contains("GB", status.Text);
    }

    [Fact]
    public void Zustand_DateiFehlt()
    {
        var status = SystemImageEvaluator.Evaluate(@"D:\weg.vhdx", new FakeSystemImageFiles());
        Assert.Equal(SystemImageState.FileMissing, status.State);
        Assert.Equal("Datei nicht gefunden", status.Text);
    }

    [Fact]
    public void Zustand_LaufwerkFehlt()
    {
        var status = SystemImageEvaluator.Evaluate(@"E:\Abbilder\a.vhdx", new FakeSystemImageFiles());
        Assert.Equal(SystemImageState.DriveMissing, status.State);
        Assert.Equal("Laufwerk E: nicht angeschlossen", status.Text);
    }

    [Fact]
    public void Zustand_NetzwerkpfadNichtErreichbar()
    {
        var status = SystemImageEvaluator.Evaluate(@"\\fileserver\Abbilder\a.vhdx", new FakeSystemImageFiles());
        Assert.Equal(SystemImageState.DriveMissing, status.State);
        Assert.Equal(@"Netzwerkpfad \\fileserver\Abbilder nicht erreichbar", status.Text);
    }

    [Fact]
    public void Zustand_LaufwerkWiederDa_Vorhanden()
    {
        var files = new FakeSystemImageFiles();
        files.Files[@"E:\a.vhdx"] = new ImageFileInfo(1, DateTime.Today);
        Assert.Equal(SystemImageState.DriveMissing, SystemImageEvaluator.Evaluate(@"E:\a.vhdx", files).State);

        files.Roots.Add(@"E:\");
        Assert.Equal(SystemImageState.Present, SystemImageEvaluator.Evaluate(@"E:\a.vhdx", files).State);
    }

    [Fact]
    public async Task Echt_ZeitlimitUndTestdatei()
    {
        // Nur im eigenen Testordner unter %TEMP%.
        Directory.CreateDirectory(_folder);
        var file = Path.Combine(_folder, "TEST-abbild.vhdx");
        File.WriteAllBytes(file, new byte[1024]);
        var files = new PhysicalSystemImageFiles();

        Assert.Equal(SystemImageState.Present, (await files.EvaluateAsync(file)).State);
        Assert.Equal(SystemImageState.FileMissing, (await files.EvaluateAsync(Path.Combine(_folder, "fehlt.vhdx"))).State);
    }
}
