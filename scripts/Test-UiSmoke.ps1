<#
.SYNOPSIS
    Oberflächen-Smoke-Test für den CI-Runner (englisches Windows) und die Windows Sandbox (frisches Windows ohne Hyper-V).

.DESCRIPTION
    Startet die gebaute App und bedient sie über UI Automation – gedacht für den GitHub-Runner (englisches Windows
    Server, Administrator, Hyper-V läuft, keine Sandbox), läuft aber auch lokal oder in der Windows Sandbox:

      1. Rechte-Fenster: Die App wird ohne Administratorrechte gestartet (runas /trustlevel:0x20000). Ohne Rechte für
         Hyper-V muss das Fenster »Fehlende Berechtigung« mit seinen drei Knöpfen erscheinen; »Beenden« schließt die App.
         Hat das Konto die Rechte schon über die Gruppe »Hyper-V-Administratoren«, wird der Schritt übersprungen.
      2. Übersicht: Die App startet normal. Fehlt Hyper-V, muss der Fehlerhinweis genau die Meldung »Hyper-V-Modul nicht
         verfügbar« zeigen – kein anderes Fenster, kein Absturz.
      3. Sandbox-Profil »TEST-UiSmoke«: Mit Sandbox über »Neu › Sandbox › Neues Sandbox-Profil«. Ohne Sandbox muss
         dieser Menüpunkt mit der Meldung »nicht installiert« ablehnen; dann wird eine .wsb-Datei über den echten
         Windows-Dateidialog hinzugefügt und mit »Bearbeiten« geöffnet. Das Prüfergebnis erscheint (ohne Sandbox mit
         »nicht installiert«), Speichern schreibt eine gültige .wsb-Datei, das Profil steht in der Liste.
      4. App regulär schließen: Exitcode 0, kein Fehlerprotokoll.

    Erwartete Texte kommen aus den .resx-Dateien der Sprache, in der die App läuft (Systemsprache oder -Language).
    Je Schritt entstehen ein Bildschirmfoto und die Texte des Fensters in -OutputDirectory (CI: Artefakt bei Fehlern).

    Sicherheit: ändert nichts an Hyper-V oder der Sandbox. Ein vorhandener Datenordner %LOCALAPPDATA%\Isolarium wird für
    die Dauer des Tests beiseitegelegt und danach zurückgelegt; Aufräumen immer im finally. Die App darf nicht laufen.

.PARAMETER AppExe
    Pfad zur Isolarium.exe (z. B. aus scripts\Publish-Release.ps1). Standard: Debug-Build im Repository.

.PARAMETER Language
    Sprache der Oberfläche erzwingen (z. B. en). Ohne Angabe: Systemsprache – auf dem Runner Englisch.

.PARAMETER OutputDirectory
    Ordner für Bildschirmfotos und Texte. Standard: artifacts\ui-smoke.

.PARAMETER ExpectHyperVModuleMissing
    Verlangt den Fall »Hyper-V-Modul fehlt« (CI: Modulordner auf dem Runner versteckt). Ist das Modul doch sichtbar,
    bricht der Test ab, statt still den anderen Fall zu prüfen.

.EXAMPLE
    .\scripts\Test-UiSmoke.ps1 -AppExe .\artifacts\Isolarium-0.2.4-win-x64\Isolarium.exe -Language en
#>
[CmdletBinding()]
param([string]$AppExe, [string]$Language, [string]$OutputDirectory, [switch]$ExpectHyperVModuleMissing)

$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
$profileName = 'TEST-UiSmoke'
$dataDir = Join-Path $env:LOCALAPPDATA 'Isolarium'
$dataBackup = "$dataDir.uismoke-sicherung"
$workDir = Join-Path ([IO.Path]::GetTempPath()) ("IsolariumTests-UiSmoke-" + [guid]::NewGuid().ToString("N").Substring(0, 8))
if (-not $OutputDirectory) { $OutputDirectory = Join-Path $repo 'artifacts\ui-smoke' }
New-Item -ItemType Directory -Force $OutputDirectory | Out-Null
$OutputDirectory = (Resolve-Path $OutputDirectory).Path

