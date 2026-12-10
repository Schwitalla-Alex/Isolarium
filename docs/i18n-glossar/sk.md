## Slowakisch (sk)

Verbindliche Begriffe und Regeln für die slowakische Oberfläche von Isolarium. Grundlage ist `docs/i18n-glossar.md`;
übersetzt wird aus der englischen Fassung (`*.en.resx`), der deutsche Text klärt die Bedeutung. Die Texte sind
maschinell übersetzt und nicht von Muttersprachlern durchgesehen.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Höfliche Anrede „vy“ (Vykanie) wie im Microsoft-Styleguide für Slowakisch und in Windows 11 („Vyberte súbor“, „Vaše konto“). Pronomen mitten im Satz klein („vaše používateľské konto“), nur am Satzanfang groß. Wo es geht, unpersönlich bzw. reflexiv formulieren („Virtuálny počítač sa nepodarilo spustiť.“, „Zrušené.“). |
| Geschlechtsneutralität | Vergangenheit mit „vy“ steht immer im Plural („zadali ste“) und ist damit geschlechtsneutral. Sonst reflexive bzw. unpersönliche Formen („Súbor sa odstránil.“, „Nič sa nespustilo.“). Kein Gendern mit Schrägstrich. |
| Knöpfe und Menübefehle | Infinitiv wie im slowakischen Windows („Spustiť“, „Vypnúť“, „Pozastaviť“, „Odstrániť“, „Vytvoriť VM“). Anweisungen im Fließtext im Imperativ der Höflichkeitsform („Vyberte …“, „Zadajte …“, „zvoľte „Skontrolovať znova““). Überschriften, Reiter und Abschnitte als Substantiv („Prehľad“, „Kontrolné body“, „Kontroly“); laufende Vorgänge reflexiv („Spúšťa sa …“, „Kontroluje sa …“). Fragen in Dialogen mit Infinitiv oder „Chcete …?“ („Zrušiť ju?“, „Chcete odstrániť virtuálny počítač „{name}“?“). |
| Zustände | Zustände einer VM als Partizip maskulin, bezogen auf „virtuálny počítač“ („Vypnutý“, „Spustený“, „Pozastavený“, „Uložený“); Übergänge reflexiv („Spúšťa sa“, „Zastavuje sa“). Sandbox-Zustände ebenfalls maskulin („Pripravený“, „Spustený“). |
| Groß-/Kleinschreibung | Satzanfangs-Großschreibung für Knöpfe, Menüs, Überschriften und Beschriftungen. Großgeschrieben nur Satzanfang, Eigen- und Produktnamen sowie Featurenamen in Windows-Schreibweise. „internet“ im Fließtext klein, als alleinstehende Beschriftung „Internet“. |
| Anführungszeichen | „…“ (U+201E unten, U+201C oben). Verschachtelt ‚…‘. Gerades `"` nur, wo das Zeichen selbst gemeint ist (Liste unzulässiger Zeichen). Keine Leerzeichen innerhalb der Anführungszeichen. |
| Leerzeichen und Striche | Keine Leerzeichen vor `. , ; : ! ?`. Halbgeviertstrich mit Leerzeichen als Gedankenstrich („Isolarium – chýba oprávnenie“). Prozent mit geschütztem Leerzeichen („{percent} %“, CLDR sk). Zahl und Einheit mit Leerzeichen wie im Original („{mb} MB“). |
| Auslassung | Abweichend vom StudyScope-Glossar (dort direkt am Wort) wie im Original von Isolarium: „ …“ (Leerzeichen + U+2026), damit Knöpfe in allen Sprachen gleich aussehen („Prehľadávať …“, „Kontroluje sa …“). |
| Platzhalter, ICU | Namen und Anzahl der Platzhalter unverändert, Reihenfolge frei. `select`/`plural`-Struktur erhalten, nur die Texte in den Zweigen übersetzen; `#` bleibt. ICU-Quoting `'…'` aus dem Englischen übernehmen. Apostroph sonst nur typografisch ’ (U+2019). Wo das Geschlecht des Hauptworts je Zweig wechselt, das Partizip in den Zweig ziehen („{kind, select, virtualbox {Načítaná konfigurácia VirtualBox} … other {Načítaný deskriptor OVF}}“). |
| Einzahl/Mehrzahl (CLDR sk) | Genau die Kategorien `one`/`few`/`many`/`other`, alle vier angeben; zusätzliche Fälle aus dem Englischen (`=0`) bleiben. `one` = 1 („1 disk“), `few` = 2–4 („3 disky“), `many` = Dezimalzahlen, Genitiv Singular („1,5 disku“), `other` = 0 und ab 5, Genitiv Plural („5 diskov“). Beispiel: `{count, plural, one {# procesor} few {# procesory} many {# procesora} other {# procesorov}}`. Verben richten sich nach der Zahl; ab 5 steht das Verb im Singular Neutrum („# zdieľané priečinky nemajú …“, „# zdieľaných priečinkov nemá …“) – immer die ganze Phrase in jede Kategorie schreiben. Mit Präposition + Genitiv: „do # sekundy“ (one/many), „do # sekúnd“ (few/other). |
| Fälle bei Platzhaltern | Slowakisch dekliniert. Namen (`{name}`, `{file}`, `{path}`, `{switch}`, `{what}`, `{device}`) nur im Nominativ: Gattungswort + Anführungszeichen („súbor „{file}““, „priečinok „{path}““, „virtuálny počítač „{name}““), Doppelpunkt („Pamäť: {value}“, „Kopírovať do schránky: {label}“, „Voľné: {free}“), Klammer („Prístup na zápis ({what})“). Nach `{what}`/`{device}` geschlechtsneutrale Prädikate („{what} sa nedá zdieľať, pretože …“, „{device} nie je k dispozícii …“), weil „priečinok“ maskulin und „jednotka“ feminin ist. Produktnamen werden nicht dekliniert („vo VirtualBox“, „z Hyper-V“). |
| Zahlen, Datum, Größen | Nie im Text festschreiben, nur über Platzhalter (Kultur sk-SK: Dezimalkomma, Tausendertrenner geschütztes Leerzeichen). Einheiten wie im Original („MB“, „GB“). Tage in der Laufzeit „{days} d {time}“. |
| Abkürzungen | z. B. → „napr.“, ca./etwa → „asi“/„približne“, höchstens → „najviac“, mindestens → „aspoň“. |
| Tastenkürzel `_` | Wo das Englische ein `_` hat, genau ein `_` vor einem passenden Buchstaben. Menü „+ Nový“: oberste Ebene „_Virtuálny počítač“ (V), „_Sandbox“ (S), „_Obraz systému“ (O); Untermenü VM „_Vytvoriť nový …“ (V), „_Importovať export Hyper-V …“ (I), „_Prevziať z VirtualBox/VMware …“ (P); Sandbox „_Nový profil …“ (N), „Pridať _existujúci profil (.wsb) …“ (E); Abbild „_Vytvoriť nový …“ (V), „Pridať _existujúci obraz …“ (E). „Vytvoriť nový“ ist maskulin und passt zu „virtuálny počítač“ und „obraz“. |
| Länge | Slowakisch ist etwa 15–30 % länger als Englisch. Knöpfe so kurz wie möglich: „Vytvoriť VM“, „Odstrániť VM“; im Fließtext dagegen „virtuálny počítač“ ausschreiben. |
| „To fix:“ | „Riešenie:“ (einheitlich in allen Prüfmeldungen). |
| Häkchen entfernen | „zrušte začiarknutie „…““. |

### Tasten

| Deutsch | Englisch | Slowakisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | medzerník | |
| Eingabetaste | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | im Fließtext „kláves Delete“ |
| F5 | F5 | F5 | „Znova načítať zoznam (F5)“ |
| Doppelklick | double-click | dvojité kliknutie | Anweisung „dvakrát kliknite“ |

### Nicht übersetzt

- Produkt- und Dienstnamen: Isolarium, Hyper-V, Windows, Windows Sandbox, VirtualBox, VMware, QEMU, `qemu-img`, Disk2vhd, Sysinternals Suite, PowerShell, `winget`, `vmconnect`, `Compare-VM`, `Export-VM`, `Convert-VHD`, BitLocker, GitHub, PayPal, Ko-fi, Google Pay, Apple Pay, Google Drive, Apache License 2.0. Nicht deklinieren; bei Bedarf mit Gattungswort („nástroj BitLocker“, „vstavaný PowerShell“, „pomocou winget“, „súbor wsb.exe“).
- „Default Switch“; Gruppen- und Featurenamen in der Form des slowakischen Windows (siehe Tabelle).
- Formate und Kürzel: VHDX, VHD, VDI, VMDK, ISO, OVA, OVF, `.wsb`, `.vmcx`, UEFI, BIOS, TPM, EFI, MBR, GPT, NTFS, exFAT, FAT32, UNC, UAC, vGPU, CPU, VM, IBAN, BIC, SEPA, MB, GB.
- Beschriftungen in Disk2vhd („Use Vhdx“, „Use Volume Shadow Copy“, „VHD File name“, „Create“, „Completed“) und der Hyper-V-Exportordner „Virtual Machines“, der VirtualBox-Ordner „Snapshots“, der VMware „Snapshot Manager“, „VMware Tools“, „VirtualBox Guest Additions“.
- Elementnamen der `.wsb`-Datei („Configuration“, „MemoryInMB“, „HostFolder“, „LogonCommand“), die Secure-Boot-Vorlagen „Microsoft Windows“, „Microsoft UEFI Certificate Authority“/„Microsoft UEFI CA“.
- Pfade, Befehle, Dateinamen und Kennungen in Platzhaltern; Beispielpfad „C:\Users\WDAGUtilityAccount\Desktop\…“, Standardname eines Checkpoints „{vm} - ({date} - {time})“.

### Begriffe

| Deutsch | Englisch | Slowakisch | Hinweis |
|---|---|---|---|
| virtuelle Maschine (VM) | virtual machine (VM) | virtuálny počítač (VM) | maskulin; im Fließtext ausschreiben und deklinieren, „VM“ nur auf Knöpfen, Filtern und in Spalten (unveränderlich, „Nový VM“) |
| Checkpoint | checkpoint | kontrolný bod | maskulin; Plural kontrolné body / kontrolných bodov; wie Hyper-V-Manager sk |
| Checkpoint anwenden | apply checkpoint | použiť kontrolný bod | Knopf „Použiť“; Tooltip „Vrátiť virtuálny počítač do …“ |
| Sandbox (Eintrag) | sandbox | sandbox | maskulin, klein im Fließtext; Genitiv sandboxu, Lokativ v sandboxe, Plural sandboxy |
| Windows Sandbox (Feature) | Windows Sandbox | Windows Sandbox | Featurename wie im slowakischen Windows (nicht übersetzt), maskulin („Windows Sandbox je spustený“) – bitte prüfen |
| Sandbox-Profil | sandbox profile | profil sandboxu | |
| Freigabe (Ordner für die Sandbox) | shared folder | zdieľaný priečinok | Plural zdieľané priečinky / zdieľaných priečinkov; Ordner auf dem Sandbox-Desktop „Zdieľané“ |
| Startbefehl (nach der Anmeldung) | logon command | príkaz po prihlásení | Beschriftung „Príkaz po prihlásení (LogonCommand)“ |
| Systemabbild | system image | obraz systému | maskulin |
| Abbild (VHDX eines Systems) | image | obraz | Plural obrazy / obrazov; „proces vytvárania obrazu“ für den Imaging-Prozess |
| Festplatte (virtuelle) | hard disk | pevný disk | „virtuálny pevný disk“ |
| Differenzplatte | differencing disk | rozdielový disk | Plural rozdielové disky / rozdielových diskov |
| Snapshot (VirtualBox/VMware) | snapshot | snímka | feminin; Plural snímky / snímok |
| Volume | volume | zväzok | Plural zväzky / zväzkov |
| Laufwerk | drive | jednotka | feminin; optisches Laufwerk „jednotka CD/DVD“; Partition „oblasť“ |
| Netzlaufwerk | network drive | sieťová jednotka | |
| Generation 1/2 | generation | generácia | „generácia 1“, „virtuálny počítač generácie 2“ |
| Arbeitsspeicher | memory | pamäť | feminin |
| Arbeitsspeicher beim Start | startup memory | pamäť pri spustení | |
| dynamischer Arbeitsspeicher | dynamic memory | dynamická pamäť | „Použiť dynamickú pamäť“ |
| Prozessor | processor | procesor | „logické procesory“ |
| Sicherer Start | Secure Boot | zabezpečené spustenie | Beschriftung „Zabezpečené spustenie“ |
| virtueller Switch | virtual switch | virtuálny prepínač | maskulin; „Default Switch“ bleibt |
| Netzwerkkarte | network adapter | sieťový adaptér | maskulin („nepripojený“) |
| Integrationsdienste | integration services | integračné služby | |
| Hyper-V-Administratoren (Gruppe) | Hyper-V Administrators | Správcovia technológie Hyper-V | Gruppenname wie im slowakischen Windows – bitte prüfen |
| Starten | start | spustiť | Status „Spúšťa sa …“ |
| Herunterfahren | shut down | ukončiť | Status „Ukončuje sa …“; bitte prüfen (Hyper-V-Manager sk) |
| Ausschalten | turn off | vypnúť | Status „Vypína sa …“ |
| Anhalten | pause | pozastaviť | Status „Pozastavuje sa …“ |
| Fortsetzen | resume | pokračovať | Status „Pokračuje sa …“, VM-Zustand „Obnovuje sa“ |
| Verbinden (Konsole) | connect | pripojiť | |
| Aktualisieren | refresh | obnoviť | |
| Laufzeit | uptime | doba prevádzky | |
| Übersicht | overview | prehľad | |
| Übernahme (aus VirtualBox/VMware) | adopt | prevziať / prevzatie | Menü „_Prevziať z VirtualBox/VMware …“ |
| Import (Hyper-V-Export) | import | importovať | „Importovať export Hyper-V“ |
| Umwandlung | conversion | konverzia | Verb „skonvertovať“, Knopf „Skonvertovať a vytvoriť VM …“ |
| Prüfung | check | kontrola | Plural kontroly; Knopf „Skontrolovať znova“ |
| Schreibzugriff / nur lesbar | write access / read-only | prístup na zápis / iba na čítanie | Häkchen „Prístup na zápis“ |
| Zwischenablage | clipboard | schránka | |
| Isolarium unterstützen | Support Isolarium | Podporiť Isolarium | |
| Überweisung | bank transfer | bankový prevod | |
| Übersetzungsfehler melden | Report a translation error | Nahlásiť chybu v preklade | |

Weitere feste Formen:

| Deutsch | Englisch | Slowakisch | Hinweis |
|---|---|---|---|
| Neu | New | Nový | Knopf „+ Nový“ |
| Bearbeiten | Edit | Upraviť | auch in Meldungen („v časti „Upraviť““) |
| Löschen / Entfernen (Eintrag) | Delete / Remove entry | Odstrániť / Odstrániť položku | |
| Erneut prüfen | Check again | Skontrolovať znova | |
| Beenden (Sandbox) | Stop | Zastaviť | |
| Gruppenrichtlinie | Group Policy | skupinová politika | „oddelenie IT“ für „IT department“ |
| Windows-Features aktivieren oder deaktivieren | Turn Windows features on or off | Zapnúť alebo vypnúť súčasti systému Windows | bitte prüfen |
| Hyper-V-Verwaltungstools | Hyper-V Management Tools | Nástroje na správu technológie Hyper-V | bitte prüfen |
| Hyper-V-Manager | Hyper-V Manager | Správca technológie Hyper-V | bitte prüfen |
| Datei-Explorer | File Explorer | Prieskumník | |
| Papierkorb | Recycle Bin | Kôš | |
| UAC-Abfrage | UAC prompt | výzva UAC | |
| Firmware | firmware | firmvér | |
| Gastbetriebssystem | guest operating system | hosťovský operačný systém | |
| Kein Netzwerk | No network | Bez siete | |
| Ohne Installationsmedium | No installation media | Bez inštalačného média | |
| Fehler / Warnung / Info | Error / Warning / Info | Chyba / Upozornenie / Informácia | Plural chyby/chýb, upozornenia/upozornení |
