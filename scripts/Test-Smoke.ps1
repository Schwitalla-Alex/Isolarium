<#
.SYNOPSIS
    Kurzer echter Test der App gegen Hyper-V (Smoke-Test).

.DESCRIPTION
    Startet die gebaute App und bedient sie über UI Automation:
      1. Die Übersicht lädt ohne Fehlermeldung.
      2. Über „Neu › Virtuelle Maschine“ wird die VM „TEST-Smoke“ angelegt – ohne Festplatte, ohne
         Netzwerkkarte, ohne Installationsmedium.
      3. Die VM wird gestartet, ausgeschaltet und über die App gelöscht.
      4. Die App wird regulär geschlossen; danach darf es kein Fehlerprotokoll geben.

    Pflicht vor dem Merge von Updates des PowerShell SDK (Microsoft.PowerShell.SDK) und der .NET-Pakete –
    die Unit-Tests ersetzen Hyper-V durch Attrappen und merken solche Brüche nicht.

    Sicherheit:
      - Angelegt wird nur die VM „TEST-Smoke“; gibt es sie schon, bricht das Skript vor jeder Änderung ab.
      - Vorhandene VMs, Platten, Checkpoints und Switches werden nicht angefasst (auch nicht der Default Switch:
        die TEST-VM bekommt keine Netzwerkkarte).
      - Ein vorhandener Datenordner %LOCALAPPDATA%\Isolarium wird für die Dauer des Tests beiseitegelegt und
        danach zurückgelegt.
      - Aufgeräumt wird immer (finally), auch bei Fehlern und bei Strg+C.

    Braucht Hyper-V und die Mitgliedschaft in „Hyper-V-Administratoren“ (oder Administratorrechte).
    Die App darf nicht laufen.

.PARAMETER AppExe
    Pfad zur Isolarium.exe. Standard: Debug-Build im Repository (wird bei Bedarf gebaut).

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File .\scripts\Test-Smoke.ps1

.EXAMPLE
    .\scripts\Test-Smoke.ps1 -AppExe .\artifacts\publish\Isolarium.exe
#>
[CmdletBinding()]
param([string]$AppExe)

$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
$vmName = 'TEST-Smoke'
$dataDir = Join-Path $env:LOCALAPPDATA 'Isolarium'
$dataBackup = "$dataDir.smoke-sicherung"

if (-not $AppExe) {
    $AppExe = Join-Path $repo 'src\Isolarium.App\bin\Debug\net10.0-windows\Isolarium.exe'
    Write-Host 'Debug-Build erstellen …'
    & dotnet build (Join-Path $repo 'src\Isolarium.App\Isolarium.App.csproj') -c Debug -v quiet -nologo | Out-Null
    if ($LASTEXITCODE -ne 0) { throw 'Build fehlgeschlagen.' }
}
if (-not (Test-Path $AppExe)) { throw "App nicht gefunden: $AppExe" }

# Vorbedingungen – vor jeder Änderung
if (Get-Process Isolarium -ErrorAction SilentlyContinue) { throw 'Isolarium läuft schon – bitte erst schließen.' }
Get-VM | Out-Null   # wirft ohne Hyper-V oder ohne Rechte
if (Get-VM -Name $vmName -ErrorAction SilentlyContinue) { throw "Es gibt schon eine VM '$vmName' – bitte erst prüfen und von Hand entfernen." }
if (Test-Path $dataBackup) { throw "Sicherung $dataBackup gibt es schon – bitte erst prüfen." }

