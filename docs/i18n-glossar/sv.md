## Schwedisch (sv)

Verbindliche Begriffe und Regeln für die schwedische Oberfläche von Isolarium. Grundlage ist `docs/i18n-glossar.md`;
übersetzt wird aus der englischen Fassung (`*.en.resx`), der deutsche Text klärt die Bedeutung. Die Texte sind
maschinell übersetzt und nicht von Muttersprachlern durchgesehen.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Direkte Anrede mit „du“, klein geschrieben („Välj en fil“, „ditt användarkonto“), wie im Microsoft-Styleguide für Schwedisch und in Windows 11. Kein „Ni“. Wo es knapper ist, unpersönlich oder im Passiv („Det gick inte att starta den virtuella datorn.“, „Filen tas bort permanent.“). Kein „vänligen“/„var god“ in jeder Meldung (entspricht dem englischen Verzicht auf „please“). |
| Fehlermeldungen | Fehlgeschlagene Aktionen einheitlich mit „Det gick inte att …“ („Det gick inte att ta bort kontrollpunkten.“), Zustände mit „Det går inte att …“ („Det går inte att läsa profilen“). |
| Knöpfe und Menübefehle | Imperativ wie in Windows 11 und im Hyper-V-hanteraren: „Starta“, „Stäng ned“, „Stäng av“, „Pausa“, „Återuppta“, „Anslut“, „Redigera“, „Ta bort“, „Uppdatera“, „Skapa VM“. Überschriften, Reiter und Abschnitte als Substantiv („Översikt“, „Kontrollpunkter“, „Kontroller“), laufende Vorgänge im Präsens mit Auslassung („Startar …“, „Kontrollerar …“). Fragen in Dialogen als ganzer Satz mit „Vill du …?“ („Vill du ta bort den virtuella datorn ”{name}”?“). |
| Zustände | Zustände einer VM wie im schwedischen Hyper-V-hanteraren: „Av“, „Körs“, „Pausad“, „Sparad“; Übergänge im Präsens („Startar“, „Stoppas“, „Sparar“, „Pausar“, „Återupptar“). Sandbox-Zustände ebenso („Klar“, „Körs“). |
| Groß-/Kleinschreibung | Nur Satzanfang groß (*sentence case*) bei Knöpfen, Menüs, Überschriften und Beschriftungen. Großgeschrieben nur Satzanfang, Eigen- und Produktnamen sowie Featurenamen in Windows-Schreibweise („Windows-sandlåda“, „Urklipp“, „Utforskaren“, „Papperskorgen“). „internet“ im Fließtext klein. |
| Komposita | Zusammensetzungen zusammen schreiben („sandlådeprofil“, „kontrollpunkt“, „målmapp“, „nätverkskort“). Mit Produktnamen, Kürzeln oder Ziffern mit Bindestrich: „Hyper-V-export“, „VHDX-fil“, „ISO-fil“, „Windows-gäst“, „UAC-fråga“, „USB-enhet“. Bei verkürzten Aufzählungen bleibt der Ergänzungsbindestrich („.vhdx- eller .vhd-fil“). |
| Bestimmtheit und Platzhalter | Schwedisch hängt den bestimmten Artikel an („filen“, „profilen“). Platzhalter mit Namen (`{name}`, `{file}`, `{path}`, `{switch}`) stehen hinter dem bestimmten Gattungswort in Anführungszeichen („den virtuella datorn ”{name}”“, „filen ”{path}””, „växeln ”{switch}””) oder hinter Doppelpunkt; nie mit angehängter Endung oder Genitiv-s am Platzhalter. Zahlen mit Einheit ohne Mehrzahlauswahl über Doppelpunkt („Ledigt: {free}; cirka {required} behövs.“). |
| Anführungszeichen | ”…” (U+201D auf beiden Seiten), schwedischer Standard und Microsoft-Styleguide. Verschachtelt ’…’ (U+2019). Gerades `"` nur, wo das Zeichen selbst gemeint ist (Liste unzulässiger Zeichen). |
| Leerzeichen und Striche | Keine Leerzeichen vor `. , ; : ! ?`. Halbgeviertstrich mit Leerzeichen als Gedankenstrich („Isolarium – behörighet saknas“). Zahl und Einheit mit Leerzeichen; Prozent mit Leerzeichen („{percent} %“, wie CLDR sv). |
| Auslassung | Abweichend vom StudyScope-Glossar und der schwedischen Typografie wie im Original von Isolarium: „ …“ (Leerzeichen + U+2026), damit Knöpfe in allen Sprachen gleich aussehen („Bläddra …“, „Kontrollerar …“). |
| Platzhalter, ICU | Namen und Anzahl der Platzhalter unverändert, Reihenfolge frei. `select`/`plural`-Struktur erhalten, nur die Texte in den Zweigen übersetzen; `#` bleibt. ICU-Quoting `'…'` aus dem Englischen übernehmen. Apostroph sonst nur typografisch ’ (U+2019) – ein gerades ' vor `{ } #` würde den Rest als Literal verschlucken. |
| Einzahl/Mehrzahl (CLDR sv) | Genau die Kategorien `one` und `other`; zusätzliche Fälle aus dem Englischen (`=0`) bleiben. Beispiel: `{count, plural, one {# processor} other {# processorer}}`. Unveränderliche Wörter trotzdem in beide Zweige schreiben (`{errors, plural, one {# fel} other {# fel}}`). Partizipien und Adjektive richten sich nach der Zahl („# delad mapp“, „# delade mappar“) – immer die ganze Phrase in jede Kategorie schreiben. |
| Zahlen, Datum, Größen | Nie im Text festschreiben, nur über Platzhalter (Kultur sv-SE: Dezimalkomma, Tausendertrenner geschütztes Leerzeichen). Einheiten wie im Original („MB“, „GB“). |
| Abkürzungen | z. B. → „t.ex.“ (in Fließtext gern „till exempel“), ca./etwa → „cirka“, höchstens → „högst“. |
| Tastenkürzel `_` | Wo das Englische ein `_` hat, genau ein `_` vor einem passenden Buchstaben. Menü „+ Ny“: oberste Ebene „_Virtuell dator“ (V), „_Sandlåda“ (S), „S_ystemavbildning“ (Y); Untermenü VM „_Skapa ny …“ (S), „_Importera Hyper-V-export …“ (I), „Migrera från _VirtualBox/VMware …“ (V); Sandbox „_Ny profil …“ (N), „Lägg till _befintlig profil (.wsb) …“ (B); Abbild „_Skapa ny …“ (S), „Lägg till _befintlig avbildning …“ (B). „Skapa ny“ passt zu VM und Abbild. |
| Länge | Schwedisch ist etwa 5–20 % länger als Englisch, in Fließtexten mit „den virtuella datorn“ deutlich mehr. Knöpfe so kurz wie möglich: „Skapa VM“, „Ta bort VM“, „Stäng av VM“; im Fließtext dagegen „virtuell dator“ ausschreiben. |
| „To fix:“ | „Åtgärd:“ (einheitlich in allen Prüfmeldungen, danach klein weiter). |
| Häkchen entfernen | „avmarkera ”…”“. |

### Tasten

| Deutsch | Englisch | Schwedisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Skift | |
| Alt | Alt | Alt | |
| Leertaste | Space | Blanksteg | |
| Eingabetaste | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| F5 | F5 | F5 | „Läs in listan igen (F5)“ |
| Doppelklick | double-click | dubbelklick | Anweisung „dubbelklicka på …“ |

### Nicht übersetzt

- Produkt- und Dienstnamen: Isolarium, Hyper-V, Windows, VirtualBox, VMware, QEMU, `qemu-img`, Disk2vhd, Sysinternals Suite, PowerShell, `winget`, `vmconnect`, `Compare-VM`, `Export-VM`, `Convert-VHD`, BitLocker, GitHub, PayPal, Ko-fi, Google Pay, Apple Pay, Google Drive, Apache License 2.0, VMware Tools, VirtualBox Guest Additions, Snapshot Manager (VMware). In Komposita mit Bindestrich („Hyper-V-export“, „PowerShell-modulen“).
- „Default Switch“; Gruppen- und Featurenamen in der Form des schwedischen Windows (siehe Tabelle).
- Formate und Kürzel: VHDX, VHD, VDI, VMDK, ISO, OVA, OVF, `.wsb`, `.vmcx`, UEFI, BIOS, TPM, EFI, MBR, GPT, NTFS, exFAT, FAT32, UNC, UAC, vGPU, CPU, VM, ID, IBAN, BIC, SEPA, MB, GB.
- Beschriftungen in Disk2vhd („Use Vhdx“, „Use Volume Shadow Copy“, „VHD File name“, „Create“, „Completed“) und der Hyper-V-Exportordner „Virtual Machines“, der Ordner „Snapshots“ von VirtualBox; „Windows Recovery (WinRE)“.
- Elementnamen der `.wsb`-Datei („Configuration“, „MemoryInMB“, „HostFolder“, „LogonCommand“, „VirtualSystem“ in OVF), die Secure-Boot-Vorlagen „Microsoft Windows“, „Microsoft UEFI Certificate Authority“/„Microsoft UEFI CA“.
- Pfade, Befehle, Dateinamen und Kennungen in Platzhaltern; Beispielpfad „C:\Users\WDAGUtilityAccount\Desktop\…“.

### Begriffe

| Deutsch | Englisch | Schwedisch | Hinweis |
|---|---|---|---|
| virtuelle Maschine (VM) | virtual machine (VM) | virtuell dator (VM) | wie im schwedischen Hyper-V; bestimmt „den virtuella datorn“, Plural „virtuella datorer“; „VM“ nur auf Knöpfen, in Spalten und Kurztiteln |
| Checkpoint | checkpoint | kontrollpunkt | en-Wort; kontrollpunkten / kontrollpunkter; wie Hyper-V-hanteraren sv |
| Checkpoint anwenden | apply checkpoint | tillämpa kontrollpunkt | Knopf „Tillämpa“; Tooltip „Återställ den virtuella datorn till …“ |
| Sandbox (Eintrag) | sandbox | sandlåda | en-Wort, klein im Fließtext; sandlådan / sandlådor |
| Windows Sandbox (Feature) | Windows Sandbox | Windows-sandlåda | Featurename wie im schwedischen Windows – bitte prüfen |
| Sandbox-Profil | sandbox profile | sandlådeprofil | |
| Freigabe (Ordner für die Sandbox) | shared folder | delad mapp | Plural delade mappar; Ordner auf dem Sandbox-Desktop „Delad resurs“ |
| Startbefehl (nach der Anmeldung) | logon command | inloggningskommando | Beschriftung „Kommando efter inloggning (LogonCommand)“ |
| Systemabbild | system image | systemavbildning | en-Wort |
| Abbild (VHDX eines Systems) | image | avbildning | avbildningen / avbildningar; „avbildningsprocessen“ für den Imaging-Prozess |
| Festplatte (virtuelle) | hard disk | hårddisk | „virtuell hårddisk“ |
| Differenzplatte | differencing disk | differentierande disk | Plural differentierande diskar |
| Snapshot (VirtualBox/VMware) | snapshot | ögonblicksbild | Plural ögonblicksbilder |
| Volume | volume | volym | Plural volymer |
| Laufwerk | drive | enhet | optisches Laufwerk „CD/DVD-enhet“ |
| Netzlaufwerk | network drive | nätverksenhet | |
| Generation 1/2 | generation | generation | „generation 1“, „virtuell dator av generation 2“ |
| Arbeitsspeicher | memory | minne | ett-Wort („minnet“) |
| Arbeitsspeicher beim Start | startup memory | minne vid start | Beschriftung „Minne vid start (MB)“ |
| dynamischer Arbeitsspeicher | dynamic memory | dynamiskt minne | „Använd dynamiskt minne“ |
| Prozessor | processor | processor | „logiska processorer“ |
| Sicherer Start | Secure Boot | säker start | Beschriftung „Säker start“ |
| virtueller Switch | virtual switch | virtuell växel | växeln / växlar; „Default Switch“ bleibt |
| Netzwerkkarte | network adapter | nätverkskort | ett-Wort („inte anslutet“) |
| Integrationsdienste | integration services | integreringstjänster | |
| Hyper-V-Administratoren (Gruppe) | Hyper-V Administrators | Hyper-V-administratörer | Gruppenname wie im schwedischen Windows – bitte prüfen |
| Starten | start | starta | Status „Startar …“ |
| Herunterfahren | shut down | stäng ned | Status „Stänger ned …“; Hyper-V-hanteraren sv unterscheidet „Stäng ned“ (Shut Down) von „Stäng av“ (Turn Off) – bitte prüfen |
| Ausschalten | turn off | stäng av | Status „Stänger av …“ |
| Anhalten | pause | pausa | Status „Pausar …“ |
| Fortsetzen | resume | återuppta | Status „Återupptar …“ |
| Verbinden (Konsole) | connect | anslut | |
| Aktualisieren | refresh | uppdatera | |
| Laufzeit | uptime | drifttid | |
| Übersicht | overview | översikt | |
| Übernahme (aus VirtualBox/VMware) | adopt | migrera / migrering | Menü „Migrera från _VirtualBox/VMware …“ |
| Import (Hyper-V-Export) | import | importera | „Importera Hyper-V-export“ |
| Umwandlung | conversion | konvertering | Verb „konvertera“, Knopf „Konvertera och skapa VM …“ |
| Prüfung | check | kontroll | Plural kontroller; Knopf „Kontrollera igen“ |
| Schreibzugriff / nur lesbar | write access / read-only | skrivåtkomst / skrivskyddad | Häkchen „Skrivåtkomst“ |
| Zwischenablage | clipboard | Urklipp | großgeschrieben wie in Windows, ohne Artikel („till Urklipp“) |
| Isolarium unterstützen | Support Isolarium | Stöd Isolarium | |
| Überweisung | bank transfer | banköverföring | |
| Übersetzungsfehler melden | Report a translation error | Rapportera ett översättningsfel | |

Weitere feste Formen:

| Deutsch | Englisch | Schwedisch | Hinweis |
|---|---|---|---|
| Neu | New | Ny | Knopf „+ Ny“ |
| Bearbeiten | Edit | Redigera | auch in Meldungen („under ”Redigera””) |
| Löschen / Entfernen (Eintrag) | Delete / Remove entry | Ta bort / Ta bort post | |
| Erneut prüfen | Check again | Kontrollera igen | |
| Beenden (Sandbox) | Stop | Stoppa | |
| Gruppenrichtlinie | Group Policy | grupprincip | „IT-avdelning“ für „IT department“ |
| Windows-Features aktivieren oder deaktivieren | Turn Windows features on or off | Aktivera eller inaktivera Windows-funktioner | bitte prüfen |
| Hyper-V-Verwaltungstools | Hyper-V Management Tools | Hanteringsverktyg för Hyper-V | bitte prüfen |
| Hyper-V-Manager | Hyper-V Manager | Hyper-V-hanteraren | bitte prüfen |
| Datei-Explorer | File Explorer | Utforskaren | |
| Papierkorb | Recycle Bin | Papperskorgen | |
| UAC-Abfrage | UAC prompt | UAC-fråga | |
| Firmware | firmware | inbyggd programvara | |
| Gastbetriebssystem | guest operating system | gästoperativsystem | |
| Systemsteuerung › BitLocker-Laufwerkverschlüsselung | Control Panel › BitLocker Drive Encryption | Kontrollpanelen › BitLocker-diskkryptering | bitte prüfen |
| Kein Netzwerk | No network | Inget nätverk | |
| Ohne Installationsmedium | No installation media | Inget installationsmedium | |
| Fehler / Warnung / Info | Error / Warning / Info | Fel / Varning / Information | Plural fel / varningar |
