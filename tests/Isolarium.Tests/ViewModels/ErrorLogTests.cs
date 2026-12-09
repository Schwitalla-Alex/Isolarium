using System.IO;
using Isolarium.App.Services;

namespace Isolarium.Tests.ViewModels;

public sealed class ErrorLogTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "Isolarium-Test-Logs-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_folder))
            Directory.Delete(_folder, recursive: true);
    }

    private static Exception Thrown()
    {
        try
        {
            throw new InvalidOperationException("Testfehler", new IOException("innen"));
        }
        catch (Exception ex)
        {
            return ex;
        }
    }

    [Fact]
    public void Schreibt_TagesdateiMitQuelleUndStapel()
    {
        var log = new ErrorLog(_folder, () => new DateTime(2026, 12, 9, 10, 35, 0));
        var file = log.Write("Hintergrund-Thread", Thrown());

        Assert.Equal(Path.Combine(_folder, "fehler-2026-12-09.log"), file);
        var text = File.ReadAllText(file!);
        Assert.Contains("2026-12-09 10:35:00", text);
        Assert.Contains("Hintergrund-Thread", text);
        Assert.Contains("Testfehler", text);
        Assert.Contains("innen", text);
        Assert.Contains(nameof(Thrown), text); // Stapelverfolgung
    }

    [Fact]
    public void ZweiFehler_WerdenAngehaengt()
    {
        var log = new ErrorLog(_folder);
        var file = log.Write("A", Thrown());
        log.Write("B", Thrown());
        Assert.Equal(2, File.ReadAllText(file!).Split("=====").Length - 1);
    }

    [Fact]
    public void OrdnerNichtBeschreibbar_GibtNullStattAusnahme()
    {
        // Eine Datei an der Stelle des Ordners verhindert das Anlegen.
        Directory.CreateDirectory(Path.GetDirectoryName(_folder)!);
        File.WriteAllText(_folder, "");
        try
        {
            Assert.Null(new ErrorLog(_folder).Write("X", Thrown()));
        }
        finally
        {
            File.Delete(_folder);
        }
    }

    [Fact]
    public void DeleteOld_LoeschtNurAlteDateien()
    {
        Directory.CreateDirectory(_folder);
        var old = Path.Combine(_folder, "fehler-2026-10-01.log");
        var recent = Path.Combine(_folder, "fehler-2026-12-08.log");
        File.WriteAllText(old, "alt");
        File.WriteAllText(recent, "neu");
        File.SetLastWriteTime(old, new DateTime(2026, 10, 1));
        File.SetLastWriteTime(recent, new DateTime(2026, 12, 8));

        new ErrorLog(_folder, () => new DateTime(2026, 12, 9)).DeleteOld();

        Assert.False(File.Exists(old));
        Assert.True(File.Exists(recent));
    }

    [Fact]
    public void Benutzermeldung_NenntDateiUndBeenden()
    {
        var text = ErrorLog.UserMessage(Thrown(), @"C:\Logs\fehler.log", mustExit: true);
        Assert.Contains("innen", text); // eigentliche Ursache
        Assert.Contains(@"C:\Logs\fehler.log", text);
        Assert.Contains("beendet", text);

        Assert.DoesNotContain("beendet", ErrorLog.UserMessage(Thrown(), null, mustExit: false));
    }
}
