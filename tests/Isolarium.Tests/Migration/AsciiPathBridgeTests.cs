using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using Isolarium.Migration;

namespace Isolarium.Tests.Migration;

/// <summary>
/// Pfadbrücke für qemu-img: Junctions mit ASCII-Namen in einem privaten Ordner je Lauf. Arbeitet nur in einem eigenen
/// Testordner unter %TEMP%; „darstellbar“ heißt hier „nur ASCII“, damit das Ergebnis nicht von der Codepage abhängt.
/// </summary>
public sealed class AsciiPathBridgeTests : IDisposable
{
    private static readonly Func<string, bool> AsciiOnly = s => s.All(c => c < 128);
    private readonly string _root = Path.Combine(Path.GetTempPath(), "IsolariumTests-Bridge-" + Guid.NewGuid().ToString("N")[..8]);
    private readonly string _base;

    public AsciiPathBridgeTests()
    {
        _base = Path.Combine(_root, "base");
        Directory.CreateDirectory(_root);
    }

    public void Dispose()
    {
        // Verknüpfungen zuerst lösen, damit das rekursive Löschen nie durch eine Junction läuft.
        foreach (var dir in Directory.Exists(_base) ? Directory.GetDirectories(_base, "*", SearchOption.AllDirectories) : [])
            if (Directory.Exists(dir) && AsciiPathBridge.IsReparsePoint(dir))
                AsciiPathBridge.RemoveJunction(dir);
        Directory.Delete(_root, recursive: true);
    }

    private AsciiPathBridge Bridge() => new([_base], AsciiOnly);

    private string Folder(string name)
    {
        var path = Path.Combine(_root, name);
        Directory.CreateDirectory(path);
        return path;
    }

    private static string WriteFile(string folder, string name, string content = "TEST")
    {
        var path = Path.Combine(folder, name);
        File.WriteAllText(path, content);
        return path;
    }

    [Fact]
    public void AsciiPfade_BleibenUnveraendert_OhneOrdnerJeLauf()
    {
        var source = WriteFile(Folder("quelle"), "disk.vdi");
        var target = Path.Combine(Folder("ziel"), "disk.vhdx");

        using var paths = Bridge().Prepare(source, target, DiskFormat.Vdi);

        Assert.Equal(source, paths.Source);
        Assert.Equal(target, paths.Target);
        Assert.Equal(target, paths.WrittenFile);
        Assert.False(Directory.Exists(_base));
    }

    [Theory]
    [InlineData("مجلد الاختبار", "الهدف")]
    [InlineData("测试文件夹", "目标")]
    [InlineData("テストフォルダー", "ターゲット")]
    [InlineData("Тестовая папка", "Цель")]
    public void NichtAsciiOrdner_QuelleUndZiel_UeberJunctionsErreichbar(string sourceName, string targetName)
    {
        var sourceFolder = Folder(sourceName);
        var source = WriteFile(sourceFolder, "disk.vdi", "QUELLE");
        var targetFolder = Folder(targetName);
        var target = Path.Combine(targetFolder, "disk.vhdx");

        using (var paths = Bridge().Prepare(source, target, DiskFormat.Vdi))
        {
            paths.Verify();
            Assert.True(AsciiOnly(paths.Source), paths.Source);
            Assert.True(AsciiOnly(paths.Target), paths.Target);
            Assert.Equal("QUELLE", File.ReadAllText(paths.Source));
            File.WriteAllText(paths.Target, "ZIEL");   // so schreibt qemu-img
            paths.Complete();
        }

        Assert.Equal("ZIEL", File.ReadAllText(target));
        Assert.Equal("QUELLE", File.ReadAllText(source));
        Assert.Empty(Directory.GetDirectories(_base));   // Ordner je Lauf weg
    }