if (-not $AppExe) {
    $AppExe = Join-Path $repo 'src\Isolarium.App\bin\Debug\net10.0-windows\Isolarium.exe'
    Write-Host 'Debug-Build erstellen …'
    & dotnet build (Join-Path $repo 'src\Isolarium.App\Isolarium.App.csproj') -c Debug -v quiet -nologo | Out-Null
    if ($LASTEXITCODE -ne 0) { throw 'Build fehlgeschlagen.' }
}
if (-not (Test-Path $AppExe)) { throw "App nicht gefunden: $AppExe" }
$AppExe = (Resolve-Path $AppExe).Path
if (Get-Process Isolarium -ErrorAction SilentlyContinue) { throw 'Isolarium läuft schon – bitte erst schließen.' }
if (Test-Path $dataBackup) { throw "Sicherung $dataBackup gibt es schon – bitte erst prüfen." }

# ------------------------------------------------------------------ Texte der Oberfläche
$lang = if ($Language) { $Language } else { [Globalization.CultureInfo]::CurrentUICulture.TwoLetterISOLanguageName }
function Read-Resx([string]$path) {
    $map = @{}
    $neutral = $path -replace '\.resx$', '.resx'
    foreach ($file in @($neutral, ($path -replace '\.resx$', ".$lang.resx"))) {
        if (-not (Test-Path $file)) { continue }
        [xml]$x = [IO.File]::ReadAllText($file, [Text.Encoding]::UTF8)
        foreach ($d in $x.root.data) { $map[$d.name] = $d.value }
    }
    $map
}
$texts = @{
    App     = Read-Resx (Join-Path $repo 'src\Isolarium.App\Resources\AppStrings.resx')
    HyperV  = Read-Resx (Join-Path $repo 'src\Isolarium.HyperV\Resources\HyperVStrings.resx')
    Sandbox = Read-Resx (Join-Path $repo 'src\Isolarium.Sandbox\Resources\SandboxStrings.resx')
}
function T([string]$key, [string]$area = 'App') {
    if (-not $texts[$area].ContainsKey($key)) { throw "Text '$key' fehlt ($area)." }
    $texts[$area][$key] -replace '_(?=\S)', ''   # ohne Zugriffstaste
}

# ------------------------------------------------------------------ UI Automation
Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes, System.Drawing, System.Windows.Forms
Add-Type @'
using System; using System.Collections.Generic; using System.Runtime.InteropServices;
public static class UiSmokeNative {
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
    foreach ($h in [UiSmokeNative]::WindowsOf($procId)) { try { $AE::FromHandle($h) } catch { } }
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
    $seen = (Get-ProcWindows $procId | ForEach-Object { $_.Current.Name }) -join ' | '
    throw "Fenster nicht gefunden: '$title' (offen: $seen)"
}

# Texte und Inhalte von Eingabefeldern (der Fehlerhinweis steht in einer schreibgeschützten TextBox)
function Get-Texts($root) {
    foreach ($e in $root.FindAll($TS::Descendants, (New-Cond $AE::ControlTypeProperty $CT::Text))) {
        if ($e.Current.Name) { $e.Current.Name }
    }
    foreach ($e in $root.FindAll($TS::Descendants, (New-Cond $AE::ControlTypeProperty $CT::Edit))) {
        try { $v = $e.GetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern).Current.Value; if ($v) { $v } } catch { }
    }
}

