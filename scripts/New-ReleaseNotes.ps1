<#
.SYNOPSIS
    Schreibt den Text des GitHub-Releases: Abschnitt der Version aus CHANGELOG.md plus Download-Teil mit Prüfsummen.

.DESCRIPTION
    Liest die Prüfsummen aus den .sha256-Dateien im Paketordner (von Publish-Release.ps1). Mit -VerifyFiles prüft es
    zusätzlich, dass alle Dateien des Releases vorhanden sind, ihre Prüfsummen stimmen und Isolarium-Setup.exe dieselbe
    Datei wie Isolarium-<Version>-Setup.exe ist. Mit -Handbook nennt der Text das Benutzerhandbuch von
    scripts\New-Handbuch.ps1: je Sprache Isolarium-Manual-<Sprache>.pdf und alle .docx/.odt in
    Isolarium-Manual-<Version>-docx-odt.zip. Die Sprachen sind die Ordner mit sprache.json unter docs\handbuch (oder
    -ManualLanguages); alle diese Dateien müssen dann vorliegen.
    Genutzt vom Workflow „Release“ (echtes Release) und von der CI (Trockenlauf bei jedem Push, ohne Veröffentlichung).
    Läuft mit Windows PowerShell 5.1 und PowerShell 7.

.EXAMPLE
    .\scripts\New-ReleaseNotes.ps1 -Version 0.2.0 -ArtifactsDirectory artifacts -VerifyFiles
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Version,
    [Parameter(Mandatory)][string]$ArtifactsDirectory,
    [string]$OutFile,
    [string]$ChangelogPath,
    [switch]$VerifyFiles,
    [switch]$Handbook,
    [string[]]$ManualLanguages
)

$ErrorActionPreference = 'Stop'
$ArtifactsDirectory = (Resolve-Path -LiteralPath $ArtifactsDirectory).Path
if (-not $OutFile) { $OutFile = Join-Path $ArtifactsDirectory 'release-notes.md' }
# Absolut machen (die Datei gibt es noch nicht): [IO.File] schreibt relative Pfade in den .NET-Arbeitsordner, nicht in
# den Ordner von PowerShell
$OutFile = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutFile)

$name = "Isolarium-$Version-win-x64.zip"
$setup = "Isolarium-$Version-Setup.exe"
$setupLatest = 'Isolarium-Setup.exe'

# Prüfsumme aus "<hash>  <datei>" (Format wie sha256sum); die genannte Datei muss passen.
function Read-Hash([string]$file) {
    $path = Join-Path $ArtifactsDirectory "$file.sha256"
    if (-not (Test-Path -LiteralPath $path)) { throw "Prüfsumme fehlt: $file.sha256" }
    $parts = ([System.IO.File]::ReadAllText($path)).Trim() -split '  ', 2
    if ($parts.Count -ne 2 -or $parts[0] -notmatch '^[0-9a-f]{64}$' -or $parts[1] -ne $file) {
        throw "Ungültige Prüfsummendatei $file.sha256: '$($parts -join '  ')'"
    }
    if ($VerifyFiles) {
        $target = Join-Path $ArtifactsDirectory $file
        if (-not (Test-Path -LiteralPath $target)) { throw "Datei des Releases fehlt: $file" }
        $actual = (Get-FileHash -LiteralPath $target -Algorithm SHA256).Hash.ToLowerInvariant()
        if ($actual -ne $parts[0]) { throw "Prüfsumme von $file stimmt nicht ($actual statt $($parts[0]))." }
    }
    return $parts[0]
}

$hash = Read-Hash $name
$setupHash = Read-Hash $setup
$latestHash = Read-Hash $setupLatest
$manualZip = "Isolarium-Manual-$Version-docx-odt.zip"
$manualLine = $null
if ($Handbook) {
    if (-not $ManualLanguages) {
        $book = Join-Path $PSScriptRoot '..\docs\handbuch'
        $ManualLanguages = @(Get-ChildItem $book -Directory | Where-Object { Test-Path (Join-Path $_.FullName 'sprache.json') } |
            ForEach-Object Name)
    }
    # „de,en“ (über -File kommt eine Liste als eine Zeichenkette an). Englisch zuerst (Sprache des Release-Texts), dann
    # Deutsch (Original), dann die übrigen.
    $ManualLanguages = @($ManualLanguages -split ',' | ForEach-Object { $_.Trim() } | Where-Object { $_ } | Sort-Object { switch ($_) { 'en' { 0 } 'de' { 1 } default { 2 } } }, { $_ })
    foreach ($file in @($ManualLanguages | ForEach-Object { "Isolarium-Manual-$_.pdf" }) + $manualZip) {
        $path = Join-Path $ArtifactsDirectory $file
        if (-not (Test-Path -LiteralPath $path) -or (Get-Item -LiteralPath $path).Length -eq 0) { throw "Datei des Releases fehlt: $file" }
    }
    $pdfs = $ManualLanguages | ForEach-Object {
        '{0} (**Isolarium-Manual-{1}.pdf**)' -f [System.Globalization.CultureInfo]::GetCultureInfo($_).EnglishName, $_
    }
    $manualLine = "- **User manual** (PDF): $($pdfs -join ', '). Editable ``.docx`` (Word) and ``.odt`` (LibreOffice) files of all languages: **$manualZip**."
}
if ($latestHash -ne $setupHash) { throw "$setupLatest ist nicht dieselbe Datei wie $setup." }

$changelogArgs = @{ Version = $Version }
if ($ChangelogPath) { $changelogArgs.Path = $ChangelogPath }
$notes = & (Join-Path $PSScriptRoot 'Get-ChangelogSection.ps1') @changelogArgs

# Hinweis: Ein Doppelpunkt direkt nach einer Variablen ("$setup:") wäre in PowerShell eine Bereichsangabe – daher ${…}.
$download = @(
    '',
    '---',
    '',
    '### Download',
    '',
    "- **$setup** (recommended) – installs Isolarium for your user account (no administrator rights), with Start menu entry and uninstall via Settings › Apps. Updates keep your settings. The same file is also available as **$setupLatest**.",
    "- **$name** – portable, self-contained for Windows 11 x64 (no .NET installation needed). Extract the ZIP and run ``Isolarium.exe``.",
    $manualLine,
    '- Requirements: Windows 11 Pro, Enterprise or Education with Hyper-V and/or Windows Sandbox enabled.',
    '- The executable is not code-signed; Windows SmartScreen may warn on first start (“More info” → “Run anyway”).',
    '',
    "SHA-256 ${setup}: ``$setupHash``",
    '',
    "SHA-256 ${name}: ``$hash``",
    '',
    '```powershell',
    "(Get-FileHash .\$setup -Algorithm SHA256).Hash -eq '$setupHash'   # True = file unchanged",
    "(Get-FileHash .\$name -Algorithm SHA256).Hash -eq '$hash'   # True = file unchanged",
    '```'
) | Where-Object { $null -ne $_ }   # ohne -Handbook fällt die Zeile zum Handbuch weg
$download = $download -join "`n"

[System.IO.File]::WriteAllText($OutFile, ($notes -join "`n") + "`n" + $download + "`n", (New-Object System.Text.UTF8Encoding($false)))
Write-Host "Release-Text: $OutFile"
