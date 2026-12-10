## Griechisch (el)

Verbindliche Begriffe und Regeln für die griechische Oberfläche von Isolarium (Kultur el-GR). Grundlage ist
`docs/i18n-glossar.md`; übersetzt wird aus der englischen Fassung (`*.en.resx`), der deutsche Text klärt die
Bedeutung. Die Texte sind maschinell übersetzt und nicht von Muttersprachlern durchgesehen.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Durchgehend die höfliche Mehrzahl (εσείς) wie im griechischen Windows und im Microsoft-Styleguide für Griechisch: „Επιλέξτε …“, „Πληκτρολογήστε …“, „Ελέγξτε …“. Direkt und knapp wie im Englischen, kein „Παρακαλώ“ in jeder Meldung. Wo es geht, unpersönlich formulieren („Δεν ήταν δυνατή η εκκίνηση της εικονικής μηχανής.“, „Ακυρώθηκε.“). |
| Knöpfe und Menübefehle | Substantiv (Verbalnomen) wie in Windows und im Hyper-V-Manager auf Griechisch: „Έναρξη“, „Τερματισμός“, „Απενεργοποίηση“, „Παύση“, „Συνέχεια“, „Σύνδεση“, „Επεξεργασία“, „Διαγραφή“, „Ανανέωση“, „Δημιουργία VM“. Anweisungen in Meldungen dagegen im Imperativ Mehrzahl („Επιλέξτε άλλον φάκελο.“). Laufende Vorgänge ebenfalls als Verbalnomen („Εκκίνηση …“, „Έλεγχος …“). Fragen in Dialogen als ganzer Satz mit „Θέλετε να …;“. |
| Zustände | Zustände einer VM als Adjektiv/Partizip feminin, bezogen auf „εικονική μηχανή“ („Απενεργοποιημένη“, „Αποθηκευμένη“, „Άγνωστη“) bzw. „Σε λειτουργία“, „Σε παύση“; Übergänge als Verbalnomen („Εκκίνηση“, „Διακοπή“, „Συνέχιση“). Sandbox-Zustände neutral („Έτοιμο“, „Σε λειτουργία“). |
| Groß-/Kleinschreibung | *Sentence case*: nur das erste Wort groß, dazu Eigen-, Produkt- und Featurenamen. Wörter ganz in Großbuchstaben ohne Tonos („ΟΛΑ“); ein großer Anfangsbuchstabe behält den Tonos („Έναρξη“, „Άκυρο“). Fest großgeschrieben wie in Windows: „Πρόχειρο“, „Κάδος Ανακύκλωσης“, „Πίνακας Ελέγχου“, „Εξερεύνηση αρχείων“. |
| Rechtschreibung | Monotonisches System mit Tonos und Dialytika (ϊ, ΐ); Schluss-ς beachten. |
| Fragezeichen | Griechisches Fragezeichen „;“ (als U+003B geschrieben, wie im Microsoft-Styleguide – U+037E wird bei Normalisierung ohnehin zu U+003B). Kein „?“ in griechischem Text; ausgenommen sind Listen unzulässiger Zeichen und Dateifilter. |
| Hochpunkt | „·“ (U+00B7, Ano teleia) für die Funktion des Semikolons zwischen Satzteilen („…, απαιτούνται περίπου {required}“ bzw. „… διαγράφηκαν· η προέλευση δεν άλλαξε.“). Der Trenner „ · “ in Benutzer- und Freigabezeilen bleibt wie im Original. |
| Anführungszeichen | «…» (Guillemets) ohne Leerzeichen innen. Zitat im Zitat “…”. Gerades `"` nur, wo das Zeichen selbst gemeint ist (Liste unzulässiger Zeichen). |
| Leerzeichen und Striche | Keine Leerzeichen vor `. , ; : !`. Halbgeviertstrich mit Leerzeichen als Gedankenstrich („Isolarium – Λείπει δικαίωμα“). Prozent ohne Leerzeichen („{percent}%“, wie CLDR el und Windows). |
| Auslassung | Abweichend vom StudyScope-Glossar und von der griechischen Typografie wie im Original von Isolarium: „ …“ (Leerzeichen + U+2026), damit Knöpfe in allen Sprachen gleich aussehen („Αναζήτηση …“, „Έλεγχος …“). |
| Platzhalter, ICU | Namen und Anzahl der Platzhalter unverändert, Reihenfolge frei. `select`/`plural`-Struktur erhalten, nur die Texte in den Zweigen übersetzen; `#` bleibt. ICU-Quoting `'…'` aus dem Englischen übernehmen. Apostroph sonst nur typografisch ’ (U+2019), z. B. „αντί γι’ αυτό“, „παρ’ όλα αυτά“ – ein gerades ' vor `{ } #` würde den Rest als Literal verschlucken. |
| Einzahl/Mehrzahl (CLDR el) | Genau die Kategorien `one`/`other`; zusätzliche Fälle aus dem Englischen (`=0`) bleiben. `one` gilt nur für 1, 0 ist `other`. Beispiel: `{count, plural, one {# επεξεργαστής} other {# επεξεργαστές}}`. Artikel, Adjektive und Verben richten sich nach der Zahl („# κοινόχρηστοι φάκελοι δεν έχουν …“) – immer die ganze Phrase in jede Kategorie schreiben. Wo das Englische „a/one“ ausschreibt, steht „ένα/έναν/ένας“ passend zum Genus. |
| Genus und Fälle bei Platzhaltern | Griechisch dekliniert Artikel und Substantive. Namen (`{name}`, `{file}`, `{path}`, `{switch}`, `{what}`, `{device}`) stehen in «…» hinter einem Bezugswort („το αρχείο «{file}»“, „η εικονική μηχανή «{name}»“, „ο φάκελος «{folder}»“) oder mit neutralem „το“ vor dem Zitat („Το «{path}» δεν υπάρχει.“, „της μετατροπής του «{file}»“). Wechselnde Begriffe (`{what}`, `{device}`) über Doppelpunkt oder Klammer: „{what}: δεν είναι δυνατή η κοινή χρήση, επειδή …“, „Πρόσβαση εγγραφής ({what}): …“. Zahlen mit Einheit ohne Mehrzahlauswahl ebenso über Doppelpunkt („Ελεύθερα: {free}, απαιτούνται περίπου {required}“). Produktnamen mit neutralem Artikel („το Hyper-V“, „το VirtualBox“, „το Windows Sandbox“), Windows im Plural („τα Windows“). |
| Zahlen, Datum, Größen | Nie im Text festschreiben, nur über Platzhalter (Kultur el-GR: Dezimalkomma, Tausenderpunkt). Einheiten lateinisch wie im griechischen Windows („MB“, „GB“). Tage in der Laufzeit „ημ.“. |
| Abkürzungen | z. B. → „π.χ.“, ca./etwa → „περίπου“, höchstens → „έως“, Gen. (Spalte) → „Γεν.“. |
| Tastenkürzel `_` | Wo das Englische ein `_` hat, genau ein `_` vor einem passenden Buchstaben (griechische Buchstaben sind zulässig). Menü „+ Νέο“: oberste Ebene „Εικονική _μηχανή“ (μ), „_Sandbox“ (S), „_Είδωλο συστήματος“ (Ε); Untermenü VM „_Δημιουργία από την αρχή …“ (Δ), „_Εισαγωγή εξαγωγής Hyper-V …“ (Ε), „Μεταφορά από _VirtualBox/VMware …“ (V); Sandbox „_Νέο προφίλ …“ (Ν), „Προσθήκη _υπάρχοντος προφίλ (.wsb) …“ (υ); Abbild „_Δημιουργία από την αρχή …“ (Δ), „Προσθήκη _υπάρχοντος ειδώλου …“ (υ). „Δημιουργία από την αρχή“ ist genusneutral und passt zu VM und Abbild. |
| Länge | Griechisch ist etwa 25–40 % länger als Englisch. Knöpfe so kurz wie möglich: „Τερματισμός“ statt „Τερματισμός λειτουργίας“, „VM από είδωλο“, „Δημιουργία VM“, „Διαγραφή VM και δίσκων“; im Fließtext dagegen „εικονική μηχανή“ ausschreiben. |
| „To fix:“ | „Λύση:“ (einheitlich in allen Prüfmeldungen). |
| Häkchen entfernen | „καταργήστε την επιλογή «…»“ (wie Windows: „Καταργήστε την επιλογή του πλαισίου ελέγχου“). |

### Tasten

Griechische Tastaturen sind lateinisch beschriftet; das griechische Windows nennt die Tasten mit ihren englischen
Namen (Ausnahme: Leertaste).

| Deutsch | Englisch | Griechisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | Διάστημα | „πλήκτρο διαστήματος“ im Fließtext |
| Eingabetaste | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| F5 | F5 | F5 | „Επαναφόρτωση της λίστας (F5)“ |
| Doppelklick | double-click | διπλό κλικ | „με διπλό κλικ“ |

### Nicht übersetzt

- Produkt- und Dienstnamen: Isolarium, Hyper-V, Windows, Windows Sandbox, VirtualBox, VMware, QEMU, `qemu-img`, Disk2vhd, Sysinternals Suite, PowerShell, `winget`, `vmconnect`, `Compare-VM`, `Export-VM`, `Convert-VHD`, BitLocker, GitHub, PayPal, Ko-fi, Google Pay, Apple Pay, Google Drive, Apache License 2.0, VirtualBox Guest Additions, VMware Tools, VMware Snapshot Manager. Mit neutralem Artikel („το Disk2vhd“, „το winget“), nicht dekliniert.
- „Windows Sandbox“ bleibt als Featurename unübersetzt (bitte prüfen); der einzelne Eintrag heißt „sandbox“ (Neutrum, unveränderlich: „το sandbox“, „στο sandbox“).
- „Default Switch“; Gruppen- und Featurenamen in der Form des griechischen Windows (siehe Tabelle).
- Formate und Kürzel: VHDX, VHD, VDI, VMDK, ISO, OVA, OVF, `.wsb`, `.vmcx`, UEFI, BIOS, TPM, EFI, MBR, GPT, NTFS, exFAT, FAT32, UNC, UAC, vGPU, CPU, VM, VPN, IBAN, BIC, SEPA, MB, GB, „Internet“.
- Beschriftungen in Disk2vhd („Use Vhdx“, „Use Volume Shadow Copy“, „VHD File name“, „Create“, „Completed“) und der Hyper-V-Exportordner „Virtual Machines“, der VirtualBox-Ordner „Snapshots“.
- Elementnamen der `.wsb`-Datei („Configuration“, „MemoryInMB“, „HostFolder“, „LogonCommand“, „VirtualSystem“), die Secure-Boot-Vorlagen „Microsoft Windows“, „Microsoft UEFI Certificate Authority“/„Microsoft UEFI CA“.
- Pfade, Befehle, Dateinamen und Kennungen in Platzhaltern; Beispielpfad „C:\Users\WDAGUtilityAccount\Desktop\…“.

### Begriffe

| Deutsch | Englisch | Griechisch | Hinweis |
|---|---|---|---|
| virtuelle Maschine (VM) | virtual machine (VM) | εικονική μηχανή (VM) | feminin; im Fließtext ausschreiben, „VM“ nur auf Knöpfen und in Spalten (unveränderlich) |
| Checkpoint | checkpoint | σημείο ελέγχου | Neutrum; Plural σημεία ελέγχου; wie Hyper-V-Manager el |
| Checkpoint anwenden | apply checkpoint | εφαρμογή σημείου ελέγχου | Knopf „Εφαρμογή“; Tooltip „Επαναφορά της εικονικής μηχανής …“ |
| Sandbox (Eintrag) | sandbox | sandbox | Neutrum, unveränderlich, klein im Fließtext („το sandbox“) – bitte prüfen |
| Windows Sandbox (Feature) | Windows Sandbox | Windows Sandbox | Featurename, unübersetzt, Neutrum („το Windows Sandbox“) – bitte prüfen |
| Sandbox-Profil | sandbox profile | προφίλ sandbox | |
| Freigabe (Ordner für die Sandbox) | shared folder | κοινόχρηστος φάκελος | Plural κοινόχρηστοι φάκελοι; Verb „κοινή χρήση“; Ordner auf dem Sandbox-Desktop „Κοινόχρηστο“ |
| Startbefehl (nach der Anmeldung) | logon command | εντολή σύνδεσης | Beschriftung „Εντολή μετά τη σύνδεση (LogonCommand)“ |
| Systemabbild | system image | είδωλο συστήματος | Neutrum, wie Windows-Sicherung |
| Abbild (VHDX eines Systems) | image | είδωλο | Plural είδωλα; „διαδικασία δημιουργίας ειδώλου“ für den Imaging-Prozess |
| Festplatte (virtuelle) | hard disk | σκληρός δίσκος | „εικονικός σκληρός δίσκος“ |
| Differenzplatte | differencing disk | δίσκος διαφορών | Plural δίσκοι διαφορών |
| Snapshot (VirtualBox/VMware) | snapshot | στιγμιότυπο | Neutrum; Plural στιγμιότυπα |
| Volume | volume | τόμος | Plural τόμοι |
| Laufwerk | drive | μονάδα δίσκου | kurz „μονάδα“; optisches Laufwerk „μονάδα CD/DVD“ |
| Netzlaufwerk | network drive | μονάδα δικτύου | |
| Generation 1/2 | generation | γενιά | „γενιά 1“, „εικονική μηχανή γενιάς 2“ |
| Arbeitsspeicher | memory | μνήμη | feminin |
| Arbeitsspeicher beim Start | startup memory | μνήμη εκκίνησης | |
| dynamischer Arbeitsspeicher | dynamic memory | δυναμική μνήμη | „Χρήση δυναμικής μνήμης“ |
| Prozessor | processor | επεξεργαστής | „λογικοί επεξεργαστές“ |
| Sicherer Start | Secure Boot | ασφαλής εκκίνηση | Beschriftung „Ασφαλής εκκίνηση“ |
| virtueller Switch | virtual switch | εικονικός μεταγωγέας | maskulin; Plural μεταγωγείς; „Default Switch“ bleibt |
| Netzwerkkarte | network adapter | προσαρμογέας δικτύου | maskulin („μη συνδεδεμένος“) |
| Integrationsdienste | integration services | υπηρεσίες ενοποίησης | |
| Hyper-V-Administratoren (Gruppe) | Hyper-V Administrators | Διαχειριστές Hyper-V | Gruppenname wie im griechischen Windows – bitte prüfen |
| Starten | start | έναρξη | Status „Εκκίνηση …“ |
| Herunterfahren | shut down | τερματισμός (λειτουργίας) | Knopf „Τερματισμός“, Status „Τερματισμός λειτουργίας …“ |
| Ausschalten | turn off | απενεργοποίηση | Status „Απενεργοποίηση …“ |
| Anhalten | pause | παύση | Status „Παύση …“ |
| Fortsetzen | resume | συνέχεια | Status „Συνέχιση …“ |
| Verbinden (Konsole) | connect | σύνδεση | |
| Aktualisieren | refresh | ανανέωση | |
| Laufzeit | uptime | χρόνος λειτουργίας | |
| Übersicht | overview | επισκόπηση | |
| Übernahme (aus VirtualBox/VMware) | adopt | μεταφορά | Menü „Μεταφορά από _VirtualBox/VMware …“ |
| Import (Hyper-V-Export) | import | εισαγωγή | „Εισαγωγή εξαγωγής Hyper-V“ |
| Umwandlung | conversion | μετατροπή | Knopf „Μετατροπή και δημιουργία VM …“ |
| Prüfung | check | έλεγχος | Plural έλεγχοι; Knopf „Επανέλεγχος“ |
| Schreibzugriff / nur lesbar | write access / read-only | πρόσβαση εγγραφής / μόνο για ανάγνωση | Häkchen „Πρόσβαση εγγραφής“ |
| Zwischenablage | clipboard | Πρόχειρο | großgeschrieben wie Windows |
| Isolarium unterstützen | Support Isolarium | Υποστήριξη του Isolarium | |
| Überweisung | bank transfer | τραπεζική μεταφορά | |
| Übersetzungsfehler melden | Report a translation error | Αναφορά σφάλματος μετάφρασης | |

Weitere feste Formen:

| Deutsch | Englisch | Griechisch | Hinweis |
|---|---|---|---|
| Neu | New | Νέο | Knopf „+ Νέο“ |
| Bearbeiten | Edit | Επεξεργασία | auch in Meldungen („στην «Επεξεργασία»“) |
| Löschen / Entfernen (Eintrag) | Delete / Remove entry | Διαγραφή / Κατάργηση καταχώρησης | |
| Erneut prüfen | Check again | Επανέλεγχος | |
| Beenden (Sandbox) | Stop | Διακοπή | |
| Durchsuchen | Browse | Αναζήτηση … | wie im griechischen Windows |
| Gruppenrichtlinie | Group Policy | πολιτική ομάδας | „τμήμα IT“ für „IT department“ |
| Windows-Features aktivieren oder deaktivieren | Turn Windows features on or off | Ενεργοποίηση ή απενεργοποίηση λειτουργιών των Windows | bitte prüfen |
| Hyper-V-Verwaltungstools | Hyper-V Management Tools | Εργαλεία διαχείρισης Hyper-V | bitte prüfen |
| Hyper-V-Manager | Hyper-V Manager | Διαχείριση Hyper-V | bitte prüfen |
| Datei-Explorer | File Explorer | Εξερεύνηση αρχείων | |
| Papierkorb | Recycle Bin | Κάδος Ανακύκλωσης | |
| UAC-Abfrage | UAC prompt | μήνυμα UAC | bitte prüfen |
| Firmware | firmware | υλικολογισμικό | |
| Gastbetriebssystem | guest operating system | λειτουργικό σύστημα επισκέπτη | |
| Host (Hyper-V) | host | κεντρικός υπολογιστής | |
| Kennung (ID) | ID | αναγνωριστικό | |
| Kein Netzwerk | No network | Χωρίς δίκτυο | |
| Ohne Installationsmedium | No installation media | Χωρίς μέσο εγκατάστασης | |
| Fehler / Warnung / Info | Error / Warning / Info | Σφάλμα / Προειδοποίηση / Πληροφορίες | Plural σφάλματα, προειδοποιήσεις |
