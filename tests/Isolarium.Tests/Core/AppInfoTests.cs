using System.IO;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Isolarium.Core;

namespace Isolarium.Tests.Core;

public class AppInfoTests
{
    [Fact]
    public void Version_ComesFromDirectoryBuildProps()
    {
        var props = XDocument.Load(Path.Combine(RepositoryRoot.Path, "Directory.Build.props"));
        var version = props.Descendants("Version").Single().Value;

        Assert.Equal(version, AppInfo.Version);
        Assert.Matches(@"^\d+\.\d+\.\d+$", AppInfo.Version);
        // AssemblyVersion und FileVersion müssen dazu passen (alle drei zusammen anheben)
        Assert.Equal(version + ".0", props.Descendants("AssemblyVersion").Single().Value);
        Assert.Equal(version + ".0", props.Descendants("FileVersion").Single().Value);
    }

    [Fact]
    public void FullVersion_IsVersion_WithOptionalShortHash()
    {
        Assert.StartsWith(AppInfo.Version, AppInfo.FullVersion);
        Assert.Matches(@"^\d+\.\d+\.\d+(\+[0-9a-f]{7})?$", AppInfo.FullVersion);
    }

    [Fact]
    public void Changelog_HasSectionForCurrentVersion()
    {
        var changelog = File.ReadAllText(Path.Combine(RepositoryRoot.Path, "CHANGELOG.md"));
        Assert.Contains("## [Unveröffentlicht]", changelog);
        Assert.Matches(new Regex(@"^## \[" + Regex.Escape(AppInfo.Version) + @"\] – \d{4}-\d{2}-\d{2}\r?$", RegexOptions.Multiline), changelog);   // \r: CI checkt mit CRLF aus
    }

    [Theory]
    [InlineData("de-DE", "de-DE")]
    [InlineData("fr", "fr")]
    [InlineData("", "unknown")]
    [InlineData(null, "unknown")]
    [InlineData("de&x=<script>", "dexscript")]
    public void TranslationIssueUrl_ContainsOnlyFilteredLanguageAndVersion(string? code, string expected)
    {
        var url = AppInfo.TranslationIssueUrl(code);

        Assert.StartsWith(AppInfo.RepositoryUrl + "/issues/new?template=translation.yml&labels=translation", url);
        Assert.Contains("&language=" + Uri.EscapeDataString(expected), url);
        Assert.Contains("&title=" + Uri.EscapeDataString("[" + expected + "] "), url);
        Assert.EndsWith("&version=" + Uri.EscapeDataString(AppInfo.FullVersion), url);
    }

    [Fact]
    public void TranslationTemplate_Exists_WithFieldsUsedInUrl()
    {
        var template = File.ReadAllText(Path.Combine(RepositoryRoot.Path, ".github", "ISSUE_TEMPLATE", "translation.yml"));
        Assert.Contains("id: language", template);
        Assert.Contains("id: version", template);
    }
}
