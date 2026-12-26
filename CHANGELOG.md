# Änderungen

Hier steht, was sich in den einzelnen Versionen von Isolarium geändert hat. Fertige Versionen gibt es unter [Releases](https://github.com/Schwitalla-Alex/Isolarium/releases).

<!-- Der Abschnitt einer Version beginnt mit „## [x.y.z] – JJJJ-MM-TT“ und reicht bis zum nächsten „## [“.
     Neue Änderungen sammeln sich unter „## [Unveröffentlicht]“; beim Release wird daraus der Abschnitt der Version.
     Gliederung: „### Neu“, „### Geändert“, „### Sicherheit“, „### Behoben“, darüber ein Satz und eine kurze englische Zusammenfassung.
     Der Workflow „Release“ übernimmt den Abschnitt der Version als Text des GitHub-Releases. -->

## [Unveröffentlicht]

## [0.3.0] – 2026-12-26

Neue Installationsart „Für alle Benutzer“ nach `C:\Program Files`, stille Installation für IT-Abteilungen, Update ohne halben Zustand und eine Sicherheitskorrektur im Setup (betrifft 0.2.0 bis 0.2.5).

*English summary:* **New:** the setup can install Isolarium for all users into `C:\Program Files\Isolarium`, where only administrators can change the program files; silent installation for IT departments (`--silent` with `--all-users`, shortcut, language and log options, `--uninstall --silent`) with documented exit codes. **Changed:** updates unpack the new version completely before swapping files and restore the old version if the swap fails; update and uninstall change nothing while Isolarium is still running, also in another signed-in account. **Security:** uncontrolled search path (CWE-427) in the elevated setup step that adds the account to “Hyper-V Administrators” (affects 0.2.0–0.2.5): an attacker who could already write files as the user could have gained administrator rights once the UAC prompt was approved. Elevated setup steps now run from a copy in a folder only administrators can change, after a SHA-256 check; the UAC prompt therefore names Windows PowerShell. **Fixed:** the uninstaller could crash on exit.

### Neu
- **Für alle Benutzer installieren:** Das Setup bietet neben „Nur für mich“ (Standard, ohne Administratorrechte) die
  Installation für alle Benutzer nach `C:\Program Files\Isolarium` an – nur Administratoren können die
  Programmdateien dort ändern. Windows fragt dafür einmal nach Administratorrechten; Einträge unter „Apps“ und im
  Startmenü gelten dann für alle. Eine vorhandene Installation „nur für mich“ entfernt das Setup auf Wunsch
  (Einstellungen und Sandbox-Profile bleiben). Update und Deinstallation erkennen die Installationsart selbst.
- **Stille Installation für IT-Abteilungen:** `--silent` mit `--all-users`, `--no-start-menu-shortcut`,
  `--no-desktop-shortcut`, `--language` und `--log`, auch `--uninstall --silent`; Ergebnis als Rückgabecode.

### Geändert
- **Update ohne halben Zustand:** Das Setup entpackt die neue Version erst vollständig und tauscht dann die Dateien;
  scheitert der Tausch, ist die alte Version unverändert wieder da.
- **Läuft Isolarium noch** – auch bei einem anderen angemeldeten Benutzer –, ändern Update und Deinstallation nichts
  und sagen, woran es liegt. Zwei Setups gleichzeitig sind nicht mehr möglich.
- Der Hinweis im Rechte-Fenster nennt jetzt auch die Installation für alle Benutzer als sicheren Weg.

### Sicherheit
- **Unsicherer DLL-Suchpfad im Setup (CWE-427, betrifft 0.2.0 bis 0.2.5):** Der Schritt mit Administratorrechten,
  der das eigene Konto in die Gruppe „Hyper-V-Administratoren“ aufnimmt, lief aus Ordnern, die das Benutzerkonto
  ändern kann. Konnte ein Angreifer dort bereits Dateien ablegen (zum Beispiel Schadsoftware unter demselben Konto),
  hätte er nach Bestätigung der Abfrage Code mit Administratorrechten ausführen können. Jetzt startet
  Windows PowerShell aus System32 eine Kopie des Setups in einem Ordner, den nur Administratoren ändern können, und
  prüft vorher deren SHA-256-Prüfsumme; das gilt auch für die neue Installation für alle Benutzer. Die Abfrage der
  Benutzerkontensteuerung nennt deshalb „Windows PowerShell“; das Setup weist vorher darauf hin.

### Behoben
- **Deinstallation:** Das Deinstallationsprogramm konnte beim Schließen abstürzen, weil es Teile der .NET-Laufzeit
  schon gelöscht hatte, die es noch brauchte. Die Programmdateien werden jetzt erst nach seinem Ende entfernt.

## [0.2.5] – 2026-12-18

Fehlerbehebungen: Isolarium beendet sich ohne Hyper-V wieder sauber; Übernahme aus und in Ordner mit arabischen, chinesischen, japanischen oder kyrillischen Namen; flüssigere Handbücher in elf Sprachen.

*English summary:* **Fixed:** On Windows without Hyper-V (no Hyper-V PowerShell module), Isolarium kept running invisibly in the background after its window was closed – it now exits immediately. Importing from VirtualBox/VMware failed when the source or destination folder contained characters qemu-img cannot read (e.g. Arabic, Chinese, Japanese or Cyrillic names); such paths are now passed through temporary links with plain names that only the current user can access and that are removed afterwards. **Changed:** the Finnish, Greek, Czech, Slovak, Polish, Hungarian, Croatian, Slovenian, Russian, Ukrainian and Bulgarian manuals read more smoothly – button, menu and field names now come with a word such as “button” or “menu”, so they stay exactly as in the app while the sentence remains grammatical.

### Geändert
- **Handbücher in Finnisch, Griechisch, Tschechisch, Slowakisch, Polnisch, Ungarisch, Kroatisch, Slowenisch,
  Russisch, Ukrainisch und Bulgarisch** flüssiger: Namen von Knöpfen, Menüs und Feldern stehen mit Bezugswort („Schaltfläche
  **Weiter**“), damit sie unverändert wie in der App bleiben und der Satz trotzdem grammatisch stimmt.

### Behoben
- **Ohne Hyper-V** (z. B. Windows ohne aktivierte Hyper-V-Verwaltungstools) lief Isolarium nach dem Schließen
  unsichtbar im Hintergrund weiter. Die App beendet sich jetzt sofort.
- **Übernahme von VirtualBox/VMware** scheiterte, wenn Quell- oder Zielordner Zeichen enthielt, die qemu-img nicht
  lesen kann (z. B. arabische, chinesische, japanische oder kyrillische Namen). Isolarium übergibt solche Pfade jetzt
  über temporäre Verknüpfungen mit einfachen Namen, die nur für den eigenen Benutzer zugänglich sind und danach
  wieder entfernt werden.

## [0.2.4] – 2026-12-18

Benutzerhandbuch in 20 weiteren Sprachen (jetzt 25); Speichereinheiten wie in Windows je Sprache; Handbücher mit Silbentrennung und ohne Umbrüche zwischen Zahl und Einheit oder im Code.

*English summary:* **User manual in 20 more languages** – French, Spanish, Italian, Portuguese (Portugal), Dutch, Polish, Swedish, Danish, Norwegian (Bokmål), Finnish, Czech, Slovak, Hungarian, Romanian, Greek, Bulgarian, Croatian, Slovenian, Ukrainian and Russian (`Isolarium-Manual-<language>.pdf`): machine translated, with the English screenshots (the red numbers help to match them) and the English term in brackets in the lists. Fixed: storage units as Windows shows them in each language (French “Mo”/“Go”, Finnish “Mt”/“Gt”, Bulgarian, Ukrainian and Russian “МБ”/“ГБ”, Arabic written out) in the app and the manuals; in the manuals a number never breaks away from its unit and code never breaks across lines; French figure captions with a narrow space before the colon. Changed: all manuals hyphenate long words (except Finnish, Arabic, Chinese and Japanese).

### Neu
- **Benutzerhandbuch auf Französisch, Spanisch, Italienisch, Portugiesisch (Portugal), Niederländisch, Polnisch, Schwedisch, Dänisch,
  Norwegisch (Bokmål), Finnisch, Tschechisch, Slowakisch, Ungarisch, Rumänisch, Griechisch, Bulgarisch, Kroatisch,
  Slowenisch, Ukrainisch und Russisch** (`Isolarium-Manual-fr.pdf`, `-es`, `-it`, `-pt`, `-nl`, `-pl`, `-sv`, `-da`, `-nb`,
  `-fi`, `-cs`, `-sk`, `-hu`, `-ro`, `-el`, `-bg`, `-hr`, `-sl`, `-uk`, `-ru`): maschinell übersetzt, mit Hinweis und Link zum Melden
  besserer Übersetzungen. Die Bilder zeigen die englische Oberfläche; die roten Nummern helfen beim Zuordnen, und in den
  Listen dazu steht beim ersten Begriff der englische Text in Klammern. Menünamen genau wie in der App,
  Anführungszeichen und Datum wie in der Sprache üblich, Französisch mit schmalem Leerzeichen vor : ; ! ?, Polnisch
  ohne einzelne Buchstaben am Zeilenende.

### Behoben
- **Speichereinheiten wie in Windows:** Französisch zeigt jetzt „Mo“, „Go“, „To“, Finnisch „Mt“, „Gt“, „Tt“,
  Bulgarisch, Ukrainisch und Russisch „МБ“, „ГБ“, „ТБ“, Arabisch die ausgeschriebenen Einheiten – in Größenangaben,
  Feldbeschriftungen wie „Mémoire (Mo)“ und Meldungen; alle anderen Sprachen weiter „MB“, „GB“, „TB“. Die Handbücher
  verwenden dieselben Einheiten.
- **Handbücher – Umbrüche:** Zahl und Einheit stehen immer auf derselben Zeile (vorher z. B. „4“ / „GB“), und Code im
  Text bricht nie um (vorher z. B. „Isolarium-<“ / „Version>-Setup.exe“ oder Pfade nach einem „\“). Beim Erzeugen prüft
  das Skript beides.
- **Französisches Handbuch:** Bildunterschriften mit schmalem Leerzeichen vor dem Doppelpunkt („Figure 1 : …“); „points
  de restauration“ wie in Windows statt „points de sauvegarde“; die Frage in den FAQ lautet „Isolarium existe-t-il aussi
  en français ?“ (vorher „… en anglais ?“).

### Geändert
- **Benutzerhandbücher mit Silbentrennung:** Alle Handbücher trennen jetzt lange Wörter am Zeilenende (Trennmuster der
  Sprache aus den offiziellen LibreOffice-Wörterbüchern) und bleiben linksbündig; Überschriften, Befehle, Pfade und
  Produktnamen wie Disk2vhd werden nie getrennt. Arabisch, Chinesisch und Japanisch bleiben ohne Trennung.

## [0.2.3] – 2026-12-18

Benutzerhandbuch auf Arabisch, Chinesisch und Japanisch; Pfade immer links nach rechts und in der Mitte gekürzt; Korrekturen der chinesischen Oberfläche und der Handbücher.

*English summary:* **User manual in Arabic, Chinese (Simplified) and Japanese** (`Isolarium-Manual-ar.pdf`, `Isolarium-Manual-zh.pdf`, `Isolarium-Manual-ja.pdf`): machine translated, with their own screenshots; Arabic right to left. Paths, commands and code can be copied unchanged from PDF, `.docx` and `.odt` in all manuals. Fixed: long paths are always shown left to right and shortened in the middle (full path as tooltip) – in the Arabic interface they were cut off at the start; the “Type” column of the overview fits the longest type name of every language; Chinese interface uses “代” for generation and “帐户” for user accounts as in Windows; the “Support Isolarium” menu item shows a single heart icon; table rows in the manuals no longer split across pages.

### Neu
- **Arabisches Benutzerhandbuch** (`Isolarium-Manual-ar.pdf`): maschinell übersetzt, mit Hinweis und Link zum Melden besserer Übersetzungen, rechts nach links (Absätze, Tabellen, Listen, Inhaltsverzeichnis, Fußzeile) und mit eigenen Bildern der arabischen Oberfläche. Pfade, Befehle und Code stehen links nach rechts und lassen sich unverändert kopieren; Menünamen genau wie in der App, Datum mit denselben Monatsnamen wie die App.
- **Chinesisches und japanisches Benutzerhandbuch** (`Isolarium-Manual-zh.pdf`, `Isolarium-Manual-ja.pdf`): maschinell übersetzt, mit eigenen Bildern der Oberfläche, Schrift Microsoft YaHei bzw. Yu Gothic, ohne Kursivschrift, vollbreite Satzzeichen und Datum wie „2026年12月18日“. Windows-Begriffe (SmartScreen, Einstellungen, Terminal, „Alle extrahieren“, Windows-Features, Benutzerkontensteuerung) wie im Windows der Sprache.

### Behoben
- **Lange Pfade, arabische Oberfläche:** Im Sandbox-Profil wurden lange Freigabepfade am Anfang abgeschnitten („C:“ fehlte). Pfade stehen jetzt in allen Sprachen immer links nach rechts in einer Zeile und werden bei Platzmangel in der Mitte gekürzt („C:\…\Projekte\Bericht“), notfalls am Ende – der Anfang bleibt immer sichtbar. Der vollständige Pfad erscheint als Tooltip (Profilfenster, Sandbox-Details, Neue VM, Übernahme).
- **Pfade mit arabischen Ordnernamen:** Folgten zwei arabische Ordner direkt aufeinander (`C:\مجلد\ملف`), tauschten sie in der Anzeige die Plätze, obwohl der Pfad links nach rechts steht; jetzt bleibt die Reihenfolge.
- **Übersicht, Spalte „Typ“:** Die Spalte ist jetzt mindestens so breit wie der längste Typname der Sprache samt Abstand; vorher stieß z. B. japanisch „サンドボックス“ ohne Abstand an den Namen.
- **Chinesische Oberfläche:** „Generation“ heißt wie in Hyper-V „代“ (Spalte, Feld, „第 2 代“) statt „代数“ (Algebra); Benutzerkonten wie in Windows „帐户“ statt „账户“ (z. B. „用户帐户控制“); Bank- und PayPal-Konto bleiben „账户“.
- **Hilfemenü „Isolarium unterstützen“:** Nur noch das rote Herzsymbol; das zusätzliche Textherz „❤“ erschien je nach Sprache und Schrift grau oder farbig.
- **Arabisches Handbuch:** Code im Text (z. B. `.vdi`, `.vmdk`) steht nicht mehr mit vertauschtem Punkt da; die Tabelle der Downloads ohne verrutschte Klammer; die SmartScreen-Meldung überall gleich.
- **Chinesisches und japanisches Handbuch:** Keine doppelt gelesenen Zeichen mehr an fetten Begriffen („使用使用动态内存“), Begriffe dort in Anführungszeichen; SmartScreen-Meldung einheitlich; ja „概要“ einheitlich; zh „台湾、香港“ neutral wie im Original.
- **Handbuch – Tabellen:** Eine Tabellenzeile wird nicht mehr über zwei Seiten geteilt; bisher konnte oben auf der nächsten Seite eine leere Zeile unter der wiederholten Kopfzeile stehen.
- **Screenshot-Modus, arabische Oberfläche:** Der Standardordner für virtuelle Festplatten wurde nicht durch den neutralen Ordner ersetzt, wenn ihm eine Richtungsmarke folgte.
- **Handbuch – Pfade und Befehle kopieren:** In den bearbeitbaren Fassungen (`.docx`, `.odt`) steckten unsichtbare Zeichen in Pfaden, Befehlen und „Hyper-V“ (Hilfen für den Zeilenumbruch). Ein kopierter Pfad wie `%LOCALAPPDATA%\Isolarium` funktionierte dann nicht im Explorer oder in PowerShell. Jetzt lassen sich Code, Pfade und Befehle aus PDF, `.docx` und `.odt` unverändert kopieren; Befehle wie `Get-FileHash` brechen in der PDF nicht mehr am Bindestrich um. Beim Erzeugen prüft das Skript das für jedes Handbuch.
- **Handbuch – Schriften:** Der japanische Sprachname im Kapitel „Sprachen“ erschien in der chinesischen Form der Zeichen; jetzt in Yu Gothic. Fehlt eine Schrift der Vorlage, bricht die Erzeugung ab.
- **Systemabbild:** Wer den Zielordner änderte, während die Prüfung des vorigen Werts noch lief, konnte das Ergebnis der alten Prüfung sehen – etwa „Zielordner fehlt“ für einen halb eingegebenen Pfad –, und „Starten“ blieb bis zur nächsten Eingabe gesperrt. Jetzt zählt immer nur die neueste Prüfung.

## [0.2.2] – 2026-12-16

Englisches Benutzerhandbuch, Handbuch-Dateien ohne Versionsnummer, Sprachmenü bleibt im Fenster; Zahl und Einheit brechen nicht mehr um.

*English summary:* **English user manual.** The user manual is now also available in English, with its own screenshots of the English interface: `Isolarium-Manual-en.pdf` (German: `Isolarium-Manual-de.pdf`). The PDF names no longer contain the version, so `releases/latest/download/Isolarium-Manual-en.pdf` always points to the newest manual; the editable `.docx` and `.odt` files of all languages are in `Isolarium-Manual-<version>-docx-odt.zip`. Figure captions are numbered. Changed: the language menu stays inside the window (scrolls if needed); screenshot mode shows fixed time, date and version, no Mica backdrop, neutral Hyper-V default folders, and masks user paths in the setup too. Fixed: numbers and units (“4.0 GB”) no longer break across lines in any language; the English interface consistently uses “Migrate” (VirtualBox/VMware) and US spelling “canceled”.

### Neu
- **Englisches Benutzerhandbuch:** dasselbe Handbuch wie auf Deutsch, von Hand übersetzt, mit eigenen Bildern der englischen Oberfläche (auch Setup und Rechte-Hinweis). Menüs, Knöpfe und Felder heißen genau wie in der englischen Oberfläche; ein Test vergleicht das mit den Texten der App.

### Geändert
- **Dateinamen des Handbuchs:** je Sprache `Isolarium-Manual-<Sprache>.pdf` ohne Versionsnummer – der Link `releases/latest/download/Isolarium-Manual-en.pdf` (bzw. `-de.pdf`) zeigt so immer auf die neueste Fassung. Die bearbeitbaren Fassungen (`.docx` für Word, `.odt` für LibreOffice) aller Sprachen liegen zusammen in `Isolarium-Manual-<Version>-docx-odt.zip`.
- **Handbuch:** Bildunterschriften sind nummeriert („Abbildung 3:“ bzw. „Figure 3:“); Titelblatt, Datum, Inhaltsverzeichnis, Seitenzahlen sowie Silbentrennung und Rechtschreibprüfung richten sich nach der Sprache des Handbuchs.
- **Screenshot-Modus** (`--screenshot`): Uhrzeit, Datum und Versionsnummer sind fest (2. März 2026, 9:30 Uhr, Version „x.y.z“), und die Fenster haben einen festen Hintergrund statt Mica, durch den das Hintergrundbild des Desktops schien. So bleiben die Bilder des Handbuchs von Version zu Version gleich, wenn sich die Oberfläche nicht ändert. Setup und Deinstallation zeigen die festen Werte mit der Umgebungsvariablen `ISOLARIUM_SCREENSHOT=1`. „Wie System (…)“ im Sprachmenü nennt im Screenshot-Modus die Sprache des Laufs (`ISOLARIUM_UI_CULTURE`) statt der Windows-Sprache des Rechners.
- **Sprachmenü:** bleibt im Fenster – höchstens so hoch wie der Platz über dem Knopf (mit Bildlaufleiste), rechtsbündig am Knopf; die gewählte Sprache ist beim Öffnen sichtbar. Bisher ragte es mit allen Sprachen über die Titelleiste und den Fensterrand hinaus.

### Behoben
- **Zahl und Einheit** (z. B. „4,0 GB“) brechen in keiner Sprache mehr um: Zwischen beiden steht ein geschütztes Leerzeichen. Bisher konnte etwa „(Start 4,0“ am Zeilenende und „GB)“ in der nächsten Zeile stehen.
- **Englische Oberfläche:** einheitlich US-Schreibung „canceled“ statt teils „cancelled“ (Systemabbild, Übernahme, Setup).
- **Englische Oberfläche:** einheitlich „Migrate“ für die Übernahme aus VirtualBox/VMware – das Menü hieß „Adopt from VirtualBox/VMware …“, das Fenster aber „Migrate a VM …“. Handbuch und Glossar entsprechend.
- **Screenshot-Modus:** Auch Setup und Deinstallation zeigen Pfade im Benutzerprofil mit dem Platzhalter („C:\Users\User\…“) – in der Windows Sandbox stand dort bisher „WDAGUtilityAccount“. Die Standardordner von Hyper-V erscheinen neutral als „C:\Hyper-V\Virtual Hard Disks“ bzw. „C:\Hyper-V\Virtual Machines“ statt der Ordner des Rechners; Eingabefelder behalten intern den echten Ordner.
- **Handbuch:** Pfade brechen nur noch nach einem „\“ um (nicht mehr nach „C:“ oder „%LOCALAPPDATA%“), „Hyper-V“ nie am Bindestrich, und nach Tabellen steht Abstand zum nächsten Absatz. Die FAQ nennt die Zahl der Sprachen eindeutig (25 statt „23 weitere“).

## [0.2.1] – 2026-12-14

Eigenes App-Symbol und ein deutsches Benutzerhandbuch mit Bildern; der Screenshot-Modus maskiert jetzt auch nachträglich erscheinende Listeneinträge.

*English summary:* **App icon and user manual.** Isolarium has its own icon (a cube with a shield) for the app, the setup, shortcuts and Settings › Apps. New German user manual with screenshots, attached to the release as `Isolarium-Handbuch-0.2.1-de.pdf` (also as `.docx` for Word and `.odt` for LibreOffice): installation, first start and permissions, virtual machines, checkpoints, Windows Sandbox, system image, VirtualBox/VMware import, languages, uninstalling, troubleshooting, FAQ and glossary. Fixed: screenshot mode (`--screenshot`) now also masks list entries that appear after a window has loaded (e.g. sandbox shares in the details pane) and names for screen readers; buttons with an icon and text (“Check again”, “Windows 11 defaults”, the checkpoint buttons …) now have names for screen readers.

### Neu
- **App-Symbol:** Isolarium hat ein eigenes Symbol (Würfel mit Schild) – für App und Setup, in allen Fenstern, in der Taskleiste, in den Verknüpfungen und unter „Einstellungen“ › „Apps“. Die Datei enthält alle Größen von 16 bis 256 Pixel, die kleinen nachgeschärft.
- **Benutzerhandbuch** (Deutsch) am Release als `Isolarium-Handbuch-<Version>-de.pdf`, `.docx` und `.odt`: Installation, erster Start und Rechte, VMs und Checkpoints, Windows Sandbox, Systemabbild, Übernahme aus VirtualBox/VMware, Sprachen, Deinstallation, Fehlerbehebung, häufige Fragen und Glossar – mit Bildern der Oberfläche.

### Behoben
- **Screenshot-Modus:** Listeneinträge, die erst nach dem Laden eines Fensters erscheinen (z. B. die Freigaben im Detailbereich einer Sandbox), zeigten den echten Profilpfad. Jetzt werden sie maskiert, ebenso die Namen für Bildschirmleser.
- **Bildschirmleser:** Knöpfe mit Symbol und Text – „Erneut prüfen“ (Systemabbild, Übernahme), „Vorgaben für Windows 11“, „Importieren“, die Checkpoint-Knöpfe u. a. – hatten keinen Namen.

## [0.2.0] – 2026-12-14

Installationsprogramm mit Systemprüfung, Update und Deinstallation; mit Administratorrechten läuft beim Systemabbild nichts mehr aus dem Programmordner; Übernahme meldet nicht löschbare Dateien.

*English summary:* **Installer and security improvements.** New `Isolarium-0.2.0-Setup.exe` (also as `Isolarium-Setup.exe`): installs Isolarium for your user account without administrator rights, checks Windows edition, Hyper-V, Windows Sandbox and membership in “Hyper-V Administrators” (and can add your account to that group), supports updates that keep your settings and uninstalls via Settings › Apps – in 25 languages. The system image no longer runs Isolarium's own files elevated: only Windows PowerShell from System32 runs with a fixed script that verifies and starts Disk2vhd. If Isolarium is in a folder writable without administrator rights, the startup dialog recommends joining “Hyper-V Administrators” instead of restarting as administrator. Fixed: the VirtualBox/VMware import no longer reports leftover files it could not delete as deleted. The portable ZIP is still available. **Using 0.1.0 as a ZIP?** Install the setup and then delete the old ZIP folder – your settings and sandbox profiles are kept.

### Neu
- **Installationsprogramm** `Isolarium-<Version>-Setup.exe` (auch als `Isolarium-Setup.exe`) zusätzlich zur ZIP: installiert ohne Administratorrechte für das eigene Benutzerkonto nach `%LOCALAPPDATA%\Programs\Isolarium`, mit Verknüpfungen und Eintrag unter „Einstellungen“ › „Apps“. In 25 Sprachen, vorbelegt nach der Windows-Sprache; die gewählte Sprache übernimmt die App bei einer Neuinstallation.
- **Systemprüfung im Setup:** Windows-Edition, Hyper-V, Windows Sandbox mit `wsb.exe` und Mitgliedschaft in „Hyper-V-Administratoren“ – nur Hinweise, die Installation ist immer möglich. Auf Wunsch nimmt das Setup das eigene Konto in die Gruppe auf (eine UAC-Abfrage).
- **Update** über die installierte Version; Einstellungen und Sandbox-Profile bleiben.
- **Deinstallation** über „Apps“: Daten unter `%LOCALAPPDATA%\Isolarium` nur nach Häkchen und Rückfrage löschen; virtuelle Festplatten und VM-Dateien werden nie gelöscht, Hyper-V wird nie angefasst.

### Geändert
- ZIP und Setup enthalten jetzt LICENSE, NOTICE und THIRD-PARTY-NOTICES.md.
- **Systemabbild sicherer:** Mit Administratorrechten läuft nur noch die Windows PowerShell aus System32 mit einem festen Skript (Signaturprüfung, Start und Abbruch von Disk2vhd) – nicht mehr `Isolarium.exe` und keine Datei aus dem Programmordner. Kann der Hilfsprozess seinen Zustand nicht melden, zeigt die App das an und nennt das Protokoll.
- **Fehlende Hyper-V-Rechte beim Start:** Liegt Isolarium in einem Ordner, den Programme ohne Administratorrechte ändern können (z. B. Installation für das eigene Konto), empfiehlt der Hinweis zuerst die Gruppe „Hyper-V-Administratoren“ und bietet „Als Administrator neu starten“ nicht mehr als Standard an.

### Behoben
- Übernahme aus VirtualBox/VMware: Ließen sich unvollständige Zieldateien nach Abbruch oder Fehler nicht löschen, meldete die App sie trotzdem als gelöscht. Jetzt nennt sie die Dateien, die von Hand entfernt werden müssen.

## [0.1.0] – 2026-12-11

Erste öffentliche Fassung: Hyper-V-VMs, Windows Sandbox, Systemabbilder und die Übernahme aus VirtualBox/VMware in einer Oberfläche – in 25 Sprachen.

*English summary:* **First public version.** One overview list for Hyper-V VMs, Windows Sandbox profiles and system images; creating, controlling and deleting VMs; checkpoints; importing Hyper-V exports and VMs from VirtualBox/VMware; sandbox profiles as `.wsb` files with a pre-start check; VHDX system images of the running Windows with Disk2vhd; readable error messages and a privilege check at startup. The user interface is available in 25 languages (German and English complete; the other 23 machine-translated with a glossary and not yet reviewed by native speakers), including Arabic with right-to-left layout. A Help menu offers “About Isolarium”, “Report a translation error” and “Support Isolarium”. Download the ZIP, extract it and run `Isolarium.exe` – no .NET installation needed.

### Neu
- **Übersicht:** eine Liste mit VMs, Sandbox-Profilen und Systemabbildern, Filter nach Typ, Details und Checkpoint-Baum des gewählten Eintrags, Aktualisierung alle 3 Sekunden (F5 von Hand). Bei schmalem Fenster weichen weniger wichtige Spalten, die Werte stehen weiter in den Details.
- **Neue VM:** Name, Speicherort, Generation, Arbeitsspeicher, Prozessoren, Festplatte, Netzwerk, ISO, Secure Boot, TPM und automatische Checkpoints – mit sofortiger Prüfung aller Eingaben und Windows-11-Vorgaben auf Knopfdruck.
- **VM-Aktionen:** Starten, Herunterfahren, Ausschalten, Anhalten, Fortsetzen, Verbinden und Löschen (Festplatten nur nach ausdrücklichem Häkchen).
- **Checkpoints:** anzeigen, erstellen, anwenden und löschen.
- **Import:** Hyper-V-Exporte (Kopie mit neuer ID oder Registrieren an Ort und Stelle) sowie VMs aus VirtualBox und VMware mit Prüfliste und Umwandlung der Platten in VHDX (qemu-img optional).
- **Windows Sandbox:** Profile als `.wsb`-Dateien mit Ordnern, Laufwerken, Netzwerk, Speicher und weiteren Einstellungen; Prüfung vor dem Start; Anzeige und Beenden der laufenden Sandbox in der Statusleiste.
- **Systemabbild:** VHDX-Kopie des laufenden Windows mit Sysinternals Disk2vhd (Signaturprüfung, Vorprüfungen, Fortschritt); VM daraus ohne Netzwerk.
- **25 Sprachen:** Deutsch, Englisch, Französisch, Spanisch, Italienisch, Portugiesisch, Niederländisch, Polnisch, Schwedisch, Dänisch, Norwegisch (Bokmål), Finnisch, Tschechisch, Slowakisch, Ungarisch, Rumänisch, Griechisch, Bulgarisch, Kroatisch, Slowenisch, Ukrainisch, Russisch, Arabisch (von rechts nach links), Chinesisch (vereinfacht) und Japanisch. Umschalten über den Sprachknopf in der Statusleiste, wirkt sofort; Zahlen, Größen, Datum und Uhrzeit folgen der Sprache. Außer Deutsch und Englisch sind die Sprachen maschinell mit einem Glossar je Sprache übersetzt und noch nicht von Muttersprachlern durchgesehen. Hyper-V-Fehler werden auf Windows in jeder Sprache erkannt.
- **Menü „Hilfe“:** „Über Isolarium“ (Version mit Commit-Kennung, Lizenz, Quellcode, Kontakt), „Übersetzungsfehler melden“ (öffnet ein vorausgefülltes GitHub-Issue) und „Isolarium unterstützen ❤“ (PayPal, Ko-fi, Überweisung, Karte / Google Pay / Apple Pay).
- **Verständliche Fehlermeldungen** mit Details zum Kopieren und **Rechteprüfung beim Start**; ohne Hyper-V (z. B. in der Windows Sandbox) meldet die Übersicht, dass das Hyper-V-PowerShell-Modul fehlt.
- **Screenshot-Modus** (`--screenshot`): ersetzt Benutzer-, Rechner-, Domänen- und Servernamen in der ganzen Oberfläche durch Platzhalter.
- Helles und dunkles Windows-Design.
- **Download als ZIP** (self-contained für Windows x64): entpacken und `Isolarium.exe` starten, eine .NET-Installation ist nicht nötig.
