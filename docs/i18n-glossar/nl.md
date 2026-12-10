## Niederländisch (nl)

Gilt für alle `*.nl.resx` (neutrale Sprachkennung `nl`, Zielvarietät Niederlande). Ausgangstext ist die **englische**
`.resx`; bei Zweifeln entscheidet die deutsche Bedeutung. Begriffe folgen dem Grundglossar
([`../i18n-glossar.md`](../i18n-glossar.md)), dem Microsoft-Styleguide für Niederländisch und Hyper-V/Windows 11 auf
Niederländisch. Die Texte sind maschinell übersetzt und nicht von Muttersprachlern durchgesehen.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Durchgehend informell **„je/jij/jouw“** (nie „u/uw“), wie Microsoft nl. „je“ als Normalform, „jij/jouw“ nur bei Betonung („met jouw rechten“). Kein „alsjeblieft“ in jeder Meldung: „Selecteer …“ statt „Selecteer alsjeblieft …“. |
| Knöpfe und Menüs | **Infinitiv** (Microsoft-Konvention nl): „Opslaan“, „Annuleren“, „VM maken“, „Controlepunt toepassen“. In Hinweisen und Meldungen Imperativ in Je-Form: „Kies een andere naam.“, „Stop eerst de sandbox.“ Fehlermeldungen „… kan niet worden …“ („De VM kan niet worden gestart.“). |
| Groß-/Kleinschreibung | *Zinshoofdletter* (wie englisches Sentence case): nur das erste Wort und Eigennamen groß – „Nieuwe virtuele machine“, „Opnieuw controleren“. Nach Doppelpunkt klein weiter. „cd/dvd“ klein, am Satzanfang „Cd/dvd“. |
| Anführungszeichen | Typografisch “…” (wie Microsoft nl), verschachtelt ‘…’. Keine „…“ und keine »…«. Gerades `"` nur, wo das Zeichen selbst gemeint ist (Liste unzulässiger Zeichen in Namen). |
| Auslassung | Wie im Original „ …“ (U+2026 mit Leerzeichen davor): „Bladeren …“, „Starten …“. |
| Platzhalter | Dieselben Namen wie im Original (`{name}`, `{count}`), Reihenfolge darf sich ändern. ICU-Strukturen (`plural`, `select`) bleiben erhalten, übersetzt wird nur der Text in den Zweigen; `#` bleibt. |
| Apostroph | Nur typografisch **’** (U+2019): VM’s, CPU’s, programma’s, submenu’s, Hyper-V-beheerprogramma’s. Nie das gerade `'` – vor `{` `}` `#` macht es den Rest zum ICU-Literal. |
| Mehrzahl (CLDR) | Genau **one / other** (kein `many`/`few`); `one` gilt nur für 1: `{count, plural, one {# schijf} other {# schijven}}`. Zusätzliche Fälle wie `=0` aus dem Englischen bleiben. Für „ein“ ohne Zahl „Eén“ (am Satzanfang mit Akzent). |
| Zusammenschreibung | Komposita zusammen oder mit Bindestrich, nicht getrennt wie im Englischen: „sandboxprofiel“, „systeemimage“, „opstartgeheugen“, „Hyper-V-export“, „VHDX-bestand“, „Windows-station“, „UAC-venster“. Bindestrich nach Abkürzungen und Eigennamen, Dateiendungen mit Bindestrich: „.vhdx-bestand“. |
| Zahlen, Datum, Größen | Nie im Text, nur über Platzhalter (Kultur nl-NL: Dezimalkomma, Tausenderpunkt). Prozent ohne Leerzeichen („{percent}%“). |
| Tastenkürzel `_` | Genau ein `_` wie im Englischen, innerhalb eines Menüs verschiedene Buchstaben. Menü „+ Nieuw“: _Virtuele machine / _Sandbox / Systeem_image; VM: _Nieuw maken … / Hyper-V-export _importeren … / Overnemen uit _VirtualBox/VMware …; Sandbox: _Nieuw profiel … / _Bestaand profiel toevoegen (.wsb) …; Systeemimage: _Nieuw maken … / _Bestaande image toevoegen …. |
| Länge | Niederländisch läuft ca. 20–30 % länger als Englisch; in Knöpfen die kürzeste gängige Form („Toch starten“, „Pad kopiëren“, „Item verwijderen“). |
| Meldungsmuster „To fix:“ | „Oplossing:“ und danach Imperativ („Oplossing: vink “Schrijftoegang” uit.“). |

