using Isolarium.App.Features.Help.ViewModels;
using Isolarium.Core.Support;

namespace Isolarium.Tests.Support;

public class SupportViewModelTests
{
    private sealed class FakeOpener(bool succeeds = true) : IExternalLinkOpener
    {
        public List<string> Opened { get; } = [];

        public bool OpenUrl(string url)
        {
            Opened.Add(url);
            return succeeds;
        }
    }

    private static SupportViewModel Create(FakeOpener? opener = null) => new(DonationOptions.Current, opener ?? new FakeOpener());

    [Fact]
    public void Starts_WithPayPalSelected_OnTheChoice()
    {
        var vm = Create();
        Assert.Equal(DonationMethod.PayPal, vm.Selected);
        Assert.True(vm.IsChoosing);
        Assert.True(vm.CanContinue);
        Assert.Equal([true, false, false, false], vm.Tiles.Select(t => t.IsSelected));
    }

    [Theory]
    [InlineData("Right", DonationMethod.KoFi)]
    [InlineData("Down", DonationMethod.KoFi)]
    [InlineData("Left", DonationMethod.Card)]
    [InlineData("Up", DonationMethod.Card)]
    [InlineData("End", DonationMethod.Card)]
    [InlineData("Home", DonationMethod.PayPal)]
    public void ArrowKeys_MoveWithWrapAround(string key, DonationMethod expected)
    {
        var vm = Create();
        Assert.True(vm.HandleKey(key));
        Assert.Equal(expected, vm.Selected);
        Assert.Single(vm.Tiles, t => t.IsSelected);
    }

    [Fact]
    public void CheckingATile_SelectsItsMethod_AndUnchecksTheOthers()
    {
        var vm = Create();
        vm.Tiles[2].IsSelected = true;

        Assert.Equal(DonationMethod.BankTransfer, vm.Selected);
        Assert.Equal([false, false, true, false], vm.Tiles.Select(t => t.IsSelected));
    }

    [Fact]
    public void OtherKeys_AreNotHandled()
    {
        Assert.False(Create().HandleKey("A"));
    }

    [Fact]
    public void Continue_OpensTheLink_OfTheSelectedMethod()
    {
        var opener = new FakeOpener();
        var vm = Create(opener);
        vm.Select(DonationMethod.KoFi);

        vm.Continue();

        Assert.Equal([DonationOptions.Current.KoFiUrl], opener.Opened);
        Assert.False(vm.OpenFailed);
        Assert.True(vm.IsChoosing);
    }

    [Fact]
    public void Continue_WhenTheBrowserFails_ShowsTheAddress_UntilAnotherTileIsChosen()
    {
        var vm = Create(new FakeOpener(succeeds: false));
        vm.Continue();
        Assert.True(vm.OpenFailed);
        Assert.Equal(DonationOptions.Current.PayPalUrl, vm.FailedUrl);

        vm.Select(DonationMethod.PayPal);
        Assert.True(vm.OpenFailed);

        vm.Select(DonationMethod.Card);
        Assert.False(vm.OpenFailed);
    }

    [Fact]
    public void BankTransfer_ShowsDetails_WithoutOpeningAnything_AndBackReturns()
    {
        var opener = new FakeOpener();
        var vm = Create(opener);
        vm.Select(DonationMethod.BankTransfer);

        vm.Continue();

        Assert.True(vm.IsShowingBank);
        Assert.Empty(opener.Opened);
        Assert.Equal("Spende Isolarium", vm.Bank!.Reference);

        vm.ReportCopy("iban", succeeded: true);
        Assert.Equal("iban", vm.CopiedField);
        vm.ReportCopy("holder", succeeded: false);
        Assert.Null(vm.CopiedField);
        Assert.True(vm.CopyFailed);

        vm.Back();
        Assert.True(vm.IsChoosing);
        Assert.Equal(DonationMethod.BankTransfer, vm.Selected);
    }

    [Fact]
    public void WithoutMethods_NothingIsSelected()
    {
        var vm = new SupportViewModel(DonationOptions.Empty, new FakeOpener());
        Assert.Null(vm.Selected);
        Assert.False(vm.CanContinue);
        Assert.False(vm.HandleKey("Right"));
    }

    [Fact]
    public void Tiles_HaveNamesAndFluentIcons()
    {
        foreach (var tile in Create().Tiles)
        {
            Assert.False(string.IsNullOrWhiteSpace(tile.Name));
            Assert.False(string.IsNullOrWhiteSpace(tile.Hint));
            Assert.InRange(tile.Glyph[0], '\uE000', '\uF8FF');
        }
    }
}
