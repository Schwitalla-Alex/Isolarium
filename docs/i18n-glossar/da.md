## Dänisch (da)

Verbindliche Begriffe und Regeln für die dänische Oberfläche von Isolarium (da-DK). Grundlage ist
`docs/i18n-glossar.md`; übersetzt wird aus der englischen Fassung (`*.en.resx`), der deutsche Text klärt die Bedeutung.
Die Texte sind maschinell übersetzt und nicht von Muttersprachlern durchgesehen.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Direkte Anrede mit „du“, klein geschrieben („Vælg en fil“, „din brugerkonto“), wie im Microsoft-Styleguide für Dänisch und in Windows 11. Kein „De“. Wo es knapper ist, unpersönlich oder im Passiv („VM’en kunne ikke startes.“, „Filen slettes permanent.“). Kein „venligst“ in jeder Meldung – die englischen „Please …“ werden zum einfachen Imperativ („Angiv et navn.“). |
| Knöpfe und Menübefehle | Imperativ wie in Windows 11 und im Hyper-V-Manager: „Start“, „Luk“, „Sluk“, „Sæt på pause“, „Genoptag“, „Opret forbindelse“, „Rediger“, „Slet“, „Opdater“, „Opret VM“. Akzent nur wie bei Microsoft („Importér“, „Kopiér“, „Kontrollér“, „Konvertér“, „Rapportér“, „Markér“), sonst ohne („Rediger“, „Installer“, „Annuller“, „Registrer“). Überschriften, Reiter und Abschnitte als Substantiv („Oversigt“, „Kontrolpunkter“, „Kontroller“), laufende Vorgänge im Präsens („Starter …“, „Kontrollerer …“). Fragen in Dialogen: „Vil du slette VM’en »{name}«?“. |
| Zustände | Zustände einer VM als Partizip bzw. Präsens wie im Hyper-V-Manager („Slukket“, „Kører“, „Sat på pause“, „Gemt“), Übergänge im Präsens („Starter“, „Stopper“, „Gemmer“, „Sætter på pause“, „Genoptager“). Sandbox-Zustände „Klar“, „Kører“. |
| Groß-/Kleinschreibung | Nur Satzanfang groß (*sentence case*) bei Knöpfen, Menüs, Überschriften und Beschriftungen. Sprachen klein („tysk“, „engelsk“). Produkt- und Featurenamen wie im Original („Windows Sandbox“). Nach Doppelpunkt groß, wenn ein vollständiger Satz folgt („Løsning: Fjern posten.“), sonst klein („Standard: fra.“). „it-afdeling“, „cd/dvd“ klein nach Dansk Sprognævn; als Beschriftung am Anfang „Cd/dvd“. |
| Komposita | Zusammenschreiben („sandkasseprofil“, „starthukommelse“, „destinationsmappe“, „logonkommando“). Mit Abkürzungen, Produktnamen oder Ziffern mit Bindestrich: „VM-navn“, „VHDX-fil“, „ISO-fil“, „Hyper-V-eksport“, „Disk2vhd-sti“, „UAC-prompt“. |
| Bestimmtheit und Platzhalter | Dänisch hängt den bestimmten Artikel an („filen“, „profilen“). An Kürzel mit Apostroph: „VM’en“, „VM’ens“, Plural „VM’er“, „CPU’er“ (immer typografisches ’). Platzhalter mit Namen (`{name}`, `{file}`, `{path}`, `{switch}`) stehen in Anführungszeichen mit Gattungswort davor („filen »{path}«“, „VM’en »{name}«“) oder hinter Doppelpunkt, nie mit angehängter Endung oder Genitiv-s. Größen ohne Mehrzahlauswahl ebenso über Doppelpunkt („Ledigt: {free}, kræves ca.: {required}“). |
| Anführungszeichen | **»…«** (U+00BB/U+00AB), dänischer Buchstandard, wie in StudyScope. Verschachtelt ’…’ (U+2019). Gerades `"` nur, wo das Zeichen selbst gemeint ist (Liste unzulässiger Zeichen). |
| Leerzeichen und Striche | Keine Leerzeichen vor `. , ; : ! ?`. Halbgeviertstrich mit Leerzeichen als Gedankenstrich („Isolarium – manglende tilladelse“). Prozent mit geschütztem Leerzeichen (U+00A0): „{percent} %“ (CLDR da). |
| Auslassung | Abweichend von StudyScope wie im Original von Isolarium: „ …“ (Leerzeichen + U+2026), damit Knöpfe in allen Sprachen gleich aussehen („Gennemse …“, „Kontrollerer …“). |
| Platzhalter, ICU | Namen und Anzahl der Platzhalter unverändert, Reihenfolge frei. `select`/`plural`-Struktur erhalten, nur die Texte in den Zweigen übersetzen; `#` bleibt. ICU-Quoting `'…'` aus dem Englischen übernehmen. Apostroph sonst nur typografisch ’ (U+2019) – ein gerades ' vor `{ } #` würde den Rest als Literal verschlucken. |
| Einzahl/Mehrzahl (CLDR da) | Genau `one` und `other`; zusätzliche Fälle aus dem Englischen (`=0`) bleiben. Beispiel: `{count, plural, one {# processor} other {# processorer}}`, `{count, plural, one {# delt mappe} other {# delte mapper}}`. Adjektive richten sich nach der Zahl („delt“/„delte“) – immer die ganze Phrase in jeden Zweig schreiben. „fejl“ ist im Plural gleich („# fejl“). |
| Zahlen, Datum, Größen | Nie im Text festschreiben, nur über Platzhalter (Kultur da-DK: Dezimalkomma, Tausenderpunkt). Einheiten wie im Original („MB“, „GB“). „{days} d. {time}“ für die Laufzeit. |
| Abkürzungen | z. B. → „f.eks.“, ca./etwa → „ca.“, höchstens → „højst“, mindestens → „mindst“. Lieber ausschreiben, wo Platz ist. |
| Tastenkürzel `_` | Wo das Englische ein `_` hat, genau ein `_` vor einem passenden Buchstaben. Menü „+ Ny“: oberste Ebene „_Virtuel maskine“ (V), „_Sandkasse“ (S), „System_billede“ (B); Untermenü VM „_Opret ny …“ (O), „_Importér Hyper-V-eksport …“ (I), „Overfør fra _VirtualBox/VMware …“ (V); Sandbox „_Ny profil …“ (N), „Tilføj _eksisterende profil (.wsb) …“ (E); Abbild „_Opret ny …“ (O), „Tilføj _eksisterende billede …“ (E). |
| Länge | Dänisch ist etwa so lang wie Englisch, Fließtext oft 5–15 % länger, einzelne Knöpfe deutlich länger („Opret forbindelse“, „Sæt på pause“). Knöpfe so kurz wie möglich: „Opret VM“, „Slet VM“; im Fließtext „virtuel maskine“ ausschreiben, sonst „VM’en“. |
| „To fix:“ | „Løsning:“ (einheitlich in allen Prüfmeldungen, danach Großschreibung). |
| Häkchen entfernen | „fjern markeringen i »…«“ (wie Microsoft „Fjern markeringen i afkrydsningsfeltet“). |

### Tasten

| Deutsch | Englisch | Dänisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Skift | |
| Alt | Alt | Alt | |
| Leertaste | Space | Mellemrum | |
| Eingabetaste | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| F5 | F5 | F5 | „Genindlæs listen (F5)“ |
| Doppelklick | double-click | dobbeltklik | Anweisung „dobbeltklik på …“ |

### Nicht übersetzt

- Produkt- und Dienstnamen: Isolarium, Hyper-V, Windows, Windows Sandbox, VirtualBox, VMware, QEMU, `qemu-img`, Disk2vhd, Sysinternals Suite, PowerShell, `winget`, `vmconnect`, `Compare-VM`, `Export-VM`, `Convert-VHD`, BitLocker, GitHub, PayPal, Ko-fi, Google Pay, Apple Pay, Google Drive, Apache License 2.0, VMware Tools, VirtualBox Guest Additions, Snapshot Manager. Bei Bedarf mit Gattungswort („PowerShell-modulet“, „den indbyggede PowerShell“, „med winget“).
- „Default Switch“; Gruppen- und Featurenamen in der Form des dänischen Windows (siehe Tabelle).
- Formate und Kürzel: VHDX, VHD, VDI, VMDK, ISO, OVA, OVF, `.wsb`, `.vmcx`, UEFI, BIOS, TPM, EFI, MBR, GPT, NTFS, exFAT, FAT32, UNC, UAC, vGPU, CPU, VM, IBAN, BIC, SEPA, MB, GB, WinRE.
- Beschriftungen in Disk2vhd („Use Vhdx“, „Use Volume Shadow Copy“, „VHD File name“, „Create“, „Completed“), der Hyper-V-Exportordner „Virtual Machines“, der VirtualBox-Ordner „Snapshots“.
- Elementnamen der `.wsb`-Datei („Configuration“, „MemoryInMB“, „HostFolder“, „LogonCommand“), die Secure-Boot-Vorlagen „Microsoft Windows“, „Microsoft UEFI Certificate Authority“/„Microsoft UEFI CA“.
- Pfade, Befehle, Dateinamen und Kennungen in Platzhaltern; Beispielpfad „C:\Users\WDAGUtilityAccount\Desktop\…“.
- Ersatzname im Screenshot-Modus (`Identity_PlaceholderUser`): „Bruger“.

### Begriffe

| Deutsch | Englisch | Dänisch | Hinweis |
|---|---|---|---|
| virtuelle Maschine (VM) | virtual machine (VM) | virtuel maskine (VM) | Plural virtuelle maskiner; „VM“ mit Endung „VM’en“, „VM’er“ |
| Checkpoint | checkpoint | kontrolpunkt | Neutrum („kontrolpunktet“), Plural kontrolpunkter; wie Hyper-V-Manager da |
| Checkpoint anwenden | apply checkpoint | anvend kontrolpunkt | Knopf „Anvend“; Tooltip „Gendan VM’en til …“ |
| Sandbox (Eintrag) | sandbox | sandkasse | Utrum („sandkassen“), Plural sandkasser |
| Windows Sandbox (Feature) | Windows Sandbox | Windows Sandbox | Featurename bleibt wie im dänischen Windows – bitte prüfen |
| Sandbox-Profil | sandbox profile | sandkasseprofil | |
| Freigabe (Ordner für die Sandbox) | shared folder | delt mappe | Plural delte mapper; Ordner auf dem Sandbox-Desktop „Delt mappe“ |
| Startbefehl (nach der Anmeldung) | logon command | logonkommando | Beschriftung „Kommando efter logon (LogonCommand)“ |
| Systemabbild | system image | systembillede | wie „Opret et systembillede“ in Windows |
| Abbild (VHDX eines Systems) | image | billede | Plural billeder; „afbildningsproces“ für den Imaging-Prozess |
| Festplatte (virtuelle) | hard disk | harddisk | „virtuel harddisk“, Plural harddiske |
| Differenzplatte | differencing disk | differentierende disk | Plural differentierende diske |
| Snapshot (VirtualBox/VMware) | snapshot | snapshot | Plural snapshots |
| Volume | volume | diskenhed | Plural diskenheder (wie Datenträgerverwaltung da) |
| Laufwerk | drive | drev | Plural drev; optisches Laufwerk „cd/dvd-drev“ |
| Netzlaufwerk | network drive | netværksdrev | |
| Generation 1/2 | generation | generation | „generation 1“, „VM af generation 2“ |
| Arbeitsspeicher | memory | hukommelse | |
| Arbeitsspeicher beim Start | startup memory | starthukommelse | |
| dynamischer Arbeitsspeicher | dynamic memory | dynamisk hukommelse | „Brug dynamisk hukommelse“ |
| Prozessor | processor | processor | „logiske processorer“ |
| Sicherer Start | Secure Boot | sikker start | Beschriftung „Sikker start“ |
| virtueller Switch | virtual switch | virtuel switch | Plural virtuelle switches; „Default Switch“ bleibt |
| Netzwerkkarte | network adapter | netværkskort | Neutrum, Plural netværkskort |
| Integrationsdienste | integration services | integrationstjenester | |
| Hyper-V-Administratoren (Gruppe) | Hyper-V Administrators | Hyper-V-administratorer | Gruppenname wie im dänischen Windows – bitte prüfen |
| Starten | start | start | Status „Starter …“ |
| Herunterfahren | shut down | luk | Status „Lukker …“ |
| Ausschalten | turn off | sluk | Status „Slukker …“ |
| Anhalten | pause | sæt på pause | Status „Sætter på pause …“, Zustand „Sat på pause“ |
| Fortsetzen | resume | genoptag | Status „Genoptager …“ |
| Verbinden (Konsole) | connect | opret forbindelse | |
| Aktualisieren | refresh | opdater | |
| Laufzeit | uptime | oppetid | |
| Übersicht | overview | oversigt | |
| Übernahme (aus VirtualBox/VMware) | adopt | overfør / overførsel | Menü „Overfør fra _VirtualBox/VMware …“ |
| Import (Hyper-V-Export) | import | importér | „Importér Hyper-V-eksport“ |
| Umwandlung | conversion | konvertering | Verb „konvertér“, Knopf „Konvertér og opret VM …“ |
| Prüfung | check | kontrol | Plural kontroller; Knopf „Kontrollér igen“ |
| Schreibzugriff / nur lesbar | write access / read-only | skriveadgang / skrivebeskyttet | Häkchen „Skriveadgang“ |
| Zwischenablage | clipboard | udklipsholder | |
| Isolarium unterstützen | Support Isolarium | Støt Isolarium | |
| Überweisung | bank transfer | bankoverførsel | |
| Übersetzungsfehler melden | Report a translation error | Rapportér en oversættelsesfejl | |

Weitere feste Formen:

| Deutsch | Englisch | Dänisch | Hinweis |
|---|---|---|---|
| Neu | New | Ny | Knopf „+ Ny“ |
| Bearbeiten | Edit | Rediger | auch in Meldungen („under »Rediger«“) |
| Löschen / Entfernen (Eintrag) | Delete / Remove entry | Slet / Fjern post | |
| Erneut prüfen | Check again | Kontrollér igen | |
| Beenden (Sandbox) | Stop | Stop | |
| Abbrechen | Cancel | Annuller | |
| Durchsuchen | Browse | Gennemse | „Gennemse …“ |
| Gruppenrichtlinie | Group Policy | Gruppepolitik | „it-afdeling“ für „IT department“ |
| Windows-Features aktivieren oder deaktivieren | Turn Windows features on or off | Slå Windows-funktioner til eller fra | bitte prüfen |
| Hyper-V-Verwaltungstools | Hyper-V Management Tools | Hyper-V-administrationsværktøjer | bitte prüfen |
| Hyper-V-Manager | Hyper-V Manager | Hyper-V-styring | bitte prüfen |
| Datei-Explorer | File Explorer | Stifinder | |
| Papierkorb | Recycle Bin | Papirkurv | ohne Artikel („flyttes ikke til Papirkurv“) |
| Systemsteuerung | Control Panel | Kontrolpanel | „Kontrolpanel › BitLocker-drevkryptering“ |
| Windows-Einstellungen | Windows Settings | Indstillinger i Windows | |
| UAC-Abfrage | UAC prompt | UAC-prompt | |
| Firmware | firmware | firmware | |
| Gastbetriebssystem | guest operating system | gæsteoperativsystem | |
| Kein Netzwerk | No network | Intet netværk | |
| Ohne Installationsmedium | No installation media | Intet installationsmedie | |
| Fehler / Warnung / Info | Error / Warning / Info | Fejl / Advarsel / Oplysninger | Plural fejl (unverändert) / advarsler |