# Bildschirmfoto und Texte aller Fenster des Prozesses (fürs Artefakt)
function Save-State([string]$name, [int]$procId) {
    try {
        # Nur der Bereich der App-Fenster (lokal nichts Privates vom übrigen Bildschirm); ohne Fenster der ganze Bildschirm
        $b = [System.Windows.Forms.SystemInformation]::VirtualScreen
        $rects = @(if ($procId) { Get-ProcWindows $procId | ForEach-Object { $_.Current.BoundingRectangle } | Where-Object { -not $_.IsEmpty } })
        if ($rects) {
            $l = ($rects | Measure-Object Left -Minimum).Minimum; $t = ($rects | Measure-Object Top -Minimum).Minimum
            $r = ($rects | Measure-Object Right -Maximum).Maximum; $u = ($rects | Measure-Object Bottom -Maximum).Maximum
            $b = [System.Drawing.Rectangle]::Intersect($b, [System.Drawing.Rectangle]::FromLTRB([int]$l, [int]$t, [int]$r, [int]$u))
        }
        $bmp = New-Object System.Drawing.Bitmap $b.Width, $b.Height
        $g = [System.Drawing.Graphics]::FromImage($bmp)
        $g.CopyFromScreen($b.Left, $b.Top, 0, 0, $bmp.Size)
        $bmp.Save((Join-Path $OutputDirectory "$name.png"), [System.Drawing.Imaging.ImageFormat]::Png)
        $g.Dispose(); $bmp.Dispose()
    } catch { Write-Host "  (kein Bildschirmfoto: $($_.Exception.Message))" }
    if ($procId) {
        $lines = foreach ($w in Get-ProcWindows $procId) { "### $($w.Current.Name)"; Get-Texts $w }
        [IO.File]::WriteAllLines((Join-Path $OutputDirectory "$name.txt"), [string[]]@($lines), (New-Object Text.UTF8Encoding $true))
    }
}

# »Neu › Sandbox › …«; das Menü braucht nach dem Start manchmal einen zweiten Versuch
function Invoke-NewMenu([int]$procId, [string]$itemKey) {
    for ($try = 1; ; $try++) {
        try {
            Invoke-Element (Find-Element $procId -id 'NewButton')
            Invoke-Element (Find-Element $procId -name (T 'Overview_New_Sandbox_Name') -type $CT::MenuItem -timeout 8)
            Invoke-Element (Find-Element $procId -name (T $itemKey) -type $CT::MenuItem -timeout 8)
            return
        } catch {
            if ($try -ge 3) { throw }
            [System.Windows.Forms.SendKeys]::SendWait('{ESC}{ESC}')
            Start-Sleep -Seconds 1
        }
    }
}

function Wait-Closed([int]$procId, [string]$title, [string]$shot) {
    $deadline = (Get-Date).AddSeconds(20)
    do {
        Start-Sleep -Milliseconds 500
        $open = Get-ProcWindows $procId | Where-Object { $_.Current.Name -eq $title } | Select-Object -First 1
    } while ($open -and (Get-Date) -lt $deadline)
    if ($open) { Save-State $shot $procId; throw "Das Fenster '$title' bleibt offen: $((Get-Texts $open) -join ' | ')" }
}

# Profilfenster: Prüfergebnis lesen (ggf. mit erwarteter Meldung), speichern, Fenster muss schließen
function Save-ProfileDialog([int]$procId, $dlg, [string]$title, [string]$shot, [string]$expected) {
    Start-Sleep -Seconds 3   # Prüfung läuft verzögert
    $checks = Find-Element $procId -name (T 'SandboxProfile_CheckResult') -root $dlg
    $checkTexts = @(Get-Texts $checks)
    Save-State $shot $procId
    if ($expected -and -not ($checkTexts | Where-Object { $_ -like "*$expected*" })) {
        throw "Im Prüfergebnis fehlt '$expected'. Angezeigt: $($checkTexts -join ' | ')"
    }
    Write-Host "  Prüfergebnis: $(if ($checkTexts) { $checkTexts -join ' | ' } else { '(keine Meldungen)' })"
    Invoke-Element (Find-Element $procId -name (T 'Common_Save') -type $CT::Button -root $dlg)
    Wait-Closed $procId $title "$shot-offen"
}

