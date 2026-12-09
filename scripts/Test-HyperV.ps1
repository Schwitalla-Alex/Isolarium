<#
.SYNOPSIS
    Prueft, wie weit Hyper-V (und Windows Sandbox) auf diesem Rechner einsatzbereit ist.

.DESCRIPTION
    Das Skript ist rein lesend und aendert nichts am System.
    Geprueft werden: Windows-Edition, Hardware (Virtualisierung, SLAT, RAM),
    Windows-Features, Hypervisor-Start, Dienste, PowerShell-Modul,
    Hyper-V-Konfiguration (Switches, Pfade), Gruppenmitgliedschaft und Windows Sandbox.

    Fuer die vollstaendige Pruefung als Administrator ausfuehren.

.PARAMETER BerichtPfad
    Optional: Pfad zu einer CSV-Datei, in die das Ergebnis geschrieben wird.

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File .\Test-HyperV.ps1

.EXAMPLE
    .\Test-HyperV.ps1 -BerichtPfad C:\Temp\HyperV-Check.csv
#>

[CmdletBinding()]
param(
    [string]$BerichtPfad
)

$ErrorActionPreference = 'Continue'
$ergebnisse = New-Object System.Collections.Generic.List[object]

#region Hilfsfunktionen

function Write-Abschnitt {
    param([string]$Titel)
    Write-Host ''
    Write-Host "== $Titel ==" -ForegroundColor Cyan
}

function Add-Ergebnis {
    param(
        [string]$Bereich,
        [string]$Pruefung,
        [ValidateSet('OK', 'Warnung', 'Fehler', 'Info')]
        [string]$Status,
        [string]$Details,
        [string]$Massnahme = ''
    )

    $ergebnisse.Add([pscustomobject]@{
        Bereich   = $Bereich
        Pruefung  = $Pruefung
        Status    = $Status
        Details   = $Details
        Massnahme = $Massnahme
    })

    switch ($Status) {
        'OK'      { $farbe = 'Green';  $symbol = '[ OK ]' }
        'Warnung' { $farbe = 'Yellow'; $symbol = '[WARN]' }
        'Fehler'  { $farbe = 'Red';    $symbol = '[FEHL]' }
        default   { $farbe = 'Gray';   $symbol = '[INFO]' }
    }

    Write-Host ('{0} {1,-40} {2}' -f $symbol, $Pruefung, $Details) -ForegroundColor $farbe
    if ($Massnahme -and $Status -ne 'OK') {
        Write-Host ('       -> {0}' -f $Massnahme) -ForegroundColor DarkGray
    }
}

#endregion

Write-Host ''
Write-Host 'Hyper-V / Windows Sandbox - Bereitschaftspruefung' -ForegroundColor White
Write-Host ('Rechner: {0}   Zeit: {1:dd.MM.yyyy HH:mm}' -f $env:COMPUTERNAME, (Get-Date)) -ForegroundColor DarkGray

#region 1. Rechte

Write-Abschnitt 'Rechte'

$identitaet = [Security.Principal.WindowsIdentity]::GetCurrent()
$prinzipal  = New-Object Security.Principal.WindowsPrincipal($identitaet)
$istAdmin   = $prinzipal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)

