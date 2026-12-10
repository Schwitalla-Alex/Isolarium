## Polnisch (pl)

Verbindliche Begriffe und Regeln für die polnische Oberfläche von Isolarium. Grundlage ist `docs/i18n-glossar.md`;
übersetzt wird aus der englischen Fassung (`*.en.resx`), der deutsche Text klärt die Bedeutung. Die Texte sind
maschinell übersetzt und nicht von Muttersprachlern durchgesehen.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Direkte Anrede in der 2. Person Singular („ty“) wie im Microsoft-Styleguide für Polnisch und in Windows 11 („Wybierz plik“, „Twoje konto“). Kein „Pan/Pani“. Pronomen nur wo nötig, mitten im Satz klein („twoje konto użytkownika“). Wo es geht, unpersönlich formulieren („Nie można uruchomić maszyny wirtualnej.“, „Anulowano.“). |
| Geschlechtsneutralität | Keine Vergangenheitsformen mit Bezug auf den Benutzer („zapisałeś/zapisałaś“). Stattdessen unpersönliche Formen auf -no/-to („zapisano“, „anulowano“, „usunięto“) oder Präsens/Imperativ; Passiv mit dem Objekt als Subjekt („Plik zostanie usunięty“). |
| Knöpfe und Menübefehle | Imperativ 2. Person Singular wie in Windows 11: „Uruchom“, „Zamknij“, „Wyłącz“, „Wstrzymaj“, „Wznów“, „Usuń“, „Utwórz VM“. Kein Infinitiv auf Knöpfen. Überschriften, Reiter und Abschnitte als Substantiv („Przegląd“, „Punkty kontrolne“, „Sprawdzenia“), laufende Vorgänge als Verbalsubstantiv („Uruchamianie …“, „Sprawdzanie …“). Fragen in Dialogen mit Infinitiv: „Usunąć maszynę wirtualną „{name}”?“. |
| Zustände | Zustände einer VM als Partizip feminin, bezogen auf „maszyna wirtualna“ („Wyłączona“, „Uruchomiona“, „Wstrzymana“, „Zapisana“); Übergänge als Verbalsubstantiv („Uruchamianie“, „Zatrzymywanie“). Sandbox-Zustände ebenfalls feminin („Gotowa“, „Uruchomiona“). |
| Groß-/Kleinschreibung | Satzanfangs-Großschreibung (*sentence case*) für Knöpfe, Menüs, Überschriften und Beschriftungen. Großgeschrieben nur Satzanfang, Eigen- und Produktnamen sowie Featurenamen in Windows-Schreibweise („Piaskownica systemu Windows“). „internet“ im Fließtext klein, als alleinstehende Beschriftung „Internet“. |
| Anführungszeichen | „…” (U+201E unten, U+201D oben). Verschachtelt «…». Gerades `"` nur, wo das Zeichen selbst gemeint ist (Liste unzulässiger Zeichen). Keine Leerzeichen innerhalb der Anführungszeichen. |
| Leerzeichen und Striche | Keine Leerzeichen vor `. , ; : ! ?`. Halbgeviertstrich mit Leerzeichen als Gedankenstrich („Isolarium – brak uprawnień“). Prozent ohne Leerzeichen („{percent}%“, wie CLDR pl). |
| Auslassung | Abweichend von der allgemeinen polnischen Typografie wie im Original von Isolarium: „ …“ (Leerzeichen + U+2026), damit Knöpfe in allen Sprachen gleich aussehen („Przeglądaj …“, „Sprawdzanie …“). |
| Platzhalter, ICU | Namen und Anzahl der Platzhalter unverändert, Reihenfolge frei. `select`/`plural`-Struktur erhalten, nur die Texte in den Zweigen übersetzen; `#` bleibt. ICU-Quoting `'…'` aus dem Englischen übernehmen. Apostroph sonst nur typografisch ’ (U+2019) – ein gerades ' vor `{ } #` würde den Rest als Literal verschlucken. |
| Einzahl/Mehrzahl (CLDR pl) | Genau die Kategorien `one`/`few`/`many`/`other`, alle vier angeben; zusätzliche Fälle aus dem Englischen (`=0`) bleiben. `one` = genau 1 („1 dysk“), `few` = Endziffer 2–4 außer 12–14 („3 dyski“, „23 dyski“), `many` = 0, 5–21, 25–31 … sowie 12–14 („5 dysków“, „12 dysków“), `other` = Brüche, Genitiv Singular („1,5 dysku“). Beispiel: `{count, plural, one {# procesor} few {# procesory} many {# procesorów} other {# procesora}}`. Verben und Adjektive richten sich nach der Zahl („# foldery udostępnione nie mają …“, „# folderów udostępnionych nie ma …“) – immer die ganze Phrase in jede Kategorie schreiben. |
| Fälle bei Platzhaltern | Polnisch dekliniert. Namen (`{name}`, `{file}`, `{path}`, `{switch}`, `{what}`, `{device}`) nicht an eine Satzstelle setzen, die einen anderen Fall als den Nominativ verlangt. Stattdessen Gattungswort + Anführungszeichen („plik „{file}””, „folder „{path}””, „maszyna wirtualna „{name}””), Doppelpunkt („Dyski: {count}“, „Kopiuj do schowka: {label}“), Klammer („Dostęp do zapisu ({what})“) oder `{what}: nie można udostępnić, ponieważ …`. Zahlen mit Einheit ohne Mehrzahlauswahl ebenso über Doppelpunkt („Wolne: {free}, potrzeba ok. {required}“). Produktnamen werden nicht dekliniert („w VirtualBox“, „z Hyper-V“). |
| Zahlen, Datum, Größen | Nie im Text festschreiben, nur über Platzhalter (Kultur pl-PL: Dezimalkomma, Tausendertrenner geschütztes Leerzeichen). Einheiten wie im Original („MB“, „GB“). |
| Abkürzungen | z. B. → „np.“, ca./etwa → „ok.“, höchstens → „maksymalnie“/„najwyżej“. „wł./wył.“ nur in knappen Statusangaben. |
| Tastenkürzel `_` | Wo das Englische ein `_` hat, genau ein `_` vor einem passenden Buchstaben. Menü „+ Nowy“: oberste Ebene „_Maszyna wirtualna“ (M), „_Piaskownica“ (P), „_Obraz systemu“ (O); Untermenü VM „_Utwórz od podstaw …“ (U), „_Importuj eksport Hyper-V …“ (I), „Przenieś z _VirtualBox/VMware …“ (V); Sandbox „_Nowy profil …“ (N), „Dodaj _istniejący profil (.wsb) …“ (I); Abbild „_Utwórz od podstaw …“ (U), „Dodaj _istniejący obraz …“ (I). „Utwórz od podstaw“ ist geschlechtsneutral und passt zu VM und Abbild. |
| Länge | Polnisch ist 20–40 % länger als Englisch. Knöpfe so kurz wie möglich: „Utwórz VM“ statt „Utwórz maszynę wirtualną“, „Usuń VM“; im Fließtext dagegen „maszyna wirtualna“ ausschreiben. Hinweise in Klammern knapp („(z potwierdzeniem)“). |
| „To fix:“ | „Rozwiązanie:“ (einheitlich in allen Prüfmeldungen). |
| Häkchen entfernen | „odznacz „…”“ (Kurzform von „usuń zaznaczenie pola“). |

### Tasten

| Deutsch | Englisch | Polnisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | Spacja | |
| Eingabetaste | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | im Fließtext „klawisz Delete“ |
| F5 | F5 | F5 | „Załaduj listę ponownie (F5)“ |
| Doppelklick | double-click | dwukrotne kliknięcie | Anweisung „kliknij dwukrotnie“ |

### Nicht übersetzt

- Produkt- und Dienstnamen: Isolarium, Hyper-V, Windows, VirtualBox, VMware, QEMU, `qemu-img`, Disk2vhd, Sysinternals Suite, PowerShell, `winget`, `vmconnect`, `Compare-VM`, `Export-VM`, `Convert-VHD`, BitLocker, GitHub, PayPal, Ko-fi, Google Pay, Apple Pay, Google Drive, Apache License 2.0. Nicht deklinieren; bei Bedarf mit Gattungswort („funkcja BitLocker“, „wbudowane środowisko PowerShell“, „za pomocą winget“).
- „Default Switch“; Gruppen- und Featurenamen in der Form des polnischen Windows (siehe Tabelle).
- Formate und Kürzel: VHDX, VHD, VDI, VMDK, ISO, OVA, OVF, `.wsb`, `.vmcx`, UEFI, BIOS, TPM, EFI, MBR, GPT, NTFS, exFAT, FAT32, UNC, UAC, vGPU, CPU, VM, IBAN, BIC, SEPA, MB, GB.
- Beschriftungen in Disk2vhd („Use Vhdx“, „Use Volume Shadow Copy“, „VHD File name“, „Create“, „Completed“) und der Hyper-V-Exportordner „Virtual Machines“, der Sandbox-Ordner „Snapshots“ von VirtualBox.
- Elementnamen der `.wsb`-Datei („Configuration“, „MemoryInMB“, „HostFolder“, „LogonCommand“), die Secure-Boot-Vorlagen „Microsoft Windows“, „Microsoft UEFI Certificate Authority“/„Microsoft UEFI CA“.
- Pfade, Befehle, Dateinamen und Kennungen in Platzhaltern; Beispielpfad „C:\Users\WDAGUtilityAccount\Desktop\…“.

### Begriffe

| Deutsch | Englisch | Polnisch | Hinweis |
|---|---|---|---|
| virtuelle Maschine (VM) | virtual machine (VM) | maszyna wirtualna (VM) | feminin; im Fließtext ausschreiben und deklinieren, „VM“ nur auf Knöpfen und in Spalten (unveränderlich) |
| Checkpoint | checkpoint | punkt kontrolny | maskulin; Plural punkty kontrolne / punktów kontrolnych; wie Hyper-V-Manager pl |
| Checkpoint anwenden | apply checkpoint | zastosuj punkt kontrolny | Knopf „Zastosuj“; Tooltip „Przywróć maszynę wirtualną do …“ |
| Sandbox (Eintrag) | sandbox | piaskownica | feminin, klein im Fließtext; Plural piaskownice |
| Windows Sandbox (Feature) | Windows Sandbox | Piaskownica systemu Windows | Featurename, großgeschrieben, deklinierbar („Piaskownicy systemu Windows“) |
| Sandbox-Profil | sandbox profile | profil piaskownicy | |
| Freigabe (Ordner für die Sandbox) | shared folder | folder udostępniony | Plural foldery udostępnione / folderów udostępnionych; Ordner auf dem Sandbox-Desktop „Udział“ |
| Startbefehl (nach der Anmeldung) | logon command | polecenie logowania | Beschriftung „Polecenie po zalogowaniu (LogonCommand)“ |
| Systemabbild | system image | obraz systemu | maskulin |
| Abbild (VHDX eines Systems) | image | obraz | Plural obrazy / obrazów; „proces tworzenia obrazu“ für den Imaging-Prozess |
| Festplatte (virtuelle) | hard disk | dysk twardy | „wirtualny dysk twardy“ |
| Differenzplatte | differencing disk | dysk różnicowy | Plural dyski różnicowe / dysków różnicowych |
| Snapshot (VirtualBox/VMware) | snapshot | migawka | feminin; Plural migawki / migawek |
| Volume | volume | wolumin | Plural woluminy / woluminów |
| Laufwerk | drive | dysk | optisches Laufwerk „napęd CD/DVD“ |
| Netzlaufwerk | network drive | dysk sieciowy | |
| Generation 1/2 | generation | generacja | „generacja 1“, „maszyna wirtualna generacji 2“ |
| Arbeitsspeicher | memory | pamięć | feminin |
| Arbeitsspeicher beim Start | startup memory | pamięć początkowa | |
| dynamischer Arbeitsspeicher | dynamic memory | pamięć dynamiczna | „Użyj pamięci dynamicznej“ |
| Prozessor | processor | procesor | „procesory logiczne“ |
| Sicherer Start | Secure Boot | bezpieczny rozruch | Beschriftung „Bezpieczny rozruch“ |
| virtueller Switch | virtual switch | przełącznik wirtualny | maskulin; „Default Switch“ bleibt |
| Netzwerkkarte | network adapter | karta sieciowa | feminin („niepołączona“) |
| Integrationsdienste | integration services | usługi integracji | |
| Hyper-V-Administratoren (Gruppe) | Hyper-V Administrators | Administratorzy funkcji Hyper-V | Gruppenname wie im polnischen Windows – bitte prüfen |
| Starten | start | uruchom | Status „Uruchamianie …“ |
| Herunterfahren | shut down | zamknij | Status „Zamykanie …“ |
| Ausschalten | turn off | wyłącz | Status „Wyłączanie …“ |
| Anhalten | pause | wstrzymaj | Status „Wstrzymywanie …“ |
| Fortsetzen | resume | wznów | Status „Wznawianie …“ |
| Verbinden (Konsole) | connect | połącz | |
| Aktualisieren | refresh | odśwież | |
| Laufzeit | uptime | czas działania | |
| Übersicht | overview | przegląd | |
| Übernahme (aus VirtualBox/VMware) | adopt | przenieś / przeniesienie | Menü „Przenieś z _VirtualBox/VMware …“ |
| Import (Hyper-V-Export) | import | importuj | „Importuj eksport Hyper-V“ |
| Umwandlung | conversion | konwersja | Verb „przekonwertuj“, Knopf „Konwertuj i utwórz VM …“ |
| Prüfung | check | sprawdzenie | Plural sprawdzenia; Knopf „Sprawdź ponownie“ |
| Schreibzugriff / nur lesbar | write access / read-only | dostęp do zapisu / tylko do odczytu | Häkchen „Dostęp do zapisu“ |
| Zwischenablage | clipboard | schowek | |
| Isolarium unterstützen | Support Isolarium | Wesprzyj Isolarium | |
| Überweisung | bank transfer | przelew bankowy | |
| Übersetzungsfehler melden | Report a translation error | Zgłoś błąd tłumaczenia | |

Weitere feste Formen:

| Deutsch | Englisch | Polnisch | Hinweis |
|---|---|---|---|
| Neu | New | Nowy | Knopf „+ Nowy“ |
| Bearbeiten | Edit | Edytuj | auch in Meldungen („w oknie „Edytuj”“) |
| Löschen / Entfernen (Eintrag) | Delete / Remove entry | Usuń / Usuń wpis | |
| Erneut prüfen | Check again | Sprawdź ponownie | |
| Beenden (Sandbox) | Stop | Zatrzymaj | |
| Gruppenrichtlinie | Group Policy | zasady grupy | „dział IT“ für „IT department“ |
| Windows-Features aktivieren oder deaktivieren | Turn Windows features on or off | Włącz lub wyłącz funkcje systemu Windows | bitte prüfen |
| Hyper-V-Verwaltungstools | Hyper-V Management Tools | Narzędzia do zarządzania funkcją Hyper-V | bitte prüfen |
| Hyper-V-Manager | Hyper-V Manager | Menedżer funkcji Hyper-V | bitte prüfen |
| Datei-Explorer | File Explorer | Eksplorator plików | |
| Papierkorb | Recycle Bin | Kosz | |
| UAC-Abfrage | UAC prompt | monit UAC | |
| Firmware | firmware | oprogramowanie układowe | |
| Gastbetriebssystem | guest operating system | system operacyjny gościa | |
| Kein Netzwerk | No network | Brak sieci | |
| Ohne Installationsmedium | No installation media | Bez nośnika instalacyjnego | |
| Fehler / Warnung / Info | Error / Warning / Info | Błąd / Ostrzeżenie / Informacja | Plural błędy/błędów, ostrzeżenia/ostrzeżeń |
