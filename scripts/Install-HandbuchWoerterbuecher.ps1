<#
.SYNOPSIS
    Holt die Trennmuster (Silbentrennung) für scripts\New-Handbuch.ps1 – lokal und auf dem GitHub-Runner gleich.

.DESCRIPTION
    Quelle ist das offizielle Quellarchiv der Wörterbücher von The Document Foundation in fester Version, passend zum
    LibreOffice aus Install-HandbuchWerkzeuge.ps1. Das Skript lädt es, prüft die SHA-256-Prüfsumme und entpackt nur die
    Trennmuster (hyph_*.dic) mit den Lizenz- und Hinweisdateien ihres Ordners nach
    artifacts\handbuch-woerterbuecher\<Version>\ (nicht versioniert). New-Handbuch.ps1 meldet sie nur im eigenen
    LibreOffice-Profil des Baus an; ein installiertes LibreOffice bleibt unverändert, Administratorrechte sind nicht nötig.

    Die Muster stehen unter freien Lizenzen (LGPL/MPL/GPL, je Sprache in den mitkopierten Dateien). Sie gehören nicht ins
    Repository und nicht ins Release.

.PARAMETER Force
    Neu laden, auch wenn die Muster dieser Version schon da sind.
#>
[CmdletBinding()]
param(
    [string]$Version = '26.8.3.1',
    [string]$Sha256 = '62652a9ff21dc04f76042c72034d6920db9b054d56b4fa72151d031daaa92164',
    [switch]$Force
)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$target = Join-Path $root "artifacts\handbuch-woerterbuecher\$Version"
if ((Test-Path (Join-Path $target 'fertig.txt')) -and -not $Force) {
    Write-Host "Trennmuster $Version schon vorhanden: $target"
    return
}

$minor = ($Version -split '\.')[0..2] -join '.'
$url = "https://download.documentfoundation.org/libreoffice/src/$minor/libreoffice-dictionaries-$Version.tar.xz"
$work = Join-Path ([IO.Path]::GetTempPath()) "Isolarium-Woerterbuecher-$Version"
if (Test-Path $work) { Remove-Item $work -Recurse -Force }
New-Item -ItemType Directory $work | Out-Null
try {
    $archive = Join-Path $work 'dictionaries.tar.xz'
    Write-Host "Lade $url"
    $ProgressPreference = 'SilentlyContinue'   # Fortschrittsanzeige macht Invoke-WebRequest in PowerShell 5.1 sehr langsam
    for ($try = 1; ; $try++) {
        try { Invoke-WebRequest -Uri $url -OutFile $archive -UseBasicParsing; break }
        catch { if ($try -ge 3) { throw }; Write-Warning "Download fehlgeschlagen (Versuch $try von 3): $($_.Exception.Message)"; Start-Sleep 10 }
    }
    $hash = (Get-FileHash $archive -Algorithm SHA256).Hash.ToLowerInvariant()
    if ($hash -ne $Sha256) { throw "Prüfsumme stimmt nicht: $hash (erwartet $Sha256)." }

    # tar aus Windows (bsdtar) kann .tar.xz; nur die Ordner der Wörterbücher
    $extract = Join-Path $work 'entpackt'
    New-Item -ItemType Directory $extract | Out-Null
    & "$env:WINDIR\System32\tar.exe" -xf $archive -C $extract
    if ($LASTEXITCODE) { throw "tar ist fehlgeschlagen (Code $LASTEXITCODE)." }
    $dictionaries = Get-ChildItem $extract -Directory -Recurse -Filter 'dictionaries' | Select-Object -First 1
    if (-not $dictionaries) { throw 'Ordner „dictionaries“ fehlt im Archiv.' }

    if (Test-Path $target) { Remove-Item $target -Recurse -Force }
    $count = 0
    foreach ($dir in Get-ChildItem $dictionaries.FullName -Directory) {
        # Manche Sprachen (fr) haben die Muster in einem Unterordner
        $patterns = @(Get-ChildItem $dir.FullName -Filter 'hyph_*.dic' -File -Recurse)
        if (-not $patterns) { continue }
        $dest = Join-Path $target $dir.Name
        New-Item -ItemType Directory $dest -Force | Out-Null
        foreach ($p in $patterns) {
            Copy-Item $p.FullName -Destination $dest
            # Lizenz und Herkunft der Muster mitnehmen
            Get-ChildItem $p.DirectoryName -File | Where-Object { $_.Name -match '^(README|COPYING|LICEN[CS]E|license|copyright)' } |
                Copy-Item -Destination $dest -Force
        }
        $count += $patterns.Count
    }
    if (-not $count) { throw 'Keine Trennmuster (hyph_*.dic) im Archiv gefunden.' }
    "Quelle: $url`nSHA-256: $Sha256" | Set-Content (Join-Path $target 'fertig.txt') -Encoding UTF8
    Write-Host "$count Trennmuster nach $target entpackt."
}
finally {
    Remove-Item $work -Recurse -Force -ErrorAction SilentlyContinue
}