if ($istAdmin) {
    Add-Ergebnis 'Rechte' 'Administratorrechte' 'OK' 'Skript laeuft als Administrator'
} else {
    Add-Ergebnis 'Rechte' 'Administratorrechte' 'Warnung' 'Kein Administrator - einige Pruefungen werden uebersprungen' `
        'PowerShell mit "Als Administrator ausfuehren" starten'
}

# Gruppe "Hyper-V-Administratoren" (sprachunabhaengig ueber die SID)
$hvAdminSid = 'S-1-5-32-578'
$istHvAdmin = $identitaet.Groups | Where-Object { $_.Value -eq $hvAdminSid }
if ($istHvAdmin) {
    Add-Ergebnis 'Rechte' 'Gruppe Hyper-V-Administratoren' 'OK' 'Benutzer ist Mitglied'
} elseif ($istAdmin) {
    Add-Ergebnis 'Rechte' 'Gruppe Hyper-V-Administratoren' 'Info' 'Nicht Mitglied - als Administrator aber nicht noetig' `
        'Fuer VM-Verwaltung ohne Adminrechte: Benutzer in die Gruppe aufnehmen (danach neu anmelden)'
} else {
    Add-Ergebnis 'Rechte' 'Gruppe Hyper-V-Administratoren' 'Warnung' 'Nicht Mitglied - VMs koennen nicht verwaltet werden' `
        'Benutzer in die Gruppe "Hyper-V-Administratoren" aufnehmen und neu anmelden'
}

#endregion

#region 2. Betriebssystem

Write-Abschnitt 'Betriebssystem'

$os      = Get-CimInstance Win32_OperatingSystem
$regNT   = Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion'
$edition = $regNT.EditionID
$build   = [int]$os.BuildNumber
$version = $regNT.DisplayVersion

Add-Ergebnis 'Betriebssystem' 'Windows-Version' 'Info' ('{0} ({1}, Build {2})' -f $os.Caption, $version, $build)

if ($os.ProductType -ne 1) {
    Add-Ergebnis 'Betriebssystem' 'Edition' 'Info' "Server-Betriebssystem ($edition)" `
        'Auf Servern wird Hyper-V als Rolle installiert: Install-WindowsFeature Hyper-V -IncludeManagementTools'
} elseif ($edition -match '^Core') {
    Add-Ergebnis 'Betriebssystem' 'Edition' 'Fehler' "Windows Home ($edition) - Hyper-V und Sandbox nicht verfuegbar" `
        'Upgrade auf Windows Pro, Enterprise oder Education noetig'
} else {
    Add-Ergebnis 'Betriebssystem' 'Edition' 'OK' "$edition - Hyper-V wird unterstuetzt"
}

if ([Environment]::Is64BitOperatingSystem) {
    Add-Ergebnis 'Betriebssystem' '64-Bit-System' 'OK' 'Ja'
} else {
    Add-Ergebnis 'Betriebssystem' '64-Bit-System' 'Fehler' 'Nein - Hyper-V benoetigt 64-Bit-Windows'
}

#endregion

#region 3. Hardware

Write-Abschnitt 'Hardware'

$cs  = Get-CimInstance Win32_ComputerSystem
$cpu = Get-CimInstance Win32_Processor | Select-Object -First 1

Add-Ergebnis 'Hardware' 'Prozessor' 'Info' ('{0} ({1} logische Kerne)' -f $cpu.Name.Trim(), $cpu.NumberOfLogicalProcessors)

if ($cs.HypervisorPresent) {
    # Laeuft bereits ein Hypervisor, meldet Windows die CPU-Flags nicht mehr korrekt -
    # die Hardware ist dann aber nachweislich geeignet.
    Add-Ergebnis 'Hardware' 'Hypervisor aktiv' 'OK' 'Ein Hypervisor laeuft bereits - Hardware ist geeignet'
} else {
    Add-Ergebnis 'Hardware' 'Hypervisor aktiv' 'Info' 'Derzeit laeuft kein Hypervisor - pruefe CPU-Funktionen'

    if ($cpu.VMMonitorModeExtensions) {
        Add-Ergebnis 'Hardware' 'Virtualisierungserweiterung (VT-x/AMD-V)' 'OK' 'Vorhanden'
    } else {
        Add-Ergebnis 'Hardware' 'Virtualisierungserweiterung (VT-x/AMD-V)' 'Fehler' 'Nicht vorhanden' `
            'Prozessor unterstuetzt keine Virtualisierung'
    }

    if ($cpu.VirtualizationFirmwareEnabled) {
        Add-Ergebnis 'Hardware' 'Virtualisierung im BIOS/UEFI' 'OK' 'Aktiviert'
    } else {
        Add-Ergebnis 'Hardware' 'Virtualisierung im BIOS/UEFI' 'Fehler' 'Deaktiviert' `
            'Im BIOS/UEFI "Intel VT-x" bzw. "AMD SVM" einschalten'
    }

    if ($cpu.SecondLevelAddressTranslationExtensions) {
        Add-Ergebnis 'Hardware' 'SLAT (EPT/RVI)' 'OK' 'Vorhanden'
    } else {
        Add-Ergebnis 'Hardware' 'SLAT (EPT/RVI)' 'Fehler' 'Nicht vorhanden - fuer Hyper-V unter Windows 10/11 Pflicht'
    }

    if ($os.DataExecutionPrevention_Available) {
        Add-Ergebnis 'Hardware' 'Datenausfuehrungsverhinderung (DEP)' 'OK' 'Verfuegbar'
    } else {
        Add-Ergebnis 'Hardware' 'Datenausfuehrungsverhinderung (DEP)' 'Fehler' 'Nicht verfuegbar' `
            'Im BIOS/UEFI "XD/NX-Bit" bzw. "Execute Disable" aktivieren'
    }
}

