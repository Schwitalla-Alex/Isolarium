using System.IO;
using System.Xml.Linq;

namespace Isolarium.Tests.Localization;

/// <summary>
/// Markennamen aus mehreren Wörtern dürfen nicht umbrechen („Apple“ / „Pay“ auf zwei Zeilen im Dialog „Isolarium
/// unterstützen“): In allen Ressourcen stehen sie mit geschütztem Leerzeichen (U+00A0).
/// </summary>
public class BrandNameTests
{
    private static readonly string[] Brands = ["Google Pay", "Apple Pay"];

    public static IEnumerable<object[]> ResourceFiles() =>
        Directory.EnumerateFiles(Path.Combine(RepositoryRoot.Path, "src"), "*.resx", SearchOption.AllDirectories)
            .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}")
                && !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}"))
            .Select(f => new object[] { Path.GetRelativePath(RepositoryRoot.Path, f) });

    [Theory]
    [MemberData(nameof(ResourceFiles))]
    public void Markennamen_MitGeschuetztemLeerzeichen(string relativePath)
    {
        var values = XDocument.Load(Path.Combine(RepositoryRoot.Path, relativePath))
            .Descendants("data").Select(d => (Key: (string?)d.Attribute("name"), Value: (string?)d.Element("value") ?? ""));
        var problems = (from v in values
                        from brand in Brands
                        where v.Value.Contains(brand, StringComparison.Ordinal)
                        select $"{v.Key}: „{brand}“ mit normalem Leerzeichen").ToList();
        Assert.Empty(problems);
    }

    [Fact]
    public void KarteGooglePayApplePay_InJederSpracheGeschuetzt()
    {
        var files = Directory.EnumerateFiles(Path.Combine(RepositoryRoot.Path, "src", "Isolarium.App", "Resources"), "AppStrings*.resx").ToList();
        Assert.True(files.Count >= 25);
        foreach (var file in files)
        {
            var card = XDocument.Load(file).Descendants("data")
                .Single(d => (string?)d.Attribute("name") == "Support_Method_Card").Element("value")!.Value;
            Assert.Contains("Google\u00A0Pay", card);
            Assert.Contains("Apple\u00A0Pay", card);
        }
    }
}
