## Bulgarisch (bg)

Verbindliche Begriffe und Regeln für die bulgarische Oberfläche von Isolarium. Grundlage ist `docs/i18n-glossar.md`;
übersetzt wird aus der englischen Fassung (`*.en.resx`), der deutsche Text klärt die Bedeutung. Orientierung:
Microsoft-Styleguide für Bulgarisch und die Terminologie von Windows 11/Hyper-V (bg-BG). Die Texte sind maschinell
übersetzt und nicht von Muttersprachlern durchgesehen.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Höfliche Anrede in der 2. Person Plural („Вие“-Form) in Meldungen, Hinweisen und Anleitungen, wie in Windows 11: „Изберете файл.“, „Проверете …“, „Въведете име.“ Pronomen nur wo nötig und mitten im Satz klein („вашият потребителски акаунт“). Wo es geht, unpersönlich formulieren („Виртуалната машина не можа да бъде стартирана.“, „Отменено.“). |
| Geschlechtsneutralität | Keine Formen, die das Geschlecht des Benutzers verraten (kein „записал/записала“). Passiv bzw. Partizip am Objekt („Файлът е изтрит.“) oder die Вие-Form („сте добавени“ ist im Plural neutral). Ausnahme: Ich-Form des Entwicklers im Unterstützen-Dialog („ще бъда благодарен“). |
| Knöpfe und Menübefehle | Imperativ 2. Person Singular wie in Windows-Befehlen: „Стартирай“, „Изключи“, „Свържи“, „Редактирай“, „Изтрий“, „Обнови“, „Създай VM“, „Провери отново“; „Abbrechen“ als „Отказ“ (Windows-Standard), „Pause“ als Substantiv „Пауза“. Ausnahme wie in StudyScope: „Подкрепете Isolarium“ (Bitte an den Benutzer). Überschriften, Dialogtitel und Abschnitte als Substantiv bzw. Verbalsubstantiv („Общ преглед“, „Контролни точки“, „Изтриване на виртуалната машина“), laufende Vorgänge als Verbalsubstantiv („Стартиране …“, „Проверка …“). Fragen in Dialogen mit „Да се …?“ oder „Искате ли да …?“. |
| Zustände | Zustände einer VM feminin, bezogen auf „виртуална машина“ („Изключена“, „Записана“, „На пауза“, „Работи“); Übergänge als Verbalsubstantiv („Стартиране“, „Спиране“). Sandbox-Zustände maskulin, bezogen auf „пясъчник“ („Готов“, „Работи“). |
| Bestimmter Artikel und Platzhalter | Bulgarisch hängt den Artikel an. Nie einen Artikel an einen Platzhalter hängen; stattdessen Gattungswort mit Artikel davor („файлът „{file}““, „папката „{folder}““, „виртуалната машина „{name}““) oder Doppelpunkt („Дискове: {count}“, „Свободно: {free}“). Bei `{what}`/`{device}` (Genus unbekannt): „{what}: не може да се сподели, защото …“, „Достъпът за запис ({what}) …“. Produktnamen werden nicht flektiert. Voller/kurzer Artikel (-ът/-а) nach der Schulregel (Subjekt → voller Artikel). |
| Groß-/Kleinschreibung | Satzanfangs-Großschreibung für Knöpfe, Menüs, Überschriften und Beschriftungen. Groß nur Satzanfang, Eigen- und Produktnamen sowie feste Windows-Namen („Файлов мениджър“, „Администратори на Hyper-V“). „интернет“ im Fließtext klein, als alleinstehende Beschriftung „Интернет“. |
| Anführungszeichen | „…“ (U+201E unten, U+201C oben), wie im Bulgarischen üblich und bei Microsoft bg. Verschachtelt «…». Gerades `"` nur, wo das Zeichen selbst gemeint ist (Liste unzulässiger Zeichen). |
| Leerzeichen und Striche | Keine Leerzeichen vor `. , ; : ! ?`. Halbgeviertstrich mit Leerzeichen als Gedankenstrich („Isolarium – липсва разрешение“). Prozent ohne Leerzeichen („{percent}%“, CLDR bg). |
| Auslassung | Abweichend von StudyScope (dort ohne Leerzeichen) wie im Original von Isolarium: „ …“ (Leerzeichen + U+2026), damit Knöpfe in allen Sprachen gleich aussehen („Преглед …“, „Проверка …“). |
| Platzhalter, ICU | Namen und Anzahl der Platzhalter unverändert, Reihenfolge frei. `select`/`plural`-Struktur erhalten, nur die Texte in den Zweigen übersetzen; `#` bleibt. ICU-Quoting `'…'` aus dem Englischen übernehmen. Apostroph sonst nur typografisch ’ (U+2019); im Bulgarischen kommt es praktisch nicht vor. |
| Einzahl/Mehrzahl (CLDR bg) | Genau `one` und `other`; zusätzliche Fälle aus dem Englischen (`=0`) bleiben. `one` = 1, `other` = alles andere. Maskuline unbelebte Substantive nach Zahlen in der Zählform auf -а/-я („3 диска“, „2 процесора“, „5 тома“), feminine/neutrale im normalen Plural („3 контролни точки“, „2 предупреждения“, „5 секунди“). Verben und Adjektive in jeder Kategorie mitführen („Една споделена папка няма път …“ / „# споделени папки нямат път …“). Beispiel: `{count, plural, one {# процесор} other {# процесора}}`. |
| Zahlen, Datum, Größen | Nie im Text festschreiben, nur über Platzhalter (Kultur bg-BG: Dezimalkomma, Tausendertrenner geschütztes Leerzeichen). Einheiten wie im Original von Isolarium („MB“, „GB“) – abweichend von StudyScope („МБ“), weil sie in Isolarium auch in Feldbeschriftungen wie „Памет (MB)“ und neben Hyper-V-Werten stehen. Tage in der Laufzeit „дн.“. |
| Abkürzungen | z. B. → „напр.“, ca./etwa → „около“, höchstens → „най-много“, ID → „ИД“. Spaltenkopf Generation „Пок.“. |
| Tastenkürzel `_` | Wo das Englische ein `_` hat, genau ein `_` vor einem passenden Buchstaben. Menü „+ Създай“: oberste Ebene „_Виртуална машина“ (В), „_Пясъчник“ (П), „_Системен образ“ (С); Untermenü VM „_Създай отначало …“ (С), „_Импортирай експорт на Hyper-V …“ (И), „Пренеси от _VirtualBox/VMware …“ (V); Sandbox „_Нов профил …“ (Н), „Добави _съществуващ профил (.wsb) …“ (С); Abbild „_Създай отначало …“ (С), „Добави _наличен образ …“ (Н). „Създай отначало“ ist genusneutral und passt zu VM und Abbild. |
| Länge | Bulgarisch ist etwa 20–35 % länger als Englisch. Knöpfe so kurz wie möglich: „Създай VM“, „Изтрий VM“; im Fließtext „виртуална машина“ ausschreiben. |
| „To fix:“ | „Решение:“ (einheitlich in allen Prüfmeldungen). |
| Häkchen entfernen | „махнете отметката „…““; Häkchen setzen „отметнете „…““. |

### Tasten

| Deutsch | Englisch | Bulgarisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | Интервал | im Fließtext „клавиша за интервал“ |
| Eingabetaste | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | im Fließtext „клавиша Delete“ |
| F5 | F5 | F5 | „Зареди списъка отново (F5)“ |
| Doppelklick | double-click | двукратно щракване | Anweisung „щракнете двукратно“ |

### Nicht übersetzt

- Produkt- und Dienstnamen: Isolarium, Hyper-V, Windows, Windows Sandbox, VirtualBox, VMware, QEMU, `qemu-img`, Disk2vhd, Sysinternals Suite, PowerShell, `winget`, `vmconnect`, `Compare-VM`, `Export-VM`, `Convert-VHD`, BitLocker, GitHub, PayPal, Ko-fi, Google Pay, Apple Pay, Google Drive, Apache License 2.0. Nicht flektieren; bei Bedarf mit Gattungswort („функцията Windows Sandbox“, „вграденият PowerShell“, „с winget“).
- „Windows Sandbox“ bleibt als Featurename unübersetzt (so im bulgarischen Windows, bitte prüfen); der einzelne Eintrag in Isolarium heißt „пясъчник“.
- „Default Switch“; Gruppen- und Featurenamen in der Form des bulgarischen Windows (siehe Tabelle).
- Formate und Kürzel: VHDX, VHD, VDI, VMDK, ISO, OVA, OVF, `.wsb`, `.vmcx`, UEFI, BIOS, TPM, EFI, MBR, GPT, NTFS, exFAT, FAT32, UNC, UAC, vGPU, VM, IBAN, BIC, SEPA, MB, GB.
- Beschriftungen in Disk2vhd („Use Vhdx“, „Use Volume Shadow Copy“, „VHD File name“, „Create“, „Completed“) und der Hyper-V-Exportordner „Virtual Machines“, der Ordner „Snapshots“ von VirtualBox.
- Elementnamen der `.wsb`-Datei („Configuration“, „MemoryInMB“, „HostFolder“, „LogonCommand“), die Secure-Boot-Vorlagen „Microsoft Windows“, „Microsoft UEFI Certificate Authority“/„Microsoft UEFI CA“, „VirtualBox Guest Additions“, „VMware Tools“, „Snapshot Manager“.
- Pfade, Befehle, Dateinamen und Kennungen in Platzhaltern; Beispielpfad „C:\Users\WDAGUtilityAccount\Desktop\…“.

### Begriffe

| Deutsch | Englisch | Bulgarisch | Hinweis |
|---|---|---|---|
| virtuelle Maschine (VM) | virtual machine (VM) | виртуална машина (VM) | feminin; im Fließtext ausschreiben („виртуалната машина“), „VM“ nur auf Knöpfen und in Spalten (unveränderlich) |
| Checkpoint | checkpoint | контролна точка | feminin; Plural контролни точки; wie Hyper-V-Manager bg |
| Checkpoint anwenden | apply checkpoint | приложи контролната точка | Knopf „Приложи“; Tooltip „Върни виртуалната машина към …“ |
| Sandbox (Eintrag) | sandbox | пясъчник | maskulin, klein im Fließtext; Plural пясъчници |
| Windows Sandbox (Feature) | Windows Sandbox | Windows Sandbox | unübersetzt; „функцията Windows Sandbox“, wo ein Genus nötig ist – bitte prüfen |
| Sandbox-Profil | sandbox profile | профил на пясъчник | |
| Freigabe (Ordner für die Sandbox) | shared folder | споделена папка | Plural споделени папки; Ordner auf dem Sandbox-Desktop „Споделено“ |
| Startbefehl (nach der Anmeldung) | logon command | команда при влизане | Beschriftung „Команда след влизане (LogonCommand)“ |
| Systemabbild | system image | системен образ | maskulin |
| Abbild (VHDX eines Systems) | image | образ | Plural образи; „процесът за създаване на образа“ für den Imaging-Prozess |
| Festplatte (virtuelle) | hard disk | твърд диск | „виртуален твърд диск“; Zählform „2 твърди диска“ |
| Differenzplatte | differencing disk | диференциращ диск | Plural диференциращи дискове, Zählform „# диференциращи диска“ |
| Snapshot (VirtualBox/VMware) | snapshot | моментна снимка | feminin; Plural моментни снимки |
| Volume | volume | том | Zählform „# тома“ |
| Laufwerk | drive | устройство | neutrum; optisches Laufwerk „CD/DVD устройство“ |
| Netzlaufwerk | network drive | мрежово устройство | |
| Generation 1/2 | generation | поколение | „поколение 1“, „виртуална машина от поколение 2“ |
| Arbeitsspeicher | memory | памет | feminin |
| Arbeitsspeicher beim Start | startup memory | стартова памет | |
| dynamischer Arbeitsspeicher | dynamic memory | динамична памет | „Използвай динамична памет“ |
| Prozessor | processor | процесор | „логически процесори“; Zählform „# процесора“ |
| Sicherer Start | Secure Boot | защитено зареждане | Beschriftung „Защитено зареждане“ |
| virtueller Switch | virtual switch | виртуален комутатор | maskulin; „Default Switch“ bleibt; Typen „Външен/Вътрешен/Частен“ |
| Netzwerkkarte | network adapter | мрежов адаптер | maskulin („не е свързан“) |
| Integrationsdienste | integration services | услуги за интеграция | |
| Hyper-V-Administratoren (Gruppe) | Hyper-V Administrators | Администратори на Hyper-V | Gruppenname wie im bulgarischen Windows – bitte prüfen |
| Starten | start | стартирай | Status „Стартиране …“ |
| Herunterfahren | shut down | завърши работа | Status „Завършване на работата …“; bewusst verschieden von „Изключи“ |
| Ausschalten | turn off | изключи | Status „Изключване …“ |
| Anhalten | pause | пауза | Knopf „Пауза“; Status „Поставяне на пауза …“ |
| Fortsetzen | resume | продължи | Status „Възобновяване …“ |
| Verbinden (Konsole) | connect | свържи | |
| Aktualisieren | refresh | обнови | |
| Laufzeit | uptime | време на работа | |
| Übersicht | overview | общ преглед | |
| Übernahme (aus VirtualBox/VMware) | adopt | пренеси / пренасяне | Menü „Пренеси от _VirtualBox/VMware …“ |
| Import (Hyper-V-Export) | import | импортирай | „Импортирай експорт на Hyper-V“ |
| Umwandlung | conversion | преобразуване | Verb „преобразувай“, Knopf „Преобразувай и създай VM …“ |
| Prüfung | check | проверка | Plural проверки; Knopf „Провери отново“ |
| Schreibzugriff / nur lesbar | write access / read-only | достъп за запис / само за четене | Häkchen „Достъп за запис“ |
| Zwischenablage | clipboard | клипборд | |
| Isolarium unterstützen | Support Isolarium | Подкрепете Isolarium | |
| Überweisung | bank transfer | банков превод | |
| Übersetzungsfehler melden | Report a translation error | Съобщи за грешка в превода | |

Weitere feste Formen:

| Deutsch | Englisch | Bulgarisch | Hinweis |
|---|---|---|---|
| Neu | New | Създай | Knopf „+ Създай“ (wie „Създай“ im Kontextmenü des Explorers) |
| Bearbeiten | Edit | Редактирай | auch in Meldungen („чрез „Редактирай““) |
| Löschen / Entfernen (Eintrag) | Delete / Remove entry | Изтрий / Премахни записа | |
| Erneut prüfen | Check again | Провери отново | |
| Beenden (Sandbox) | Stop | Спри | |
| Speichern | Save | Запиши | |
| Durchsuchen | Browse | Преглед … | |
| Gruppenrichtlinie | Group Policy | групова политика | „ИТ отделът“ für „IT department“ |
| Windows-Features aktivieren oder deaktivieren | Turn Windows features on or off | Включване или изключване на функции на Windows | bitte prüfen |
| Hyper-V-Verwaltungstools | Hyper-V Management Tools | Инструменти за управление на Hyper-V | bitte prüfen |
| Hyper-V-Manager | Hyper-V Manager | диспечер на Hyper-V | bitte prüfen |
| Datei-Explorer | File Explorer | Файлов мениджър | |
| Papierkorb | Recycle Bin | кошче | |
| UAC-Abfrage | UAC prompt | подкана на UAC | |
| Firmware | firmware | фърмуер | |
| Gastbetriebssystem | guest operating system | операционна система за гост | |
| Kein Netzwerk | No network | Без мрежа | |
| Ohne Installationsmedium | No installation media | Без инсталационен носител | |
| Fehler / Warnung / Info | Error / Warning / Info | Грешка / Предупреждение / Информация | Plural грешки, предупреждения |