$ramGB = [math]::Round($cs.TotalPhysicalMemory / 1GB, 1)
if ($ramGB -lt 4) {
    Add-Ergebnis 'Hardware' 'Arbeitsspeicher' 'Fehler' "$ramGB GB - mindestens 4 GB erforderlich"
} elseif ($ramGB -lt 8) {
    Add-Ergebnis 'Hardware' 'Arbeitsspeicher' 'Warnung' "$ramGB GB - funktioniert, fuer VMs aber knapp" `
        '8 GB oder mehr empfohlen'
} else {
    Add-Ergebnis 'Hardware' 'Arbeitsspeicher' 'OK' "$ramGB GB"
}

$systemLaufwerk = Get-CimInstance Win32_LogicalDisk -Filter "DeviceID='$($env:SystemDrive)'"
$freiGB = [math]::Round($systemLaufwerk.FreeSpace / 1GB, 1)
if ($freiGB -lt 20) {
    Add-Ergebnis 'Hardware' "Freier Speicher $($env:SystemDrive)" 'Warnung' "$freiGB GB frei" `
        'Fuer VMs werden schnell 20-60 GB pro Maschine benoetigt'
} else {
    Add-Ergebnis 'Hardware' "Freier Speicher $($env:SystemDrive)" 'OK' "$freiGB GB frei"
}

#endregion

#region 4. Windows-Features

Write-Abschnitt 'Windows-Features'

$features = [ordered]@{
    'Microsoft-Hyper-V'                       = 'Hyper-V (gesamt)'
    'Microsoft-Hyper-V-Hypervisor'            = 'Hyper-V-Hypervisor'
    'Microsoft-Hyper-V-Services'              = 'Hyper-V-Dienste'
    'Microsoft-Hyper-V-Management-PowerShell' = 'Hyper-V-PowerShell-Modul'
    'Microsoft-Hyper-V-Management-Clients'    = 'Hyper-V-Manager (GUI)'
    'Containers-DisposableClientVM'           = 'Windows Sandbox'
    'VirtualMachinePlatform'                  = 'VM-Plattform (WSL2 u. a.)'
}

$neustartNoetig = $false
$hvGesamtFehlt  = $false

if (-not $istAdmin) {
    Add-Ergebnis 'Features' 'Feature-Pruefung' 'Warnung' 'Uebersprungen - benoetigt Administratorrechte'
} else {
    foreach ($name in $features.Keys) {
        $anzeige = $features[$name]
        $feature = $null
        try {
            $feature = Get-WindowsOptionalFeature -Online -FeatureName $name -ErrorAction Stop
        } catch {
            $feature = $null
        }

        if (-not $feature) {
            Add-Ergebnis 'Features' $anzeige 'Info' "Nicht verfuegbar in dieser Edition ($name)"
            continue
        }

        $befehl = "Enable-WindowsOptionalFeature -Online -FeatureName $name -All"

        switch ([string]$feature.State) {
            'Enabled' {
                Add-Ergebnis 'Features' $anzeige 'OK' 'Aktiviert'
            }
            'EnablePending' {
                $neustartNoetig = $true
                Add-Ergebnis 'Features' $anzeige 'Warnung' 'Aktiviert, wartet auf Neustart' 'Rechner neu starten'
            }
            'DisablePending' {
                $neustartNoetig = $true
                Add-Ergebnis 'Features' $anzeige 'Warnung' 'Wird nach Neustart deaktiviert' $befehl
            }
            default {
                if ($name -eq 'VirtualMachinePlatform') {
                    Add-Ergebnis 'Features' $anzeige 'Info' "Nicht aktiviert ($($feature.State)) - fuer Hyper-V nicht noetig"
                } elseif ($name -eq 'Containers-DisposableClientVM') {
                    Add-Ergebnis 'Features' $anzeige 'Warnung' "Nicht aktiviert ($($feature.State))" $befehl
                } elseif ($name -eq 'Microsoft-Hyper-V') {
                    $hvGesamtFehlt = $true
                    Add-Ergebnis 'Features' $anzeige 'Fehler' "Nicht aktiviert ($($feature.State))" "$befehl  (aktiviert alle Teilfunktionen, danach Neustart)"
                } elseif ($hvGesamtFehlt) {
                    Add-Ergebnis 'Features' $anzeige 'Info' 'Nicht aktiviert - wird mit "Hyper-V (gesamt)" mit aktiviert'
                } else {
                    Add-Ergebnis 'Features' $anzeige 'Fehler' "Nicht aktiviert ($($feature.State))" $befehl
                }
            }
        }
    }
}

#endregion

#region 5. Hypervisor-Start (BCD)

Write-Abschnitt 'Hypervisor-Start'

