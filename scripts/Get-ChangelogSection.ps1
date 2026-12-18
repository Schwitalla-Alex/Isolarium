<#
.SYNOPSIS
    Gibt den Abschnitt einer Version aus CHANGELOG.md aus (ohne die Überschrift „## [x.y.z] – Datum“).

.DESCRIPTION
    Der Abschnitt beginnt mit „## [<Version>]“ und reicht bis zur nächsten Überschrift „## [“. Fehlt er oder ist er leer,
    bricht das Skript ab – so entsteht kein Release ohne Text. Genutzt vom Workflow „Release“.
    Läuft mit Windows PowerShell 5.1 und PowerShell 7.

.EXAMPLE
    .\scripts\Get-ChangelogSection.ps1 -Version 0.1.0
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Version,
    [string]$Path
)

$ErrorActionPreference = 'Stop'
if (-not $Path) { $Path = Join-Path (Split-Path -Parent $PSScriptRoot) 'CHANGELOG.md' }
# Absolut machen: [IO.File] liest relative Pfade aus dem .NET-Arbeitsordner, nicht aus dem Ordner von PowerShell
$Path = (Resolve-Path -LiteralPath $Path).ProviderPath

$lines = [System.IO.File]::ReadAllLines($Path, [System.Text.Encoding]::UTF8)
$heading = '## [' + $Version + ']'
$start = -1
for ($i = 0; $i -lt $lines.Length; $i++) {
    if ($lines[$i].StartsWith($heading)) { $start = $i; break }
}
if ($start -lt 0) { throw "CHANGELOG.md enthält keinen Abschnitt '$heading'." }

$section = New-Object System.Collections.Generic.List[string]
for ($i = $start + 1; $i -lt $lines.Length; $i++) {
    if ($lines[$i].StartsWith('## [')) { break }
    $section.Add($lines[$i])
}
$text = ($section -join "`n").Trim()
if (-not $text) { throw "Der Abschnitt '$heading' in CHANGELOG.md ist leer." }
$text
