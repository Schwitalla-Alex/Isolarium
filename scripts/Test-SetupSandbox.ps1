<#
.SYNOPSIS
    Prüft das Setup in der Windows Sandbox: Update von der Vorversion, beide Installationsarten, Wechsel,
    laufende Instanzen (eigene und eines anderen Benutzers), stille Installation, Deinstallation.

.DESCRIPTION
    Die Sandbox ist ein Wegwerf-Windows: Dort darf das Setup wirklich nach C:\Program Files und unter HKLM
    installieren. Auf dem Entwicklungsrechner selbst wird nichts installiert.

    Ablauf (Einzelheiten in SetupTest-Sandbox.ps1, das in der Sandbox läuft):
      1. Vorversion „nur für mich“ über die Oberfläche installieren
      2. Update bei laufender App → Code 10, nichts geändert
      3. Update auf die neue Version über die Oberfläche
      4. Zweites Setup gleichzeitig → Code 1618
      5. Wechsel auf „Für alle Benutzer“ über die Oberfläche, eigene Installation wird entfernt, Daten bleiben
      6. Still „nur für mich“ daneben mit --language, --no-desktop-shortcut und --log
      7. Ungültige Argumente → 87, --all-users ohne Administratorrechte → 740, Helfer mit Pfad → 87
      8. Isolarium läuft bei einem zweiten (lokalen TEST-)Benutzer → Update und Deinstallation Code 11
      9. Still --all-users (Reparatur), eigene still deinstallieren, „für alle“ über die Oberfläche deinstallieren,
         still neu und still entfernen; Absturzmeldungen im Ereignisprotokoll → Fehler

    Die Sandbox hat keine echte UAC-Abfrage (ihr Konto ist Administrator): Die Abfrage selbst und die Installation
    als Standardbenutzer prüft man von Hand in einer VM.

.PARAMETER SetupExe
    Zu prüfendes Setup. Ohne Angabe baut scripts\Publish-Release.ps1 eines (mit -ProbeVersion, falls angegeben).

.PARAMETER PreviousVersion
    Vorversion für den Update-Test; ihr Setup wird mit gh aus dem GitHub-Release geladen und per SHA256 geprüft.

.EXAMPLE
    .\scripts\Test-SetupSandbox.ps1 -ProbeVersion 0.3.0 -PreviousVersion 0.2.5
#>
param(
    [string]$SetupExe,
    [string]$ProbeVersion,
    [Parameter(Mandatory)][string]$PreviousVersion,
    [int]$TimeoutMinutes = 15
)
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
$work = Join-Path $env:TEMP 'Isolarium-SetupTest'
$in = Join-Path $work 'in'; $out = Join-Path $work 'out'

if (-not (Get-Command wsb -ErrorAction SilentlyContinue)) { throw 'Windows Sandbox (wsb.exe) fehlt.' }
if (@(wsb list 2>$null | Where-Object { $_ -match '^[0-9a-f-]{36}$' }).Count -gt 0) { throw 'Es läuft schon eine Windows Sandbox – bitte zuerst beenden.' }

if (Test-Path $work) { Remove-Item $work -Recurse -Force }
New-Item -ItemType Directory -Force $in, $out | Out-Null
try {
    if (-not $SetupExe) {
        Write-Host 'Setup bauen (scripts\Publish-Release.ps1) …'
        $publishArgs = @{ OutputDirectory = (Join-Path $work 'Paket') }
        if ($ProbeVersion) { $publishArgs.ProbeVersion = $ProbeVersion }
        & (Join-Path $PSScriptRoot 'Publish-Release.ps1') @publishArgs | Out-Host
        $SetupExe = Get-ChildItem (Join-Path $work 'Paket') -Filter 'Isolarium-*-Setup.exe' | Select-Object -First 1 -ExpandProperty FullName
    }
    Copy-Item (Resolve-Path $SetupExe) (Join-Path $in 'Isolarium-Neu-Setup.exe')

    Write-Host "Setup $PreviousVersion laden …"
    $old = "Isolarium-$PreviousVersion-Setup.exe"
    gh release download "v$PreviousVersion" -p $old -p "$old.sha256" -D $in --clobber
    if ($LASTEXITCODE -ne 0) { throw "Setup $PreviousVersion ließ sich nicht laden." }
    $hash = (Get-FileHash (Join-Path $in $old) -Algorithm SHA256).Hash
    if ((Get-Content (Join-Path $in "$old.sha256") -Raw) -notmatch $hash) { throw "Prüfsumme von $old stimmt nicht." }
    Move-Item (Join-Path $in $old) (Join-Path $in 'Isolarium-Alt-Setup.exe')

    # Mit BOM: Windows PowerShell 5.1 liest das Skript sonst als ANSI und scheitert an Umlauten und Gedankenstrichen
    $script = [IO.File]::ReadAllText((Join-Path $PSScriptRoot 'SetupTest-Sandbox.ps1'))
    [IO.File]::WriteAllText((Join-Path $in 'SetupTest-Sandbox.ps1'), $script, (New-Object Text.UTF8Encoding($true)))

    $wsbFile = Join-Path $work 'SetupTest.wsb'
    [IO.File]::WriteAllText($wsbFile, @"
<Configuration>
  <Networking>Disable</Networking>
  <ClipboardRedirection>Disable</ClipboardRedirection>
  <MappedFolders>
    <MappedFolder><HostFolder>$in</HostFolder><SandboxFolder>C:\SbTest\in</SandboxFolder><ReadOnly>true</ReadOnly></MappedFolder>
    <MappedFolder><HostFolder>$out</HostFolder><SandboxFolder>C:\SbTest\out</SandboxFolder><ReadOnly>false</ReadOnly></MappedFolder>
  </MappedFolders>
  <LogonCommand><Command>powershell.exe -NoProfile -ExecutionPolicy Bypass -WindowStyle Minimized -File C:\SbTest\in\SetupTest-Sandbox.ps1 -PreviousVersion $PreviousVersion</Command></LogonCommand>
</Configuration>
"@)
    Write-Host "Windows Sandbox starten (bis zu $TimeoutMinutes Minuten) …"
    Start-Process $wsbFile
    $deadline = (Get-Date).AddMinutes($TimeoutMinutes)
    while (-not (Test-Path "$out\fertig.txt") -and (Get-Date) -lt $deadline) { Start-Sleep -Seconds 10 }
} finally {
    foreach ($id in @(wsb list 2>$null) | Where-Object { $_ -match '^[0-9a-f-]{36}$' }) { wsb stop --id $id | Out-Null }
}

$result = if (Test-Path "$out\ergebnis.txt") { Get-Content "$out\ergebnis.txt" -Encoding UTF8 } else { @() }
$result | ForEach-Object { Write-Host $_ }
$failed = @($result | Where-Object { $_ -like 'FEHL*' })
if (-not (Test-Path "$out\fertig.txt")) { Write-Host 'FEHL Der Test in der Sandbox ist nicht fertig geworden.'; $failed += 'Zeit' }
Write-Host ''
if ($failed.Count -eq 0) { Write-Host 'Setup-Test bestanden.' -ForegroundColor Green; Remove-Item $work -Recurse -Force; exit 0 }
Write-Host "Setup-Test: $($failed.Count) Fehler. Protokolle: $out" -ForegroundColor Red
exit 1
