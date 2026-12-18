using Isolarium.Core.Formatting;

namespace Isolarium.Tests.Core;

public class PathEllipsisTests
{
    // Breite = Zahl der Zeichen
    private static double Chars(string s) => s.Length;

    [Fact]
    public void PasstDerPfad_BleibtErUnveraendert()
    {
        Assert.Equal(@"C:\Tools\Isolarium", PathEllipsis.Shorten(@"C:\Tools\Isolarium", Chars, 18));
    }

    [Fact]
    public void ZuLang_WirdInDerMitteGekuerzt_AnfangUndEndeBleiben()
    {
        var path = @"C:\Users\User\AppData\Local\Temp\Isolarium-Manual\Shares\TEST-Projects";

        var shortened = PathEllipsis.Shorten(path, Chars, 42);

        Assert.Equal(@"C:\…\Isolarium-Manual\Shares\TEST-Projects", shortened);
        Assert.Equal(@"C:\…\Shares\TEST-Projects", PathEllipsis.Shorten(path, Chars, 41));
        Assert.StartsWith(@"C:\", shortened);
        Assert.EndsWith(@"\TEST-Projects", shortened);
    }

    [Fact]
    public void BehaeltSovieleLetzteOrdnerWiePassen()
    {
        var path = @"C:\a\bbbbbbbbbb\cccc\dddd";

        Assert.Equal(@"C:\…\cccc\dddd", PathEllipsis.Shorten(path, Chars, 14));
        Assert.Equal(@"C:\…\dddd", PathEllipsis.Shorten(path, Chars, 13));
    }

    [Fact]
    public void PasstNichtEinmalDerLetzteOrdner_WirdAmEndeGekuerzt_NieAmAnfang()
    {
        var path = @"C:\Users\User\Ein-sehr-langer-Ordnername-der-nicht-passt";

        var shortened = PathEllipsis.Shorten(path, Chars, 20);

        Assert.Equal(@"C:\Users\User\Ein-s…", shortened);
        Assert.True(shortened.Length <= 20);
    }

    [Fact]
    public void Netzwerkfreigabe_BehaeltServerUndFreigabe()
    {
        var path = @"\\server\daten\Projekte\2026\Dezember\Bericht";

        Assert.Equal(@"\\server\daten\…\Bericht", PathEllipsis.Shorten(path, Chars, 25));
    }

    [Fact]
    public void Umgebungsvariable_BleibtAmAnfang()
    {
        Assert.Equal(@"%LOCALAPPDATA%\…\Profile", PathEllipsis.Shorten(@"%LOCALAPPDATA%\Isolarium\Sandbox\Profile", Chars, 25));
    }

    [Fact]
    public void LaufwerkMitAbschliessendemTrenner()
    {
        Assert.Equal(@"D:\…\Ordner\", PathEllipsis.Shorten(@"D:\Daten\Sehr\Tief\Ordner\", Chars, 12));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void OhnePfad_LeererText(string? path)
    {
        Assert.Equal("", PathEllipsis.Shorten(path, Chars, 10));
    }

    [Fact]
    public void UnbegrenzteBreite_KeineKuerzung()
    {
        var path = @"C:\Users\User\AppData\Local\Temp\Isolarium-Manual\Shares\TEST-Projects";

        Assert.Equal(path, PathEllipsis.Shorten(path, Chars, double.PositiveInfinity));
    }

    [Fact]
    public void ArabischeOrdner_TrennerMitRichtungsmarken()
    {
        var path = @"C:\Temp\مجلدات مشتركة\TEST-المشاريع";

        Assert.Equal("C:\u200E\\\u200ETemp\u200E\\\u200Eمجلدات مشتركة\u200E\\\u200ETEST-المشاريع", PathEllipsis.KeepSegmentOrder(path));
    }

    [Fact]
    public void LateinischerPfad_Unveraendert()
    {
        var path = @"C:\Users\User\AppData\Local\Temp";

        Assert.Equal(path, PathEllipsis.KeepSegmentOrder(path));
    }
}
