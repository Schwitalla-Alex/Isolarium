using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Isolarium.Tests.Localization;

/// <summary>
/// Release-Text und Paketprüfungen: scripts\New-ReleaseNotes.ps1 läuft hier wirklich (Windows PowerShell 5.1) mit
/// kleinen Testdateien in %TEMP%. So fällt ein Fehler im Skript schon beim Testen auf, nicht erst beim Tag – v0.2.0
/// scheiterte zuerst an einem Parserfehler im Release-Text. Die CI führt zusätzlich den ganzen Trockenlauf aus.
/// </summary>
public sealed class ReleaseDryRunTests : IDisposable
{
    private const string Version = "9.9.9";
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "IsolariumTests-" + Guid.NewGuid().ToString("N"));
    private readonly string _changelog;

    public ReleaseDryRunTests()
    {
        Directory.CreateDirectory(_dir);
        _changelog = Path.Combine(_dir, "CHANGELOG.md");
        File.WriteAllText(_changelog,
            "# Änderungen\n\n## [Unveröffentlicht]\n\n## [9.9.9] – 2026-12-14\n\nTestfassung „mit Anführungszeichen“.\n\n### Neu\n- Etwas Neues.\n\n## [0.1.0] – 2026-12-11\n\nAlt.\n",
            new UTF8Encoding(true));
    }

    public void Dispose()
    {
        if (Directory.Exists(_dir))
            Directory.Delete(_dir, recursive: true);
    }

    private string AddFile(string name, byte[] content, bool writeHash = true)
    {
        File.WriteAllBytes(Path.Combine(_dir, name), content);
        var hash = Convert.ToHexStringLower(SHA256.HashData(content));
        if (writeHash)
            File.WriteAllText(Path.Combine(_dir, name + ".sha256"), $"{hash}  {name}\n", new UTF8Encoding(false));
        return hash;
    }

    private (int ExitCode, string Error) Run(params string[] extra)
    {
        var script = Path.Combine(RepositoryRoot.Path, "scripts", "New-ReleaseNotes.ps1");
        var powershell = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "WindowsPowerShell", "v1.0", "powershell.exe");
        var info = new ProcessStartInfo(powershell)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        // Das eingebettete PowerShell 7 anderer Tests ändert PSModulePath dieses Prozesses; geerbt lädt Windows
        // PowerShell sonst Module von PowerShell 7 und kennt z. B. Get-FileHash nicht.
        info.Environment.Remove("PSModulePath");
        foreach (var argument in (string[])["-NoLogo", "-NoProfile", "-NonInteractive", "-ExecutionPolicy", "Bypass", "-File", script,
                     "-Version", Version, "-ArtifactsDirectory", _dir, "-ChangelogPath", _changelog, "-VerifyFiles", ..extra])
            info.ArgumentList.Add(argument);
        using var process = Process.Start(info)!;
        var output = process.StandardOutput.ReadToEndAsync();
        var error = process.StandardError.ReadToEndAsync();
        Assert.True(process.WaitForExit(TimeSpan.FromSeconds(60)), "Skript hängt");
        return (process.ExitCode, error.Result + output.Result);
    }

    private string Notes => File.ReadAllText(Path.Combine(_dir, "release-notes.md"));

    [Fact]
    public void ReleaseText_EnthaeltChangelogDownloadsUndPruefsummen()
    {
        var zip = AddFile($"Isolarium-{Version}-win-x64.zip", [1, 2, 3]);
        var setup = AddFile($"Isolarium-{Version}-Setup.exe", [4, 5, 6]);
        AddFile("Isolarium-Setup.exe", [4, 5, 6]);

        var (code, error) = Run();

        Assert.True(code == 0, error);
        var notes = Notes;
        Assert.StartsWith("Testfassung „mit Anführungszeichen“.", notes);
        Assert.Contains("### Neu", notes);
        Assert.DoesNotContain("## [0.1.0]", notes);
        Assert.Contains($"SHA-256 Isolarium-{Version}-Setup.exe: `{setup}`", notes);
        Assert.Contains($"SHA-256 Isolarium-{Version}-win-x64.zip: `{zip}`", notes);
        Assert.Contains($"(Get-FileHash .\\Isolarium-{Version}-Setup.exe -Algorithm SHA256).Hash -eq '{setup}'", notes);
        Assert.Contains("“More info” → “Run anyway”", notes);
        Assert.DoesNotContain("Handbuch", notes);   // nur mit -Handbook
    }

    [Fact]
    public void MitHandbuch_NenntDasHandbuch()
    {
        AddFile($"Isolarium-{Version}-win-x64.zip", [1, 2, 3]);
        AddFile($"Isolarium-{Version}-Setup.exe", [4, 5, 6]);
        AddFile("Isolarium-Setup.exe", [4, 5, 6]);
        foreach (var lang in new[] { "de", "en" })
            AddFile($"Isolarium-Manual-{lang}.pdf", [1], writeHash: false);
        AddFile($"Isolarium-Manual-{Version}-docx-odt.zip", [1], writeHash: false);

        var (code, error) = Run("-Handbook", "-ManualLanguages", "de,en");

        Assert.True(code == 0, error);
        Assert.Contains("- **User manual** (PDF): English (**Isolarium-Manual-en.pdf**), German (**Isolarium-Manual-de.pdf**). "
                        + $"Editable `.docx` (Word) and `.odt` (LibreOffice) files of all languages: **Isolarium-Manual-{Version}-docx-odt.zip**.", Notes);
    }

    [Fact]
    public void MitHandbuch_OhneSprachangabe_NimmtDieSprachenDesRepositorys()
    {
        AddFile($"Isolarium-{Version}-win-x64.zip", [1, 2, 3]);
        AddFile($"Isolarium-{Version}-Setup.exe", [4, 5, 6]);
        AddFile("Isolarium-Setup.exe", [4, 5, 6]);
        var languages = Directory.GetDirectories(Path.Combine(RepositoryRoot.Path, "docs", "handbuch"))
            .Where(d => File.Exists(Path.Combine(d, "sprache.json"))).Select(Path.GetFileName).ToList();
        foreach (var lang in languages)
            AddFile($"Isolarium-Manual-{lang}.pdf", [1], writeHash: false);
        AddFile($"Isolarium-Manual-{Version}-docx-odt.zip", [1], writeHash: false);

        var (code, error) = Run("-Handbook");

        Assert.True(code == 0, error);
        foreach (var lang in languages)
            Assert.Contains($"(**Isolarium-Manual-{lang}.pdf**)", Notes);
    }

    [Fact]
    public void MitHandbuch_FehlendeDatei_BrichtAb()
    {
        AddFile($"Isolarium-{Version}-win-x64.zip", [1, 2, 3]);
        AddFile($"Isolarium-{Version}-Setup.exe", [4, 5, 6]);
        AddFile("Isolarium-Setup.exe", [4, 5, 6]);
        AddFile("Isolarium-Manual-de.pdf", [1], writeHash: false);
        AddFile($"Isolarium-Manual-{Version}-docx-odt.zip", [1], writeHash: false);

        var (code, error) = Run("-Handbook", "-ManualLanguages", "de,en");

        Assert.NotEqual(0, code);
        Assert.True(error.Contains("Isolarium-Manual-en.pdf"), error);
    }

    [Fact]
    public void SetupOhneVersion_AndereDatei_BrichtAb()
    {
        AddFile($"Isolarium-{Version}-win-x64.zip", [1, 2, 3]);
        AddFile($"Isolarium-{Version}-Setup.exe", [4, 5, 6]);
        AddFile("Isolarium-Setup.exe", [7, 8, 9]);

        var (code, error) = Run();

        Assert.NotEqual(0, code);
        Assert.True(error.Contains("Isolarium-Setup.exe"), error);
    }

    [Fact]
    public void PruefsummeStimmtNicht_BrichtAb()
    {
        AddFile($"Isolarium-{Version}-win-x64.zip", [1, 2, 3]);
        AddFile($"Isolarium-{Version}-Setup.exe", [4, 5, 6]);
        AddFile("Isolarium-Setup.exe", [4, 5, 6]);
        File.WriteAllBytes(Path.Combine(_dir, $"Isolarium-{Version}-win-x64.zip"), [1, 2, 3, 4]);

        var (code, error) = Run();

        Assert.NotEqual(0, code);
        Assert.True(error.Contains("stimmt nicht"), error);
    }

    [Fact]
    public void PruefsummeFehlt_BrichtAb()
    {
        AddFile($"Isolarium-{Version}-win-x64.zip", [1, 2, 3], writeHash: false);
        AddFile($"Isolarium-{Version}-Setup.exe", [4, 5, 6]);
        AddFile("Isolarium-Setup.exe", [4, 5, 6]);

        var (code, error) = Run();

        Assert.NotEqual(0, code);
        Assert.True(error.Contains("fehlt"), error);
    }

    /// <summary>Release und CI nutzen dieselben Skripte; die CI baut das Paket bei jedem Push probeweise.</summary>
    [Fact]
    public void Workflows_NutzenDieselbenReleaseSkripte()
    {
        var workflows = Path.Combine(RepositoryRoot.Path, ".github", "workflows");
        var release = File.ReadAllText(Path.Combine(workflows, "release.yml"));
        var ci = File.ReadAllText(Path.Combine(workflows, "ci.yml"));

        Assert.Contains("./scripts/New-ReleaseNotes.ps1", release);
        Assert.Contains("-VerifyFiles", release);
        Assert.DoesNotContain("SHA-256 $", release);   // Release-Text nicht mehr im Workflow selbst
        Assert.Contains("./scripts/New-Handbuch.ps1", release);   // Handbuch hängt am Release
        Assert.Contains("$handbook.Handbook = $true", release);   // nur wenn das Handbuch gebaut wurde
        Assert.Contains("steps.handbuch.outputs.bauen == 'true'", ci);   // Handbuch nur bei Änderungen daran
        Assert.Contains("--latest", release);                                  // neue Releases ausdrücklich als Latest
        foreach (var workflow in new[] { release, ci })
        {
            Assert.Contains("./scripts/Install-HandbuchWerkzeuge.ps1", workflow);
            Assert.DoesNotContain("choco install", workflow);   // Versionen stehen nur im Skript
        }
        var install = File.ReadAllText(Path.Combine(RepositoryRoot.Path, "scripts", "Install-HandbuchWerkzeuge.ps1"));
        Assert.Matches(@"PandocVersion = '\d+\.\d+\.\d+'", install);       // feste Versionen
        Assert.Matches(@"LibreOfficeVersion = '\d+\.\d+\.\d+'", install);
        Assert.Contains("--version", install);
        Assert.Contains("manuals=(release/Isolarium-Manual-*.pdf)", release);
        Assert.Contains("release/Isolarium-Manual-$VERSION-docx-odt.zip", release);
        Assert.Contains("artifacts/Isolarium-Manual-*", ci);
        Assert.DoesNotContain("Isolarium-Handbuch-", release + ci);   // alter Dateiname
        Assert.Contains("continue-on-error: true", release);   // Handbuch darf das Release nicht verhindern
        Assert.DoesNotContain("continue-on-error", ci);        // im Trockenlauf dagegen streng

        Assert.Contains("release-dry-run:", ci);
        Assert.Contains("./scripts/Publish-Release.ps1", ci);
        Assert.Contains("./scripts/New-ReleaseNotes.ps1", ci);
        Assert.Contains("./scripts/New-Handbuch.ps1", ci);
        Assert.DoesNotContain("gh release", ci);           // Trockenlauf veröffentlicht nichts
        Assert.DoesNotContain("contents: write", ci);
    }
}