    [Fact]
    public void NichtAsciiZieldatei_WirdUnterAsciiNamenGeschrieben_UndNachErfolgUmbenannt()
    {
        var source = WriteFile(Folder("quelle"), "disk.vdi");
        var target = Path.Combine(Folder("ziel"), "Привет.vhdx");

        using (var paths = Bridge().Prepare(source, target, DiskFormat.Vdi))
        {
            Assert.True(AsciiOnly(paths.Target));
            Assert.NotEqual(target, paths.WrittenFile);
            Assert.Equal(Path.GetDirectoryName(target), Path.GetDirectoryName(paths.WrittenFile));
            File.WriteAllText(paths.Target, "ZIEL");
            Assert.True(File.Exists(paths.WrittenFile));
            paths.Complete();
        }

        Assert.Equal("ZIEL", File.ReadAllText(target));
        Assert.Single(Directory.GetFiles(Path.GetDirectoryName(target)!));
    }

    [Fact]
    public void NichtAsciiQuelldatei_OhneKurzname_UeberHardlink_OriginalBleibt()
    {
        var source = WriteFile(Folder("quelle"), "диск.vdi", "QUELLE");
        var target = Path.Combine(Folder("ziel"), "disk.vhdx");

        using (var paths = Bridge().Prepare(source, target, DiskFormat.Vdi))
        {
            Assert.True(AsciiOnly(paths.Source));
            Assert.Equal("QUELLE", File.ReadAllText(paths.Source));
        }

        Assert.Equal("QUELLE", File.ReadAllText(source));
    }

    [Fact]
    public void Aufraeumen_LoeschtNieDieDatenHinterDenJunctions()
    {
        var sourceFolder = Folder("Quelle-ü-日本");
        var source = WriteFile(sourceFolder, "disk.vdi");
        WriteFile(sourceFolder, "andere.txt");
        Directory.CreateDirectory(Path.Combine(sourceFolder, "Unterordner"));
        var targetFolder = Folder("Ziel-日本");
        WriteFile(targetFolder, "vorhanden.txt");

        using (Bridge().Prepare(source, Path.Combine(targetFolder, "disk.vhdx"), DiskFormat.Vdi))
        {
        }

        Assert.True(File.Exists(source));
        Assert.True(File.Exists(Path.Combine(sourceFolder, "andere.txt")));
        Assert.True(Directory.Exists(Path.Combine(sourceFolder, "Unterordner")));
        Assert.True(File.Exists(Path.Combine(targetFolder, "vorhanden.txt")));
    }

    [Fact]
    public void Verify_JunctionUmgebogen_BrichtAb()
    {
        var source = WriteFile(Folder("Quelle-日本"), "disk.vdi");
        var other = Folder("anderer-Ordner");
        using var paths = Bridge().Prepare(source, Path.Combine(Folder("ziel"), "disk.vhdx"), DiskFormat.Vdi);
        var junction = Path.GetDirectoryName(paths.Source)!;
        Assert.True(AsciiPathBridge.IsReparsePoint(junction));

        AsciiPathBridge.RemoveJunction(junction);
        AsciiPathBridge.CreateJunction(junction, other);

        var ex = Assert.Throws<MigrationException>(paths.Verify);
        Assert.Contains(junction, ex.Message);
    }

    [Fact]
    public void Verify_JunctionDurchOrdnerErsetzt_BrichtAb()
    {
        var source = WriteFile(Folder("Quelle-日本"), "disk.vdi");
        using var paths = Bridge().Prepare(source, Path.Combine(Folder("ziel"), "disk.vhdx"), DiskFormat.Vdi);
        var junction = Path.GetDirectoryName(paths.Source)!;

        AsciiPathBridge.RemoveJunction(junction);
        Directory.CreateDirectory(junction);

        Assert.Throws<MigrationException>(paths.Verify);
    }

