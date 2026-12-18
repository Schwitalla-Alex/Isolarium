<#
.SYNOPSIS
    Erzeugt die Bildschirmfotos des Benutzerhandbuchs in einer Sprache (docs\handbuch\images\<Sprache>).

.DESCRIPTION
    Ablauf:
      1. Testeinträge anlegen – nur mit Präfix TEST- und nur in %TEMP%\Isolarium-Handbuch (Englisch: Isolarium-Manual;
         die sichtbaren Namen der Testeinträge sind in der Sprache des Handbuchs):
         VM „TEST-Windows11“ ohne Festplatte (mit einem Checkpoint und einem Export), Sandbox-Profile, ein 1-GB-Abbild
         (dynamisch, wenige MB) und eine winzige VMware-VM für die Übernahme (qemu-img, 64 MB).
      2. App im Debug-Build mit --screenshot (Platzhalter statt Rechner-/Benutzername), ISOLARIUM_THEME=Light und
         der Sprache des Handbuchs starten (ISOLARIUM_UI_CULTURE), per UI Automation bedienen, Fenster per
         PrintWindow aufnehmen (Menüs werden als eigene Popup-Fenster dazugesetzt), wichtige Knöpfe rot markieren.
         Gesucht werden Knöpfe, Menüs und Fenster über ihre Texte aus den .resx der Sprache (Funktion T), nie über
         fest eingetragene Texte. Uhrzeit, Datum und Version zeigt der Screenshot-Modus fest (ScreenshotValues).
      3. Jedes Bild prüfen: Alle Texte der aufgenommenen Fenster dürfen weder Benutzer-, Rechner-, Domänen- noch
         Servernamen enthalten, und jede VM in der Liste muss mit TEST- beginnen. Sonst wird das Bild verworfen.
      4. Setup, Rechte-Fenster und Deinstallation in der Windows Sandbox (frisches Windows, ohne Hyper-V).
      5. Alle PNGs verlustfrei verkleinern (scripts\PngTool), Testeinträge und Testdaten wieder entfernen.
      6. Pixelvergleich: Nur neue und geänderte Bilder kommen nach images\<Sprache> (bzw. images\alle für Bilder
         ohne Sprachbezug); bei gleichen Pixeln bleibt die alte Datei, damit das Repository nicht wächst. Die
         Ausgabe nennt je Bild „neu“, „unverändert“ oder „geändert“ mit Anzahl und Bereich der geänderten Pixel.

    Sicherheit: Vorhandene Daten unter %LOCALAPPDATA%\Isolarium werden vorher beiseitegelegt und danach
    zurückgelegt. Das Skript bricht ab, wenn es schon eine VM „TEST-Windows11“ gibt. Andere VMs, Switches, Platten
    und Laufwerke werden nie verändert. Braucht Hyper-V-Rechte (Gruppe „Hyper-V-Administratoren“).

    Bilder danach ansehen (Namen, Pfade) – die automatische Prüfung kennt nur die Namen dieses Rechners.

.PARAMETER Language
    Sprache der Oberfläche und des Handbuchs (Standard: de), z. B. en.

.PARAMETER OutputDirectory
    Zielordner der Bilder (Standard: docs\handbuch\images); darin je Sprache ein Unterordner und „alle“.

.PARAMETER SkipApp
    Keine Bilder der App (nur Sandbox-Teil).

.PARAMETER SkipSandbox
    Keine Bilder aus der Windows Sandbox (Setup, Rechte-Fenster, Deinstallation).

.PARAMETER SetupExe
    Fertiges Setup (Isolarium-<Version>-Setup.exe) für den Sandbox-Teil. Ohne Angabe baut
    scripts\Publish-Release.ps1 eines in %TEMP%.

.EXAMPLE
    .\scripts\New-HandbuchBilder.ps1

.EXAMPLE
    .\scripts\New-HandbuchBilder.ps1 -Language en
#>
param(
    # Sprache der Oberfläche (Kürzel wie im Sprachmenü, z. B. de, en, ar, zh, ja)
    [string]$Language = 'de',
    [string]$OutputDirectory,
    [switch]$SkipApp,
    [switch]$SkipSandbox,
    [string]$SetupExe,
    [string]$RejectedDirectory
)

$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot
if (-not $OutputDirectory) { $OutputDirectory = Join-Path $repo 'docs\handbuch\images' }
# Bilder der Sprache nach images\<Sprache>, Bilder ohne Sprachbezug (arabische Übersicht) nach images\alle
$imageDirectory = Join-Path $OutputDirectory $Language
$sharedDirectory = Join-Path $OutputDirectory 'alle'
$dataDir = Join-Path $env:LOCALAPPDATA 'Isolarium'
$dataBackup = "$dataDir.handbuch-sicherung"
$vmName = 'TEST-Windows11'

# Namen der Testeinträge, die im Bild zu sehen sind, in der Sprache des Handbuchs (sonst Englisch). Immer mit „TEST-“
# davor (Aufräumen); Datei- und Arbeitsordner bleiben lateinisch, sichtbare Namen (Checkpoint, Freigaben, neue VM) übersetzt.
$localNames = @{
    ar = @{ Shares = 'مجلدات مشتركة'; ReadOnly = 'TEST-المشاريع'; ReadWrite = 'TEST-الأرشيف'; Checkpoint = 'TEST-قبل التحديث'; NewVm = 'TEST-Windows11-جديد' }
    zh = @{ Shares = '共享'; ReadOnly = 'TEST-项目'; ReadWrite = 'TEST-存档'; Checkpoint = 'TEST-更新前'; NewVm = 'TEST-Windows11-新' }
    ja = @{ Shares = '共有'; ReadOnly = 'TEST-プロジェクト'; ReadWrite = 'TEST-保管'; Checkpoint = 'TEST-更新前'; NewVm = 'TEST-Windows11-新規' }
}
$testNames = if ($Language -eq 'de') {
    @{ Work = 'Isolarium-Handbuch'; Shares = 'Freigaben'; ReadOnly = 'TEST-Projekte'; ReadWrite = 'TEST-Ablage'
       Images = 'Abbilder'; Image = 'TEST-Systemabbild-PC01.vhdx'; Import = 'Uebernahme'; Checkpoint = 'TEST-Vor dem Update'
       NewVm = 'TEST-Windows11-Neu' }
} else {
    @{ Work = 'Isolarium-Manual'; Shares = 'Shares'; ReadOnly = 'TEST-Projects'; ReadWrite = 'TEST-Storage'
       Images = 'Images'; Image = 'TEST-SystemImage-PC01.vhdx'; Import = 'Import'; Checkpoint = 'TEST-Before update'
       NewVm = 'TEST-Windows11-New' }
}
if ($localNames.ContainsKey($Language)) { foreach ($key in $localNames[$Language].Keys) { $testNames[$key] = $localNames[$Language][$key] } }

# ------------------------------------------------------------------ Texte der Oberfläche aus den .resx

# Alle Schlüssel aller Ressourcen (src\*\Resources\*Strings*.resx): Sprache, sonst Englisch, sonst die neutrale
# (deutsche) Datei – wie der Build die Lücken füllt. Bei gleichem Schlüssel in mehreren Dateien gilt AppStrings.
function Read-UiTexts([string]$lang) {
    $texts = @{}
    $suffixes = @(if ($lang -eq 'de') { '' } else { ".$lang", '.en', '' }) | Select-Object -Unique
    $files = Get-ChildItem (Join-Path $repo 'src') -Recurse -Filter '*Strings.resx' |
        Where-Object { $_.FullName -match '\\Resources\\' -and $_.FullName -notmatch '\\(bin|obj)\\' } |
        Sort-Object { if ($_.Name -like 'AppStrings*') { 0 } else { 1 } }
    foreach ($suffix in $suffixes) {
        foreach ($f in $files) {
            $path = Join-Path $f.DirectoryName ($f.BaseName + $suffix + '.resx')
            if (-not (Test-Path $path)) { continue }
            [xml]$x = [IO.File]::ReadAllText($path, [Text.Encoding]::UTF8)
            foreach ($d in $x.root.data) { if (-not $texts.ContainsKey($d.name) -and $d.value) { $texts[$d.name] = $d.value } }
        }
    }
    $texts
}
$script:uiTexts = Read-UiTexts $Language

