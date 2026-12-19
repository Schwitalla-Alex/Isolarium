# Läuft IN der Windows Sandbox (gestartet von Test-SetupSandbox.ps1). Prüft das Setup: Update von der Vorversion,
# beide Installationsarten, Wechsel, laufende Instanzen (eigene und eines anderen Benutzers), stille Installation,
# Deinstallation. Ergebnis in C:\SbTest\out\ergebnis.txt (Zeilen OK/FEHL/HINW).
param([Parameter(Mandatory)][string]$PreviousVersion)
$ErrorActionPreference = 'Continue'
$in = 'C:\SbTest\in'; $out = 'C:\SbTest\out'
Start-Transcript (Join-Path $out 'transkript.txt') | Out-Null
$log = Join-Path $out 'ergebnis.txt'
function Note([string]$t) { Add-Content $log $t -Encoding UTF8; Write-Host $t }
function Check([string]$name, [bool]$ok, [string]$detail = '') { Note ("{0} {1}{2}" -f ($(if ($ok) { 'OK  ' } else { 'FEHL' }), $name, $(if ($detail) { " – $detail" } else { '' }))) }

Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes
$AE = [System.Windows.Automation.AutomationElement]; $TS = [System.Windows.Automation.TreeScope]

$old = Join-Path $in 'Isolarium-Alt-Setup.exe'
$new = Join-Path $in 'Isolarium-Neu-Setup.exe'
$newVersion = ([version](Get-Item $new).VersionInfo.FileVersion).ToString(3)
$personal = Join-Path $env:LOCALAPPDATA 'Programs\Isolarium'
$shared = Join-Path $env:ProgramFiles 'Isolarium'
$data = Join-Path $env:LOCALAPPDATA 'Isolarium'
$hkcu = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\Isolarium'
$hklm = 'HKLM:\Software\Microsoft\Windows\CurrentVersion\Uninstall\Isolarium'
$userMenu = [Environment]::GetFolderPath('Programs'); $commonMenu = [Environment]::GetFolderPath('CommonPrograms')
$commonDesk = [Environment]::GetFolderPath('CommonDesktopDirectory')

function Manifest([string]$dir) {
    $f = Join-Path $dir 'install.json'
    if (Test-Path $f) { Get-Content $f -Raw -Encoding UTF8 | ConvertFrom-Json } else { $null }
}
function Version([string]$dir) { $m = Manifest $dir; if ($m) { $m.Version } else { '' } }

function Get-Window([int]$procId, [int]$timeout = 60) {
    $deadline = (Get-Date).AddSeconds($timeout)
    do {
        $w = $AE::RootElement.FindFirst($TS::Children, (New-Object System.Windows.Automation.PropertyCondition($AE::ProcessIdProperty, $procId)))
        if ($w) { Start-Sleep -Seconds 2; return $w }
        Start-Sleep -Milliseconds 500
    } while ((Get-Date) -lt $deadline)
    $null
}
function Find-Id($w, [string]$id) { $w.FindFirst($TS::Descendants, (New-Object System.Windows.Automation.PropertyCondition($AE::AutomationIdProperty, $id))) }
function Invoke-Id($w, [string]$id) {
    $b = Find-Id $w $id
    if (-not $b -or -not $b.Current.IsEnabled) { return $false }
    try { $b.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke(); Start-Sleep -Milliseconds 1500; $true } catch { $false }
}
function Select-Id($w, [string]$id) {
    $b = Find-Id $w $id
    if ($b) { $b.GetCurrentPattern([System.Windows.Automation.SelectionItemPattern]::Pattern).Select(); Start-Sleep -Milliseconds 800 }
}
function Uncheck-All($w) {
    foreach ($b in $w.FindAll($TS::Descendants, (New-Object System.Windows.Automation.PropertyCondition($AE::ControlTypeProperty, [System.Windows.Automation.ControlType]::CheckBox)))) {
        $t = $b.GetCurrentPattern([System.Windows.Automation.TogglePattern]::Pattern)
        if ($t.Current.ToggleState -eq 'On') { $t.Toggle() }
    }
}
function Texts($w) { (@($w.FindAll($TS::Descendants, [System.Windows.Automation.Condition]::TrueCondition) | ForEach-Object { $_.Current.Name } | Where-Object { $_ })) -join ' | ' }

