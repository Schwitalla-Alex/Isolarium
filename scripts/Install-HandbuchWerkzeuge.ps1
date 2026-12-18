<#
.SYNOPSIS
    Installiert pandoc und LibreOffice für scripts\New-Handbuch.ps1 per Chocolatey – nur auf dem GitHub-Runner – und holt
    die Trennmuster (Install-HandbuchWoerterbuecher.ps1).
.DESCRIPTION
    Feste Versionen, damit das Handbuch beim Tag genauso aussieht wie im letzten Trockenlauf. Neue Versionen hier
    anheben (und vorher lokal mit denselben Versionen erzeugen). Bis zu drei Versuche, weil Downloads gelegentlich
    scheitern. Lokal stattdessen: winget install JohnMacFarlane.Pandoc und LibreOffice.
#>
param(
    [string]$PandocVersion = '3.14.0',
    [string]$LibreOfficeVersion = '26.8.3'
)
$ErrorActionPreference = 'Stop'

foreach ($package in @(@('pandoc', $PandocVersion), @('libreoffice-fresh', $LibreOfficeVersion))) {
    $ok = $false
    foreach ($try in 1..3) {
        choco install $package[0] --version $package[1] --no-progress -y
        if ($LASTEXITCODE -eq 0) { $ok = $true; break }
        Write-Warning "choco install $($package[0]) $($package[1]) fehlgeschlagen (Versuch $try von 3)"
        Start-Sleep -Seconds 30
    }
    if (-not $ok) { throw "$($package[0]) $($package[1]) ließ sich nicht installieren." }
}

# Trennmuster für die Silbentrennung (lokal genauso: scripts\Install-HandbuchWoerterbuecher.ps1)
& (Join-Path $PSScriptRoot 'Install-HandbuchWoerterbuecher.ps1')
