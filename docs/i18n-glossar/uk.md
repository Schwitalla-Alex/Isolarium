## Ukrainisch (uk)

Verbindliche Begriffe und Regeln für die ukrainische Oberfläche von Isolarium. Grundlage ist `docs/i18n-glossar.md`;
übersetzt wird aus der englischen Fassung (`*.en.resx`), der deutsche Text klärt die Bedeutung. Eigenständig aus dem
Englischen/Deutschen übersetzt, nicht über das Russische – keine Russizismen („настройки“, „співпадати“ u. Ä.). Die
Texte sind maschinell übersetzt und nicht von Muttersprachlern durchgesehen.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Höfliche Anrede „ви“ (2. Person Plural) wie im Microsoft-Styleguide für Ukrainisch und in Windows 11 („Виберіть файл“, „Ваш обліковий запис“). Pronomen mitten im Satz klein („ваш обліковий запис“), nie „Ви“. Wo es geht, unpersönlich formulieren („Не вдалося запустити VM.“, „Скасовано.“). |
| Geschlechtsneutralität | Keine Vergangenheitsformen mit Bezug auf den Benutzer. Stattdessen unpersönliche Formen auf -но/-то („збережено“, „скасовано“, „видалено“) oder Präsens/Imperativ; Passiv mit dem Objekt als Subjekt („Файл буде видалено“). |
| Knöpfe und Menübefehle | **Infinitiv** wie in Windows 11 auf Ukrainisch: „Запустити“, „Завершити роботу“, „Вимкнути“, „Призупинити“, „Відновити“, „Підключитися“, „Редагувати“, „Видалити“, „Оновити“, „Створити VM“. Anweisungen im Fließtext im Imperativ Plural („Виберіть …“, „Введіть …“, „Спробуйте ще раз.“). Überschriften, Reiter und Abschnitte als Substantiv („Огляд“, „Контрольні точки“, „Перевірки“), laufende Vorgänge als Verbalsubstantiv („Запуск …“, „Перевірка …“). Fragen in Dialogen mit Infinitiv: „Видалити віртуальну машину «{name}»?“. |
| Zustände | Zustände einer VM als Partizip feminin, bezogen auf „віртуальна машина“ („Вимкнена“, „Призупинена“, „Збережена“), laufend „Працює“; Übergänge als Verbalsubstantiv („Запуск“, „Зупинення“, „Збереження“). Sandbox-Zustände ebenfalls feminin („Готова“, „Працює“). Checkpoint-Typen feminin („Стандартна“, „Робоча“). |
| Groß-/Kleinschreibung | Satzanfangs-Großschreibung für Knöpfe, Menüs, Überschriften und Beschriftungen. Großgeschrieben nur Satzanfang, Eigen- und Produktnamen sowie Featurenamen in Windows-Schreibweise („Пісочниця Windows“, „Диспетчер Hyper-V“, „Провідник“). „інтернет“ klein (Правопис 2019). |
| Anführungszeichen | «…» (U+00AB/U+00BB), verschachtelt „…“ (U+201E/U+201C). Gerades `"` nur, wo das Zeichen selbst gemeint ist (Liste unzulässiger Zeichen). Keine Leerzeichen innerhalb der Anführungszeichen. |
| Apostroph | Teil der Rechtschreibung (пам’ять, комп’ютер, ім’я, об’єкт): immer ’ (U+2019), nie das gerade ' – ein gerades ' vor `{ } #` würde den Rest als ICU-Literal verschlucken. |
| Leerzeichen und Striche | Keine Leerzeichen vor `. , ; : ! ?`. Halbgeviertstrich mit Leerzeichen als Gedankenstrich („Isolarium – бракує дозволу“). Prozent ohne Leerzeichen („{percent}%“, wie CLDR uk). |
| Auslassung | Abweichend vom StudyScope-Glossar und der ukrainischen Typografie wie im Original von Isolarium: „ …“ (Leerzeichen + U+2026), damit Knöpfe in allen Sprachen gleich aussehen („Огляд …“, „Перевірка …“). |
| Platzhalter, ICU | Namen und Anzahl der Platzhalter unverändert, Reihenfolge frei. `select`/`plural`-Struktur erhalten, nur die Texte in den Zweigen übersetzen; `#` bleibt. ICU-Quoting `'…'` aus dem Englischen übernehmen. |
| Einzahl/Mehrzahl (CLDR uk) | Genau die Kategorien `one`/`few`/`many`/`other`, alle vier angeben, nie `=1` statt `one`; zusätzliche Fälle aus dem Englischen (`=0`) bleiben. `one` = 1, 21, 31 … außer 11 („1 диск“, „21 диск“), `few` = Endziffer 2–4 außer 12–14 („3 диски“), `many` = 0, 5–20, 25–30 … sowie 11–14 („5 дисків“, „11 дисків“), `other` = Brüche, Genitiv Singular („1,5 диска“). Beispiel: `{count, plural, one {# процесор} few {# процесори} many {# процесорів} other {# процесора}}`. Weil `one` auch 21 umfasst, steht im Zweig `one` immer `#` statt eines Zahlworts („VM має # знімок.“). Verben und Adjektive richten sich nach der Zahl („# спільна папка не має …“, „# спільних папок не мають …“) – immer die ganze Phrase in jede Kategorie schreiben. |
| Fälle bei Platzhaltern | Ukrainisch hat sieben Fälle. Namen (`{name}`, `{file}`, `{path}`, `{switch}`, `{what}`, `{device}`) nur an Stellen, an denen der Nominativ stehen kann oder die Form gleich bleibt: Gattungswort + Anführungszeichen („файл «{file}»“, „віртуальна машина «{name}»“), Doppelpunkt („Дисків: {count}“, „Копіювати в буфер обміну: {label}“), Klammer („Доступ на запис ({what}) неможливий“) oder „{what}: спільний доступ неможливий, оскільки …“. Zahlen mit Einheit ohne Mehrzahlauswahl ebenso über Doppelpunkt („Вільно: {free}, потрібно приблизно {required}“). Produktnamen werden nicht dekliniert („у VirtualBox“, „з Hyper-V“). |
| Zahlen, Datum, Größen | Nie im Text festschreiben, nur über Platzhalter (Kultur uk-UA: Dezimalkomma, Tausendertrenner geschütztes Leerzeichen). Einheiten wie im ukrainischen Windows „МБ“, „ГБ“, „ТБ“ (seit Dezember 2026, zentral in `ByteUnits`; vorher MB/GB), auch in Feldbeschriftungen. |
| Abkürzungen | z. B. → „напр.“, ca./etwa → „приблизно“, höchstens → „не більше“, Tage in der Laufzeit → „дн.“. „увімк./вимк.“ nur in knappen Statusangaben. |
| Tastenkürzel `_` | Wo das Englische ein `_` hat, genau ein `_` vor einem passenden (kyrillischen oder lateinischen) Buchstaben. Menü „+ Створити“: oberste Ebene „_Віртуальна машина“ (В), „_Пісочниця“ (П), „_Образ системи“ (О); Untermenü VM „_Створити з нуля …“ (С), „_Імпортувати експорт Hyper-V …“ (І), „Перенести з _VirtualBox/VMware …“ (V); Sandbox „_Новий профіль …“ (Н), „_Додати наявний профіль (.wsb) …“ (Д); Abbild „_Створити з нуля …“ (С), „_Додати наявний образ …“ (Д). „Створити з нуля“ ist geschlechtsneutral und passt zu VM (feminin) und Abbild (maskulin). |
| Länge | Ukrainisch ist etwa 15–30 % länger als Englisch. Knöpfe so kurz wie möglich: „Створити VM“ statt „Створити віртуальну машину“, „Видалити VM“; im Fließtext dagegen „віртуальна машина“ ausschreiben, wo der Satz es verlangt. Spalte „Generation“ als „Пок.“. |
| „To fix:“ | „Рішення:“ (einheitlich in allen Prüfmeldungen). |
| Häkchen entfernen | „зніміть позначку «…»“. |

### Tasten

| Deutsch | Englisch | Ukrainisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | Пробіл | |
| Eingabetaste | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | im Fließtext „клавіша Delete“ |
| F5 | F5 | F5 | „Завантажити список повторно (F5)“ |
| Doppelklick | double-click | подвійне клацання | Anweisung „двічі клацніть“ |

### Nicht übersetzt

- Produkt- und Dienstnamen: Isolarium, Hyper-V, Windows, VirtualBox, VMware, QEMU, `qemu-img`, Disk2vhd, Sysinternals Suite, PowerShell, `winget`, `vmconnect`, `Compare-VM`, `Export-VM`, `Convert-VHD`, BitLocker, GitHub, PayPal, Ko-fi, Google Pay, Apple Pay, Google Drive, Apache License 2.0, VirtualBox Guest Additions, VMware Tools. Nicht deklinieren; bei Bedarf mit Gattungswort („засіб Convert-VHD“, „вбудований PowerShell“, „за допомогою winget“).
- „Default Switch“; Gruppen- und Featurenamen in der Form des ukrainischen Windows (siehe Tabelle).
- Formate und Kürzel: VHDX, VHD, VDI, VMDK, ISO, OVA, OVF, `.wsb`, `.vmcx`, UEFI, BIOS, TPM, EFI, MBR, GPT, NTFS, exFAT, FAT32, UNC, UAC, vGPU, CPU, VM, IBAN, BIC, SEPA, VPN, XML.
- Beschriftungen in Disk2vhd („Use Vhdx“, „Use Volume Shadow Copy“, „VHD File name“, „Create“, „Completed“) und der Hyper-V-Exportordner „Virtual Machines“, der Ordner „Snapshots“ von VirtualBox, „Snapshot Manager“ von VMware.
- Elementnamen der `.wsb`-Datei („Configuration“, „MemoryInMB“, „HostFolder“, „LogonCommand“), „VirtualSystem“ in OVF, die Secure-Boot-Vorlagen „Microsoft Windows“, „Microsoft UEFI Certificate Authority“/„Microsoft UEFI CA“.
- Pfade, Befehle, Dateinamen und Kennungen in Platzhaltern; Beispielpfad „C:\Users\WDAGUtilityAccount\Desktop\…“.

### Begriffe

| Deutsch | Englisch | Ukrainisch | Hinweis |
|---|---|---|---|
| virtuelle Maschine (VM) | virtual machine (VM) | віртуальна машина (VM) | feminin; im Fließtext ausschreiben und deklinieren, „VM“ auf Knöpfen, in Spalten und knappen Meldungen (unveränderlich) |
| Checkpoint | checkpoint | контрольна точка | feminin; Plural контрольні точки / контрольних точок; wie Диспетчер Hyper-V uk |
| Checkpoint anwenden | apply checkpoint | застосувати контрольну точку | Knopf „Застосувати“; Tooltip „Повернути VM до …“ |
| Sandbox (Eintrag) | sandbox | пісочниця | feminin, klein im Fließtext; Plural пісочниці |
| Windows Sandbox (Feature) | Windows Sandbox | Пісочниця Windows | Featurename, großgeschrieben, deklinierbar („Пісочницю Windows“) – bitte prüfen |
| Sandbox-Profil | sandbox profile | профіль пісочниці | |
| Freigabe (Ordner für die Sandbox) | shared folder | спільна папка | Plural спільні папки / спільних папок; Verb „надати спільний доступ“; Ordner auf dem Sandbox-Desktop „Спільний ресурс“ |
| Startbefehl (nach der Anmeldung) | logon command | команда входу | Beschriftung „Команда після входу (LogonCommand)“ |
| Systemabbild | system image | образ системи | maskulin |
| Abbild (VHDX eines Systems) | image | образ | Plural образи / образів; „процес створення образу“ für den Imaging-Prozess |
| Festplatte (virtuelle) | hard disk | жорсткий диск | „віртуальний жорсткий диск“ |
| Differenzplatte | differencing disk | диференційний диск | Plural диференційні диски / диференційних дисків – bitte prüfen |
| Snapshot (VirtualBox/VMware) | snapshot | знімок | maskulin; Plural знімки / знімків |
| Volume | volume | том | Plural томи / томів |
| Laufwerk | drive | диск | optisches Laufwerk „дисковод CD/DVD“ |
| Netzlaufwerk | network drive | мережний диск | |
| Generation 1/2 | generation | покоління | „покоління 1“, „VM покоління 2“; Spalte „Пок.“ |
| Arbeitsspeicher | memory | пам’ять | feminin |
| Arbeitsspeicher beim Start | startup memory | пам’ять під час запуску | bitte prüfen (Hyper-V uk) |
| dynamischer Arbeitsspeicher | dynamic memory | динамічна пам’ять | „Використовувати динамічну пам’ять“ |
| Prozessor | processor | процесор | „логічні процесори“ |
| Sicherer Start | Secure Boot | безпечне завантаження | Beschriftung „Безпечне завантаження“ |
| virtueller Switch | virtual switch | віртуальний комутатор | maskulin; „Default Switch“ bleibt |
| Netzwerkkarte | network adapter | мережний адаптер | maskulin |
| Integrationsdienste | integration services | служби інтеграції | |
| Hyper-V-Administratoren (Gruppe) | Hyper-V Administrators | Адміністратори Hyper-V | Gruppenname wie im ukrainischen Windows – bitte prüfen |
| Starten | start | запустити | Status „Запуск …“ |
| Herunterfahren | shut down | завершити роботу | Status „Завершення роботи …“ |
| Ausschalten | turn off | вимкнути | Status „Вимкнення …“ |
| Anhalten | pause | призупинити | Status „Призупинення …“ |
| Fortsetzen | resume | відновити | Status „Відновлення …“ |
| Verbinden (Konsole) | connect | підключитися | |
| Aktualisieren | refresh | оновити | |
| Laufzeit | uptime | час роботи | |
| Übersicht | overview | огляд | |
| Übernahme (aus VirtualBox/VMware) | adopt | перенести / перенесення | Menü „Перенести з _VirtualBox/VMware …“ |
| Import (Hyper-V-Export) | import | імпортувати | „Імпортувати експорт Hyper-V“ |
| Umwandlung | conversion | перетворення | Verb „перетворити“, Knopf „Перетворити й створити VM …“ |
| Prüfung | check | перевірка | Plural перевірки; Knopf „Перевірити ще раз“ |
| Schreibzugriff / nur lesbar | write access / read-only | доступ на запис / лише читання | Häkchen „Доступ на запис“ |
| Zwischenablage | clipboard | буфер обміну | |
| Isolarium unterstützen | Support Isolarium | Підтримати Isolarium | |
| Überweisung | bank transfer | банківський переказ | |
| Übersetzungsfehler melden | Report a translation error | Повідомити про помилку перекладу | |

Weitere feste Formen:

| Deutsch | Englisch | Ukrainisch | Hinweis |
|---|---|---|---|
| Neu | New | Створити | Knopf „+ Створити“ (wie „Створити“ in Windows) |
| Bearbeiten | Edit | Редагувати | auch in Meldungen („у розділі «Редагувати»“) |
| Löschen / Entfernen (Eintrag) | Delete / Remove entry | Видалити / Видалити запис | |
| Erneut prüfen | Check again | Перевірити ще раз | |
| Beenden (Sandbox) | Stop | Зупинити | Status „Зупинення …“ |
| Installieren | Install | Інсталювати | wie Windows uk |
| Durchsuchen … | Browse … | Огляд … | wie Windows-Dateidialoge |
| Gruppenrichtlinie | Group Policy | групова політика | „ІТ-відділ“ für „IT department“ |
| Windows-Features aktivieren oder deaktivieren | Turn Windows features on or off | Увімкнення або вимкнення компонентів Windows | bitte prüfen |
| Hyper-V-Verwaltungstools | Hyper-V Management Tools | Засоби керування Hyper-V | bitte prüfen |
| Hyper-V-Manager | Hyper-V Manager | Диспетчер Hyper-V | bitte prüfen |
| Datei-Explorer | File Explorer | Провідник | |
| Papierkorb | Recycle Bin | кошик | |
| Systemsteuerung | Control Panel | Панель керування | |
| UAC-Abfrage | UAC prompt | запит UAC | |
| Firmware | firmware | мікропрограма | |
| Gastbetriebssystem | guest operating system | гостьова операційна система | kurz „гостьова система“ |
| Host | host | вузол | „вузол Hyper-V“ |
| Kennung (ID) | ID | ідентифікатор | |
| Kein Netzwerk | No network | Без мережі | |
| Ohne Installationsmedium | No installation media | Без інсталяційного носія | |
| Standard (Speicherort) | Default | За замовчуванням | |
| Fehler / Warnung / Info | Error / Warning / Info | Помилка / Попередження / Відомості | Plural помилки/помилок, попередження/попереджень |
