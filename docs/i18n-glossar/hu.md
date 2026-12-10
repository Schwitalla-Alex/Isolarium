## Ungarisch (hu)

Verbindliche Begriffe und Regeln für die ungarische Oberfläche von Isolarium. Grundlage ist `docs/i18n-glossar.md`;
übersetzt wird aus der englischen Fassung (`*.en.resx`), der deutsche Text klärt die Bedeutung. Die Texte sind
maschinell übersetzt und nicht von Muttersprachlern durchgesehen.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Höfliche Anrede („magázás“) über die Verbformen der 3. Person wie im Microsoft-Styleguide für Ungarisch und in Windows 11 („Válasszon ki egy fájlt.“, „Adja meg a nevet.“). Das Pronomen „Ön“ nur, wo es nötig ist (groß geschrieben, „az Ön fiókja“); meist genügt das Possessivsuffix („a felhasználói fiókja“). Kein Duzen. Wo es geht, unpersönlich formulieren („A virtuális gép nem indítható el.“, „Megszakítva.“). |
| Knöpfe und Menübefehle | Wie in Windows/Hyper-V-Manager ungarisch: Handlungsnomen auf -ás/-és („Indítás“, „Leállítás“, „Kikapcsolás“, „Szüneteltetés“, „Folytatás“, „Törlés“, „VM létrehozása“). Fest eingeführte Kurzformen bleiben („Mégse“, „Tovább“, „Vissza“, „OK“). Überschriften und Abschnitte als Substantiv („Áttekintés“, „Ellenőrzőpontok“, „Ellenőrzések“), laufende Vorgänge ebenfalls als Handlungsnomen mit „ …“ („Indítás …“, „Ellenőrzés …“). Fragen in Dialogen in der 3. Person („Törli a virtuális gépet („{name}”)?“). |
| Zustände | Zustände einer VM wie im Hyper-V-Manager: Partizip auf -va/-ve bzw. Verb („Kikapcsolva“, „Fut“, „Szüneteltetve“, „Mentve“); Übergänge als Handlungsnomen („Indítás“, „Leállítás“). Sandbox: „Kész“, „Fut“. |
| Platzhalter und Suffixe | Ungarisch hängt Kasus und Postpositionen als Suffix an und wählt den Artikel (a/az) nach dem Anlaut. Deshalb nie ein Suffix oder einen Artikel direkt an einen Platzhalter (`{name}-t`, `a(z) {name}`, auch nicht vor Ordinalzahlen wie `{generation}.`). Stattdessen Doppelpunkt am Satzende („Nem sikerült létrehozni a virtuális gépet: „{name}”.“, „Másolás a vágólapra: {label}“), Gattungswort mit Klammer („a virtuális gép („{name}”)“, „a megosztott mappa („{path}”)“), „Érintett: {what}.“ oder Satzumstellung. Postpositionen als eigenes Wort sind erlaubt („„{file}” szerint“). Zahlen-Platzhalter stehen vor einem Substantiv im Nominativ oder Akkusativ, dessen Endung fest ist („{count} lemez“, „# kötetet“); Einheiten mit festem Suffix („MB-ban“). `{what}` (Bezeichnung einer Freigabe) steht ohne Artikel am Satzanfang („USB-meghajtó E: nem osztható meg, mert …“). |
| Produktnamen | Nicht deklinieren, Suffixe nur über ein Gattungswort („a VirtualBox programban“, „a Windows rendszerben“, „a Hyper-V szolgáltatáshoz“, „a winget segítségével“) oder Satzumstellung („Átvétel innen: VirtualBox/VMware“). |
| Groß-/Kleinschreibung | Satzanfangs-Großschreibung für Knöpfe, Menüs, Überschriften und Beschriftungen. Groß nur Satzanfang, Eigen- und Produktnamen. „internet“ im Fließtext klein, als alleinstehende Beschriftung „Internet“. Nach Doppelpunkt klein, außer bei ganzem Satz. |
| Anführungszeichen | „…” (U+201E unten, U+201D oben rechts) nach ungarischer Rechtschreibung. Verschachtelt »…«. Gerades `"` nur, wo das Zeichen selbst gemeint ist (Liste unzulässiger Zeichen). |
| Leerzeichen und Striche | Keine Leerzeichen vor `. , ; : ! ?`. Halbgeviertstrich mit Leerzeichen als Gedankenstrich („Isolarium – hiányzó jogosultság“). Prozent ohne Leerzeichen („{percent}%“, CLDR hu). |
| Auslassung | Abweichend von der ungarischen Typografie wie im Original von Isolarium: „ …“ (Leerzeichen + U+2026), damit Knöpfe in allen Sprachen gleich aussehen („Tallózás …“, „Ellenőrzés …“). |
| Platzhalter, ICU | Namen und Anzahl der Platzhalter unverändert, Reihenfolge frei. `select`/`plural`-Struktur erhalten, nur die Texte in den Zweigen übersetzen; `#` bleibt. ICU-Quoting `'…'` aus dem Englischen übernehmen. Apostroph sonst nur typografisch ’ (U+2019). |
| Einzahl/Mehrzahl (CLDR hu) | Genau die Kategorien `one`/`other`, beide angeben; zusätzliche Fälle aus dem Englischen (`=0`) bleiben. Nach einem Zahlwort steht das Substantiv im Singular, Verben ebenfalls („# megosztott mappa írási hozzáféréssel“, „# hiba“), beide Zweige lauten daher oft gleich: `{count, plural, one {# processzor} other {# processzor}}`. Unterschiede nur bei Pronomen und Verben ohne Zahlwort („javítsa ki“ / „javítsa ki őket“, „kimarad“ / „kimaradnak“). Immer die ganze Phrase in jeden Zweig schreiben. |
| Zahlen, Datum, Größen | Nie im Text festschreiben, nur über Platzhalter (Kultur hu-HU: Dezimalkomma, Tausendertrenner geschütztes Leerzeichen). Einheiten wie im Original („MB“, „GB“). Ordnungszahlen mit Punkt („2. generáció“, „{number}. lemez“). |
| Abkürzungen | z. B. → „pl.“, ca./etwa → „kb.“, höchstens → „legfeljebb“. |
| Tastenkürzel `_` | Wo das Englische ein `_` hat, genau ein `_` vor einem passenden Buchstaben. Menü „+ Új“: oberste Ebene „_Virtuális gép“ (V), „_Homokozó“ (H), „_Rendszerkép“ (R); Untermenü VM „Új _létrehozása …“ (L), „Hyper-V-export _importálása …“ (I), „Átvétel innen: _VirtualBox/VMware …“ (V); Sandbox „Új _profil …“ (P), „_Meglévő profil hozzáadása (.wsb) …“ (M); Abbild „Új _létrehozása …“ (L), „_Meglévő lemezkép hozzáadása …“ (M). |
| Länge | Ungarisch ist etwa 10–30 % länger als Englisch, lange Komposita. Knöpfe so kurz wie möglich: „VM létrehozása“, „VM törlése“, „VM lemezképből“; im Fließtext dagegen „virtuális gép“ ausschreiben. |
| „To fix:“ | „Megoldás:“ (einheitlich in allen Prüfmeldungen). |
| Häkchen entfernen | „törölje a jelet a(z) … jelölőnégyzetből“ nur mit festen Namen („az „Írási hozzáférés” jelölőnégyzetből“); bei Platzhaltern „ebből a jelölőnégyzetből: „{device}”“. |

### Tasten

| Deutsch | Englisch | Ungarisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | Szóköz | |
| Eingabetaste | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| F5 | F5 | F5 | „A lista újratöltése (F5)“ |
| Doppelklick | double-click | dupla kattintás | Anweisung „kattintson duplán“ |

### Nicht übersetzt

- Produkt- und Dienstnamen: Isolarium, Hyper-V, Windows, VirtualBox, VMware, QEMU, `qemu-img`, Disk2vhd, Sysinternals Suite, PowerShell, `winget`, `vmconnect`, `Compare-VM`, `Export-VM`, `Convert-VHD`, BitLocker, GitHub, PayPal, Ko-fi, Google Pay, Apple Pay, Google Drive, Apache License 2.0, VMware Tools, VirtualBox Guest Additions, Snapshot Manager. Nicht deklinieren; Suffixe nur über ein Gattungswort.
- „Default Switch“; Gruppen- und Featurenamen in der Form des ungarischen Windows (siehe Tabelle).
- Formate und Kürzel: VHDX, VHD, VDI, VMDK, ISO, OVA, OVF, `.wsb`, `.vmcx`, UEFI, BIOS, TPM, EFI, MBR, GPT, NTFS, exFAT, FAT32, UNC, UAC, vGPU, CPU, VM, IBAN, BIC, SEPA, MB, GB. Zusammensetzungen mit Bindestrich („ISO-fájl“, „VHDX-fájl“, „UAC-megerősítés“).
- Beschriftungen in Disk2vhd („Use Vhdx“, „Use Volume Shadow Copy“, „VHD File name“, „Create“, „Completed“), der Hyper-V-Exportordner „Virtual Machines“ und der VirtualBox-Ordner „Snapshots“.
- Elementnamen der `.wsb`-Datei („Configuration“, „MemoryInMB“, „HostFolder“, „LogonCommand“), die Secure-Boot-Vorlagen „Microsoft Windows“, „Microsoft UEFI Certificate Authority“/„Microsoft UEFI CA“.
- Pfade, Befehle, Dateinamen und Kennungen in Platzhaltern; Beispielpfad „C:\Users\WDAGUtilityAccount\Desktop\…“.

### Begriffe

| Deutsch | Englisch | Ungarisch | Hinweis |
|---|---|---|---|
| virtuelle Maschine (VM) | virtual machine (VM) | virtuális gép (VM) | im Fließtext ausschreiben, „VM“ nur auf Knöpfen, in Spalten und im Filter („VM-ek“) |
| Checkpoint | checkpoint | ellenőrzőpont | wie Hyper-V-Manager hu |
| Checkpoint anwenden | apply checkpoint | ellenőrzőpont alkalmazása | Knopf „Alkalmazás“; Tooltip „A virtuális gép visszaállítása …“ |
| Sandbox (Eintrag) | sandbox | homokozó | klein im Fließtext; Plural homokozók |
| Windows Sandbox (Feature) | Windows Sandbox | Windows-homokozó | Featurename, deklinierbar („a Windows-homokozót“) – bitte prüfen |
| Sandbox-Profil | sandbox profile | homokozóprofil | |
| Freigabe (Ordner für die Sandbox) | shared folder | megosztott mappa | Ordner auf dem Sandbox-Desktop „Megosztás“ |
| Startbefehl (nach der Anmeldung) | logon command | bejelentkezési parancs | Beschriftung „Parancs bejelentkezés után (LogonCommand)“ |
| Systemabbild | system image | rendszerkép | |
| Abbild (VHDX eines Systems) | image | lemezkép | Plural lemezképek; „lemezképkészítő folyamat“ für den Imaging-Prozess |
| Festplatte (virtuelle) | hard disk | merevlemez | „virtuális merevlemez“ |
| Differenzplatte | differencing disk | különbséglemez | |
| Snapshot (VirtualBox/VMware) | snapshot | pillanatkép | |
| Volume | volume | kötet | |
| Laufwerk | drive | meghajtó | optisches Laufwerk „CD/DVD-meghajtó“ |
| Netzlaufwerk | network drive | hálózati meghajtó | |
| Generation 1/2 | generation | generáció | „1. generáció“, „2. generációs virtuális gép“ |
| Arbeitsspeicher | memory | memória | |
| Arbeitsspeicher beim Start | startup memory | indítási memória | bitte prüfen |
| dynamischer Arbeitsspeicher | dynamic memory | dinamikus memória | „Dinamikus memória használata“ |
| Prozessor | processor | processzor | „logikai processzorok“ |
| Sicherer Start | Secure Boot | biztonságos rendszerindítás | Beschriftung „Biztonságos rendszerindítás“ |
| virtueller Switch | virtual switch | virtuális kapcsoló | „Default Switch“ bleibt; Typen Külső / Belső / Magánhálózati |
| Netzwerkkarte | network adapter | hálózati adapter | |
| Integrationsdienste | integration services | integrációs szolgáltatások | |
| Hyper-V-Administratoren (Gruppe) | Hyper-V Administrators | Hyper-V-rendszergazdák | Gruppenname wie im ungarischen Windows – bitte prüfen |
| Starten | start | indítás | Status „Indítás …“ |
| Herunterfahren | shut down | leállítás | Status „Leállítás …“ |
| Ausschalten | turn off | kikapcsolás | Status „Kikapcsolás …“ |
| Anhalten | pause | szüneteltetés | Status „Szüneteltetés …“ |
| Fortsetzen | resume | folytatás | Status „Folytatás …“ |
| Verbinden (Konsole) | connect | csatlakozás | |
| Aktualisieren | refresh | frissítés | |
| Laufzeit | uptime | működési idő | |
| Übersicht | overview | áttekintés | |
| Übernahme (aus VirtualBox/VMware) | adopt | átvétel | Menü „Átvétel innen: _VirtualBox/VMware …“ |
| Import (Hyper-V-Export) | import | importálás | „Hyper-V-export importálása“ |
| Umwandlung | conversion | konvertálás | Knopf „Konvertálás és VM létrehozása …“ |
| Prüfung | check | ellenőrzés | Plural ellenőrzések; Knopf „Újraellenőrzés“ |
| Schreibzugriff / nur lesbar | write access / read-only | írási hozzáférés / csak olvasható | Häkchen „Írási hozzáférés“ |
| Zwischenablage | clipboard | vágólap | |
| Isolarium unterstützen | Support Isolarium | Az Isolarium támogatása | |
| Überweisung | bank transfer | banki átutalás | |
| Übersetzungsfehler melden | Report a translation error | Fordítási hiba bejelentése | |

Weitere feste Formen:

| Deutsch | Englisch | Ungarisch | Hinweis |
|---|---|---|---|
| Neu | New | Új | Knopf „+ Új“ |
| Bearbeiten | Edit | Szerkesztés | auch in Meldungen („a „Szerkesztés” alatt“) |
| Löschen / Eintrag entfernen | Delete / Remove entry | Törlés / Bejegyzés eltávolítása | |
| Suchen (Datei neu zuordnen) | Locate … | Megkeresés … | |
| Erneut prüfen | Check again | Újraellenőrzés | |
| Beenden (Sandbox) | Stop | Leállítás | |
| Gruppenrichtlinie | Group Policy | csoportházirend | „informatikai részleg“ für „IT department“ |
| Windows-Features aktivieren oder deaktivieren | Turn Windows features on or off | Windows-szolgáltatások be- és kikapcsolása | bitte prüfen |
| Hyper-V-Verwaltungstools | Hyper-V Management Tools | Hyper-V felügyeleti eszközök | bitte prüfen |
| Hyper-V-Manager | Hyper-V Manager | a Hyper-V kezelője | bitte prüfen |
| Datei-Explorer | File Explorer | Fájlkezelő | |
| Einstellungen (Windows) | Settings | Gépház | Windows 11 hu |
| Papierkorb | Recycle Bin | Lomtár | |
| UAC-Abfrage | UAC prompt | UAC-megerősítés | bitte prüfen |
| Firmware | firmware | belső vezérlőprogram | |
| Gastbetriebssystem | guest operating system | vendég operációs rendszer | kurz „vendégrendszer“ |
| Kein Netzwerk | No network | Nincs hálózat | |
| Ohne Installationsmedium | No installation media | Nincs telepítési adathordozó | |
| Fehler / Warnung / Info | Error / Warning / Info | Hiba / Figyelmeztetés / Információ | |
