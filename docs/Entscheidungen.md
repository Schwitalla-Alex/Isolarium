# Entscheidungen

## Hyper-V-Zugriff: PowerShell-Cmdlets statt WMI

**Entscheidung:** Der Zugriff auf Hyper-V läuft über die Hyper-V-Cmdlets im
eingebetteten PowerShell 7 (`Microsoft.PowerShell.SDK` 7.6.x, das ist die letzte Reihe
für .NET 10; 7.7 setzt .NET 11 voraus).

**Geprüft:**

- *WMI* (`root\virtualization\v2`) ist schlank und schnell. Eine VM anzulegen ist
  darüber aber sehr aufwendig: eingebettete Einstellungsobjekte für
  `Msvm_VirtualSystemManagementService`, VHDX über `Msvm_ImageManagementService`,
  Laufwerke und Netzwerkkarten einzeln zuordnen. Das virtuelle TPM braucht einen
  Schlüsselschutz (`Set-VMKeyProtector -NewLocalKeyProtector`), der über den HGS-Client
  läuft und per WMI praktisch nicht erreichbar ist.
- *PowerShell-Cmdlets* decken alle Funktionen mit wenig, gut lesbarem Code ab.
  Das Hyper-V-Modul (2.0.0.0) lädt im eingebetteten PowerShell 7.6 nativ, also ohne
  Kompatibilitätsschicht.

**Folgen:**

- Die Anwendung ist größer (PowerShell-Laufzeit).
- Der erste Aufruf dauert etwa 2,5 s (Runspace und Modul laden). Danach liegen Abfragen
  bei etwa 20 bis 40 ms. Ein Pool aus bis zu 4 Runspaces erlaubt parallele Aufrufe,
  sodass die automatische Aktualisierung neben laufenden Aktionen weiterläuft.
- Werte werden immer als Parameter übergeben, nie in Skripttext eingesetzt.
- Achtung bei `Stop-VM -Force`: Fehlt im Gast der Integrationsdienst zum
  Herunterfahren, schaltet das Cmdlet die VM hart aus. „Herunterfahren“ prüft den
  Dienst deshalb vorher (Id `9F8233AC-BE49-4C79-8EE3-E7E1985B2077`).

## Rechte

Das Manifest verlangt keine Erhöhung (`asInvoker`). Mitglieder der Gruppe
„Hyper-V-Administratoren“ (SID `S-1-5-32-578`) brauchen keine UAC-Abfrage. Fehlen beide
Rechte, bietet die App einen Neustart als Administrator an.

## Speicherort neuer VMs

Mitglieder der „Hyper-V-Administratoren“ haben keine Rechte auf
`C:\ProgramData\Microsoft\Windows\Hyper-V`. `New-VM -Path <dieser Ordner>` scheitert
deshalb ohne Admin-Rechte: VMMS legt den Unterordner im Namen des Benutzers an (Ereignis
13000, „Zugriff verweigert“), das Cmdlet meldet nur „Fehler beim Erstellen eines neuen
virtuellen Computers“. Lösung:

- Beim Standardspeicherort wird `-Path` weggelassen; VMMS legt die Konfiguration selbst
  ab. Die neue VHDX kommt in den Standard-Festplattenordner des Hosts
  (`Virtual Hard Disks`), auf den die Gruppe Vollzugriff hat.
- Bei eigenen Ordnern prüft die Eingabeprüfung vorab mit einer Testdatei, ob das Konto
  dort schreiben darf.
- Weil das ErrorRecord den eigentlichen Grund nicht enthält, liest der Dienst nach einem
  Fehler die Warnungen und Fehler aus `Hyper-V-VMMS-Admin` und `Hyper-V-Worker-Admin`
  seit Beginn der Aktion (die Einträge erscheinen etwa eine Sekunde verzögert, daher bis
  zu sechs Versuche) und hängt sie an die Details an.

## Windows Sandbox

**Entscheidung:** Eigenes Projekt `Isolarium.Sandbox`, Steuerung über die Befehlszeile
`wsb.exe` der neuen Windows-Sandbox-Version. In der Oberfläche ist die Sandbox kein eigener
Bereich mit Navigation (wie ursprünglich vorgesehen), sondern ein Button neben „Neue VM“
und eine Anzeige in der Statusleiste – so ist sie ohne Umschalten erreichbar.

**Beobachtet und berücksichtigt:**

- `wsb start --raw --config "<XML>"` startet die Sandbox **ohne Fenster** und gibt nur die
  ID zurück (`{"Id": "…"}`). Das Fenster öffnet erst `wsb connect --id <ID>`.
- `wsb connect` beendet sich sofort, das gestartete Fenster (`WindowsSandboxRemoteSession`)
  erbt aber die umgeleiteten Ausgabe-Handles. Wer auf das Ende der Ausgabe wartet, wartet bis
  zum Schließen des Fensters. Der Prozessaufruf wartet deshalb auf das Prozessende und liest
  restliche Ausgaben nur noch höchstens 2 s lang.
- Es läuft nur eine Sandbox gleichzeitig. Ein zweiter Start scheitert mit
  `0x800401F6 (CO_E_APPSINGLEUSE)`, Exitcode 246. Die App prüft vorher mit `wsb list --raw`
  und meldet es verständlich.
- **Schließen des Fensters beendet die Sandbox nicht.** Sie läuft im Hintergrund weiter
  (`wsb list` zeigt sie weiter an, `vmmemWindowsSandbox` belegt weiter Speicher). Die
  Statusleiste erkennt das am fehlenden Prozess `WindowsSandboxRemoteSession` und bietet
  „Fenster öffnen“ und „Beenden“ an.
- Eine ungültige Konfiguration lehnt `wsb start` mit Exitcode 64 ab.
- `wsb exec --id <ID> -r ExistingLogin -c "…"` braucht eine angemeldete Sitzung, also ein
  verbundenes Fenster. Nach einem Start ohne Fenster scheitert es mit 0x80070520 („Eine
  angegebene Anmeldesitzung ist nicht vorhanden“). Für Prüfungen in der Sandbox
  `-r System` verwenden. Die Ausgabe des Befehls kommt nicht zurück, nur „Prozess beendet
  mit Code: N“, deshalb Ergebnisse über Exitcodes melden.
- Ausgaben von `wsb.exe` sind in der OEM-Codepage (850), nicht UTF-8.
- Ersatzweg ohne `wsb.exe`: temporäre `.wsb`-Datei öffnen. Ob eine Sandbox läuft, ist dann
  nur am Prozess `vmmemWindowsSandbox` erkennbar.

## Sandbox: Freigaben, Profile und Prüfungen

**Getestet (nur lesend, nichts auf Laufwerken oder Servern verändert):**

- Laufwerksbuchstabe eines verbundenen Netzlaufwerks als HostFolder: Start scheitert mit
  „Das System kann den angegebenen Pfad nicht finden“ (0x80070003). Windows Sandbox sieht
  die Netzlaufwerke des Benutzers nicht.
- UNC-Pfad (`\\server\freigabe`) als HostFolder: funktioniert, Inhalt in der Sandbox
  lesbar, **auch mit `Networking=Disable`**. Die Freigabe bindet der Rechner selbst ein.
