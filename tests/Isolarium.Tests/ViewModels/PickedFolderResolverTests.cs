using System.IO;
using Isolarium.App.Services;

namespace Isolarium.Tests.ViewModels;

public class PickedFolderResolverTests
{
    private static readonly DateTime Opened = new(2026, 12, 9, 10, 0, 0, DateTimeKind.Utc);

    private static PickedFolderResolver.Access Fs(params (string Path, DateTime Created)[] folders)
    {
        var all = folders.ToList();
        all.Add((@"C:\Temp\Ziel", Opened.AddDays(-30)));
        return new(
            p => all.Any(f => string.Equals(f.Path, p, StringComparison.OrdinalIgnoreCase)),
            parent => all.Where(f => string.Equals(Path.GetDirectoryName(f.Path), parent, StringComparison.OrdinalIgnoreCase)));
    }

    [Fact]
    public void VorhandenerOrdner_Unveraendert()
    {
        var result = PickedFolderResolver.Resolve(@"C:\Temp\Ziel", Opened, Fs());
        Assert.Equal(@"C:\Temp\Ziel", result.Folder);
    }

    [Fact]
    public void AlterNameNachUmbenennen_WirdNeuemOrdnerZugeordnet()
    {
        // Dialog lieferte „Neuer Ordner“, der Ordner heißt inzwischen „Test-A“.
        var fs = Fs((@"C:\Temp\Ziel\Alt", Opened.AddDays(-1)), (@"C:\Temp\Ziel\Test-A", Opened.AddSeconds(20)));
        var result = PickedFolderResolver.Resolve(@"C:\Temp\Ziel\Neuer Ordner", Opened, fs);
        Assert.Equal(@"C:\Temp\Ziel\Test-A", result.Folder);
        Assert.Null(result.Message);
    }

    [Theory]
    [InlineData("Neuer Ordner")]
    [InlineData("New folder")]
    [InlineData("Neuer Ordner (2)")]
    public void AlterOrdnerMitStandardnamen_NeuerOrdnerWirdGenommen(string defaultName)
    {
        // Ein alter „Neuer Ordner“ liegt schon da – der veraltete Pfad ist also gültig.
        var old = $@"C:\Temp\Ziel\{defaultName}";
        var fs = Fs((old, Opened.AddDays(-3)), (@"C:\Temp\Ziel\Test-E", Opened.AddSeconds(15)));
        var result = PickedFolderResolver.Resolve(old, Opened, fs);
        Assert.Equal(@"C:\Temp\Ziel\Test-E", result.Folder);
    }

    [Fact]
    public void AlterOrdnerMitStandardnamen_OhneNeuenOrdner_BleibtGewaehlt()
    {
        var old = @"C:\Temp\Ziel\Neuer Ordner";
        var fs = Fs((old, Opened.AddDays(-3)));
        Assert.Equal(old, PickedFolderResolver.Resolve(old, Opened, fs).Folder);
    }

    [Fact]
    public void AlterOrdnerMitStandardnamen_ZweiNeueOrdner_BleibtGewaehlt()
    {
        var old = @"C:\Temp\Ziel\Neuer Ordner";
        var fs = Fs((old, Opened.AddDays(-3)), (@"C:\Temp\Ziel\A", Opened.AddSeconds(5)), (@"C:\Temp\Ziel\B", Opened.AddSeconds(9)));
        Assert.Equal(old, PickedFolderResolver.Resolve(old, Opened, fs).Folder);
    }

    [Fact]
    public void AndererAlterOrdner_NichtUmgebogen()
    {
        // Nur der Standardname löst die Korrektur aus.
        var picked = @"C:\Temp\Ziel\Projekte";
        var fs = Fs((picked, Opened.AddDays(-3)), (@"C:\Temp\Ziel\Test-F", Opened.AddSeconds(15)));
        Assert.Equal(picked, PickedFolderResolver.Resolve(picked, Opened, fs).Folder);
    }

    [Fact]
    public void GeradeAngelegterNeuerOrdner_BleibtGewaehlt()
    {
        // „Neuer Ordner“ angelegt und nicht umbenannt – das ist der neue Ordner selbst.
        var picked = @"C:\Temp\Ziel\Neuer Ordner";
        var fs = Fs((picked, Opened.AddSeconds(10)));
        Assert.Equal(picked, PickedFolderResolver.Resolve(picked, Opened, fs).Folder);
    }

    [Fact]
    public void MehrereNeueOrdner_MeldungUndNeuerVersuchImElternordner()
    {
        var fs = Fs((@"C:\Temp\Ziel\A", Opened.AddSeconds(5)), (@"C:\Temp\Ziel\B", Opened.AddSeconds(9)));
        var result = PickedFolderResolver.Resolve(@"C:\Temp\Ziel\Neuer Ordner", Opened, fs);
        Assert.Null(result.Folder);
        Assert.Contains("umbenannt", result.Message);
        Assert.Equal(@"C:\Temp\Ziel", result.RetryFolder);
    }

    [Fact]
    public void KeinNeuerOrdner_Meldung()
    {
        var fs = Fs((@"C:\Temp\Ziel\Alt", Opened.AddDays(-1)));
        var result = PickedFolderResolver.Resolve(@"C:\Temp\Ziel\Neuer Ordner", Opened, fs);
        Assert.Null(result.Folder);
        Assert.NotNull(result.Message);
    }

    [Fact]
    public void ElternordnerFehlt_Meldung()
    {
        var result = PickedFolderResolver.Resolve(@"Z:\Weg\Neuer Ordner", Opened, Fs());
        Assert.Null(result.Folder);
        Assert.Null(result.RetryFolder);
        Assert.Contains("gibt es nicht", result.Message);
    }

    [Fact]
    public void LesefehlerImElternordner_Meldung()
    {
        var fs = new PickedFolderResolver.Access(p => p == @"C:\Temp\Ziel", _ => throw new UnauthorizedAccessException("verweigert"));
        var result = PickedFolderResolver.Resolve(@"C:\Temp\Ziel\Neuer Ordner", Opened, fs);
        Assert.Null(result.Folder);
        Assert.Contains("verweigert", result.Message);
    }
}
