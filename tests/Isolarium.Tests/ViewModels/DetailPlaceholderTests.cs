using System.Reflection;
using System.Text.RegularExpressions;
using Isolarium.App.Features.HyperV.ViewModels;
using Isolarium.Core.Models;
using Isolarium.Tests.Localization;

namespace Isolarium.Tests.ViewModels;

/// <summary>
/// Details einer VM: Fehlt ein Wert, steht „–“ allein – nie als Rest in einem Satz wie „2 (– usage)“, „2 (Auslastung –)“
/// oder „Version –“. Ein Gedankenstrich zwischen zwei Werten („1 GB – 4 GB“) ist erlaubt.
/// </summary>
public class DetailPlaceholderTests
{
    private static readonly Regex Leftover = new(@"^–\s|\s–$|\(\s*–|–\s*\)");

    private static VirtualMachineInfo Off => new() { Id = Guid.NewGuid(), Name = "TEST-Aus", State = VmState.Off, Generation = 2, ProcessorCount = 2 };

    public static TheoryData<string, VmState> Cases()
    {
        var data = new TheoryData<string, VmState>();
        foreach (var culture in new[] { "de-DE", "en-US", "fr-FR", "pl-PL", "qps-ploc" })
            foreach (var state in new[] { VmState.Off, VmState.Saved, VmState.Paused, VmState.Running })
                data.Add(culture, state);
        return data;
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void KeinPlatzhalterImSatz(string culture, VmState state)
    {
        using var _ = new CultureScope(culture);
        var vm = new VmItemViewModel(Off with { State = state });
        var texts = typeof(VmItemViewModel).GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.PropertyType == typeof(string) && p.GetIndexParameters().Length == 0)
            .Select(p => (p.Name, Value: (string?)p.GetValue(vm)))
            .Where(t => t.Value is not null)
            .ToList();
        Assert.NotEmpty(texts);
        Assert.All(texts, t => Assert.False(Leftover.IsMatch(t.Value!), $"{t.Name} = „{t.Value}“"));
    }

    [Fact]
    public void Prozessoren_AusgeschaltetNurAnzahl_LaufendMitAuslastung()
    {
        using var _ = new CultureScope("en-US");
        Assert.Equal("2", new VmItemViewModel(Off).ProcessorText);
        Assert.Equal("2 (5% usage)", new VmItemViewModel(Off with { State = VmState.Running, CpuUsagePercent = 5 }).ProcessorText);
    }

    [Fact]
    public void Konfiguration_OhneVersionNurStrich()
    {
        using var _ = new CultureScope("de-DE");
        Assert.Equal("–", new VmItemViewModel(Off).ConfigurationText);
        Assert.Equal("Version 12.0", new VmItemViewModel(Off with { ConfigurationVersion = "12.0" }).ConfigurationText);
    }
}