    [Fact]
    public void OrdnerJeLauf_NurFuerDenAktuellenBenutzer()
    {
        var source = WriteFile(Folder("Quelle-日本"), "disk.vdi");
        using var paths = Bridge().Prepare(source, Path.Combine(Folder("ziel"), "disk.vhdx"), DiskFormat.Vdi);
        var runFolder = Path.GetDirectoryName(Path.GetDirectoryName(paths.Source))!;
        Assert.StartsWith(AsciiPathBridge.RunFolderPrefix, Path.GetFileName(runFolder));

        var security = new DirectoryInfo(runFolder).GetAccessControl();
        using var identity = WindowsIdentity.GetCurrent();
        Assert.True(security.AreAccessRulesProtected);   // nichts geerbt (wichtig in %ProgramData%)
        var rules = security.GetAccessRules(includeExplicit: true, includeInherited: true, typeof(SecurityIdentifier))
            .Cast<FileSystemAccessRule>().ToList();
        Assert.NotEmpty(rules);
        Assert.All(rules, r => Assert.Equal(identity.User, r.IdentityReference));
    }

    [Fact]
    public void Abbruch_ZielteilWirdGenanntUndOrdnerJeLaufVerschwindet()
    {
        var source = WriteFile(Folder("quelle"), "disk.vdi");
        var target = Path.Combine(Folder("目标"), "目标.vhdx");

        string written;
        using (var paths = Bridge().Prepare(source, target, DiskFormat.Vdi))
        {
            written = paths.WrittenFile;
            File.WriteAllText(paths.Target, "HALB");
            // kein Complete(): Abbruch
        }

        Assert.False(File.Exists(target));
        Assert.True(File.Exists(written));   // DiskConversionRunner löscht sie (steht in „created“)
        Assert.Empty(Directory.GetDirectories(_base));
    }

    [Fact]
    public void LiegengebliebenerLauf_WirdBeimStartAufgeraeumt_DatenBleiben()
    {
        var sourceFolder = Folder("Quelle-日本");
        var source = WriteFile(sourceFolder, "disk.vdi");
        var run = Path.Combine(_base, AsciiPathBridge.RunFolderPrefix + "liegen");
        Directory.CreateDirectory(run);
        AsciiPathBridge.CreateJunction(Path.Combine(run, "s"), sourceFolder);
        File.WriteAllText(Path.Combine(run, "lock"), "");

        AsciiPathBridge.CleanupLeftovers([_base]);

        Assert.False(Directory.Exists(run));
        Assert.True(File.Exists(source));
    }

    [Fact]
    public void LaufenderLauf_WirdBeimAufraeumenNichtAngefasst()
    {
        var source = WriteFile(Folder("Quelle-日本"), "disk.vdi");
        using var paths = Bridge().Prepare(source, Path.Combine(Folder("ziel"), "disk.vhdx"), DiskFormat.Vdi);

        AsciiPathBridge.CleanupLeftovers([_base]);

        paths.Verify();
        Assert.True(File.Exists(paths.Source));
    }

    [Fact]
    public void OrdnerJeLauf_BeiNichtAsciiBasis_KurznameOderNaechsterKandidat()
    {
        var source = WriteFile(Folder("Quelle-日本"), "disk.vdi");
        var fallback = Path.Combine(_root, "ersatz");
        var bridge = new AsciiPathBridge([Path.Combine(_root, "Basis-日本"), fallback], AsciiOnly);

        using var paths = bridge.Prepare(source, Path.Combine(Folder("ziel"), "disk.vhdx"), DiskFormat.Vdi);

        // Kurzname der Basis (falls 8.3 an ist) oder der nächste Kandidat – nie ein Pfad mit Nicht-ASCII-Zeichen
        Assert.True(AsciiOnly(paths.Source), paths.Source);
        Assert.DoesNotContain("日本", paths.Source);
    }

    [Fact]
    public void AnsiPruefung_AsciiImmer_ChinesischNichtAufWesteuropaeischemWindows()
    {
        Assert.True(AsciiPathBridge.IsAnsiRepresentable(@"C:\Temp\disk.vdi"));
        if (System.Globalization.CultureInfo.CurrentCulture.TextInfo.ANSICodePage == 1252)
            Assert.False(AsciiPathBridge.IsAnsiRepresentable(@"C:\测试\disk.vdi"));
    }
}