# Zeile der Übersicht auswählen (die Zelle in der Liste, nicht der Name im Detailbereich)
function Select-Row([int]$procId, [string]$text) {
    Find-Element $procId -name $text -type $CT::Text | Out-Null
    $walker = [System.Windows.Automation.TreeWalker]::ControlViewWalker
    $both = New-Object System.Windows.Automation.AndCondition((New-Cond $AE::NameProperty $text), (New-Cond $AE::ControlTypeProperty $CT::Text))
    foreach ($w in Get-ProcWindows $procId) {
        foreach ($cell in $w.FindAll($TS::Descendants, $both)) {
            $e = $cell
            while ($e -and $e.Current.ControlType -ne $CT::DataItem) { $e = $walker.GetParent($e) }
            if ($e) {
                $e.GetCurrentPattern([System.Windows.Automation.SelectionItemPattern]::Pattern).Select()
                Start-Sleep -Seconds 2
                return
            }
        }
    }
    throw "Zeile nicht gefunden: $text"
}

function Step([string]$text) { Write-Host ('[{0:HH:mm:ss}] {1}' -f (Get-Date), $text) }

function Wait-AppProcess([int]$timeout = 30) {
    $deadline = (Get-Date).AddSeconds($timeout)
    do {
        $p = Get-Process Isolarium -ErrorAction SilentlyContinue | Sort-Object StartTime -Descending | Select-Object -First 1
        if ($p) { return $p }
        Start-Sleep -Milliseconds 300
    } while ((Get-Date) -lt $deadline)
    throw 'Der Prozess Isolarium erscheint nicht.'
}

$hyperVPresent = [bool](Get-Module -ListAvailable -Name Hyper-V)
if ($ExpectHyperVModuleMissing -and $hyperVPresent) { throw '-ExpectHyperVModuleMissing: Das Hyper-V-Modul ist noch sichtbar.' }
$hyperVRunning = (Get-Service vmms -ErrorAction SilentlyContinue).Status -eq 'Running'
$sandboxPresent = [bool](Get-Command wsb.exe -ErrorAction SilentlyContinue)
$groupSid = 'S-1-5-32-578'   # Hyper-V-Administratoren
$inGroup = [Security.Principal.WindowsIdentity]::GetCurrent().Groups.Value -contains $groupSid
Write-Host "Sprache: $lang · Hyper-V-Modul: $hyperVPresent · Dienst vmms: $hyperVRunning · Sandbox: $sandboxPresent · Gruppe Hyper-V-Administratoren: $inGroup"
Write-Host "Ausgabe: $OutputDirectory"

