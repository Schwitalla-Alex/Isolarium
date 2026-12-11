<#
.SYNOPSIS
    Baut das Release-Paket von Isolarium: self-contained für win-x64, als Ordner (kein Single-File), gepackt als
    Isolarium-<Version>-win-x64.zip mit SHA-256-Prüfsumme.

.DESCRIPTION
    Dasselbe Skript nutzen der Workflow „Release“ und der lokale Probelauf. Nach dem Publish wird geprüft:
    Exe und .NET-Laufzeit vorhanden, jede Übersetzung (Satellitenassemblies) vorhanden, keine Pseudosprache,
    die eingebauten PowerShell-Module unter Modules\ und keine .pdb-Dateien. Schlägt eine Prüfung fehl, entsteht
    keine ZIP.

    Läuft mit Windows PowerShell 5.1 und PowerShell 7.

.PARAMETER OutputDirectory
    Zielordner für ZIP und Prüfsumme (Standard: artifacts im Repository). Der Ordner wird vorher geleert.

.EXAMPLE
    .\scripts\Publish-Release.ps1
    .\scripts\Publish-Release.ps1 -OutputDirectory "$env:TEMP\isolarium-release"
#>
[CmdletBinding()]
param(
    [string]$OutputDirectory
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

$root = Split-Path -Parent $PSScriptRoot
if (-not $OutputDirectory) { $OutputDirectory = Join-Path $root 'artifacts' }

# Version nur aus Directory.Build.props (einzige Quelle)
[xml]$props = Get-Content -Raw -Encoding UTF8 (Join-Path $root 'Directory.Build.props')
$version = $props.SelectSingleNode("/Project/PropertyGroup/Version").InnerText
if (-not $version) { throw 'Keine Version in Directory.Build.props gefunden.' }

$name = "Isolarium-$version-win-x64"
if (Test-Path $OutputDirectory) { Remove-Item $OutputDirectory -Recurse -Force }
New-Item -ItemType Directory -Force $OutputDirectory | Out-Null
$OutputDirectory = (Resolve-Path $OutputDirectory).Path
$publishDir = Join-Path $OutputDirectory $name

Write-Host "Isolarium ${version}: Publish nach $publishDir"
& dotnet publish (Join-Path $root 'src\Isolarium.App\Isolarium.App.csproj') `
    -c Release -r win-x64 --self-contained true `
    '-p:PublishSingleFile=false' '-p:DebugType=none' '-p:DebugSymbols=false' `
    -o $publishDir -nologo
if ($LASTEXITCODE -ne 0) { throw "dotnet publish ist fehlgeschlagen (Exit-Code $LASTEXITCODE)." }

# ---------- Prüfungen ----------
$errors = New-Object System.Collections.Generic.List[string]
function Test-Required([string]$relative) {
    if (-not (Test-Path (Join-Path $publishDir $relative))) { $errors.Add("Fehlt: $relative") }
}

Test-Required 'Isolarium.exe'
Test-Required 'hostfxr.dll'                                   # self-contained: Laufzeit liegt bei
Test-Required 'Microsoft.PowerShell.Commands.Diagnostics.dll' # Get-WinEvent
foreach ($module in 'Microsoft.PowerShell.Utility', 'Microsoft.PowerShell.Management', 'Microsoft.PowerShell.Diagnostics', 'Microsoft.PowerShell.Security') {
    Test-Required "Modules\$module\$module.psd1"
}

# Jede Übersetzung der App (AppStrings.<kultur>.resx) braucht ihre Satellitenassembly; Deutsch ist die neutrale Sprache.
$cultures = Get-ChildItem (Join-Path $root 'src\Isolarium.App\Resources') -Filter 'AppStrings.*.resx' |
    ForEach-Object { $_.Name -replace '^AppStrings\.(.+)\.resx$', '$1' } | Sort-Object
foreach ($culture in $cultures) { Test-Required "$culture\Isolarium.resources.dll" }

if (Test-Path (Join-Path $publishDir 'qps-ploc')) { $errors.Add('Die Pseudosprache qps-ploc darf nicht im Release sein.') }
$pdbs = @(Get-ChildItem $publishDir -Recurse -Filter '*.pdb')
if ($pdbs.Count -gt 0) { $errors.Add("Symboldateien im Paket: $($pdbs.Name -join ', ')") }

if ($errors.Count -gt 0) {
    $errors | ForEach-Object { Write-Host "  $_" -ForegroundColor Red }
    throw "Das Release-Paket ist unvollständig ($($errors.Count) Fehler)."
}
Write-Host "Prüfungen bestanden: $($cultures.Count + 1) Sprachen (Deutsch + $($cultures -join ', '))"

# ---------- ZIP und Prüfsumme ----------
$zip = Join-Path $OutputDirectory "$name.zip"
Add-Type -AssemblyName System.IO.Compression.FileSystem
[System.IO.Compression.ZipFile]::CreateFromDirectory($publishDir, $zip, [System.IO.Compression.CompressionLevel]::Optimal, $true)

$hash = (Get-FileHash $zip -Algorithm SHA256).Hash.ToLowerInvariant()
# Format wie sha256sum: "<hash>  <datei>"
[System.IO.File]::WriteAllText("$zip.sha256", "$hash  $name.zip`n", (New-Object System.Text.UTF8Encoding($false)))

$sizeMb = (Get-Item $zip).Length / 1MB
Write-Host ("Fertig: {0} ({1:N1} MB)" -f $zip, $sizeMb)
Write-Host "SHA256: $hash"

if ($env:GITHUB_OUTPUT) {
    Add-Content -Path $env:GITHUB_OUTPUT -Value "version=$version"
    Add-Content -Path $env:GITHUB_OUTPUT -Value "zip=$zip"
    Add-Content -Path $env:GITHUB_OUTPUT -Value "sha256=$zip.sha256"
}