if (-not $istAdmin) {
    Add-Ergebnis 'Boot' 'hypervisorlaunchtype' 'Warnung' 'Uebersprungen - benoetigt Administratorrechte'
} else {
    $bcd = & bcdedit /enum '{current}' 2>$null
    $zeile = $bcd | Where-Object { $_ -match '^\s*hypervisorlaunchtype' }
    if (-not $zeile) {
        Add-Ergebnis 'Boot' 'hypervisorlaunchtype' 'Info' 'Nicht gesetzt (wird beim Aktivieren von Hyper-V eingetragen)'
    } elseif ($zeile -match '\b(Off|Aus)\b') {
        Add-Ergebnis 'Boot' 'hypervisorlaunchtype' 'Fehler' 'Off - Hypervisor wird beim Booten nicht gestartet' `
            'bcdedit /set hypervisorlaunchtype auto  (danach Neustart)'
    } else {
        Add-Ergebnis 'Boot' 'hypervisorlaunchtype' 'OK' (($zeile -replace '^\s*hypervisorlaunchtype\s*', '').Trim())
    }
}

#endregion

#region 6. Dienste

Write-Abschnitt 'Dienste'

$dienste = [ordered]@{
    'vmms'      = 'Hyper-V-VM-Verwaltung'
    'vmcompute' = 'Hyper-V-Hostcomputedienst (Sandbox)'
}

foreach ($dienstName in $dienste.Keys) {
    $dienst = Get-Service -Name $dienstName -ErrorAction SilentlyContinue
    if (-not $dienst -and $hvGesamtFehlt -and $dienstName -eq 'vmms') {
        Add-Ergebnis 'Dienste' $dienste[$dienstName] 'Info' 'Nicht installiert - kommt mit "Hyper-V (gesamt)"'
    } elseif (-not $dienst) {
        Add-Ergebnis 'Dienste' $dienste[$dienstName] 'Warnung' "Dienst '$dienstName' nicht installiert - Hyper-V ist nicht aktiviert" `
            'Enable-WindowsOptionalFeature -Online -FeatureName Microsoft-Hyper-V -All  (als Administrator, danach Neustart)'
    } elseif ($dienst.Status -eq 'Running') {
        Add-Ergebnis 'Dienste' $dienste[$dienstName] 'OK' 'Laeuft'
    } else {
        Add-Ergebnis 'Dienste' $dienste[$dienstName] 'Warnung' "Status: $($dienst.Status)" `
            "Start-Service $dienstName  (bzw. Neustart nach Feature-Aktivierung)"
    }
}

#endregion

#region 7. Hyper-V-Konfiguration

Write-Abschnitt 'Hyper-V-Konfiguration'

$modul = Get-Module -ListAvailable -Name Hyper-V | Select-Object -First 1
if (-not $modul -and $hvGesamtFehlt) {
    Add-Ergebnis 'Konfiguration' 'PowerShell-Modul Hyper-V' 'Info' 'Nicht installiert - wird mit "Hyper-V (gesamt)" mit aktiviert'
} elseif (-not $modul) {
    Add-Ergebnis 'Konfiguration' 'PowerShell-Modul Hyper-V' 'Fehler' 'Nicht installiert' `
        'Enable-WindowsOptionalFeature -Online -FeatureName Microsoft-Hyper-V-Management-PowerShell'
} else {
    Add-Ergebnis 'Konfiguration' 'PowerShell-Modul Hyper-V' 'OK' "Version $($modul.Version)"

    if (-not ($istAdmin -or $istHvAdmin)) {
        Add-Ergebnis 'Konfiguration' 'Host-Einstellungen' 'Warnung' 'Uebersprungen - keine Berechtigung'
    } else {
        try {
            Import-Module Hyper-V -ErrorAction Stop
            $vmHost = Get-VMHost -ErrorAction Stop

            Add-Ergebnis 'Konfiguration' 'Standardpfad VMs' 'Info' $vmHost.VirtualMachinePath
            Add-Ergebnis 'Konfiguration' 'Standardpfad Festplatten (VHDX)' 'Info' $vmHost.VirtualHardDiskPath

            $switches = @(Get-VMSwitch -ErrorAction Stop)
            if ($switches.Count -eq 0) {
                Add-Ergebnis 'Konfiguration' 'Virtuelle Switches' 'Warnung' 'Keiner vorhanden - VMs haetten kein Netzwerk' `
                    'Im Hyper-V-Manager ueber "Manager fuer virtuelle Switches" einen Switch anlegen'
            } else {
                $liste = ($switches | ForEach-Object { '{0} ({1})' -f $_.Name, $_.SwitchType }) -join ', '
                Add-Ergebnis 'Konfiguration' 'Virtuelle Switches' 'OK' $liste
            }

            $vms = @(Get-VM -ErrorAction Stop)
            $laufend = @($vms | Where-Object State -eq 'Running').Count
            Add-Ergebnis 'Konfiguration' 'Vorhandene VMs' 'Info' ('{0} gesamt, {1} laufend' -f $vms.Count, $laufend)
        } catch {
            Add-Ergebnis 'Konfiguration' 'Host-Einstellungen' 'Warnung' "Abfrage fehlgeschlagen: $($_.Exception.Message)" `
                'Pruefen, ob Hyper-V aktiviert ist und der Rechner nach der Aktivierung neu gestartet wurde'
        }
    }
}

#endregion

#region 8. Windows Sandbox

Write-Abschnitt 'Windows Sandbox'

$sandboxExe = Join-Path $env:SystemRoot 'System32\WindowsSandbox.exe'
if (Test-Path $sandboxExe) {
    Add-Ergebnis 'Sandbox' 'WindowsSandbox.exe' 'OK' 'Vorhanden'
} else {
    Add-Ergebnis 'Sandbox' 'WindowsSandbox.exe' 'Warnung' 'Nicht gefunden' `
        'Enable-WindowsOptionalFeature -Online -FeatureName Containers-DisposableClientVM -All'
}

$wsb = Get-Command wsb.exe -ErrorAction SilentlyContinue
if ($wsb) {
    Add-Ergebnis 'Sandbox' 'Kommandozeile wsb.exe' 'OK' 'Verfuegbar (start, list, exec, share, stop ...)'
} elseif ($build -ge 26100) {
    Add-Ergebnis 'Sandbox' 'Kommandozeile wsb.exe' 'Warnung' 'Nicht gefunden, obwohl Windows 24H2 oder neuer - vermutlich aeltere Sandbox-Version' `
        'Unter Einstellungen > System > Systemkomponenten bzw. im Microsoft Store die Sandbox aktualisieren (ggf. per Richtlinie gesperrt)'
} else {
    Add-Ergebnis 'Sandbox' 'Kommandozeile wsb.exe' 'Info' 'Nicht verfuegbar - erst ab Windows 11 24H2; Start nur ueber .wsb-Dateien'
}

#endregion

#region Zusammenfassung

Write-Abschnitt 'Zusammenfassung'

$anzahlOK      = @($ergebnisse | Where-Object Status -eq 'OK').Count
$anzahlWarnung = @($ergebnisse | Where-Object Status -eq 'Warnung').Count
$anzahlFehler  = @($ergebnisse | Where-Object Status -eq 'Fehler').Count

Write-Host ('OK: {0}   Warnungen: {1}   Fehler: {2}' -f $anzahlOK, $anzahlWarnung, $anzahlFehler)
Write-Host ''

if ($anzahlFehler -eq 0 -and $anzahlWarnung -eq 0) {
    Write-Host 'Hyper-V ist vollstaendig einsatzbereit.' -ForegroundColor Green
} elseif ($anzahlFehler -eq 0) {
    Write-Host 'Hyper-V ist grundsaetzlich nutzbar, es gibt aber Hinweise (siehe oben).' -ForegroundColor Yellow
} else {
    Write-Host 'Hyper-V ist noch nicht einsatzbereit. Offene Schritte:' -ForegroundColor Red
    $schritt = 1
    $ergebnisse | Where-Object { $_.Status -eq 'Fehler' -and $_.Massnahme } | ForEach-Object {
        Write-Host ('  {0}. {1}: {2}' -f $schritt, $_.Pruefung, $_.Massnahme)
        $schritt++
    }
}

if ($neustartNoetig) {
    Write-Host ''
    Write-Host 'Hinweis: Es steht ein Neustart aus, damit Feature-Aenderungen wirksam werden.' -ForegroundColor Yellow
}

if (-not $istAdmin) {
    Write-Host ''
    Write-Host 'Fuer ein vollstaendiges Ergebnis das Skript als Administrator erneut ausfuehren.' -ForegroundColor Yellow
}

if ($BerichtPfad) {
    $ergebnisse | Export-Csv -Path $BerichtPfad -NoTypeInformation -Delimiter ';' -Encoding UTF8
    Write-Host ''
    Write-Host "Bericht gespeichert: $BerichtPfad" -ForegroundColor DarkGray
}

Write-Host ''

if ($anzahlFehler -gt 0) { exit 1 } else { exit 0 }

#endregion