- Ganzes Laufwerk (`C:\`) als Ordner auf dem Desktop (`…\Desktop\Laufwerk C (Windows)`):
  funktioniert.
- Virtuelles Laufwerk (z. B. Google Drive): Start scheitert mit „Zugriff verweigert“
  (0x80070005).
- Getrenntes Netzlaufwerk: `Directory.Exists` antwortet sofort mit „nicht vorhanden“.
  Der UNC-Pfad eines nicht erreichbaren Servers braucht dagegen etwa 2,7 s.

**Entscheidungen:**

- Netzlaufwerke werden normal angeboten und über ihren UNC-Pfad eingebunden. Der
  ursprünglich geplante Notweg („UNC-Pfad nach dem Start in der Sandbox öffnen“) ist nicht
  nötig. Die Prüfung „Netzlaufwerk gewählt, aber Internet aus“ entfällt, weil sie nach dem
  Test falsch wäre.
- Neue Freigaben sind immer nur lesbar. Schreibzugriff gibt es nur per Häkchen. Bei
  Netzlaufwerken und USB-Datenträgern erscheint dann eine Warnung, zusätzlich immer
  „X Freigaben mit Schreibzugriff“.
- Profile sind `.wsb`-Dateien, damit sie auch ohne die App startbar sind. Was `.wsb` nicht
  abbildet (Laufwerksbuchstabe, Art und Bezeichnung des Laufwerks), steht als JSON in einem
  Kommentar am Dateianfang. „-“ wird dort maskiert, weil „--“ in XML-Kommentaren verboten
  ist. Fremde `.wsb`-Dateien ohne diesen Kommentar werden aus den Elementen gelesen; ohne
  `ReadOnly`-Angabe sicherheitshalber nur lesbar.
- Fehler sperren den Start, Warnungen nicht.
- Angehakte, aber fehlende Geräte (Mikrofon, Kamera, Drucker) und eine nicht teilbare
  Grafikkarte (vGPU) sind **Fehler**. Die
  Sandbox würde zwar starten, das Gerät fehlt darin aber stillschweigend – man merkt es erst,
  wenn man es in der Sandbox braucht. Wer das Häkchen setzt, will das Gerät; also entweder
  anschließen oder das Häkchen entfernen. Ist die vGPU-Unterstützung nicht abfragbar
  (`null`, z. B. ohne Rechte), gibt es weiterhin keine Meldung.
- Damit ein angeschlossenes Gerät den Fehler schnell aufhebt, liest die Ermittlung die
  Geräte bei jeder Prüfung neu, solange ein angehaktes Gerät fehlt (statt des
  Minuten-Zwischenspeichers). Nicht jedes Gerät löst `WM_DEVICECHANGE` aus, z. B. ein neu
  eingerichteter Netzwerkdrucker; spätestens der 10-s-Takt findet es dann.
- Die Prüfung trennt Ermitteln (`SandboxEnvironmentProbe`, mit Zeitlimit) und Bewerten
  (`SandboxChecker`, reine Logik). So sind alle Prüfungen ohne echte Laufwerke testbar.
- Gegen Einfrieren: Jede Pfadabfrage läuft im Hintergrund mit 3 s Zeitlimit und gilt danach
  als „nicht erreichbar“. Hängt eine Abfrage noch, startet für denselben Pfad keine neue. Es
  läuft nie mehr als eine Prüfung; Änderungen währenddessen lösen genau eine weitere aus.
  Nicht erreichbare Server werden nur alle 30 s neu gefragt, sofort nur mit „Erneut prüfen“.
  Gemessen bei hängendem Server: längste Reaktion des Dialogs 81 ms.
- USB-Sticks erkennt der Dialog über die Windows-Meldung `WM_DEVICECHANGE`. Geräte
  (Mikrofon, Kamera, Drucker, vGPU) werden nur nach solchen Meldungen oder einmal pro Minute
  neu gelesen – außer ein angehaktes Gerät fehlt (siehe oben). Ein 10-s-Takt prüft freien Arbeitsspeicher, die laufende Sandbox und die
  Netzlaufwerke.
- Gruppenrichtlinien: `HKLM\SOFTWARE\Policies\Microsoft\Windows\Sandbox`, Wertnamen
  laut `WindowsSandbox.admx` (`AllowNetworking`, `AllowMappedFolders`,
  `AllowWriteToMappedFolders`, `AllowClipboardRedirection`, `AllowPrinterRedirection`,
  `AllowAudioInput`, `AllowVideoInput`, `AllowVGPU`). 0 bedeutet gesperrt.
- Ermittlung ohne Administratorrechte:
  - Laufwerke über `GetDriveType`/`WNetGetConnection`, getrennte Netzlaufwerke aus
    `HKCU\Network`;
  - USB-Festplatten und virtuelle Laufwerke über `MSFT_Disk`/`MSFT_Partition`;
  - Mikrofon über die MMDevices-Registry, Kamera und Drucker über WMI;
  - vGPU über `Msvm_PartitionableGpu`.

## Systemabbild mit Disk2vhd

**Entscheidung:** Sysinternals **Disk2vhd**, gestartet mit seiner **eigenen Oberfläche**.
Eigenes Projekt `Isolarium.SystemImage`.

**Geprüfte Werkzeuge:**

- *Disk2vhd* – kopiert das laufende System über Volumenschattenkopien in eine VHDX mit frei
  wählbarem Namen, die direkt als Festplatte einer Gen-2-VM taugt. Gewählt.
- *wbadmin* – Ziel muss ein ganzes Laufwerk oder eine Freigabe sein, der Dateiname ist nicht
  wählbar, es entsteht eine `WindowsImageBackup`-Struktur; zudem veraltet. Verworfen.
- *DISM /Capture-Image* – erfasst kein laufendes System und erzeugt ein WIM. Verworfen.

**Warum die Disk2vhd-Oberfläche und nicht die Befehlszeile:** Laut Microsoft-Dokumentation
kennt die Befehlszeile nur `disk2vhd <[Laufwerk: …]|*> <vhdfile>`. Die EFI- und die
Wiederherstellungspartition haben keinen Laufwerksbuchstaben; ob „*“ sie mitnimmt, ist nicht
dokumentiert, und „*“ würde auch Hersteller-Partitionen (Wiederherstellungsabbilder des
Herstellers) und virtuelle Laufwerke (z. B. Google Drive) einschließen. Fortschritts-
ausgabe und weitere Schalter sind ebenfalls nicht dokumentiert. Deshalb wählt der Benutzer
die Volumes in Disk2vhd selbst; die App zeigt vorher, welche anzuhaken sind – ermittelt aus
`MSFT_Partition` (GPT-Typ, IsSystem/IsBoot) und `Win32_Volume`, nicht fest eingetragen.

**Ablauf mit erhöhten Rechten:**

- Die App läuft ohne Administratorrechte. Erhöht (per `runas`, UAC) läuft seit Dezember 2026 **nur die Windows
  PowerShell aus `System32`** mit einem festen Skript (`ElevatedHelperScript`) – nicht mehr `Isolarium.exe` und keine
  Datei aus dem Programmordner (bis dahin: `Isolarium.exe --systemabbild-helfer`, der Schalter ist entfernt).
  - Übergabe nur in der Befehlszeile: `-NoLogo -NoProfile -NonInteractive -WindowStyle Hidden -EncodedCommand <Base64>`.
    Das Skript liegt **nie als Datei** vor (auch nicht in `%TEMP%`), kann also zwischen Schreiben und Start nicht
    ausgetauscht werden. Laufordner, Disk2vhd und Ziel stehen als Zeichenkettenliterale in einfachen
    Anführungszeichen darin (`'`, `‘ ’ ‚ ‛` verdoppelt), nie als Code.
  - Das Skript setzt zuerst `$env:PSModulePath` auf `System32\WindowsPowerShell\v1.0\Modules` (kein Modul aus dem
    beschreibbaren Benutzerprofil) und ruft `Microsoft.PowerShell.Security\Get-AuthenticodeSignature` voll qualifiziert.
  - Es öffnet die Disk2vhd-Programmdatei mit Freigabe „nur lesen“ (kein Austausch zwischen Prüfung und Start), prüft die
    **Authenticode-Signatur** wie `AuthenticodeVerifier`: gültig, **eingebettet** (nur per Katalog signiert reicht
    nicht), Signierer „O=Microsoft Corporation“, Kette endet bei einer Microsoft-Stammzertifizierungsstelle.
  - Für die Befehlszeile wird das Skript gekürzt (`Compact`: ohne Einrückung und Kommentarzeilen) – UTF-16 in Base64
    braucht fast das Dreifache. Mit drei Pfaden von je 1 000 Zeichen bleibt es unter der Grenze; wird sie doch
    überschritten (32 000 Zeichen), meldet der Starter einen Fehler statt ein abgeschnittenes Skript zu starten.
- Austausch über `%LOCALAPPDATA%\Isolarium\Systemabbild\<Lauf>\`: `status.json` schreibt das Skript (Zustand, **Grund**
  und Angaben, z. B. `SignatureInvalid`/`NotSigned` – die Meldung bildet die App in ihrer Sprache, `HelperStatus.Describe`),
  die Datei `abbrechen` legt die App an. Ein Prozess ohne Administratorrechte kann einen erhöhten Prozess nicht
  beenden – daher die Datei. Beim Abbruch beendet das Skript Disk2vhd samt Unterprozessen (`taskkill /T /F`) und löscht
  die in diesem Lauf entstandene, unvollständige VHDX; scheitert das Löschen, meldet es den Grund
  (`CancelledDeleteFailed`).
- **Fehler beim Melden werden nie verschluckt:** Lässt sich `status.json` auch nach 20 Versuchen nicht schreiben, schreibt
  das Skript den Grund nach `fehler.log` im Laufordner (und auf stderr) und endet mit Exitcode 5. Scheitert schon die
  erste Meldung, startet es Disk2vhd gar nicht. Die App wertet Exitcode 5 aus: Sie zeigt die letzte Zeile des
  Protokolls, die Zieldatei und den Pfad von `fehler.log`; ein fertiges Abbild bleibt fertig (Hinweis zusätzlich), sonst
  gilt der Lauf als fehlgeschlagen. Durch einen umgeleiteten Laufordner (Verzeichnisverbindung) schreibt das Skript
  nichts.
- Getestet wird das echte Skript ohne Administratorrechte und ohne Disk2vhd: unsignierte Datei, `cmd.exe` (nur
  Katalogsignatur), fehlende Datei, Pfad mit Anführungszeichen, nicht schreibbare Statusdatei (ein Ordner namens
  `status.json`) und `dotnet.exe` (eingebettet von Microsoft signiert, endet sofort) für Ende und Abbruch.
- Der Fortschritt ist eine Schätzung: Größe der wachsenden VHDX im Verhältnis zum belegten
  Platz der angehakten Volumes (höchstens 99 %, bis Disk2vhd beendet ist).
- Kein `-accepteula`: Die Lizenzbedingungen bestätigt der Benutzer selbst.

**Weitere Punkte:**

- BitLocker-Zustand ohne Administratorrechte über die Shell-Eigenschaft
  `System.Volume.BitLockerProtection` (0/2 aus, 1/6/8 an, 3 verschlüsselt gerade,
  4 entschlüsselt gerade, 5 angehalten). „Angehalten“ gilt als Fehler, weil die Daten
  weiterhin verschlüsselt sind.
- Verbundene Netzlaufwerke sind als Ziel gesperrt: Der erhöhte Prozess sieht deren
  Laufwerksbuchstaben nicht. UNC-Pfade sind erlaubt.
- App-Ausführungsaliase (0 Byte, z. B. aus dem Store) lassen sich nicht auf ihre Signatur
  prüfen; gesucht wird deshalb nur nach echten Dateien (PATH, winget-Links und -Pakete,
  selbst gewählter Pfad in `%LOCALAPPDATA%\Isolarium\systemabbild.json`).
- Die Signaturprüfung prüft nur eingebettete Signaturen. Windows-Dateien, die nur über einen
  Katalog signiert sind (z. B. `charmap.exe`), fallen deshalb durch – gewollt, denn Disk2vhd
  ist eingebettet signiert. Gegenprobe: `git.exe` (fremder Signierer) wird abgelehnt,
  `dotnet.exe` (Microsoft) angenommen.
- Ob eine UAC-Abfrage kommt, liest die App ohne Administratorrechte aus
  `GetTokenInformation(TokenElevationType)`: 3 („Limited“) heißt, der Benutzer ist
  Administrator, die App läuft aber eingeschränkt – es folgt eine Zustimmungsabfrage.
- Disk2vhd gibt es bei winget nicht einzeln, nur in `Microsoft.Sysinternals.Suite`.
- Hinweis aus der Disk2vhd-Dokumentation: Die VHDX nicht auf dem Quellrechner einbinden,
  bevor die VM davon gestartet hat – sonst kann die Startkonfiguration nicht mehr passen.
- Die VM aus dem Abbild wird ohne Netzwerkkarte angelegt („Kein Netzwerk“), weil sie
  denselben Computernamen und dieselbe Domänenmitgliedschaft hat.

## Hauptfenster: gemeinsame Übersicht und Menü „+ Neu“

- **„+ Neu ▾“ statt Hamburger-Menü:** Ein Akzent-Button ganz links in der Leiste mit „Neue VM“,
  „Neue Sandbox“, „Neues Systemabbild“ und „Vorhandenes Abbild hinzufügen“. Ein Hamburger-Menü
  hätte die wichtigsten Befehle versteckt; das Neu-Menü ist sichtbar und folgt dem bekannten
  Muster (Outlook, Explorer). Die Leiste rechts davon enthält nur Aktionen für den ausgewählten
  Eintrag.
- **Eine Liste für alles, was die App anlegt:** VMs, Sandbox-Profile und Systemabbilder stehen
  in einer Liste mit Spalte „Typ“ und Filter. Gemeinsamer Basistyp `EntryItemViewModel` mit je
  einer Ableitung; die Aktionen für Sandboxen und Abbilder liegen in `SandboxEntryActions` und
  `SystemImageEntryActions`, das Bereichs-ViewModel verteilt nur nach Typ. Statt einer
  `ICollectionView` gleicht `EntryListSync` eine sichtbare Sammlung ab, weil eine
  `ICollectionView` Änderungen aus Hintergrund-Threads (Tests, Timer) nicht verträgt.
- **Profile trotz Prüffehlern speicherbar:** Wer ein Profil vorbereitet, während z. B. der
  USB-Stick noch nicht steckt, soll es trotzdem speichern können. Gesperrt ist nur das Starten;
  ein Hinweis im Dialog erklärt das. „Speichern und starten“ verlangt dagegen eine aktuelle
  Prüfung ohne Fehler.
- **Laufend-Liste** (`Sandbox\laufend.json`): `wsb list` nennt nur IDs, nicht das Profil. Die App
  merkt sich beim Start Profil und ID. „Läuft“ gilt nur, wenn die gemerkte ID zu der von `wsb`
  passt, sonst wird der Eintrag verworfen – außer in den ersten 30 Sekunden nach dem Start, weil
  `wsb` die neue Sandbox kurz noch nicht meldet. Eine außerhalb der App gestartete Sandbox sperrt
  das Starten ebenfalls („außerhalb dieser App gestartet“).
- **Abbild-Liste** (`systemabbilder.json`): Die App merkt sich nur den Pfad und wann er
  eingetragen wurde; Größe und Datum kommen beim Aktualisieren von der Datei. Drei Zustände
  (Vorhanden, Datei fehlt, Laufwerk fehlt), damit ein abgezogenes USB-Laufwerk nicht wie eine
  gelöschte Datei aussieht. „Eintrag entfernen“ fragt nicht nach, weil keine Datei betroffen ist;
  „Löschen“ fragt mit Pfad und Größe nach und verweigert, wenn eine VM die Datei benutzt. Die
  Abfrage läuft im Hintergrund mit 3 s Zeitlimit je Pfad, damit ein hängendes Netzlaufwerk die
  Liste nicht einfriert. Eine kaputte JSON-Datei wird als `.defekt` beiseitegelegt.
- Gesperrte Buttons zeigen ihren Tooltip trotzdem (`ToolTipService.ShowOnDisabled`); der Text
  kommt aus dem ViewModel und nennt den Grund.

## Menü „+ Neu“ nach Typ, vorhandene .wsb-Profile

- **Untermenüs je Typ** (Virtuelle Maschine, Sandbox, Systemabbild): Mit sieben Einträgen wurde
  die flache Liste unübersichtlich. Zugriffstasten (`_V`, `_H` …) und `AutomationProperties.Name`
  an jedem Eintrag halten das Menü per Tastatur und Bildschirmleser bedienbar.
- **Prüfliste gemeinsam:** `CheckResult`/`CheckStatus` liegen jetzt in `Isolarium.Core.Checks`,
  `CheckItemViewModel` in `App\Controls`. Die Darstellung kommt aus einer impliziten
  `DataTemplate` in `Themes\Styles.xaml` (nicht in `DataTemplates.xaml`, weil sie den Stil
  `CheckGlyph` per `StaticResource` braucht und das über getrennte Wörterbücher nicht zuverlässig
  auflöst). Neue Dialoge brauchen nur `<ItemsControl ItemsSource="{Binding Checks}" />`.
- **.wsb hinzufügen = kopieren:** Das Original bleibt unverändert; nur die Kopie im Profilordner
  wird später bearbeitet. Element-Namen liest die App ohne Rücksicht auf Groß-/Kleinschreibung
  (Microsoft dokumentiert `vGPU`, die App schreibt `VGpu`). Einstellungen, die der Profil-Dialog
  nicht kennt (z. B. `ProtectedClient`), gehen beim späteren Speichern verloren – darauf weist
  die Prüfliste als Warnung hin. Dateien über 1 MB werden nicht gelesen.

## Hyper-V-Export importieren und fremde VMs übernehmen

- **Eigenes Projekt `Isolarium.Migration`:** Leser, Prüfung und Umwandlung ohne WPF. Die
  Ermittlung (Dateien, Sperren, Platz – `ForeignVmProbe`) ist von der Bewertung
  (`ForeignVmChecker`, reine Logik) getrennt, damit sich alle Fälle ohne Dateien testen lassen.
- **qemu-img statt VBoxManage:** VBoxManage schreibt kein VHDX (nur VHD, danach zweiter Schritt
  mit doppeltem Platzbedarf) und trägt die Platte in die Medienliste von VirtualBox ein – das
  verändert die Quellumgebung. qemu-img liest VDI, VMDK (auch streamOptimized aus OVA) und VHD und
  schreibt dynamische VHDX direkt (`convert -p -f <fmt> -O vhdx -o subformat=dynamic`).
  Angeboten wird das winget-Paket `SoftwareFreedomConservancy.QEMU` (aktuelle Builds);
  `cloudbase.qemu-img` ist von 2015 und wird bewusst nicht angeboten. qemu-img liegt nach der
  Installation unter `C:\Program Files\qemu` und **nicht** im PATH – die Suche schaut dort nach.
  `.vhd` wandelt das Bordmittel Convert-VHD um. Hyper-V nimmt die VHDX von qemu-img an
  (geprüft mit Get-VHD und als Platte einer Gen-1- und einer Gen-2-VM).
- **Quelle nur lesen:** Alle Dateien werden nur lesend und mit `FileShare.ReadWrite|Delete`
  geöffnet. Sperren erkennt die App durch Öffnen mit `FileShare.Read` (Fehler 32/33), dazu
  VMware-`*.lck`-Ordner, `*.vmss` und den `stateFile` von VirtualBox. Snapshots und
  Differenzplatten sind ein Fehler: qemu-img würde nur den Stand umwandeln, den die gewählte Datei
  beschreibt; zusammenführen soll man in der alten Software.
- **OVA:** erst `tar -tf`; Einträge mit `..`, absoluten Pfaden oder `:` werden abgelehnt. Dann
  `tar -xf -C` in einen eigenen Ordner unter `%TEMP%\Isolarium`, der nach Analyse bzw.
  Umwandlung gelöscht wird (`DeleteTempFolder` löscht nur unterhalb von `%TEMP%`).
- **Abbruch:** Der Prozessbaum von qemu-img wird beendet, danach werden **alle** Zieldateien
  dieses Laufs gelöscht (mit kurzer Wiederholung, solange eine Datei noch gesperrt ist).
- **Vorgaben für „Neue VM“:** immer „Kein Netzwerk“ (eine fremde VM soll nicht unbeabsichtigt
  ins Netzwerk) und kein Installationsmedium. Secure Boot bei Linux mit der Vorlage „Microsoft
  UEFI CA“, sonst Windows; bei unbekanntem Gast ein Hinweis. Weitere Platten hängt CreateVm nach
  der Startplatte an (Gen 1: eigener SCSI-Controller, Gen 2: derselbe SCSI-Controller). Die
  umgewandelten VHDX kommen in die Abbild-Liste, auch wenn „Neue VM“ abgebrochen wird.
- **Import ohne Abbruch:** Import-VM lässt sich nicht sauber abbrechen (halb kopierte Dateien,
  halb registrierte VM). Deshalb gibt es nur eine Laufanzeige mit „bitte nicht schließen“; das
  Fenster lässt sich währenddessen nicht schließen.
- **Compare-VM-Bericht ist ein lebendes Objekt:** Er lässt sich nicht zwischen zwei
  PowerShell-Aufrufen aufheben. Das Import-Skript ruft Compare-VM deshalb noch einmal auf,
  wendet die Auswahl je Netzwerkkarte an (`keep:`, `connect:<Switch>`, `remove:`), prüft mit
  `Compare-VM -CompatibilityReport` erneut und importiert erst, wenn keine Meldung bleibt. Ein
  neuer Name wird nach dem Import mit Rename-VM gesetzt.

**Stolperfallen (gefunden beim echten Test mit TEST-VMs):**

- PowerShell unterscheidet bei Variablen **keine Groß-/Kleinschreibung**: `$adapters = …` im
  Skript überschrieb den Parameter `$Adapters`, die Auswahl „Kein Netzwerk“ kam nie an. Der Test
  `HyperVScriptsTests` prüft jetzt alle Skripte auf Zuweisungen an Parameternamen.
- Compare-VM liefert in `Incompatibilities[].Source` **eigene Kopien** der Adapter-Objekte;
  `IndexOf` und `-eq` finden sie nicht, nur der Vergleich der `Id`. Bei fehlendem Switch
  (Meldung 33012) ist `SwitchName` am Adapter **leer**; der Name steht nur im Meldungstext.
- Entfernen (`Remove-VMNetworkAdapter`) und Umhängen (`Connect-VMNetworkAdapter`) wirken am
  geplanten VM-Objekt des Berichts und beseitigen die Meldung 33012 (geprüft).
- Hyper-V-Meldungen sind lokalisiert: Die doppelte ID beim Registrieren heißt auf Deutsch
  „… bereits ein virtueller Computer mit diesem Bezeichner vorhanden“. Die Erkennung sucht
  deshalb nach „Bezeichner“ und „identifier“.
- In einer `.vbox` ohne `<Firmware>` ist die Firmware BIOS (VirtualBox-Vorgabe), nicht
  „unbekannt“. Unbekannt ist sie nur bei einer einzelnen Platte ohne Konfiguration und bei OVF
  ohne Firmware-Angabe.
- Im App-Projekt gibt es jetzt den Namensraum `Isolarium.App.Features.Migration`; ein
  unqualifiziertes `Migration.GuestOsFamily` löst darin auf. Im App-Code daher
  `global::Isolarium.Migration…` bzw. `using Isolarium.Migration;` verwenden.

## Oberfläche

Das WPF-Fluent-Design (`Application.ThemeMode="System"`) ist in .NET 10 noch als
experimentell markiert (Warnung WPF0001, im App-Projekt unterdrückt). Es liefert ohne
Fremdpaket ein modernes Aussehen, das dem hellen oder dunklen Windows-Design folgt.

**Stolperfallen (gefunden beim Testen):**

- Fehlende Werte in den Details: „–“ steht immer allein, nie als Rest in einem Satz („2 (Auslastung –)“,
  „Version –“). Zusammengesetzte Texte prüfen deshalb vorher, ob der Wert da ist (Prozessoren nur mit
  Auslastung, wenn die VM läuft). `DetailPlaceholderTests` prüft alle Texte einer VM in mehreren
  Sprachen und Zuständen auf „(–“, „–)“ und „–“ am Anfang oder Ende.
- `ProgressBar.Value` bindet standardmäßig in beide Richtungen. Bei einer schreibgeschützten
  Eigenschaft stürzt die Bindung ab („unerwarteter Fehler“) – daher `Mode=OneWay`.
- Mit dem Fluent-Design zeigt eine `ListView` mit `GridView` statt der Spalten nur den
  Klassennamen des Eintrags (die Fluent-Vorlage für `ListViewItem` enthält keinen
  `GridViewRowPresenter`). Tabellen deshalb als `DataGrid` mit `IsReadOnly="True"` und
  durchsichtigen Hintergründen (`Background`, `RowBackground`, `AlternatingRowBackground`),
  sonst sind die Zeilen im dunklen Design weiß.
- Symbole der Schrift Segoe Fluent Icons im C#-Code als Escape schreiben (`"\uE7BA"`), nicht
  als Zeichen – die Zeichen sind im Editor unsichtbar.
- Einträge einer `ItemsControl` sagen Bildschirmleser mit `ToString()` an – die
  Eintrags-ViewModels überschreiben es deshalb.
- Ordnerauswahl (`OpenFolderDialog`): Wird im Dialog ein Ordner neu angelegt und umbenannt
  und dann gleich „Ordner auswählen“ geklickt, liefert Windows manchmal noch den alten Namen
  („…\Neuer Ordner“), den es nicht mehr gibt (Diagnose mit `IFileDialogEvents`: Die Auswahl im Dialog zeigt
  erst nach einer Verzögerung den neuen Namen).
  Die App korrigiert das in `FilePickerService.PickFolder`: Gibt es den gelieferten Ordner nicht,
  wird der eine Unterordner genommen, der angelegt wurde, während der Dialog offen war. Ist das
  nicht eindeutig, erscheint ein Hinweis, und der Dialog öffnet sich im übergeordneten Ordner neu.
  Das gilt für alle Ordnerauswahlen der App (Speicherort „Neue VM“, Sandbox-Freigabe, Zielordner
  des Systemabbilds). Die Hintergrund-Timer der App waren nicht die Ursache.
  Sonderfall: Liegt im Ordner schon ein alter „Neuer Ordner“ (bzw. „New folder“, auch mit
  „(2)“), ist der veraltete Pfad gültig. Wurde während des Dialogs genau ein neuer Ordner
  angelegt und ist der gelieferte Ordner älter und trägt den Standardnamen, nimmt die App
  ebenfalls den neuen Ordner.
- Absturz beim „Durchsuchen …“ im Systemabbild-Dialog (Ereignisanzeige: .NET
  Runtime 1026): `InvalidComObjectException` in `WindowsSystemInfo.GetBitLockerState`. Die
  BitLocker-Abfrage läuft über `Shell.Application` in einem eigenen STA-Thread. Zwei Prüfungen
  liefen gleichzeitig (Dialog öffnet, Zielordner ändert sich), und die Shell gibt für dasselbe
  Laufwerk zwischengespeicherte Objekte zurück. Deren Wrapper gehörte zu einem schon beendeten
  Thread. Die Ausnahme fing niemand ab, und eine Ausnahme in einem eigenen Thread beendet die
  App sofort. Behoben: Die Abfragen laufen nacheinander (Sperre), die Shell-Objekte werden sofort
  freigegeben, und jede Ausnahme im Thread ergibt „BitLocker unbekannt“. Geprüft mit 30
  parallelen und 30 aufeinanderfolgenden Abfragen.
- Unerwartete Fehler beenden die App nie mehr kommentarlos. Sie werden in
  `%LOCALAPPDATA%\Isolarium\Logs\fehler-JJJJ-MM-TT.log` protokolliert (Dateien älter als 30
  Tage werden beim Start gelöscht) und angezeigt:
  - Fehler auf der Oberfläche: Meldung, die App läuft weiter.
  - Nicht abgewartete Tasks: Meldung, die App läuft weiter.
  - Ausnahmen in eigenen Threads: Meldung mit Hinweis, dass die App beendet wird. Abfangen lässt
    sich das in .NET nicht mehr, deshalb dürfen eigene Threads selbst keine Ausnahme durchlassen.

## Datenordner und Profilkennung

- Alle Ordnernamen stehen zentral in `Isolarium.Core.AppDataPaths`
  (`%LOCALAPPDATA%\Isolarium`, `%TEMP%\Isolarium`).
- Isolarium übernimmt bewusst **keine** Daten aus Vorgängerversionen und startet mit leerem
  Datenordner. Wer zurücksetzen will, löscht den Ordner.
- Jede `.wsb` enthält einen Kommentar `<!-- Isolarium-Profil: {json} -->` mit Angaben, die die
  `.wsb` selbst nicht abbildet (Laufwerksart, Bezeichnung, UNC-Pfad). Kommentare mit anderer
  Kennung werden ignoriert; dann gelten nur die `.wsb`-Elemente.

## Screenshot-Modus

- Startparameter `--screenshot`: Statt Rechner- und Benutzername zeigt die Oberfläche die
  Platzhalter „PC01“ und „Benutzer“ (Statusleiste, Kopfzeile der Übersicht, vorgeschlagener
  Dateiname des Systemabbilds). So lassen sich Screenshots ohne Nachbearbeitung veröffentlichen.
- Umsetzung: `Isolarium.Core.DisplayIdentity`, als Singleton registriert und optional in
  `MainWindowViewModel`, `HyperVAreaViewModel` und `WindowsSystemInfo` übergeben (ohne Angabe:
  echte Namen). Der Schalter wird vor `Host.CreateApplicationBuilder` aus den Argumenten
  entfernt, weil der .NET-Host `--schlüssel` sonst als Konfigurationswert auslegt.
- Absichtlich ein Startparameter und keine gespeicherte Einstellung: Er wirkt nur für diesen Lauf
  und kann nicht versehentlich eingeschaltet bleiben.
- Seit Dezember 2026 maskiert der Modus **jeden Text der Oberfläche**, nicht nur die drei Stellen:
  Der echte Profilpfad (`C:\Users\<Benutzer>.<Domäne>\…`) wird zu `C:\Users\Benutzer\…`, dazu
  `Domäne\Benutzer` → Benutzer, Profilordner- und Benutzername als ganze Wörter → Benutzer, Domäne
  (NetBIOS und DNS) → „DOMAIN“, Rechnername → „PC01“, Server in UNC-Pfaden (`\\server\…`, nicht
  `localhost`/`\\?\`/`wsl$`) → „SERVER“. Regeln in `Isolarium.Core.IdentityMasker` (Angaben über
  `IdentityFacts`, in Tests erfunden); `DisplayIdentity.Mask`/`UnmaskPath` bilden den Maskierer mit
  dem Platzhalter der aktuellen Sprache. Reihenfolge wichtig: Rechner vor Benutzer, sonst träfe
  „anna“ den Teil „ANNA“ in „PC-ANNA“ („-“ trennt Wörter).
- Umsetzung an der Oberfläche statt in jedem ViewModel (eine vergessene Stelle fiele erst auf dem
  veröffentlichten Bild auf): `Isolarium.App.Services.ScreenshotMasking` hängt sich per
  Klassen-Handler an `Loaded` von `TextBlock`, `TextBox` und `Window` und ersetzt Text/Runs/Titel per
  `SetCurrentValue` – auch nach jeder späteren Änderung (`DependencyPropertyDescriptor.AddValueChanged`).
  Damit sind Details, Tabellen, Tooltips, Dialoge (`MessageWindow`) und Fehlermeldungen erfasst.
  Eingabefelder mit Rückschreiben bekommen eine neue Bindung mit `MaskingConverter`: ins ViewModel
  geht nie ein maskierter Wert (unverändert → letzter echter Wert, sonst Profilpfad wieder
  eingesetzt). Win32-`MessageBox.Show` ist kein WPF – jeder Aufruf geht über
  `ScreenshotMasking.MaskText` (Test prüft alle Aufrufe).
- Stolperfalle: Elemente in einem beim Laden ausgeblendeten Bereich (`Visibility=Collapsed`)
  bekommen **nie** ein `Loaded`, auch nicht beim späteren Einblenden (so stand der Quellpfad im
  Dialog „Übernehmen“ unmaskiert da). Beim `Loaded` des Fensters wird deshalb der ganze logische
  und visuelle Baum durchgegangen.
- Ausgenommen (`ScreenshotMasking.Exclude="True"`) sind nur „Über Isolarium“ und „Unterstützen“ –
  dort stehen absichtlich die öffentlichen Angaben des Entwicklers. Tests:
  `ScreenshotMaskingTests` (Regeln, Rückweg, WPF auf eigenem STA-Thread, Einbindung).
- **Standardordner von Hyper-V** (Get-VMHost, z. B. ein selbst gewählter „C:\Hyper-V\Festplatten“) verraten die
  Einrichtung des Rechners und passen nicht zur Sprache der Bilder. Nach dem Laden des Hosts meldet
  `HyperVAreaViewModel` sie an `DisplayIdentity.UseHostFolders`; der Maskierer zeigt sie als
  „C:\Hyper-V\Virtual Hard Disks“ bzw. „C:\Hyper-V\Virtual Machines“ (so benennt Windows sie, in jeder Sprache gleich),
  `UnmaskPath` macht in Eingabefeldern wieder den echten Ordner daraus. Alle Ordner in **einem** Durchgang ersetzen:
  Sonst träfe „C:\Hyper-V“ (VM-Ordner) das schon ersetzte „C:\Hyper-V\Virtual Hard Disks“ noch einmal.
- **Setup:** `DisplayPath.Format` maskiert im Screenshot-Modus (`ISOLARIUM_SCREENSHOT=1`) ebenfalls mit
  `DisplayIdentity` – in der Windows Sandbox stand sonst „C:\Users\WDAGUtilityAccount\…“ im Bild der Deinstallation.

## Tests: WPF-Application nie mit OnLastWindowClose (Dezember 2026)

**Fehlerbild:** `ScreenshotMaskingTests.SpaeterErzeugteListeneintraege_WerdenMaskiert` scheiterte in etwa jedem
zweiten Gesamtlauf (`ArgumentNullException` in `VisualTreeHelper.GetChild`), einzeln nie. Längeres Warten half nicht.

**Ursache:** `ViewLoadTests` legte eine `Application` mit der Vorgabe `ShutdownMode.OnLastWindowClose` an und schloss
danach sein Fenster. Damit begann das Beenden der Application, deren STA-Thread gleich danach endete – das Beenden wurde
nie fertig, und WPF zeigt in einem Prozess, dessen Application sich beendet, kein Fenster mehr an (`Window.Show` tut
nichts, `IsVisible` bleibt `false`, Listen erzeugen keine Einträge). Lief `ViewLoadTests` zuerst, scheiterte jeder
spätere Test, der ein Fenster zeigt.

**Regel:** Eine `Application` in Tests immer mit `ShutdownMode.OnExplicitShutdown` anlegen.

## Tests: keine knappen Zeitlimits

**Fehlerbild:** Ein Testlauf direkt nach einem Build war einmal rot, alle Wiederholungen grün.
Welcher Test es war, ließ sich nicht mehr feststellen (die Ausgabe zeigte nur die Zusammenfassung).

**Ursache:** Die Sandbox-Prüfung fragt Pfade über `Task.Run(...).WaitAsync(Zeitlimit)` ab. Die
Tests setzten das Limit auf 200 bzw. 300 ms, obwohl ihre Attrappen sofort antworten. Gemessen
dauerte so eine Abfrage trotzdem bis zu 47 ms (Thread-Start, JIT); unter Last (Virenscan der frisch
gebauten DLLs, parallele Testklassen) reicht das Limit nicht mehr, und ein vorhandener Pfad gilt als
„nicht erreichbar“. Nachgewiesen mit 400 ms künstlicher Verzögerung in der Attrappe: im alten Stand
11 Fehlschläge (`SandboxEnvironmentProbeTests`, `SandboxProfileViewModelTests`), im neuen keiner.

**Regeln:**

- Zeitlimits in Tests aus `TestTimeouts`: `Generous` (30 s) für alle Tests ohne hängenden Pfad –
  dort darf das Limit nie entscheiden. `Hanging` (200 ms) nur, wenn ein Pfad absichtlich hängt
  (`FakePathProbe.Hanging`); dann ist „nicht erreichbar“ immer das richtige Ergebnis.
- Hängende Attrappen in `finally` freigeben (`Release()`), sonst blockiert ein fehlgeschlagener
  Test einen Pool-Thread bis zu 10 s und bremst andere Tests aus.
- Fehlschläge mit `--logger "trx;LogFileName=…"` festhalten; die Konsolenausgabe allein nennt
  den Test bei normaler Ausführlichkeit nicht zuverlässig. Seit Dezember 2026 geschieht das immer (siehe
  „Testprotokolle (trx)“ weiter unten).
- Erste Läufe auf GitHub (Windows-Runner, Dezember 2026): Der Checkout hat **CRLF** – reguläre Ausdrücke mit `$`
  im Multiline-Modus brauchen `\r?$`. WPF-Tests, die nach einer Änderung (z. B. `Visibility`) Bindungen oder Loaded
  prüfen, arbeiten vorher die Warteschlange ab (`Dispatcher.Invoke(…, DispatcherPriority.ContextIdle)`) – auf dem
  langsameren Runner war der Text sonst gelegentlich noch leer.

## Mehrsprachigkeit (aus StudyScope übernommen)

Aufbau wie in StudyScope, damit beide Programme gleich gepflegt werden:

- Texte in `.resx` je Projekt (`AppStrings` in Isolarium.App, `CoreStrings` in Isolarium.Core), neutral
  **Deutsch**, Übersetzungen `<Satz>.<kultur>.resx`. Typisierte Klassen erzeugt MSBuild
  (`StronglyTypedLanguage`, `PublicClass`), in XAML über `{x:Static res:AppStrings.Schlüssel}`.
- **Stolperfalle WPF:** Die XAML-Übersetzung baut eine temporäre Assembly (`*_wpftmp.csproj`), bevor
  die Ressourcen erzeugt sind – `AppStrings` fehlte dort (CS0234). Lösung im App-csproj: Ziel
  `IsolariumResourcesBeforeMarkup` erzeugt die Ressourcen vor `MarkupCompilePass1`, und die
  temporäre Assembly bindet `AppStrings.Designer.cs` ausdrücklich ein.
- Werte mit Platzhaltern nur über `Loc.Format` (ICU-MessageFormat mit CLDR-Mehrzahl), nie in XAML
  (`ResourceTests.Xaml_ShowsOnlyTextsWithoutPlaceholders`).
- Englisch ist Rückfall: `Directory.Build.targets` + `build/i18n/FillTranslationGaps.cs` ergänzen
  fehlende Texte weiterer Sprachen beim Build aus Englisch (wie StudyScope, Prüfbau
  `-p:IsolariumMarkFallback=true`).
- Sprache beim Start: `ISOLARIUM_UI_CULTURE` → `einstellungen.json` → Windows → Englisch
  (`UiLanguage.Resolve`). **Abweichung von StudyScope:** Beim Start `Apply`, nicht nur
  `ApplyDefaults`. Unter WPF trägt der Ausführungskontext schon vor `OnStartup` eine fest gesetzte
  Kultur (gemessen: selbst `Task.Run` lieferte de-DE trotz Vorgabe „en“), die Vorgabe wirkte also nie.
  Geprüft per UI Automation: Nach dem Wechsel erscheinen auch später geöffnete Dialoge in der neuen
  Sprache.
- **Wechsel sofort:** Das Hauptfenster ist transient; nach `LanguageChanged` baut `App` ein neues mit
  demselben (Singleton-)ViewModel, übernimmt Lage und Größe und schließt das alte. Alles im ViewModel
  (Auswahl, laufende Abläufe) bleibt, Texte aus XAML werden neu gelesen; Texte, die ein ViewModel
  selbst bildet, brauchen `RefreshTexts`.
- Jedes Fenster bekommt beim Laden `FlowDirection` und `Language` der Oberfläche (Klassen-Handler in
  `App`); bei Rechts-nach-links ist `Language` leer (siehe „Welle 3“).
- `CurrentCulture` folgt der Oberflächensprache. Die Konsolen-Codepage von `wsb.exe` deshalb über
  `GetOEMCP()` statt `CurrentCulture.TextInfo.OEMCodePage` (bei Englisch käme sonst 437 statt 850).
- Die Sprachwahl sitzt in der Statusleiste, weil das Menü „Hilfe“ genau drei Einträge hat.

## Hilfe-Menü und Unterstützung

- „Hilfe ▾“ steht am Ende der Aktionsleiste (Isolarium hat keine Menüleiste). Einträge über
  `IHelpService`; „Isolarium unterstützen ❤“ nur, wenn `DonationOptions.Current.HasAny`.
- Spendenwege wie StudyScope in `Support/donation.json` (eingebettet); eine Option erscheint nur mit
  gültigen Werten (https über `ExternalUrl`, IBAN mit Modulo 97). Verwendungszweck „Spende Isolarium“.
  `FUNDING.yml` und README nennen dieselben Adressen (Test).
- Symbole aus Segoe Fluent Icons statt Emoji (WPF zeigt Emoji nur einfarbig).
- Markennamen aus mehreren Wörtern („Google Pay“, „Apple Pay“) stehen in allen Sprachen mit geschütztem Leerzeichen
  (U+00A0) – die Kachel „Karte / Google Pay / Apple Pay“ brach sonst auch auf Deutsch zwischen „Apple“ und „Pay“ um
  (`BrandNameTests` prüft alle Ressourcen).
- „Über Isolarium“ zeigt `AppInfo.FullVersion` (mit Commit-Kennung). Name, Ort und E-Mail stehen nur
  in `AboutWindow.xaml` (Ausnahme für persönliche Daten, siehe CLAUDE.md).
- „Übersetzungsfehler melden“ öffnet `AppInfo.TranslationIssueUrl` – in der Adresse nur Sprachcode
  (gefiltert) und Version.
## Aktionsleiste: allgemeine Knöpfe zuerst

„+ Neu ▾“ und „Hilfe ▾“ stehen links nebeneinander, beide in der blauen Akzentfarbe (`AccentButton`).
Danach folgt ein Trennstrich, dann die Aktionen für den ausgewählten Eintrag (Starten … Löschen,
Aktualisieren). So sieht man sofort, was allgemein gilt und was sich auf VMs, Sandboxen und Abbilder
bezieht. Die Tab-Reihenfolge folgt der Reihenfolge in der Leiste (Neu → Hilfe → Starten …); der
Bildschirmleser-Hilfetext beider Knöpfe beginnt mit „Allgemeiner Knopf“.

### Einzeilig bei jeder Breite und Sprache (Dezember 2026)

- Die Leiste war ein `WrapPanel` und brach schon auf Englisch um („Refresh“ in der zweiten Zeile).
  Jetzt `Isolarium.App.Controls.CompactToolbarPanel` (immer eine Zeile) in drei Stufen:
  1. alles mit Beschriftung,
  2. von hinten so viele Aktionen wie nötig nur als Symbol (bei 1280 px auf Englisch nur
     „Aktualisieren“) – Tooltip bleibt, der Name kommt aus `AutomationProperties.Name` (jede Aktion
     setzt ihn ausdrücklich, weil die Beschriftung fehlt),
  3. reicht auch das nicht, wandern die Aktionen von hinten in das Menü „…“ (`Overview_Toolbar_More`;
     Einträge mit Symbol, Name, Befehl, Tooltip, Gruppen durch Trennstriche).
  „+ Neu“ und „Hilfe“ (`CompactToolbarPanel.Role="Pinned"`) bleiben immer voll sichtbar.
- Die Beschriftung hat den Stil `ToolbarLabel`: im Kompaktmodus `Hidden` mit Breite 0, nicht
  `Collapsed` – sonst fehlt die Zeilenhöhe und der Knopf ist niedriger als die übrigen.
- Ausgelagerte Knöpfe setzt das Panel auf `Visibility.Hidden` (nicht per Tab, nicht für Screenreader
  erreichbar, Messung unverändert); beim Wiedereinblenden `InvalidateProperty`, damit eine eigene
  Sichtbarkeitsbindung („Bearbeiten“ nur bei Sandboxen) wieder gilt. `Collapsed` setzt nur die Bindung.
- Stolperfalle beim Messen: Nach dem Umschalten von `IsCompact` gelten Knopf und Inhalt noch als
  gemessen – `Measure` lieferte die alte Breite. Das Panel erklärt den Teilbaum deshalb für ungültig.
  Breiten je Stufe werden zwischengespeichert (ein Sprachwechsel baut die Ansicht ohnehin neu auf).
- Bei der Mindestbreite 960 px reichen heute in allen Sprachen (auch Pseudo) Stufe 1–2; das Menü
  ist die Reserve für längere Sprachen und die zusätzlichen Knöpfe bei Sandbox und Abbild.
- Tests: `CompactToolbarPanelTests` (feste Breiten), `ViewLoadTests` (Übersicht mit den
  Ressourcen der App laden – ein fehlender Stil fiel sonst erst beim Start auf, siehe unten).
- Ein solcher Fehler (fehlende `StaticResource`) führte zum Stapelüberlauf: Das Meldungsfenster
  von `ShowError` lässt das Layout weiterlaufen, das warf erneut, Meldung auf Meldung. `ShowError`
  verschachtelt sich deshalb nie; weitere Fehler stehen dann nur im Protokoll.

## Texte aller Bereiche in Ressourcen (Schritt D)

- Jedes Projekt hat einen eigenen Satz `Resources\<Name>Strings.resx` (neutral Deutsch) + `.en.resx`:
  `AppStrings` (Oberfläche), `CoreStrings`, `HyperVStrings`, `SandboxStrings`, `MigrationStrings`,
  `SystemImageStrings`. Die typisierte Klasse entsteht automatisch über `Directory.Build.targets`
  (Ziel `IsolariumStronglyTypedStrings`) – ein neuer Satz braucht keinen Eintrag im csproj.
- Bewusst deutsch bleiben: Erkennungsmuster für Ausgaben von Hyper-V, wsb.exe und Windows; die PowerShell-Skripte
  in `HyperVScripts.cs` (deren `Write-Error`-Texte werden meist über die Fehlerkategorie übersetzt, „Der Import ist
  so nicht möglich …“ erscheint aber deutsch); Namen, die in Hyper-V landen („Neue virtuelle Maschine“,
  Checkpoint-Name, „Name (2)“); die Desktop-Namen der Sandbox-Freigaben in `SandboxConfigBuilder` („Laufwerk D“ …),
  weil sie in .wsb-Dateien stehen und den Standard-Startbefehl erkennen – eine Übersetzung würde vorhandene Profile als
  „eigener Befehl“ zeigen; Log-Texte, Datei- und Ordnernamen; Beschriftungen von Disk2vhd („Use Vhdx“ …).
- `DisplayFormat` formatiert nach `CultureInfo.CurrentCulture` (vorher fest de-DE). Die Tests setzen deshalb auch
  `CurrentCulture` auf de-DE (`TestCulture`).
- Der erhöhte Teil des Systemabbilds (seit Dezember 2026 ein PowerShell-Skript, siehe „Systemabbild mit Disk2vhd“)
  schreibt keine Texte, sondern Gründe und Angaben in `status.json`; die Meldung bildet die App in ihrer Sprache. Das
  löst nebenbei den früheren Grenzfall, dass ein mit fremden Administrator-Anmeldedaten erhöhter Hilfsprozess in der
  Windows-Sprache meldete. Die Zeilen in `fehler.log` sind sprachneutral (Datei, Zustand, Meldung von Windows), weil
  die App die letzte davon anzeigt.
- Werte, die im Modell entstehen und angezeigt werden (Prüfergebnisse, Hinweise zu Snapshots), werden bei jeder
  Prüfung neu gebildet; die Dialoge sind modal, ein Sprachwechsel währenddessen ist nicht möglich.
- Englisch ohne Apostroph-Kurzformen in Texten mit Platzhaltern („cannot“), damit das ICU-Quoting nichts verändert.

## Erkennung von Fehlern unabhängig von der Windows-Sprache

Die App wertet Fehler von Hyper-V, PowerShell und Windows aus. Meldungstexte kommen in der Sprache von Windows –
auf einem englischen, französischen oder niederländischen Windows griffe ein deutsches Muster nicht. Reihenfolge der
Erkennung (`HyperVErrorTranslator.GetDirectReason`):

1. **Eigene Kennungen der Skripte** (`Write-Error -ErrorId Hvm.…`, `HyperVErrorTranslator.ScriptErrors`):
   `Hvm.VmNotFound`, `Hvm.CheckpointNotFound`, `Hvm.NoShutdownService`, `Hvm.FileExists`, `Hvm.ImportIncompatible`.
   Die Meldung enthält dann nur Daten (Id, Pfad, Liste von Compare-VM), der Text kommt aus `HyperVStrings`.
   Die Skripte in `HyperVScripts.cs` enthalten keine deutschen Meldungen mehr (Test).
2. **Fehlerkennung der Hyper-V-Cmdlets** – erster Teil der `FullyQualifiedErrorId`
   (`InvalidState,Microsoft.HyperV.PowerShell.Commands.StartVM` → `InvalidState`). Im Modul vorkommende Kennungen
   (gelesen aus Microsoft.HyperV.PowerShell.Objects): AccessDenied, InvalidState, ObjectInUse, ObjectNotFound,
   OperationFailed, OutOfMemory, InvalidParameter, NotSupported, Unspecified.
3. **Kategorie** (`PermissionDenied`, `ObjectNotFound`, `ResourceExists`).
4. **Codes der Ausnahmekette** (`PowerShellRunner.CollectCodes`): HRESULT (ohne das allgemeine 0x80131500 von .NET),
   `ErrorCode` der Hyper-V-Aufträge (`VirtualizationOperationFailedException`, CIM-Rückgabewerte: 32769 Zugriff
   verweigert, 32775 ungültiger Zustand, 32778 zu wenig Speicher; 32768 = allgemein, sagt nichts) und
   `NativeErrorCode` (Win32: 5, 8, 80, 183, 1450).
5. **HRESULT als Text** in Meldung oder Ereignis („0x80070005“, „0x8007000E“, „0x800705AA“) – sprachunabhängig.
6. **Rückfall Meldungstext Deutsch und Englisch** – nur, wo es keinen Code gibt, vor allem bei Ereignissen und bei
   Meldungen von Stop-VM ohne Integrationsdienst. Andere Sprachen fallen dann auf „Hyper-V meldet: …“ mit dem
   Originaltext zurück; die Aktion wird trotzdem verständlich abgelehnt.

Weitere Stellen:

- **Import mit vorhandener VM-Kennung:** Compare-VM liefert nur den allgemeinen Auftragscode 32768; eindeutig ist das
  Ereignis **18072** (Hyper-V-VMMS-Admin). `HyperVException.EventIds` trägt die Ereignisnummern;
  `ImportVmViewModel.IsDuplicateIdError(ex)` prüft 18072, Text („Bezeichner“/„identifier“) nur als Rückfall.
  Geprüft am 10.12.2026 mit einer TEST-VM (Export, Compare-VM -Register/-Copy).
- **„Neuer Ordner“ im Ordnerdialog:** Den Namen nimmt `PickedFolderResolver` aus shell32 (Text 16888, Sprache von
  Windows), dazu „Neuer Ordner“/„New folder“ als Rückfall.
- Schon vorher sprachunabhängig: Fehlercodes von `wsb.exe` (HRESULT im Text), Zustände der VMs (englische Werte der
  Aufzählung), Namen in Zertifikaten (Signaturprüfung von Disk2vhd), Dateiformate von VirtualBox/VMware.
- Die von Compare-VM gemeldeten Unverträglichkeiten (Liste „Nummer: Meldung“) zeigt die App weiter im Wortlaut von
  Windows – es gibt sie nicht in einer anderen Sprache; die Nummer steht davor.

## Vorschlagsnamen, Sandbox-Ordner und Uhrzeit in der gewählten Sprache

- **Neue VM:** Vorschlag `AppStrings.NewVm_DefaultName` („Neue virtuelle Maschine“ / „New virtual machine“), Zähler
  „ (2)“ wie bisher. **Checkpoint:** `HyperVAreaViewModel.SuggestCheckpointName` mit dem Muster
  `Checkpoint_DefaultName` „{vm} - ({date} - {time})“ – Datum `d`, Uhrzeit `T` der Oberflächensprache (wie Hyper-V
  selbst; im Englischen also mit „/“ und AM/PM, das ist in Checkpoint-Namen zulässig). Gespeicherte Namen in Hyper-V
  bleiben, wie sie sind.
- **„Aktualisiert um …“:** Uhrzeit `T` der Oberflächensprache (Deutsch 14:05:09, US-Englisch 2:05:09 PM).
- **Ordner auf dem Desktop der Sandbox:** `SandboxStrings.Desktop_Drive`/`Desktop_DriveWithLabel` (ICU-`select` über
  usb/optical/network/drive) und `Desktop_Share`; `SandboxConfigBuilder.GetFolderName/GetDesktopName/GetDesktopNames`
  nehmen optional eine Kultur, sonst die Oberflächensprache. Neue .wsb-Dateien entstehen in der gewählten Sprache.
- **Standard-Startbefehl erkennen** (`SandboxProfileStore.FromElements`, nur .wsb ohne Metadaten der App – eigene
  Profile speichern „kein eigener Befehl“ ohnehin in den Metadaten):
  1. sprachunabhängig: Befehl = `explorer.exe "<SandboxFolder der ersten Freigabe in der Datei>"`;
  2. sonst Vergleich mit den Namen in jeder Sprache aus `SandboxConfigBuilder.KnownNameCultures` (Deutsch, Englisch und
     jede Sprache mit Satellitenassembly neben der App – neue Sprachen kommen automatisch dazu).
  Dabei fiel auf: Ohne Metadaten gehen Laufwerksart und Bezeichnung verloren („USB E (Stick)“ wurde als
  „Laufwerk E“ nachgerechnet) – deshalb Weg 1.
- Folge: Ein **eigener** Startbefehl, der einen Desktop-Ordner wie „Laufwerk D“ nennt, passt nach einem Sprachwechsel
  nicht mehr zum neuen Ordnernamen („Drive D“). Die Prüfung vor dem Start meldet das („liegt in keinem freigegebenen
  Ordner“); der Benutzer passt den Befehl an.

## Tests der Mehrsprachigkeit und Pseudosprache

- **`ResourceTests`** (seit Schritt D): jeder Satz in Deutsch und Englisch mit genau denselben Schlüsseln, keine leeren
  Texte, gleiche Platzhalter, gültiges ICU mit „other“ und den CLDR-Kategorien jeder Sprache, Code übergibt genau die
  Platzhalter, XAML zeigt nur Texte ohne Platzhalter.
- **`LocalizationCoverageTests`**: jede Mehrzahl mit 0, 1, 2 und 1000 in Deutsch und Englisch (kein Fehler, keine
  „{“ übrig, Einzahl und Mehrzahl verschieden – außer bei gleich lautenden Zweigen wie „# Fehler“); Formate je Sprache
  (Größe, Datum, Uhrzeit, Tausender, Laufzeit); Sprachwechsel behält Bereich, Filter und Auswahl und bildet gespeicherte
  Texte neu (`IFeatureArea.RefreshTexts`, z. B. „Aktualisiert um …“); `LocalizedNamesTests` für Vorschlagsnamen und
  Sandbox-Ordner.
- **Wächter gegen fest verdrahtete Texte:** C#-Zeichenketten, die nach Deutsch aussehen (Umlaute, ß, häufige Wörter),
  und **jeder** feste Anzeigetext in XAML (Text, Content, Header, ToolTip, Title, AutomationProperties) schlagen an.
  Begründete Ausnahmen stehen in der Liste im Test (Rückfall-Erkennung de/en, Werte von Hyper-V, Fehlerprotokoll,
  Produktnamen, Angaben zum Entwickler im Info-Fenster – dort über „nach: AppStrings.About_Developer“, damit der Name
  nicht im Test steht). Nicht mehr benötigte Ausnahmen meldet ein eigener Test. Der Wächter ist eine Heuristik: Ein
  englischer Text im C#-Code fällt nur in der Pseudosprache auf.
- **Pseudosprache `qps-ploc`:** `dotnet build -p:IsolariumPseudo=true` (nur Debug; Release bricht ab) erzeugt aus jeder
  englischen .resx eine Pseudo-Fassung (`build\i18n\PseudoLocalization.cs`): Akzente, „[ … ]“ und mindestens 40 %
  länger (Auffüllen mit „·“), Platzhalter, Auswahlwerte und gequotete Teile bleiben. Sie erscheint als „Pseudo
  (qps-ploc)“ in der Sprachauswahl, Mehrzahl nach englischen Regeln (`Loc.PluralCulture`), Formate der Kultur selbst.
  Erkennbar: Text ohne Akzente = fest verdrahtet, fehlende „]“ = abgeschnitten. Ein normaler Build löscht einen
  übrig gebliebenen Ordner `qps-ploc` in der Ausgabe. `UiLanguage.TryGetCulture` lässt die Kultur eigens zu (keine
  vordefinierte Kultur; .NET schreibt sie „qps-Ploc“). Die Umwandlung ist dieselbe Datei für Build und Tests
  (Testprojekt mit `ISOLARIUM_PSEUDO_TEXT_ONLY`, ohne den MSBuild-Teil).

## Oberflächenprüfung per UI Automation (Punkt 7)

- **Testzugang ohne Windows-Dateidialog** (nur Debug-Builds): Ist `ISOLARIUM_TEST_PICK_FILE` oder
  `ISOLARIUM_TEST_PICK_FOLDER` gesetzt, registriert die App `TestFilePickerService` statt des echten Dialogs. Jede Datei-
  bzw. Ordnerauswahl liefert dann den vorgegebenen Pfad – nur wenn er unter `%TEMP%` liegt und existiert, sonst gilt
  sie als abgebrochen; ein Windows-Dateidialog erscheint in diesem Modus nie (er zeigt die privaten Ordner des
  Benutzers). So lassen sich Import (Ordner mit einem `Export-VM` einer TEST-VM) und Übernahme (kleine `.vbox` mit einer
  64-MB-VDI aus `qemu-img create`) direkt öffnen. Release-Builds enthalten die Registrierung nicht (`#if DEBUG`).
- Geprüft wurden alle Dialoge in Deutsch, Englisch und der Pseudosprache (`qps-ploc`, Prüfbau mit
  `-p:IsolariumPseudo=true`) per UI Automation aus PowerShell: Texte, Sprache, abgeschnittene Texte und
  Überlappungen, dazu ein Bild je Fenster über `PrintWindow` (geht auch, wenn das Fenster verdeckt ist).
- Stolperfallen beim Prüfen:
  - Die Menüs „+ Neu“ und „Hilfe“ erscheinen in UIA **unter dem Hauptfenster**, nicht als eigenes Fenster; die
    Untermenü-Einträge findet man als `MenuItem` mit dem Namen aus `*_Name` (ohne Unterstrich der Zugriffstaste).
  - Ein Kontextmenü schließt sich sofort wieder, wenn das Hauptfenster nicht im Vordergrund ist – vorher
    `SetForegroundWindow` aufrufen.
  - Überlappungen in Dialogen mit `ScrollViewer` sind meist nur gescrollter Inhalt unter der Knopfleiste; die
    Breitenmessung per GDI liegt etwa 15 % über WPF.
  - Pfade im Dateidialog über die Tastatur eintippen und den **langen** Pfad nehmen (`$env:TEMP` enthält einen
    8.3-Kurznamen, die Autovervollständigung springt dann in einen falschen Ordner).
  - In PowerShell sind `$p` und `$script:P` dieselbe Variable (Groß-/Kleinschreibung zählt nicht).
- Spaltenbreiten der Übersicht: `Width="Auto"` reicht nicht – bei wenig Platz drückt das DataGrid solche Spalten auf
  20 px zusammen. `HyperVView.UpdateColumns` setzt eine Mindestbreite aus der Überschrift in der aktuellen Sprache
  (+ 30 px für Rand und Sortierpfeil); „Typ“ ist `Auto` mit Mindestbreite 96, weil „Sandbox“ und „Abbild“ je nach
  Sprache verschieden lang sind.
- **Kein waagrechter Bildlauf in der Übersicht** (auch bei 960 px, in jeder Sprache): `UpdateColumns` misst Überschrift
  und Werte jeder Spalte und blendet bei Platzmangel Zahlenspalten aus, in fester Reihenfolge Gen., CPU-Last, CPUs,
  Laufzeit, Arbeitsspeicher (Rechnung in `ColumnFit`, getestet). Die Werte stehen weiter in den Details der Auswahl.
  Name (min. 120) und Status (min. 150) kürzen mit „…“ und Tooltip. Die Knopfspalte für fehlende Abbilder erscheint nur,
  wenn ein Eintrag sie braucht. Neu berechnet bei Größenänderung (auch über den GridSplitter), geänderter Liste und
  jeder Aktualisierung. Kurztexte für Überschriften wurden verworfen: Abkürzungen wären in jeder Sprache neu zu
  übersetzen, und Platz für alle sieben Spalten gibt es bei 960 px ohnehin nicht. Geprüft per UI Automation
  (`ScrollPattern.HorizontallyScrollable`) in de, ar, el und der Pseudosprache bei 960, 1100 und 1280 px.
- Einträge eines `ItemsControl` meldet WPF dem Screenreader über `ToString()` – Datenklassen, die dort angezeigt
  werden, überschreiben `ToString` mit ihrem Anzeigenamen (`DonationTile`, `ImportAdapterViewModel`, `VolumeChoice`). Ohne
  Überschreibung las die Sprachausgabe den Klassennamen bzw. bei Records den ganzen Datensatz vor (`ScreenReaderNamesTests`).
- Englische Texte verwenden typografische Anführungszeichen “…” (wie die deutschen „…“). Gerade `"` bleibt nur, wo das
  Zeichen selbst gemeint ist (Liste unzulässiger Zeichen in Namen).
- Symbole der Schrift Segoe Fluent Icons stehen nur als Escape im Quelltext; `SourceGlyphTests` prüft das für alle
  `.cs`-, `.xaml`- und `.resx`-Dateien (in `SupportViewModel` standen sie als unsichtbare Zeichen).
- Sprachwechsel und langlebige Schleifen: Die Kultur wandert in .NET mit dem Ausführungskontext. Eine beim Start
  begonnene Schleife (Aktualisierung der Übersicht alle 3 s, Zustand der Sandbox, Fortschritt des Systemabbilds) lief
  nach einem Wechsel mit der Startsprache weiter – „Updated at …“ wurde nach wenigen Sekunden wieder „Aktualisiert um
  …“. Jede solche Schleife ruft zu Beginn jedes Durchlaufs `UiLanguage.FollowDefaults()` auf (übernimmt die mit
  `Apply` gesetzte Vorgabe). Neue Schleifen mit `PeriodicTimer` o. Ä. brauchen das ebenso.
- Pseudosprache (qps-ploc, +40 %): keine abgeschnittenen Texte in Hauptfenster, Menüs, neuer VM, Checkpoints, Sandbox,
  Import, Übernahme, Systemabbild, Über und Unterstützen; Sprachwechsel über die Statusleiste behält Auswahl und Filter.
- Tests mit formatierten Texten (Datum, Uhrzeit, Zahlen) vergleichen über `FormatText.Equal` (Tests/Localization/
  TestCulture.cs): Alle Leerzeichenarten (Unicode „Space Separator“, z. B. U+202F vor „PM“ oder als Tausendertrenner in
  neueren ICU-Daten) gelten als gleich. Wo der Text aus Datum/Uhrzeit der Kultur zusammengesetzt wird (Checkpoint-
  Vorschlag, „Aktualisiert um …“), prüft der Test nur den Rahmen und setzt `FormatText.Date/Time` der Kultur ein – so
  bleiben die Tests auf anderen Rechnern und in der CI stabil. Texte aus Ressourcen holen Tests über den typisierten
  Schlüssel (`MigrationStrings.Analyze_VirtualBoxSnapshotDisks`), nie über eine Suche nach dem Wortlaut.

## Welle 1: Französisch, Spanisch, Italienisch, Portugiesisch, Niederländisch, Polnisch

- Übersetzt mit KI, je Sprache ein Glossar unter `docs/i18n-glossar/<sprache>.md` (Sprachregeln wie in StudyScope,
  dazu die Begriffe aus `docs/i18n-glossar.md`). Unsichere Stellen stehen in `docs/i18n-review-welle-1-<sprache>.csv`
  (per `.gitignore` nur lokal) – Grundlage für eine spätere Durchsicht.
- Abweichend von StudyScope steht die Auslassung in allen Sprachen mit Leerzeichen davor („Parcourir …“), wie im
  deutschen und englischen Original von Isolarium.
- Portugiesisch ist europäisches Portugiesisch (`pt`, Mehrzahl nach pt-PT über `Loc.PluralCulture`).
- `ResourceTests.CompleteLanguages` verlangt für en und alle Sprachen der Welle 1 jeden Schlüssel; spätere Wellen
  dürfen Lücken haben (Englisch als Rückfall). `EveryMachineTranslatedLanguage_HasAGlossary` verlangt das Glossar.
- Maschinell übersetzt ist jede Sprache außer de/en (`UiLanguage.IsMachineTranslated`, Pseudosprache ausgenommen).
  Hinweis darauf unten im Sprachmenü (`Language_MachineTranslated`, Klick öffnet „Übersetzungsfehler melden“) und in der
  README. Das Sprachmenü baut `MainWindow.FillLanguageMenu` bei jedem Öffnen im Code auf (Sprachen + Trennlinie +
  Hinweis); per `ItemsSource` ließen sich die zwei Arten von Einträgen nicht mischen. Der Hinweis steht in einem
  `TextBlock` als Header, damit er umbricht und ein „_“ nicht als Tastenkürzel gilt.
- Die Erkennung des Standard-Startbefehls der Sandbox und die Ordnernamen gelten automatisch für die neuen Sprachen
  (Satellitenordner); der Test nimmt als Beispiel einer unbekannten Sprache seit Welle 2 Türkisch („Sürücü D“).
- Fluent-RadioButtons haben eine Mindestbreite aus der Vorlage; lange Beschriftungen (polnisch „Maszyny wirtualne“)
  ragten darüber hinaus und berührten den nächsten Knopf. Waagrechte Reihen von RadioButtons setzen `MinWidth="0"` und
  einen festen Abstand (Filter der Übersicht).
- Oberflächenprüfung in fr und pl (UI Automation, alle Dialoge wie in Punkt 7): keine abgeschnittenen Texte, keine
  deutschen oder unübersetzten englischen Reste; einziger Befund war die Filterzeile (behoben). Das Prüfskript meldet
  für weitere Sprachen deutsche Reste und Texte, die wörtlich einem mehrwörtigen englischen Text entsprechen.

## Welle 2: übrige europäische Sprachen (wie StudyScope)

- sv, da, nb, fi, cs, sk, hu, ro, el, bg, hr, sl, uk, ru – Umfang wie Welle 2 von StudyScope. Je Sprache Glossar
  (`docs/i18n-glossar/<sprache>.md`, Grundregeln aus StudyScope an Isolarium angepasst) und Review-Liste
  `docs/i18n-review-welle-2-<sprache>.csv` (nur lokal; Schwerpunkt: Namen von Windows-Gruppen, -Features und -Dialogen
  sowie Hyper-V-Begriffe, die ohne lokalisiertes Windows nicht sicher sind).
- Die resx entstehen nicht von Hand: Übersetzungen als JSON (Schlüssel → Text), ein Skript setzt sie in eine Kopie der
  englischen resx ein (gleiche Reihenfolge, Kommentare und Zeilenenden; meldet fehlende, unbekannte und wortgleich
  englische Texte). So bleibt die Datei byte-gleich zur englischen Struktur, und kein Schlüssel kann verloren gehen.
- `ResourceTests.CompleteLanguages` verlangt auch für Welle 2 jeden Schlüssel. Die Mehrzahlprüfung greift für die
  neuen Kategorien (cs/sk/uk/ru `one/few/many/other`, ro/hr `one/few/other`, sl mit `two`) – gegengeprüft mit einer
  absichtlich falschen Kategorie.
- Sprachen weichen bewusst in Anrede und Knopfform voneinander ab, jeweils wie im lokalisierten Windows (z. B. hr, cs,
  sk, ro, uk, ru, bg, el höflich; Knöpfe als Infinitiv, Imperativ oder Substantiv) – festgehalten im jeweiligen Glossar.
  Einheitlich bleiben „ …“, MB/GB und „VM“ (auch in Kyrillisch und Griechisch).
- Tastenkürzel in el, bg, uk, ru liegen auf Buchstaben der eigenen Schrift („_Νέο“) – mit lateinischer Tastatur nicht
  erreichbar, wie in den lokalisierten Windows-Menüs.
- Oberflächenprüfung in den zwei längsten Sprachen: Griechisch (121 % der englischen Textlänge) und Ungarisch (114 %).
  Keine abgeschnittenen Texte, keine deutschen oder englischen Reste; Aktionsleiste bei 1280 und 960 px einzeilig (auch
  ru). Das Prüfskript hielt ungarische Texte wegen ö/ü zunächst für deutsch – für Sprachen mit eigenen Umlauten prüft es
  jetzt nur deutsche Wörter.

## Welle 3: Arabisch (rechts nach links)

- `ar` mit Glossar `docs/i18n-glossar/ar.md` (Hocharabisch, höflich-neutral, Ziffern lateinisch, „،“ und „؛“, «…»,
  Mehrzahl mit allen sechs CLDR-Kategorien) und Review-Liste `docs/i18n-review-welle-3-ar.csv` (nur lokal). Erstellt wie
  Welle 2 (JSON → Kopie der englischen resx). `ResourceTests.CompleteLanguages` enthält `ar`.
- Spiegelung: Fenster, Kontextmenüs, ToolTips und Popups bekommen `FlowDirection` der Oberfläche (Klassen-Handler in
  `App`). Felder mit Pfaden, Befehlen und Adressen sind ausdrücklich `FlowDirection="LeftToRight"`. Richtungssymbole
  (Zurück/Weiter, Untermenüpfeil) über den Stil `IconTextDirectional`, der bei RTL spiegelt; Symbole ohne Richtung
  bleiben ungespiegelt. „›“ spiegelt Unicode selbst (Bidi_Mirrored), „▸“ nicht – im Arabischen steht „◂“.
- **WPF kennt die Unicode-Isolate (U+2066–2069) nicht** und wertet auch Einbettungen (LRE/PDF) nicht aus; nur LRM/RLM
  wirken. `BidiText.Isolate` bildet ein Isolat deshalb mit `RLM LRM … LRM RLM` nach (bei LTR-Oberfläche unverändert).
  `Loc.Format` isoliert in RTL-Oberflächen jeden einfachen Wert mit lateinischem Anfang (Pfade, Namen, Größen; nicht die
  Werte von plural/select), `Loc.List` jeden Eintrag. `Loc.FormatName` (Namen, die außerhalb der App weiterleben:
  VM-, Checkpoint-, Ordnernamen) setzt nie Marken und entfernt sie auch aus Datum/Uhrzeit der Kultur (.NET schreibt für
  „ar“ U+200F in Datumsangaben). Werte aus Bindungen isoliert der `BidiIsolateConverter` (`{StaticResource Isolate}`) –
  in Tabellen und Details auch Laufwerksbuchstaben, Größen, Arbeitsspeicher, Auslastung und Laufzeit.
- In den arabischen Texten selbst steht eine LRM, wo ein lateinischer Ausdruck mit einem neutralen Zeichen beginnt
  oder endet („‎.wsb“, „C:\‎“, „(winget)‎“ nach einem lateinischen Wort, Komma „،“ direkt dahinter). Die Regeln stehen in
  `tests/…/Localization/RtlLatinRuns.cs`, `ResourceTests.RightToLeftTexts_MarkLatinRunsThatStartOrEndWithNeutrals`
  verlangt sie für jede RTL-Sprache, `RtlLatinRunsTests` zeigt sie an Beispielen. Ein Skript setzt die Marken beim
  Erstellen der resx. Namensvorlagen (`NewVm_DefaultName`, `Checkpoint_DefaultName`, `Desktop_*`) bleiben ohne Marken.
- Feste lateinische Angaben in XAML (Entwickler, Technik im Dialog „Über“) stehen als `&#x200F;&#x200E;…&#x200E;&#x200F;`.
- Win32-Meldungsfenster (`MessageBox`) spiegeln nicht von selbst: `RtlMessageBox` setzt `MessageBoxOptions.RtlReading | RightAlign`;
  die Fehlermeldung isoliert Meldungstext und Logpfad (`ErrorLog.UserMessage`).
- **Sprache des Fensters bei RTL leer:** Mit `Language="ar"` (xml:lang) behandelt WPF lateinische Ziffern wie arabische
  Zahlen – auch mit Marken und `NumberSubstitution`-Vorgaben: „TEST VM (2)“ wurde „(2) TEST VM“, „512 MB“ wurde „MB 512“.
  Mit `XmlLanguage.Empty` gilt der Bidi-Algorithmus wie beschrieben (im Render-Test Zeile für Zeile verglichen). RTL-
  Fenster bekommen deshalb `XmlLanguage.Empty`; die Schrift (Segoe UI) deckt Arabisch trotzdem ab.
- WPF ersetzte in RTL-Fenstern Ziffern durch arabisch-indische („٩:٤٠“). `NumberSubstitution.SetSubstitution(…,
  European)` per Loaded-Handler an Fenstern, ContextMenu, ToolTip und Popup; `OverrideMetadata` auf
  `FrameworkElement` geht nicht („PropertyMetadata is already registered“, Absturz beim Start).
- .NET formatiert „ar“ mit lateinischen Ziffern und den Trennern ٬ ٫ („1٫0 TB“); diese zählen in
  `BidiText.IsRightToLeftChar` als schwach, damit Größen LTR bleiben. Nur ar-SA rechnet mit dem Hijri-Kalender
  (UmAlQura); die Oberfläche nutzt das neutrale „ar“, also gregorianisch.
- **Pfade immer links nach rechts:** Ein Pfad mit arabischen Abschnitten („C:\…\جهاز ظاهري جديد.vhdx“) erschien mit
  Marken in umgekehrter Abschnittsreihenfolge – Marken können keine LTR-Einbettung erzeugen. Reine Pfadanzeigen sind
  deshalb eigene Textblöcke mit dem Stil `PathText` (`FlowDirection="LeftToRight"`, links = Zeilenanfang, bricht auch im
  Pfad um), wie die Eingabefelder. Beschriftung und Pfad stehen getrennt: Die Texte „Wird angelegt als:“,
  „Konfiguration:“, „Festplatten:“ und „Die VM nutzt die Dateien direkt in:“ haben keinen Platzhalter mehr, die Ansicht
  setzt den Pfad daneben (`PathLine` für mehrere Zeilen, im Import). Ebenso der Pfad einer Sandbox-Freigabe. Pfade
  mitten in einem Satz (Meldungen) bleiben isoliert; dort kann ein arabischer Abschnitt weiter umgekehrt stehen.
  Geprüft per Pixelvergleich: Ein LTR-Textblock im RTL-Fenster zeichnet den Pfad spaltengleich mit einer LTR-Referenz
  (bis auf Kantenglättung); die Bilderkennung liest die Zeile dagegen in logischer Reihenfolge und taugt dafür nicht.
- **Namensfelder nach Inhalt:** `AutoTextDirection.IsEnabled` (wie `dir="auto"`) setzt die Schreibrichtung eines
  Eingabefelds nach dem ersten starken Buchstaben – „TEST VM (2)“ stand im arabischen Namensfeld sonst als „(TEST VM (2“.
  Gilt für die Namen in neuer VM, Import, Übernahme, Sandbox-Profil und im Eingabedialog (Checkpoint, Umbenennen).
- **Geschützter Bindestrich:** In RTL-Texten steht zwischen lateinischen Zeichen U+2011 („Compare‑VM“, „Hyper‑V“) –
  ein Umbruch am Bindestrich verteilte den Namen sonst auf zwei Zeilen mit falsch stehender Klammer. Teil der Regeln in
  `RtlLatinRuns` (Segoe UI und Yu Gothic UI haben das Zeichen, Microsoft YaHei UI nicht – für zh nicht verwenden).
  Folge für Prüfskripte: UI-Automation-Namen enthalten dann U+2011.
- Import und Übernahme auf Arabisch über den Testzugang geprüft (Ordner mit arabischen Namen unter `%TEMP%`): Ziele,
  Namen und Prüfungen in Ordnung. Dabei aufgefallen: `qemu-img.exe` liest seine Argumente in der ANSI-Codepage, Pfade mit
  arabischen (oder chinesischen/japanischen) Zeichen kommen als „?“ an – eine Übernahme aus bzw. in solche Ordner
  scheiterte (gelöst nach 0.2.4, siehe „qemu-img und Pfade mit Sonderzeichen“).
- Oberflächenprüfung (UI Automation + PrintWindow, mit `--screenshot`): Übersicht, Details, Checkpoints, Menüs, neue VM,
  Checkpoint, Sandbox-Profil mit Laufwerksauswahl, Systemabbild, „Über“. Befunde (Ziffern, Klammern, Laufwerks-
  buchstaben, Größen, abgeschnittene Spaltenüberschrift in der Laufwerksauswahl, Pfeil ▸) sind behoben. Übernahme und
  Import zunächst nur bis zum Dateidialog; inzwischen über den Testzugang (`TestFilePickerService`) ganz geprüft.
- Prüf-Stolperfallen: PrintWindow liefert RTL-Fenster gespiegelt (Bild zurückspiegeln, wenn `WS_EX_LAYOUTRTL` gesetzt
  ist). Beim Lesen von Bildern arabischer Zeilen gibt die Bilderkennung den Text in logischer Reihenfolge wieder – die
  Lage lateinischer Teile lässt sich so nicht sicher beurteilen; objektiv prüft ein Pixelvergleich mit einer
  LTR-Referenz oder der Text per UI Automation (Marken sichtbar). Keine Bildschirmaufnahmen (erfassen fremde Fenster).
- **Format nach der Oberflächensprache (Release-Prüfung 0.1.0):** Auf Arabisch stand im Detailbereich scheinbar
  „4,0 GB“. Tatsächlich war es „4٫0“: .NET kombiniert für „ar“ lateinische Ziffern mit dem arabischen Dezimalzeichen
  U+066B, und Segoe UI zeichnet es fast wie ein Komma (per UI Automation erkennbar, im Bild nicht).
  `UiLanguage.WithLatinDigitSymbols` setzt für solche Kulturen die CLDR-Trennzeichen lateinischer Ziffern („.“, „,“,
  „%“, „-“ ohne Marke): „4.0 GB“. Außerdem formatieren und lesen alle Anzeigen Zahlen über `UiLanguage.FormatCulture`
  (= Oberflächensprache samt Region, Pseudosprache wie Englisch), nie über `CultureInfo.CurrentCulture` –
  `CurrentUICulture` und `CurrentCulture` setzt `UiLanguage.Apply` gleich, sie wandern aber getrennt mit dem
  Ausführungskontext. `Loc.Format` nutzt dieselben Trennzeichen. Ein Test im Quelltext wacht darüber.
- **Zusammengesetzte Angaben:** „Größe · Datum“ der Abbilder erschien als „2026/12/MB · 11 4“ – Ziffern, Einheit und die
  Schrägstriche des arabischen Datums (mit RLM) wurden über den Trenner hinweg neu geordnet. Solche Angaben entstehen
  nur über `DisplayFormat.Join` (jede Angabe einzeln mit `BidiText.Isolate`, Trenner außerhalb) oder `Loc.Format`
  (isoliert jeden Textwert), nie per Interpolation mit „ · “ (Test).

## Welle 4: Chinesisch (vereinfacht) und Japanisch

- `zh` (neutral = vereinfachtes Chinesisch, angezeigt „中文（简体）“, wie StudyScope) und `ja`, Glossare
  `docs/i18n-glossar/zh.md` und `ja.md`, Review-Listen `docs/i18n-review-welle-4-zh.csv` und `…-ja.csv` (nur lokal).
  Erstellt wie Welle 2/3 (JSON → Kopie der englischen resx), `ResourceTests.CompleteLanguages` enthält beide; Mehrzahl
  nur `other`. Traditionelle Systeme (zh-TW/HK/MO/Hant) bekommen Englisch (`UiLanguage.IsTraditionalChinese`), von Hand
  ist 中文（简体） wählbar.
- **Schreibregeln:** zh mit „你“, vollbreiten Satzzeichen （：，。；“…”）, ja mit です/ます, 「…」 und halbbreiten
  ? ! : ( ). Zwischen CJK und Latein/Ziffern/Platzhaltern steht ein Leerzeichen (beide Sprachen, wie Windows), keines vor
  „…“. Tastenkürzel wie in Windows hinter dem Text: „新建(_C)…“, „新規作成(_C)…“ – Buchstabe aus dem Englischen
  (WPF zeigt „(C)“ und unterstreicht bei Alt). Begriffe wie der Hyper-V-Manager der jeweiligen Sprache (zh 检查点/关闭,
  ja チェックポイント/停止). „关闭“ steht wie dort für den Zustand „Aus“ und den Befehl „Ausschalten“.
- **Sprachkennung = Schriftwahl:** WPF wählt die Ersatzschrift für CJK-Zeichen nach `Language` (xml:lang), Segoe UI hat
  keine. Gemessen über die Glyphen-Schriften eines GlyphRun: `zh`, `zh-CN`, `zh-Hans` → alles Microsoft YaHei UI; `ja` →
  Yu Gothic UI; ohne bzw. mit deutscher Kennung eine Mischung aus Yu Gothic UI und Microsoft JhengHei (traditionelle
  Formen) – sichtbar falsche Zeichenformen. Deshalb `UiLanguage.LanguageTag` (neutrales „zh“ → „zh-Hans“, wie das HTML
  in StudyScope; sonst `IetfLanguageTag`) an Fenstern **und** über `App.OnPopupLoaded` an ContextMenu, ToolTip und
  Popup (eigene Fenster, erben die Sprache nicht). RTL-Oberflächen behalten `XmlLanguage.Empty` (siehe Welle 3).
- Vollbreite Satzzeichen (：，。（）「」) kommen aus YaHei/Yu Gothic mit voller Breite (Segoe UI hat sie nicht); der
  Freiraum hinter „显示：“ steckt im Zeichen. U+2011 (geschützter Bindestrich) fehlt in YaHei UI – nur in RTL-Texten.
- **Umbruch:** WPF bricht CJK-Text zwischen beliebigen Zeichen um und hält dabei Satzzeichen am Zeilenende; lateinische
  Wörter bleiben ganz. Lange Hinweise in Dialogen brechen damit sinnvoll. Ausnahme waren Aufzählungen mit „ / “:
  „银行卡 / Google Pay / Apple Pay“ brach in „Apple | Pay“ – in zh/ja ohne Leerzeichen um die Schrägstriche.
- Wortstellung: „Lizenz: Licensed under the [Link]“ passt nicht wörtlich; zh „采用 Apache License 2.0“, ja
  „使用許諾条件 Apache License 2.0“.
- Oberflächenprüfung (UI Automation + PrintWindow, `--screenshot`) in beiden Sprachen: Übersicht (bei 960 px ohne
  waagrechten Bildlauf), Menüs mit Kürzeln, neue VM, Sandbox-Profil (mit „Erweitert“), Import und Übernahme über den
  Testzugang, Systemabbild, „Über“, „Unterstützen“ – keine Kästchen, keine abgeschnittenen Texte. Behoben: Lizenzzeile,
  „Apple Pay“-Umbruch, zh „账户“ statt „帐户“ (später zurückgenommen: Windows schreibt „帐户“, siehe Handbuch zh/ja). „Netzwerkkarte“ im Import ist der Adaptername aus der
  exportierten VM (Daten, keine Übersetzung).
- `qemu-img.exe` liest Argumente in der ANSI-Codepage (siehe Welle 3) – betrifft auch Pfade mit chinesischen oder
  japanischen Zeichen (gelöst nach 0.2.4).
- Prüf-Stolperfalle: PrintWindow-Skripte müssen DPI-bewusst sein (`SetProcessDPIAware`), sonst ist das Bild bei 125 %
  auf 80 % der Fenstergröße abgeschnitten.

## Veröffentlichung (Release 0.1.0, Dezember 2026)

**Entscheidung:** self-contained für **win-x64**, als **Ordner** (kein Single-File), gepackt als
`Isolarium-<Version>-win-x64.zip` mit `….zip.sha256` (Format wie `sha256sum`). Ohne `.pdb`.

**Geprüft (Probe-Builds):**

| Art | ZIP | entpackt |
|---|---|---|
| framework-abhängig | 16 MB | 45 MB |
| self-contained, Ordner | 73 MB | 177 MB |
| Single-File | – | 170 MB, trotzdem mit Ordner `runtimes\` |

- *Framework-abhängig* verworfen: Die .NET 10 Desktop Runtime ist auf Windows 11 nicht vorinstalliert, und in der
  Windows Sandbox (sauberes System) startet die App sonst gar nicht. Nachteil von self-contained: Ein Sicherheitsupdate
  der Laufzeit braucht ein neues Release. Das SDK steht deshalb in `global.json` auf dem neuesten Patch (10.0.116 →
  Laufzeit 10.0.16); vor jedem Release `dotnet sdk check` ausführen.
- *Single-File* verworfen: PowerShell braucht seine Module als Dateien unter `$PSHOME\Modules`; der Bundler legt den
  Ordner `runtimes\` trotzdem daneben und schließt `build.manifest` mit Warnung NETSDK1236 aus. Kein Vorteil, nur Risiko.
- *win-arm64* vorerst nicht: Hyper-V und Sandbox gibt es auch auf ARM64, aber ohne ARM-Gerät ist nichts davon prüfbar
  (auch Disk2vhd und qemu-img nicht).
- Sprachen: Alle eigenen Übersetzungen kommen als Satellitenassemblies mit. `SatelliteResourceLanguages` nennt alle 25
  Sprachen der Oberfläche, damit auch WPF-eigene Texte (Kontextmenü von Textfeldern usw.) der Laufzeit in diesen
  Sprachen im Paket sind (`ReleaseLanguagesTests` vergleicht die Liste mit den `AppStrings.*.resx`). Die Pseudosprache
  kann nicht ins Release (Release-Build bricht ab, das Skript prüft zusätzlich).

**Fehler gefunden: Eingebaute PowerShell-Module fehlten.** Das NuGet-Paket `Microsoft.PowerShell.SDK` legt die Module
(`Microsoft.PowerShell.Utility`, `…Management`, `…Diagnostics`, `…Security`, `CimCmdlets` …) unter
`runtimes\win\lib\net10.0\Modules` ab, PowerShell sucht sie aber nur unter `$PSHOME\Modules` (`$PSHOME` = Ordner der Exe).
Folge: `Select-Object`, `Sort-Object`, `ConvertTo-Json`, `Get-WinEvent` usw. waren unbekannt; Hyper-V-Cmdlets liefen.
Betroffen waren „Neue VM“ der Generation 1 mit ISO (`Get-VMDvdDrive | Select-Object -First 1` → Abbruch) und die
Ereignisse in den Fehlerdetails (still leer). Lösung:
- `Isolarium.HyperV.csproj` kopiert die Module per `None`-Einträgen (`GeneratePathProperty`, `Link="Modules\…"`) in die
  Ausgabe; über die Projektverweise landen sie bei App, Tests und im Publish-Ordner.
- `RuntimeIdentifier` `win-x64` in `Directory.Build.props` (mit `AppendRuntimeIdentifierToOutputPath=false`, die Pfade
  bleiben): Nur so liegen die DLLs der Module (z. B. `Microsoft.PowerShell.Commands.Diagnostics.dll`) neben der Exe.
  Ohne Runtime-Kennung liegen sie unter `runtimes\win\…`, und `Microsoft.PowerShell.Diagnostics` lädt nicht.
- Stolperfalle beim Testen: Ohne `ExecutionPolicy = Bypass` (wie im `PowerShellRunner`) lehnt die Ausführungsrichtlinie
  die `.ps1xml`-Dateien der Module ab („AuthorizationManager check failed“).
- `PowerShellModulesTests` prüft Dateien, Befehle und dass **jeder** Befehl in `HyperVScripts` (außer Hyper-V-Cmdlets
  und eigenen Funktionen) im eingebetteten PowerShell auffindbar ist – ohne Hyper-V, läuft also auch in der CI.
- Echt geprüft: TEST-VM Generation 1 ohne Platte mit einer 52-kB-Test-ISO (erzeugt mit `IMAPI2FS.MsftFileSystemImage`)
  über den Dialog „Neue VM“ per UI Automation; ISO in IDE 1:0, Start von CD. Danach entfernt.

**Warnung NU1902:** Das PowerShell SDK zieht `System.Net.Http.WinHttpHandler` 10.0.15 mit bekannter Sicherheitslücke nach;
10.0.16 steht deshalb direkt im HyperV-Projekt. Wird das PowerShell SDK angehoben, prüfen, ob der Eintrag noch nötig ist.
Die CI baut mit `-warnaserror` – eine neue Meldung von NuGet Audit lässt den Build also fehlschlagen (gewollt).

**Workflows und Skripte:**
- `.github/workflows/ci.yml`: Push/PR auf `main`, `windows-latest`, SDK aus `global.json`, `dotnet build -c Release
  -warnaserror`, Tests mit trx-Artefakt. Kein Test braucht Hyper-V, Sandbox, qemu-img, Disk2vhd oder Adminrechte (alles
  hinter Interfaces mit Attrappen). Sollte ein Test auf dem Server doch nicht laufen können, wird er gekennzeichnet und
  dort übersprungen, nicht gelöscht.
- `.github/workflows/release.yml`: bei Tag `v*`. Prüft Tag = `v<Version>` aus `Directory.Build.props`, Tag auf `main`,
  CHANGELOG-Abschnitt vorhanden; baut, testet, ruft `scripts\Publish-Release.ps1` und legt mit `gh release create
  --verify-tag` das Release an (nie über ein vorhandenes). Nur der Job „GitHub-Release anlegen“ hat `contents: write`.
- **Einstellung `RELEASE_DRAFT`** oben im Release-Workflow: `'true'` = Entwurf, der Benutzer veröffentlicht auf der
  Release-Seite selbst; `'false'` = sofort veröffentlicht. Für v0.1.0 bewusst `'true'` (Wunsch des Benutzers: erstes
  Release vorher ansehen). Für spätere Releases darf es auf `'false'` stehen.
- `scripts\Publish-Release.ps1` (5.1 und 7): Publish, Prüfungen (Exe, `hostfxr.dll`, jede Übersetzung, Module, keine
  Pseudosprache, keine `.pdb`), ZIP mit Basisordner `Isolarium-<Version>-win-x64\`, Prüfsumme. Lokal und im Workflow
  dasselbe Skript. `scripts\Get-ChangelogSection.ps1` liefert den Text des Releases.

**Screenshots** (`docs\images`): App mit `--screenshot`, nur TEST-Einträge (TEST-VM ohne Platte, TEST-Sandbox-Profil,
Abbild-Eintrag auf eine 1-GB-TEST-VHDX in `%TEMP%`), Bilder per `PrintWindow` (Menüs per Bildschirmkopie, weil Popups
eigene Fenster sind). Stolperfalle: Bei Rechts-nach-links-Fenstern liefert `PrintWindow` das Bild **seitenverkehrt** –
für Arabisch danach waagrecht spiegeln. Vorher jedes Bild auf Namen und Pfade prüfen, danach alle TEST-Einträge und
`%LOCALAPPDATA%\Isolarium` entfernen.

**Prüfung des Pakets (0.1.0):** lokal aus `%TEMP%` entpackt gestartet (Übersicht, Sprachwechsel) und in einer frischen
Windows Sandbox (ohne .NET, ohne Hyper-V; ZIP schreibgeschützt eingebunden, Prüfskript per `wsb exec -r ExistingLogin`
mit UI Automation): App startet, Sprachwechsel auf Englisch wirkt sofort. Befund dabei: Ohne Hyper-V meldete die
Übersicht nur „Die eingebettete PowerShell konnte nicht gestartet werden“. Ursache: `ImportPSModule("Hyper-V")` ist
allein kein Abbruchgrund, aber zusammen mit `ErrorActionPreference = Stop` in der `InitialSessionState` wirft schon
`RunspacePool.Open()` (nicht `RunspaceOpenModuleLoadException`, sondern ein Fehler mit Kennung `Modules_ModuleNotFound`).
`PowerShellRunner.StartFailure` erkennt das sprachunabhängig an der Kennung und meldet die vorhandene Meldung
`Error_ModuleMissing` („Das Hyper-V-PowerShell-Modul ist nicht verfügbar …“). Test: `PowerShellStartFailureTests`
(öffnet einen Pool mit einem nicht vorhandenen Modul, läuft ohne Hyper-V). Stolperfallen der Sandbox-Prüfung:
`CopyFromScreen`/`PrintWindow` gehen über `wsb exec` nicht (ungültiges Handle bzw. leeres Bild) – geprüft wird über
die UIA-Texte; die Meldung steht in einer schreibgeschützten TextBox (Wert über `ValuePattern`, nicht `Name`); das
Sprachmenü ist ein eigenes Popup-Fenster; die gewählte Sprache bleibt in `%LOCALAPPDATA%\Isolarium` der Sandbox gespeichert.
Bereits angezeigte Fehlermeldungen bleiben nach dem Sprachwechsel in der alten Sprache (wie bisher gewollt).

## Installationsprogramm (Setup, Dezember 2026)

**Entscheidung:** Zusätzlich zur ZIP gibt es `Isolarium-<Version>-Setup.exe` (dieselbe Datei auch als
`Isolarium-Setup.exe` für einen festen Link auf „latest“), nach dem Vorbild von StudyScope, aber mit **WPF** statt
Photino (gleiches Fluent-Design wie die App, keine zweite Oberflächentechnik). Zwei Projekte:
- `src\Isolarium.Setup.Core`: Logik ohne WPF – `InstallService` (Installation, Update, Deinstallation, Rückbau),
  `UserDataCleaner`, `SystemChecker`, `HyperVAdminGroup`, `SetupLanguage`, ViewModels, Texte `SetupStrings.*.resx`
  (25 Sprachen). Alles hinter Interfaces (`IPathProvider`, `IPayloadProvider`, `IShortcutService`, `IUninstallEntry`,
  `IProcessService`, `IDeferredDeleter`, `IElevationService`, `ISystemProbe` …); Tests unter `tests\…\Setup` mit Attrappen.
- `src\Isolarium.Setup`: WPF-Fenster (Assistent, Deinstallation, Lizenz), Start mit `--uninstall` bzw.
  `--hyperv-gruppe <SID>`.

**Installation nur für den eigenen Benutzer** (Wunsch des Benutzers): Ziel `%LOCALAPPDATA%\Programs\Isolarium`,
Eintrag unter `HKCU\Software\Microsoft\Windows\CurrentVersion\Uninstall\Isolarium`, Verknüpfungen im eigenen Startmenü
und auf dem eigenen Desktop, Liste der installierten Dateien in `install.json`. Manifest `asInvoker` – keine UAC-Abfrage
für die Installation (ohne Manifest hielte Windows ein Programm namens „Setup“ für ein altes Installationsprogramm und
verlangte Adminrechte).

**Ablauf des Assistenten:** Willkommen (Sprache, vorbelegt nach Windows; Hinweis bei Update/Downgrade) → Systemprüfung
→ Ordner → Optionen mit Zusammenfassung → Fortschritt → Fertig („Isolarium jetzt starten“).
- **Systemprüfung** wie `scripts\Test-HyperV.ps1`, nur lesend: Edition (Home/Server/Pro …), Hyper-V (Dienst `vmms`),
  Windows Sandbox (`WindowsSandbox.exe`) mit `wsb.exe` (Store-Alias, System32, PATH), Gruppe „Hyper-V-Administratoren“
  (SID `S-1-5-32-578`, Token und Kontomitgliedschaft getrennt → Hinweis „nach Ab- und Anmelden wirksam“). Die
  Installation ist **immer** möglich; fehlende Teile sind Hinweise, keine Sperre.
- **Aufnahme in die Gruppe** nur auf ausdrücklichen Wunsch (Häkchen, Standard aus) und erst **nach** erfolgreicher
  Installation: `Isolarium.Setup.exe --hyperv-gruppe <SID>` per `runas` (eine UAC-Abfrage), `NetLocalGroupAddMembers`
  per P/Invoke (Gruppenname sprachunabhängig über die SID). Der Helfer nimmt nur genau den Schalter und eine SID eines
  Benutzerkontos (`S-1-5-21-…`, zusätzlich `IsAccountSid`) an; Exitcodes 0 = aufgenommen, 1 = Fehler, 2 = ungültige
  Argumente, 3 = Gruppe fehlt; Fehler 1378 gilt als „schon Mitglied“. Abbruch der UAC-Abfrage = kein Fehler.
- **Sprache:** 25 Sprachen wie die App (`SetupLanguage.Cultures`, Test gegen `SatelliteResourceLanguages`). Vorhanden ist
  eine Sprache, wenn sich die Satellitenassembly laden lässt (auch im Einzeldatei-Bündel). Die gewählte Sprache wird
  **nur bei einer Neuinstallation** und nur, wenn sie von der vorbelegten abweicht und es noch keine `einstellungen.json`
  gibt, an die App weitergegeben. Die Deinstallation spricht die Sprache aus `einstellungen.json`.
- Sprachwechsel im Assistenten baut das Fenster mit demselben ViewModel neu auf (wie die App); Arabisch von rechts nach
  links, Pfade und Fortschrittszeile immer links nach rechts.

**Update** über die alte Version: Der Assistent erkennt die Installation (Eintrag unter „Apps“, sonst `install.json` im
Standardordner) und installiert in **denselben** Ordner (Ordnerwahl gesperrt). Dateien der alten Version, die im neuen
Paket fehlen, werden entfernt (laut `install.json`), Daten unter `%LOCALAPPDATA%\Isolarium` nie angefasst. Läuft
Isolarium (Prozess aus dem Installationsordner), bittet der Assistent, es zu schließen. Downgrade nur mit Hinweis.
Schlägt eine Neuinstallation fehl, wird zurückgebaut; ein fehlgeschlagenes Update meldet „Setup erneut ausführen“.

**Deinstallation** (`Isolarium.Setup.exe --uninstall` im Installationsordner, Aufruf über „Apps“): entfernt Programm-
dateien laut `install.json`, Verknüpfungen und Eintrag. Die Daten unter `%LOCALAPPDATA%\Isolarium` bleiben, außer bei
Häkchen **und** zweiter Sicherheitsabfrage. Auch dann löscht `UserDataCleaner` nur bekannte Dateien und Ordner der App
(Einstellungen, Sandbox-Profile, Abbild-Liste, Protokolle, Laufordner) und **nie** `.vhd(x)`, `.avhd(x)`, `.vmcx`,
`.vmrs`, `.vmgs`, `.vsv`, `.bin`, `.iso` – solche Dateien werden am Ende aufgelistet. Verknüpfungen/Junctions werden
nicht verfolgt. Hyper-V wird nie angesprochen; die Gruppenmitgliedschaft bleibt. Die eigene, gesperrte Exe und die
übrigen gesperrten Dateien löscht nach dem Ende ein verstecktes Skript in `%TEMP%` (Windows PowerShell 5.1 aus
System32, wartet per `Wait-Process` auf die PID, löscht nur die genannten Dateien und leere Ordner, dann sich selbst).

**Paket und Größe:** Das Deinstallationsprogramm liegt **im Paket** und nutzt die Laufzeit der App:
`Publish-Release.ps1` veröffentlicht das Setup zusätzlich als Ordner (self-contained) und kopiert es in den App-Ordner;
Dateien, die beide mitbringen (Laufzeit, `Isolarium.Core.dll`, Pakete), müssen **byte-gleich** sein, sonst bricht das
Skript ab. Daraus wird `payload.zip` (ohne Wurzelordner) und per `-p:PayloadZip=` als Ressource in die Einzeldatei
(`PublishSingleFile`, `IncludeNativeLibrariesForSelfExtract`, `EnableCompressionInSingleFile`, self-contained)
eingebettet. Probelauf 0.1.0: ZIP 76,5 MB, Setup **137,6 MB** (Probe 0.2.x: 137,9 MB; installiert 861 Dateien, 186 MB) (eigene WPF-Laufzeit rund 61 MB + Paket rund 77 MB;
die Laufzeit steckt also zweimal drin – ein kleinerer Weg wäre ein Setup, das die Laufzeit aus dem Paket benutzt, was
eine native Startdatei bräuchte; für ein internes Werkzeug nicht lohnend). LICENSE, NOTICE und THIRD-PARTY-NOTICES.md
liegen jetzt in ZIP und Paket (Apache 2.0, Abschnitt 4 – fehlte bis 0.1.0).
- Testmodus nur im Debug-Build: `ISOLARIUM_SETUP_SANDBOX=<ordner>` lenkt Installationsort, Datenordner, Verknüpfungen
  und den Eintrag (`HKCU\Software\Isolarium.Sandbox\Uninstall\Isolarium`) um und schaltet die Gruppenaufnahme ab;
  `ISOLARIUM_SETUP_PAYLOAD=<zip>` liefert das Paket als Datei. Im Release-Build gibt es beides nicht.
- `-ProbeVersion x.y.z` im Publish-Skript nur für Probe-Builds (Update-Test), nie für Releases.

**Stolperfallen:**
- PowerShell-Variablen unterscheiden keine Groß-/Kleinschreibung: Ein Parameter `$Version` neben `$version` aus
  `Directory.Build.props` ist **dieselbe** Variable (deshalb `-ProbeVersion`).
- `%TEMP%` kommt hier als 8.3-Kurzpfad (`ABCDEF~1.XYZ`), `Get-ChildItem` liefert aber lange Namen – relative Pfade per
  `Substring` waren dadurch falsch. Lösung: `[IO.Directory]::EnumerateFiles`, das die Schreibweise des Startordners behält.
- `UiLanguage.ApplyDefaults` reicht im WPF-`OnStartup` nicht (der Ausführungskontext trägt schon eine feste Kultur) –
  das Setup setzt die Sprache wie die App mit `UiLanguage.Apply`.
- Bildschirmfotos für Prüfungen nur per `PrintWindow` vom eigenen Fenster: `CopyFromScreen` nahm fremde Fenster auf,
  die gerade darüber lagen.

**Sicherheitsrisiko (bewusst in Kauf genommen):** Der Programmordner unter `%LOCALAPPDATA%` ist für jeden Prozess des
Benutzers **ohne** Adminrechte beschreibbar, die App startete aber Teile von sich **mit** Adminrechten: den
Systemabbild-Helfer (`Isolarium.exe --systemabbild-helfer`, `UacElevatedLauncher`) und „Als Administrator neu starten“
(`WindowsPrivilegeService.TryRestartElevated`). Stand Dezember 2026 siehe „Umgesetzt“ unten. Schadsoftware unter demselben Konto könnte Dateien im Programmordner
austauschen und so beim nächsten bestätigten UAC-Dialog erhöht laufen. Dasselbe gilt schon für die ZIP in einem
Benutzerordner. Festgehalten auch in `SECURITY.md`. **Möglicher späterer Punkt:** Option „Für alle Benutzer
installieren“ nach `C:\Program Files\Isolarium` (Setup dann mit UAC, Eintrag unter HKLM, Verknüpfungen für alle;
nur Administratoren können den Ordner ändern). **Umgesetzt in 0.3.0**, siehe „Installation für alle Benutzer“ am Ende.

**Geprüft, nicht umgesetzt – lässt sich das Risiko schon jetzt verkleinern?**
- *Der erhöhte Prozess prüft seine eigene Prüfsumme oder Signatur:* **wirkt nicht.** Wer den Ordner ändern kann,
  tauscht die prüfende Exe (oder `Isolarium.dll`, `coreclr.dll`, `hostfxr.dll` – self-contained lädt die Laufzeit aus
  dem Programmordner, bevor eigener Code läuft) gleich mit aus. Eine Selbstprüfung prüft nur, was der Angreifer
  ohnehin ersetzt hat.
- *Die nicht erhöhte App prüft vor dem Start das Ziel:* hilft wenig. Sie müsste **alle** geladenen Dateien prüfen (nicht
  nur die Exe), die Referenz-Prüfsummen lägen im selben beschreibbaren Ordner, und zwischen Prüfung und Start bleibt
  ein Zeitfenster. Ohne Code-Signatur gibt es keine Referenz außerhalb des Ordners.
- *Code-Signatur (Authenticode) für Isolarium.exe und das Setup:* sinnvoll, wenn es einmal ein Zertifikat gibt – der
  UAC-Dialog zeigt dann „Verifizierter Herausgeber“, eine ausgetauschte Datei fiele als „Unbekannter Herausgeber“ auf.
  Kostet ein Zertifikat; schützt nur, wenn der Benutzer darauf achtet.
- *Systemabbild-Helfer ohne eigenen Code erhöht starten* (**umgesetzt Dezember 2026**, siehe unten): Statt `Isolarium.exe`
  wird die Windows PowerShell aus `System32` erhöht gestartet (nur Administratoren können sie ändern); sie prüft die
  Signatur von Disk2vhd (`Get-AuthenticodeSignature`, Microsoft-Zertifikat), startet es, schreibt `status.json` und
  beachtet die Abbruch-Datei – dieselbe Aufgabe wie `Disk2VhdHelper`, aber als festes Skript, das die App beim Start
  übergibt (`-EncodedCommand`). Erhöht läuft dann nichts mehr aus dem beschreibbaren Ordner. Nachteil: Logik doppelt
  (C# und PowerShell) und schwerer zu testen.
- *„Als Administrator neu starten“:* (**kleiner Schritt umgesetzt**, siehe unten) startet die ganze App erhöht – hier hilft nur der Ordner unter `C:\Program Files`.
  Kleiner Schritt jetzt möglich: Die App erkennt, dass ihr Ordner für Nicht-Administratoren beschreibbar ist (ACL
  prüfen), und empfiehlt im Rechte-Fenster zuerst die Gruppe „Hyper-V-Administratoren“ (braucht danach nie wieder
  Adminrechte) statt des Neustarts.

**Echttest in der Windows Sandbox (Dezember 2026):** frische Sandbox (Windows Enterprise, Deutsch, ohne .NET, ohne
Hyper-V, ohne Netzwerk), Probe-Setups 0.2.0 und 0.2.1 (`-ProbeVersion`) schreibgeschützt eingebunden, Ablauf als
`LogonCommand` (läuft in der Sitzung des Benutzers – dort gehen `PrintWindow` und UI Automation, über `wsb exec`
nicht), Ergebnisse in einen beschreibbaren Ausgabeordner. Geprüft und bestanden:
1. Neuinstallation 0.2.0 auf Deutsch: Dateien, `install.json`, LICENSE, Eintrag unter „Apps“ (mit Größe),
   Verknüpfungen in Startmenü und Desktop; keine `einstellungen.json` (Sprache = Vorgabe).
2. Update auf 0.2.1 auf Englisch: Hinweis „bereits installiert“, Einstellungen und Sandbox-Profil bleiben,
   „Isolarium jetzt starten“ startet die App aus dem Installationsordner.
3. Deinstallation ohne Daten: Programmordner, Eintrag und Verknüpfungen weg (auch die gesperrte Exe über das
   Lösch-Skript), Daten bleiben.
4. Neuinstallation auf Arabisch (rechts nach links): vorhandene Spracheinstellung der App bleibt unverändert.
5. Deinstallation mit Datenlöschung und Sicherheitsabfrage: Einstellungen und Profil gelöscht, eine TEST-`.vhdx` im
   Datenordner bleibt und wird angezeigt; kein Lösch-Skript bleibt in `%TEMP%` zurück.
Systemprüfung in der Sandbox: Edition ✓, Hyper-V und Sandbox als Hinweis „nicht aktiviert“, Gruppe vorhanden, Konto
kein Mitglied → Häkchen angeboten (nicht gesetzt). Damals offen/klein: Sind alle vier Punkte Warnungen, musste man
auf der Prüfseite scrollen, um den Hinweis zur Gruppe ganz zu sehen (behoben, siehe unten). Die Aufnahme in die Gruppe
selbst (UAC) ist nur in den Unit-Tests mit Attrappen geprüft, nicht echt.

### Nacharbeiten nach dem Echttest (Dezember 2026)

**Prüfseite ohne Scrollen:** Fenster 800 × 740 (vorher kleiner), Abstände der Prüfpunkte 9 statt 12. Geprüft mit vier
Hinweisen (Testmodus `ISOLARIUM_SETUP_WARNINGS=1`, nur in DEBUG-Builds) per UI Automation auf Deutsch, Englisch,
Arabisch, Griechisch (längste Texte), Polnisch, Finnisch und Französisch: kein Bildlauf, das Kästchen
„Mein Konto in die Gruppe aufnehmen“ ganz sichtbar.

**Pfade in arabischen Texten:** Steht ein Pfad am Satzende, sprang der Punkt in WPF vor den Pfad (die Richtung eines
Satzzeichens zwischen LTR-Pfad und RTL-Text bestimmt der Absatz, und Marken allein reichen in WPF nicht – siehe Welle 3).
Lösung in zwei Teilen:
- In allen arabischen Setup-Texten stehen `{folder}`, `{path}`, `{file}` und `{example}` in «…»; das schließende »
  ist ein starkes Satzzeichen, der Punkt folgt ihm. Zwei Texte wurden so umgestellt, dass der Pfad nicht mehr am Ende
  steht. Ein Test (`SetupRightToLeftTextTests`) prüft für alle Pfad-Platzhalter die « » und dass kein Satzzeichen
  direkt auf einen Pfad folgt.
- `DisplayPath.Format` setzt vor jeden `\` ein WORD JOINER (kein Umbruch vor dem Trenner) und dahinter LRM + ZWSP
  (Umbruch erlaubt, Abschnitte bleiben in Leserichtung links nach rechts). `RemoveMarks` entfernt die Zeichen wieder,
  z. B. vor dem Kopieren. Verwendet an allen Pfad-Platzhaltern des Setups.

**Umgesetzt: erhöht läuft nichts mehr aus dem beschreibbaren Ordner (Systemabbild).** Der Vorschlag „Systemabbild-
Helfer ohne eigenen Code“ ist umgesetzt, Einzelheiten im Abschnitt „Systemabbild mit Disk2vhd“. Ehrliche Grenze: Wer die
Dateien von Isolarium ändern kann, kann auch die Isolarium.exe ändern, die das Skript zusammensetzt und übergibt – die
geänderte App könnte ein anderes Skript erhöht starten. Der UAC-Dialog zeigt dabei immer „Windows PowerShell“ von
Microsoft. Gewonnen ist: Kein Austausch von Dateien **nach** dem Start der App und keine nachgeladene DLL aus dem
Programmordner läuft mehr erhöht; das Skript liegt nie als Datei vor. Vollständigen Schutz bietet erst eine Installation
unter `C:\Program Files`. So auch in `SECURITY.md`.

**Umgesetzt: Rechte-Fenster empfiehlt zuerst die Gruppe.** `IPrivilegeService.IsProgramFolderWritableByUser` liest die
Zugriffsregeln des Programmordners (`ProgramFolderAccess.IsWritableBy`): Jede erlaubende Regel mit Schreib-, Lösch- oder
Rechteänderungsrechten (auch `GENERIC_WRITE`/`GENERIC_ALL` in vererbten Regeln) für das Konto oder eine seiner Gruppen
zählt; Administratoren, SYSTEM, TrustedInstaller und Ersteller-Besitzer zählen nicht (wirken ohne Erhöhung nicht bzw.
sind nicht der Benutzer). Sind die Regeln nicht lesbar, gilt der Ordner als beschreibbar (lieber zur Gruppe raten).
Ist er beschreibbar, zeigt das Rechte-Fenster einen Hinweis mit Begründung und dem Weg über das Setup; „Als
Administrator neu starten“ bleibt möglich, ist aber nicht mehr hervorgehoben und nicht mehr der Standardknopf.
Stolperfalle: `new FileSystemAccessRule(…)` lehnt generische Rechte ab (`ArgumentOutOfRangeException`), vom Datenträger
gelesene Regeln enthalten sie aber – Tests bauen solche Regeln deshalb über SDDL (`SetSecurityDescriptorSddlForm`).

**Übernahme fremder VMs – nicht löschbare Zieldateien:** Beim Abbruch oder Fehler löscht die Übernahme die schon
erzeugten Zieldateien. Scheiterte das Löschen (Datei gesperrt), hieß es trotzdem „gelöscht“. Jetzt liefert
`DeleteAllAsync` die übrig gebliebenen Dateien mit Grund (`LeftoverFile`, auch über `Exception.Data` bei Fehlern), und
die Meldung nennt sie.

**Lösch-Skript der Deinstallation:** Bleiben Dateien übrig, schreibt das Skript sie nach
`%TEMP%\Isolarium-Deinstallation.log` und zeigt eine Meldung (bei Arabisch von rechts nach links). Es bleibt eine
**Datei** in `%TEMP%` (nicht `-EncodedCommand`): Bei rund 860 Pfaden passt es nicht in eine Befehlszeile, und es läuft
ohne Adminrechte – ein Austausch brächte keine Rechteerhöhung.

**Andere Wiederholungsschleifen geprüft** (kein stilles Verschlucken): `SupportWindow.TryCopy` (meldet Misserfolg),
`PowerShellHyperVService.TryGetEventsAsync` (Ereignisse sind nur Zusatzinformation), `Remove-VM` in `HyperVScripts`
(meldet `Failed`).

**Stolperfallen der Windows PowerShell 5.1 (erhöhtes Skript):**
- `$null` an einen .NET-Parameter vom Typ `string` kommt als `""` an – `[IO.File]::Replace($tmp, $file, $null)` schlug
  deshalb immer fehl, und die Statusdatei blieb auf „Checking“. Richtig: `[NullString]::Value`.
- Ein nativer Befehl mit `2>&1` unter `$ErrorActionPreference = 'Stop'` bricht ab, sobald er etwas auf stderr schreibt
  (`taskkill` für einen schon beendeten Prozess). `taskkill` deshalb über `ProcessStartInfo` und nur, wenn der Prozess
  noch läuft.
- Typografische Apostrophe `‘ ’ ‚ ‛` beenden in PowerShell ebenfalls eine Zeichenkette in einfachen Anführungszeichen –
  beim Einsetzen von Pfaden mit verdoppeln (`ElevatedHelperScript.Quote`, ebenso `DeferredDeleter.Quote`).
- Die Befehlszeile ist auf 32 767 Zeichen begrenzt; `-EncodedCommand` (UTF-16 → Base64) braucht etwa das 2,7-Fache des
  Skripts.
- Windows PowerShell liest Dateien ohne BOM als ANSI: Wer `.xaml`/`.cs` damit bearbeitet, verstümmelt Umlaute.
  `.resx`-Dateien mit BOM behalten ihn nur, wenn man ihn beim Schreiben ausdrücklich angibt.

## Release 0.2.0 (Dezember 2026)

**Prüfung des Pakets in der Windows Sandbox** (frisch, Windows Enterprise, Deutsch, ohne .NET, ohne Hyper-V, ohne
Netzwerk; Ablauf als `LogonCommand`, Bedienung per UI Automation):
- Frische Installation 0.2.0 auf Deutsch → App startet aus dem Installationsordner (`0.2.0+<Commit>`, 861 Dateien,
  186 MB), Eintrag, Verknüpfungen, LICENSE/NOTICE/THIRD-PARTY-NOTICES.md vorhanden → Deinstallation mit Daten
  entfernt alles, kein Lösch-Skript und kein Lösch-Protokoll bleibt.
- Wechsel von der echten 0.1.0-ZIP (vom GitHub-Release, Prüfsumme geprüft): 0.1.0 läuft mit Einstellung Englisch und
  einem Sandbox-Profil. Liegt die entpackte ZIP im Standardordner, lehnt das Setup ihn ab („nicht leer, keine
  Installation“, Weiter gesperrt) – ein Update im eigentlichen Sinn gibt es von der ZIP nicht. Setup 0.2.0 (Französisch)
  installiert daneben; die App startet auf Englisch mit dem Profil aus 0.1.0, die Einstellung wird nicht überschrieben,
  der ZIP-Ordner bleibt unberührt; Deinstallation ohne Daten lässt Daten und ZIP stehen.
- Ohne Administratorrechte (`runas /trustlevel:0x20000`) erscheint das Rechte-Fenster mit der Empfehlung der Gruppe
  (Ordner beschreibbar), „Als Administrator neu starten“ nicht hervorgehoben.

**Stolperfallen der Prüfung:**
- Das Konto der Windows Sandbox läuft **erhöht** – das Rechte-Fenster erscheint dort nie. Mit
  `runas /trustlevel:0x20000 "<exe>"` startet die App mit eingeschränktem Token wie bei einem Standardbenutzer.
- `ISOLARIUM_UI_CULTURE` (Sprache für Prüfungen) gilt für den ganzen Prozess und wird an Kindprozesse vererbt – auch an
  die App, die das Setup über „Isolarium jetzt starten“ öffnet, und dort hat sie Vorrang vor `einstellungen.json`.
  Für Prüfungen der Spracheinstellung die Variable vor dem Start der App entfernen.

**Release-Workflow scheiterte beim ersten Tag v0.2.0:** Der Schritt „Release-Text aus dem CHANGELOG“ brach mit
`ParserError` ab – `"SHA-256 $setup: …"` liest PowerShell als Variable mit Bereichsangabe (wie `$env:`), ein Doppelpunkt
direkt nach einer Variablen in einer Zeichenkette braucht `${setup}:`. Die Zeilen kamen mit dem Setup dazu und liefen
vor dem Tag nie. Build, Tests und Paket waren grün; der Entwurf entstand nicht. Den Schritt vor einem Release lokal
ausführen (Text zwischen `run: |` und dem nächsten Schritt herauslösen, Version einsetzen, mit den `.sha256` des lokalen
Pakets laufen lassen) – ein Workflow ohne `workflow_dispatch` lässt sich nur über einen neuen Tag erneut starten.

**Trockenlauf der Release-Schritte in der CI (nach 0.2.0):** Damit Fehler in den Release-Schritten nicht erst beim Tag
auffallen, hat `ci.yml` neben „Build und Tests“ den Job „Release-Trockenlauf“: Er baut bei jedem Push mit
`scripts\Publish-Release.ps1` dasselbe Paket wie das Release (ZIP und Setup samt aller Paketprüfungen) und schreibt mit
`scripts\New-ReleaseNotes.ps1 -VerifyFiles` den Release-Text (Version aus `Directory.Build.props`, ihr CHANGELOG-Abschnitt
muss existieren). Hochgeladen wird nur `release-notes.md` zum Ansehen (7 Tage); veröffentlicht wird nichts, der Job hat
nur Leserechte. Der Release-Text steht nicht mehr im Workflow selbst, sondern in `New-ReleaseNotes.ps1`, das beide
Workflows nutzen; es prüft zusätzlich, dass alle Dateien vorhanden sind, ihre Prüfsummen stimmen und
`Isolarium-Setup.exe` dieselbe Datei wie das Setup mit Versionsnummer ist. Gegenprobe: Für die Dateien des Entwurfs
v0.2.0 erzeugt das Skript zeichengleich den Text des Entwurfs. `ReleaseDryRunTests` führt das Skript mit kleinen
Testdateien unter Windows PowerShell 5.1 aus (auch Fehlerfälle) und prüft, dass beide Workflows die Skripte nutzen.
Stolperfalle: Tests, die das eingebettete PowerShell 7 öffnen, ändern `PSModulePath` des Testprozesses; ein daraus
gestartetes Windows PowerShell lädt dann Module von PowerShell 7 und kennt z. B. `Get-FileHash` nicht – beim Start
`PSModulePath` aus der Umgebung des Kindprozesses entfernen (einzeln lief der Test, im Gesamtlauf nicht).

## App-Symbol (Dezember 2026)

- **Quelle:** von Gemini erzeugtes Bild, abgelegt unverändert als `assets\icon\original\isolarium-gemini-2048.jpeg`.
  Es war entgegen dem Dateinamen ein **JPEG mit 2048 × 2048** (nicht 1024, kein PNG, kein Alphakanal). Ein
  Gemini-Wasserzeichen gab es nicht: Außer dem Symbol selbst (und dem Schild darin) enthält das Bild keinen
  nicht-weißen Bereich, alle vier Ecken sind reines Weiß. Ein zweites Gemini-Bild („Micro-Icon Variante“, ein
  Schaubild mit Text) ist nicht als Symbol brauchbar und liegt nicht im Repository.
- **Erzeugung:** `scripts\IconTool` (eigenes kleines Projekt, nicht in der Solution, nur WPF-Bordmittel) –
  `dotnet run --project scripts\IconTool -- build <Original> <Ausgabeordner>` erzeugt alle Dateien zeichengleich neu
  (dazu `vorschau-klein.png` zum Beurteilen der kleinen Größen; die gehört nicht nach `assets`). Danach die Dateien
  nach `assets\icon` kopieren. `analyze <Bild>` listet die nicht-weißen Bereiche und prüft die Ecken (Wasserzeichen).
- **Freistellen:** Weiß, das von außen zusammenhängt, wird durchsichtig (Schild und Innenflächen bleiben, weil sie von
  der Kontur umschlossen sind). Im Übergang zur Kontur wird der Weißanteil herausgerechnet (Deckkraft aus dem Abstand
  zur Konturfarbe #0167BF) – glatte Kante ohne weißen Saum auf dunklem Grund. Danach quadratisch zugeschnitten
  (Symbol füllt 94 %).
- **Verkleinern:** Lanczos-3 auf vormultiplizierten Farben; 16, 20 und 24 px mit Unscharfmaskierung (Stärke 0,7 / 0,6 /
  0,5) nachgeschärft – Farben ohne Alpha geschärft, damit außen keine Farbsäume entstehen. Randpixel unter 50 %
  Deckkraft bekommen die Farbe ihrer Nachbarn („ausbluten“), sonst wären sie fast schwarz.
- **ICO:** 16, 20, 24, 32, 40, 48, 64, 96, 128 als 32-Bit-BMP (mit AND-Maske, gesetzt unter 50 % Deckkraft), 256 als
  PNG. `AppIconTests` prüft Größen, Bittiefe, die PNG-Maße und die Einbindung.
- **Einbindung:** nur `ApplicationIcon` in `Isolarium.App.csproj` und `Isolarium.Setup.csproj`. Daraus kommt alles
  andere: WPF-Fenster ohne eigenes `Icon` nehmen das Symbol der Exe (Titelleiste, Alt+Tab, Taskleiste – geprüft mit
  `WM_GETICON`), die Verknüpfungen verweisen schon auf `Isolarium.exe,0`, `DisplayIcon` unter „Apps“ auf
  `Isolarium.exe`, und das Deinstallationsprogramm ist dieselbe `Isolarium.Setup.exe`. Ein `Icon=` in jedem Fenster
  wäre also überflüssig.
- **Social-Preview** (`social-preview-1280x640.png`) muss auf GitHub von Hand hochgeladen werden: Settings › General ›
  Social preview.

**Stolperfallen:**
- In der `.gitignore` (Vorlage von GitHub) stand `Icon` für die macOS-Datei `Icon\r`; das `\r` war verloren gegangen.
  Wegen `core.ignorecase` ignorierte Git damit auch die Ordner `ICON\` und `assets\icon\`. Jetzt `Icon?`.
- Zum Prüfen gezeichnete Symbole: `DrawIconEx` in den Gerätekontext einer GDI+-Bitmap mischt den Alphakanal nicht und
  zeigt einen dunklen, gepunkteten Saum, den das Symbol gar nicht hat. Mit `Icon.FromHandle(h).ToBitmap()` zeichnen.
- Eine Bildschirmaufnahme der echten Taskleiste (`CopyFromScreen`) kam aus der Sitzung des Agenten nur schwarz;
  geprüft wurde deshalb mit den Symbolen aus der fertigen Exe auf nachgebildeter Titel- und Taskleiste.

## Zahl und Einheit mit geschütztem Leerzeichen (Dezember 2026)

`DisplayFormat.Bytes` setzt zwischen Zahl und Einheit `DisplayFormat.UnitSpace` (U+00A0): In den Details der VM stand
„(Start 4,0“ am Zeilenende und „GB)“ darunter. Für die Schreibrichtung (Arabisch) ist U+00A0 wie ein Leerzeichen neutral,
an der Anordnung ändert sich nichts. Ein Test prüft alle Sprachen der App. Nicht erfasst sind feste Texte in den `.resx`
mit eigener Einheit (z. B. „{mb} MB“ beim Arbeitsspeicher der Sandbox) – dort bei Bedarf ebenfalls U+00A0 verwenden.

## Benutzerhandbuch (Dezember 2026)

- **Quellen** in `docs\handbuch\<Sprache>\*.md` (ein Kapitel je Datei, in Dateinamen-Reihenfolge, in allen Sprachen
  dieselben Dateinamen), Bilder in `docs\handbuch\images\<Sprache>\` bzw. `images\alle\` (arabische Übersicht),
  Word-Vorlage aus `docs\handbuch\vorlage\styles.xml` und `footer.xml`. Ablauf in `docs\handbuch\README.md`.
- **Sprachen (seit 0.2.2):** Deutsch ist die Ausgangsfassung, Englisch von Hand übersetzt (Qualität wie die englische
  Oberfläche). Alles Sprachabhängige der Vorlage (Titel, „Inhalt“, „Seite“, „Abbildung“, Datumsformat, Sprachkennung
  für Silbentrennung und Rechtschreibprüfung, Schreibrichtung) steht in `<Sprache>\sprache.json`; `styles.xml` und
  `footer.xml` haben dafür Platzhalter (`{{SPRACHE}}`, `{{SEITE}}`). Geplant für weitere Sprachen: eigene Bilder nur
  für de/en/ar/zh/ja, die übrigen Sprachen nehmen die englischen Bilder; maschinell übersetzte Fassungen bekommen
  `machineTranslated: true` und einen Hinweis.
- **Dateinamen:** `Isolarium-Manual-<Sprache>.pdf` ohne Version (feste Links
  `releases/latest/download/Isolarium-Manual-en.pdf` in README und Release-Text), dazu ein
  `Isolarium-Manual-<Version>-docx-odt.zip` mit allen bearbeitbaren Dateien – 25 Sprachen × 3 Formate wären zu viele
  Anhänge. Bis 0.2.1 hieß es `Isolarium-Handbuch-<Version>-de.*`.
- **Bildunterschriften** sind nummeriert („Abbildung 3:“ / „Figure 3:“): `vorlage\abbildungen.lua` setzt vor jede
  Bildunterschrift das Wort aus `sprache.json` und ein Word-Feld `SEQ Figure`, das LibreOffice beim Export füllt.
- **Prüfungen:** `New-Handbuch.ps1` und `HandbookTests` prüfen je Sprache dieselben Kapitel und Bildnamen wie Deutsch,
  vorhandene Bilder und Ziele aller Kapitelverweise (Kennungen wie pandocs `auto_identifiers`, je Sprache aus der
  übersetzten Überschrift). `Sprache_NenntMenueKnopfUndFeldGenauWieDieOberflaeche` nimmt jeden fetten deutschen
  Begriff, der genau ein Text der neutralen `.resx` ist, und verlangt im Kapitel der Zielsprache fett die Übersetzung
  desselben Schlüssels (ohne Zugriffstaste, Groß-/Kleinschreibung egal). Eine feste Liste aller Begriffe wäre bei
  jeder Textänderung veraltet; so prüft der Test genau das, was die Oberfläche anzeigt. Ausnahmen: Glossar-Stichwörter
  und reine Hervorhebungen („keine“).
- **Erzeugung:** `scripts\New-Handbuch.ps1` baut die Vorlage aus pandocs `reference.docx` (eigene `styles.xml`,
  Fußzeile, A4, Titelseite ohne Fußzeile), setzt Titelblatt und Inhaltsverzeichnis (Feld `TOC`) davor und ruft pandoc
  (`--number-sections`, `--fail-if-warnings`). Danach öffnet `scripts\Handbuch-Export.py` – mit dem Python von
  LibreOffice, nicht `python3` – das Dokument unsichtbar, aktualisiert Verzeichnis und Felder (zweimal, sonst stimmen
  die Seitenzahlen nicht) und speichert `.odt`, `.docx` und `.pdf`. So haben auch `.docx` und `.odt` schon ein
  fertiges Inhaltsverzeichnis, nicht nur ein Feld, das Word erst beim Öffnen füllen würde.
- **Schriften:** nur Arial und Courier New (unter Windows vorhanden, LibreOffice ersetzt sie metrisch gleich durch
  Liberation Sans/Mono), für Chinesisch/Japanisch in der Sprachtabelle Microsoft YaHei.
- **Dateien** gehören nicht ins Repository, sondern ans Release (siehe Dateinamen oben).
  Der Runner hat weder pandoc noch LibreOffice: `scripts\Install-HandbuchWerkzeuge.ps1` installiert beide per choco in
  **fester Version** (pandoc 3.14.0, libreoffice-fresh 26.8.3 – lokal geprüft mit pandoc 3.14 und LibreOffice 26.8),
  damit das Handbuch beim Tag so aussieht wie im letzten Trockenlauf. Versionen nur dort anheben.
  `New-ReleaseNotes.ps1 -Handbook` nennt das Handbuch im Release-Text (PDF je Sprache, Englisch zuerst, plus ZIP) und
  bricht ab, wenn eine Datei fehlt; die Sprachen liest es aus den Ordnern mit `sprache.json`.
- **Release:** baut das Handbuch immer, darf aber nicht daran scheitern (`continue-on-error`): ohne Handbuch entsteht
  das Release trotzdem, mit Warnung; nachreichen per `scripts\New-Handbuch.ps1` und `gh release upload`. Neue Releases
  werden mit `--latest` angelegt; ein Entwurf (`RELEASE_DRAFT`) kann nicht „Latest“ sein, also beim Veröffentlichen
  anhaken oder `gh release edit <Tag> --draft=false --latest`.
- **CI-Trockenlauf:** streng (Fehler → rot), baut das Handbuch aber nur, wenn sich `docs\handbuch`, die
  Handbuch-Skripte oder `.github\workflows` seit dem letzten Stand (`github.event.before` bzw. Basis des Pull
  Requests) geändert haben; bei manuellem Start oder unbekanntem Vergleichsstand immer. Dafür `fetch-depth: 0`.
- **Bilder:** `scripts\New-HandbuchBilder.ps1` baut App und Setup, legt TEST-Einträge an (VM mit Checkpoint,
  Sandbox-Profile, Abbild-Eintrag), startet die App mit `--screenshot` und `ISOLARIUM_THEME=Light`, nimmt die Fenster
  per `PrintWindow` auf, zeichnet rote Markierungen, prüft alle Texte per UI Automation auf persönliche Begriffe,
  verkleinert die PNGs verlustfrei (`scripts\PngTool`) und räumt alles wieder ab. Setup, Rechte-Fenster und
  Deinstallation entstehen in einer Windows Sandbox (`HandbuchBilder-Sandbox.ps1`); deren Konto
  `WDAGUtilityAccount` ist kein persönlicher Name, wird aber wie in der App zu „Benutzer“ / „User“ maskiert (sah fremd aus). `-Language <Sprache>` nimmt die Bilder einer Sprache auf; Menüs,
  Knöpfe und Fenstertitel sucht das Skript über die Texte der `.resx` (`T 'Schlüssel'`, Rückfall Sprache → Englisch →
  neutral), Namen der Testeinträge passen zur Sprache.
- **Gleiche Bilder bei gleicher Oberfläche:** Das Skript vergleicht jedes neue Bild Pixel für Pixel mit dem
  vorhandenen und ersetzt nur geänderte, damit unveränderte Bilder im Git-Verlauf nicht bei jedem Lauf neu entstehen.
  Dafür zeigt der Screenshot-Modus feste Werte (`ScreenshotValues`): Uhrzeit und Datum 2. März 2026, 9:30 Uhr
  („Aktualisiert um“, Checkpoint, Abbild-Datum, vorgeschlagener Dateiname), Version „x.y.z“ in Setup und
  Deinstallation (dort über `ISOLARIUM_SCREENSHOT=1`), und einen festen Hintergrund statt Mica
  (`ScreenshotBackground`). Das Hauptfenster hat immer 1440 × 900 DIP.
- Kein Bild von „Über Isolarium“ und „Unterstützen“ (Kontaktdaten); Kapitel 16 nennt nur GitHub.

**Stolperfallen:**
- **8.3-Kurzpfad:** `%TEMP%` kann als Kurzpfad (`C:\Users\ABCDEF~1.XYZ\…`) kommen. Den maskiert `--screenshot` nicht.
  Das Skript setzt deshalb TEMP/TMP für die App auf den langen Pfad (`GetLongPathName`) und prüft zusätzlich auf den
  kurzen Profilnamen.
- **Maskierung später erzeugter Elemente:** Ein `Loaded`-Klassenhandler erreicht nicht jedes Element, das erst nach
  dem Laden entsteht (Einträge einer `ItemsControl`, z. B. die Sandbox-Freigaben im Detailbereich). Sie zeigten den
  echten Pfad. `ScreenshotMasking` durchläuft deshalb bei `LayoutUpdated` des Fensters die Elemente erneut und
  maskiert auch `AutomationProperties.Name` (sonst stand der Pfad im Namen für Bildschirmleser).
- **Knöpfe ohne Namen:** Ein `Button` mit einem `StackPanel` (Symbol + Text) als Inhalt hat für UI Automation und
  Bildschirmleser keinen Namen. Alle haben jetzt `AutomationProperties.Name`; `AccessibleButtonNameTests` prüft das
  für alle XAML-Dateien.
- **Menüs aufnehmen:** Aufklappmenüs sind eigene Fenster (UIA-Klasse `Popup`) mit schwarzem, nicht gezeichnetem Rand.
  Sie werden einzeln aufgenommen, auf die Menüeinträge zugeschnitten und über das Fenster gelegt; das Bild umfasst
  beide. Fenster mit Schreibrichtung rechts nach links kommen von `PrintWindow` gespiegelt.
- **Prüfung auf persönliche Begriffe:** nur ganze Wörter vergleichen (sonst trifft „GES“ in „gespeichert“) und
  allgemeine Wörter wie „local“, „Gruppe“ oder „Benutzer“ auslassen, die Teil von Domänen- oder Kontonamen sein können.
- **Systemabbild-Bild ohne Zielordner:** Mit gewähltem Ziel zeigen die Prüfungen freien und belegten Platz des echten
  Rechners; das Bild zeigt deshalb den Dialog vor der Wahl des Ziels.
- `.ps1`-Dateien mit Umlauten brauchen ein UTF-8-BOM, sonst liest Windows PowerShell 5.1 sie als ANSI. Typografische
  Anführungszeichen („“) beenden in PowerShell 5.1 eine Zeichenkette mit doppelten Anführungszeichen.
- **Mica:** Mit dem Fluent-Design scheint das Hintergrundbild des Desktops leicht durch jedes Fenster. Dadurch galten
  im Pixelvergleich fast alle App-Bilder als geändert, obwohl sich nichts geändert hatte. Im Screenshot-Modus schaltet
  `ScreenshotBackground` Mica ab und malt `SolidBackgroundFillColorBaseBrush`, die deckende Grundfarbe des Designs.
  Abschalten über `DWMWA_SYSTEMBACKDROP_TYPE` nach dem Laden reichte nicht: WPF setzte Mica bei manchen Fenstern
  später erneut (Löschen-Dialog, Rechte-Fenster), deren Titelleiste war dann rosa bzw. grün eingefärbt. Deshalb setzen
  App und Setup im statischen Konstruktor – vor `InitializeComponent` mit dem `ThemeMode` aus App.xaml – den offiziellen
  Schalter `Switch.System.Windows.Appearance.DisableFluentThemeWindowBackdrop`.
- **Sprachmenü über die Titelleiste:** Mit allen Sprachen war das Menü höher als der Platz über dem Knopf; WPF schob
  es bis an den Bildschirmrand, über Titelleiste und rechten Fensterrand hinaus. Im Bild fehlten so die Knöpfe der
  Titelleiste, und die durchsichtigen Ecken der Leinwand erschienen in dunklen Bildbetrachtern als dunkler Kasten. Das
  Menü ist jetzt höchstens so hoch wie der Platz im Fenster über dem Knopf (scrollt) und rechtsbündig am Knopf – das
  gilt auch im normalen Betrieb. Die Aufnahme selbst war nie eine Bildschirmkopie (jedes Fenster einzeln per PrintWindow).
- **„Wie System (…)“:** nennt im Screenshot-Modus mit `ISOLARIUM_UI_CULTURE` diese Sprache
  (`UiLanguageService.SystemLanguageFor`), sonst stünde im englischen Bild die Windows-Sprache des Rechners.
- **Testdaten:** `TEST-Windows11` bekommt dynamischen Arbeitsspeicher 512 MB – 8 GB; die Vorgabe von `New-VM` (1 TB)
  sah in den Bildern seltsam aus.
- **Fenstergröße und Skalierung:** WPF rechnet das Fenster nach dem ersten `SetWindowPos` noch einmal auf seine
  Skalierung um – aus 1600 × 1000 Pixeln wurden 2000 × 1250, breiter als ein Bildschirm mit 1920 Pixeln. Am Rand zum
  Nachbarbildschirm (andere Skalierung) wechselte dann die Skalierung oder Windows maximierte das Fenster; ein Lauf
  ergab Bilder in drei Größen. `Set-MainWindowSize` setzt die Größe deshalb in DIP, wiederholt, bis Größe und
  Skalierung stimmen, stellt ein maximiertes Fenster wieder her und meldet eine Skalierung, die sich im Lauf ändert.
- **Offene Menüs schließen sich leicht:** Ein WPF-Menü (Popup) geht zu, wenn das Hauptfenster erst danach aktiviert
  wird (`SetForegroundWindow`), wenn es `WM_NCACTIVATE` bekommt oder wenn sich der Mauszeiger bewegt; ein Zeiger über
  dem Menü öffnet außerdem ein anderes Untermenü. Darum holt `Step` das Fenster vor dem Schritt nach vorn und setzt den
  Zeiger beiseite (links oben); bei Bildern mit Menü (`-WithPopups`) rührt `Save-Shot` weder Fenster noch Zeiger an und
  meldet ein inzwischen geschlossenes Menü als Fehler. Bilder mit Menü nennen außerdem Einträge, die im Bild zu sehen
  sein müssen (`-ExpectMenuItems`, z. B. der erste Eintrag des Untermenüs); fehlt einer, gilt das Menü als nicht offen.
  `Step … -Retries 3` schließt dann alle Menüs, holt das Fenster nach vorn und versucht es bis zu dreimal erneut; erst
  danach gilt das Bild als gescheitert (und wird gelöscht, statt ein falsches Bild zu übernehmen).
- **Gleiche Bilder bei Dialogen:** Ohne Fokus zeichnet Windows die Titelleiste blass. `Save-Shot` schickt deshalb
  `WM_NCACTIVATE` (Titelleiste aktiv) und setzt den Zeiger für die Aufnahme beiseite (kein Hover-Effekt).
- **Tastaturhinweise nach ESC:** `Close-Popups` schließt Menüs mit ESC; danach zeigt WPF unterstrichene Zugriffstasten
  und Fokusrahmen, auch in späteren Bildern. Ein Mausklick auf eine freie Stelle (Höhe der Seitenüberschrift) blendet
  sie wieder aus.
- **Umbrüche in der PDF:** LibreOffice bricht `C:\Tools` nach „C:“ und `%LOCALAPPDATA%\…` nach dem „%“ um, aber nicht
  nach einem „\“ (Unicode-Zeilenumbruch: „\“ ist ein Präfixzeichen). Der Lua-Filter setzt deshalb in Code mit „\“
  zwischen alle Zeichen einen WORD JOINER und nach jedem „\“ ein ZERO WIDTH SPACE; „Hyper-V“ bekommt WORD JOINER um
  den Bindestrich. Arial und Courier New haben keinen geschützten Bindestrich (U+2011), der WORD JOINER braucht kein
  Zeichen in der Schrift. Nach Tabellen fügt der Filter einen 6 pt hohen leeren Absatz ein.
- **Zahlen im Text:** „und 23 weitere Sprachen“ las sich wie 23 insgesamt. Das Handbuch nennt immer die Gesamtzahl;
  `HandbookTests.Sprache_NenntDieRichtigeZahlDerSprachen` vergleicht sie mit den Sprachen der App.
- **Gemeinsame Bilder nur im deutschen Lauf:** Die TEST-Einträge heißen je nach Sprache des Laufs anders. Das Bild in
  `images\alle` (Arabisch) nimmt deshalb nur der Lauf mit `-Language de` auf, sonst wechselte es mit jeder Sprache.
- **Restliche Schwankungen:** Zwischen zwei Läufen ändern sich gelegentlich wenige Pixel (Teiler zwischen Liste und
  Details, Hover-Zustand eines Kontrollkästchens im Setup). Solche kleinen Abweichungen sind kein Fehler; vor dem Commit
  die gemeldeten Bereiche kurz ansehen.
- **Englische Schreibweise:** In den `.en.resx` gilt US-Englisch (z. B. „canceled“, nicht „cancelled“); das Handbuch
  folgt der Oberfläche.

## Dependabot und CodeQL (Dezember 2026)

- Auf GitHub aktiv: Dependabot alerts, Dependabot security updates und CodeQL (Default setup, keine eigene
  Workflow-Datei). Wöchentliche Versions-Updates stehen in `.github/dependabot.yml` (montags, Europe/Berlin).
- **NuGet** nur für die neun Projekte der Solution (`directories`); `scripts\IconTool` und `scripts\PngTool` sind
  Hilfswerkzeuge und bleiben außen vor. Gruppen: `tests` (xunit*, coverlet*, Microsoft.NET.Test.Sdk) und
  `microsoft` (Microsoft.*, System.*, mit `exclude-patterns` für Microsoft.NET.Test.Sdk). Die übrigen
  Pakete (CommunityToolkit.Mvvm, MessageFormat) kommen einzeln.
- **github-actions** in einer Gruppe; **dotnet-sdk** aktualisiert `global.json`, aber ohne neue Hauptversion: Der
  Wechsel von .NET 10 (LTS) ist eine eigene Entscheidung.
- „Höchstens 5 offene PRs“: `open-pull-requests-limit` gilt je Eintrag, deshalb NuGet 3, Actions 1, SDK 1.
- Commit-Präfixe deutsch wie im übrigen Verlauf: „Abhängigkeiten:“, „Workflows:“, „SDK:“. Die Bezeichnungen
  (`labels`) setzt Dependabot selbst („dependencies“ plus Ökosystem); eigene Labels müssten erst existieren.
- `ci.yml` läuft schon bei `pull_request` auf main und braucht keine Secrets – Dependabot-PRs werden also gebaut
  und getestet. Gemergt wird nie automatisch, nur nach grüner CI und Freigabe (Regel in CLAUDE.md).
- **Erster Lauf (16.12.2026):** Die Gruppe `microsoft` hob Microsoft.Extensions.Hosting, System.Management und
  System.Net.Http.WinHttpHandler auf 11.x (= .NET 11) und Microsoft.PowerShell.SDK auf 7.7 (baut auf .NET 11 auf) –
  unter `net10.0-windows` fehlten dann die Assemblies (22 Fehler, „`System.Management` existiert nicht“,
  „`PSObject` nicht gefunden“). Deshalb `ignore`: für `Microsoft.Extensions.*` und `System.*` keine neue
  Hauptversion, für `Microsoft.PowerShell.SDK` auch keine neue Minor-Version (bleibt 7.6 / .NET 10). Die Reihenfolge
  der Gruppen entscheidet **nicht**: Microsoft.NET.Test.Sdk stand in beiden PRs, bis es mit `exclude-patterns` aus
  `microsoft` herausgenommen wurde. Beim Wechsel auf .NET 12 (nächste LTS) diese Ausschlüsse mit anpassen.

## Smoke-Test gegen Hyper-V (Dezember 2026)

- Die Unit-Tests ersetzen Hyper-V durch Attrappen. Ein Update von `Microsoft.PowerShell.SDK` (trägt die ganze
  Hyper-V-Anbindung) oder der .NET-Pakete kann deshalb grün durch die CI laufen und trotzdem die echte Anbindung
  brechen. **Regel:** Vor dem Merge solcher Updates `scripts\Test-Smoke.ps1` mit dem Branch-Build ausführen
  (zuerst bei PowerShell SDK 7.6.10 → 7.6.11).
- Ablauf über UI Automation (wie `New-HandbuchBilder.ps1`): Übersicht lädt ohne Fehlermeldung → „Neu › Virtuelle
  Maschine“ legt `TEST-Smoke` an (ohne Festplatte, **ohne Netzwerkkarte** – so bleibt auch der Default Switch
  unberührt –, ohne Installationsmedium) → Starten → Ausschalten (mit Rückfrage) → Löschen → App regulär schließen
  (Exitcode 0) → kein Fehlerprotokoll unter `%LOCALAPPDATA%\Isolarium\Logs`. Exitcode des Skripts 0/1.
- Sicherheit: Abbruch vor jeder Änderung, wenn die App läuft, Hyper-V nicht erreichbar ist oder `TEST-Smoke` schon
  existiert. Ein vorhandener Datenordner wird beiseitegelegt (`Isolarium.smoke-sicherung`) und im `finally`
  zurückgelegt; gelöscht wird nur der Ordner, den der Test selbst angelegt hat. Geprüft auch mit absichtlich
  beendeter App bei laufender TEST-VM: VM entfernt, Daten zurück.
- Die App startet mit `ISOLARIUM_UI_CULTURE=de`, damit die Texte aus `AppStrings.resx` passen.
- Stolperfallen: Die Einträge der Netzwerk-Auswahl heißen in UI Automation wie das Datenobjekt
  (`SwitchOption { DisplayName = … }`), daher Suche mit `-like`. Der Dialog „Neue VM“ schließt erst einige Sekunden
  nach `New-VM` (weitere Einstellungen) – darauf warten. Typografische Anführungszeichen („ “) beenden in Windows
  PowerShell 5.1 einen String in doppelten Anführungszeichen; in Code-Strings nur gerade Anführungszeichen.

## Testprotokolle (trx) (Dezember 2026)

- Anlass: Ein Test war lokal einmal rot und bei vier weiteren Läufen grün; welcher es war, ließ sich nicht mehr
  feststellen (Ausgabe abgeschnitten, kein Protokoll). **Regel (CLAUDE.md):** Bei einem roten Test zuerst Name und
  Fehlermeldung aus dem Protokoll festhalten, dann erst neu starten.
- **Lokal:** `tests\Isolarium.Tests\Isolarium.Tests.runsettings` (über `RunSettingsFilePath` im Testprojekt) schaltet
  den trx-Logger für jeden `dotnet test`-Lauf ein, auch ohne Parameter; `VSTestResultsDirectory` legt die Dateien in
  `TestResults\` im Repository ab (über `[Tt]est[Rr]esult*/` ignoriert). Name `tests_net10.0_<Zeitstempel>.trx` – je
  Lauf eine Datei, ältere bleiben zum Vergleich liegen; der Ordner darf jederzeit geleert werden.
- **CI:** `ci.yml` übergibt `--logger "trx;LogFileName=tests.trx" --results-directory TestResults`; ein Logger auf der
  Kommandozeile ersetzt den gleichnamigen aus der runsettings (keine doppelte Datei). Das Protokoll wird immer als
  Artefakt `testergebnisse` hochgeladen (14 Tage), also auch bei Fehlschlag; `release.yml` lädt es nur bei Fehlschlag
  hoch.
- In einem XML-Kommentar der runsettings darf kein `--` stehen (sonst „Einstellungsdatei entspricht nicht dem
  erforderlichen Format“ und kein Test läuft).
- **Erster Fund (16.12.2026, CI):** `AdoptForeignVmViewModelTests.FirmwareUnbekannt_GenerationMussGewaehltWerden`,
  `Assert.True(StartCommand.CanExecute)` scheiterte. Ursache im Test: `IsGeneration1 = true` plant eine Prüfung mit
  1 ms Verzögerung, gleich danach prüfte der Test selbst. In Tests (ohne SynchronizationContext) liefen beide
  gleichzeitig auf Pool-Threads; begann die verzögerte zuletzt, war sie die neueste, und `IsChecking` stand beim
  Assert noch. Siehe „Überlappende Prüfungen“ unten.
- Rote Tests aus dem neuesten Protokoll lesen:

  ```powershell
  $trx = Get-ChildItem TestResults\*.trx | Sort-Object LastWriteTime | Select-Object -Last 1
  ([xml](Get-Content $trx.FullName -Raw -Encoding UTF8)).TestRun.Results.UnitTestResult |
      Where-Object outcome -ne 'Passed' | ForEach-Object { $_.testName; $_.Output.ErrorInfo.Message }
  ```

## Überlappende Prüfungen in Dialogen (Dezember 2026)

Betrifft die beiden Dialoge mit verzögerter Prüfung nach einer Eingabe (`CheckDelay`): „Von VirtualBox/VMware
übernehmen“ (`AdoptForeignVmViewModel`) und „Systemabbild“ (`SystemImageViewModel`). Das Sandbox-Profil prüft in einer
Schleife (`CheckAsync`, eine Prüfung zur Zeit, danach ggf. noch eine) und war nicht betroffen.

- **Regel:** Jede Prüfung bekommt eine Nummer; nur die neueste übernimmt ihr Ergebnis und setzt `IsChecking` zurück
  (im `finally`, also auch bei einer Ausnahme). Nummer und `IsChecking` ändern sich gemeinsam unter einer Sperre, weil
  Fortsetzungen in Tests auf verschiedenen Threads laufen. `RefreshChecksAsync` (ausdrücklich, „Erneut prüfen“,
  Start) bricht eine noch wartende verzögerte Prüfung ab; diese ruft intern `RunChecksAsync`.
- **Fehler im Systemabbild-Dialog (behoben):** Dort fehlte die Nummer – eine ältere, später fertige Prüfung
  überschrieb das Ergebnis der neueren und konnte „Starten“ bis zur nächsten Eingabe sperren. Der Test
  `UeberlappendePruefungen_AeltereUeberschreibtNeuereNicht` war gegen den alten Stand 5 von 5 Mal rot.
- Der Übernahme-Dialog hatte die Nummer schon; auf dem UI-Thread blieb `IsChecking` nie hängen (die neuen Tests waren
  gegen den alten Stand grün). Wacklig war nur der Test.
- **In Tests:** Nach einer Eingabe, die eine verzögerte Prüfung plant, auf genau diese warten (z. B. Zahl der
  Aufrufe der Attrappe und `!IsChecking`) – oder `CheckDelay` sehr groß wählen und ausdrücklich prüfen (so die Tests
  des Systemabbilds). Überlappungen gezielt mit Sperren in den Attrappen herstellen (`FakeForeignVmProbe.Gate`,
  `FakeSystemInfo.TargetGates`), nie mit Wartezeiten.
- Nachweis: Die Testklassen beider Dialoge (28 Tests) liefen 20-mal hintereinander ohne Fehler.

## Handbuch: kopierbare Pfade, Schriften, Arabisch (Dezember 2026)

- **Unsichtbare Umbruchhilfen nur in der PDF:** WORD JOINER und ZERO WIDTH SPACE (siehe „Umbrüche in der PDF“) zeichnet
  LibreOffice nicht, und `pdftotext` liefert sie nicht – in der PDF stören sie beim Kopieren nicht. In `.docx`/`.odt`
  blieben sie aber im Text (373 bzw. 15 Stück), ein kopierter Pfad ging dann nicht im Explorer. `Handbuch-Export.py`
  entfernt sie nach dem PDF-Export mit `replaceAll` (wörtliche Suche, mehrmals: ein Durchgang ließ zwei
  aufeinanderfolgende stehen; die Regex `[\x{2060}\x{200B}]` fand nichts) und auch aus Beschreibung/Titel der Bilder
  (Alternativtext).
- **Bindestrich in Code:** „THIRD-PARTY-NOTICES.md“ brach am Bindestrich um, `pdftotext` verlor ihn dabei. Inline-Code
  mit Bindestrich bekommt WORD JOINER um jeden Bindestrich; Code-Blöcke (`Get-FileHash …`) bleiben ganz unverändert.
- **Prüfung jedes Handbuchs** (`Test-ManualOutput` in `New-Handbuch.ps1`): Jede Codestelle der Quellen (Zeilen aus
  Code-Blöcken und Inline-Code) muss im Text von PDF (`pdftotext -raw` aus Git für Windows), `.docx` und `.odt`
  unverändert stehen (Leerraum zusammengefasst); `.docx`/`.odt` dürfen kein U+200B/U+2060 enthalten, der PDF-Text keine
  unsichtbaren Zeichen (außer U+202A–202E, die `pdftotext` selbst um Text rechts nach links setzt); jede Schrift der
  PDF muss eine erlaubte sein. `-raw` ist nötig: ohne ordnet `pdftotext` Zeilen mit arabischem Text selbst um und setzt
  den Punkt hinter einem Pfad an dessen Anfang. Ein Test (`Sprache_QuellenOhneUnsichtbareZeichen`) hält unsichtbare
  Zeichen aus den Quellen fern.
- **Ersatzschriften:** „❤“ kam aus MS Gothic, „日本語“ in der chinesischen Form (YaHei). Zeichenvorlagen „Symbol Char“
  (Segoe UI Symbol), „Lang ja“ (Yu Gothic) und „Lang zh“ (Microsoft YaHei), gesetzt vom Lua-Filter (`[日本語]{lang=ja}`).
  `Test-RequiredFonts` bricht vor dem Bau ab, wenn eine Schrift fehlt – in der CI rot, im Release Warnung (der
  Schritt ist dort `continue-on-error`). Die Runner von GitHub (Windows Server) haben Arial, Courier New, Segoe UI
  Symbol, Microsoft YaHei und Yu Gothic; Noto nur, falls das einmal nicht mehr stimmt.
- **Arabisch (rechts nach links):** pandocs `dir: rtl` setzte `<w:rtl/>` auf jeden Textlauf, auch auf Code – Pfade
  standen dann rückwärts. Stattdessen `<w:bidi/>` im Absatz-Standard der Vorlage (`{{BIDI}}`), Code-Absätze mit
  `<w:bidi w:val="0"/>`, Code-Zeichen mit `<w:rtl w:val="0"/>`, Tabellen mit `<w:bidiVisual/>` (nachträglich in
  `document.xml`). Lateinische Wörter mit Satzzeichen am Rand bekommen eine Richtungsmarke wie in der App
  (`RtlLatinRuns`): „TEST-“, „.NET“, „Hyper-V»“; Inline-Code eine LEFT-TO-RIGHT MARK außen, wenn er mit einem
  Nicht-Buchstaben beginnt oder endet (`….sha256`). Pfade brechen in RTL gar nicht um – ein umbrochener Pfad stand in
  vertauschter Reihenfolge da. Der englische Hinweis „maschinell übersetzt“ ist ein eigener Absatz links nach rechts.
- **Keine Kursivschrift in Arabisch, Chinesisch, Japanisch** (`"italic": false` in `sprache.json`): Arial Italic hat keine
  arabischen Zeichen, LibreOffice nahm Tahoma.
- **Arabisches Datum:** .NET 10 liefert für `ar` den gregorianischen Kalender mit lateinischen Ziffern (wie die App),
  Windows PowerShell 5.1 (NLS) dagegen `ar-SA` mit Hidschri-Kalender. Die Monatsnamen stehen deshalb in
  `sprache.json` (`monthNames`); `Sprache_MonatsnamenWieDieOberflaeche` vergleicht sie mit `CultureInfo("ar")`.
- **Querverweise:** Übersetzte Kapitel tragen die englische Kennung (`# التثبيت {#installation}`), damit Verweise
  und Tests nicht von der Umschrift arabischer Überschriften abhängen.
- **Bilder rechts nach links:** `PrintWindow` liefert Fenster mit `WS_EX_LAYOUTRTL` gespiegelt (in der Sandbox: Setup,
  Rechte-Hinweis, Deinstallation); sie werden zurückgespiegelt. Die Nummern der Markierungen sitzen dort oben rechts.
  `IdentityMasker` erkennt Ordner auch mit Richtungsmarke dahinter (`Loc.Format` setzt in Arabisch eine LRM) – sonst
  stand der echte VHD-Ordner im Bild.
- **Bilder richtig lesen:** Beim Ansehen von Seiten mit gemischter Schreibrichtung täuscht der Eindruck leicht; die
  Reihenfolge von Punkt und Wort lässt sich sicher nur an den Pixeln (Spalten mit Tinte) prüfen.
- **Lange Pfade in der Oberfläche (behoben):** In Arabisch schnitt das Sandbox-Profil lange Freigabepfade am Anfang ab
  („C:“ fehlte). Ursache: Der Pfad stand in einem waagerechten `StackPanel` und bekam unbegrenzte Breite; in einem
  RTL-Fenster ist der Anfang einer zu langen LTR-Zeile der Teil, der links aus dem sichtbaren Bereich fällt. Lösung:
  `Controls\PathTextBlock` (ein `Decorator` – `TextBlock.MeasureOverride` ist versiegelt) zeigt Pfade immer LTR in
  einer Zeile und kürzt sie beim Messen mit `Core.Formatting.PathEllipsis`: zuerst in der Mitte („C:\…\Ordner\Datei“,
  Wurzel bleibt, auch `\\server\freigabe\` und `%VAR%\`), sonst am Ende. Der Anfang eines Pfads wird nie
  abgeschnitten; der vollständige Pfad steht im Tooltip und im Namen für Screenreader. Verwendet für Freigaben
  (Profilfenster, Sandbox-Details) und die Pfadzeilen in „Neue VM“ und „Übernahme“; schreibgeschützte Textfelder
  (Speicherort, Profildatei) bleiben umbrechend und vollständig, damit man sie markieren und kopieren kann.

## Handbuch: Chinesisch und Japanisch (Dezember 2026)

- **Übersetzung** wie Arabisch: Deutsch als Quelle, Englisch als zweite Referenz, Begriffe der Oberfläche aus den
  `.resx`, Glossar `docs\i18n-glossar\<Sprache>.md`, Kennungen der Überschriften wie `ar\`. Rückübersetzung von
  Sicherheitshinweisen, Systemabbild und Deinstallation: ein fehlendes „erst“ (ja, Mitgliedschaft wirkt *erst* nach
  dem Abmelden) korrigiert. Fett direkt am CJK-Text ohne Leerzeichen; Gedankenstrich zh „——“ (wie die zh-`.resx`),
  ja „ – “ (wie die ja-`.resx`).
- **Windows-Begriffe** außerhalb der App (SmartScreen, Einstellungen › Apps › Installierte Apps, Im Terminal öffnen,
  Alle extrahieren, Windows-Features, Benutzerkontensteuerung) wie im Windows der Sprache bzw. support.microsoft.com.
  Die Hilfeseiten sind teils selbst maschinell übersetzt und weichen von der Oberfläche ab (z. B. zh „全部提取“ statt
  „全部解压缩…“); dann gilt die Oberfläche. Die zh-App schreibt „用户账户控制“, Microsoft „用户帐户控制“.
- **pandoc kennt „zh-CN“ nicht** (keine Übersetzung der eingebauten Begriffe → Warnung → Abbruch wegen
  `--fail-if-warnings`): `pandocLanguage` „zh-Hans“ nur für pandoc; danach setzt das Skript in der `.docx` wieder
  „zh-CN“.
- **Lateinische Wörter mitten im Wort umbrochen (ja):** pandoc schreibt bei ostasiatischen Sprachen `w:lang w:val=…`
  an jeden Textlauf; mit „ja-JP“ als Sprache auch für lateinischen Text bricht LibreOffice ihn japanisch um („D“ /
  „isk2vhd“, „r“ / „eviewed“). Lösung: `latinLanguage` „en-US“ – das Skript ersetzt die Sprache der Textläufe durch
  `w:val="en-US" w:eastAsia="ja-JP"`. Die Prüfung meldet jetzt jedes Wort der Quellen, das in der PDF über zwei Zeilen
  getrennt ist.
- **Zeilenabstand Japanisch:** Yu Gothic hat sehr hohe Zeilen (etwa 1,7 em bei einfachem Abstand); mit dem Faktor 1,2
  der Vorlage lagen sie bei gut 2 em. `lineSpacing` 1.0 für ja. Nicht die Ursache war `AddExternalLeading` (getestet:
  kaum Wirkung).
- **Automatischer Abstand zwischen CJK und lateinischem Text** (LibreOffice: `ParaIsCharacterDistance`, Word:
  `w:autoSpaceDE`/`autoSpaceDN`): aus, weil die Texte das halbbreite Leerzeichen selbst setzen – sonst „2026 年 12 月
  18 日“ statt „2026年12月18日“. LibreOffice übernimmt `w:autoSpaceDE` aus den Vorgaben der `.docx` nicht;
  `Handbuch-Export.py` schaltet es an allen Absatzvorlagen ab.
- **Tabellenzeilen** dürfen nicht über eine Seite hinweg teilen (`w:cantSplit`, für alle Sprachen): Sonst stand der
  Rest einer Zeile als leere Zeile unter der wiederholten Kopfzeile.
- **Fußzeile und Bildunterschrift:** `pageSuffix` („第 3 页“) und `figureSeparator` (zh „图 3：“, vollbreit, ohne
  Leerzeichen danach).
- **Bilder:** Das Hilfemenü ging per UI Automation manchmal nicht auf; der Schritt löst den Knopf bis zu dreimal aus
  (er setzt nur `IsOpen = true`, kein Umschalten) und wartet auf „Über Isolarium“. Die Prüfung von „Wie System (…)“
  schneidet am Platzhalter ab (zh hat die vollbreite Klammer „（“). Zwei Bildläufe nie gleichzeitig starten – sie
  nutzen dieselben TEST-Einträge und räumen sich gegenseitig weg.

## Korrekturen vor 0.2.3 (Dezember 2026)

- **Spalte „Typ“ der Übersicht:** `Width="Auto"` fasst nur die Zellen, die beim Anordnen da sind, und lässt keinen
  Abstand zum Namen. Die Mindestbreite ist jetzt der längste der drei Typnamen der Sprache (gemessen) plus Symbol und
  Innenabstand (`HyperVView.KindColumnMinWidth`). Test über alle 25 Sprachen (`KindColumnTests`): ohne die Korrektur
  fielen fi und es durch; die japanische Lücke zeigte erst das Bild.
- **zh „代“ und „帐户“:** „代数“ heißt Algebra; Hyper-V schreibt „代“ („第 2 代“, Spalte „代“). Windows schreibt
  „帐户“ („用户帐户控制“) – die frühere Wahl „账户“ (Abschnitt Oberflächenprüfung) ist damit zurückgenommen. Nur das
  Bankkonto („账户持有人“) und das PayPal-Konto bleiben „账户“, wie im Zahlungsverkehr üblich.
- **Herz im Hilfemenü:** Nur das Symbol (Segoe Fluent Icons, rot); das Textherz „❤“ im Menütext kam je nach Schrift
  grau (YaHei, Yu Gothic) oder farbig (Emoji) – in keiner Sprache mehr im Text, auch nicht im Handbuch.
- **Code im arabischen Handbuch:** Vor jedem Code eine LRM, dahinter LRM + RLM (außerhalb der Codeformatierung).
  Nur LRM an neutralen Rändern reichte nicht immer; LRM auf beiden Seiten allein ließ benachbarte Codes samt
  arabischem Komma zu einer Folge links nach rechts verschmelzen („`.vhdx`، `.vhd`، …“ stand verkehrt herum) – die
  RLM gibt Komma und Leerzeichen dem arabischen Satz zurück. Isolate (LRI/PDI) wären sauberer, landen aber im
  Textauszug der PDF (Prüfung auf unsichtbare Zeichen schlägt an, Kopieren nähme sie mit); LRM/RLM lässt LibreOffice
  dort weg. Code, der in einer Klammer über das Zeilenende umbricht, bringt die Klammer trotzdem durcheinander –
  solche Stellen ohne Klammer formulieren.
- **Pfade mit arabischen Ordnern (App):** Ein „\“ zwischen arabischem und lateinischem Ordner wird ohnehin links nach
  rechts gelesen; nur zwischen zwei arabischen Ordnern ist er rechts nach links und vertauscht sie. `PathTextBlock`
  setzt deshalb in der Anzeige LRM um jeden Trenner (`PathEllipsis.KeepSegmentOrder`), Tooltip und Name bleiben roh.
- **Doppelte Zeichen an Fettgrenzen (zh/ja):** Ohne Leerzeichen liest man „使用**使用动态内存**“ als „使用使用…“.
  Begriffe der Oberfläche dort zusätzlich in Anführungszeichen; `HandbookTests` meldet bis zu vier gleiche CJK-Zeichen
  vor und nach „**“.
- **TEST-Daten in der Sprache des Bildlaufs:** Checkpoint, Freigabeordner und neue VM tragen in ar/zh/ja übersetzte
  Namen (immer mit „TEST-“ davor); Datei- und Arbeitsordner bleiben lateinisch.

## Handbuch: Silbentrennung, Typografie, englische Bilder (Dezember 2026)

- **Befund:** Bis 0.2.3 trennte kein Handbuch Silben. Die Vorlage setzt Flattersatz, und LibreOffice importiert die
  `.docx` mit `fo:hyphenate="false"`; im deutschen PDF standen am Zeilenende nur echte Bindestriche. Entscheidung:
  Silbentrennung für jede Sprache mit freiem Trennmuster, überall weiter linksbündig (kein Blocksatz).
- **Trennmuster:** `scripts\Install-HandbuchWoerterbuecher.ps1` lädt `libreoffice-dictionaries-26.8.3.1.tar.xz` von
  download.documentfoundation.org (feste Version zu LibreOffice 26.8.3, SHA-256 geprüft) und entpackt nur
  `hyph_*.dic` samt Lizenz-/README-Dateien nach `artifacts\handbuch-woerterbuecher\` (nicht versioniert, nicht im
  Release). Lokal waren nur de/en/fr/it installiert, auf dem Runner hängt es von choco ab – deshalb für alle
  Sprachen dieselbe Quelle. `Handbuch-Export.py` meldet das Muster der Sprache im eigenen Profil an
  (`registrymodifications.xcu`, Knoten wie in der `dictionaries.xcu` einer Erweiterung) – kein `unopkg`, keine
  Administratorrechte, das installierte LibreOffice bleibt unverändert. Auswahl: `hyph_<sprache>_<REGION>.dic`, sonst
  `hyph_<sprache>.dic` (pt-PT nimmt nie `pt_BR`). Das französische Muster liegt im Archiv in einem Unterordner.
- **Ohne Trennung** (`"hyphenation": false`): Finnisch – das Archiv hat kein finnisches Muster, Voikko ist kein reines
  Trennmuster und bleibt außen vor (Entscheidung des Benutzers) –, dazu Arabisch, Chinesisch, Japanisch. Dort Flattersatz
  ohne Trennung; damit entstehen keine Lücken. Die Prüfung verlangt mit Muster mindestens eine Trennung, ohne Muster
  keine.
- **Nie getrennt:** Überschriften, Titelblatt, Verzeichnis, Code (Absatz- und Zeichenvorlagen) und Wörter mit Ziffer
  oder Binnenmajuskel (`no_hyphenation` im Filter, Zeichenvorlage „No Hyphenation“): Aus „Disk2vhd“ wurde sonst
  „Dis-k2vhd“.
- **Stolperfalle Lua unter Windows:** `%a`, `%l`, `%u` hängen von der Codepage ab; Bytes von „ż“ galten als
  Großbuchstabe, „zależności“ als Produktname. Nur ASCII-Klassen (`[a-z][A-Z]`) verwenden. Folge des Fehlers: Das
  geschützte Leerzeichen nach „w“ stand am Ende eines Textlaufs, das Wort danach in einer eigenen Zeichenvorlage –
  LibreOffice brach dort trotzdem um.
- **„Kein Wort über den Rand“:** `pdftotext` aus Git ist xpdf 4.00 und kennt kein `-bbox`. LibreOffice lässt aber kein
  Wort über den Rand laufen, sondern bricht es hart mitten im Wort um. Die vorhandene Prüfung auf Umbrüche mitten im
  Wort gilt deshalb jetzt für alle Schriften mit Wortabständen (Latein, Kyrillisch, Griechisch, Arabisch). Zwei
  echte Wörter („com“ / „o“) zählen nicht als Umbruch.
- **Typografie** in `sprache.json`, umgesetzt von `vorlage\abbildungen.lua`, die Quellen schreiben normale
  Leerzeichen: `frenchSpacing` (U+202F vor ; : ! ? % » und nach «), `nbspAfter` (U+00A0 nach einbuchstabigen Wörtern,
  cs/sk/pl). `New-Handbuch.ps1` prüft das Ergebnis (`.docx` ohne normales Leerzeichen an diesen Stellen, PDF ohne
  einbuchstabiges Wort am Zeilenende); `HandbookTests` prüft die Quellen (Leerzeichen vor dem Satzzeichen vorhanden,
  nur Anführungszeichen aus `quotes`/`nestedQuotes`, die dem Glossar der Sprache folgen – „›“ ist Menütrenner, „’“
  Apostroph). Der Vergleich der fetten Begriffe behandelt U+202F/U+00A0 der `.resx` wie Leerzeichen.
- **Englische Bilder:** Sprachen ohne eigenen Bildordner haben `"images": "en"` und den Satz `imagesNotice` im
  Abschnitt `{#about-this-manual}`; ein Test verlangt beides. Beim ersten Oberflächenbegriff in Listen, die die roten
  Nummern eines Bilds erklären, steht der englische Text in Klammern („**Nouveau** (New)“).
- **Sprachenzahl:** Der alte Test kennt nur „Sprachen/languages“; neu verlangt ein Test die Zahl in „Sprachen“ und in
  den häufigen Fragen jeder Fassung.
- **Stolperfalle beim Bearbeiten per PowerShell:** `[IO.File]::ReadAllText('README.md')` liest relativ zum
  .NET-Arbeitsordner des Prozesses, nicht zu `Set-Location`. Stand der noch auf `docs\handbuch`, wurde die README des
  Handbuchs über die Haupt-README geschrieben (aus Git wiederhergestellt). In Skripten immer absolute Pfade
  (`Resolve-Path`, `Join-Path $root …`) an `[IO.File]` geben.

## Handbuch Welle 1: fr, es, it, pt, nl, pl (Dezember 2026)

- **Übersetzung** wie ar/zh/ja (Deutsch als Quelle, Englisch zum Abgleich, `.resx` und Glossar der Sprache), je
  Sprache ein Unteragent. Anführungszeichen nach dem Glossar der Sprache (wie die App) – das weicht teils von
  allgemeinen Faustregeln ab: it und nl “…”, da »…«, hu/ro/pl „…”, sv/fi ”…”.
- **Englische Klammern** stehen in allen Listen, die die roten Nummern eines Bilds erklären (Kapitel 6, 7, 8, 9 – die
  Markierungen setzt `New-HandbuchBilder.ps1`), beim ersten Vorkommen; Bereichsnamen ohne Text der Oberfläche
  („Aktionsleiste“, „Liste“, „Details“) ohne Klammer. Englisch genau wie im englischen Handbuch („Target folder“).
- **Glossar-Kapitel** alphabetisch in der Sprache sortiert (Definitionsliste, `CompareInfo` der Kultur).
- **Rückübersetzung** (blind, Hinweiskästen, Kapitel 9 und 13): keine sinnverändernden Fehler. Geglättet: es „Ni
  siquiera entonces … nunca“ (doppelte Verneinung, missverständlich) → „Incluso en ese caso … nunca“; pt „Mesmo assim“
  (= trotzdem) → „Mesmo nesse caso“; pl „prawdopodobnie“ (wahrscheinlich) → „być może“ (womöglich).
- **Windows-Begriffe:** Auf support.microsoft.com belegt sind in allen sechs Sprachen „Installierte Apps“, „Alle
  extrahieren“ und „Benutzerkontensteuerung“ (meist auch „Windows-Features aktivieren oder deaktivieren“). Nicht belegbar
  waren die SmartScreen-Meldung (Titel, „Weitere Informationen“, „Trotzdem ausführen“) und „Im Terminal öffnen“ – dort
  nur learn.microsoft.com oder Dritte –, ebenso der Gruppenname „Hyper-V-Administratoren“ (wie `.resx`/Glossar). it:
  Support-Seite schreibt „Abilita o disabilita le funzionalità di Windows“, Handbuch und App „Attiva o disattiva
  funzionalità di Windows“ – offen, an einem echten italienischen Windows prüfen.
- **Dauer:** lokal etwa 10 s je Sprache (11 Sprachen 1:50 min); in der CI vorher 40–50 s für 5 Sprachen.
- **Prüfung der Skripte (Dezember 2026):** Alle .NET-Aufrufe in `scripts\` durchgesehen. Fast alle Pfade entstehen aus
  `$PSScriptRoot`, `$root`, `$env:…` oder `Resolve-Path`. Nur zwei Parameter konnten relativ ankommen und werden jetzt
  absolut gemacht: `Get-ChangelogSection.ps1 -Path` (`Resolve-Path`) und `New-ReleaseNotes.ps1 -OutFile` (Datei gibt es
  noch nicht, daher `GetUnresolvedProviderPathFromPSPath`). Die Regel steht seitdem in `CLAUDE.md`.

## Speichereinheiten je Sprache, Umbrüche im Handbuch (Dezember 2026)

- **Einheiten wie im Windows der Sprache** (Rückmeldung zu fr/pl): zentral in `Isolarium.Core.Formatting.ByteUnits`,
  `DisplayFormat.Bytes` nimmt sie von dort; dieselben Einheiten in den `.resx`-Texten (Feldbeschriftungen, Meldungen)
  und in den Handbüchern. Beleg: Seite „Windows 11 – Systemanforderungen“ auf support.microsoft.com je Sprache
  (Dezember 2026) – dort nur „GB“; MB/TB nach demselben Muster abgeleitet. Abweichend von „GB“: fr „Go“, fi „Gt“
  (gigatavu), bg/uk/ru „ГБ“, ar ausgeschrieben „غيغابايت“ (die Spezifikationsseite schreibt teils „جيجابايت (GB)“ – wir
  folgen dem Support-Artikel wie bei allen Sprachen). el, zh, ja lateinisch „GB“. Die Glossare von fr, fi, bg, uk, ru, ar
  verlangten vorher ausdrücklich MB/GB; geändert. Test `ByteUnitsTests` mit eigener Erwartungstabelle (25 Sprachen):
  formatierte Größe, gleiche Zahl Einheiten je `.resx`-Text wie im deutschen, keine fremden, Handbuch nur eigene.
- **Arabisch:** Mit der arabischen Einheit entfallen die LRM-Marken um die Größe (rein arabischer Text nach der Zahl).
- **Handbuch – Zahl und Einheit:** Der Filter setzt U+00A0 zwischen Zahl und Einheit (alle Sprachen), die Prüfung
  meldet „Zahl“ am Zeilenende + „Einheit“ am nächsten Zeilenanfang. pl hatte „4“ / „GB“.
- **Handbuch – Code im Text bricht nie um:** WORD JOINER zwischen allen Zeichen (vorher nur in Pfaden mit erlaubtem
  Umbruch nach „\“ und an Bindestrichen). LibreOffice brach `Isolarium-<Version>-Setup.exe` nach „<“ um. Längste
  Codestelle im Text gut 30 Zeichen, passt immer. Prüfung: Jede Codestelle steht in der PDF so oft innerhalb einer Zeile
  wie im ganzen Text.
- **Nachtrag 0.3.0 (Trockenlauf rot):** Die Prüfung zählte Zufallstreffer über Zeilengrenzen mit (Seitenzahl „31“ + Kapitel
  „10“ = Code `11`, „und“ + „einer“ = `de`) und Befehle in Codeblöcken. Jetzt nur ganze Codestellen im Fließtext, ohne
  reine Zahlen. Umbruch an einem Leerzeichen im Code („C:\Program“ / „Files\…“) ist erlaubt: Ein geschütztes Leerzeichen
  käme beim Kopieren mit. Echter Fund: `%LOCALAPPDATA%\Programs\Isolarium` passte nicht in die Tabelle der
  Installationsarten – Spaltenbreiten dort über die Zahl der Striche (5:12:8). Nach Änderungen am Handbuch vor dem Push
  `scripts\New-Handbuch.ps1` für alle Sprachen ausführen; die Unit-Tests bauen keine PDF.
- **Französisch, vom Filter erzeugte Texte:** Bildunterschrift „Figure 1 :“ mit U+202F; der Hinweis „maschinell
  übersetzt“ läuft durch dieselbe Typografie. Die Prüfung sucht zusätzlich im PDF nach ; : ! ? direkt am Wort (die alte
  Prüfung fand nur normale Leerzeichen, nicht fehlende).
- **pl „Wyodrębnij wszystko...“** ist laut support.microsoft.com/pl-pl richtig (nicht „wszystkie“).
- **FAQ „Gibt es Isolarium auch auf …?“** nennt in jeder Übersetzung die eigene Sprache (fr hatte „anglais“ aus dem
  deutschen „Englisch“ übernommen) – Regel im Auftrag für Übersetzungen.

## Handbuch Welle 2: sv, da, nb, fi, cs, sk, hu, ro, el, bg, hr, sl, uk, ru (Dezember 2026)

- **Windows-Begriffe statt App-Begriffe in Kapitel 13:** „Einstellungen › Apps › Installierte Apps“ und
  „Deinstallieren“ meinen Windows, nicht die App. Der Test `Sprache_NenntMenueKnopfUndFeldGenauWieDieOberflaeche`
  ordnete sie trotzdem den gleichlautenden deutschen `.resx`-Texten zu (uk verlangte „Параметри“, Windows sagt
  „Настройки“; hu „Beállítások“ statt „Gépház“). Ausnahmen je Kapitel stehen in `WindowsTerms` im Test.
- **Ungarisch:** Nummer vor dem Wort – Bildunterschrift „1. ábra:“ (`figureNumberFirst`), Seitenzahl „5. oldal“
  (`page` leer, `pageSuffix` „. oldal“). `page` darf deshalb leer sein, wenn `pageSuffix` gesetzt ist.
- **Glossare** (Kapitel 17) nach der Kultur sortiert (`CompareInfo`); Stichwörter in lateinischer Schrift stehen in el,
  bg, uk und ru vor den übrigen.
- **Rückübersetzung (blind):** Fehler im Sinn nur in nb/sv („VHDX-Datei *danach* schützen“ statt „entsprechend“) und
  sk (Kasus vor „Generácia 1“). Viele „Auffälligkeiten“ sind gewollt: fette Begriffe der Oberfläche stehen im
  Nominativ wie in der `.resx`, auch wo die Grammatik eine gebeugte Form verlangt (fi, el, cs, sk).
- **Nicht belegt** sind in fast allen Sprachen die SmartScreen-Texte, „Im Terminal öffnen“, der Name der Gruppe
  „Hyper-V-Administratoren“ und des Hyper-V-Managers – support.microsoft.com hat dazu keine lokalisierten Seiten.
- **Aufruf mit mehreren Sprachen:** `powershell -File scripts\New-Handbuch.ps1 -Language a,b` übergibt „a,b“ als *einen*
  Text; mehrere Sprachen nur mit `-Command "& .\scripts\New-Handbuch.ps1 -Language a,b"`.
- **Dauer in der CI** (Lauf nach Welle 2, 25 Sprachen): Handbuch-Schritt 3:36 min (Welle 1 mit 11 Sprachen: 1:46 min),
  Installation von pandoc und LibreOffice 2:06 min. Keine Aufteilung in eine Matrix nötig (Grenze etwa 10 min).
- **Erledigt (nach 0.2.4):** holprige Stellen in fi, el, cs und sk glätten, an denen ein fetter Begriff der
  Oberfläche im Nominativ steht, obwohl der Satz eine gebeugte Form verlangt (fi Kap. 01/06 „järjestelmän
  näköistiedosto“, „Yleiskatsaus“; el „Με το **Επανέλεγχος**“; cs/sk Kap. 08 „Chyba“/„Upozornění“). Lösung:
  umformulieren mit einem Bezugswort („Schaltfläche **X**“, „Ansicht **X**“, „Option **X**“), sodass der Begriff
  selbst unverändert bleiben kann.
- **uk:** Benutzerkontensteuerung im Handbuch wie in der App „Контроль облікових записів користувачів“ (Microsoft
  schreibt „служба захисту користувачів“). da Kapitel 13 bleibt bei „Afinstaller“ (Entscheidung des Benutzers).

## Handbuch: fette Begriffe mit Bezugswort (nach 0.2.4)

- In fi, el, cs, sk, pl, hu, hr, sl, ru, uk und bg stand ein fetter Begriff der Oberfläche oft dort, wo der Satz eine
  gebeugte Form verlangt („pomocí **Nový**“, „Με το **Επανέλεγχος**“). Jetzt mit Bezugswort davor („pomocí nabídky
  **Nový**“, „στο κουμπί **Επόμενο**“), der Begriff selbst bleibt wortgleich mit der `.resx`. 186 Sätze, blind
  rückübersetzt; einzige Unklarheit: bg „Каретата“ (auch „Kutschen“) → „Кутиите“ (Kästen).
- Für neue Übersetzungen: Bezugswort gleich mitschreiben (Schaltfläche, Menü, Option, Feld, Ansicht, Kontrollkästchen),
  wie Windows es in der Sprache nennt.

## qemu-img und Pfade mit Sonderzeichen (nach 0.2.4)

- **Ursache:** `qemu-img.exe` (MinGW-Build) liest seine Befehlszeile in der ANSI-Codepage. Zeichen, die dort fehlen
  (Arabisch, Chinesisch, Japanisch, Kyrillisch auf westeuropäischem Windows), kommen als „?“ an → „Invalid argument“.
- **Lösung `AsciiPathBridge`:** Ist ein Pfad nicht darstellbar (`WideCharToMultiByte` mit `WC_NO_BEST_FIT_CHARS`),
  entsteht ein Ordner je Lauf `q-…` unter `%TEMP%\Isolarium\qemu` (Ersatz: `%ProgramData%\Isolarium\tmp`, auch als
  8.3-Kurzname) mit Junctions `s`/`t` auf Quell- und Zielordner. Junctions brauchen keine Adminrechte, gehen aber nur
  auf lokale Laufwerke; für Netzpfade bleibt der 8.3-Kurzname, sonst eine klare Meldung.
  - Nicht darstellbarer **Quelldateiname:** 8.3-Kurzname, sonst Hardlink `src.<ext>` im Ordner je Lauf (nur gleiches
    Volume, nie bei VMDK – Deskriptoren verweisen auf Extent-Dateien mit ihrem Namen).
  - Nicht darstellbarer **Zieldateiname:** qemu-img schreibt `isolarium-<lauf>.vhdx` im Zielordner, nach Erfolg
    `File.Move` auf den echten Namen; bei Abbruch löscht `DiskConversionRunner` die Teildatei (steht in `created`).
- **Sicherheit:** Der Ordner je Lauf bekommt eine geschützte ACL nur für den aktuellen Benutzer (wichtig in
  `%ProgramData%`, wo andere Benutzer schreiben dürfen). Direkt vor dem Start prüft `Verify()`, dass jede Junction
  noch eine Junction ist und auf das erwartete Ziel zeigt, sonst Abbruch (`Convert_BridgeChanged`).
- **Aufräumen:** Junctions nur mit `RemoveDirectory` lösen, **nie rekursiv löschen** (sonst wären die Daten dahinter
  weg). Ein Lauf hält eine Sperrdatei `lock` offen; `CleanupLeftovers()` beim App-Start räumt nur Ordner auf, deren
  Sperre frei ist.
- **Test:** `QemuNonAsciiPathTests` wandelt echte 64-MB-Platten (vdi, vmdk) aus/in Ordner mit ar/zh/ja/ru-Namen um,
  dazu eine Gegenprobe ohne Brücke. Läuft nur mit `ISOLARIUM_QEMU_TEST=1` und installiertem qemu-img (nicht in der
  CI). Stolperfalle: Ohne die Variable endet der Test still grün – bei Änderungen bewusst mit Variable laufen lassen.
- **Stolperfalle Perl:** `perl -0pi -e` **ohne** `-CSD -Mutf8`, aber mit `\x{…}`-Zeichen über 255 im Ersetzungstext,
  schreibt die ganze Datei doppelt kodiert (vorhandenes UTF-8 wird als Latin-1 gelesen). Lokal baute das noch, in der CI
  nicht mehr („Newline in constant“). Für Nicht-ASCII-Text immer `perl -CSD -Mutf8` oder das Edit-Werkzeug nehmen.

## UI-Smoke-Test auf englischem Windows, App hing ohne Hyper-V beim Beenden (nach 0.2.4)

- **`scripts\Test-UiSmoke.ps1`** läuft im CI-Job „Release-Trockenlauf“ gegen das fertige Paket (englisches Windows
  Server, Administrator, Hyper-V läuft, keine Sandbox; `shell: powershell` = 5.1 wie lokal). Erwartete Texte kommen aus den
  `.resx` der Sprache, in der die App läuft. Lokal vorher in der **Windows Sandbox** geprüft (frisches Windows ohne
  Hyper-V, Konto nicht in der Gruppe), mit `-Language en`.
  - Rechte-Fenster: Start mit `runas /trustlevel:0x20000` (ohne Administratorrechte). Ist das Konto in
    „Hyper-V-Administratoren“, erscheint es nicht – dann wird der Schritt übersprungen.
  - Ohne Sandbox lehnt „Neues Sandbox-Profil“ bewusst mit einer Meldung ab. Angelegt wird das Profil dann über
    „Vorhandenes Profil hinzufügen“ mit dem **echten** Windows-Dateidialog (der Testzugang `ISOLARIUM_TEST_PICK_FILE`
    gibt es nur im Debug-Build) und mit „Bearbeiten“ geprüft. Feld „Dateiname“ hat die ID 1148; je nach Dialog Edit
    oder ComboBox mit Edit darin – notfalls Pfad tippen, der Fokus steht dort.
  - Annahme korrigiert: Auf dem Runner (windows-latest) **läuft Hyper-V** (Modul und Dienst `vmms`). Der Weg „Modul
    fehlt“ (Hinweis, Hänger beim Beenden, s. u.) ist deshalb nur in der Sandbox geprüft. Für „Modul da, `vmms` läuft
    nicht“ verlangt das Skript einen sichtbaren Hinweis.
  - Fehlerhinweise (`ErrorBanner`) stehen in einer schreibgeschützten TextBox: Text über `ValuePattern`, nicht `Name`.
  - Bildschirmfotos nur vom Bereich der App-Fenster (lokal sonst private Fenster im Bild).
  - Stolperfalle: `„…“` in doppelt angeführten Zeichenketten bricht Windows PowerShell 5.1 (`“` gilt als
    Anführungszeichen) – im Skript `»…«`.
- **Befund dabei (Fehler seit jeher):** Ohne Hyper-V-Modul beendete sich die App nach dem Schließen nie. Speicherabbild
  (`MiniDumpWriteDump` in der Sandbox, Auswertung mit `dotnet-dump` → `clrthreads`, Thread ohne Hintergrund-Bit 0x200):
  `PipelineThread.WorkerProc` von PowerShell. Ursache: `RunspacePool.Open()` scheitert am `ImportPSModule("Hyper-V")`
  (mit `ErrorActionPreference = Stop`), der Runspace hat mit `PSThreadOptions.ReuseThread` aber schon seinen
  **Vordergrund**-Thread gestartet. `Dispose()` auf dem Pool im Zustand „Broken“ beendet ihn **nicht** (geprüft).
  Lösung: `PowerShellRunner.IsModuleInstalled` prüft vorher, ob das Modul in einem Modulordner liegt
  (`System32\WindowsPowerShell\v1.0\Modules` und `PSModulePath`); fehlt es, wird gar kein Pool geöffnet, die Meldung
  bleibt dieselbe (`RunspaceOpenModuleLoadException` → `Error_ModuleMissing`). `OpenOrDispose` als zweite Absicherung.
  Im Unit-Test ist der Thread nicht zuverlässig zu sehen; den Rückfall fängt der UI-Smoke-Test (Beenden ≤ 30 s).
- **Rückfallschutz in der CI (0.2.5):** zweiter UI-Smoke-Lauf mit `-ExpectHyperVModuleMissing`. Dafür wird auf dem
  Wegwerf-Runner der Ordner `System32\WindowsPowerShell\v1.0\Modules\Hyper-V` umbenannt (`takeown` + `icacls` für
  Administratoren, Schutz über `GITHUB_ACTIONS`, nie lokal). Ein eingeschränkter `PSModulePath` reicht nicht:
  `IsModuleInstalled` prüft den System32-Ordner bewusst immer, damit ein verbogener `PSModulePath` nicht fälschlich
  „Hyper-V fehlt“ meldet. Das Skript verlangt dann den Hinweis, Exitcode 0 innerhalb von 30 s und dass kein
  Isolarium-Prozess übrig bleibt. Dass der Test den alten Fehler erkennt, zeigte der Sandbox-Lauf mit dem alten Build.
- **TEST-VM:** `scripts\New-TestVmEnglish.ps1` legt `TEST-Win11-EN` an (Gen 2, Secure Boot, vTPM, 4 CPUs, 8 GB fest
  wegen verschachtelter Virtualisierung, 80 GB dynamisch, Default Switch nur verbunden, MAC-Spoofing), `-Remove` entfernt
  sie samt VHDX. Prüfliste: `docs\Test-Englisches-Windows.md` (Sandbox und innere TEST-VM mit höchstens 1 GB nacheinander).

## Installation für alle Benutzer, stille Installation (0.3.0)

**Aufbau:** Das Setup läuft weiter ohne Administratorrechte (Standard „Nur für mich“). Nur die Arbeit für alle Benutzer
macht eine zweite, erhöhte Instanz desselben Setups (`Verb = runas`, `AllUsersHelper`). Was dem Benutzer gehört,
bleibt in der ersten Instanz: Spracheinstellung der App, Gruppe „Hyper-V-Administratoren“ (SID des Benutzers), Entfernen
der eigenen Installation, Datenordner. Ein erhöhter Prozess mit `HKCU` und `%LOCALAPPDATA%` träfe bei einem
Standardbenutzer mit fremdem Administratorkonto das **falsche** Profil.
- Ordner fest `%ProgramFiles%\Isolarium`, Eintrag unter `HKLM\…\Uninstall\Isolarium` (`UninstallString` mit
  `--all-users`, `QuietUninstallString` mit `--silent`), Verknüpfungen in `CommonPrograms`/`CommonDesktopDirectory`.
- **Befehlszeile des Helfers nur mit festen Aktionen:** `--alle-benutzer installieren [--startmenue] [--desktop]` bzw.
  `--alle-benutzer entfernen`, streng geprüft (genaue Schreibweise, keine Wiederholung, keine Pfade; sonst Code 87).
  Den Ordner bestimmt der Helfer selbst. Das Paket entpackt er aus **seiner eigenen** Exe – er kopiert nichts aus
  Ordnern, die der Benutzer ändern kann. Ohne Administratorrechte: Code 740.
- `Program.Main` statt WPF-Einstieg: Helfer und stille Installation laufen, bevor WPF startet. So lädt der erhöhte
  Prozess keine nativen WPF-Bibliotheken (das Einzeldatei-Setup entpackt sie sonst nach `%TEMP%`), und still geht
  auch ohne Desktop (Softwareverteilung als SYSTEM). `StartupHookSupport=false` im Release.
- **Nie beide Installationen zugleich ändern.** Wechsel auf „für alle“ bietet an, die eigene zu entfernen (Daten
  bleiben; Häkchen standardmäßig an). Gibt es nur die für alle, wird sie aktualisiert („Nur für mich“ gesperrt, mit
  Hinweis). Gibt es beide, arbeiten sie getrennt; die eigene Verknüpfung heißt dann „Isolarium (nur für mich)“
  (`Shortcut_PersonalName`, als Dateiname geprüft: `SafeFileName`). Die Prüfung, ob die eigene noch läuft, kommt **vor**
  der UAC-Abfrage.
- Rechte-Fenster: `Privilege_FolderWritable` nennt jetzt auch „Für alle Benutzer“ als sicheren Weg.

**Laufende Instanzen:** `ProcessService.FindRunning` liest Pfad (`QueryFullProcessImageName` mit
`PROCESS_QUERY_LIMITED_INFORMATION`) und Besitzer (`OpenProcessToken`) aller Isolarium-Prozesse → `NotRunning`,
`CurrentUser`, `OtherUser`, `Unknown`. Ohne Administratorrechte sind Prozesse anderer Benutzer oft nicht lesbar
(`Unknown`): Für „nur für mich“ stört das nicht (der Ordner gehört dem Benutzer), für „für alle“ gilt es vorsichtshalber
als anderer Benutzer. Zweite Absicherung: Dateien zum Schreiben öffnen (`FileShare.ReadWrite | Delete`, drei Versuche)
– ein laufendes Image lässt sich umbenennen, aber nicht zum Schreiben öffnen. Ein Virenscanner, der mit
`FileShare.ReadWrite` liest, gilt nicht als Sperre. Meldung bei anderem Benutzer: Code 11 und Text
„… bei einem anderen angemeldeten Benutzer …“.

**Update ohne halben Zustand:** erst alles nach `.setup-neu` entpacken (Paketeinträge dorthin oder nach `.setup-alt`
werden abgelehnt), dann tauschen: alte Dateien nach `.setup-alt` schieben, neue hineinschieben. Bei jedem Fehler
kommt alles zurück (`FileSwap.Rollback`), auch das alte Manifest; Reste eines abgebrochenen Laufs räumt der nächste
weg. Verknüpfungen: erst die neuen anlegen, dann nur die alten entfernen, die nicht mehr dazugehören.

**Zwei Setups gleichzeitig:** benannter Mutex `Global\Isolarium.Setup` (still: Code 1618, sonst Meldung). Ein Mutex
eines anderen Benutzers ohne Zugriff (`UnauthorizedAccessException`) zählt als belegt.

**Stille Installation:** `--silent` mit `--all-users`, `--no-start-menu-shortcut`, `--no-desktop-shortcut`,
`--language <Code>`, `--log <Datei>`; `--uninstall --silent [--all-users]`. Rückgabecodes (`SetupExitCodes`): 0, 10
läuft, 11 läuft bei anderem Benutzer, 12 nicht installiert, 13 Paket fehlt/defekt, 14 kein Schreibzugriff, 15
ungültiger Ordner, 87 ungültige Argumente, 740 Administratorrechte nötig, 1223 UAC abgelehnt, 1603 sonstiger Fehler,
1618 anderes Setup läuft. Still gibt es keine UAC-Abfrage: `--all-users` braucht schon Administratorrechte und läuft
im selben Prozess. `--language` nur für das eigene Konto (bei `--all-users` Code 87 – der erhöhte Prozess kennt das
Profil des Benutzers nicht); sie gilt wie im Assistenten auch für das Setup selbst (Name der Verknüpfung, Protokoll).
Daten werden still nie gelöscht. Ungültige Argumente landen trotzdem im Protokoll, wenn `--log` zu finden ist.

**Deinstallation aus dem eigenen Ordner (Befund im Sandbox-Test, Fehler seit jeher):** Das installierte
`Isolarium.Setup.exe` läuft auf der Laufzeit der App **aus dem Ordner, den es entfernt**, und lädt Teile davon erst
später nach – WPF z. B. `System.Diagnostics.Tracing` beim Beenden (`ControlsTraceLogger`). Es löschte diese Dateien
vorher, stürzte beim Schließen ab (`FileNotFoundException`, Ereignisprotokoll „.NET Runtime“), still sogar vor dem
Start des verzögerten Löschens (Ordner blieb liegen). Jetzt: Läuft das Deinstallationsprogramm aus dem Ordner, entfernt
es sofort nur Verknüpfungen, Eintrag und Manifest; alle Programmdateien löscht das Skript nach seinem Ende.
- Für alle Benutzer läuft das Skript erhöht und darf deshalb nie als Datei in `%TEMP%` liegen: Windows PowerShell aus
  System32 mit `-EncodedCommand`, wartet bis zu 5 Minuten, bis kein Prozess mehr aus dem Ordner läuft (Fenster ohne
  Administratorrechte und Helfer nutzen dieselben Dateien), und merkt Reste mit `MoveFileEx` für den Neustart vor.
  Die Dateiliste steht in `.setup-entfernen.txt` **im Programmordner** (nur Administratoren können ihn ändern) – mit
  rund 330 Dateien wäre die Befehlszeile (32 767 Zeichen) zu kurz. Das Skript nimmt nur relative Pfade ohne `..`.

**Unsicherer DLL-Suchpfad der erhöhten Instanzen (CWE-427, gemessen, behoben):**
- **Befund:** Direkt erhöht gestartet, lud das Einzeldatei-Setup native Bibliotheken auch aus Ordnern, die dem
  Benutzerkonto gehören. Betroffen in veröffentlichten Versionen: der Gruppen-Helfer in 0.2.0 bis 0.2.5. Gemessen in
  der Windows Sandbox vor und nach der Änderung; Messmethode und Einzelheiten stehen bewusst nicht im Repository
  (keine Anleitung zum Ausnutzen), sondern in den privaten Notizen des Entwicklers.
- Abhilfen innerhalb des Prozesses (`SetDefaultDllDirectories`, `DefaultDllImportSearchPaths`) reichen **nicht**: Ein
  Teil wird von der Laufzeit geladen, bevor eigener Code läuft. Entpacken abschalten geht nicht: WPF braucht seine
  nativen DLLs als Datei. Deshalb muss schon der Prozessstart aus einem geschützten Ordner erfolgen.
- **Lösung `ElevatedSetupLauncher`:** UAC startet Windows PowerShell aus System32 (Arbeitsordner System32) mit festem
  Skript in `-EncodedCommand`. Es legt `C:\Program Files\Isolarium-Setup-<GUID>` mit Rechten nur für Administratoren
  und SYSTEM (ohne Vererbung) an, kopiert das Setup hinein, lässt auch das Entpacken in diesem Ordner stattfinden
  (`DOTNET_BUNDLE_EXTRACT_BASE_DIR`), startet die Kopie mit den festen Argumenten, gibt den Rückgabecode weiter
  (Fehler: 1603) und löscht den Ordner. Gilt für beide Helfer (alle Benutzer, Hyper-V-Gruppe). Kein
  Einzeldatei-Bundle (installiertes Deinstallationsprogramm, Debug) → direkter Start wie bisher.
- **Prüfsumme der Kopie:** Das Setup bildet vor der UAC-Abfrage SHA-256 der eigenen Datei und schreibt sie als Literal
  ins Skript; das Skript vergleicht die Kopie (im gesperrten Ordner, danach unveränderlich) und gibt bei Abweichung 16
  (`SetupFileChanged`) zurück, ohne sie zu starten. Grund: Eine laufende Exe lässt sich zwar nicht überschreiben, aber
  umbenennen und durch eine andere Datei gleichen Namens ersetzen. Test ohne Administratorrechte: `BuildScript` hat
  dafür `stageParent` (Testordner statt Program Files) und `testUserSid` (eigenes Konto zusätzlich in der ACL, sonst
  könnte das Testkonto die Kopie nicht anlegen); als „Setup“ dient eine Kopie von `cmd.exe` mit `/c exit 7`.
- **Hinweis vor der Abfrage:** Weil die UAC-Abfrage „Windows PowerShell“ nennt, steht unter der Zusammenfassung des
  Setups ein Satz dazu (`Install_ElevationNotice`, sichtbar bei „Für alle Benutzer“ oder Häkchen für die Gruppe).
- **Befund nachher:** Der Helfer lädt außer der eigenen Exe im gesperrten Ordner nur noch Module aus `C:\Windows`; der
  Arbeitsordner ist danach weg. Die erhöhte Deinstallation aus Program Files war schon vorher nicht betroffen.
- Folge für die Bedienung: Der UAC-Dialog nennt jetzt „Windows PowerShell“ (Microsoft Windows) statt der Setup-Datei.
- Veröffentlichung: Push, Release 0.3.0 und GitHub Security Advisory am selben Tag, damit die Lücke nicht vor der
  behobenen Version öffentlich beschrieben ist.

**Restrisiken (bewusst):**
- Schadsoftware unter demselben Konto könnte das heruntergeladene Setup vor dem Start austauschen (ein Austausch danach
  fällt durch die Prüfsumme auf). Dafür muss schon Code unter dem Konto laufen; ohne Code-Signatur ist das im UAC-Dialog nicht zu erkennen.
- Die **stille Installation für alle** (`--silent --all-users`) startet ein Administrator bzw. die Softwareverteilung
  direkt erhöht aus ihrem eigenen Ordner; dort gilt die Lücke weiter. Nur aus einem Ordner starten, den nur
  Administratoren ändern können (Softwareverteilung als SYSTEM: `C:\Windows\SystemTemp` bzw. eigener Cache) – steht in
  SECURITY.md und im Handbuch.
- Ist Windows PowerShell gesperrt oder im Constrained Language Mode (WDAC/AppLocker), scheitern die Helfer (1603) –
  gewollt kein Rückfall auf den direkten Start.
- Die echte UAC-Abfrage (Standardbenutzer mit Administratorkonto) gibt es in der Sandbox nicht – Prüfliste für eine VM.

**Für später:** Kostenlose Code-Signierung für Open-Source-Projekte prüfen (z. B. SignPath Foundation): würde
„Unbekannter Herausgeber“ und SmartScreen-Warnungen beseitigen und das Austauschen des Setups erkennbar machen.

**Tests:** Unit-Tests mit Attrappen (`AllUsersSetupTests`, `SetupViewModelTests`: Helfer-Argumente, stille Optionen,
Rückgabecodes, Tausch mit Rückfall, Sperren, Wechsel, UAC abgelehnt). Echt in der Windows Sandbox:
`scripts\Test-SetupSandbox.ps1 -ProbeVersion x.y.z -PreviousVersion <Vorversion>` (lädt die Vorversion mit `gh`, prüft
SHA256; Ablauf in `SetupTest-Sandbox.ps1`, Ergebnis OK/FEHL). Geprüft: Update von 0.2.5, beide Installationsarten,
Wechsel, laufende App (10) und App eines zweiten lokalen TEST-Benutzers (11), zwei Setups (1618), 87, 740, stille
Installation und Deinstallation, keine Absturzmeldung im Ereignisprotokoll.
- **Stolperfallen:** Das Sandbox-Konto läuft erhöht; „Standardbenutzer“ mit `runas /trustlevel:0x20000`. `net user …
  /add` fragt bei Kennwörtern über 14 Zeichen nach (und legt dann nichts an). `Start-Process -Credential` braucht
  `RECHNER\Name`. Isolarium startet sich nach `Start-Process` unter anderer PID neu – zum Beenden nach Namen suchen.
  `wsb exec` gibt keine Ausgabe zurück: in den Ausgabeordner schreiben; Skripte mit Umlauten für Windows PowerShell 5.1
  mit BOM speichern, sonst startet der `LogonCommand` still gar nicht.
