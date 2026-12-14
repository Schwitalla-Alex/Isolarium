using System.IO;
using Isolarium.Setup.Core;

namespace Isolarium.Tests.Setup;

/// <summary>Löschen der Daten bei der Deinstallation: nur Bekanntes, nie Festplatten, keine Verknüpfungen folgen.</summary>
public sealed class UserDataCleanerTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "Isolarium.Tests", "Daten-" + Guid.NewGuid().ToString("N"), "Isolarium");

    public UserDataCleanerTests() => Directory.CreateDirectory(_root);

    public void Dispose()
    {
        try { Directory.Delete(Path.GetDirectoryName(_root)!, recursive: true); }
        catch (IOException) { }
    }

    private string Put(string relative, string content = "x")
    {
        var path = Path.Combine(_root, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content);
        return path;
    }

    [Fact]
    public void LoeschtBekannteDateienUndOrdner_UndDenLeerenDatenordner()
    {
        Put("einstellungen.json");
        Put("einstellungen.json.tmp");
        Put("systemabbilder.json.defekt");
        Put("uebernahme.json");
        Put("systemabbild.json");
        Put(Path.Combine("Sandbox", "laufend.json"));
        Put(Path.Combine("Sandbox", "Profile", "TEST-Profil.wsb"));
        Put(Path.Combine("Logs", "fehler-2026-12-14.log"));
        Put(Path.Combine("Systemabbild", "lauf1", "status.json"));

        var result = UserDataCleaner.Delete(_root);

        Assert.Equal(9, result.DeletedFiles);
        Assert.Empty(result.KeptDiskFiles);
        Assert.False(Directory.Exists(_root));
    }

    [Fact]
    public void Festplatten_Checkpoints_UndVmDateien_BleibenLiegen()
    {
        var disks = new[]
        {
            Put(Path.Combine("Systemabbild", "lauf1", "TEST.vhdx")),
            Put(Path.Combine("Sandbox", "Profile", "TEST.avhdx")),
            Put(Path.Combine("Logs", "TEST.vmcx")),
            Put("TEST.vhd"),
            Put(Path.Combine("Eigene", "TEST.iso")),
        };
        Put(Path.Combine("Systemabbild", "lauf1", "status.json"));

        var result = UserDataCleaner.Delete(_root);

        Assert.All(disks, d => Assert.True(File.Exists(d), d));
        Assert.Equal(disks.Order(StringComparer.OrdinalIgnoreCase), result.KeptDiskFiles);
        Assert.False(File.Exists(Path.Combine(_root, "Systemabbild", "lauf1", "status.json")));
    }

    [Fact]
    public void UnbekannteDateien_BleibenLiegen()
    {
        var foreign = Put("notizen.txt");
        var foreignInSandbox = Put(Path.Combine("Sandbox", "anderes.txt"));
        Put("einstellungen.json");

        UserDataCleaner.Delete(_root);

        Assert.True(File.Exists(foreign));
        Assert.True(File.Exists(foreignInSandbox));
    }

    [Fact]
    public void Verknuepfung_AufAnderenOrdner_WirdNichtVerfolgt()
    {
        var outside = Path.Combine(Path.GetDirectoryName(_root)!, "Ausserhalb");
        Directory.CreateDirectory(outside);
        var victim = Path.Combine(outside, "wichtig.wsb");
        File.WriteAllText(victim, "x");

        Directory.CreateDirectory(Path.Combine(_root, "Sandbox"));
        var link = Path.Combine(_root, "Sandbox", "Profile");
        try
        {
            Directory.CreateSymbolicLink(link, outside);
        }
        catch (IOException)
        {
            return;   // ohne Recht für symbolische Links (kein Entwicklermodus) nicht prüfbar
        }
        catch (UnauthorizedAccessException)
        {
            return;
        }

        UserDataCleaner.Delete(_root);

        Assert.True(File.Exists(victim));
    }

    [Fact]
    public void FehlenderOrdner_IstKeinFehler()
    {
        var result = UserDataCleaner.Delete(Path.Combine(_root, "gibt-es-nicht"));
        Assert.Equal(0, result.DeletedFiles);
    }
}
