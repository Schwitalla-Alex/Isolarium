## Arabisch (ar)

Verbindliche Begriffe und Regeln für die arabische Oberfläche von Isolarium (Modernes Hocharabisch, Kultur `ar`).
Grundlage sind `docs/i18n-glossar.md` und das arabische Glossar von StudyScope (Anrede, Verbalnomen, Mehrzahl,
Satzzeichen). Übersetzt wird aus der englischen Fassung (`*.en.resx`), der deutsche Text klärt die Bedeutung; Vorbild
sind der Microsoft-Styleguide für Arabisch sowie Windows 11 und der Hyper-V-Manager auf Arabisch. Die Texte sind
maschinell übersetzt und nicht von Muttersprachlern durchgesehen. Arabisch läuft von rechts nach links: Jedes Fenster
bekommt `FlowDirection="RightToLeft"` (siehe `docs/Entscheidungen.md`, „Welle 3“).

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede und Geschlecht | Möglichst **geschlechtsneutral und unpersönlich** (wie StudyScope). Keine Formen wie „اختر/اختاري“ oder „(ـة)“. Meldungen im Passiv bzw. mit unpersönlichem Verb: „تعذّر بدء تشغيل الجهاز الظاهري.“, „تم إلغاء العملية.“, „الملف غير موجود.“. |
| Anweisungen | **Erste Wahl:** „يرجى“ + Verbalnomen („يرجى تحديد مجلد آخر.“), aber nicht in jeder kurzen Meldung – wo es geht, die Lage beschreiben. **Nur wenn ein Imperativ unvermeidlich ist** (kurze Tooltips): Imperativ maskulin Singular als generische Form („انقر نقرًا مزدوجًا لفتح الجهاز“), nie gemischt mit Plural oder Femininum. „To fix:“ heißt einheitlich „الحل:“. |
| Knöpfe und Menübefehle | **Verbalnomen (مصدر)** wie in Windows und im Hyper-V-Manager: „تشغيل“, „إيقاف التشغيل“, „إطفاء“, „إيقاف مؤقت“, „استئناف“, „اتصال“, „تحرير“, „حذف“, „تحديث“, „إنشاء جهاز ظاهري“. Überschriften, Reiter und Spalten als Substantiv („نظرة عامة“, „نقاط التحقق“, „الحالة“). Laufende Vorgänge mit „جارٍ“ + Verbalnomen: „جارٍ بدء التشغيل …“, „جارٍ الفحص …“. Fragen in Dialogtiteln mit Verbalnomen: „حذف الجهاز الظاهري «{name}»؟“. |
| Abgeschlossene Vorgänge | „تم“ / „تمت“ + Verbalnomen („تم حذف نقطة التحقق.“, „تمت إضافة الصورة.“) – so hängt kein Verb von Geschlecht oder Zahl ab. „تمت“ vor Verbalnomen auf ـة, sonst „تم“. |
| Zustände | Zustände einer VM maskulin, bezogen auf „الجهاز الظاهري“: „قيد التشغيل“, „متوقف“, „محفوظ“, „متوقف مؤقتًا“, „غير معروف“; Übergänge mit „جارٍ“ („جارٍ بدء التشغيل“, „جارٍ الإيقاف“, „جارٍ الحفظ“). Sandbox-Zustände feminin, bezogen auf „البيئة المعزولة“ („جاهزة“, „قيد التشغيل“). |
| Vokalzeichen | **Keine** Vokalzeichen. Ausnahmen wie StudyScope: Schadda zur Eindeutigkeit („تعذّر“, „مفعّل“, „محدّد“), Tanwin Fatha auf Adverbien als „ًا“ („حاليًا“, „تلقائيًا“, „أيضًا“, „# قرصًا“), das feste „جارٍ“. |
| Satzzeichen | Arabisches Komma **،** (U+060C), Semikolon **؛** (U+061B), Fragezeichen **؟** (U+061F); Punkt, Doppelpunkt, Ausrufezeichen lateinisch. Kein Leerzeichen davor, eines danach. In Listen unzulässiger Zeichen, Dateifiltern, Pfaden und Befehlen bleiben die lateinischen Zeichen. |
| Anführungszeichen | **«…»** ohne Leerzeichen innen: «إعدادات Hyper-V». Verschachtelt “…”. Nie gerade `"` im Fließtext (nur in Listen unzulässiger Zeichen); kein gerades `'` (ICU-Literal). |
| Auslassung | Wie im Original von Isolarium **„ …“** (Leerzeichen + U+2026), damit Knöpfe in allen Sprachen gleich aussehen („استعراض …“, „جارٍ الفحص …“) – abweichend von StudyScope. |
| Ziffern und Zahlen | Immer **lateinische Ziffern** (Zahlen kommen ohnehin nur über Platzhalter und die Kultur `ar`). Prozent direkt an der Zahl: „{percent}%“. Einheiten ausgeschrieben wie im arabischen Windows: „ميغابايت“, „غيغابايت“, „تيرابايت“ (seit Dezember 2026, zentral in `ByteUnits`; vorher MB/GB); nach der Zahl („{size} غيغابايت“ bzw. Platzhalter mit Einheit). |
| Einzahl/Mehrzahl (CLDR ar) | **Alle sechs Kategorien** in jeder `plural`-Auswahl: `zero` (0), `one` (1), `two` (2), `few` (3–10, 103–110 …: Plural im Genitiv), `many` (11–99 …: Akkusativ Singular mit Tanwin), `other` (100–102, Brüche …: Genitiv Singular). Beispiel: `{count, plural, zero {لا توجد أقراص} one {قرص واحد} two {قرصان} few {# أقراص} many {# قرصًا} other {# قرص}}`. Zusätzliche Auswahlen aus dem Englischen (`=0 {…}`) bleiben. `#` muss in mindestens einer Kategorie vorkommen. Der Dual hängt vom Fall ab – Zählphrasen möglichst im Nominativ oder nach Doppelpunkt („عدد الأقراص: {count}“). Adjektive zu nicht-menschlichen Mehrzahlen feminin Singular („الأقراص المحددة“). Jede Kategorie enthält die ganze Phrase. |
| Gemischter Text (Bidi) | Lateinische Begriffe bleiben lateinisch und unverändert (Hyper-V, Windows, VHDX, Ctrl+C). **Keine Richtungssteuerzeichen** beim Übersetzen setzen: Die nötigen LRM-Marken (U+200E) vor bzw. hinter lateinischen Ausdrücken, die mit einem Satzzeichen beginnen oder enden („.wsb“, „C:\“), setzt das Einspielskript, und `ResourceTests.RightToLeftTexts_MarkLatinRunsThatStartOrEndWithNeutrals` prüft sie. Platzhalterwerte (Namen, Pfade) isoliert die App selbst (`Loc.Format`). Lateinische Begriffe möglichst nicht an Satzanfang oder Satzende („في Hyper-V“ statt „Hyper-V“ allein am Ende), „VM“ im arabischen Text nicht verwenden, sondern „جهاز ظاهري“ ausschreiben. |
| Pfeile und Richtungen | „→“ in Menüpfaden des Originals wird zu „›“ („Hilfe → …“ → „التعليمات › …“). „›“ spiegelt Unicode selbst; „▸“ nicht – im Arabischen „◂“ schreiben, damit der Pfeil zum Text zeigt. Symbole ✓ ⚠ ❤ • · an derselben **logischen** Stelle wie im Original. „links/rechts“ im Text vermeiden (die Oberfläche ist gespiegelt) – neutral benennen („في القائمة“, „في شريط الأدوات“). |
| Platzhalter, ICU | Namen und Anzahl unverändert, Reihenfolge frei; `select`/`plural`-Struktur erhalten, nur die Zweige übersetzen. Namen (`{name}`, `{file}`, `{path}`, `{switch}`, `{vm}`) werden nicht dekliniert: hinter Bezugswort in «…» („الملف «{file}»“) oder nach Doppelpunkt. |
| Tastenkürzel `_` | Wo das Englische ein `_` hat, genau ein `_` vor einem arabischen Buchstaben (wie Welle 2 mit eigener Schrift; mit lateinischer Tastatur nicht erreichbar). Menü „+ جديد“: oberste Ebene „_جهاز ظاهري“ (ج), „_بيئة معزولة“ (ب), „_صورة النظام“ (ص); Untermenü VM „_إنشاء …“ (إ), „ا_ستيراد تصدير Hyper-V …“ (س), „_ترحيل من VirtualBox/VMware …“ (ت); Sandbox „ملف تعريف _جديد …“ (ج), „إضافة ملف تعريف _موجود (.wsb) …“ (م); Abbild „_إنشاء …“ (إ), „إضافة صورة _موجودة …“ (م). |
| Länge | Arabisch ist etwa so lang wie Englisch; Iḍāfa-Ketten können länger werden. Knöpfe und Spaltenköpfe kurz („الجيل“, „المعالج“, „الحمل“). |
| Abkürzungen | Ausschreiben: z. B. → „مثل“ / „على سبيل المثال“; ca. → „حوالي“; höchstens → „بحد أقصى“; mindestens → „على الأقل“. |
| Groß-/Kleinschreibung | Gibt es im Arabischen nicht; lateinische Namen wie im Original. Keine Kaschida-Dehnung. |

### Tasten

| Deutsch | Englisch | Arabisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | wie im arabischen Windows lateinisch |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | مفتاح المسافة | |
| Eingabetaste | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| F5 | F5 | F5 | „إعادة تحميل القائمة (F5)“ |
| Doppelklick | double-click | نقر مزدوج | Anweisung „انقر نقرًا مزدوجًا“ |

### Nicht übersetzt

- Produkt- und Dienstnamen: Isolarium, Hyper-V, Windows, VirtualBox, VMware, QEMU, `qemu-img`, Disk2vhd, Sysinternals
  Suite, PowerShell, `winget`, `vmconnect`, `Compare-VM`, `Export-VM`, `Convert-VHD`, BitLocker, GitHub, PayPal, Ko-fi,
  Google Pay, Apple Pay, Google Drive, Apache License 2.0, VMware Tools, VirtualBox Guest Additions. Mit Gattungswort,
  wo es den Satz glättet („تطبيق Isolarium“, „أداة winget“, „برنامج VirtualBox“). „Microsoft“ bleibt lateinisch.
- „Windows Sandbox“ als Name des Windows-Features bleibt lateinisch (wie im arabischen Windows – bitte prüfen); der
  Eintrag in der Liste heißt „بيئة معزولة“.
- „Default Switch“; Formate und Kürzel: VHDX, VHD, VDI, VMDK, ISO, OVA, OVF, `.wsb`, `.vmcx`, UEFI, BIOS, TPM, EFI,
  MBR, GPT, NTFS, exFAT, FAT32, UNC, UAC, vGPU, IBAN, BIC, SEPA.
- Beschriftungen in Disk2vhd („Use Vhdx“, „Use Volume Shadow Copy“, „VHD File name“, „Create“, „Completed“), die
  Ordner „Virtual Machines“ (Hyper-V-Export) und „Snapshots“ (VirtualBox).
- Elementnamen der `.wsb`-Datei („Configuration“, „MemoryInMB“, „HostFolder“, „LogonCommand“), die Secure-Boot-Vorlagen
  „Microsoft Windows“ und „Microsoft UEFI Certificate Authority“.
- Pfade, Befehle, Dateinamen und Kennungen in Platzhaltern; Beispielpfad „C:\Users\WDAGUtilityAccount\Desktop\…“.
- **Namen, die Isolarium außerhalb der App speichert** (Vorschlag „Neue virtuelle Maschine“, Checkpoint-Name, Ordner auf
  dem Desktop der Sandbox `Desktop_*`): übersetzen, aber ohne Steuerzeichen; die App fügt hier auch keine ein
  (`Loc.FormatName`).

### Begriffe

| Deutsch | Englisch | Arabisch | Hinweis |
|---|---|---|---|
| virtuelle Maschine (VM) | virtual machine (VM) | جهاز ظاهري | Microsoft-Begriff; m.; Plural أجهزة ظاهرية; Mehrzahl: جهاز ظاهري واحد / جهازان ظاهريان / # أجهزة ظاهرية / # جهازًا ظاهريًا / # جهاز ظاهري; auch auf Knöpfen ausgeschrieben, nie „VM“ |
| Checkpoint | checkpoint | نقطة تحقق | wie Hyper-V-Manager ar (bitte prüfen); f.; Plural نقاط تحقق; Mehrzahl: نقطة تحقق واحدة / نقطتا تحقق / # نقاط تحقق / # نقطة تحقق / # نقطة تحقق |
| Checkpoint anwenden | apply checkpoint | تطبيق نقطة التحقق | Knopf „تطبيق“; Tooltip „إرجاع الجهاز الظاهري إلى …“ |
| Sandbox (Eintrag) | sandbox | بيئة معزولة | f.; Plural بيئات معزولة; mit Artikel „البيئة المعزولة“ |
| Windows Sandbox (Feature) | Windows Sandbox | Windows Sandbox | Featurename lateinisch („ميزة Windows Sandbox“) – bitte prüfen |
| Sandbox-Profil | sandbox profile | ملف تعريف البيئة المعزولة | kurz „ملف التعريف“; Plural ملفات التعريف |
| Freigabe (Ordner für die Sandbox) | shared folder | مجلد مشترك | Plural مجلدات مشتركة; Ordner auf dem Desktop der Sandbox „مشاركة“ |
| Startbefehl (nach der Anmeldung) | logon command | أمر تسجيل الدخول | Beschriftung „أمر بعد تسجيل الدخول (LogonCommand)“ |
| Systemabbild | system image | صورة النظام | f. |
| Abbild (VHDX eines Systems) | image | صورة | f.; Plural صور |
| Festplatte (virtuelle) | hard disk | قرص ثابت | „قرص ثابت ظاهري“; kurz „قرص“, Plural أقراص |
| Differenzplatte | differencing disk | قرص تفريق | Plural أقراص تفريق – bitte prüfen |
| Snapshot (VirtualBox/VMware) | snapshot | لقطة | f.; Plural لقطات |
| Volume | volume | وحدة تخزين | Plural وحدات تخزين |
| Laufwerk | drive | محرك أقراص | optisch „محرك أقراص ضوئية“, USB „محرك أقراص USB“ |
| Netzlaufwerk | network drive | محرك أقراص شبكة | „محرك أقراص شبكة معيّن“ für verbundene Laufwerksbuchstaben |
| Generation 1/2 | generation | الجيل | „الجيل 1“, „جهاز ظاهري من الجيل 2“; Spalte „الجيل“ |
| Arbeitsspeicher | memory | الذاكرة | f. |
| Arbeitsspeicher beim Start | startup memory | ذاكرة بدء التشغيل | |
| dynamischer Arbeitsspeicher | dynamic memory | الذاكرة الديناميكية | |
| Prozessor | processor | معالج | Plural معالجات; „المعالجات المنطقية“; Spalte „المعالج“ |
| Prozessorlast | CPU usage | استخدام المعالج | Spalte kurz „الحمل“ |
| Sicherer Start | Secure Boot | التمهيد الآمن | |
| virtueller Switch | virtual switch | محول ظاهري | Typen „خارجي / داخلي / خاص“ |
| Netzwerkkarte | network adapter | محول شبكة | |
| Integrationsdienste | integration services | خدمات التكامل | |
| Hyper-V-Administratoren (Gruppe) | Hyper-V Administrators | Hyper-V Administrators | Gruppenname wie im arabischen Windows – bitte prüfen; im Satz „مجموعة «Hyper-V Administrators»“ |
| Starten | start | تشغيل | Status „جارٍ بدء التشغيل …“ |
| Herunterfahren | shut down | إيقاف التشغيل | Gastsystem fährt herunter; Status „جارٍ إيقاف التشغيل …“ |
| Ausschalten | turn off | إطفاء | sofort, wie Stecker ziehen – bitte prüfen; Status „جارٍ الإطفاء …“ |
| Anhalten | pause | إيقاف مؤقت | Status „جارٍ الإيقاف المؤقت …“ |
| Fortsetzen | resume | استئناف | |
| Verbinden (Konsole) | connect | اتصال | wie Hyper-V-Manager „اتصال…“ |
| Aktualisieren | refresh | تحديث | |
| Laufzeit | uptime | مدة التشغيل | |
| Übersicht | overview | نظرة عامة | |
| Übernahme (aus VirtualBox/VMware) | adopt | ترحيل | Verb „ترحيل من VirtualBox/VMware“ |
| Import (Hyper-V-Export) | import | استيراد | „استيراد تصدير Hyper-V“ |
| Umwandlung | conversion | تحويل | |
| Prüfung | check | فحص | Plural فحوصات; Knopf „إعادة الفحص“ |
| Schreibzugriff / nur lesbar | write access / read-only | إذن الكتابة / للقراءة فقط | |
| Zwischenablage | clipboard | الحافظة | |
| Isolarium unterstützen | Support Isolarium | دعم Isolarium | |
| Überweisung | bank transfer | تحويل مصرفي | |
| Übersetzungsfehler melden | Report a translation error | الإبلاغ عن خطأ في الترجمة | |

Weitere feste Formen:

| Deutsch | Englisch | Arabisch | Hinweis |
|---|---|---|---|
| Neu | New | جديد | Knopf „+ جديد“ |
| Bearbeiten | Edit | تحرير | auch in Meldungen („في نافذة «تحرير»“) |
| Löschen / Eintrag entfernen | Delete / Remove entry | حذف / إزالة الإدخال | |
| Erneut prüfen | Check again | إعادة الفحص | |
| Beenden (Sandbox) | Stop | إيقاف | |
| Hilfe | Help | التعليمات | wie Microsoft |
| Abbrechen / Schließen / OK | Cancel / Close / OK | إلغاء / إغلاق / موافق | |
| Durchsuchen … | Browse … | استعراض … | |
| Gruppenrichtlinie | Group Policy | نهج المجموعة | „قسم تكنولوجيا المعلومات“ für „IT department“ |
| Windows-Features aktivieren oder deaktivieren | Turn Windows features on or off | تشغيل ميزات Windows أو إيقاف تشغيلها | bitte prüfen |
| Hyper-V-Verwaltungstools | Hyper-V Management Tools | أدوات إدارة Hyper-V | bitte prüfen |
| Hyper-V-Manager | Hyper-V Manager | إدارة Hyper-V | bitte prüfen |
| Datei-Explorer | File Explorer | مستكشف الملفات | |
| Desktop | desktop | سطح المكتب | |
| Papierkorb | Recycle Bin | سلة المحذوفات | |
| UAC-Abfrage | UAC prompt | مطالبة UAC | |
| Firmware | firmware | البرنامج الثابت | |
| Gastbetriebssystem | guest operating system | نظام التشغيل الضيف | kurz „النظام الضيف“ |
| Kennung (ID) | ID | المعرّف | „نسخ بمعرّف جديد“ |
| Kein Netzwerk | No network | بلا شبكة | |
| Ohne Installationsmedium | No installation media | بدون وسائط تثبيت | |
| Fehler / Warnung / Info | Error / Warning / Info | خطأ / تحذير / معلومات | Mehrzahl: خطأ واحد / خطآن / # أخطاء / # خطأً / # خطأ; تحذير واحد / تحذيران / # تحذيرات / # تحذيرًا / # تحذير |
| Tag (Laufzeit) | day | يوم | يوم واحد / يومان / # أيام / # يومًا / # يوم |
| Datei / Ordner | file / folder | ملف / مجلد | Plural ملفات / مجلدات |
| Pfad | path | المسار | |
| Spende / spenden | donation / donate | تبرع / التبرع | |
