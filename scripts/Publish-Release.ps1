<#
.SYNOPSIS
    Baut das Release-Paket von Isolarium: self-contained für win-x64, als Ordner (kein Single-File), gepackt als
    Isolarium-<Version>-win-x64.zip mit SHA-256-Prüfsumme, dazu das Installationsprogramm
    Isolarium-<Version>-Setup.exe (eine Datei, mit Kopie Isolarium-Setup.exe), beide ebenfalls mit Prüfsumme.

.DESCRIPTION
    Dasselbe Skript nutzen der Workflow „Release“ und der lokale Probelauf. Nach dem Publish wird geprüft:
    Exe und .NET-Laufzeit vorhanden, jede Übersetzung (Satellitenassemblies) vorhanden, keine Pseudosprache,
    die eingebauten PowerShell-Module unter Modules\ und keine .pdb-Dateien. Schlägt eine Prüfung fehl, entsteht
    keine ZIP.

    Läuft mit Windows PowerShell 5.1 und PowerShell 7.

.PARAMETER OutputDirectory
    Zielordner für ZIP und Prüfsumme (Standard: artifacts im Repository). Der Ordner wird vorher geleert.

.PARAMETER ProbeVersion
    Nur für Probe-Builds (z. B. Update-Test 0.2.0 → 0.2.1 in der Windows Sandbox): baut mit dieser Versionsnummer statt
    der aus Directory.Build.props. Releases nie damit bauen – der Workflow ruft das Skript ohne diesen Parameter auf.

.EXAMPLE
    .\scripts\Publish-Release.ps1
    .\scripts\Publish-Release.ps1 -OutputDirectory "$env:TEMP\isolarium-release"
