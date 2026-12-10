## Rumänisch (ro)

Verbindliche Begriffe und Regeln für die rumänische Oberfläche von Isolarium. Grundlage ist `docs/i18n-glossar.md`;
übersetzt wird aus der englischen Fassung (`*.en.resx`), der deutsche Text klärt die Bedeutung. Die Texte sind
maschinell übersetzt und nicht von Muttersprachlern durchgesehen.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Durchgehend höfliche 2. Person Plural wie im Microsoft-Styleguide für Rumänisch und in Windows 11 ro („Selectați …“, „Alegeți alt folder.“, „contul dvs. de utilizator“). Possessiv kurz „dvs.“. Kein „vă rugăm“ in jeder Meldung – „Please enter …“ → „Introduceți …“. Wo es geht, unpersönlich formulieren („Mașina virtuală nu a putut fi pornită.“, „Anulat.“). |
| Knöpfe und Menübefehle | Substantivierter Infinitiv wie Windows/Hyper-V-Manager ro: „Pornire“, „Închidere“, „Oprire“, „Întrerupere“, „Reluare“, „Conectare“, „Editare“, „Ștergere“, „Reîmprospătare“, „Creare VM“, „Salvare“, „Anulare“. Tooltips und Anweisungen in Meldungen im Imperativ Plural („Opriți mai întâi sandboxul.“). Laufende Vorgänge reflexiv mit „Se …“ („Se pornește …“, „Se verifică …“). Fragen in Dialogen als ganze Sätze („Doriți să ștergeți mașina virtuală „{name}”?“). |
| Zustände | Zustände einer VM als Partizip feminin, bezogen auf „mașina virtuală“ („Oprită“, „În execuție“, „Întreruptă“, „Salvată“); Übergänge reflexiv („Se pornește“, „Se oprește“). Sandbox-Zustände neutral/maskulin („Pregătit“, „În execuție“). |
| Groß-/Kleinschreibung | Satzanfangs-Großschreibung (*sentence case*) für Knöpfe, Menüs, Überschriften und Beschriftungen. Groß nur Satzanfang, Eigen- und Produktnamen; Sprachnamen klein („germană“, „engleză“). „internet“ im Fließtext klein. Nach Doppelpunkt klein („Sfat: dacă …“). |
| Anführungszeichen | „…” (U+201E unten, U+201D oben), innen «…». Gerades `"` nur, wo das Zeichen selbst gemeint ist (Liste unzulässiger Zeichen). Keine Leerzeichen innerhalb der Anführungszeichen. |
| Sonderzeichen | ș ț mit Komma darunter (U+0219/U+021B, Ș Ț U+0218/U+021A), nie Cedille ş ţ. ă â î nach Rechtschreibnorm („înapoi“, „sunt“, „România“). |
| Leerzeichen und Striche | Keine Leerzeichen vor `. , ; : ! ?`. Halbgeviertstrich mit Leerzeichen als Gedankenstrich („Isolarium – permisiune lipsă“). Prozent nach CLDR ro mit geschütztem Leerzeichen („{percent} %“, U+00A0). |
| Auslassung | Abweichend von StudyScope und der rumänischen Typografie wie im Original von Isolarium: „ …“ (Leerzeichen + U+2026), damit Knöpfe in allen Sprachen gleich aussehen („Răsfoire …“, „Se verifică …“). |
| Platzhalter, ICU | Namen und Anzahl der Platzhalter unverändert, Reihenfolge frei. `select`/`plural`-Struktur erhalten, nur die Texte in den Zweigen übersetzen; `#` bleibt. ICU-Quoting `'…'` aus dem Englischen übernehmen. Apostroph sonst nur typografisch ’ (U+2019) – ein gerades ' vor `{ } #` würde den Rest als Literal verschlucken. |
| Einzahl/Mehrzahl (CLDR ro) | Genau die Kategorien `one`/`few`/`other`, alle drei angeben; zusätzliche Fälle aus dem Englischen (`=0`) bleiben. `one` = 1 („1 disc“), `few` = 0, 2–19 und Zahlen, die auf 01–19 enden („3 discuri“, „101 discuri“), `other` = 20 und mehr mit „de“ („20 de discuri“). Beispiel: `{count, plural, one {# procesor} few {# procesoare} other {# de procesoare}}`. Adjektive, Partizipien und Verben richten sich nach der Zahl („Un folder partajat nu are cale … și este omis.“, „# foldere partajate nu au cale … și sunt omise.“) – immer die ganze Phrase in jede Kategorie schreiben. |
| Genus bei Platzhaltern | Rumänisch gleicht Partizipien und Adjektive an das Genus an. Steht ein Platzhalter unbekannten Geschlechts als Subjekt (`{what}` = „Folderul partajat …“ oder „Unitate USB E:“, `{device}`), unpersönlich reflexiv formulieren („{what} nu se poate partaja, deoarece …“) oder ein Gattungswort davorsetzen („Opțiunea „{device}” nu este disponibilă …“, „fișierul „{file}””). Dateinamen als Subjekt gelten als „fișier“ (neutrum, Partizip maskulin: „„{file}” nu a putut fi citit“). Zahlen mit Einheit ohne Mehrzahlauswahl über Doppelpunkt („Liber: {free}, necesar: cca {required}“, „Discuri: {count}“). Produktnamen werden nicht dekliniert. |
| Zahlen, Datum, Größen | Nie im Text festschreiben, nur über Platzhalter (Kultur ro-RO: Dezimalkomma, Tausenderpunkt). Einheiten wie im Original („MB“, „GB“). |
| Abkürzungen | z. B. → „de ex.“, ca./etwa → „cca“, höchstens → „cel mult“, mindestens → „cel puțin“. Sparsam. |
| Tastenkürzel `_` | Wo das Englische ein `_` hat, genau ein `_` vor einem passenden Buchstaben. Menü „+ Nou“: oberste Ebene „_Mașină virtuală“ (M), „_Sandbox“ (S), „_Imagine de sistem“ (I); Untermenü VM „_Creare nouă …“ (C), „_Importare export Hyper-V …“ (I), „Preluare din _VirtualBox/VMware …“ (V); Sandbox „Profil _nou …“ (N), „Adăugare profil _existent (.wsb) …“ (E); Abbild „_Creare nouă …“ (C), „Adăugare imagine _existentă …“ (E). „Creare nouă“ ist ein Substantiv und passt zu VM und Abbild. |
| Länge | Rumänisch ist etwa 15–30 % länger als Englisch. Knöpfe so kurz wie möglich: „Creare VM“, „Ștergere VM“, „Oprire VM“; im Fließtext „mașina virtuală“ ausschreiben und deklinieren (Genitiv „mașinii virtuale“). Plural der Kurzform „VM-uri“ nur im Filter. |
| „To fix:“ | „Soluție:“ (einheitlich in allen Prüfmeldungen). |
| Häkchen entfernen | „debifați „…”“; Häkchen setzen „bifați“. |

### Tasten

| Deutsch | Englisch | Rumänisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | bara de spațiu | kurz „Spațiu“ |
| Eingabetaste | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| F5 | F5 | F5 | „Reîncărcați lista (F5)“ |
| Doppelklick | double-click | dublu clic | Anweisung „faceți dublu clic“ |

### Nicht übersetzt

- Produkt- und Dienstnamen: Isolarium, Hyper-V, Windows, Windows Sandbox, VirtualBox, VMware, QEMU, `qemu-img`, Disk2vhd, Sysinternals Suite, PowerShell, `winget`, `vmconnect`, `Compare-VM`, `Export-VM`, `Convert-VHD`, BitLocker, GitHub, PayPal, Ko-fi, Google Pay, Apple Pay, Google Drive, Apache License 2.0. Nicht deklinieren; bei Bedarf mit Gattungswort („instrumentul Convert-VHD“, „PowerShell încorporat“, „cu winget“).
- „Default Switch“; Gruppen- und Featurenamen in der Form des rumänischen Windows (siehe Tabelle).
- Formate und Kürzel: VHDX, VHD, VDI, VMDK, ISO, OVA, OVF, `.wsb`, `.vmcx`, UEFI, BIOS, TPM, EFI, MBR, GPT, NTFS, exFAT, FAT32, UNC, UAC, vGPU, CPU, VM, IBAN, BIC, SEPA, MB, GB.
- Beschriftungen in Disk2vhd („Use Vhdx“, „Use Volume Shadow Copy“, „VHD File name“, „Create“, „Completed“) und der Hyper-V-Exportordner „Virtual Machines“, der Ordner „Snapshots“ von VirtualBox, „Snapshot Manager“ von VMware, „VMware Tools“, „VirtualBox Guest Additions“.
- Elementnamen der `.wsb`-Datei („Configuration“, „MemoryInMB“, „HostFolder“, „LogonCommand“), die Secure-Boot-Vorlagen „Microsoft Windows“, „Microsoft UEFI Certificate Authority“/„Microsoft UEFI CA“.
- Pfade, Befehle, Dateinamen und Kennungen in Platzhaltern; Beispielpfad „C:\Users\WDAGUtilityAccount\Desktop\…“.

### Begriffe

| Deutsch | Englisch | Rumänisch | Hinweis |
|---|---|---|---|
| virtuelle Maschine (VM) | virtual machine (VM) | mașină virtuală (VM) | feminin; Plural mașini virtuale; im Fließtext ausschreiben, „VM“ nur auf Knöpfen und in Spalten („Creare VM“, „VM nouă“) |
| Checkpoint | checkpoint | punct de control | neutrum; Plural puncte de control; wie Hyper-V-Manager ro – bitte prüfen |
| Checkpoint anwenden | apply checkpoint | aplicare punct de control | Knopf „Aplicare“; Tooltip „Readuceți mașina virtuală la …“ |
| Sandbox (Eintrag) | sandbox | sandbox | neutrum; Artikel „sandboxul“, Plural „sandboxuri“, klein im Fließtext |
| Windows Sandbox (Feature) | Windows Sandbox | Windows Sandbox | Featurename unverändert, maskulin angeglichen („Windows Sandbox nu este instalat“) – bitte prüfen |
| Sandbox-Profil | sandbox profile | profil de sandbox | |
| Freigabe (Ordner für die Sandbox) | shared folder | folder partajat | Plural foldere partajate; Ordner auf dem Sandbox-Desktop „Partajare“ |
| Startbefehl (nach der Anmeldung) | logon command | comandă de conectare | Beschriftung „Comandă după conectare (LogonCommand)“ |
| Systemabbild | system image | imagine de sistem | feminin |
| Abbild (VHDX eines Systems) | image | imagine | Plural imagini; „procesul de creare a imaginii“ für den Imaging-Prozess |
| Festplatte (virtuelle) | hard disk | hard disk | neutrum; Plural hard diskuri; „hard disk virtual“ |
| Differenzplatte | differencing disk | disc de diferențiere | Plural discuri de diferențiere |
| Snapshot (VirtualBox/VMware) | snapshot | instantaneu | neutrum; Plural instantanee |
| Volume | volume | volum | Plural volume |
| Laufwerk | drive | unitate | feminin; Plural unități; optisches Laufwerk „unitate CD/DVD“ |
| Netzlaufwerk | network drive | unitate de rețea | |
| Generation 1/2 | generation | generație | „generația 1“, „mașini virtuale de generația 2“ |
| Arbeitsspeicher | memory | memorie | feminin |
| Arbeitsspeicher beim Start | startup memory | memorie la pornire | |
| dynamischer Arbeitsspeicher | dynamic memory | memorie dinamică | „Utilizare memorie dinamică“ |
| Prozessor | processor | procesor | Plural procesoare; „procesoare logice“ |
| Sicherer Start | Secure Boot | boot securizat | Beschriftung „Boot securizat“ – bitte prüfen |
| virtueller Switch | virtual switch | comutator virtual | neutrum; Plural comutatoare virtuale; „Default Switch“ bleibt |
| Netzwerkkarte | network adapter | adaptor de rețea | Plural adaptoare de rețea |
| Integrationsdienste | integration services | servicii de integrare | |
| Hyper-V-Administratoren (Gruppe) | Hyper-V Administrators | Administratori Hyper-V | Gruppenname wie im rumänischen Windows – bitte prüfen |
| Starten | start | pornire | Status „Se pornește …“ |
| Herunterfahren | shut down | închidere | Status „Se închide …“ |
| Ausschalten | turn off | oprire | Status „Se oprește …“ |
| Anhalten | pause | întrerupere | Status „Se întrerupe …“ |
| Fortsetzen | resume | reluare | Status „Se reia …“ |
| Verbinden (Konsole) | connect | conectare | |
| Aktualisieren | refresh | reîmprospătare | |
| Laufzeit | uptime | timp de funcționare | |
| Übersicht | overview | prezentare generală | |
| Übernahme (aus VirtualBox/VMware) | adopt | preluare / migrare | Menü „Preluare din _VirtualBox/VMware …“, Fließtext „migrare“, „a migra“ |
| Import (Hyper-V-Export) | import | importare / import | „Importare export Hyper-V“ |
| Umwandlung | conversion | conversie | Verb „a converti“, Knopf „Conversie și creare VM …“ |
| Prüfung | check | verificare | Plural verificări; Knopf „Verificare din nou“ |
| Schreibzugriff / nur lesbar | write access / read-only | acces la scriere / doar în citire | Häkchen „Acces la scriere“ |
| Zwischenablage | clipboard | clipboard | wie Windows ro |
| Isolarium unterstützen | Support Isolarium | Susțineți Isolarium | Menü „Susțineți Isolarium ❤“ |
| Überweisung | bank transfer | transfer bancar | |
| Übersetzungsfehler melden | Report a translation error | Raportare eroare de traducere | |

Weitere feste Formen:

| Deutsch | Englisch | Rumänisch | Hinweis |
|---|---|---|---|
| Neu | New | Nou | Knopf „+ Nou“ |
| Bearbeiten | Edit | Editare | auch in Meldungen („din „Editare”“) |
| Löschen / Entfernen (Eintrag) | Delete / Remove entry | Ștergere / Eliminare intrare | |
| Erneut prüfen | Check again | Verificare din nou | |
| Beenden (Sandbox) | Stop | Oprire | |
| Gruppenrichtlinie | Group Policy | politică de grup | „departamentul IT“ für „IT department“ |
| Windows-Features aktivieren oder deaktivieren | Turn Windows features on or off | Activarea sau dezactivarea caracteristicilor Windows | bitte prüfen |
| Hyper-V-Verwaltungstools | Hyper-V Management Tools | Instrumente de gestionare Hyper-V | bitte prüfen |
| Hyper-V-Manager | Hyper-V Manager | Managerul Hyper-V | bitte prüfen |
| Datei-Explorer | File Explorer | Explorer | wie Windows 11 ro |
| Papierkorb | Recycle Bin | Coș de reciclare | |
| UAC-Abfrage | UAC prompt | solicitare UAC | |
| Firmware | firmware | firmware | „firmware-ul“ |
| Gastbetriebssystem | guest operating system | sistem de operare invitat | |
| Kein Netzwerk | No network | Fără rețea | |
| Ohne Installationsmedium | No installation media | Fără mediu de instalare | |
| Fehler / Warnung / Info | Error / Warning / Info | Eroare / Avertisment / Informații | Plural erori / avertismente |
