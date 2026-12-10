## Norwegisch, Bokmål (nb)

Verbindliche Begriffe und Regeln für die norwegische Oberfläche (Bokmål, Kultur `nb-NO`) von Isolarium. Grundlage ist
`docs/i18n-glossar.md`; übersetzt wird aus der englischen Fassung (`*.en.resx`), der deutsche Text klärt die Bedeutung.
Die Texte sind maschinell übersetzt und nicht von Muttersprachlern durchgesehen.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Direkte Anrede mit „du“, klein geschrieben („Velg en fil“, „brukerkontoen din“), wie im Microsoft-Styleguide für Norwegisch (Bokmål) und in Windows 11. Kein „De“ (veraltet). Wo es knapper ist, unpersönlich oder im Passiv („Filen ble slettet.“, „VM-en kunne ikke startes.“, „Finner ikke filen.“). Kein „vennligst“ in jeder Meldung. |
| Knöpfe und Menübefehle | Imperativ wie in Windows: „Start“, „Avslutt“, „Slå av“, „Fortsett“, „Koble til“, „Rediger“, „Slett“, „Oppdater“, „Opprett VM“. Überschriften, Reiter und Abschnitte als Substantiv („Oversikt“, „Kontrollpunkter“, „Kontroller“). Laufende Vorgänge im Präsens mit Auslassung („Starter …“, „Kontrollerer …“). Fragen in Dialogen als ganzer Satz („Vil du slette VM-en «{name}»?“) oder mit Infinitiv („Starte likevel?“). |
| Zustände | Zustände einer VM wie im Hyper-V-Manager: „Av“, „Kjører“, „Satt på pause“, „Lagret“; Übergänge im Präsens („Starter“, „Stopper“, „Lagrer“, „Fortsetter“). Sandbox: „Klar“, „Kjører“. |
| Groß-/Kleinschreibung | Nur Satzanfang groß (*sentence case*) bei Knöpfen, Menüs, Überschriften und Beschriftungen. Nach einem Doppelpunkt groß, wenn ein ganzer Satz folgt („Løsning: Fjern oppføringen.“). Produktnamen wie im Original; Sprachnamen klein („tysk“, „engelsk“). |
| Komposita | Zusammensetzungen zusammen schreiben („sandkasseprofil“, „målmappe“, „harddiskfil“, „oppstartsminne“). Mit Abkürzungen, Produktnamen oder Ziffern mit Bindestrich: „VM-en“, „ISO-fil“, „VHDX-filer“, „Hyper-V-eksport“, „Windows-stasjon“, „UAC-forespørsel“. |
| Bestimmtheit und Platzhalter | Bokmål hängt den bestimmten Artikel an („filen“, „profilen“, „VM-en“). Platzhalter mit Namen (`{name}`, `{file}`, `{path}`, `{switch}`) stehen in Anführungszeichen hinter einem Gattungswort oder hinter Doppelpunkt, nie mit angehängter Endung („VM-en «{name}»“, „Filen «{path}»“, „Disk: {details}“). Genitiv-s an Platzhaltern vermeiden („til VM-en «{vm}»“). |
| Anführungszeichen | «…» (Guillemets, norwegischer Standard nach Språkrådet und Microsoft-Styleguide nb). Verschachtelt ‘…’. Gerades `"` nur, wo das Zeichen selbst gemeint ist (Liste unzulässiger Zeichen). Keine Leerzeichen innerhalb der «…». |
| Leerzeichen und Striche | Keine Leerzeichen vor `. , ; : ! ?`. Halbgeviertstrich mit Leerzeichen als Gedankenstrich („Isolarium – manglende tillatelse“). Zahl und Einheit mit Leerzeichen („4 GB“). Prozent mit Leerzeichen („{percent} %“, wie CLDR nb). |
| Auslassung | Abweichend vom StudyScope-Glossar und der norwegischen Typografie wie im Original von Isolarium: „ …“ (Leerzeichen + U+2026), damit Knöpfe in allen Sprachen gleich aussehen („Bla gjennom …“, „Kontrollerer …“). |
| Platzhalter, ICU | Namen und Anzahl der Platzhalter unverändert, Reihenfolge frei. `select`/`plural`-Struktur erhalten, nur die Texte in den Zweigen übersetzen; `#` bleibt. ICU-Quoting `'…'` aus dem Englischen übernehmen. Apostroph sonst nur typografisch ’ (U+2019) – ein gerades ' vor `{ } #` würde den Rest als Literal verschlucken. |
| Einzahl/Mehrzahl (CLDR nb) | Genau die Kategorien `one` und `other`; zusätzliche Fälle aus dem Englischen (`=0`) bleiben. Beispiel: `{count, plural, one {# prosessor} other {# prosessorer}}`. Immer die ganze Phrase in jeden Zweig („# delt mappe med skrivetilgang“ / „# delte mapper med skrivetilgang“). Wo das Englische „a/one“ ausschreibt, „ett/én“ passend zum Genus („ett øyeblikksbilde“, „én differansedisk“). |
| Zahlen, Datum, Größen | Nie im Text festschreiben, nur über Platzhalter (Kultur nb-NO: Dezimalkomma, Tausendertrenner geschütztes Leerzeichen). Einheiten wie im Original („MB“, „GB“). Tage in der Laufzeit „d“. |
| Abkürzungen | z. B. → „f.eks.“ (in Prüfmeldungen) bzw. „for eksempel“ (wo Platz ist), ca./etwa → „ca.“, höchstens → „maksimalt“. |
| Tastenkürzel `_` | Wo das Englische ein `_` hat, genau ein `_` vor einem passenden Buchstaben. Menü „+ Ny“: oberste Ebene „_Virtuell maskin“ (V), „Sand_kasse“ (K), „_Systembilde“ (S); Untermenü VM „_Opprett …“ (O), „_Importer Hyper-V-eksport …“ (I), „Overfør fra _VirtualBox/VMware …“ (V); Sandbox „_Ny profil …“ (N), „Legg til _eksisterende profil (.wsb) …“ (E); Abbild „_Opprett …“ (O), „Legg til _eksisterende bilde …“ (E). „Opprett …“ ohne „ny/nytt“, weil der Eintrag für VM (m.) und Abbild (n.) gilt. |
| Länge | Norwegisch ist etwa so lang wie Englisch, Komposita machen einzelne Wörter lang („sandkasseprofil“, „integreringstjenester“). Knöpfe so kurz wie möglich: „Opprett VM“, „Slett VM“; im Fließtext „virtuell maskin“ ausschreiben. |
| „To fix:“ | „Løsning:“ mit großem Anfang des folgenden Satzes (einheitlich in allen Prüfmeldungen). |
| Häkchen entfernen | „Fjern merket for «…»“ (wie in Windows nb); Häkchen setzen „Merk av for «…»“. |

### Tasten

| Deutsch | Englisch | Norwegisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Skift | |
| Alt | Alt | Alt | |
| Leertaste | Space | Mellomrom | |
| Eingabetaste | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| F5 | F5 | F5 | „Last inn listen på nytt (F5)“ |
| Doppelklick | double-click | dobbeltklikk | Anweisung „dobbeltklikk“ |

### Nicht übersetzt

- Produkt- und Dienstnamen: Isolarium, Hyper-V, Windows, VirtualBox, VMware, QEMU, `qemu-img`, Disk2vhd, Sysinternals Suite, PowerShell, `winget`, `vmconnect`, `Compare-VM`, `Export-VM`, `Convert-VHD`, BitLocker, VirtualBox Guest Additions, VMware Tools, GitHub, PayPal, Ko-fi, Google Pay, Apple Pay, Google Drive, Apache License 2.0. Bei Bedarf mit Bindestrich-Kompositum („PowerShell-modulen“, „Hyper-V-verten“, „VirtualBox-konfigurasjonen“).
- „Default Switch“; „Windows Sandbox“ als Featurename (siehe Tabelle); Gruppen- und Featurenamen in der Form des norwegischen Windows.
- Formate und Kürzel: VHDX, VHD, VDI, VMDK, ISO, OVA, OVF, `.wsb`, `.vmcx`, UEFI, BIOS, TPM, EFI, MBR, GPT, NTFS, exFAT, FAT32, UNC, UAC, vGPU, CPU, VM, ID, IBAN, BIC, SEPA, MB, GB.
- Beschriftungen in Disk2vhd („Use Vhdx“, „Use Volume Shadow Copy“, „VHD File name“, „Create“, „Completed“), der Hyper-V-Exportordner „Virtual Machines“, der VirtualBox-Ordner „Snapshots“, „Snapshot Manager“ in VMware.
- Elementnamen der `.wsb`-Datei („Configuration“, „MemoryInMB“, „HostFolder“, „LogonCommand“, „VirtualSystem“), die Secure-Boot-Vorlagen „Microsoft Windows“, „Microsoft UEFI Certificate Authority“/„Microsoft UEFI CA“.
- Pfade, Befehle, Dateinamen und Kennungen in Platzhaltern; Beispielpfade „C:\Users\WDAGUtilityAccount\Desktop\…“, „D:\Hyper-V“, „\\server\share“.

### Begriffe

| Deutsch | Englisch | Norwegisch | Hinweis |
|---|---|---|---|
| virtuelle Maschine (VM) | virtual machine (VM) | virtuell maskin (VM) | bestimmt „VM-en“, Plural „VM-er“; im Fließtext „virtuell maskin“ ausschreiben, „VM“ auf Knöpfen und in Spalten |
| Checkpoint | checkpoint | kontrollpunkt | Plural kontrollpunkter; wie Hyper-V-Manager nb |
| Checkpoint anwenden | apply checkpoint | bruk kontrollpunkt | Knopf „Bruk“; Tooltip „Tilbakestill VM-en til …“ |
| Sandbox (Eintrag) | sandbox | sandkasse | bestimmt „sandkassen“, Plural sandkasser |
| Windows Sandbox (Feature) | Windows Sandbox | Windows Sandbox | Featurename unverändert – bitte prüfen |
| Sandbox-Profil | sandbox profile | sandkasseprofil | |
| Freigabe (Ordner für die Sandbox) | shared folder | delt mappe | Plural delte mapper; Ordner auf dem Sandbox-Desktop „Delt ressurs“ |
| Startbefehl (nach der Anmeldung) | logon command | påloggingskommando | Beschriftung „Kommando etter pålogging (LogonCommand)“ |
| Systemabbild | system image | systembilde | wie „Opprett et systembilde“ in Windows |
| Abbild (VHDX eines Systems) | image | bilde | Plural bilder; „avbildingsprosessen“ für den Imaging-Prozess |
| Festplatte (virtuelle) | hard disk | harddisk | „virtuell harddisk“ |
| Differenzplatte | differencing disk | differansedisk | Plural differansedisker |
| Snapshot (VirtualBox/VMware) | snapshot | øyeblikksbilde | Plural øyeblikksbilder |
| Volume | volume | volum | Plural volumer |
| Laufwerk | drive | stasjon | optisches Laufwerk „CD/DVD-stasjon“ |
| Netzlaufwerk | network drive | nettverksstasjon | |
| Generation 1/2 | generation | generasjon | „generasjon 1“, „VM av generasjon 2“ |
| Arbeitsspeicher | memory | minne | |
| Arbeitsspeicher beim Start | startup memory | oppstartsminne | |
| dynamischer Arbeitsspeicher | dynamic memory | dynamisk minne | „Bruk dynamisk minne“ |
| Prozessor | processor | prosessor | „logiske prosessorer“ |
| Sicherer Start | Secure Boot | sikker oppstart | Beschriftung „Sikker oppstart“ |
| virtueller Switch | virtual switch | virtuell svitsj | „Default Switch“ bleibt |
| Netzwerkkarte | network adapter | nettverkskort | |
| Integrationsdienste | integration services | integreringstjenester | |
| Hyper-V-Administratoren (Gruppe) | Hyper-V Administrators | Hyper-V-administratorer | Gruppenname wie im norwegischen Windows – bitte prüfen |
| Starten | start | start | Status „Starter …“ |
| Herunterfahren | shut down | avslutt | Status „Avslutter …“ |
| Ausschalten | turn off | slå av | Status „Slår av …“ |
| Anhalten | pause | pause | Tooltip „Sett VM-en på pause“, Status „Setter på pause …“ |
| Fortsetzen | resume | fortsett | Status „Fortsetter …“ |
| Verbinden (Konsole) | connect | koble til | |
| Aktualisieren | refresh | oppdater | |
| Laufzeit | uptime | oppetid | |
| Übersicht | overview | oversikt | |
| Übernahme (aus VirtualBox/VMware) | adopt | overfør / overføring | Menü „Overfør fra _VirtualBox/VMware …“ |
| Import (Hyper-V-Export) | import | importer | „Importer Hyper-V-eksport“ |
| Umwandlung | conversion | konvertering | Verb „konverter“, Knopf „Konverter og opprett VM …“ |
| Prüfung | check | kontroll | Plural kontroller; Knopf „Kontroller på nytt“ |
| Schreibzugriff / nur lesbar | write access / read-only | skrivetilgang / skrivebeskyttet | Häkchen „Skrivetilgang“ |
| Zwischenablage | clipboard | utklippstavle | |
| Isolarium unterstützen | Support Isolarium | Støtt Isolarium | |
| Überweisung | bank transfer | bankoverføring | |
| Übersetzungsfehler melden | Report a translation error | Rapporter oversettelsesfeil | |

Weitere feste Formen:

| Deutsch | Englisch | Norwegisch | Hinweis |
|---|---|---|---|
| Neu | New | Ny | Knopf „+ Ny“ |
| Bearbeiten | Edit | Rediger | auch in Meldungen („under «Rediger»“) |
| Löschen / Entfernen (Eintrag) | Delete / Remove entry | Slett / Fjern oppføring | |
| Erneut prüfen | Check again | Kontroller på nytt | |
| Beenden (Sandbox) | Stop | Stopp | |
| Anwendung beenden | Exit | Avslutt | gleiche Form wie „Herunterfahren“ – bitte prüfen |
| Gruppenrichtlinie | Group Policy | gruppepolicy | „IT-avdelingen“ für „IT department“ |
| Windows-Features aktivieren oder deaktivieren | Turn Windows features on or off | Slå Windows-funksjoner på eller av | bitte prüfen |
| Hyper-V-Verwaltungstools | Hyper-V Management Tools | Hyper-V-administrasjonsverktøy | bitte prüfen |
| Hyper-V-Manager | Hyper-V Manager | Hyper-V-behandling | bitte prüfen |
| Datei-Explorer | File Explorer | Filutforsker | |
| Papierkorb | Recycle Bin | papirkurv | |
| Ordner auswählen (Windows-Dialog) | Select Folder | Velg mappe | bitte prüfen |
| UAC-Abfrage | UAC prompt | UAC-forespørsel | |
| Firmware | firmware | fastvare | |
| Gastbetriebssystem | guest operating system | gjesteoperativsystem | |
| Kein Netzwerk | No network | Ingen nettverk | |
| Ohne Installationsmedium | No installation media | Uten installasjonsmedium | |
| Fehler / Warnung / Info | Error / Warning / Info | Feil / Advarsel / Info | Plural feil / advarsler |