#>
[CmdletBinding()]
param(
    [string]$OutputDirectory,
    [ValidatePattern('^\d+\.\d+\.\d+$')]
    [string]$ProbeVersion
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

$root = Split-Path -Parent $PSScriptRoot
if (-not $OutputDirectory) { $OutputDirectory = Join-Path $root 'artifacts' }

# Version nur aus Directory.Build.props (einzige Quelle)
[xml]$props = Get-Content -Raw -Encoding UTF8 (Join-Path $root 'Directory.Build.props')
$version = $props.SelectSingleNode("/Project/PropertyGroup/Version").InnerText
if (-not $version) { throw 'Keine Version in Directory.Build.props gefunden.' }
$versionArgs = @()
if ($ProbeVersion) {
    Write-Warning "Probe-Build mit Version $ProbeVersion statt $version (Directory.Build.props) – nicht veröffentlichen."
    $version = $ProbeVersion
    $versionArgs = "-p:Version=$ProbeVersion", "-p:AssemblyVersion=$ProbeVersion.0", "-p:FileVersion=$ProbeVersion.0"
}

$name = "Isolarium-$version-win-x64"
if (Test-Path $OutputDirectory) { Remove-Item $OutputDirectory -Recurse -Force }
New-Item -ItemType Directory -Force $OutputDirectory | Out-Null
$OutputDirectory = (Resolve-Path $OutputDirectory).Path
$publishDir = Join-Path $OutputDirectory $name

Write-Host "Isolarium ${version}: Publish nach $publishDir"
& dotnet publish (Join-Path $root 'src\Isolarium.App\Isolarium.App.csproj') `
    -c Release -r win-x64 --self-contained true `
    '-p:PublishSingleFile=false' '-p:DebugType=none' '-p:DebugSymbols=false' `
    -o $publishDir -nologo @versionArgs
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

# Lizenz und Hinweise gehören zu jeder Weitergabe (Apache License 2.0, Abschnitt 4)
foreach ($file in 'LICENSE', 'NOTICE', 'THIRD-PARTY-NOTICES.md') {
    Copy-Item (Join-Path $root $file) (Join-Path $publishDir $file)
}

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

# ---------- Setup ----------
# 1. Paket (payload.zip): App-Ordner plus Deinstallationsprogramm Isolarium.Setup.exe. Das Setup wird dafür als Ordner
#    self-contained veröffentlicht und dazukopiert; es nutzt so die Laufzeit der App. Dateien, die beide mitbringen
#    (Laufzeit, Isolarium.Core.dll, Pakete), müssen byte-gleich sein – sonst bekäme die App fremde Fassungen.
$setupProject = Join-Path $root 'src\Isolarium.Setup\Isolarium.Setup.csproj'
$work = Join-Path $OutputDirectory 'setup-work'
$uninstallerDir = Join-Path $work 'uninstaller'
$payloadDir = Join-Path $work 'payload'
Write-Host 'Setup: Deinstallationsprogramm für das Paket'
& dotnet publish $setupProject -c Release -r win-x64 --self-contained true `
    '-p:PublishSingleFile=false' '-p:DebugType=none' '-p:DebugSymbols=false' `
    -o $uninstallerDir -nologo @versionArgs
if ($LASTEXITCODE -ne 0) { throw "dotnet publish (Deinstallationsprogramm) ist fehlgeschlagen (Exit-Code $LASTEXITCODE)." }

Copy-Item $publishDir $payloadDir -Recurse
$conflicts = New-Object System.Collections.Generic.List[string]
# EnumerateFiles liefert die Pfade in derselben Form wie $uninstallerDir (Get-ChildItem schriebe einen 8.3-Kurzpfad
# wie %TEMP% lang aus, dann stimmte der relative Pfad nicht).
foreach ($path in [System.IO.Directory]::EnumerateFiles($uninstallerDir, '*', [System.IO.SearchOption]::AllDirectories)) {
    $relative = $path.Substring($uninstallerDir.Length + 1)
    $target = Join-Path $payloadDir $relative
    if (Test-Path $target) {
        if ((Get-FileHash $target -Algorithm SHA256).Hash -ne (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash) {
            $conflicts.Add($relative)
        }
        continue
    }
    New-Item -ItemType Directory -Force (Split-Path -Parent $target) | Out-Null
    Copy-Item -LiteralPath $path $target
}
if ($conflicts.Count -gt 0) {
    $conflicts | ForEach-Object { Write-Host "  verschieden: $_" -ForegroundColor Red }
    throw "App und Deinstallationsprogramm bringen $($conflicts.Count) verschiedene Fassungen derselben Datei mit."
}
foreach ($required in 'Isolarium.exe', 'Isolarium.Setup.exe', 'Isolarium.Setup.dll', 'Isolarium.Setup.Core.dll') {
    if (-not (Test-Path (Join-Path $payloadDir $required))) { throw "Fehlt im Setup-Paket: $required" }
}
$payloadZip = Join-Path $work 'payload.zip'
[System.IO.Compression.ZipFile]::CreateFromDirectory($payloadDir, $payloadZip, [System.IO.Compression.CompressionLevel]::Optimal, $false)

# 2. Setup als eine Datei mit eigener Laufzeit und eingebettetem Paket
$setupOut = Join-Path $work 'setup'
Write-Host 'Setup: Einzeldatei mit eingebettetem Paket'
& dotnet publish $setupProject -c Release -r win-x64 --self-contained true `
    '-p:PublishSingleFile=true' '-p:IncludeNativeLibrariesForSelfExtract=true' '-p:EnableCompressionInSingleFile=true' `
    '-p:DebugType=none' '-p:DebugSymbols=false' "-p:PayloadZip=$payloadZip" `
    -o $setupOut -nologo @versionArgs
if ($LASTEXITCODE -ne 0) { throw "dotnet publish (Setup) ist fehlgeschlagen (Exit-Code $LASTEXITCODE)." }

$setupBuilt = Join-Path $setupOut 'Isolarium.Setup.exe'
$extra = @(Get-ChildItem $setupOut -File | Where-Object { $_.Name -ne 'Isolarium.Setup.exe' })
if ($extra.Count -gt 0) { throw "Das Setup ist keine einzelne Datei: $($extra.Name -join ', ')" }

# Zwei Namen: mit Versionsnummer (Archiv) und ohne (fester Download-Link auf „latest“)
$setupNames = "Isolarium-$version-Setup.exe", 'Isolarium-Setup.exe'
$setupHashes = @{}
foreach ($setupName in $setupNames) {
    $target = Join-Path $OutputDirectory $setupName
    Copy-Item $setupBuilt $target
    $setupHash = (Get-FileHash $target -Algorithm SHA256).Hash.ToLowerInvariant()
    [System.IO.File]::WriteAllText("$target.sha256", "$setupHash  $setupName`n", (New-Object System.Text.UTF8Encoding($false)))
    $setupHashes[$setupName] = $setupHash
}
Remove-Item $work -Recurse -Force

$setupMb = (Get-Item (Join-Path $OutputDirectory $setupNames[0])).Length / 1MB
Write-Host ("Fertig: {0} ({1:N1} MB, auch als {2})" -f $setupNames[0], $setupMb, $setupNames[1])
Write-Host "SHA256: $($setupHashes[$setupNames[0]])"

if ($env:GITHUB_OUTPUT) {
    Add-Content -Path $env:GITHUB_OUTPUT -Value "version=$version"
    Add-Content -Path $env:GITHUB_OUTPUT -Value "zip=$zip"
    Add-Content -Path $env:GITHUB_OUTPUT -Value "sha256=$zip.sha256"
    Add-Content -Path $env:GITHUB_OUTPUT -Value "setup=$(Join-Path $OutputDirectory $setupNames[0])"
}