# Assistent bis zum Ende durchklicken: „Weiter“, bis $done erfüllt ist; dann App-Start abwählen und schließen.
function Run-Wizard([string]$exe, [scriptblock]$prepare, [scriptblock]$done, [int]$timeout = 240) {
    $p = Start-Process $exe -PassThru
    $w = Get-Window $p.Id
    if (-not $w) { Note "FEHL kein Setup-Fenster ($exe)"; return $null }
    $deadline = (Get-Date).AddSeconds($timeout); $prepared = $false
    while ((Get-Date) -lt $deadline -and -not (& $done)) {
        if (-not $prepared -and (Find-Id $w 'ScopeAllUsersRadio') -and (Find-Id $w 'ScopeAllUsersRadio').Current.IsOffscreen -eq $false) { & $prepare $w; $prepared = $true }
        Invoke-Id $w 'NextButton' | Out-Null
        Start-Sleep -Seconds 1
    }
    Start-Sleep -Seconds 3
    $texts = Texts $w
    Uncheck-All $w
    Invoke-Id $w 'NextButton' | Out-Null
    if (-not $p.WaitForExit(30000)) { Stop-Process -Id $p.Id -Force }
    $texts
}

function Run-Silent([string]$exe, [string]$arguments) {
    $p = Start-Process $exe -ArgumentList $arguments -PassThru -Wait
    $p.ExitCode
}
function Wait-Gone([string]$path, [int]$seconds = 90) {
    for ($i = 0; $i -lt $seconds -and (Test-Path $path); $i++) { Start-Sleep -Seconds 1 }
    -not (Test-Path $path)
}

Note "Sandbox: Benutzer $env:USERNAME, erhöht: $(([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.SecurityIdentifier]'S-1-5-32-544'))"

# ---------------------------------------------------------------- 1. Vorversion für mich (Oberfläche)
Run-Wizard $old {} { (Version $personal) -eq $PreviousVersion } | Out-Null
Check 'Vorversion installiert (nur für mich)' ((Version $personal) -eq $PreviousVersion)
New-Item -ItemType Directory -Force $data | Out-Null
[IO.File]::WriteAllText((Join-Path $data 'einstellungen.json'), "{`r`n  `"Language`": `"de`"`r`n}")
New-Item -ItemType Directory -Force (Join-Path $data 'Sandbox\Profile') | Out-Null
'<Configuration />' | Set-Content (Join-Path $data 'Sandbox\Profile\TEST-Profil.wsb')

# ---------------------------------------------------------------- 2. Update bei laufender App: abgelehnt
$app = Start-Process (Join-Path $personal 'Isolarium.exe') -PassThru; Start-Sleep -Seconds 8
$code = Run-Silent $new '--silent'
Check 'Update bei laufender App: Code 10' ($code -eq 10) "Code $code"
Check '… und nichts geändert' ((Version $personal) -eq $PreviousVersion -and -not (Test-Path "$personal\.setup-neu") -and -not (Test-Path "$personal\.setup-alt"))
Get-Process Isolarium -ErrorAction SilentlyContinue | Stop-Process -Force; Start-Sleep -Seconds 3

# ---------------------------------------------------------------- 3. Update auf die neue Version über die Oberfläche
$texts = Run-Wizard $new {} { (Version $personal) -eq $newVersion }
Check 'Update auf die neue Version (Oberfläche)' ((Version $personal) -eq $newVersion)
Check '… Eintrag HKCU mit neuer Version' ((Get-ItemProperty $hkcu -ErrorAction SilentlyContinue).DisplayVersion -eq $newVersion)
Check '… QuietUninstallString' ((Get-ItemProperty $hkcu -ErrorAction SilentlyContinue).QuietUninstallString -like '*--uninstall --silent')
Check '… Startmenü Isolarium.lnk' (Test-Path (Join-Path $userMenu 'Isolarium.lnk'))
Check '… Einstellungen unverändert' ((Get-Content (Join-Path $data 'einstellungen.json') -Raw) -match '"de"')
Check '… keine Zwischenordner' (-not (Test-Path "$personal\.setup-neu") -and -not (Test-Path "$personal\.setup-alt"))
Note "    Texte Ende: $texts"

# ---------------------------------------------------------------- 4. Zwei Setups gleichzeitig
$p = Start-Process $new -PassThru; $w = Get-Window $p.Id
$code = Run-Silent $new '--silent'
Check 'Zweites Setup gleichzeitig: Code 1618' ($code -eq 1618) "Code $code"
Stop-Process -Id $p.Id -Force -ErrorAction SilentlyContinue; Start-Sleep -Seconds 2

