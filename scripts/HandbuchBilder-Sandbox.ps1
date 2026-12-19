<#
  Teil von scripts\New-HandbuchBilder.ps1 – läuft INNERHALB der Windows Sandbox (Anmeldebefehl der .wsb, Sitzung des
  Sandbox-Benutzers: PrintWindow und UI Automation gehen nur dort, nicht über „wsb exec“).
  Eingang (schreibgeschützt): dieser Ordner mit Isolarium-Setup.exe. Ausgang: ..\out mit je Bild einer .png und einer
  .txt (alle Texte des Fensters, für die Prüfung auf dem Rechner), protokoll.txt und zuletzt fertig.txt.
  Bilder: Setup (Willkommen, Systemprüfung, Installationsart), Rechte-Fenster der App (ohne Administratorrechte gestartet, die Sandbox hat
  kein Hyper-V), Deinstallation (nur das erste Fenster, es wird nichts deinstalliert).
#>
param([string]$Language = 'de')
$ErrorActionPreference = 'Continue'
$in = $PSScriptRoot
$out = Join-Path (Split-Path $in) 'out'
New-Item -ItemType Directory -Force $out | Out-Null
Start-Transcript (Join-Path $out 'protokoll.txt') -Force | Out-Null

$env:ISOLARIUM_THEME = 'Light'
[Environment]::SetEnvironmentVariable('ISOLARIUM_THEME', 'Light', 'User')
$env:ISOLARIUM_UI_CULTURE = $Language
# Feste Version in Setup und Deinstallation (ScreenshotValues), auch für Prozesse, die runas startet
$env:ISOLARIUM_SCREENSHOT = '1'
[Environment]::SetEnvironmentVariable('ISOLARIUM_SCREENSHOT', '1', 'User')
$installDir = Join-Path $env:LOCALAPPDATA 'Programs\Isolarium'

Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes, System.Drawing
Add-Type @'
using System; using System.Runtime.InteropServices;
public static class SbNative {
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr h, IntPtr hdc, uint flags);
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
  [DllImport("user32.dll")] public static extern int GetWindowLong(IntPtr h, int i);
  [DllImport("user32.dll")] public static extern bool SetProcessDpiAwarenessContext(IntPtr v);
  [DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(IntPtr h, int a, out RECT r, int s);
  [StructLayout(LayoutKind.Sequential)] public struct RECT { public int Left, Top, Right, Bottom; }
}
'@
[SbNative]::SetProcessDpiAwarenessContext([IntPtr]-4) | Out-Null
$AE = [System.Windows.Automation.AutomationElement]
$TS = [System.Windows.Automation.TreeScope]

function Get-Window([string]$processName, [int]$timeout = 60) {
    $deadline = (Get-Date).AddSeconds($timeout)
    do {
        foreach ($p in Get-Process $processName -ErrorAction SilentlyContinue) {
            $w = $AE::RootElement.FindFirst($TS::Children, (New-Object System.Windows.Automation.PropertyCondition($AE::ProcessIdProperty, $p.Id)))
            if ($w) { Start-Sleep -Seconds 2; return $w }
        }
        Start-Sleep -Milliseconds 500
    } while ((Get-Date) -lt $deadline)
    Write-Host "FEHL: kein Fenster von $processName"
    $null
}

function Invoke-Id($w, [string]$id) {
    $b = $w.FindFirst($TS::Descendants, (New-Object System.Windows.Automation.PropertyCondition($AE::AutomationIdProperty, $id)))
    if (-not $b) { Write-Host "FEHL: $id nicht gefunden"; return }
    $b.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke()
    Start-Sleep -Seconds 1
}