### Tasten

| Deutsch | Englisch | Niederländisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | spatiebalk | |
| Eingabetaste | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| F5 | F5 | F5 | „De lijst opnieuw laden (F5)“ |
| Doppelklick | double-click | dubbelklikken / dubbelklik | |

### Nicht übersetzt

- Produkt- und Dienstnamen: Isolarium, Hyper-V, Windows, Windows Sandbox, VirtualBox, VMware, QEMU, `qemu-img`, Disk2vhd,
  Sysinternals Suite, PowerShell, `winget`, `vmconnect`, `Compare-VM`, `Export-VM`, `Convert-VHD`, BitLocker, GitHub,
  PayPal, Ko-fi, Google Pay, Apple Pay, Apache License 2.0, VMware Tools, VirtualBox Guest Additions.
- „Default Switch“, Sicherer-Start-Vorlagen „Microsoft Windows“ und „Microsoft UEFI Certificate Authority“, Ordnername
  „Virtual Machines“, „Snapshots“, Element „Configuration“, Einträge wie `MemoryInMB`, `HostFolder`, `LogonCommand`,
  `VirtualSystem`.
- Formate und Kürzel: VHDX, VHD, VDI, VMDK, ISO, OVA, OVF, `.wsb`, `.vmcx`, UEFI, BIOS, TPM, NTFS, FAT32, exFAT, vGPU,
  EFI, MBR, GPT, UNC, UAC, IBAN, BIC, SEPA, MB, GB.
- Beschriftungen in Disk2vhd („Use Vhdx“, „Use Volume Shadow Copy“, „VHD File name“, „Create“, „Completed“) und im
  VMware-Snapshot Manager – die Programme sind nur englisch.
- Pfade, Befehle, Dateinamen, Kennungen in Platzhaltern.

### Begriffe