# ---------------------------------------------------------------- 5. Wechsel auf „Für alle“ (Oberfläche), eigene wird entfernt
$texts = Run-Wizard $new { param($w) Select-Id $w 'ScopeAllUsersRadio' } { (Version $shared) -eq $newVersion -and -not (Test-Path (Join-Path $personal 'install.json')) }
Check 'Für alle installiert (Oberfläche)' ((Version $shared) -eq $newVersion)
Check '… HKLM-Eintrag mit --all-users' ((Get-ItemProperty $hklm -ErrorAction SilentlyContinue).UninstallString -like '*--uninstall --all-users')
Check '… gemeinsames Startmenü' (Test-Path (Join-Path $commonMenu 'Isolarium.lnk'))
Check '… gemeinsamer Desktop' (Test-Path (Join-Path $commonDesk 'Isolarium.lnk'))
Check '… eigene Installation entfernt' (-not (Test-Path (Join-Path $personal 'install.json')) -and -not (Test-Path $hkcu))
Check '… eigene Verknüpfung entfernt' (-not (Test-Path (Join-Path $userMenu 'Isolarium.lnk')))
Check '… Einstellungen und Profile bleiben' ((Test-Path (Join-Path $data 'einstellungen.json')) -and (Test-Path (Join-Path $data 'Sandbox\Profile\TEST-Profil.wsb')))
$acl = (Get-Acl $shared).Access | Where-Object { $_.IdentityReference -match 'Users|Benutzer' -and $_.FileSystemRights -match 'Write|Modify|FullControl' }
Check '… Programmordner für Benutzer nicht beschreibbar' (-not $acl)
Note "    Texte Ende: $texts"

# ---------------------------------------------------------------- 6. Daneben still „nur für mich“ mit Sprache und Protokoll
$slog = Join-Path $out 'still.log'
$code = Run-Silent $new "--silent --language en --no-desktop-shortcut --log `"$slog`""
Check 'Still nur für mich neben „für alle“: Code 0' ($code -eq 0) "Code $code"
Check '… eigener Name im Startmenü' (Test-Path (Join-Path $userMenu 'Isolarium (just for me).lnk'))
Check '… kein Desktop-Symbol' (-not (Test-Path (Join-Path ([Environment]::GetFolderPath('Desktop')) 'Isolarium (just for me).lnk')))
Check '… Protokoll geschrieben' ((Test-Path $slog) -and ((Get-Content $slog -Raw) -match ' 0 '))
Check '… „für alle“ unberührt' ((Version $shared) -eq $newVersion -and (Test-Path (Join-Path $commonMenu 'Isolarium.lnk')))
Check '… Sprache bleibt (Einstellungen vorhanden)' ((Get-Content (Join-Path $data 'einstellungen.json') -Raw) -match '"de"')

# ---------------------------------------------------------------- 7. Ungültige Argumente, Standardbenutzer
$code = Run-Silent $new '--silent --unbekannt'
Check 'Ungültige Option: Code 87' ($code -eq 87) "Code $code"
$code = Run-Silent $new '--silent --all-users --language de'
Check '--all-users mit --language: Code 87' ($code -eq 87) "Code $code"
$codeFile = Join-Path $out 'standard.txt'
Start-Process runas.exe -ArgumentList "/trustlevel:0x20000 `"powershell.exe -NoProfile -Command \`"`$p = Start-Process '$new' -ArgumentList '--silent','--all-users' -PassThru -Wait; `$p.ExitCode | Set-Content '$codeFile'\`"`""
for ($i = 0; $i -lt 120 -and -not (Test-Path $codeFile); $i++) { Start-Sleep -Seconds 1 }
$code = if (Test-Path $codeFile) { (Get-Content $codeFile).Trim() } else { 'kein Ergebnis' }
Check 'Still --all-users als Standardbenutzer: Code 740' ($code -eq '740') "Code $code"
$code = Run-Silent "$shared\Isolarium.Setup.exe" '--alle-benutzer installieren C:\Users\Public\Boese'
Check 'Helfer mit Pfad: Code 87' ($code -eq 87) "Code $code"
Check '… nichts angelegt' (-not (Test-Path 'C:\Users\Public\Boese'))

# ---------------------------------------------------------------- 8. Laufende Instanz eines anderen Benutzers
# Höchstens 14 Zeichen – sonst fragt net user nach (Kompatibilität mit alten Windows-Versionen) und legt nichts an
$pw = (-join ((65..90) + (97..122) | Get-Random -Count 8 | ForEach-Object { [char]$_ })) + '7a!'
$nu = net user TEST-Zweiter $pw /add 2>&1; Note "    net user: $($nu -join ' ')"
$cred = New-Object Management.Automation.PSCredential("$env:COMPUTERNAME\TEST-Zweiter", (ConvertTo-SecureString $pw -AsPlainText -Force))
$other = $null
try { $other = Start-Process "$shared\Isolarium.exe" -Credential $cred -WorkingDirectory $shared -PassThru -ErrorAction Stop } catch { Note "    Start als zweiter Benutzer: $($_.Exception.Message)" }
Start-Sleep -Seconds 10
$running = Get-CimInstance Win32_Process -Filter "Name='Isolarium.exe'" | ForEach-Object { "$($_.ProcessId):$((Invoke-CimMethod -InputObject $_ -MethodName GetOwner).User)" }
Note "    Laufende Isolarium.exe: $($running -join ', ')"
if ($running -match 'TEST-Zweiter') {
    $code = Run-Silent $new '--silent --all-users'
    Check 'Update „für alle“, läuft bei anderem Benutzer: Code 11' ($code -eq 11) "Code $code"
    $code = Run-Silent "$shared\Isolarium.Setup.exe" '--uninstall --silent --all-users'
    Check 'Deinstallation „für alle“, läuft bei anderem Benutzer: Code 11' ($code -eq 11) "Code $code"
    Check '… nichts geändert' ((Version $shared) -eq $newVersion -and (Test-Path "$shared\Isolarium.exe"))
} else { Note 'HINW Isolarium als zweiter Benutzer ließ sich nicht starten – Fall nicht geprüft' }
Get-CimInstance Win32_Process -Filter "Name='Isolarium.exe'" | ForEach-Object { Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue }
Start-Sleep -Seconds 3

