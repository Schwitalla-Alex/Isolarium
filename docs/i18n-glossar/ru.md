## Russisch (ru)

Verbindliche Begriffe und Regeln für die russische Oberfläche von Isolarium. Grundlage ist `docs/i18n-glossar.md`;
übersetzt wird aus der englischen Fassung (`*.en.resx`), der deutsche Text klärt die Bedeutung. Die Texte sind
maschinell übersetzt und nicht von Muttersprachlern durchgesehen.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Höfliche Anrede „вы“ wie im Microsoft-Styleguide für Russisch und in Windows 11: Imperativ Plural in Anweisungen („Выберите файл“, „Введите имя“). „вы/ваш“ mitten im Satz **klein** („ваша учетная запись“). Kein „пожалуйста“ in jeder Meldung. Wo es geht, unpersönlich formulieren („Не удалось запустить виртуальную машину.“, „Отменено.“). |
| Geschlechtsneutralität | Keine Vergangenheitsformen im Singular mit Bezug auf den Benutzer. Plural „вы …-ли“ ist neutral und erlaubt („Нашли ошибку?“). Bevorzugt Partizip/Passiv auf das Objekt bezogen („Профиль удален“, „Файл не найден“). Ausnahme mit Absicht: Ich-Form des Entwicklers in der Spendenseite („я буду благодарен“, maskulin). |
| Knöpfe und Menübefehle | **Infinitiv** wie in Windows/Office russisch: „Запустить“, „Завершить работу“, „Выключить“, „Приостановить“, „Возобновить“, „Подключить“, „Изменить“, „Удалить“, „Обновить“, „Создать VM“. Anweisungen im Fließtext im Imperativ Plural („Выберите …“, „Нажмите «Проверить снова»“). Überschriften, Reiter und Abschnitte als Substantiv („Обзор“, „Контрольные точки“, „Проверки“), laufende Vorgänge als Verbalsubstantiv („Запуск …“, „Проверка …“). Fragen in Dialogen mit Infinitiv: „Удалить виртуальную машину «{name}»?“. Dialogtitel für Dateiauswahl im Imperativ („Выберите ISO-файл …“). |
| Zustände | Zustände einer VM als Kurzpartizip feminin, bezogen auf „виртуальная машина“, wie im Hyper-V-Manager („Выключена“, „Приостановлена“, „Сохранена“), laufend „Работает“; Übergänge als Verbalsubstantiv („Запуск“, „Остановка“, „Сохранение“). Sandbox-Zustände ebenfalls feminin („Готова“, „Работает“). |
| Fälle (Deklination) | Russisch dekliniert. Platzhalter mit Namen (`{name}`, `{file}`, `{path}`, `{switch}`, `{what}`, `{device}`) nur an Stellen, die den Nominativ erlauben: Gattungswort + Anführungszeichen („файл «{file}»“, „папка «{path}»“, „виртуальная машина «{name}»“), Doppelpunkt („Дисков: {count}“, „Копировать в буфер обмена: {label}“), Klammer („Доступ на запись ({what})“) oder `{what}: предоставить общий доступ нельзя, так как …`. Größen ohne Mehrzahlauswahl ebenso über Doppelpunkt („Свободно: {free}, нужно около {required}“). Produktnamen werden nicht dekliniert („в VirtualBox“, „с помощью winget“). |
| Groß-/Kleinschreibung | Satzanfangs-Großschreibung für Knöpfe, Menüs, Überschriften und Beschriftungen. Großgeschrieben nur Satzanfang, Eigen- und Produktnamen sowie Featurenamen in Windows-Schreibweise („Песочница Windows“). „интернет“ im Fließtext klein, als alleinstehende Beschriftung „Интернет“. |
| Anführungszeichen | «…» (Guillemets). Verschachtelt „…“ (U+201E/U+201C). Gerades `"` nur, wo das Zeichen selbst gemeint ist (Liste unzulässiger Zeichen). Keine Leerzeichen innerhalb der Anführungszeichen. |
| Leerzeichen und Striche | Keine Leerzeichen vor `. , ; : ! ?`. Gedankenstrich „ — “ (Geviertstrich mit Leerzeichen, russische Typografie), auch wo das Englische „–“ hat. Bereiche „{min} – {max}“ wie im Original. Prozent mit geschütztem Leerzeichen wie CLDR ru („{percent} %“, U+00A0). |
| Auslassung | Abweichend von der russischen Typografie wie im Original von Isolarium: „ …“ (Leerzeichen + U+2026), damit Knöpfe in allen Sprachen gleich aussehen („Обзор …“, „Проверка …“). |
| Buchstabe ё | Nach Microsoft-Konvention **е** statt ё („удален“, „еще“, „учетная запись“). |
| Platzhalter, ICU | Namen und Anzahl der Platzhalter unverändert, Reihenfolge frei. `select`/`plural`-Struktur erhalten, nur die Texte in den Zweigen übersetzen; `#` bleibt. ICU-Quoting `'…'` aus dem Englischen übernehmen. Apostroph kommt im Russischen praktisch nicht vor; falls doch, nur typografisch ’ (U+2019). |
| Einzahl/Mehrzahl (CLDR ru) | Genau die Kategorien `one`/`few`/`many`/`other`, alle vier angeben; zusätzliche Fälle aus dem Englischen (`=0`) bleiben. `one` = Endziffer 1 außer 11 („1 диск“, „21 диск“), `few` = Endziffer 2–4 außer 12–14 („3 диска“), `many` = 0, 5–20, 25–30 … („5 дисков“, „11 дисков“), `other` = Brüche, Genitiv Singular („1,5 диска“). Weil `one` auch 21, 31 … umfasst, steht in `one` immer `#` statt „ein/eine“ (englisch „One shared folder …“ → „# общая папка …“). Beispiel: `{count, plural, one {# процессор} few {# процессора} many {# процессоров} other {# процессора}}`. Verben und Adjektive richten sich nach der Zahl („# общая папка не имеет пути“, „# общих папок не имеют пути“) – immer die ganze Phrase in jede Kategorie schreiben. |
| Zahlen, Datum, Größen | Nie im Text festschreiben, nur über Platzhalter (Kultur ru-RU: Dezimalkomma, Tausendertrenner geschütztes Leerzeichen). Einheiten wie im Original lateinisch („MB“, „GB“), damit sie zu den formatierten Werten der App passen; im russischen Windows hieße es „МБ/ГБ“ (Review). |
| Abkürzungen | z. B. → „например“, ca./etwa → „около“/„примерно“, höchstens → „не более“, mindestens → „не менее“. „вкл./выкл.“ nur in knappen Statusangaben. „Gen.“ (Spalte) → „Пок.“, CPU → „ЦП“ wie im Hyper-V-Manager („Загрузка ЦП“). |
| Tastenkürzel `_` | Wo das Englische ein `_` hat, genau ein `_` vor einem passenden Buchstaben. Menü „+ Создать“: oberste Ebene „_Виртуальная машина“ (В), „_Песочница“ (П), „_Образ системы“ (О); Untermenü VM „_Создать …“ (С), „_Импортировать экспорт Hyper-V …“ (И), „Перенести из _VirtualBox/VMware …“ (V); Sandbox „_Новый профиль …“ (Н), „Добавить существующий _профиль (.wsb) …“ (П); Abbild „_Создать …“ (С), „Добавить существующий _образ …“ (О). „Создать …“ ist geschlechtsneutral und passt zu VM und Abbild. Dialog Sandbox-Profil: „_Имя профиля“ (И). |
| Länge | Russisch ist 20–40 % länger als Englisch. Knöpfe so kurz wie möglich: „Создать VM“ statt „Создать виртуальную машину“, „Удалить VM“; im Fließtext dagegen „виртуальная машина“ ausschreiben und deklinieren. Hinweise in Klammern knapp („(с подтверждением)“). |
| „To fix:“ | „Решение:“ (einheitlich in allen Prüfmeldungen). |
| Häkchen entfernen | „снимите флажок «…»“. |

### Tasten

| Deutsch | Englisch | Russisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | Пробел | |
| Eingabetaste | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | im Fließtext „клавиша Delete“ |
| F5 | F5 | F5 | „Загрузить список заново (F5)“ |
| Doppelklick | double-click | двойной щелчок | Anweisung „дважды щелкните“ |

### Nicht übersetzt

- Produkt- und Dienstnamen: Isolarium, Hyper-V, Windows, VirtualBox, VMware, QEMU, `qemu-img`, Disk2vhd, Sysinternals Suite, PowerShell, `winget`, `vmconnect`, `Compare-VM`, `Export-VM`, `Convert-VHD`, BitLocker, GitHub, PayPal, Ko-fi, Google Pay, Apple Pay, Google Drive, Apache License 2.0, VMware Tools, VirtualBox Guest Additions. Nicht deklinieren; bei Bedarf mit Gattungswort („встроенная среда PowerShell“, „с помощью winget“, „средство Convert-VHD“). „Microsoft“ im Fließtext als „Майкрософт“ (Microsoft-Konvention).
- „Default Switch“; Gruppen- und Featurenamen in der Form des russischen Windows (siehe Tabelle).
- Formate und Kürzel: VHDX, VHD, VDI, VMDK, ISO, OVA, OVF, `.wsb`, `.vmcx`, UEFI, BIOS, TPM, EFI, MBR, GPT, NTFS, exFAT, FAT32, UNC, UAC, vGPU, VM, IBAN, BIC, SEPA, MB, GB.
- Beschriftungen in Disk2vhd („Use Vhdx“, „Use Volume Shadow Copy“, „VHD File name“, „Create“, „Completed“) und der Hyper-V-Exportordner „Virtual Machines“, der VirtualBox-Ordner „Snapshots“.
- Elementnamen der `.wsb`-Datei („Configuration“, „MemoryInMB“, „HostFolder“, „LogonCommand“, „VirtualSystem“), die Secure-Boot-Vorlagen „Microsoft Windows“, „Microsoft UEFI Certificate Authority“/„Microsoft UEFI CA“.
- Pfade, Befehle, Dateinamen und Kennungen in Platzhaltern; Beispielpfad „C:\Users\WDAGUtilityAccount\Desktop\…“.

### Begriffe

| Deutsch | Englisch | Russisch | Hinweis |
|---|---|---|---|
| virtuelle Maschine (VM) | virtual machine (VM) | виртуальная машина (VM) | feminin; im Fließtext ausschreiben und deklinieren, „VM“ nur auf Knöpfen, in Spalten und Filtern (unveränderlich); „ВМ“ wäre die Microsoft-Kurzform (Review) |
| Checkpoint | checkpoint | контрольная точка | feminin; Plural контрольные точки / контрольных точек; wie Hyper-V-Manager ru |
| Checkpoint anwenden | apply checkpoint | применить контрольную точку | Knopf „Применить“; Tooltip „Вернуть виртуальную машину к …“ |
| Sandbox (Eintrag) | sandbox | песочница | feminin, klein im Fließtext; Plural песочницы |
| Windows Sandbox (Feature) | Windows Sandbox | Песочница Windows | Featurename, großgeschrieben, deklinierbar („Песочницы Windows“) |
| Sandbox-Profil | sandbox profile | профиль песочницы | |
| Freigabe (Ordner für die Sandbox) | shared folder | общая папка | Plural общие папки / общих папок; Verb „предоставить (общий доступ)“; Ordner auf dem Sandbox-Desktop „Общий ресурс“ |
| Startbefehl (nach der Anmeldung) | logon command | команда входа | Beschriftung „Команда после входа (LogonCommand)“ |
| Systemabbild | system image | образ системы | maskulin |
| Abbild (VHDX eines Systems) | image | образ | Plural образы / образов; „процесс создания образа“ für den Imaging-Prozess |
| Festplatte (virtuelle) | hard disk | жесткий диск | „виртуальный жесткий диск“ |
| Differenzplatte | differencing disk | разностный диск | Plural разностные диски / разностных дисков |
| Snapshot (VirtualBox/VMware) | snapshot | снимок | maskulin; Plural снимки / снимков |
| Volume | volume | том | Plural тома / томов |
| Laufwerk | drive | диск | optisches Laufwerk „CD/DVD-дисковод“, USB „USB-диск“ |
| Netzlaufwerk | network drive | сетевой диск | |
| Generation 1/2 | generation | поколение | „поколение 1“, „виртуальная машина поколения 2“; Spalte „Пок.“ |
| Arbeitsspeicher | memory | память | feminin; „объем памяти“ als Subjekt |
| Arbeitsspeicher beim Start | startup memory | память при запуске | Hyper-V-Manager ru evtl. „ОЗУ при запуске“ (Review) |
| dynamischer Arbeitsspeicher | dynamic memory | динамическая память | „Использовать динамическую память“ |
| Prozessor | processor | процессор | „логические процессоры“ |
| Sicherer Start | Secure Boot | безопасная загрузка | Beschriftung „Безопасная загрузка“ |
| virtueller Switch | virtual switch | виртуальный коммутатор | maskulin; „Default Switch“ bleibt; Typen „Внешний/Внутренний/Частный“ |
| Netzwerkkarte | network adapter | сетевой адаптер | maskulin („не подключен“) |
| Integrationsdienste | integration services | службы интеграции | |
| Hyper-V-Administratoren (Gruppe) | Hyper-V Administrators | Администраторы Hyper-V | Gruppenname wie im russischen Windows – bitte prüfen |
| Starten | start | запустить | Status „Запуск …“ |
| Herunterfahren | shut down | завершить работу | Status „Завершение работы …“ |
| Ausschalten | turn off | выключить | Status „Выключение …“ |
| Anhalten | pause | приостановить | Status „Приостановка …“ |
| Fortsetzen | resume | возобновить | Status „Возобновление …“ |
| Verbinden (Konsole) | connect | подключить | wie Hyper-V-Manager „Подключить…“ |
| Aktualisieren | refresh | обновить | |
| Laufzeit | uptime | время работы | |
| Übersicht | overview | обзор | |
| Übernahme (aus VirtualBox/VMware) | adopt | перенести / перенос | Menü „Перенести из _VirtualBox/VMware …“ |
| Import (Hyper-V-Export) | import | импортировать / импорт | „Импортировать экспорт Hyper-V“ |
| Umwandlung | conversion | преобразование | Verb „преобразовать“, Knopf „Преобразовать и создать VM …“ |
| Prüfung | check | проверка | Plural проверки; Knopf „Проверить снова“ |
| Schreibzugriff / nur lesbar | write access / read-only | доступ на запись / только для чтения | Häkchen „Доступ на запись“ |
| Zwischenablage | clipboard | буфер обмена | |
| Isolarium unterstützen | Support Isolarium | Поддержать Isolarium | |
| Überweisung | bank transfer | банковский перевод | |
| Übersetzungsfehler melden | Report a translation error | Сообщить об ошибке перевода | |

Weitere feste Formen:

| Deutsch | Englisch | Russisch | Hinweis |
|---|---|---|---|
| Neu | New | Создать | Knopf „+ Создать“ (wie „Создать“ im Explorer) |
| Bearbeiten | Edit | Изменить | auch in Meldungen („в окне «Изменить»“) |
| Löschen / Entfernen (Eintrag) | Delete / Remove entry | Удалить / Удалить запись | |
| Erneut prüfen | Check again | Проверить снова | |
| Beenden (Sandbox) | Stop | Остановить | |
| Hilfe | Help | Справка | |
| Anwendung beenden | Exit | Выход | |
| Gruppenrichtlinie | Group Policy | групповая политика | „ИТ-отдел“ für „IT department“ |
| Windows-Features aktivieren oder deaktivieren | Turn Windows features on or off | Включение или отключение компонентов Windows | bitte prüfen |
| Hyper-V-Verwaltungstools | Hyper-V Management Tools | Средства управления Hyper-V | bitte prüfen |
| Hyper-V-Manager | Hyper-V Manager | диспетчер Hyper-V | |
| Datei-Explorer | File Explorer | проводник | |
| Papierkorb | Recycle Bin | корзина | „не в корзину“ |
| UAC-Abfrage | UAC prompt | запрос UAC | |
| Firmware | firmware | микропрограмма | |
| Gastbetriebssystem | guest operating system | гостевая операционная система | kurz „гостевая система“ |
| Kennung (ID) | ID | ИД | wie Hyper-V ru („Копировать с новым ИД“) |
| Kein Netzwerk | No network | Нет сети | |
| Ohne Installationsmedium | No installation media | Без установочного носителя | |
| Fehler / Warnung / Info | Error / Warning / Info | Ошибка / Предупреждение / Сведения | Plural ошибки/ошибок, предупреждения/предупреждений |
