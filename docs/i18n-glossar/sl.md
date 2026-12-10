## Slowenisch (sl)

Verbindliche Begriffe und Regeln für die slowenische Oberfläche von Isolarium. Grundlage ist `docs/i18n-glossar.md`;
übersetzt wird aus der englischen Fassung (`*.en.resx`), der deutsche Text klärt die Bedeutung. Die Texte sind
maschinell übersetzt und nicht von Muttersprachlern durchgesehen.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Höfliche Anrede in der 2. Person Plural („vi“) in Sätzen und Anweisungen, wie im Microsoft-Styleguide für Slowenisch und in Windows 11 („Izberite datoteko.“, „Vnesite ime.“). Pronomen „vi/vaš“ klein, nur wo nötig („vaš uporabniški račun“). Wo es geht, unpersönlich formulieren („Navideznega računalnika ni bilo mogoče zagnati.“, „Preklicano.“). |
| Geschlechtsneutralität | Keine Vergangenheitsformen mit Bezug auf den Benutzer („ste dodali“, „ste našli“). Stattdessen Partizip/Passiv auf das Objekt bezogen („Kopirano.“, „Profil bo izbrisan.“, „če je bil vaš račun pravkar dodan …“) oder Präsens/Imperativ. Kein Gendern mit Schrägstrich. Die Ich-Form des Entwicklers („bom vesel“) ist bewusst maskulin. |
| Knöpfe und Menübefehle | Imperativ 2. Person Singular wie in Windows 11: „Zaženi“, „Zaustavi“, „Izklopi“, „Začasno zaustavi“, „Nadaljuj“, „Poveži“, „Uredi“, „Izbriši“, „Osveži“, „Ustvari VM“. Anweisungen im Fließtext dagegen 2. Person Plural („Izberite“, „Kliknite“). Überschriften, Reiter und Abschnitte als Substantiv („Pregled“, „Kontrolne točke“, „Preverjanja“), laufende Vorgänge als Verbalsubstantiv („Zaganjanje …“, „Preverjanje …“). Rückfragen in Dialogen einheitlich „Želite …?“ („Želite izbrisati navidezni računalnik „{name}“?“). |
| Zustände | Zustände einer VM als Partizip maskulin, bezogen auf „navidezni računalnik“ („Izklopljen“, „Shranjen“, „Začasno zaustavljen“, „Se izvaja“); Übergänge als Verbalsubstantiv („Zaganjanje“, „Ustavljanje“). Sandbox-Zustände ebenfalls maskulin (peskovnik: „Pripravljen“, „Se izvaja“). Switch-Typen neutrum (stikalo: „Zunanje“, „Notranje“, „Zasebno“). |
| Fälle (Deklination) | Slowenisch dekliniert (6 Fälle, Dual). Namen in Platzhaltern (`{name}`, `{file}`, `{path}`, `{switch}`, `{what}`, `{device}`) nur an Nominativ-Stellen: Gattungswort + Anführungszeichen („datoteka „{file}““, „mapa „{folder}““, „navidezni računalnik „{name}““), Doppelpunkt („Prosto: {free}“, „Kopiraj v odložišče: {label}“), Klammer („Dostop za pisanje ({what})“) oder `{what}: skupna raba ni mogoča, ker …`. Produktnamen werden nicht dekliniert („v VirtualBox“, „s Hyper-V“), bei Bedarf mit Gattungswort („orodje Disk2vhd“, „funkcija BitLocker“). |
| Groß-/Kleinschreibung | Satzanfangs-Großschreibung für Knöpfe, Menüs, Überschriften und Beschriftungen. Großgeschrieben nur Satzanfang, Eigen- und Produktnamen sowie der Featurename „Peskovnik Windows“. Sprachnamen klein („nemščina“, „angleščina“), „internet“ im Fließtext klein, als alleinstehende Beschriftung „Internet“. |
| Anführungszeichen | „…“ (U+201E unten, U+201C oben) wie im StudyScope-Glossar und im deutschen Original. Verschachtelt ‚…‘. Gerades `"` nur, wo das Zeichen selbst gemeint ist (Liste unzulässiger Zeichen). Keine Leerzeichen innerhalb der Anführungszeichen. |
| Leerzeichen und Striche | Keine Leerzeichen vor `. , ; : ! ?`. Halbgeviertstrich mit Leerzeichen als Gedankenstrich („Isolarium – manjka dovoljenje“). Prozent mit Leerzeichen („{percent} %“, wie CLDR sl). |
| Auslassung | „ …“ (Leerzeichen + U+2026) wie im Original von Isolarium und im Microsoft-Slowenisch („Prebrskaj …“, „Preverjanje …“). |
| Platzhalter, ICU | Namen und Anzahl der Platzhalter unverändert, Reihenfolge frei. `select`/`plural`-Struktur erhalten, nur die Texte in den Zweigen übersetzen; `#` bleibt. ICU-Quoting `'…'` aus dem Englischen übernehmen. Apostroph kommt im Slowenischen praktisch nicht vor; falls nötig, nur typografisch ’ (U+2019). |
| Einzahl/Mehrzahl (CLDR sl) | Genau die Kategorien `one`/`two`/`few`/`other`, alle vier angeben; zusätzliche Fälle aus dem Englischen (`=0`) bleiben. `one` = Endung 01 (1, 101 …): „1 disk“; `two` = Endung 02 (2, 102 … – Dual): „2 diska“; `few` = Endung 03–04 und alle Dezimalzahlen: „3 diski“; `other` = 0, 5–100 …: „5 diskov“ (Genitiv Plural). Beispiel: `{count, plural, one {# procesor} two {# procesorja} few {# procesorji} other {# procesorjev}}`. Verben und Adjektive richten sich nach der Zahl („# mapa … nima poti“, „# mapi … nimata poti“, „# mape … nimajo poti“, „# map … nima poti“) – immer die ganze Phrase in jede Kategorie schreiben. Auch `one` mit `#` statt „en/ena“, weil die Kategorie 101, 201 … einschließt. |
| Zahlen, Datum, Größen | Nie im Text festschreiben, nur über Platzhalter (Kultur sl-SI: Dezimalkomma, Tausendertrenner Punkt). Einheiten wie im Original („MB“, „GB“), mit Leerzeichen. |
| Abkürzungen | z. B. → „npr.“ (in längeren Sätzen „na primer“), ca./etwa → „pribl.“, höchstens → „največ“, mindestens → „najmanj“. |
| Tastenkürzel `_` | Wo das Englische ein `_` hat, genau ein `_` vor einem passenden Buchstaben. Menü „+ Novo“: oberste Ebene „_Navidezni računalnik“ (N), „_Peskovnik“ (P), „Slika _sistema“ (S); Untermenü VM „_Ustvari na novo …“ (U), „Uvozi _izvoz Hyper-V …“ (I), „Prenesi iz _VirtualBox/VMware …“ (V); Sandbox „_Nov profil …“ (N), „Dodaj _obstoječi profil (.wsb) …“ (O); Abbild „_Ustvari na novo …“ (U), „Dodaj _obstoječo sliko …“ (O). „Ustvari na novo“ ist geschlechtsneutral und passt zu VM (mask.) und Abbild (fem.). |
| Länge | Slowenisch ist etwa 15–30 % länger als Englisch, „navidezni računalnik“ deutlich länger als „VM“. Knöpfe so kurz wie möglich: „Ustvari VM“, „Izbriši VM“, „Ustvari VM iz slike“; im Fließtext „navidezni računalnik“ ausschreiben und deklinieren. |
| „To fix:“ | „Rešitev:“ (einheitlich in allen Prüfmeldungen). |
| Häkchen entfernen | „počistite „…““ (wie Microsoft „počisti potrditveno polje“). |

### Tasten

| Deutsch | Englisch | Slowenisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | preslednica | |
| Eingabetaste | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | im Fließtext „tipka Delete“ |
| F5 | F5 | F5 | „Znova naloži seznam (F5)“ |
| Doppelklick | double-click | dvoklik | Anweisung „dvokliknite“ |

### Nicht übersetzt

- Produkt- und Dienstnamen: Isolarium, Hyper-V, Windows, VirtualBox, VMware, QEMU, `qemu-img`, Disk2vhd, Sysinternals Suite, PowerShell, `winget`, `vmconnect`, `Compare-VM`, `Export-VM`, `Convert-VHD`, BitLocker, GitHub, PayPal, Ko-fi, Google Pay, Apple Pay, Google Drive, Apache License 2.0, VirtualBox Guest Additions, VMware Tools. Nicht deklinieren; bei Bedarf mit Gattungswort („orodje qemu-img“, „vdelano okolje PowerShell“, „z winget“).
- „Default Switch“; Gruppen- und Featurenamen in der Form des slowenischen Windows (siehe Tabelle; „Peskovnik Windows“ wird als Featurename dekliniert: „Peskovnika Windows“).
- Formate und Kürzel: VHDX, VHD, VDI, VMDK, ISO, OVA, OVF, `.wsb`, `.vmcx`, UEFI, BIOS, TPM, EFI, MBR, GPT, NTFS, exFAT, FAT32, UNC, UAC, vGPU, CPU, VM, ID, IBAN, BIC, SEPA, MB, GB. „VM“ im Plural als „VM-ji“ nur in der Filterleiste.
- Beschriftungen in Disk2vhd („Use Vhdx“, „Use Volume Shadow Copy“, „VHD File name“, „Create“, „Completed“) und der Hyper-V-Exportordner „Virtual Machines“, der Ordner „Snapshots“ von VirtualBox, der Snapshot Manager von VMware.
- Elementnamen der `.wsb`-Datei („Configuration“, „MemoryInMB“, „HostFolder“, „LogonCommand“), die Secure-Boot-Vorlagen „Microsoft Windows“, „Microsoft UEFI Certificate Authority“/„Microsoft UEFI CA“.
- Pfade, Befehle, Dateinamen und Kennungen in Platzhaltern; Beispielpfad „C:\Users\WDAGUtilityAccount\Desktop\…“. Beispielpfade aus eigenem Text dürfen übersetzt werden („D:\Podatki“, „E:\Slike“).
- Standardname eines Checkpoints „{vm} - ({date} - {time})“ wie in Hyper-V.

### Begriffe

| Deutsch | Englisch | Slowenisch | Hinweis |
|---|---|---|---|
| virtuelle Maschine (VM) | virtual machine (VM) | navidezni računalnik (VM) | maskulin; im Fließtext ausschreiben und deklinieren, „VM“ nur auf Knöpfen und in Spalten (unveränderlich) |
| Checkpoint | checkpoint | kontrolna točka | feminin; Plural kontrolne točke / kontrolnih točk; wie Hyper-V-Manager sl |
| Checkpoint anwenden | apply checkpoint | uveljavi kontrolno točko | Knopf „Uveljavi“; Tooltip „Povrni navidezni računalnik na …“ |
| Sandbox (Eintrag) | sandbox | peskovnik | maskulin, klein im Fließtext; Plural peskovniki |
| Windows Sandbox (Feature) | Windows Sandbox | Peskovnik Windows | Featurename, großgeschrieben, deklinierbar („Peskovnika Windows“) – bitte prüfen |
| Sandbox-Profil | sandbox profile | profil peskovnika | |
| Freigabe (Ordner für die Sandbox) | shared folder | mapa v skupni rabi | Plural mape v skupni rabi / map v skupni rabi; „dati v skupno rabo“; Ordner auf dem Sandbox-Desktop „Skupna raba“ |
| Startbefehl (nach der Anmeldung) | logon command | ukaz ob prijavi | Beschriftung „Ukaz po prijavi (LogonCommand)“ |
| Systemabbild | system image | slika sistema | feminin, wie „Varnostna kopija slike sistema“ in Windows |
| Abbild (VHDX eines Systems) | image | slika | Plural slike / slik; „postopek ustvarjanja slike“ für den Imaging-Prozess |
| Festplatte (virtuelle) | hard disk | trdi disk | „navidezni trdi disk“ |
| Differenzplatte | differencing disk | diferencialni disk | Plural diferencialni diski / diferencialnih diskov – bitte prüfen |
| Snapshot (VirtualBox/VMware) | snapshot | posnetek | maskulin; Plural posnetki / posnetkov |
| Volume | volume | nosilec | maskulin; Plural nosilci / nosilcev (Datenträgerverwaltung sl) |
| Laufwerk | drive | pogon | optisches Laufwerk „pogon CD/DVD“ |
| Netzlaufwerk | network drive | omrežni pogon | „preslikan omrežni pogon“ |
| Generation 1/2 | generation | generacija | „generacija 1“, „navidezni računalnik generacije 2“ |
| Arbeitsspeicher | memory | pomnilnik | maskulin |
| Arbeitsspeicher beim Start | startup memory | zagonski pomnilnik | |
| dynamischer Arbeitsspeicher | dynamic memory | dinamični pomnilnik | „Uporabi dinamični pomnilnik“ |
| Prozessor | processor | procesor | „logični procesorji“ |
| Sicherer Start | Secure Boot | varni zagon | Beschriftung „Varni zagon“ |
| virtueller Switch | virtual switch | navidezno stikalo | neutrum; „Default Switch“ bleibt |
| Netzwerkkarte | network adapter | omrežna kartica | feminin („ni povezana“) |
| Integrationsdienste | integration services | storitve integracije | |
| Hyper-V-Administratoren (Gruppe) | Hyper-V Administrators | Skrbniki za Hyper-V | Gruppenname wie im slowenischen Windows – bitte prüfen |
| Starten | start | zaženi | Status „Zaganjanje …“ |
| Herunterfahren | shut down | zaustavi | Status „Zaustavljanje …“ |
| Ausschalten | turn off | izklopi | Status „Izklapljanje …“ |
| Anhalten | pause | začasno zaustavi | Status „Začasno zaustavljanje …“ |
| Fortsetzen | resume | nadaljuj | Status „Nadaljevanje …“ |
| Verbinden (Konsole) | connect | poveži | |
| Aktualisieren | refresh | osveži | |
| Laufzeit | uptime | čas delovanja | |
| Übersicht | overview | pregled | |
| Übernahme (aus VirtualBox/VMware) | adopt | prenesi / prenos | Menü „Prenesi iz _VirtualBox/VMware …“ |
| Import (Hyper-V-Export) | import | uvozi / uvoz | „Uvozi izvoz Hyper-V“ |
| Umwandlung | conversion | pretvorba | Verb „pretvori“, Knopf „Pretvori in ustvari VM …“ |
| Prüfung | check | preverjanje | Plural preverjanja; Knopf „Preveri znova“ |
| Schreibzugriff / nur lesbar | write access / read-only | dostop za pisanje / samo za branje | Häkchen „Dostop za pisanje“ |
| Zwischenablage | clipboard | odložišče | |
| Isolarium unterstützen | Support Isolarium | Podprite Isolarium | |
| Überweisung | bank transfer | bančno nakazilo | |
| Übersetzungsfehler melden | Report a translation error | Prijavi napako v prevodu | |

Weitere feste Formen:

| Deutsch | Englisch | Slowenisch | Hinweis |
|---|---|---|---|
| Neu | New | Novo | Knopf „+ Novo“ (neutrum, gilt für VM, Sandbox und Abbild) |
| Bearbeiten | Edit | Uredi | auch in Meldungen („v „Uredi““) |
| Löschen / Entfernen (Eintrag) | Delete / Remove entry | Izbriši / Odstrani vnos | |
| Erneut prüfen | Check again | Preveri znova | |
| Beenden (Sandbox) | Stop | Ustavi | |
| Gruppenrichtlinie | Group Policy | pravilnik skupine | „oddelek IT“ für „IT department“ |
| Windows-Features aktivieren oder deaktivieren | Turn Windows features on or off | Vklop ali izklop funkcij sistema Windows | bitte prüfen |
| Hyper-V-Verwaltungstools | Hyper-V Management Tools | Orodja za upravljanje Hyper-V | bitte prüfen |
| Hyper-V-Manager | Hyper-V Manager | upravitelj Hyper-V | bitte prüfen |
| Datei-Explorer | File Explorer | Raziskovalec | |
| Papierkorb | Recycle Bin | koš | |
| UAC-Abfrage | UAC prompt | poziv UAC | |
| Firmware | firmware | vdelana programska oprema | |
| Gastbetriebssystem | guest operating system | gostujoči operacijski sistem | |
| Kein Netzwerk | No network | Brez omrežja | |
| Ohne Installationsmedium | No installation media | Brez namestitvenega medija | |
| Fehler / Warnung / Info | Error / Warning / Info | Napaka / Opozorilo / Informacija | Plural napake/napak, opozorila/opozoril |
| Einbinden (VHDX) | mount | vpeti | „dvoklik jo vpne“ |