$proc = $null
$failed = $null
$movedData = $false
$dataExisted = Test-Path $dataDir
try {
    New-Item -ItemType Directory -Force $workDir | Out-Null
    if (Test-Path $dataDir) {
        Rename-Item $dataDir $dataBackup
        $movedData = $true
        Write-Host "Vorhandene Daten beiseitegelegt: $dataBackup"
    }
    if ($Language) {
        # Einstellung statt Umgebungsvariable: gilt auch für die Instanz, die runas startet
        New-Item -ItemType Directory -Force $dataDir | Out-Null
        [IO.File]::WriteAllText((Join-Path $dataDir 'einstellungen.json'), "{`r`n  `"Language`": `"$Language`"`r`n}")
    }

    # 1. Rechte-Fenster
    if ($inGroup) {
        Step 'Rechte-Fenster: übersprungen (Konto ist in »Hyper-V-Administratoren« und hat die Rechte schon)'
    } else {
        Step 'Rechte-Fenster: App ohne Administratorrechte starten'
        Start-Process runas.exe -ArgumentList "/trustlevel:0x20000 `"$AppExe`"" -WindowStyle Hidden
        $proc = Wait-AppProcess
        $w = Wait-Window $proc.Id (T 'Privilege_Title') 60
        Find-Element $proc.Id -name (T 'Privilege_Heading') -type $CT::Text -root $w | Out-Null
        foreach ($key in 'Privilege_Restart', 'Privilege_Continue', 'Privilege_Exit') {
            Find-Element $proc.Id -name (T $key) -type $CT::Button -root $w -timeout 5 | Out-Null
        }
        Save-State '1-rechte-fenster' $proc.Id
        Invoke-Element (Find-Element $proc.Id -name (T 'Privilege_Exit') -type $CT::Button -root $w)
        if (-not $proc.WaitForExit(20000)) { throw '»Beenden« im Rechte-Fenster schließt die App nicht.' }
        Write-Host '  Fenster mit Überschrift und drei Knöpfen; »Beenden« schließt die App.'
        $proc = $null
    }

    # 2. Übersicht
    Step 'Übersicht: App normal starten'
    $proc = Start-Process $AppExe -PassThru
    $deadline = (Get-Date).AddSeconds(90)
    do {
        Start-Sleep -Milliseconds 500
        $main = Get-ProcWindows $proc.Id | Where-Object { $_.Current.ClassName -ne 'Popup' } | Select-Object -First 1
    } while (-not $main -and -not $proc.HasExited -and (Get-Date) -lt $deadline)
    if (-not $main) { throw 'Das Hauptfenster erscheint nicht.' }
    if ($main.Current.Name -ne 'Isolarium') { Save-State '2-start' $proc.Id; throw "Statt der Übersicht erscheint '$($main.Current.Name)'." }
    Find-Element $proc.Id -id 'EntryGrid' -timeout 60 | Out-Null
    Start-Sleep -Seconds 8   # Hyper-V, Sandbox und Abbilder laden
    Save-State '2-uebersicht' $proc.Id
    $windows = @(Get-ProcWindows $proc.Id | Where-Object { $_.Current.ClassName -ne 'Popup' })
    if ($windows.Count -ne 1) { throw "Neben der Übersicht sind weitere Fenster offen: $(($windows | ForEach-Object { $_.Current.Name }) -join ' | ')" }
    $shown = @(Get-Texts $main)
    $moduleMissing = T 'Error_ModuleMissing' 'HyperV'
    # Fehlerhinweis = Inhalt der schreibgeschützten TextBox im ErrorBanner (die einzigen Eingabefelder mit Text)
    $banner = @(foreach ($e in $main.FindAll($TS::Descendants, (New-Cond $AE::ControlTypeProperty $CT::Edit))) {
        try { $v = $e.GetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern).Current.Value; if ($v) { $v } } catch { }
    }) -join ' | '
    if ($hyperVPresent -and -not $hyperVRunning) {
        # z. B. der CI-Runner: Modul da, Hyper-V läuft nicht – ein verständlicher Hinweis muss erscheinen
        if (-not $banner) { throw "Hyper-V läuft nicht, aber die Übersicht zeigt keinen Hinweis. Angezeigt: $($shown -join ' | ')" }
        Write-Host "  Hinweis (Hyper-V-Modul da, Dienst vmms läuft nicht): $banner"
    } elseif ($hyperVPresent) {
        if ($shown | Where-Object { $_ -like "*$moduleMissing*" }) { throw 'Hinweis »Hyper-V-Modul fehlt«, obwohl Hyper-V da ist.' }
        Write-Host "  Übersicht geladen (Hyper-V läuft)$(if ($banner) { ', Hinweis: ' + $banner })."
    } else {
        $banner = $shown | Where-Object { $_ -like "*$moduleMissing*" } | Select-Object -First 1
        if (-not $banner) { throw "Ohne Hyper-V fehlt der Hinweis '$moduleMissing'. Angezeigt: $($shown -join ' | ')" }
        Write-Host "  Hinweis ohne Hyper-V: $banner"
    }
    if ($shown | Where-Object { $_ -match 'Exception|   at |NullReference' }) { throw "Technische Fehlermeldung in der Übersicht: $($shown -join ' | ')" }

    # 3. Sandbox-Profil
    $wsb = Join-Path $dataDir "Sandbox\Profile\$profileName.wsb"
    if ($sandboxPresent) {
        Step "Sandbox-Profil '$profileName' über »Neu« anlegen"
        Invoke-NewMenu $proc.Id 'Overview_New_Sandbox_ProfileName'
        $dlg = Wait-Window $proc.Id (T 'SandboxProfile_TitleNew')
        $nameBox = Find-Element $proc.Id -name (T 'SandboxProfile_Name') -type $CT::Edit -root $dlg
        $nameBox.GetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern).SetValue($profileName)
        Save-ProfileDialog $proc.Id $dlg (T 'SandboxProfile_TitleNew') '3-sandbox-profil'
    } else {
        Step 'Ohne Sandbox: »Neues Sandbox-Profil« muss verständlich abgelehnt werden'
        Invoke-NewMenu $proc.Id 'Overview_New_Sandbox_ProfileName'
        $box = Wait-Window $proc.Id 'Windows Sandbox' 15
        $notInstalled = T 'Service_NotInstalled' 'Sandbox'
        if (-not (@(Get-Texts $box) | Where-Object { $_ -like "*$notInstalled*" })) { throw "Die Meldung ohne Sandbox lautet nicht '$notInstalled': $((Get-Texts $box) -join ' | ')" }
        Save-State '3-ohne-sandbox' $proc.Id
        Invoke-Element ($box.FindFirst($TS::Descendants, (New-Cond $AE::ControlTypeProperty $CT::Button)))
        Write-Host "  Meldung: $notInstalled"

        Step "Sandbox-Profil '$profileName' als vorhandene .wsb-Datei hinzufügen (Windows-Dateidialog)"
        $source = Join-Path $workDir "$profileName.wsb"
        [IO.File]::WriteAllText($source, "<Configuration>`r`n  <Networking>Disable</Networking>`r`n</Configuration>`r`n")
        Invoke-NewMenu $proc.Id 'Overview_New_Sandbox_ExistingName'
        $deadline = (Get-Date).AddSeconds(30)
        do {
            Start-Sleep -Milliseconds 500
            $picker = Get-ProcWindows $proc.Id | Where-Object { $_.Current.ClassName -eq '#32770' } | Select-Object -First 1
        } while (-not $picker -and (Get-Date) -lt $deadline)
        if (-not $picker) { throw 'Der Dateidialog erscheint nicht.' }
        Start-Sleep -Seconds 1
        # Feld »Dateiname« (ID 1148): je nach Dialog ein Eingabefeld oder ein Kombinationsfeld mit Eingabefeld darin
        $fileBox = @($picker.FindAll($TS::Descendants, (New-Cond $AE::AutomationIdProperty '1148'))) |
            Sort-Object { if ($_.Current.ControlType -eq $CT::Edit) { 0 } else { 1 } } | Select-Object -First 1
        if ($fileBox -and $fileBox.Current.ControlType -ne $CT::Edit) {
            $inner = $fileBox.FindFirst($TS::Descendants, (New-Cond $AE::ControlTypeProperty $CT::Edit))
            if ($inner) { $fileBox = $inner }
        }
        if ($fileBox -and ($fileBox.GetSupportedPatterns() -contains [System.Windows.Automation.ValuePattern]::Pattern)) {
            $fileBox.SetFocus()
            $fileBox.GetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern).SetValue($source)
            Start-Sleep -Milliseconds 500
            [System.Windows.Forms.SendKeys]::SendWait('{ENTER}')
        } else {
            # Der Fokus steht beim Öffnen im Feld »Dateiname«
            [System.Windows.Forms.SendKeys]::SendWait($source + '{ENTER}')
        }
        Start-Sleep -Seconds 2
        $add = Get-ProcWindows $proc.Id | Where-Object { $_.Current.Name -eq (T 'AddSandboxProfile_WindowTitle') -and $_.Current.ClassName -ne '#32770' } | Select-Object -First 1
        if (-not $add) { Start-Sleep -Seconds 2; $add = Wait-Window $proc.Id (T 'AddSandboxProfile_WindowTitle') }
        Save-State '3-hinzufuegen' $proc.Id
        Invoke-Element (Find-Element $proc.Id -name (T 'Common_Add') -type $CT::Button -root $add)
        Wait-Closed $proc.Id (T 'AddSandboxProfile_WindowTitle') '3-hinzufuegen-offen'

        Step 'Profil bearbeiten: Prüfung und Speichern'
        Select-Row $proc.Id $profileName
        Invoke-Element (Find-Element $proc.Id -name (T 'Overview_Toolbar_Edit') -type $CT::Button -root $main)
        $title = (T 'SandboxProfile_TitleEdit') -replace '\{name\}', $profileName
        $dlg = Wait-Window $proc.Id $title
        Save-ProfileDialog $proc.Id $dlg $title '3-sandbox-profil' (T 'Check_NotInstalled' 'Sandbox')
    }
    if (-not (Test-Path $wsb)) { throw "Profildatei fehlt: $wsb" }
    [xml]$config = [IO.File]::ReadAllText($wsb, [Text.Encoding]::UTF8)
    if ($config.DocumentElement.Name -ne 'Configuration') { throw "Profildatei hat kein <Configuration>: $wsb" }
    Find-Element $proc.Id -name $profileName -type $CT::Text -root $main -timeout 15 | Out-Null
    Save-State '3-profil-in-liste' $proc.Id
    Write-Host "  gespeichert ($((Get-Item $wsb).Length) Bytes, gültiges XML) und in der Liste."

    # 4. Schließen
    Step 'App schließen'
    $main.GetCurrentPattern([System.Windows.Automation.WindowPattern]::Pattern).Close()
    $closeWatch = [Diagnostics.Stopwatch]::StartNew()
    if (-not $proc.WaitForExit(30000)) { throw 'Die App beendet sich nach dem Schließen nicht (30 s).' }
    Write-Host "  beendet nach $([math]::Round($closeWatch.Elapsed.TotalSeconds, 1)) s"
    if ($proc.ExitCode -ne 0) { throw "Die App endet mit Exitcode $($proc.ExitCode)." }
    $logs = Join-Path $dataDir 'Logs'
    if ((Test-Path $logs) -and (Get-ChildItem $logs -File)) { throw 'Die App hat ein Fehlerprotokoll geschrieben.' }
    Start-Sleep -Seconds 2
    $left = @(Get-Process Isolarium -ErrorAction SilentlyContinue)
    if ($left) { throw "Nach dem Schließen läuft noch ein Isolarium-Prozess (PID $(($left | ForEach-Object Id) -join ', '))." }
    Write-Host '  Exitcode 0, kein Fehlerprotokoll.'
    Write-Host '  kein Isolarium-Prozess übrig.'
}
catch {
    $failed = $_
    Save-State 'fehler' $(if ($proc -and -not $proc.HasExited) { $proc.Id } else { 0 })
}
finally {
    Get-Process Isolarium -ErrorAction SilentlyContinue | Where-Object { -not $_.HasExited } | Stop-Process -Force -ErrorAction SilentlyContinue
    Start-Sleep -Seconds 1
    $logs = Join-Path $dataDir 'Logs'
    if (Test-Path $logs) {
        foreach ($f in Get-ChildItem $logs -File) {
            Copy-Item $f.FullName $OutputDirectory
            Write-Host "--- $($f.Name)"; Get-Content $f.FullName -Encoding UTF8 | Select-Object -First 40 | Write-Host
        }
    }
    if (Test-Path $workDir) { Remove-Item $workDir -Recurse -Force }
    # Nur den Ordner des Tests löschen – nie echte Daten (falls das Beiseitelegen fehlgeschlagen ist)
    if (($movedData -or -not $dataExisted) -and (Test-Path $dataDir)) { Remove-Item $dataDir -Recurse -Force }
    if ($movedData) { Rename-Item $dataBackup $dataDir; Write-Host 'Vorhandene Daten zurückgelegt.' }
}

if ($failed) {
    Write-Host "UI-SMOKE-TEST FEHLGESCHLAGEN: $($failed.Exception.Message)" -ForegroundColor Red
    Write-Host $failed.ScriptStackTrace
    exit 1
}
Write-Host 'UI-SMOKE-TEST BESTANDEN' -ForegroundColor Green
