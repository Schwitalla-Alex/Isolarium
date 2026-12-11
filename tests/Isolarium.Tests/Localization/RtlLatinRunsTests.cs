namespace Isolarium.Tests.Localization;

/// <summary>Die Regeln von <see cref="RtlLatinRuns.Mark"/> an Beispielen (‹› steht für die LRM-Marke U+200E).</summary>
public class RtlLatinRunsTests
{
    [Theory]
    // Endung und Laufwerk: das neutrale Randzeichen gehört zum lateinischen Ausdruck
    [InlineData("كملف .wsb ويظهر", "كملف ‹›.wsb ويظهر")]
    [InlineData("إضافة (.wsb) …", "إضافة (‹›.wsb) …")]
    [InlineData("على C:\\ فقط", "على C:\\‹› فقط")]
    [InlineData("ملف .wsb، ثم", "ملف ‹›.wsb، ثم")]
    // Klammer zwischen lateinischen Wörtern: LRM hinter „)“
    [InlineData("تثبيت Disk2vhd (winget)", "تثبيت Disk2vhd (winget)‹›")]
    [InlineData("عبر «تثبيت QEMU (winget)»، أو", "عبر «تثبيت QEMU (winget)‹›»، أو")]
    [InlineData("أداة Disk2vhd (Sysinternals Suite).", "أداة Disk2vhd (Sysinternals Suite)‹›.")]
    // Klammer nach arabischem Text: beide Klammern laufen rechts nach links, keine Marke
    [InlineData("قرص جديد (VHDX)", "قرص جديد (VHDX)")]
    [InlineData("الجيل 2 (UEFI، موصى به)", "الجيل 2 (UEFI، موصى به)")]
    // Platzhalter und Auswahl bleiben unberührt, Auszeichnung ist eine Grenze
    [InlineData("الملف {path} (.vhdx)", "الملف {path} (‹›.vhdx)")]
    [InlineData("<b>Hyper-V</b> (winget)", "<b>Hyper-V</b> (winget)")]
    [InlineData("مثل Windows", "مثل Windows")]
    public void Mark_SetsTheMissingMarks(string text, string expected)
    {
        Assert.Equal(expected.Replace("‹›", "\u200E"), RtlLatinRuns.Mark(text));
    }

    [Fact]
    public void Mark_IsIdempotent()
    {
        var once = RtlLatinRuns.Mark("تثبيت Disk2vhd (winget) و .wsb");
        Assert.Equal(once, RtlLatinRuns.Mark(once));
    }
}
