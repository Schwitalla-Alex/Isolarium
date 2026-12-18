using Isolarium.Core.Formatting;
using Isolarium.Core.Models;

namespace Isolarium.Tests.Core;

public class FormattingTests
{
    [Theory]
    [InlineData(0, "–")]
    [InlineData(512L * 1024 * 1024, "512\u00A0MB")]
    [InlineData(4L * 1024 * 1024 * 1024, "4,0\u00A0GB")]
    [InlineData(1536L * 1024 * 1024, "1,5\u00A0GB")]
    public void Bytes(long bytes, string expected) => Assert.Equal(expected, DisplayFormat.Bytes(bytes));

    /// <summary>Zahl und Einheit brechen in keiner Sprache um: dazwischen immer das geschützte Leerzeichen, nie ein normales.</summary>
    [Theory]
    [MemberData(nameof(AlleSprachen))]
    public void Bytes_ZahlUndEinheitMitGeschuetztemLeerzeichen(string culture)
    {
        using var _ = new Isolarium.Tests.Localization.CultureScope(culture);
        foreach (var bytes in new[] { 512L << 20, 4L << 30, 1L << 40 })
        {
            var text = DisplayFormat.Bytes(bytes);
            Assert.DoesNotContain(' ', text);
            Assert.Matches(@"^\S+\u00A0\S+$", text);   // Einheit der Sprache: ByteUnitsTests
        }
    }

    public static TheoryData<string> AlleSprachen()
    {
        var data = new TheoryData<string>();
        foreach (var c in Isolarium.Core.Localization.UiLanguage.AvailableCultures(AppContext.BaseDirectory, "Isolarium"))
            data.Add(c);
        return data;
    }

    [Fact]
    public void Uptime()
    {
        Assert.Equal("–", DisplayFormat.Uptime(TimeSpan.Zero));
        Assert.Equal("02:03:04", DisplayFormat.Uptime(new TimeSpan(2, 3, 4)));
        Assert.Equal("3 Tg. 02:03:04", DisplayFormat.Uptime(new TimeSpan(3, 2, 3, 4)));
    }

    [Fact]
    public void Englisch_FormatUndTexteDerOberflaechensprache()
    {
        using var scope = new Isolarium.Tests.Localization.CultureScope("en-US");
        Assert.Equal("4.0\u00A0GB", DisplayFormat.Bytes(4L * 1024 * 1024 * 1024));
        Assert.Equal("3 d 02:03:04", DisplayFormat.Uptime(new TimeSpan(3, 2, 3, 4)));
        Assert.Equal("Running", VmState.Running.ToDisplayText());
        Assert.Equal("LAN (External)", new VirtualSwitchInfo(Guid.Empty, "LAN", "External").DisplayName);
    }

    [Fact]
    public void Deutsch_ZustandUndSwitch()
    {
        Assert.Equal("Wird ausgeführt", VmState.Running.ToDisplayText());
        Assert.Equal("LAN (Extern)", new VirtualSwitchInfo(Guid.Empty, "LAN", "External").DisplayName);
        Assert.Equal("09.12.2026 10:35:00", DisplayFormat.DateTime(new DateTime(2026, 12, 9, 10, 35, 0)));
    }

    [Theory]
    [InlineData("Running", VmState.Running)]
    [InlineData("RunningCritical", VmState.Running)]
    [InlineData("off", VmState.Off)]
    [InlineData("FastSaved", VmState.Other)]
    [InlineData(null, VmState.Unknown)]
    public void VmStateParse(string? text, VmState expected) => Assert.Equal(expected, VmStateExtensions.Parse(text));

    [Fact]
    public void ErlaubteAktionenJeZustand()
    {
        Assert.True(VmState.Off.CanStart());
        Assert.True(VmState.Saved.CanStart());
        Assert.False(VmState.Running.CanStart());
        Assert.True(VmState.Running.CanShutDown());
        Assert.True(VmState.Paused.CanTurnOff());
        Assert.True(VmState.Paused.CanResume());
        Assert.False(VmState.Off.CanPause());
    }
}
