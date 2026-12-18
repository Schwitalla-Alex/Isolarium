<#
.SYNOPSIS
    Legt die Test-VM »TEST-Win11-EN« für den Test auf englischem Windows an (oder entfernt sie wieder).

.DESCRIPTION
    Englisches Windows 11 Enterprise Evaluation mit verschachtelter Virtualisierung, damit in der VM Hyper-V und die
    Windows Sandbox laufen. Ablauf und Prüfliste: docs\Test-Englisches-Windows.md.

    Werte (Standard):
      Name                 TEST-Win11-EN
      Generation           2, Secure Boot (Vorlage MicrosoftWindows), virtuelles TPM
      Prozessoren          4, ExposeVirtualizationExtensions (verschachtelte Virtualisierung)
      Arbeitsspeicher      8 GB fest (verschachtelte Virtualisierung verträgt keinen dynamischen Speicher)
      Festplatte           80 GB, dynamisch erweiterbar (belegt anfangs nur wenige GB)
      Netzwerk             »Default Switch« (nur verbunden, nie verändert), MAC-Spoofing an der Netzwerkkarte der VM
                           (nötig, damit innere VMs ins Netz kommen)
      Prüfpunkte           Standard-Prüfpunkte, automatische Prüfpunkte aus
      Startmedium          die angegebene ISO, als erstes Startgerät

    Sicherheit:
      - Nur Namen mit dem Präfix »TEST-«. Gibt es die VM oder die VHDX schon, bricht das Skript vor jeder Änderung ab.
      - Andere VMs, Platten, Prüfpunkte und Switches werden nicht angefasst; der Default Switch wird nur verbunden.
      - -Remove entfernt genau diese VM und ihre eine VHDX (nach Rückfrage, außer mit -Force).
      - Scheitert das Anlegen, wird entfernt, was das Skript bis dahin angelegt hat.

    Braucht Hyper-V und Administratorrechte oder die Gruppe »Hyper-V-Administratoren«.

.PARAMETER IsoPath
    Pfad zur ISO »Windows 11 Enterprise Evaluation, English (United States), 64-bit« vom Microsoft Evaluation Center.

.PARAMETER Remove
    Die Test-VM und ihre VHDX wieder entfernen.

.EXAMPLE
    .\scripts\New-TestVmEnglish.ps1 -IsoPath D:\ISO\Win11_Enterprise_Eval_EN-US.iso

.EXAMPLE
    .\scripts\New-TestVmEnglish.ps1 -Remove
#>
[CmdletBinding(SupportsShouldProcess)]
param(
    [string]$IsoPath,
    [string]$VmName = 'TEST-Win11-EN',
    [ValidateRange(2, 16)][int]$ProcessorCount = 4,
    [ValidateRange(4, 32)][int]$MemoryGB = 8,
    [ValidateRange(64, 256)][int]$DiskGB = 80,
    [string]$SwitchName = 'Default Switch',
    [string]$VhdFolder,
    [switch]$Remove,
    [switch]$Force
)

$ErrorActionPreference = 'Stop'
if ($VmName -notlike 'TEST-*') { throw "Der Name muss mit 'TEST-' beginnen (jetzt: '$VmName')." }
Get-VM | Out-Null   # wirft ohne Hyper-V oder ohne Rechte

if (-not $VhdFolder) { $VhdFolder = (Get-VMHost).VirtualHardDiskPath }
$vhd = Join-Path $VhdFolder "$VmName.vhdx"

# ------------------------------------------------------------------ Entfernen
if ($Remove) {
    $vm = Get-VM -Name $VmName -ErrorAction SilentlyContinue
    if (-not $vm) { Write-Host "Keine VM '$VmName' vorhanden."; return }
    $disks = @($vm.HardDrives | ForEach-Object Path)
    Write-Host "Entfernt werden: VM '$VmName' und $($disks.Count) Platte(n): $($disks -join ', ')"
    if (-not $Force -and (Read-Host 'Wirklich entfernen? (ja/nein)') -ne 'ja') { Write-Host 'Abgebrochen.'; return }
    if ($vm.State -ne 'Off') { Stop-VM -Name $VmName -TurnOff -Force }
    Remove-VM -Name $VmName -Force
    foreach ($d in $disks) { if ($d -and (Test-Path $d)) { Remove-Item $d -Force; Write-Host "Gelöscht: $d" } }
    Write-Host "VM '$VmName' entfernt."
    return
}

