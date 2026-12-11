using System.IO;
using Isolarium.App.Services;

namespace Isolarium.Tests.Controls;

public sealed class TestFilePickerServiceTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "IsolariumPickerTest-" + Guid.NewGuid().ToString("N"));

    public TestFilePickerServiceTests() => Directory.CreateDirectory(_root);

    public void Dispose() => Directory.Delete(_root, recursive: true);

    [Fact]
    public void PfadUnterTemp_WirdGeliefert()
    {
        var file = Path.Combine(_root, "test.vbox");
        File.WriteAllText(file, "");
        var picker = new TestFilePickerService(file, _root, Path.GetTempPath());
        Assert.Equal(file, picker.PickFile("", "", null));
        Assert.Equal(_root, picker.PickFolder("", null));
    }

    [Theory]
    [InlineData(@"C:\Windows\notepad.exe")]
    [InlineData(@"..\..\Windows")]
    [InlineData("")]
    public void PfadAusserhalbVonTemp_GiltAlsAbgebrochen(string path)
    {
        var picker = new TestFilePickerService(path, path, _root);
        Assert.Null(picker.PickFile("", "", null));
        Assert.Null(picker.PickFolder("", null));
    }

    [Fact]
    public void FehlenderPfad_GiltAlsAbgebrochen()
    {
        var picker = new TestFilePickerService(Path.Combine(_root, "fehlt.vbox"), null, _root);
        Assert.Null(picker.PickFile("", "", null));
        Assert.Null(picker.PickFolder("", null));
    }
}