# ---------------------------------------------------------------- 9. Update „für alle“ still (gleiche Version: Reparatur)
$code = Run-Silent $new '--silent --all-users --no-desktop-shortcut'
Check 'Still --all-users (Update/Reparatur): Code 0' ($code -eq 0) "Code $code"
Check '… Desktop-Symbol für alle entfernt' (-not (Test-Path (Join-Path $commonDesk 'Isolarium.lnk')))
Check '… eigene Installation unberührt' ((Version $personal) -eq $newVersion)

# ---------------------------------------------------------------- 10. Eigene still deinstallieren
$code = Run-Silent "$personal\Isolarium.Setup.exe" '--uninstall --silent'
Check 'Eigene still deinstalliert: Code 0' ($code -eq 0) "Code $code"
Check '… Ordner weg' (Wait-Gone $personal)
Check '… HKCU weg' (-not (Test-Path $hkcu))
Check '… Daten bleiben' (Test-Path (Join-Path $data 'einstellungen.json'))
$code = Run-Silent $new '--uninstall --silent'
Check 'Nochmals deinstallieren: Code 12' ($code -eq 12) "Code $code"

# ---------------------------------------------------------------- 11. „Für alle“ über die Oberfläche deinstallieren
$u = Start-Process "$shared\Isolarium.Setup.exe" -ArgumentList '--uninstall', '--all-users' -PassThru
$w = Get-Window $u.Id
if ($w) {
    $before = Texts $w
    Invoke-Id $w 'UninstallButton' | Out-Null
    for ($i = 0; $i -lt 120 -and (Test-Path "$shared\install.json"); $i++) { Start-Sleep -Seconds 1 }
    Start-Sleep -Seconds 3
    Note "    Texte vorher: $before"
    Note "    Texte nachher: $(Texts $w)"
    Invoke-Id $w 'CloseButton' | Out-Null
    if (-not $u.WaitForExit(20000)) { Stop-Process -Id $u.Id -Force }
}
Check 'Für alle deinstalliert (Oberfläche)' (-not (Test-Path "$shared\install.json"))
Check '… Programmordner weg (verzögert)' (Wait-Gone $shared 120) $(if (Test-Path $shared) { (Get-ChildItem $shared -Recurse -Name) -join ', ' })
Check '… HKLM weg' (-not (Test-Path $hklm))
Check '… gemeinsames Startmenü weg' (-not (Test-Path (Join-Path $commonMenu 'Isolarium.lnk')))
Check '… Daten bleiben' (Test-Path (Join-Path $data 'einstellungen.json'))

# ---------------------------------------------------------------- 12. Still „für alle“ neu, dann still entfernen
$code = Run-Silent $new '--silent --all-users'
Check 'Still --all-users neu: Code 0' ($code -eq 0 -and (Version $shared) -eq $newVersion) "Code $code"
$code = Run-Silent "$shared\Isolarium.Setup.exe" '--uninstall --silent --all-users'
Check 'Still --all-users entfernt: Code 0' ($code -eq 0) "Code $code"
Check '… Ordner weg (verzögert)' (Wait-Gone $shared 120)
Check '… HKLM weg' (-not (Test-Path $hklm))

net user TEST-Zweiter /delete | Out-Null

# ---------------------------------------------------------------- 13. Keine Abstürze (z. B. fehlende Laufzeitdateien beim Beenden)
$crashes = @(Get-WinEvent -FilterHashtable @{ LogName = 'Application'; ProviderName = '.NET Runtime', 'Application Error' } -ErrorAction SilentlyContinue |
    Where-Object { $_.Message -match 'Isolarium' })
Check 'Keine Absturzmeldungen im Ereignisprotokoll' ($crashes.Count -eq 0) "$($crashes.Count) Meldung(en)"
foreach ($c in $crashes) { Note ('    ' + ($c.Message -replace '\s+', ' ')) }
Stop-Transcript | Out-Null
'fertig' | Set-Content (Join-Path $out 'fertig.txt')
