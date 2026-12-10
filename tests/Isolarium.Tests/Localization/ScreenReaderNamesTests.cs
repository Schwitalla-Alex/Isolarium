using Isolarium.App.Features.Help.ViewModels;
using Isolarium.App.Features.Migration.ViewModels;
using Isolarium.Core.Models;
using Isolarium.Core.Support;
using Isolarium.SystemImage;

namespace Isolarium.Tests.Localization;

/// <summary>
/// Einträge eines ItemsControl meldet WPF dem Screenreader über <see cref="object.ToString"/>. Ohne Überschreibung las
/// die Sprachausgabe Klassennamen („…ImportAdapterViewModel“) oder ganze Datensätze („VolumeChoice { Volume = … }“)
/// vor – aufgefallen bei der Oberflächenprüfung per UI Automation.
/// </summary>
public class ScreenReaderNamesTests
{
    [Fact]
    public void Zahlungsweg_MeldetSeinenNamen()
    {
        var tile = new DonationTile(DonationMethod.PayPal);
        Assert.Equal(tile.Name, tile.ToString());
    }

    [Fact]
    public void Netzwerkkarte_MeldetIhreBeschriftung()
    {
        var adapter = new ImportAdapterViewModel(new ImportAdapter(0, "TEST-Adapter", null, false), [], () => { });
        Assert.Equal(adapter.Label, adapter.ToString());
        Assert.Contains("TEST-Adapter", adapter.ToString());
    }

    [Fact]
    public void Volume_MeldetSeinenAnzeigenamen()
    {
        var volume = new VolumeChoice(new VolumeInfo { DriveLetter = "C:", Label = "Windows", FileSystem = "NTFS", CapacityBytes = 1L << 30 },
            VolumeRole.Windows, true, "TEST");
        Assert.Equal(volume.DisplayName, volume.ToString());
    }
}
