using System.IO;
using System.Xml.Linq;
using Xunit;

namespace Isolarium.Tests.Setup;

/// <summary>
/// App-Symbol: Isolarium.ico enthält alle Größen für Windows (Explorer, Taskleiste, Startmenü, „Apps“), und App sowie
/// Setup/Deinstallation binden es als ApplicationIcon ein. Prüft nur Dateien im Repository.
/// </summary>
public class AppIconTests
{
    private static readonly string IconPath = Path.Combine(RepositoryRoot.Path, "assets", "icon", "Isolarium.ico");

    [Fact]
    public void Ico_enthaelt_alle_Groessen_mit_32_Bit()
    {
        var bytes = File.ReadAllBytes(IconPath);
        Assert.Equal(0, BitConverter.ToInt16(bytes, 0));   // reserviert
        Assert.Equal(1, BitConverter.ToInt16(bytes, 2));   // Typ: Symbol
        int count = BitConverter.ToInt16(bytes, 4);

        var sizes = new List<int>();
        for (int i = 0; i < count; i++)
        {
            int e = 6 + i * 16;
            int size = bytes[e] == 0 ? 256 : bytes[e];
            Assert.Equal(32, BitConverter.ToInt16(bytes, e + 6));
            int length = BitConverter.ToInt32(bytes, e + 8), offset = BitConverter.ToInt32(bytes, e + 12);
            Assert.True(offset + length <= bytes.Length, $"Eintrag {size} px reicht über das Dateiende.");
            sizes.Add(size);
        }

        Assert.Equal(new[] { 16, 20, 24, 32, 40, 48, 64, 96, 128, 256 }, sizes.Order());
    }

    [Theory]
    [InlineData("Isolarium.App")]
    [InlineData("Isolarium.Setup")]
    public void Projekt_bindet_das_Symbol_ein(string project)
    {
        var dir = Path.Combine(RepositoryRoot.Path, "src", project);
        var value = XDocument.Load(Path.Combine(dir, project + ".csproj"))
            .Descendants("ApplicationIcon").Single().Value;

        Assert.Equal(Path.GetFullPath(IconPath), Path.GetFullPath(Path.Combine(dir, value)));
    }

    [Theory]
    [InlineData("isolarium-256.png", 256, 256)]
    [InlineData("isolarium-512.png", 512, 512)]
    [InlineData("isolarium-1024.png", 1024, 1024)]
    [InlineData("social-preview-1280x640.png", 1280, 640)]
    public void Png_Fassungen_haben_die_richtige_Groesse(string file, int width, int height)
    {
        var bytes = File.ReadAllBytes(Path.Combine(RepositoryRoot.Path, "assets", "icon", file));
        // PNG-Kopf: Breite und Höhe im IHDR-Block ab Byte 16, Big Endian
        int Read(int at) => bytes[at] << 24 | bytes[at + 1] << 16 | bytes[at + 2] << 8 | bytes[at + 3];
        Assert.Equal(width, Read(16));
        Assert.Equal(height, Read(20));
    }
}
