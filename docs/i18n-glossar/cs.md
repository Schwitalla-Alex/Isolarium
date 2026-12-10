## Tschechisch (cs)

Verbindliche Begriffe und Regeln für die tschechische Oberfläche von Isolarium. Grundlage ist `docs/i18n-glossar.md`;
übersetzt wird aus der englischen Fassung (`*.en.resx`), der deutsche Text klärt die Bedeutung. Die Texte sind
maschinell übersetzt und nicht von Muttersprachlern durchgesehen.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Höfliche Anrede „vy“ (Vykání) wie im Microsoft-Styleguide für Tschechisch und in Windows 11 („Vyberte soubor“, „Klikněte na …“). Pronomen „vy/váš“ klein und nur wo nötig („váš uživatelský účet“). Wo es geht, unpersönlich formulieren („Virtuální počítač se nepodařilo spustit.“, „Zrušeno.“). |
| Geschlechtsneutralität | Keine Vergangenheitsformen mit Bezug auf den Benutzer („uložil jste/uložila jste“). Stattdessen Passiv oder Zustand mit Bezug auf das Objekt („Soubor byl odstraněn“, „Zkopírováno“) oder Präsens/Imperativ. Kein Schrägstrich-Gendern. Ausnahme Plural der Höflichkeitsform („Pokud jste byli právě přidáni …“). |
| Knöpfe und Menübefehle | Infinitiv wie im tschechischen Windows und Hyper-V-Manager: „Spustit“, „Ukončit“, „Vypnout“, „Pozastavit“, „Pokračovat“, „Připojit“, „Upravit“, „Odstranit“, „Aktualizovat“, „Vytvořit VM“. Überschriften, Reiter und Abschnitte als Substantiv („Přehled“, „Kontrolní body“, „Kontroly“), laufende Vorgänge als Verbalsubstantiv („Spouštění …“, „Kontrola …“). Anweisungen im Fließtext im Imperativ der Höflichkeitsform („Zvolte …“, „Zadejte …“). Fragen in Dialogen: „Chcete odstranit …?“ bzw. Infinitiv („Přesto spustit?“). |
| Zustände | Zustände einer VM als Neutrum wie in der Statusspalte des Hyper-V-Managers („Vypnuto“, „Spuštěno“, „Pozastaveno“, „Uloženo“); Übergänge als Verbalsubstantiv („Spouštění“, „Zastavování“). Sandbox ebenso („Připraveno“, „Spuštěno“). |
| Groß-/Kleinschreibung | Satzanfangs-Großschreibung für Knöpfe, Menüs, Überschriften und Beschriftungen. Groß nur Satzanfang, Eigen- und Produktnamen sowie Featurenamen in Windows-Schreibweise. „internet“ im Fließtext klein, als alleinstehende Beschriftung „Internet“. |
| Anführungszeichen | „…“ (U+201E unten, U+201C oben). Verschachtelt ‚…‘ (U+201A/U+2018). Gerades `"` nur, wo das Zeichen selbst gemeint ist (Liste unzulässiger Zeichen). Keine Leerzeichen innerhalb der Anführungszeichen. |
| Leerzeichen und Striche | Keine Leerzeichen vor `. , ; : ! ?`. Halbgeviertstrich mit Leerzeichen als Gedankenstrich („Isolarium – chybí oprávnění“). Prozent mit geschütztem Leerzeichen („{percent} %“, U+00A0, wie CLDR cs und ČSN 01 6910). Zahl und Einheit mit Leerzeichen („64 GB“). |
| Auslassung | Abweichend von StudyScope und der tschechischen Typografie wie im Original von Isolarium: „ …“ (Leerzeichen + U+2026), damit Knöpfe in allen Sprachen gleich aussehen („Procházet …“, „Kontrola …“). |
| Platzhalter, ICU | Namen und Anzahl der Platzhalter unverändert, Reihenfolge frei. `select`/`plural`-Struktur erhalten, nur die Texte in den Zweigen übersetzen; `#` bleibt. ICU-Quoting `'…'` aus dem Englischen übernehmen. Apostroph kommt im Tschechischen praktisch nicht vor; falls doch, nur typografisch ’ (U+2019). |
| Einzahl/Mehrzahl (CLDR cs) | Genau die Kategorien `one`/`few`/`many`/`other`, alle vier angeben; zusätzliche Fälle aus dem Englischen (`=0`) bleiben. `one` = 1 („1 disk“), `few` = 2–4 („3 disky“), `many` = Dezimalzahlen, Genitiv Singular („1,5 disku“), `other` = 0 und ab 5 („5 disků“). Beispiel: `{count, plural, one {# procesor} few {# procesory} many {# procesoru} other {# procesorů}}`. Verben und Adjektive richten sich nach der Zahl („# sdílené složky nemají …“, „# sdílených složek nemá …“) – immer die ganze Phrase in jede Kategorie schreiben. Unveränderliche Wörter („upozornění“) trotzdem in allen vier Zweigen. |
| Fälle bei Platzhaltern | Tschechisch hat sieben Fälle. Namen (`{name}`, `{file}`, `{path}`, `{switch}`, `{what}`, `{device}`) nur an Stellen, an denen der Nominativ steht oder die Anführungszeichen den Namen abschirmen: Gattungswort + Anführungszeichen („soubor „{file}““, „složka „{path}““, „virtuální počítač „{name}““), Doppelpunkt („Disky: {count}“, „Kopírovat do schránky: {label}“), Klammer („Přístup pro zápis ({what})“) oder `{what}: nelze sdílet, protože …`. Größen ohne Mehrzahlauswahl ebenso über Doppelpunkt („Volné: {free}, potřeba asi {required}“). Produktnamen nicht deklinieren, bei Bedarf mit Gattungswort („funkce Windows Sandbox“, „nástroj qemu-img“, „z VirtualBox“). |
| Zahlen, Datum, Größen | Nie im Text festschreiben, nur über Platzhalter (Kultur cs-CZ: Dezimalkomma, Tausendertrenner geschütztes Leerzeichen). Einheiten wie im Original („MB“, „GB“). |
| Abkürzungen | z. B. → „např.“, ca./etwa → „asi“, höchstens → „nejvýše“, d. h. → „tj.“. Lieber ausschreiben, wo Platz ist. |
| Tastenkürzel `_` | Wo das Englische ein `_` hat, genau ein `_` vor einem passenden Buchstaben. Menü „+ Nový“: oberste Ebene „_Virtuální počítač“ (V), „_Sandbox“ (S), „_Bitová kopie systému“ (B); Untermenü VM „_Vytvořit od začátku …“ (V), „_Importovat export Hyper-V …“ (I), „_Převzít z VirtualBox/VMware …“ (P); Sandbox „_Nový profil …“ (N), „Přidat _existující profil (.wsb) …“ (E); Abbild „_Vytvořit od začátku …“ (V), „Přidat _existující bitovou kopii …“ (E). „Vytvořit od začátku“ ist geschlechtsneutral und passt zu VM (m.) und Abbild (f.). Profilname im Sandbox-Dialog „_Název profilu“ (N). |
| Länge | Tschechisch ist etwa 15–30 % länger als Englisch. Knöpfe so kurz wie möglich: „Vytvořit VM“, „Odstranit VM“, Filter „VM“; im Fließtext dagegen „virtuální počítač“ ausschreiben und deklinieren. |
| „To fix:“ | „Řešení:“ (einheitlich in allen Prüfmeldungen). |
| Häkchen entfernen | „zrušte zaškrtnutí „…““; Häkchen setzen „zaškrtněte „…““. |

### Tasten

| Deutsch | Englisch | Tschechisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | mezerník | am Satzanfang „Mezerník“ |
| Eingabetaste | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | im Fließtext „klávesa Delete“ |
| F5 | F5 | F5 | „Znovu načíst seznam (F5)“ |
| Doppelklick | double-click | poklikání | Anweisung „poklikejte“ |

### Nicht übersetzt

- Produkt- und Dienstnamen: Isolarium, Hyper-V, Windows, Windows Sandbox (Featurename, siehe Tabelle), VirtualBox, VMware, QEMU, `qemu-img`, Disk2vhd, Sysinternals Suite, PowerShell, `winget`, `vmconnect`, `Compare-VM`, `Export-VM`, `Convert-VHD`, BitLocker, VMware Tools, VirtualBox Guest Additions, GitHub, PayPal, Ko-fi, Google Pay, Apple Pay, Google Drive, Apache License 2.0. Nicht deklinieren; bei Bedarf mit Gattungswort („funkce Windows Sandbox“, „vestavěné prostředí PowerShell“, „pomocí winget“).
- „Default Switch“; Gruppen- und Featurenamen in der Form des tschechischen Windows (siehe Tabelle).
- Formate und Kürzel: VHDX, VHD, VDI, VMDK, ISO, OVA, OVF, `.wsb`, `.vmcx`, UEFI, BIOS, TPM, EFI, MBR, GPT, NTFS, exFAT, FAT32, UNC, UAC, vGPU, CPU, VM, ID, IBAN, BIC, SEPA, MB, GB.
- Beschriftungen in Disk2vhd („Use Vhdx“, „Use Volume Shadow Copy“, „VHD File name“, „Create“, „Completed“) und in VMware („Snapshot Manager“, VMware Workstation ist nicht tschechisch), der Hyper-V-Exportordner „Virtual Machines“, der VirtualBox-Ordner „Snapshots“.
- Elementnamen der `.wsb`-Datei („Configuration“, „MemoryInMB“, „HostFolder“, „LogonCommand“), die Secure-Boot-Vorlagen „Microsoft Windows“, „Microsoft UEFI Certificate Authority“/„Microsoft UEFI CA“.
- Pfade, Befehle, Dateinamen und Kennungen in Platzhaltern; Beispielpfade „C:\Users\WDAGUtilityAccount\Desktop\…“, „\\server\share“.

### Begriffe

| Deutsch | Englisch | Tschechisch | Hinweis |
|---|---|---|---|
| virtuelle Maschine (VM) | virtual machine (VM) | virtuální počítač (VM) | maskulin (unbelebt) wie in der Microsoft-Terminologie; Plural virtuální počítače / virtuálních počítačů; „VM“ nur auf Knöpfen und in Filtern (unveränderlich) |
| Checkpoint | checkpoint | kontrolní bod | maskulin; Plural kontrolní body / kontrolních bodů; wie Hyper-V-Manager cs |
| Checkpoint anwenden | apply checkpoint | použít kontrolní bod | Knopf „Použít“; Tooltip „Vrátit virtuální počítač do …“ |
| Sandbox (Eintrag) | sandbox | sandbox | maskulin (unbelebt), klein im Fließtext; v sandboxu, Plural sandboxy / sandboxů |
| Windows Sandbox (Feature) | Windows Sandbox | Windows Sandbox | Featurename unverändert, mit Gattungswort „funkce Windows Sandbox“ – bitte prüfen |
| Sandbox-Profil | sandbox profile | profil sandboxu | |
| Freigabe (Ordner für die Sandbox) | shared folder | sdílená složka | feminin; Plural sdílené složky / sdílených složek; Ordner auf dem Sandbox-Desktop „Sdílená složka“ |
| Startbefehl (nach der Anmeldung) | logon command | příkaz po přihlášení | Beschriftung „Příkaz po přihlášení (LogonCommand)“ |
| Systemabbild | system image | bitová kopie systému | feminin, wie in der Windows-Sicherung – bitte prüfen |
| Abbild (VHDX eines Systems) | image | bitová kopie | Plural bitové kopie / bitových kopií; „proces vytváření bitové kopie“ für den Imaging-Prozess |
| Festplatte (virtuelle) | hard disk | pevný disk | „virtuální pevný disk“ |
| Differenzplatte | differencing disk | rozdílový disk | Plural rozdílové disky / rozdílových disků |
| Snapshot (VirtualBox/VMware) | snapshot | snímek | maskulin; Plural snímky / snímků; wie VirtualBox cs |
| Volume | volume | svazek | Plural svazky / svazků |
| Laufwerk | drive | jednotka | feminin; optisches Laufwerk „jednotka CD/DVD“ |
| Netzlaufwerk | network drive | síťová jednotka | |
| Generation 1/2 | generation | generace | „generace 1“, „virtuální počítač generace 2“ |
| Arbeitsspeicher | memory | paměť | feminin |
| Arbeitsspeicher beim Start | startup memory | paměť při spuštění | bitte prüfen („Paměť RAM při spuštění“) |
| dynamischer Arbeitsspeicher | dynamic memory | dynamická paměť | „Použít dynamickou paměť“ |
| Prozessor | processor | procesor | „logické procesory“ |
| Sicherer Start | Secure Boot | zabezpečené spouštění | Beschriftung „Zabezpečené spouštění“ |
| virtueller Switch | virtual switch | virtuální přepínač | maskulin; „Default Switch“ bleibt; Typen „Externí“, „Interní“, „Privátní“ |
| Netzwerkkarte | network adapter | síťový adaptér | maskulin („nepřipojen“) |
| Integrationsdienste | integration services | integrační služby | |
| Hyper-V-Administratoren (Gruppe) | Hyper-V Administrators | Správci technologie Hyper-V | Gruppenname wie im tschechischen Windows – bitte prüfen |
| Starten | start | spustit | Status „Spouštění …“ |
| Herunterfahren | shut down | ukončit | Status „Ukončování …“ – bitte prüfen |
| Ausschalten | turn off | vypnout | Status „Vypínání …“ |
| Anhalten | pause | pozastavit | Status „Pozastavování …“ |
| Fortsetzen | resume | pokračovat | Status „Pokračování …“ |
| Verbinden (Konsole) | connect | připojit | |
| Aktualisieren | refresh | aktualizovat | |
| Laufzeit | uptime | doba provozu | |
| Übersicht | overview | přehled | |
| Übernahme (aus VirtualBox/VMware) | adopt | převzít / převzetí | Menü „_Převzít z VirtualBox/VMware …“ |
| Import (Hyper-V-Export) | import | importovat | „Importovat export Hyper-V“ |
| Umwandlung | conversion | převod | Verb „převést“, Knopf „Převést a vytvořit VM …“ |
| Prüfung | check | kontrola | Plural kontroly; Knopf „Zkontrolovat znovu“ |
| Schreibzugriff / nur lesbar | write access / read-only | přístup pro zápis / jen pro čtení | Häkchen „Přístup pro zápis“ |
| Zwischenablage | clipboard | schránka | |
| Isolarium unterstützen | Support Isolarium | Podpořit Isolarium | |
| Überweisung | bank transfer | bankovní převod | |
| Übersetzungsfehler melden | Report a translation error | Nahlásit chybu v překladu | |

Weitere feste Formen:

| Deutsch | Englisch | Tschechisch | Hinweis |
|---|---|---|---|
| Neu | New | Nový | Knopf „+ Nový“ |
| Bearbeiten | Edit | Upravit | auch in Meldungen („v části „Upravit““) |
| Löschen / Entfernen (Eintrag) | Delete / Remove entry | Odstranit / Odebrat položku | |
| Erneut prüfen | Check again | Zkontrolovat znovu | |
| Beenden (Sandbox) | Stop | Zastavit | |
| Gruppenrichtlinie | Group Policy | zásady skupiny | „IT oddělení“ für „IT department“ |
| Windows-Features aktivieren oder deaktivieren | Turn Windows features on or off | Zapnout nebo vypnout funkce systému Windows | bitte prüfen |
| Hyper-V-Verwaltungstools | Hyper-V Management Tools | Nástroje pro správu technologie Hyper-V | bitte prüfen |
| Hyper-V-Manager | Hyper-V Manager | Správce technologie Hyper-V | bitte prüfen |
| Datei-Explorer | File Explorer | Průzkumník souborů | |
| Papierkorb | Recycle Bin | Koš | |
| UAC-Abfrage | UAC prompt | výzva UAC | |
| Firmware | firmware | firmware | maskulin, unverändert |
| Gastbetriebssystem | guest operating system | hostovaný operační systém | |
| Kein Netzwerk | No network | Bez sítě | |
| Ohne Installationsmedium | No installation media | Bez instalačního média | |
| Fehler / Warnung / Info | Error / Warning / Info | Chyba / Upozornění / Informace | Plural chyby/chyb; „upozornění“ unveränderlich |