# Angezeigter Text zu einem Schlüssel: ohne Zugriffstaste („_Neu“ → „Neu“), Platzhalter gefüllt
function T([string]$key, [hashtable]$values = @{}) {
    if (-not $script:uiTexts.ContainsKey($key)) { throw "Text '$key' fehlt in den .resx." }
    $mark = [string][char]1   # „__“ steht für ein echtes „_“ (Windows PowerShell 5.1 kennt kein `u{…})
    $t = $script:uiTexts[$key].Replace('__', $mark) -replace '_(?=\S)', ''
    $t = $t.Replace($mark, '_')
    foreach ($k in $values.Keys) { $t = $t.Replace('{' + $k + '}', [string]$values[$k]) }
    $t
}
$appExe = Join-Path $repo 'src\Isolarium.App\bin\Debug\net10.0-windows\Isolarium.exe'
$script:problems = New-Object System.Collections.Generic.List[string]
$script:started = New-Object System.Collections.Generic.List[int]

Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes, System.Drawing, System.Windows.Forms
Add-Type @'
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
public static class HbNative {
  public delegate bool EnumProc(IntPtr h, IntPtr l);
  [DllImport("user32.dll")] public static extern bool EnumWindows(EnumProc p, IntPtr l);
  [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
  [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr h, IntPtr hdc, uint flags);
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
  [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr a, int x, int y, int cx, int cy, uint f);
  [DllImport("user32.dll")] public static extern int GetWindowLong(IntPtr h, int i);
  [DllImport("user32.dll")] public static extern bool SetProcessDpiAwarenessContext(IntPtr v);
  [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int c);
  [DllImport("user32.dll")] public static extern uint GetDpiForWindow(IntPtr h);
  [DllImport("user32.dll")] public static extern IntPtr SendMessage(IntPtr h, uint m, IntPtr w, IntPtr l);
  [DllImport("user32.dll")] public static extern bool GetCursorPos(out POINT p);
  [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
  [DllImport("user32.dll")] public static extern void mouse_event(uint f, int x, int y, uint d, IntPtr e);
  [StructLayout(LayoutKind.Sequential)] public struct POINT { public int X, Y; }
  [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] public static extern uint GetLongPathName(string s, System.Text.StringBuilder l, uint n);
  [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] public static extern uint GetShortPathName(string s, System.Text.StringBuilder l, uint n);
  public static string LongPath(string p) { var b = new System.Text.StringBuilder(1024); return GetLongPathName(p, b, 1024) > 0 ? b.ToString() : p; }
  public static string ShortPath(string p) { var b = new System.Text.StringBuilder(1024); return GetShortPathName(p, b, 1024) > 0 ? b.ToString() : p; }
  [DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(IntPtr h, int a, out RECT r, int s);
  [StructLayout(LayoutKind.Sequential)] public struct RECT { public int Left, Top, Right, Bottom; }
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
Add-Type @'
public static class HbPixel {
  // Vergleich zweier 32-Bit-Bilder (gleiche Größe): null bei gleichen Pixeln, sonst Anzahl und Bereich der Unterschiede
  public static string Describe(byte[] a, byte[] b, int width) {
    int count = 0, l = int.MaxValue, t = int.MaxValue, r = -1, btm = -1;
    for (int i = 0; i + 3 < a.Length; i += 4) {
      if (a[i] == b[i] && a[i + 1] == b[i + 1] && a[i + 2] == b[i + 2] && a[i + 3] == b[i + 3]) continue;
      int p = i / 4, x = p % width, y = p / width;
      count++;
      if (x < l) l = x; if (x > r) r = x; if (y < t) t = y; if (y > btm) btm = y;
    }
    return count == 0 ? null : count + " Pixel im Bereich (" + l + "," + t + ")–(" + r + "," + btm + ")";
  }
}
'@
[HbNative]::SetProcessDpiAwarenessContext([IntPtr]-4) | Out-Null   # Koordinaten in echten Pixeln

# TEMP in langer Form: Die kurze 8.3-Form (z. B. „C:\Users\ABCDEF~1\…“) enthält einen Teil des Profilnamens, und
# --screenshot maskiert nur die lange Form. Die App bekommt dieselbe Form (die Testauswahl gilt nur unter TEMP).
$tempLong = [HbNative]::LongPath([IO.Path]::GetTempPath().TrimEnd('\'))
$work = Join-Path $tempLong $testNames.Work
# Neue Bilder zuerst hierher; in den Ordner des Handbuchs kommen nur geänderte (Pixelvergleich, siehe Update-Images)
$stage = Join-Path $tempLong 'Isolarium-Handbuchbilder'

$AE = [System.Windows.Automation.AutomationElement]
$TS = [System.Windows.Automation.TreeScope]
$CT = [System.Windows.Automation.ControlType]

# ------------------------------------------------------------------ Hilfen: UI Automation

function New-Cond($property, $value) { New-Object System.Windows.Automation.PropertyCondition($property, $value) }

function Get-ProcWindows([int]$procId) {
    foreach ($h in [HbNative]::WindowsOf($procId)) {
        try { $AE::FromHandle($h) } catch { }
    }
}

function Find-Element([int]$procId, [string]$name, [string]$id, [System.Windows.Automation.ControlType]$type, [int]$timeout = 20) {
    $conds = @()
    if ($name) { $conds += New-Cond $AE::NameProperty $name }
    if ($id) { $conds += New-Cond $AE::AutomationIdProperty $id }
    if ($type) { $conds += New-Cond $AE::ControlTypeProperty $type }
    $cond = if ($conds.Count -eq 1) { $conds[0] } else { New-Object System.Windows.Automation.AndCondition([System.Windows.Automation.Condition[]]$conds) }
    $deadline = (Get-Date).AddSeconds($timeout)
    do {
        foreach ($w in Get-ProcWindows $procId) {
            $found = $w.FindAll($TS::Descendants, $cond) | Where-Object { -not $_.Current.IsOffscreen -or $type -eq $CT::DataItem } | Select-Object -First 1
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
        if ($w) { Start-Sleep -Seconds 2; return $w }
        Start-Sleep -Milliseconds 400
    } while ((Get-Date) -lt $deadline)
    throw "Fenster nicht gefunden: $title"
}

function Close-Window($w) {
    try { $w.GetCurrentPattern([System.Windows.Automation.WindowPattern]::Pattern).Close() } catch { }
    Start-Sleep -Seconds 1
}

function Close-Popups([IntPtr]$main) {
    [HbNative]::SetForegroundWindow($main) | Out-Null
    for ($i = 0; $i -lt 3; $i++) { [System.Windows.Forms.SendKeys]::SendWait('{ESC}'); Start-Sleep -Milliseconds 300 }
    # ESC schaltet in WPF die Tastaturhinweise ein (unterstrichene Zugriffstasten, Fokusrahmen) – ein Mausklick auf eine
    # freie Stelle (Höhe der Seitenüberschrift) blendet sie wieder aus.
    $r = Get-Rect $main
    $cursor = New-Object HbNative+POINT; [HbNative]::GetCursorPos([ref]$cursor) | Out-Null
    [HbNative]::SetCursorPos($r.Left + [int](($r.Right - $r.Left) / 2), $r.Top + [int](70 * [HbNative]::GetDpiForWindow($main) / 96)) | Out-Null
    [HbNative]::mouse_event(2, 0, 0, 0, [IntPtr]::Zero); [HbNative]::mouse_event(4, 0, 0, 0, [IntPtr]::Zero)
    Start-Sleep -Milliseconds 300
    [HbNative]::SetCursorPos($cursor.X, $cursor.Y) | Out-Null
}

# Neu › Untermenü › Eintrag. Ein Untermenü geht über UI Automation gelegentlich nicht auf (es blieb zu, wenn es im
# vorigen Schritt schon offen war) – dann alle Menüs schließen und noch einmal.
# Ohne $itemKey bleibt das Untermenü offen (Bild des Menüs).
function Invoke-NewMenu([int]$procId, [IntPtr]$main, [string]$subKey, [string]$itemKey) {
    for ($try = 1; ; $try++) {
        try {
            Invoke-Element (Find-Element $procId -id 'NewButton')
            Invoke-Element (Find-Element $procId -name (T $subKey) -type $CT::MenuItem -timeout 8)
            if ($itemKey) { Invoke-Element (Find-Element $procId -name (T $itemKey) -type $CT::MenuItem -timeout 8) }
            return
        } catch {
            if ($try -ge 3) { throw }
            Close-Popups $main
        }
    }
}

function Select-Row([int]$procId, [string]$text) {
    Find-Element $procId -name $text -type $CT::Text | Out-Null   # wartet, bis die Liste geladen ist
    $walker = [System.Windows.Automation.TreeWalker]::ControlViewWalker
    $row = $null
    foreach ($w in Get-ProcWindows $procId) {
        foreach ($cell in $w.FindAll($TS::Descendants, (New-Object System.Windows.Automation.AndCondition((New-Cond $AE::NameProperty $text), (New-Cond $AE::ControlTypeProperty $CT::Text))))) {
            $e = $cell
            while ($e -and $e.Current.ControlType -ne $CT::DataItem) { $e = $walker.GetParent($e) }
            if ($e) { $row = $e; break }   # die Zelle in der Liste, nicht der Name im Detailbereich
        }
        if ($row) { break }
    }
    if (-not $row) { throw "Zeile nicht gefunden: $text" }
    $row.GetCurrentPattern([System.Windows.Automation.SelectionItemPattern]::Pattern).Select()
    Start-Sleep -Seconds 2
}

# Alle Texte eines Fensters (Namen und Werte) – für die Prüfung auf persönliche Angaben
function Get-WindowTexts($w) {
    $texts = New-Object System.Collections.Generic.List[string]
    $texts.Add($w.Current.Name)
    foreach ($e in $w.FindAll($TS::Descendants, [System.Windows.Automation.Condition]::TrueCondition)) {
        $kind = $e.Current.ControlType.ProgrammaticName -replace '^ControlType\.', ''
        # Listeneinträge (DataItem) heißen in UI Automation wie das Datenobjekt (ToString) – das ist nicht der gezeichnete
        # Text; den prüfen ihre Zellen (Text).
        if ($e.Current.Name -and $kind -ne 'DataItem') { $texts.Add("[$kind] " + $e.Current.Name) }
        try {
            if ($e.GetSupportedPatterns() -contains [System.Windows.Automation.ValuePattern]::Pattern) {
                $v = $e.GetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern).Current.Value
                if ($v) { $texts.Add("[$kind-Wert] " + $v) }
            }
        } catch { }
    }
    $texts
}

# ------------------------------------------------------------------ Hilfen: Prüfung auf persönliche Angaben

function Get-ForbiddenTerms {
    $terms = New-Object System.Collections.Generic.List[string]
    $profileShort = Split-Path ([HbNative]::ShortPath($env:USERPROFILE)) -Leaf   # 8.3-Name des Profilordners
    foreach ($v in $env:USERNAME, $env:COMPUTERNAME, $env:USERDOMAIN, $env:USERDNSDOMAIN, (Split-Path $env:USERPROFILE -Leaf), $profileShort) {
        if ($v) { $terms.Add($v); foreach ($part in $v -split '[.\-_ ]') { if ($part.Length -ge 3) { $terms.Add($part) } } }
    }
    # Server und Freigaben verbundener Netzlaufwerke
    try {
        foreach ($m in Get-CimInstance Win32_LogicalDisk -Filter 'DriveType=4') {
            if ($m.ProviderName -match '^\\\\([^\\]+)\\([^\\]+)') { $terms.Add($Matches[1]); $terms.Add($Matches[2]) }
        }
    } catch { }
    # Allgemeine Teile nicht prüfen („local“ aus „firma.local“ träfe jedes „AppData\Local“)
    $generic = @('Benutzer', 'PC01', 'SERVER', 'DOMAIN', 'User', 'Users', 'Admin', 'Administrator', 'local', 'lan',
                 'intern', 'internal', 'corp', 'home', 'com', 'net', 'org', 'de', 'workgroup', 'gruppe', 'group', 'firma',
                 'company', 'office', 'büro', 'buero', 'admin', 'admins', 'user', 'users', 'benutzer', 'windows', 'hyper')
    $terms | Where-Object { $_ -and $_ -notin $generic } | Sort-Object -Unique
}
$script:forbidden = @(Get-ForbiddenTerms)

function Test-Texts([string]$image, [string[]]$texts) {
    $bad = @()
    foreach ($t in $texts) {
        foreach ($f in $script:forbidden) {
            # als ganzes Wort (Buchstaben und Ziffern grenzen ab), sonst träfe „GES“ jedes „gespeichert“
            if ($t -match ('(?i)(?<![\p{L}\p{N}])' + [regex]::Escape($f) + '(?![\p{L}\p{N}])')) { $bad += '"' + $f + '" in "' + $t + '"' }
        }
    }
    if ($bad) {
        $list = @($bad | Select-Object -Unique)
        throw "Persönliche Angabe im Bild $image ($($list.Count)×) – " + (($list | Select-Object -First 4) -join '; ')
    }
}

# ------------------------------------------------------------------ Hilfen: Aufnahme und Markierung

function Get-Rect([IntPtr]$h) { $r = New-Object HbNative+RECT; [HbNative]::GetWindowRect($h, [ref]$r) | Out-Null; $r }

function Get-FrameRect([IntPtr]$h) {
    $r = New-Object HbNative+RECT
    if ([HbNative]::DwmGetWindowAttribute($h, 9, [ref]$r, 16) -ne 0) { $r = Get-Rect $h }
    $r
}

$script:mainWindowDpi = $null

# Hauptfenster auf die feste Größe bringen: 1440 × 900 geräteunabhängige Pixel (DIP) einschließlich unsichtbarem Rand,
# bei 125 % also 1800 × 1125 Pixel – passt auf einen Bildschirm mit 1920 × 1200 und lässt die Aktionsleiste beschriftet.
# Mehrfach, weil WPF das Fenster nach dem ersten Verschieben noch einmal auf seine Skalierung umrechnet (aus 1600 Pixeln
# wurden so 2000 – breiter als der Bildschirm, mit wechselnder Skalierung am Rand zum Nachbarbildschirm) und Windows
# ein Fenster am Bildschirmrand auch maximieren kann. Bilder mit unterschiedlicher Skalierung in einem Lauf passen
# nicht zusammen – das meldet das Skript am Ende.
function Set-MainWindowSize([IntPtr]$h) {
    for ($i = 0; $i -lt 5; $i++) {
        [HbNative]::ShowWindow($h, 9) | Out-Null   # SW_RESTORE: nie maximiert aufnehmen
        $dpi = [HbNative]::GetDpiForWindow($h)
        $cx = [int][Math]::Round(1440 * $dpi / 96); $cy = [int][Math]::Round(900 * $dpi / 96)
        [HbNative]::SetWindowPos($h, [IntPtr]::Zero, 20, 10, $cx, $cy, 0x14) | Out-Null
        Start-Sleep -Milliseconds 400
        $r = Get-Rect $h
        if (($r.Right - $r.Left) -eq $cx -and ($r.Bottom - $r.Top) -eq $cy -and [HbNative]::GetDpiForWindow($h) -eq $dpi) { break }
    }
    $dpi = [HbNative]::GetDpiForWindow($h)
    if (-not $script:mainWindowDpi) { $script:mainWindowDpi = $dpi }
    elseif ($dpi -ne $script:mainWindowDpi) {
        $script:problems.Add("Skalierung des Fensters hat sich im Lauf geändert ($($script:mainWindowDpi) → $dpi dpi) – Bilder passen nicht zusammen.")
    }
}

# Fenster mit Schreibrichtung rechts nach links (WS_EX_LAYOUTRTL)
function Test-RightToLeft([IntPtr]$h) { ([HbNative]::GetWindowLong($h, -20) -band 0x400000) -ne 0 }

function Get-WindowBitmap([IntPtr]$h) {
    $r = Get-Rect $h
    $bmp = New-Object System.Drawing.Bitmap ($r.Right - $r.Left), ($r.Bottom - $r.Top)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $hdc = $g.GetHdc(); [HbNative]::PrintWindow($h, $hdc, 2) | Out-Null; $g.ReleaseHdc($hdc); $g.Dispose()
    # Rechts-nach-links-Fenster (WS_EX_LAYOUTRTL) liefert PrintWindow seitenverkehrt
    if (Test-RightToLeft $h) { $bmp.RotateFlip([System.Drawing.RotateFlipType]::RotateNoneFlipX) }
    $bmp
}

<#
  Nimmt ein Fenster auf (ohne unsichtbaren Rand), setzt offene Menüs des Prozesses dazu, zeichnet Markierungen und
  prüft die Texte. $Markers: Liste von @{ Rect = [System.Windows.Rect] (Bildschirm); N = Nummer }.
#>
function Save-Shot([string]$name, $window, [int]$procId, $markers = @(), [switch]$WithPopups, [string[]]$ExpectMenuItems = @()) {
    $h = [IntPtr]$window.Current.NativeWindowHandle
    if ($window.Current.Name -eq 'Isolarium' -and -not $WithPopups) { Set-MainWindowSize $h }   # Popups schlössen sich
    if (-not $WithPopups) { [HbNative]::SetForegroundWindow($h) | Out-Null }   # bei offenem Menü schon vorn (Step)
    # Gleiche Bilder unabhängig davon, wer gerade den Vordergrund hat und wo die Maus steht: Titelleiste immer aktiv
    # zeichnen (WM_NCACTIVATE) und den Mauszeiger für die Aufnahme in die linke obere Ecke setzen (kein Hover-Effekt).
    # Beides nicht bei offenem Menü: Es schlösse sich.
    $cursor = New-Object HbNative+POINT; [HbNative]::GetCursorPos([ref]$cursor) | Out-Null
    if (-not $WithPopups) {
        [HbNative]::SendMessage($h, 0x86, [IntPtr]1, [IntPtr]::Zero) | Out-Null
        [HbNative]::SetCursorPos(0, 0) | Out-Null
    }
    try {   # bis zum Ende der Aufnahme (Mauszeiger zurück)
    Start-Sleep -Milliseconds 600
    $outer = Get-Rect $h; $frame = Get-FrameRect $h
    $full = Get-WindowBitmap $h
    $cropRect = New-Object System.Drawing.Rectangle ($frame.Left - $outer.Left), ($frame.Top - $outer.Top), ($frame.Right - $frame.Left), ($frame.Bottom - $frame.Top)
    $main = $full.Clone($cropRect, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb); $full.Dispose()
    $texts = @(Get-WindowTexts $window)
    # Popups (Menüs) einsammeln: Bild und Lage auf dem Bildschirm
    $pieces = @()
    $popupTexts = @()
    if ($WithPopups) {
        foreach ($p in Get-ProcWindows $procId | Where-Object { $_.Current.ClassName -eq 'Popup' }) {
            $ph = [IntPtr]$p.Current.NativeWindowHandle
            $pr = Get-Rect $ph
            $pb = Get-WindowBitmap $ph
            # Das Popup-Fenster ist größer als das Menü (Platz für den Schatten); PrintWindow liefert diesen durchsichtigen
            # Rand schwarz. Deshalb nur den Bereich des Inhalts übernehmen und reines Schwarz (Ecken) durchsichtig machen –
            # Text der Oberfläche ist nie reines Schwarz.
            # Inhalt = alle Menüeinträge zusammen, plus Rand für den Rahmen des Menüs
            $src = New-Object System.Drawing.Rectangle 0, 0, $pb.Width, $pb.Height
            $items = @($p.FindAll($TS::Children, [System.Windows.Automation.Condition]::TrueCondition) |
                ForEach-Object { $_.Current.BoundingRectangle } | Where-Object { -not $_.IsEmpty -and $_.Width -gt 0 })
            if ($items) {
                $l = ($items | ForEach-Object Left | Measure-Object -Minimum).Minimum - 8
                $tp = ($items | ForEach-Object Top | Measure-Object -Minimum).Minimum - 8
                $r = ($items | ForEach-Object Right | Measure-Object -Maximum).Maximum + 8
                $b = ($items | ForEach-Object Bottom | Measure-Object -Maximum).Maximum + 8
                $content = New-Object System.Drawing.Rectangle ([int]$l - $pr.Left), ([int]$tp - $pr.Top), ([int]($r - $l)), ([int]($b - $tp))
                $src = [System.Drawing.Rectangle]::Intersect($src, $content)
            }
            $piece = $pb.Clone($src, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb); $pb.Dispose()
            $piece.MakeTransparent([System.Drawing.Color]::FromArgb(0, 0, 0))
            $pieces += [pscustomobject]@{ Bitmap = $piece; X = $pr.Left + $src.Left; Y = $pr.Top + $src.Top }
            $popupTexts += @(Get-WindowTexts $p)
        }
        $texts += $popupTexts
        # Ein Menü schließt sich, wenn ein anderes Fenster den Vordergrund nimmt – dann wiederholt Step den Schritt
        if (-not $pieces) { throw 'Das Menü ist nicht (mehr) offen.' }
        # Offen heißt: die erwarteten Einträge (auch die des Untermenüs) sind im aufgenommenen Menü zu sehen
        $missing = @($ExpectMenuItems | Where-Object { $e = $_; -not ($popupTexts | Where-Object { $_ -and $_.Contains($e) }) })
        if ($missing) { throw ('Menü nicht vollständig offen, es fehlt: ' + ($missing -join ', ')) }
    }
    } finally { [HbNative]::SetCursorPos($cursor.X, $cursor.Y) | Out-Null }
    # Leinwand: Fenster plus herausragende Menüs (z. B. das hohe Sprachmenü über dem Fensterrand), Rest durchsichtig
    $left = $frame.Left; $top = $frame.Top; $right = $frame.Right; $bottom = $frame.Bottom
    foreach ($pc in $pieces) {
        $left = [Math]::Min($left, $pc.X); $top = [Math]::Min($top, $pc.Y)
        $right = [Math]::Max($right, $pc.X + $pc.Bitmap.Width); $bottom = [Math]::Max($bottom, $pc.Y + $pc.Bitmap.Height)
    }
    $bmp = New-Object System.Drawing.Bitmap ([int]($right - $left)), ([int]($bottom - $top)), ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = 'AntiAlias'; $g.TextRenderingHint = 'AntiAliasGridFit'
    $g.DrawImage($main, ($frame.Left - $left), ($frame.Top - $top), $main.Width, $main.Height)
    # Fensterrand: Ohne Mica (Screenshot-Modus) liefert PrintWindow den 1-Pixel-Rahmen schwarz – hell nachzeichnen, wie
    # Windows 11 ihn im hellen Design zeigt
    $g.DrawRectangle((New-Object System.Drawing.Pen ([System.Drawing.Color]::FromArgb(204, 204, 204)), 1),
        ($frame.Left - $left), ($frame.Top - $top), ($main.Width - 1), ($main.Height - 1))
    $main.Dispose()
    foreach ($pc in $pieces) { $g.DrawImage($pc.Bitmap, ($pc.X - $left), ($pc.Y - $top), $pc.Bitmap.Width, $pc.Bitmap.Height); $pc.Bitmap.Dispose() }
    # Markierungen: roter Rahmen, Nummer im roten Kreis links oben – bei gespiegelter Oberfläche rechts oben (dort
    # beginnt die Leserichtung)
    $rtlWindow = Test-RightToLeft $h
    $red = [System.Drawing.Color]::FromArgb(220, 38, 38)
    $pen = New-Object System.Drawing.Pen $red, 3
    $font = New-Object System.Drawing.Font 'Segoe UI', 11, ([System.Drawing.FontStyle]::Bold), ([System.Drawing.GraphicsUnit]::Pixel)
    foreach ($m in $markers) {
        $x = [int]($m.Rect.Left - $left) - 4; $y = [int]($m.Rect.Top - $top) - 4
        $w = [int]$m.Rect.Width + 8; $hh = [int]$m.Rect.Height + 8
        $g.DrawRectangle($pen, $x, $y, $w, $hh)
        $d = 24; $cy = [Math]::Max(0, $y - $d / 2)
        $cx = if ($rtlWindow) { [Math]::Min($bmp.Width - $d, $x + $w - $d / 2) } else { [Math]::Max(0, $x - $d / 2) }
        $g.FillEllipse((New-Object System.Drawing.SolidBrush $red), $cx, $cy, $d, $d)
        $g.DrawEllipse((New-Object System.Drawing.Pen ([System.Drawing.Color]::White), 2), $cx, $cy, $d, $d)
        $sf = New-Object System.Drawing.StringFormat; $sf.Alignment = 'Center'; $sf.LineAlignment = 'Center'
        $g.DrawString([string]$m.N, $font, [System.Drawing.Brushes]::White, (New-Object System.Drawing.RectangleF $cx, ($cy + 0.5), $d, $d), $sf)
    }
    $g.Dispose()
    $file = Get-ShotPath $name
    $bmp.Save($file, [System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
    try { Test-Texts $name $texts }
    catch {
        # Verworfene Bilder nur auf Wunsch zum Ansehen aufheben (nie im Ausgabeordner)
        if ($RejectedDirectory) { New-Item -ItemType Directory -Force $RejectedDirectory | Out-Null; Move-Item $file (Join-Path $RejectedDirectory "$name.png") -Force }
        throw
    }
    Write-Host "  Bild: $name.png"
}

function Get-ElRect($el) { $el.Current.BoundingRectangle }
function Join-Rect($a, $b) {
    $l = [Math]::Min($a.Left, $b.Left); $t = [Math]::Min($a.Top, $b.Top)
    New-Object System.Windows.Rect $l, $t, ([Math]::Max($a.Right, $b.Right) - $l), ([Math]::Max($a.Bottom, $b.Bottom) - $t)
}
function Marker($rect, [int]$n) { @{ Rect = $rect; N = $n } }

# Bilder ohne Sprachbezug (für alle Handbücher gleich) liegen in images\alle
$script:sharedImages = @('19-uebersicht-arabisch')
function Get-ShotPath([string]$name) {
    $dir = if ($name -in $script:sharedImages) { Join-Path $stage 'alle' } else { Join-Path $stage $Language }
    New-Item -ItemType Directory -Force $dir | Out-Null
    Join-Path $dir "$name.png"
}

# ------------------------------------------------------------------ Pixelvergleich

# Unterschied zweier PNGs: $null, wenn die Pixel gleich sind, sonst Anzahl und umschließendes Rechteck der
# geänderten Pixel (oder „Größe“). Gleiche Pixel bei anderem Dateiinhalt (z. B. anderer Kompression) zählen als gleich.
function Compare-Png([string]$a, [string]$b) {
    $x = New-Object System.Drawing.Bitmap $a; $y = New-Object System.Drawing.Bitmap $b
    try {
        if ($x.Width -ne $y.Width -or $x.Height -ne $y.Height) { return "Größe $($y.Width)×$($y.Height) → $($x.Width)×$($x.Height)" }
        $rect = New-Object System.Drawing.Rectangle 0, 0, $x.Width, $x.Height
        $fmt = [System.Drawing.Imaging.PixelFormat]::Format32bppArgb
        $dx = $x.LockBits($rect, 'ReadOnly', $fmt); $dy = $y.LockBits($rect, 'ReadOnly', $fmt)
        try {
            $n = $dx.Stride * $x.Height
            $bx = New-Object byte[] $n; $by = New-Object byte[] $n
            [Runtime.InteropServices.Marshal]::Copy($dx.Scan0, $bx, 0, $n)
            [Runtime.InteropServices.Marshal]::Copy($dy.Scan0, $by, 0, $n)
        } finally { $x.UnlockBits($dx); $y.UnlockBits($dy) }
        [HbPixel]::Describe($bx, $by, $dx.Stride / 4)
    } finally { $x.Dispose(); $y.Dispose() }
}

# Neue Bilder aus $stage in den Ordner des Handbuchs: nur neue und geänderte; gleiche Pixel lassen die alte Datei
# stehen (das Repository wächst nur um wirklich geänderte Bilder).
function Update-Images {
    foreach ($sub in Get-ChildItem $stage -Directory -ErrorAction SilentlyContinue) {
        $target = Join-Path $OutputDirectory $sub.Name
        New-Item -ItemType Directory -Force $target | Out-Null
        foreach ($f in Get-ChildItem $sub.FullName -Filter '*.png' | Sort-Object Name) {
            $old = Join-Path $target $f.Name
            $label = "$($sub.Name)\$($f.Name)"
            if (-not (Test-Path $old)) { Copy-Item $f.FullName $old; Write-Host "  neu:         $label"; continue }
            $diff = Compare-Png $f.FullName $old
            if ($null -eq $diff) { Write-Host "  unverändert: $label" }
            else { Copy-Item $f.FullName $old -Force; Write-Host "  geändert:    $label – $diff" }
        }
    }
}

# Ein Bild; Fehler werden gesammelt, die übrigen Bilder entstehen trotzdem
function Step([string]$name, [scriptblock]$body, [int]$Retries = 1) {
    # Vor jedem Schritt das Hauptfenster auf die feste Größe bringen – auch für Bilder mit geöffnetem Menü
    $main = Get-Variable app -ValueOnly -ErrorAction SilentlyContinue
    if ($main -and $main.Handle) { Set-MainWindowSize $main.Handle }
    # Fenster vor dem Schritt nach vorn: Wird es erst bei offenem Menü aktiviert, schließt WPF das Menü
    if ($main -and $main.Handle) { [HbNative]::SetForegroundWindow($main.Handle) | Out-Null; Start-Sleep -Milliseconds 200 }
    # Mauszeiger beiseite, bevor ein Menü aufgeht: Ein Zeiger über dem Menü öffnet sonst ein anderes Untermenü oder
    # schließt es (nach dem Öffnen darf er nicht mehr bewegt werden – das schlösse das Menü).
    [HbNative]::SetCursorPos(0, 0) | Out-Null
    # Weitere Versuche, wenn etwas dazwischenkam (z. B. ein Menü, das sich durch ein anderes Fenster geschlossen hat);
    # Bilder mit offenem Menü bis zu dreimal wiederholen (-Retries 3), erst dann gilt der Schritt als gescheitert
    for ($try = 1; ; $try++) {
        try { & $body; return }
        catch {
            if ($try -le $Retries) {
                Write-Warning "$name – $($_.Exception.Message) – Wiederholung $try von $Retries"
                # Neu aufsetzen wie vor dem ersten Versuch: Menüs zu, Fenster nach vorn, Mauszeiger beiseite
                if ($main -and $main.Handle) {
                    Close-Popups $main.Handle
                    Start-Sleep -Milliseconds 500
                    [HbNative]::SetForegroundWindow($main.Handle) | Out-Null
                    Start-Sleep -Milliseconds 300
                }
                [HbNative]::SetCursorPos(0, 0) | Out-Null
                continue
            }
            $script:problems.Add("$name – $($_.Exception.Message)")
            Write-Warning "$name – $($_.Exception.Message)"
            $f = Get-ShotPath $name
            if (Test-Path $f) { Remove-Item $f }
            return
        }
    }
}

# ------------------------------------------------------------------ App starten

function Start-App([string]$culture = 'de', [string]$pickFile = '', [string]$pickFolder = '') {
    $env:ISOLARIUM_THEME = 'Light'
    $env:ISOLARIUM_UI_CULTURE = $culture
    $env:ISOLARIUM_TEST_PICK_FILE = $pickFile
    $env:ISOLARIUM_TEST_PICK_FOLDER = $pickFolder
    $oldTemp = $env:TEMP; $oldTmp = $env:TMP
    $env:TEMP = $tempLong; $env:TMP = $tempLong
    try { $p = Start-Process $appExe -ArgumentList '--screenshot' -PassThru }
    finally {
        $env:TEMP = $oldTemp; $env:TMP = $oldTmp
        Remove-Item Env:ISOLARIUM_THEME, Env:ISOLARIUM_UI_CULTURE, Env:ISOLARIUM_TEST_PICK_FILE, Env:ISOLARIUM_TEST_PICK_FOLDER -ErrorAction SilentlyContinue
    }
    $script:started.Add($p.Id)
    $deadline = (Get-Date).AddSeconds(60)
    do {
        Start-Sleep -Milliseconds 500
        $w = Get-ProcWindows $p.Id | Where-Object { $_.Current.ClassName -ne 'Popup' } | Select-Object -First 1
    } while (-not $w -and (Get-Date) -lt $deadline)
    if (-not $w) { throw 'Hauptfenster der App erscheint nicht.' }
    if ($w.Current.Name -ne 'Isolarium') { throw ("Statt der Übersicht erscheint '{0}' (fehlen Hyper-V-Rechte?)." -f $w.Current.Name) }
    $h = [IntPtr]$w.Current.NativeWindowHandle
    Set-MainWindowSize $h
    Find-Element $p.Id -name $vmName -type $CT::Text -timeout 60 | Out-Null   # Übersicht geladen
    Start-Sleep -Seconds 2
    @{ Process = $p; Window = $w; Handle = $h }
}

function Stop-App($app) {
    if ($app -and -not $app.Process.HasExited) { Stop-Process -Id $app.Process.Id -Force; Start-Sleep -Seconds 2 }
}

# ------------------------------------------------------------------ Testeinträge

function New-TestData {
    if (Get-VM -Name $vmName -ErrorAction SilentlyContinue) { throw "Es gibt schon eine VM '$vmName' – bitte erst prüfen und von Hand entfernen." }
    if (Test-Path $work) { Remove-Item $work -Recurse -Force }
    New-Item -ItemType Directory -Force $work, "$work\$($testNames.Shares)\$($testNames.ReadOnly)", "$work\$($testNames.Shares)\$($testNames.ReadWrite)", "$work\$($testNames.Images)", "$work\Export", "$work\$($testNames.Import)\TEST-Linux" | Out-Null

    if (Test-Path $dataDir) {
        if (Test-Path $dataBackup) { throw "Sicherung $dataBackup gibt es schon – bitte erst prüfen." }
        Rename-Item $dataDir $dataBackup
        Write-Host "Vorhandene Daten beiseitegelegt: $dataBackup"
    }
    New-Item -ItemType Directory -Force "$dataDir\Sandbox\Profile" | Out-Null

    Write-Host 'Testeinträge anlegen …'
    New-VM -Name $vmName -Generation 2 -MemoryStartupBytes 4GB -NoVHD | Out-Null
    Set-VMProcessor -VMName $vmName -Count 2
    # Realistischer Höchstwert: Die Vorgabe von New-VM (1 TB) sähe in den Bildern seltsam aus
    Set-VMMemory -VMName $vmName -DynamicMemoryEnabled $true -MinimumBytes 512MB -StartupBytes 4GB -MaximumBytes 8GB
    Checkpoint-VM -Name $vmName -SnapshotName $testNames.Checkpoint
    Export-VM -Name $vmName -Path "$work\Export"
    New-VHD -Path "$work\$($testNames.Images)\$($testNames.Image)" -SizeBytes 1GB -Dynamic | Out-Null
    $images = @(@{ Path = "$work\$($testNames.Images)\$($testNames.Image)"; AddedAt = (Get-Date).ToString('o') })
    [IO.File]::WriteAllText("$dataDir\systemabbilder.json", (ConvertTo-Json @($images)))

    $wsb = @"
<Configuration>
  <Networking>Enable</Networking>
  <MemoryInMB>4096</MemoryInMB>
  <MappedFolders>
    <MappedFolder><HostFolder>$work\$($testNames.Shares)\$($testNames.ReadOnly)</HostFolder><ReadOnly>true</ReadOnly></MappedFolder>
    <MappedFolder><HostFolder>$work\$($testNames.Shares)\$($testNames.ReadWrite)</HostFolder><ReadOnly>false</ReadOnly></MappedFolder>
  </MappedFolders>
</Configuration>
"@
    [IO.File]::WriteAllText("$dataDir\Sandbox\Profile\TEST-Browser.wsb", $wsb)
    [IO.File]::WriteAllText("$work\TEST-Office.wsb", "<Configuration>`r`n  <Networking>Disable</Networking>`r`n  <ClipboardRedirection>Disable</ClipboardRedirection>`r`n</Configuration>")

    $qemu = @((Get-Command qemu-img -ErrorAction SilentlyContinue).Source, "$env:ProgramFiles\qemu\qemu-img.exe") | Where-Object { $_ -and (Test-Path $_) } | Select-Object -First 1
    if ($qemu) {
        & $qemu create -q -f vmdk "$work\$($testNames.Import)\TEST-Linux\TEST-Linux.vmdk" 64M
        [IO.File]::WriteAllText("$work\$($testNames.Import)\TEST-Linux\TEST-Linux.vmx", @"
.encoding = "UTF-8"
config.version = "8"
virtualHW.version = "19"
displayName = "TEST-Linux"
guestOS = "ubuntu-64"
firmware = "efi"
memsize = "2048"
numvcpus = "2"
scsi0.present = "TRUE"
scsi0.virtualDev = "lsisas1068"
scsi0:0.present = "TRUE"
scsi0:0.fileName = "TEST-Linux.vmdk"
ethernet0.present = "TRUE"
"@)
    } else { $script:problems.Add('qemu-img nicht gefunden – Bild der Übernahme fehlt.') }
}

function Remove-TestData {
    Write-Host 'Testeinträge entfernen …'
    foreach ($procId in $script:started) { Stop-Process -Id $procId -Force -ErrorAction SilentlyContinue }
    Start-Sleep -Seconds 2
    if (Get-VM -Name $vmName -ErrorAction SilentlyContinue) {
        Stop-VM -Name $vmName -TurnOff -Force -ErrorAction SilentlyContinue
        Remove-VM -Name $vmName -Force
    }
    if (Test-Path $work) { Remove-Item $work -Recurse -Force }
    if (Test-Path $dataDir) { Remove-Item $dataDir -Recurse -Force }
    if (Test-Path $dataBackup) { Rename-Item $dataBackup $dataDir; Write-Host 'Vorhandene Daten zurückgelegt.' }
}

# ------------------------------------------------------------------ Bilder der App

function New-AppImages {
    $pickVmx = "$work\$($testNames.Import)\TEST-Linux\TEST-Linux.vmx"
    $pickExport = Join-Path "$work\Export" $vmName
    $app = Start-App $Language $pickVmx $pickExport
    $procId = $app.Process.Id
    try {
        Step '01-uebersicht' {
            Select-Row $procId $vmName
            $grid = Find-Element $procId -id 'EntryGrid'
            $checkpointHeading = Find-Element $procId -name (T 'Overview_Checkpoints') -type $CT::Text
            $gr = Get-ElRect $grid; $cr = Get-ElRect $checkpointHeading; $fr = Get-FrameRect $app.Handle
            # Details neben der Liste: rechts davon, bei Schreibrichtung rechts nach links (gespiegelt) links davon
            if (Test-RightToLeft $app.Handle) { $dl = $fr.Left + 26; $dw = $gr.Left - 18 - $dl }
            else { $dl = $gr.Right + 18; $dw = $fr.Right - 26 - $dl }
            $details = New-Object System.Windows.Rect $dl, $gr.Top, $dw, ($cr.Top - 22 - $gr.Top)
            $checkpoints = New-Object System.Windows.Rect $dl, ($cr.Top - 12), $dw, ($gr.Bottom - $cr.Top + 12)
            $actions = Join-Rect (Get-ElRect (Find-Element $procId -name (T 'Overview_Toolbar_Start') -type $CT::Button)) (Get-ElRect (Find-Element $procId -name (T 'Overview_Toolbar_Refresh') -type $CT::Button))
            $filter = Join-Rect (Get-ElRect (Find-Element $procId -name (T 'Overview_Filter_Show') -type $CT::Text)) (Get-ElRect (Find-Element $procId -name (T 'Overview_Filter_Images') -type $CT::RadioButton))
            Save-Shot '01-uebersicht' $app.Window $procId @(
                (Marker (Get-ElRect (Find-Element $procId -id 'NewButton')) 1),
                (Marker (Get-ElRect (Find-Element $procId -id 'HelpButton')) 2),
                (Marker $actions 3), (Marker $filter 4), (Marker $gr 5), (Marker $details 6), (Marker $checkpoints 7),
                (Marker (Get-ElRect (Find-Element $procId -id 'LanguageButton')) 8))
        }
        Step '02-menue-neu' {
            Invoke-NewMenu $procId $app.Handle 'Overview_New_Vm_Name'
            # Warten, bis das Untermenü aufgeklappt ist (sein erster Eintrag ist sichtbar)
            Find-Element $procId -name (T 'Overview_New_Vm_CreateName') -type $CT::MenuItem -timeout 5 | Out-Null
            Start-Sleep -Milliseconds 500
            Save-Shot '02-menue-neu' $app.Window $procId -WithPopups -ExpectMenuItems @((T 'Overview_New_Vm_Name'), (T 'Overview_New_Vm_CreateName'))
            Close-Popups $app.Handle
        } -Retries 3
        Step '03-menue-hilfe' {
            # Der Klick setzt nur IsOpen = true (kein Umschalten) – geht das Menü nicht auf, einfach noch einmal auslösen
            for ($open = 1; ; $open++) {
                Invoke-Element (Find-Element $procId -id 'HelpButton')
                try { Find-Element $procId -name (T 'Help_About') -type $CT::MenuItem -timeout 3 | Out-Null; break }
                catch { if ($open -ge 3) { throw } }
            }
            Start-Sleep -Milliseconds 300
            Save-Shot '03-menue-hilfe' $app.Window $procId -WithPopups -ExpectMenuItems @((T 'Help_About'), (T 'Help_Support'))
            Close-Popups $app.Handle
        } -Retries 3
        Step '04-neue-vm' {
            Invoke-NewMenu $procId $app.Handle 'Overview_New_Vm_Name' 'Overview_New_Vm_CreateName'
            $dlg = Wait-Window $procId (T 'NewVm_Title')
            $preset = Find-Element $procId -name (T 'NewVm_Windows11Preset') -type $CT::Button
            Invoke-Element $preset
            $nameBox = $dlg.FindFirst($TS::Descendants, (New-Cond $AE::ControlTypeProperty $CT::Edit))
            $nameBox.GetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern).SetValue($testNames.NewVm)
            Start-Sleep -Seconds 1
            Save-Shot '04-neue-vm' $dlg $procId @(
                (Marker (Get-ElRect $nameBox) 1), (Marker (Get-ElRect $preset) 2),
                (Marker (Get-ElRect (Find-Element $procId -name (T 'NewVm_Create') -type $CT::Button)) 3))
            Invoke-Element (Find-Element $procId -name (T 'Common_Cancel') -type $CT::Button)
            Close-Window $dlg
        }
        Step '05-vm-loeschen' {
            Select-Row $procId $vmName
            $delete = Find-Element $procId -name (T 'Overview_Toolbar_Delete') -type $CT::Button
            if ((Get-ElRect $delete).Top -gt (Get-FrameRect $app.Handle).Top + 200) { throw 'Knopf „Löschen“ der Aktionsleiste nicht eindeutig.' }
            Invoke-Element $delete
            $dlg = Wait-Window $procId (T 'DeleteVm_Title')
            Save-Shot '05-vm-loeschen' $dlg $procId
            Close-Window $dlg   # nie „Löschen“ im Dialog
        }
        Step '06-sandbox-details' {
            Select-Row $procId 'TEST-Browser'
            Save-Shot '06-sandbox-details' $app.Window $procId @(
                (Marker (Get-ElRect (Find-Element $procId -name (T 'Overview_Toolbar_Start') -type $CT::Button)) 1),
                (Marker (Get-ElRect (Find-Element $procId -name (T 'Overview_Toolbar_Edit') -type $CT::Button)) 2))
        }
        Step '07-sandbox-profil' {
            Select-Row $procId 'TEST-Browser'
            Invoke-Element (Find-Element $procId -name (T 'Overview_Toolbar_Edit') -type $CT::Button)
            $dlg = Wait-Window $procId (T 'SandboxProfile_TitleEdit' @{ name = 'TEST-Browser' })
            Start-Sleep -Seconds 3   # Prüfungen laufen
            $write = $dlg.FindAll($TS::Descendants, (New-Cond $AE::ControlTypeProperty $CT::CheckBox)) | Select-Object -First 2
            $markers = @((Marker (Get-ElRect (Find-Element $procId -name (T 'SandboxProfile_AddFolder') -type $CT::Button)) 1),
                         (Marker (Get-ElRect (Find-Element $procId -name (T 'SandboxProfile_AddDrive') -type $CT::Button)) 2))
            if ($write) { $markers += Marker (Join-Rect (Get-ElRect $write[0]) (Get-ElRect $write[-1])) 3 }
            Save-Shot '07-sandbox-profil' $dlg $procId $markers
            $adv = Find-Element $procId -name (T 'SandboxProfile_Advanced')
            if ($adv.GetSupportedPatterns() -contains [System.Windows.Automation.ExpandCollapsePattern]::Pattern) {
                $adv.GetCurrentPattern([System.Windows.Automation.ExpandCollapsePattern]::Pattern).Expand()
            }
            $sv = $dlg.FindAll($TS::Descendants, (New-Cond $AE::IsScrollPatternAvailableProperty $true)) | Select-Object -First 1
            if ($sv) { $sv.GetCurrentPattern([System.Windows.Automation.ScrollPattern]::Pattern).SetScrollPercent(-1, 100) }
            Start-Sleep -Seconds 1
            $adv = Find-Element $procId -name (T 'SandboxProfile_Advanced')
            Save-Shot '08-sandbox-erweitert' $dlg $procId @(
                (Marker (Get-ElRect $adv) 1),
                (Marker (Get-ElRect (Find-Element $procId -name (T 'SandboxProfile_Recheck') -type $CT::Button)) 2))
            Invoke-Element (Find-Element $procId -name (T 'Common_Cancel') -type $CT::Button)
            Close-Window $dlg
        }
        Step '10-systemabbild' {
            Invoke-NewMenu $procId $app.Handle 'Overview_New_Image_Name' 'Overview_New_Image_CreateName'
            $dlg = Wait-Window $procId (T 'SystemImage_Title')
            # Zielordner bewusst leer: Mit Ziel zeigten die Prüfungen freien und belegten Platz dieses Rechners.
            $browse = Find-Element $procId -name (T 'Common_Browse') -type $CT::Button
            Start-Sleep -Seconds 4   # Prüfungen und Laufwerke
            Save-Shot '10-systemabbild' $dlg $procId @(
                (Marker (Get-ElRect $browse) 1),
                (Marker (Get-ElRect (Find-Element $procId -name (T 'SystemImage_Recheck') -type $CT::Button)) 2))
            Close-Window $dlg
        }
        Step '11-hyperv-import' {
            Invoke-NewMenu $procId $app.Handle 'Overview_New_Vm_Name' 'Overview_New_Vm_ImportName'
            $dlg = Wait-Window $procId (T 'Import_Title')
            Start-Sleep -Seconds 4
            Save-Shot '11-hyperv-import' $dlg $procId
            Close-Window $dlg
        }
        if (Test-Path $pickVmx) {
            Step '12-uebernahme' {
                Invoke-NewMenu $procId $app.Handle 'Overview_New_Vm_Name' 'Overview_New_Vm_AdoptName'
                $dlg = Wait-Window $procId (T 'Adopt_Title')
                Start-Sleep -Seconds 4
                Save-Shot '12-uebernahme' $dlg $procId
                Close-Window $dlg
            }
        }
        Step '13-sprachmenue' {
            $button = Find-Element $procId -id 'LanguageButton'
            Invoke-Element $button
            Start-Sleep -Seconds 1
            # Ist der Bildschirm niedriger als das Menü, rollt WPF es – an den Anfang („Wie System“) rollen
            foreach ($p in Get-ProcWindows $procId | Where-Object { $_.Current.ClassName -eq 'Popup' }) {
                foreach ($s in $p.FindAll($TS::Subtree, [System.Windows.Automation.Condition]::TrueCondition)) {
                    if ($s.GetSupportedPatterns() -contains [System.Windows.Automation.ScrollPattern]::Pattern) {
                        $sp = $s.GetCurrentPattern([System.Windows.Automation.ScrollPattern]::Pattern)
                        if ($sp.Current.VerticallyScrollable) { $sp.SetScrollPercent(-1, 0) }
                    }
                }
            }
            Start-Sleep -Milliseconds 500
            # „Wie System (…)“ sichtbar? Die Sprache in der Klammer hängt vom Rechner ab – nur der Anfang zählt.
            $systemText = T 'Language_System'
            $systemPrefix = $systemText.Substring(0, $systemText.IndexOf('{language}')).TrimEnd('(', '（', ' ')
            $menu = Get-ProcWindows $procId | Where-Object { $_.Current.ClassName -eq 'Popup' }
            $first = @($menu | ForEach-Object { $_.FindAll($TS::Descendants, (New-Cond $AE::ControlTypeProperty $CT::MenuItem)) } |
                Where-Object { $_.Current.Name.StartsWith($systemPrefix) -and -not $_.Current.IsOffscreen })
            if (-not $first) { throw ('Menüeintrag „' + $systemPrefix + ' …“ nicht sichtbar.') }
            Save-Shot '13-sprachmenue' $app.Window $procId @((Marker (Get-ElRect $button) 1)) -WithPopups -ExpectMenuItems @($systemPrefix)
            Close-Popups $app.Handle
        } -Retries 3
    } finally { Stop-App $app }

    # Eigener Start: Die Dateiauswahl ist für einen Lauf fest (vorhandenes .wsb-Profil)
    $app = Start-App $Language "$work\TEST-Office.wsb"
    $procId = $app.Process.Id
    try {
        Step '09-sandbox-hinzufuegen' {
            Invoke-NewMenu $procId $app.Handle 'Overview_New_Sandbox_Name' 'Overview_New_Sandbox_ExistingName'
            $dlg = Wait-Window $procId (T 'AddSandboxProfile_WindowTitle')
            Save-Shot '09-sandbox-hinzufuegen' $dlg $procId
            Close-Window $dlg
        }
    } finally { Stop-App $app }

    # Arabisch (rechts nach links) – ein gemeinsames Bild für alle Handbücher. Nur im deutschen Lauf: Die TEST-Einträge
    # heißen je nach Sprache des Laufs anders, das Bild wechselte sonst mit jedem Lauf.
    if ($Language -eq 'de') {
        $app = Start-App 'ar'
        $procId = $app.Process.Id
        try {
            Step '19-uebersicht-arabisch' {
                Select-Row $procId $vmName
                Save-Shot '19-uebersicht-arabisch' $app.Window $procId
            }
        } finally { Stop-App $app }
    }
}

# ------------------------------------------------------------------ Bilder aus der Windows Sandbox

function New-SandboxImages {
    if (-not (Get-Command wsb -ErrorAction SilentlyContinue)) { $script:problems.Add('Windows Sandbox (wsb.exe) fehlt – Setup-Bilder fehlen.'); return }
    if (-not $SetupExe) {
        Write-Host 'Setup bauen (scripts\Publish-Release.ps1) …'
        & (Join-Path $PSScriptRoot 'Publish-Release.ps1') -OutputDirectory "$work\Paket" | Out-Host
        $SetupExe = Get-ChildItem "$work\Paket" -Filter 'Isolarium-*-Setup.exe' | Select-Object -First 1 -ExpandProperty FullName
    }
    $in = Join-Path $work 'Sandbox\in'; $out = Join-Path $work 'Sandbox\out'
    New-Item -ItemType Directory -Force $in, $out | Out-Null
    Copy-Item $SetupExe (Join-Path $in 'Isolarium-Setup.exe')
    Copy-Item (Join-Path $PSScriptRoot 'HandbuchBilder-Sandbox.ps1') $in
    $wsbFile = Join-Path $work 'Sandbox\Handbuch.wsb'
    [IO.File]::WriteAllText($wsbFile, @"
<Configuration>
  <Networking>Disable</Networking>
  <ClipboardRedirection>Disable</ClipboardRedirection>
  <MappedFolders>
    <MappedFolder><HostFolder>$in</HostFolder><SandboxFolder>C:\Handbuch\in</SandboxFolder><ReadOnly>true</ReadOnly></MappedFolder>
    <MappedFolder><HostFolder>$out</HostFolder><SandboxFolder>C:\Handbuch\out</SandboxFolder><ReadOnly>false</ReadOnly></MappedFolder>
  </MappedFolders>
  <LogonCommand><Command>powershell.exe -NoProfile -ExecutionPolicy Bypass -WindowStyle Minimized -File C:\Handbuch\in\HandbuchBilder-Sandbox.ps1 -Language $Language</Command></LogonCommand>
</Configuration>
"@)
    $before = @(wsb list 2>$null)
    Write-Host 'Windows Sandbox starten (bis zu 10 Minuten) …'
    Start-Process $wsbFile
    $deadline = (Get-Date).AddMinutes(10)
    while (-not (Test-Path "$out\fertig.txt") -and (Get-Date) -lt $deadline) { Start-Sleep -Seconds 5 }
    foreach ($id in @(wsb list 2>$null) | Where-Object { $_ -match '^[0-9a-f-]{36}$' -and $_ -notin $before }) { wsb stop --id $id | Out-Null }
    if (-not (Test-Path "$out\fertig.txt")) { $script:problems.Add('Sandbox-Teil ist nicht fertig geworden.') }
    if (Test-Path "$out\protokoll.txt") { Get-Content "$out\protokoll.txt" | Select-String 'FEHL|Bild:' | ForEach-Object { Write-Host "  Sandbox: $_" } }
    foreach ($f in Get-ChildItem $out -Filter '*.png') {
        $texts = if (Test-Path "$out\$($f.BaseName).txt") { Get-Content "$out\$($f.BaseName).txt" -Encoding UTF8 } else { @() }
        try { Test-Texts $f.Name $texts; Copy-Item $f.FullName (Get-ShotPath $f.BaseName) -Force; Write-Host "  Bild: $($f.Name)" }
        catch { $script:problems.Add($_.Exception.Message) }
    }
}

# ------------------------------------------------------------------ Ablauf

New-Item -ItemType Directory -Force $OutputDirectory | Out-Null
if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
Write-Host "Sprache: $Language → $imageDirectory"
Write-Host 'App und Werkzeug bauen …'
dotnet build (Join-Path $repo 'src\Isolarium.App') -c Debug -nologo -v q | Out-Host
dotnet build (Join-Path $repo 'scripts\PngTool') -nologo -v q -o (Join-Path $env:TEMP 'Isolarium-PngTool') | Out-Host
# Mauszeiger merken: Die Schritte setzen ihn beiseite, am Ende kommt er zurück
$script:userCursor = New-Object HbNative+POINT; [HbNative]::GetCursorPos([ref]$script:userCursor) | Out-Null
try {
    New-TestData
    if (-not $SkipApp) { New-AppImages }
    if (-not $SkipSandbox) { New-SandboxImages }
} finally {
    [HbNative]::SetCursorPos($script:userCursor.X, $script:userCursor.Y) | Out-Null
    Remove-TestData
}
foreach ($d in Get-ChildItem $stage -Directory -ErrorAction SilentlyContinue) { & (Join-Path $env:TEMP 'Isolarium-PngTool\PngTool.exe') shrink $d.FullName }
Write-Host 'Bilder übernehmen (nur neue und geänderte) …'
Update-Images
Remove-Item $stage -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item (Join-Path $env:TEMP 'Isolarium-PngTool') -Recurse -Force -ErrorAction SilentlyContinue

if ($script:problems.Count) {
    Write-Warning "Nicht alles hat geklappt:`n - $($script:problems -join "`n - ")"
    exit 1
}
Write-Host "Fertig: $imageDirectory – Bilder bitte noch ansehen (Namen, Pfade)."
