## Kroatisch (hr)

Verbindliche Begriffe und Regeln für die kroatische Oberfläche von Isolarium. Grundlage ist `docs/i18n-glossar.md`;
übersetzt wird aus der englischen Fassung (`*.en.resx`), der deutsche Text klärt die Bedeutung. Die Texte sind
maschinell übersetzt und nicht von Muttersprachlern durchgesehen.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Wie im Microsoft-Styleguide für Kroatisch und in Windows 11: Meldungen und Anweisungen in der 2. Person Plural als höfliche Anrede („Odaberite datoteku.“, „Unesite naziv.“), Pronomen klein („vaš korisnički račun“) – Großschreibung „Vi/Vaš“ nicht in Software. Pronomen nur wo nötig; wo es geht, unpersönlich („Virtualni stroj nije moguće pokrenuti.“, „Otkazano.“). |
| Knöpfe und Menübefehle | Kurzform wie in Windows/Hyper-V (Imperativ 2. Person Singular): „Pokreni“, „Isključi“, „Ugasi“, „Pauziraj“, „Nastavi“, „Poveži“, „Uredi“, „Izbriši“, „Osvježi“, „Stvori VM“. Kein Infinitiv auf Knöpfen. Überschriften, Reiter und Abschnitte als Substantiv („Pregled“, „Kontrolne točke“, „Provjere“), laufende Vorgänge als Verbalsubstantiv („Pokretanje …“, „Provjera …“). Fragen in Dialogen mit Infinitiv („Ipak pokrenuti?“) oder „Želite li …?“. Tooltips beschreiben die Aktion ebenfalls im Imperativ Singular („Izbriši odabranu kontrolnu točku“). |
| Geschlechtsneutralität | Vergangenheitsformen mit Bezug auf den Benutzer vermeiden; unpersönlich oder passiv („Spremljeno.“, „Datoteka je izbrisana.“, „Ništa nije pokrenuto.“). Die Ich-Form des Entwicklers im Spendentext („bit ću zahvalan“) ist bewusst maskulin. |
| Zustände | Zustände einer VM und einer Sandbox neutral (Neutrum, passt zu Stroj und Sandbox): „Isključeno“, „Pokrenuto“, „Pauzirano“, „Spremljeno“, „Spremno“; Übergänge als Verbalsubstantiv („Pokretanje“, „Zaustavljanje“, „Nastavljanje“). |
| Fälle bei Platzhaltern | Kroatisch dekliniert. Namen (`{name}`, `{file}`, `{path}`, `{folder}`, `{what}`, `{device}`) nur in Nominativ-Stellung: Gattungswort + Anführungszeichen („datoteka „{file}““, „mapa „{folder}““, „virtualni stroj „{name}““), Doppelpunkt („Diskovi: {count}“, „Kopiraj u međuspremnik: {label}“), Klammer („Pristup za pisanje ({what})“) oder `{what}: dijeljenje nije moguće jer …`. Größen ohne Mehrzahlauswahl ebenso über Doppelpunkt („Slobodno: {free}, potrebno pribl. {required}“). Produktnamen nicht deklinieren, bei Bedarf mit Gattungswort („u programu VirtualBox“, „sustav Hyper-V“, „značajka Windows Sandbox“, „pomoću alata winget“). |
| Groß-/Kleinschreibung | Satzanfangs-Großschreibung für Knöpfe, Menüs, Überschriften und Beschriftungen. Groß nur Satzanfang, Eigen- und Produktnamen; Windows-Namen wie „Koš za smeće“, „Upravitelj za Hyper-V“, „Eksplorer za datoteke“ wie im kroatischen Windows. „internet“ im Fließtext klein, als alleinstehende Beschriftung „Internet“. |
| Anführungszeichen | „…“ (U+201E unten, U+201C oben) nach Hrvatski pravopis; verschachtelt ‚…‘. Gerades `"` nur, wo das Zeichen selbst gemeint ist (Liste unzulässiger Zeichen). |
| Leerzeichen und Striche | Keine Leerzeichen vor `. , ; : ! ?`. Halbgeviertstrich mit Leerzeichen als Gedankenstrich („Isolarium – nedostaje dozvola“). Prozent mit Leerzeichen („{percent} %“, CLDR hr). Zahl und Einheit mit Leerzeichen („{mb} MB“). |
| Auslassung | Abweichend von der StudyScope-Regel und der kroatischen Typografie wie im Original von Isolarium: „ …“ (Leerzeichen + U+2026), damit Knöpfe in allen Sprachen gleich aussehen („Pregledaj …“, „Provjera …“). |
| Platzhalter, ICU | Namen und Anzahl der Platzhalter unverändert, Reihenfolge frei. `select`/`plural`-Struktur erhalten, nur die Texte in den Zweigen übersetzen; `#` bleibt. ICU-Quoting `'…'` aus dem Englischen übernehmen. Apostroph sonst nur typografisch ’ (U+2019). |
| Einzahl/Mehrzahl (CLDR hr) | Genau `one`/`few`/`other`; zusätzliche Fälle aus dem Englischen (`=0`) bleiben. `one` = Endziffer 1 außer 11 („1 disk“, „21 disk“), `few` = Endziffer 2–4 außer 12–14 („3 diska“, „23 diska“), `other` = Rest inkl. 0, 5–20, 11–14 („5 diskova“, „12 diskova“). Weil `one` auch 21, 31 … umfasst, steht auch dort `#` statt „ein/eine“ („# zajednička mapa“). Verben und Adjektive richten sich nach der Zahl („# zajednička mapa nema put“, „# zajedničke mape nemaju put“, „# zajedničkih mapa nema put“) – immer die ganze Phrase in jede Kategorie schreiben. |
| Zahlen, Datum, Größen | Nie im Text festschreiben, nur über Platzhalter (Kultur hr-HR: Dezimalkomma, Tausendertrenner Punkt). Einheiten wie im Original („MB“, „GB“). |
| Abkürzungen | z. B. → „npr.“, ca./etwa → „pribl.“, d. h. → „tj.“, höchstens → „najviše“. „uklj./isklj.“ nur in knappen Statusangaben. |
| Tastenkürzel `_` | Wo das Englische ein `_` hat, genau ein `_` vor einem passenden Buchstaben. Menü „+ Novo“: oberste Ebene „_Virtualni stroj“ (V), „_Sandbox“ (S), „Sl_ika sustava“ (I); Untermenü VM „_Stvori od početka …“ (S), „_Uvezi izvoz Hyper-V …“ (U), „Preuzmi iz _VirtualBox/VMware …“ (V); Sandbox „_Novi profil …“ (N), „Dodaj _postojeći profil (.wsb) …“ (P); Abbild „_Stvori od početka …“ (S), „Dodaj _postojeću sliku …“ (P). „Stvori od početka“ ist geschlechtsneutral und passt zu VM (mask.) und Abbild (fem.). |
| Länge | Kroatisch ist 15–30 % länger als Englisch. Knöpfe so kurz wie möglich: „Stvori VM“, „Izbriši VM“, „Ugasi VM“; im Fließtext dagegen „virtualni stroj“ ausschreiben und deklinieren. |
| „To fix:“ | „Rješenje:“ (einheitlich in allen Prüfmeldungen). |
| Häkchen entfernen | „poništite odabir „…““ (wie Windows hr). |

### Tasten

| Deutsch | Englisch | Kroatisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | razmaknica | |
| Eingabetaste | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| F5 | F5 | F5 | „Ponovno učitaj popis (F5)“ |
| Doppelklick | double-click | dvostruki klik | Anweisung „dvaput kliknite“; „dvostrukim klikom“ |

### Nicht übersetzt

- Produkt- und Dienstnamen: Isolarium, Hyper-V, Windows, Windows Sandbox, VirtualBox, VMware, QEMU, `qemu-img`, Disk2vhd, Sysinternals Suite, PowerShell, `winget`, `vmconnect`, `Compare-VM`, `Export-VM`, `Convert-VHD`, BitLocker, GitHub, PayPal, Ko-fi, Google Pay, Apple Pay, Google Drive, Apache License 2.0. Nicht deklinieren; bei Bedarf mit Gattungswort („značajka BitLocker“, „ugrađeni PowerShell“, „pomoću alata winget“).
- „Default Switch“; Gruppen- und Featurenamen in der Form des kroatischen Windows (siehe Tabelle).
- Formate und Kürzel: VHDX, VHD, VDI, VMDK, ISO, OVA, OVF, `.wsb`, `.vmcx`, UEFI, BIOS, TPM, EFI, MBR, GPT, NTFS, exFAT, FAT32, UNC, UAC, vGPU, CPU, VM, ID, IBAN, BIC, SEPA, MB, GB. Kasusendungen nur mit Bindestrich, wo es der Satz verlangt („s novim ID-om“, „upit UAC-a“, „CPU-ovi“, „VM-ovi“).
- Beschriftungen in Disk2vhd („Use Vhdx“, „Use Volume Shadow Copy“, „VHD File name“, „Create“, „Completed“), der Hyper-V-Exportordner „Virtual Machines“, der VirtualBox-Ordner „Snapshots“, der VMware „Snapshot Manager“, „VMware Tools“, „VirtualBox Guest Additions“, „Windows Recovery (WinRE)“.
- Elementnamen der `.wsb`-Datei („Configuration“, „MemoryInMB“, „HostFolder“, „LogonCommand“), die Secure-Boot-Vorlagen „Microsoft Windows“, „Microsoft UEFI Certificate Authority“/„Microsoft UEFI CA“.
- Pfade, Befehle, Dateinamen und Kennungen in Platzhaltern; Beispielpfad „C:\Users\WDAGUtilityAccount\Desktop\…“.

### Begriffe

| Deutsch | Englisch | Kroatisch | Hinweis |
|---|---|---|---|
| virtuelle Maschine (VM) | virtual machine (VM) | virtualni stroj (VM) | maskulin; Plural virtualni strojevi / virtualnih strojeva; im Fließtext ausschreiben, „VM“ nur auf Knöpfen und in Filtern („VM-ovi“) |
| Checkpoint | checkpoint | kontrolna točka | feminin; Plural kontrolne točke / kontrolnih točaka; wie Hyper-V hr |
| Checkpoint anwenden | apply checkpoint | primijeni kontrolnu točku | Knopf „Primijeni“; Tooltip „Vrati virtualni stroj na …“ |
| Sandbox (Eintrag) | sandbox | sandbox | maskulin, klein im Fließtext, dekliniert („sandboxa“, „u sandboxu“); Plural sandboxi |
| Windows Sandbox (Feature) | Windows Sandbox | Windows Sandbox | Featurename unverändert, mit Gattungswort „značajka Windows Sandbox“ – bitte prüfen |
| Sandbox-Profil | sandbox profile | profil sandboxa | |
| Freigabe (Ordner für die Sandbox) | shared folder | zajednička mapa | Plural zajedničke mape / zajedničkih mapa; Ordner auf dem Sandbox-Desktop „Zajedničko“ |
| Startbefehl (nach der Anmeldung) | logon command | naredba za prijavu | Beschriftung „Naredba nakon prijave (LogonCommand)“ |
| Systemabbild | system image | slika sustava | feminin |
| Abbild (VHDX eines Systems) | image | slika | Plural slike / slika; „postupak izrade slike“ für den Imaging-Prozess |
| Festplatte (virtuelle) | hard disk | tvrdi disk | „virtualni tvrdi disk“; Plural tvrdi diskovi |
| Differenzplatte | differencing disk | diferencijalni disk | Plural diferencijalni diskovi / diferencijalnih diskova |
| Snapshot (VirtualBox/VMware) | snapshot | snimka | feminin; Plural snimke / snimaka |
| Volume | volume | volumen | Plural volumeni / volumena |
| Laufwerk | drive | pogon | optisches Laufwerk „CD/DVD pogon“ |
| Netzlaufwerk | network drive | mrežni pogon | |
| Generation 1/2 | generation | generacija | „generacija 1“, „virtualni stroj generacije 2“ |
| Arbeitsspeicher | memory | memorija | feminin |
| Arbeitsspeicher beim Start | startup memory | memorija pri pokretanju | |
| dynamischer Arbeitsspeicher | dynamic memory | dinamička memorija | „Upotrijebi dinamičku memoriju“ |
| Prozessor | processor | procesor | „logički procesori“ |
| Sicherer Start | Secure Boot | sigurno pokretanje | Beschriftung „Sigurno pokretanje“ |
| virtueller Switch | virtual switch | virtualni prekidač | maskulin; „Default Switch“ bleibt |
| Netzwerkkarte | network adapter | mrežni adapter | maskulin („nije povezan“) |
| Integrationsdienste | integration services | usluge integracije | |
| Hyper-V-Administratoren (Gruppe) | Hyper-V Administrators | Hyper-V administratori | Gruppenname wie im kroatischen Windows – bitte prüfen |
| Starten | start | pokreni | Status „Pokretanje …“ |
| Herunterfahren | shut down | isključi | Status „Isključivanje …“ |
| Ausschalten | turn off | ugasi | Status „Gašenje …“; hartes Ausschalten („kao izvlačenje utikača“) – bitte prüfen |
| Anhalten | pause | pauziraj | Status „Pauziranje …“ |
| Fortsetzen | resume | nastavi | Status „Nastavljanje …“ |
| Verbinden (Konsole) | connect | poveži | |
| Aktualisieren | refresh | osvježi | |
| Laufzeit | uptime | vrijeme rada | |
| Übersicht | overview | pregled | |
| Übernahme (aus VirtualBox/VMware) | adopt | preuzmi / preuzimanje | Menü „Preuzmi iz _VirtualBox/VMware …“ |
| Import (Hyper-V-Export) | import | uvezi / uvoz | „Uvezi izvoz Hyper-V“ |
| Umwandlung | conversion | pretvorba | Verb „pretvori“, Knopf „Pretvori i stvori VM …“ |
| Prüfung | check | provjera | Plural provjere; Knopf „Ponovno provjeri“ |
| Schreibzugriff / nur lesbar | write access / read-only | pristup za pisanje / samo za čitanje | Häkchen „Pristup za pisanje“ |
| Zwischenablage | clipboard | međuspremnik | |
| Isolarium unterstützen | Support Isolarium | Podržite Isolarium | Aufforderung wie in StudyScope |
| Überweisung | bank transfer | bankovni prijenos | |
| Übersetzungsfehler melden | Report a translation error | Prijavi pogrešku u prijevodu | |

Weitere feste Formen:

| Deutsch | Englisch | Kroatisch | Hinweis |
|---|---|---|---|
| Neu | New | Novo | Knopf „+ Novo“ |
| Bearbeiten | Edit | Uredi | auch in Meldungen („u prozoru „Uredi““) |
| Löschen / Entfernen (Eintrag) | Delete / Remove entry | Izbriši / Ukloni unos | |
| Erneut prüfen | Check again | Ponovno provjeri | |
| Beenden (Sandbox) | Stop | Zaustavi | |
| Gruppenrichtlinie | Group Policy | pravila grupe | „IT odjel“ für „IT department“ |
| Windows-Features aktivieren oder deaktivieren | Turn Windows features on or off | Uključivanje ili isključivanje značajki sustava Windows | bitte prüfen |
| Hyper-V-Verwaltungstools | Hyper-V Management Tools | Alati za upravljanje sustavom Hyper-V | bitte prüfen |
| Hyper-V-Manager | Hyper-V Manager | Upravitelj za Hyper-V | bitte prüfen |
| Datei-Explorer | File Explorer | Eksplorer za datoteke | |
| Papierkorb | Recycle Bin | Koš za smeće | |
| UAC-Abfrage | UAC prompt | upit UAC-a | |
| Firmware | firmware | firmver | |
| Gastbetriebssystem | guest operating system | gostujući operacijski sustav | |
| Hostcomputer | host | glavno računalo | |
| Kein Netzwerk | No network | Bez mreže | |
| Ohne Installationsmedium | No installation media | Bez instalacijskog medija | |
| Fehler / Warnung / Info | Error / Warning / Info | Pogreška / Upozorenje / Informacije | Plural pogreške/pogrešaka, upozorenja |
| OK (Knopf) | OK | U redu | wie Windows hr |
| Abbrechen (Dialog) | Cancel | Odustani | |
