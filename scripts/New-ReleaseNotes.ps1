<#
.SYNOPSIS
    Schreibt den Text des GitHub-Releases: Abschnitt der Version aus CHANGELOG.md plus Download-Teil mit Prüfsummen.

.DESCRIPTION
    Liest die Prüfsummen aus den .sha256-Dateien im Paketordner (von Publish-Release.ps1). Mit -VerifyFiles prüft es
    zusätzlich, dass alle Dateien des Releases vorhanden sind, ihre Prüfsummen stimmen und Isolarium-Setup.exe dieselbe
    Datei wie Isolarium-<Version>-Setup.exe ist. Mit -Handbook nennt der Text das Benutzerhandbuch
    (Isolarium-Handbuch-<Version>-de.pdf/.docx/.odt von scripts\New-Handbuch.ps1); die drei Dateien müssen dann vorliegen.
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
    [switch]$Handbook
)

$ErrorActionPreference = 'Stop'
$ArtifactsDirectory = (Resolve-Path -LiteralPath $ArtifactsDirectory).Path
if (-not $OutFile) { $OutFile = Join-Path $ArtifactsDirectory 'release-notes.md' }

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
$manual = "Isolarium-Handbuch-$Version-de"
if ($Handbook) {
    foreach ($ext in 'pdf', 'docx', 'odt') {
        $file = Join-Path $ArtifactsDirectory "$manual.$ext"
        if (-not (Test-Path -LiteralPath $file) -or (Get-Item -LiteralPath $file).Length -eq 0) { throw "Datei des Releases fehlt: $manual.$ext" }
    }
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
    $(if ($Handbook) { "- **$manual.pdf** – user manual (German), also as ``.docx`` for Word and ``.odt`` for LibreOffice." }),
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