function Save-Shot($w, [string]$name) {
    $h = [IntPtr]$w.Current.NativeWindowHandle
    [SbNative]::SetForegroundWindow($h) | Out-Null
    Start-Sleep -Milliseconds 800
    $r = New-Object SbNative+RECT; [SbNative]::GetWindowRect($h, [ref]$r) | Out-Null
    $f = New-Object SbNative+RECT
    if ([SbNative]::DwmGetWindowAttribute($h, 9, [ref]$f, 16) -ne 0) { $f = $r }
    $bmp = New-Object System.Drawing.Bitmap ($r.Right - $r.Left), ($r.Bottom - $r.Top)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $hdc = $g.GetHdc(); [SbNative]::PrintWindow($h, $hdc, 2) | Out-Null; $g.ReleaseHdc($hdc); $g.Dispose()
    # Rechts-nach-links-Fenster (WS_EX_LAYOUTRTL, Arabisch) liefert PrintWindow seitenverkehrt – wie in New-HandbuchBilder.ps1
    if (([SbNative]::GetWindowLong($h, -20) -band 0x400000) -ne 0) { $bmp.RotateFlip([System.Drawing.RotateFlipType]::RotateNoneFlipX) }
    $crop = $bmp.Clone((New-Object System.Drawing.Rectangle ($f.Left - $r.Left), ($f.Top - $r.Top), ($f.Right - $f.Left), ($f.Bottom - $f.Top)), $bmp.PixelFormat)
    # Fensterrand hell nachzeichnen (ohne Mica liefert PrintWindow ihn schwarz), wie in New-HandbuchBilder.ps1
    $cg = [System.Drawing.Graphics]::FromImage($crop)
    $cg.DrawRectangle((New-Object System.Drawing.Pen ([System.Drawing.Color]::FromArgb(204, 204, 204)), 1), 0, 0, ($crop.Width - 1), ($crop.Height - 1))
    $cg.Dispose()
    $crop.Save((Join-Path $out "$name.png"), [System.Drawing.Imaging.ImageFormat]::Png)
    $crop.Dispose(); $bmp.Dispose()
    $texts = @($w.Current.Name) + @($w.FindAll($TS::Descendants, [System.Windows.Automation.Condition]::TrueCondition) | ForEach-Object { $_.Current.Name } | Where-Object { $_ })
    [IO.File]::WriteAllLines((Join-Path $out "$name.txt"), [string[]]$texts)
    Write-Host "Bild: $name"
}

# 1. Setup: Willkommen und Systemprüfung, dann wirklich installieren (ohne die App zu starten)
$setup = Start-Process (Join-Path $in 'Isolarium-Setup.exe') -PassThru
$w = Get-Window 'Isolarium-Setup'
if ($w) {
    Save-Shot $w '15-setup-willkommen'
    Invoke-Id $w 'NextButton'; Start-Sleep -Seconds 2
    Save-Shot $w '16-setup-systempruefung'
    Invoke-Id $w 'NextButton'; Start-Sleep -Seconds 1
    Save-Shot $w '20-setup-installationsart'   # „Nur für mich“ / „Für alle Benutzer“ (installiert wird nur für mich)
    Invoke-Id $w 'NextButton'; Invoke-Id $w 'NextButton'
    for ($i = 0; $i -lt 240 -and -not (Test-Path (Join-Path $installDir 'Isolarium.Setup.exe')); $i++) { Start-Sleep -Milliseconds 500 }
    Start-Sleep -Seconds 5
    $boxes = $w.FindAll($TS::Descendants, (New-Object System.Windows.Automation.PropertyCondition($AE::ControlTypeProperty, [System.Windows.Automation.ControlType]::CheckBox)))
    foreach ($b in $boxes) {
        $t = $b.GetCurrentPattern([System.Windows.Automation.TogglePattern]::Pattern)
        if ($t.Current.ToggleState -eq 'On') { $t.Toggle() }   # „Isolarium jetzt starten“ abwählen
    }
    Invoke-Id $w 'NextButton'
}
if (-not $setup.WaitForExit(30000)) { Stop-Process -Id $setup.Id -Force }

# 2. Rechte-Fenster: App ohne Administratorrechte (das Konto der Sandbox läuft sonst erhöht), Sprache des Handbuchs
$data = Join-Path $env:LOCALAPPDATA 'Isolarium'
New-Item -ItemType Directory -Force $data | Out-Null
[IO.File]::WriteAllText((Join-Path $data 'einstellungen.json'), "{`r`n  `"Language`": `"$Language`"`r`n}")
$exe = Join-Path $installDir 'Isolarium.exe'
if (Test-Path $exe) {
    Start-Process runas.exe -ArgumentList "/trustlevel:0x20000 `"$exe --screenshot`""
    $w = Get-Window 'Isolarium'
    if ($w) { Save-Shot $w '17-rechte-fenster' }
    Get-Process Isolarium -ErrorAction SilentlyContinue | Stop-Process -Force
    Start-Sleep -Seconds 2

    # 3. Deinstallation: nur das erste Fenster
    $u = Start-Process (Join-Path $installDir 'Isolarium.Setup.exe') -ArgumentList '--uninstall' -PassThru
    $w = Get-Window 'Isolarium.Setup'
    if ($w) { Save-Shot $w '18-deinstallation' }
    Stop-Process -Id $u.Id -Force -ErrorAction SilentlyContinue
} else { Write-Host 'FEHL: Installation nicht gefunden' }

Stop-Transcript | Out-Null
'fertig' | Set-Content (Join-Path $out 'fertig.txt')