# Texte der Oberfläche (Deutsch, die App wird unten auf Deutsch gestartet)
[xml]$resx = [IO.File]::ReadAllText((Join-Path $repo 'src\Isolarium.App\Resources\AppStrings.resx'), [Text.Encoding]::UTF8)
$uiTexts = @{}; foreach ($d in $resx.root.data) { $uiTexts[$d.name] = $d.value }
function T([string]$key) {
    if (-not $uiTexts.ContainsKey($key)) { throw "Text '$key' fehlt in AppStrings.resx." }
    $uiTexts[$key] -replace '_(?=\S)', ''   # ohne Zugriffstaste
}

Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes
Add-Type @'
using System; using System.Collections.Generic; using System.Runtime.InteropServices;
public static class SmokeNative {
  public delegate bool EnumProc(IntPtr h, IntPtr l);
  [DllImport("user32.dll")] public static extern bool EnumWindows(EnumProc p, IntPtr l);
  [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
  [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
  public static List<IntPtr> WindowsOf(int pid) {
    var list = new List<IntPtr>();
    EnumWindows(delegate(IntPtr h, IntPtr l) {
      uint id; GetWindowThreadProcessId(h, out id);
      if (id == (uint)pid && IsWindowVisible(h)) list.Add(h);
      return true; }, IntPtr.Zero);
    return list;
  }
}
'@
$AE = [System.Windows.Automation.AutomationElement]
$TS = [System.Windows.Automation.TreeScope]
$CT = [System.Windows.Automation.ControlType]

function New-Cond($property, $value) { New-Object System.Windows.Automation.PropertyCondition($property, $value) }

function Get-ProcWindows([int]$procId) {
    foreach ($h in [SmokeNative]::WindowsOf($procId)) { try { $AE::FromHandle($h) } catch { } }
}

function Find-Element([int]$procId, [string]$name, [string]$id, $type, [int]$timeout = 20, $root) {
    $conds = @()
    if ($name) { $conds += New-Cond $AE::NameProperty $name }
    if ($id) { $conds += New-Cond $AE::AutomationIdProperty $id }
    if ($type) { $conds += New-Cond $AE::ControlTypeProperty $type }
    $cond = if ($conds.Count -eq 1) { $conds[0] } else { New-Object System.Windows.Automation.AndCondition([System.Windows.Automation.Condition[]]$conds) }
    $deadline = (Get-Date).AddSeconds($timeout)
    do {
        $roots = if ($root) { @($root) } else { Get-ProcWindows $procId }
        foreach ($w in $roots) {
            $found = $w.FindAll($TS::Descendants, $cond) | Where-Object { -not $_.Current.IsOffscreen } | Select-Object -First 1
            if ($found) { return $found }
        }
        Start-Sleep -Milliseconds 300
    } while ((Get-Date) -lt $deadline)
    throw "Element nicht gefunden: $name $id"
}

function Invoke-Element($el) {
    $patterns = $el.GetSupportedPatterns()
    if ($patterns -contains [System.Windows.Automation.InvokePattern]::Pattern) {
        $el.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke()
    } elseif ($patterns -contains [System.Windows.Automation.ExpandCollapsePattern]::Pattern) {
        $el.GetCurrentPattern([System.Windows.Automation.ExpandCollapsePattern]::Pattern).Expand()
    } elseif ($patterns -contains [System.Windows.Automation.SelectionItemPattern]::Pattern) {
        $el.GetCurrentPattern([System.Windows.Automation.SelectionItemPattern]::Pattern).Select()
    } else { throw "Element lässt sich nicht auslösen: $($el.Current.Name)" }
    Start-Sleep -Milliseconds 900
}

function Wait-Window([int]$procId, [string]$title, [int]$timeout = 30) {
    $deadline = (Get-Date).AddSeconds($timeout)
    do {
        $w = Get-ProcWindows $procId | Where-Object { $_.Current.Name -eq $title -and $_.Current.ClassName -ne 'Popup' } | Select-Object -First 1
        if ($w) { Start-Sleep -Seconds 1; return $w }
        Start-Sleep -Milliseconds 400
    } while ((Get-Date) -lt $deadline)
    throw "Fenster nicht gefunden: $title"
}

function Select-Row([int]$procId, [string]$text) {
    Find-Element $procId -name $text -type $CT::Text | Out-Null   # wartet, bis die Liste geladen ist
    $walker = [System.Windows.Automation.TreeWalker]::ControlViewWalker
    $both = New-Object System.Windows.Automation.AndCondition((New-Cond $AE::NameProperty $text), (New-Cond $AE::ControlTypeProperty $CT::Text))
    foreach ($w in Get-ProcWindows $procId) {
        foreach ($cell in $w.FindAll($TS::Descendants, $both)) {
            $e = $cell
            while ($e -and $e.Current.ControlType -ne $CT::DataItem) { $e = $walker.GetParent($e) }
            if ($e) {   # die Zelle in der Liste, nicht der Name im Detailbereich
                $e.GetCurrentPattern([System.Windows.Automation.SelectionItemPattern]::Pattern).Select()
                Start-Sleep -Seconds 2
                return
            }
        }
    }
    throw "Zeile nicht gefunden: $text"
}

function Get-ErrorTexts([int]$procId) {
    foreach ($w in Get-ProcWindows $procId) {
        foreach ($e in $w.FindAll($TS::Descendants, (New-Cond $AE::ControlTypeProperty $CT::Text))) {
            if ($e.Current.Name -match 'Fehler|fehlgeschlagen|nicht möglich|Exception') { $e.Current.Name }
        }
    }
}

function Wait-VmState([string]$state, [int]$timeout = 90) {
    $deadline = (Get-Date).AddSeconds($timeout)
    do {
        $vm = Get-VM -Name $vmName -ErrorAction SilentlyContinue
        if ($state -eq 'Gone' -and -not $vm) { return }
        if ($vm -and "$($vm.State)" -eq $state) { return }
        Start-Sleep -Seconds 1
    } while ((Get-Date) -lt $deadline)
    throw "VM erreicht den Zustand '$state' nicht (jetzt: $(if ($vm) { $vm.State } else { 'nicht vorhanden' }))."
}

function Step([string]$text) { Write-Host ('[{0:HH:mm:ss}] {1}' -f (Get-Date), $text) }

$proc = $null
$failed = $null
$movedData = $false
$dataExisted = Test-Path $dataDir
try {
    if (Test-Path $dataDir) {
        Rename-Item $dataDir $dataBackup
        $movedData = $true
        Write-Host "Vorhandene Daten beiseitegelegt: $dataBackup"
    }

    Step 'App starten'
    $env:ISOLARIUM_UI_CULTURE = 'de'
    try { $proc = Start-Process $AppExe -PassThru } finally { Remove-Item Env:ISOLARIUM_UI_CULTURE -ErrorAction SilentlyContinue }
    $deadline = (Get-Date).AddSeconds(60)
    do {
        Start-Sleep -Milliseconds 500
        $main = Get-ProcWindows $proc.Id | Where-Object { $_.Current.ClassName -ne 'Popup' } | Select-Object -First 1
    } while (-not $main -and (Get-Date) -lt $deadline)
    if (-not $main) { throw 'Das Hauptfenster erscheint nicht.' }
    if ($main.Current.Name -ne 'Isolarium') { throw "Statt der Übersicht erscheint '$($main.Current.Name)' (fehlen Hyper-V-Rechte?)." }
    Find-Element $proc.Id -id 'EntryGrid' -timeout 60 | Out-Null
    Start-Sleep -Seconds 8   # Listen von Hyper-V und Sandbox laden
    $errors = @(Get-ErrorTexts $proc.Id)
    if ($errors) { throw "Fehlermeldung in der Übersicht: $($errors -join ' | ')" }
    Write-Host "  Übersicht geladen ($(@(Get-VM).Count) VMs in Hyper-V)."

    Step "VM '$vmName' anlegen (ohne Festplatte, Netzwerk und Installationsmedium)"
    Invoke-Element (Find-Element $proc.Id -id 'NewButton')
    Invoke-Element (Find-Element $proc.Id -name (T 'Overview_New_Vm_Name') -type $CT::MenuItem -timeout 8)
    Invoke-Element (Find-Element $proc.Id -name (T 'Overview_New_Vm_CreateName') -type $CT::MenuItem -timeout 8)
    $dlg = Wait-Window $proc.Id (T 'NewVm_Title')
    $nameBox = $dlg.FindFirst($TS::Descendants, (New-Cond $AE::ControlTypeProperty $CT::Edit))
    $nameBox.GetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern).SetValue($vmName)
    Invoke-Element (Find-Element $proc.Id -name (T 'NewVm_NoDisk') -type $CT::RadioButton -root $dlg)
    Invoke-Element (Find-Element $proc.Id -name (T 'NewVm_NoInstallMedia') -type $CT::RadioButton -root $dlg)
    # Netzwerk: Die Einträge heißen in UI Automation wie das Datenobjekt (SwitchOption { DisplayName = … })
    $combo = Find-Element $proc.Id -name (T 'NewVm_Network') -type $CT::ComboBox -root $dlg
    $combo.GetCurrentPattern([System.Windows.Automation.ExpandCollapsePattern]::Pattern).Expand()
    Start-Sleep -Milliseconds 800
    $noNetwork = @($combo.FindAll($TS::Descendants, (New-Cond $AE::ControlTypeProperty $CT::ListItem))) |
        Where-Object { $_.Current.Name -like "*$(T 'NewVm_NoNetwork')*" } | Select-Object -First 1
    if (-not $noNetwork) { throw "Eintrag '$(T 'NewVm_NoNetwork')' nicht gefunden." }
    $noNetwork.GetCurrentPattern([System.Windows.Automation.SelectionItemPattern]::Pattern).Select()
    $combo.GetCurrentPattern([System.Windows.Automation.ExpandCollapsePattern]::Pattern).Collapse()
    Start-Sleep -Milliseconds 800
    Invoke-Element (Find-Element $proc.Id -name (T 'NewVm_Create') -type $CT::Button -root $dlg)
    Wait-VmState 'Off' 90
    # Der Dialog schließt erst, wenn alle Einstellungen gesetzt sind
    $deadline = (Get-Date).AddSeconds(90)
    do {
        Start-Sleep -Seconds 1
        $open = Get-ProcWindows $proc.Id | Where-Object { $_.Current.Name -eq (T 'NewVm_Title') } | Select-Object -First 1
    } while ($open -and (Get-Date) -lt $deadline)
    if ($open) {
        $texts = foreach ($e in $open.FindAll($TS::Descendants, (New-Cond $AE::ControlTypeProperty $CT::Text))) { $e.Current.Name }
        throw "Der Dialog '$(T 'NewVm_Title')' bleibt offen: $(($texts | Where-Object { $_ }) -join ' | ')"
    }
    $vm = Get-VM -Name $vmName
    if (@($vm.HardDrives).Count -ne 0 -or @($vm.NetworkAdapters).Count -ne 0) {
        throw "Die TEST-VM hat $(@($vm.HardDrives).Count) Festplatten und $(@($vm.NetworkAdapters).Count) Netzwerkkarten (erwartet: keine)."
    }
    Write-Host "  angelegt: Generation $($vm.Generation), ohne Festplatte und Netzwerkkarte."

    Step 'VM starten'
    Select-Row $proc.Id $vmName
    Invoke-Element (Find-Element $proc.Id -name (T 'Overview_Toolbar_Start') -type $CT::Button)
    Wait-VmState 'Running' 90
    Start-Sleep -Seconds 5

    Step 'VM ausschalten'
    Select-Row $proc.Id $vmName
    Invoke-Element (Find-Element $proc.Id -name (T 'Overview_Toolbar_TurnOff') -type $CT::Button)
    $confirm = Wait-Window $proc.Id (T 'Overview_TurnOff_Title') 15
    Invoke-Element (Find-Element $proc.Id -name (T 'Overview_Toolbar_TurnOff') -type $CT::Button -root $confirm)
    Wait-VmState 'Off' 60
    Start-Sleep -Seconds 3

    Step 'VM löschen'
    Select-Row $proc.Id $vmName
    Invoke-Element (Find-Element $proc.Id -name (T 'Overview_Toolbar_Delete') -type $CT::Button)
    $delete = Wait-Window $proc.Id (T 'DeleteVm_Title')
    Find-Element $proc.Id -name (T 'DeleteVm_NoDisks') -type $CT::Text -root $delete -timeout 5 | Out-Null
    Invoke-Element (Find-Element $proc.Id -name (T 'DeleteVm_DeleteVm') -type $CT::Button -root $delete)
    Wait-VmState 'Gone' 60
    Start-Sleep -Seconds 4
    $errors = @(Get-ErrorTexts $proc.Id)
    if ($errors) { throw "Fehlermeldung nach dem Löschen: $($errors -join ' | ')" }

    Step 'App schließen'
    $main.GetCurrentPattern([System.Windows.Automation.WindowPattern]::Pattern).Close()
    if (-not $proc.WaitForExit(20000)) { throw 'Die App beendet sich nicht.' }
    if ($proc.ExitCode -ne 0) { throw "Die App endet mit Exitcode $($proc.ExitCode)." }

    $logs = Join-Path $dataDir 'Logs'   # %LOCALAPPDATA%\Isolarium\Logs (ErrorLog)
    if (Test-Path $logs) { if (Get-ChildItem $logs -File) { throw 'Die App hat ein Fehlerprotokoll geschrieben.' } }
    Write-Host '  kein Fehlerprotokoll.'
}
catch { $failed = $_ }
finally {
    if ($proc -and -not $proc.HasExited) { Stop-Process -Id $proc.Id -Force -ErrorAction SilentlyContinue; Start-Sleep -Seconds 2 }
    # Fehlerprotokoll zeigen, bevor der Testdatenordner gelöscht wird
    $logs = Join-Path $dataDir 'Logs'
    if (Test-Path $logs) {
        foreach ($f in Get-ChildItem $logs -File) { Write-Host "--- $($f.Name)"; Get-Content $f.FullName -Encoding UTF8 | Select-Object -First 40 | Write-Host }
    }
    if (Get-VM -Name $vmName -ErrorAction SilentlyContinue) {
        Write-Host "Aufräumen: VM '$vmName' entfernen"
        Stop-VM -Name $vmName -TurnOff -Force -ErrorAction SilentlyContinue -WarningAction SilentlyContinue
        Remove-VM -Name $vmName -Force
    }
    # Nur den Ordner des Tests löschen – nie echte Daten (falls das Beiseitelegen fehlgeschlagen ist)
    if (($movedData -or -not $dataExisted) -and (Test-Path $dataDir)) { Remove-Item $dataDir -Recurse -Force }
    if ($movedData) { Rename-Item $dataBackup $dataDir; Write-Host 'Vorhandene Daten zurückgelegt.' }
}

if ($failed) {
    Write-Host "SMOKE-TEST FEHLGESCHLAGEN: $($failed.Exception.Message)" -ForegroundColor Red
    exit 1
}
Write-Host 'SMOKE-TEST BESTANDEN' -ForegroundColor Green