| Deutsch | Englisch | Niederländisch | Hinweis |
|---|---|---|---|
| virtuelle Maschine (VM) | virtual machine (VM) | virtuele machine (VM) | de VM, Mehrzahl „VM’s“; Pronomen „hij/hem“ |
| Checkpoint | checkpoint | controlepunt | het controlepunt, Mehrzahl „controlepunten“ (wie Hyper-V nl) |
| Checkpoint anwenden | apply checkpoint | controlepunt toepassen | Knopf kurz „Toepassen“ |
| Sandbox (Eintrag) | sandbox | sandbox | de sandbox, Mehrzahl „sandboxes“ |
| Windows Sandbox (Feature) | Windows Sandbox | Windows Sandbox | Name bleibt; „Windows Sandbox-configuratie“ |
| Sandbox-Profil | sandbox profile | sandboxprofiel | het profiel |
| Freigabe (Ordner für die Sandbox) | shared folder | gedeelde map | de map, Mehrzahl „gedeelde mappen“ |
| Startbefehl (nach der Anmeldung) | logon command | aanmeldopdracht | de opdracht; „Opdracht na aanmelding“ |
| Systemabbild | system image | systeemimage | de image |
| Abbild (VHDX eines Systems) | image | image | de image, Mehrzahl „images“; Pronomen „hij/hem“; „imageproces“, „imagebestand“ |
| Festplatte (virtuelle) | hard disk | harde schijf | de schijf, Mehrzahl „harde schijven“; bei der Übernahme kurz „schijf“ |
| Differenzplatte | differencing disk | differentiërende schijf | |
| Snapshot (VirtualBox/VMware) | snapshot | momentopname | Mehrzahl „momentopnamen“; Ordnername „Snapshots“ bleibt |
| Volume | volume | volume | het volume, Mehrzahl „volumes“ |
| Laufwerk | drive | station | het station; „stationsletter“, „USB-station“, „cd/dvd-station“ |
| Netzlaufwerk | network drive | netwerkstation | „toegewezen netwerkstation“ (mapped) |
| Generation 1/2 | generation | generatie | Spalte kurz „Gen.“ |
| Arbeitsspeicher | memory | geheugen | het geheugen |
| Arbeitsspeicher beim Start | startup memory | opstartgeheugen | |
| dynamischer Arbeitsspeicher | dynamic memory | dynamisch geheugen | |
| Prozessor | processor | processor | Mehrzahl „processors“ |
| Sicherer Start | Secure Boot | beveiligd opstarten | klein im Satz, „Beveiligd opstarten“ als Feldname |
| virtueller Switch | virtual switch | virtuele switch | de switch, Mehrzahl „switches“ |
| Netzwerkkarte | network adapter | netwerkadapter | |
| Integrationsdienste | integration services | integratieservices | |
| Hyper-V-Administratoren (Gruppe) | Hyper-V Administrators | Hyper-V-administrators | Gruppenname wie in Windows nl (bitte prüfen) |
| Starten | start | starten | Status „Actief“ (Running), „Wordt gestart“ |
| Herunterfahren | shut down | afsluiten | |
| Ausschalten | turn off | uitschakelen | |
| Anhalten | pause | onderbreken | Status „Onderbroken“ |
| Fortsetzen | resume | hervatten | |
| Verbinden (Konsole) | connect | verbinden | |
| Aktualisieren | refresh | vernieuwen | |
| Laufzeit | uptime | actieve tijd | |
| Übersicht | overview | overzicht | |
| Übernahme (aus VirtualBox/VMware) | adopt | overnemen / overname | „Overnemen uit VirtualBox/VMware“ |
| Import (Hyper-V-Export) | import | importeren | „Hyper-V-export importeren“ |
| Umwandlung | conversion | conversie | Verb „converteren“ |
| Prüfung | check | controle | Mehrzahl „controles“; Knopf „Opnieuw controleren“ |
| Schreibzugriff / nur lesbar | write access / read-only | schrijftoegang / alleen-lezen | |
| Zwischenablage | clipboard | klembord | |
| Isolarium unterstützen | Support Isolarium | Isolarium steunen | |
| Überweisung | bank transfer | bankoverschrijving | |
| Übersetzungsfehler melden | Report a translation error | Vertaalfout melden | |

### Weitere Begriffe

| Deutsch | Englisch | Niederländisch | Hinweis |
|---|---|---|---|
| Eintrag (Liste) | entry | item | „Item verwijderen“ (nur aus der Liste) |
| Löschen | delete | verwijderen | auch „Entfernen“; Unterschied über Objekt („Item verwijderen“ ↔ „Imagebestand verwijderen“) |
| endgültig löschen | permanently delete | definitief verwijderen | |
| Papierkorb | Recycle Bin | Prullenbak | wie Windows nl |
| Speicherort | location | locatie | „standaardlocatie“ |
| Zielordner | destination/target folder | doelmap | |
| Gastbetriebssystem | guest operating system | gastbesturingssysteem | |
| Gruppenrichtlinie | Group Policy | Groepsbeleid | |
| Explorer | File Explorer | Verkenner | |
| Windows-Features aktivieren oder deaktivieren | Turn Windows features on or off | Windows-onderdelen in- of uitschakelen | bitte prüfen |
| Hyper-V-Verwaltungstools | Hyper-V Management Tools | Hyper-V-beheerprogramma’s | bitte prüfen |
| Hyper-V-Manager | Hyper-V Manager | Hyper-V-beheer | |
| Benutzerkontensteuerung | UAC prompt | UAC-venster | |
| Systemsteuerung › BitLocker-Laufwerkverschlüsselung | Control Panel › BitLocker Drive Encryption | Configuratiescherm › BitLocker-stationsversleuteling | |
| Signatur | signature | handtekening | „ondertekend door“ |
| Administrator | administrator | administrator | „administratorrechten“ |
| So beheben: | To fix: | Oplossing: | |
| Werkzeugleiste | toolbar | werkbalk | |
| Verwendungszweck | payment reference | omschrijving | |