# ------------------------------------------------------------------ Vorbedingungen (vor jeder Änderung)
if (-not $IsoPath) { throw 'Bitte -IsoPath angeben (Windows 11 Enterprise Evaluation, English (United States), 64-bit).' }
if (-not (Test-Path $IsoPath -PathType Leaf)) { throw "ISO nicht gefunden: $IsoPath" }
$IsoPath = (Resolve-Path $IsoPath).Path
if (Get-VM -Name $VmName -ErrorAction SilentlyContinue) { throw "Es gibt schon eine VM '$VmName' – erst prüfen und ggf. mit -Remove entfernen." }
if (Test-Path $vhd) { throw "Die Platte gibt es schon: $vhd – bitte erst prüfen." }
if (-not (Get-VMSwitch -Name $SwitchName -ErrorAction SilentlyContinue)) { throw "Switch '$SwitchName' nicht gefunden." }

$os = Get-CimInstance Win32_OperatingSystem
$freeGB = [math]::Round($os.FreePhysicalMemory / 1MB, 1)
$drive = Get-PSDrive -Name ([IO.Path]::GetPathRoot($VhdFolder).Substring(0, 1))
$freeDiskGB = [math]::Round($drive.Free / 1GB, 1)

Write-Host ''
Write-Host "Test-VM '$VmName' – Werte:" -ForegroundColor Cyan
Write-Host "  Generation 2, Secure Boot (MicrosoftWindows), vTPM"
Write-Host "  $ProcessorCount Prozessoren, verschachtelte Virtualisierung"
Write-Host "  $MemoryGB GB Arbeitsspeicher fest   (frei jetzt: $freeGB GB)"
Write-Host "  $DiskGB GB VHDX dynamisch: $vhd   (frei auf dem Laufwerk: $freeDiskGB GB)"
Write-Host "  Netzwerk: '$SwitchName' (nur verbunden), MAC-Spoofing an"
Write-Host "  ISO: $IsoPath"
Write-Host ''
if ($freeGB -lt $MemoryGB + 2) { Write-Warning "Nur $freeGB GB frei – die VM braucht $MemoryGB GB fest, dazu Reserve für den Rechner." }
if ($freeDiskGB -lt 30) { Write-Warning "Nur $freeDiskGB GB frei auf dem Laufwerk – Windows 11 mit Hyper-V in der VM braucht etwa 25–30 GB." }
if (-not $Force -and -not $WhatIfPreference -and (Read-Host 'So anlegen? (ja/nein)') -ne 'ja') { Write-Host 'Abgebrochen.'; return }
if (-not $PSCmdlet.ShouldProcess($VmName, 'Test-VM anlegen')) { return }

# ------------------------------------------------------------------ Anlegen
$created = $false
try {
    New-VM -Name $VmName -Generation 2 -MemoryStartupBytes ([int64]$MemoryGB * 1GB) -NewVHDPath $vhd `
        -NewVHDSizeBytes ([int64]$DiskGB * 1GB) -SwitchName $SwitchName | Out-Null
    $created = $true
    Set-VMMemory -VMName $VmName -DynamicMemoryEnabled $false -StartupBytes ([int64]$MemoryGB * 1GB)
    Set-VMProcessor -VMName $VmName -Count $ProcessorCount -ExposeVirtualizationExtensions $true
    Get-VMNetworkAdapter -VMName $VmName | Set-VMNetworkAdapter -MacAddressSpoofing On
    Set-VMKeyProtector -VMName $VmName -NewLocalKeyProtector
    Enable-VMTPM -VMName $VmName
    $dvd = Add-VMDvdDrive -VMName $VmName -Path $IsoPath -Passthru
    Set-VMFirmware -VMName $VmName -EnableSecureBoot On -SecureBootTemplate MicrosoftWindows -FirstBootDevice $dvd
    Set-VM -Name $VmName -AutomaticCheckpointsEnabled $false -CheckpointType Standard -AutomaticStopAction ShutDown
}
catch {
    Write-Host "Anlegen gescheitert: $($_.Exception.Message)" -ForegroundColor Red
    if ($created) {
        Write-Host 'Entferne, was bis hierhin angelegt wurde …'
        Remove-VM -Name $VmName -Force -ErrorAction SilentlyContinue
        if (Test-Path $vhd) { Remove-Item $vhd -Force -ErrorAction SilentlyContinue }
    }
    exit 1
}

$vm = Get-VM -Name $VmName
Write-Host ''
Write-Host "VM '$VmName' angelegt (Zustand: $($vm.State))." -ForegroundColor Green
Write-Host '  Nächste Schritte: docs\Test-Englisches-Windows.md'
Write-Host "  Start und Verbindung: Isolarium oder 'vmconnect localhost $VmName'"
Write-Host "  Entfernen: .\scripts\New-TestVmEnglish.ps1 -Remove"
