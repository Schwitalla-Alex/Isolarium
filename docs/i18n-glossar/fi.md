## Finnisch (fi)

Verbindliche Begriffe und Regeln für die finnische Oberfläche von Isolarium. Grundlage ist `docs/i18n-glossar.md`;
übersetzt wird aus der englischen Fassung (`*.en.resx`), der deutsche Text klärt die Bedeutung. Die Texte sind
maschinell übersetzt und nicht von Muttersprachlern durchgesehen.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Wie im Microsoft-Styleguide für Finnisch und in Windows 11: direkte Anrede in der 2. Person Singular, aber fast immer ohne Pronomen – Imperativ („Valitse kansio“) bzw. Possessivsuffix („käyttäjätilisi“, „tilisi“). Kein Siezen („Te“, „Valitkaa“). Wo es geht, Passiv oder unpersönlich: „Virtuaalikonetta ei voitu käynnistää.“, „Peruutettu.“ – auch geschlechtsneutral. Kein „ole hyvä ja“ in Meldungen (englisches „please“ entfällt). |
| Knöpfe und Menübefehle | Imperativ 2. Person Singular wie in Windows und im Hyper-V-Manager: „Käynnistä“, „Sammuta“, „Katkaise virta“, „Keskeytä“, „Jatka“, „Yhdistä“, „Muokkaa“, „Poista“, „Päivitä“, „Luo VM“. Überschriften, Reiter und Abschnitte als Substantiv („Yleiskatsaus“, „Tarkistuspisteet“, „Tarkistukset“). Laufende Vorgänge im Passiv Präsens („Käynnistetään …“, „Tarkistetaan …“). Fragen in Dialogen als „Haluatko …?“ bzw. Passiv mit „-ko/-kö“ („Käynnistetäänkö silti?“). |
| Zustände | Zustände einer VM als Partizip Perfekt Passiv („Sammutettu“, „Keskeytetty“, „Tallennettu“) bzw. „Käynnissä“; Übergänge im Präsens („Käynnistyy“, „Sammuu“) oder Passiv („Tallennetaan“, „Keskeytetään“, „Jatketaan“). Sandbox-Zustände „Valmis“, „Käynnissä“. |
| Groß-/Kleinschreibung | *Sentence case* für Knöpfe, Menüs, Überschriften und Beschriftungen. Großgeschrieben nur Satzanfang, Eigen- und Produktnamen. Sprachnamen klein („saksa“, „englanti“). „internet“ im Fließtext klein, als alleinstehende Beschriftung „Internet“, Kompositum „Internet-yhteys“. |
| Anführungszeichen | ”…” (U+201D auf beiden Seiten, finnische Norm und Microsoft). Zitat im Zitat ’…’ (U+2019). Gerades `"` nur, wo das Zeichen selbst gemeint ist (Liste unzulässiger Zeichen). |
| Leerzeichen und Striche | Keine Leerzeichen vor `. , ; : ! ?`. Halbgeviertstrich mit Leerzeichen als Gedankenstrich („Isolarium – käyttöoikeus puuttuu“). Bereiche mit Halbgeviertstrich („1–{max}“). Prozent mit geschütztem Leerzeichen („{percent} %“, CLDR fi). |
| Auslassung | Abweichend vom StudyScope-Glossar wie im Original von Isolarium: „ …“ (Leerzeichen + U+2026), damit Knöpfe in allen Sprachen gleich aussehen („Selaa …“, „Tarkistetaan …“). |
| Platzhalter, ICU | Namen und Anzahl der Platzhalter unverändert, Reihenfolge frei. `select`/`plural`-Struktur erhalten, nur die Texte in den Zweigen übersetzen; `#` bleibt. ICU-Quoting `'…'` aus dem Englischen übernehmen. Apostroph sonst nur typografisch ’ (U+2019) – ein gerades ' vor `{ } #` würde den Rest als Literal verschlucken. |
| Einzahl/Mehrzahl (CLDR fi) | Genau die Kategorien `one` und `other`, beide angeben (nicht `=1`); zusätzliche Fälle aus dem Englischen (`=0`) bleiben. Nach Zahlen größer 1 steht der Partitiv Singular: `{count, plural, one {# suoritin} other {# suoritinta}}`, „# levyä“, „# tilannevedosta“. Verben nach Zahlen stehen im Singular. Immer die ganze Phrase in jeden Zweig schreiben. |
| Fälle bei Platzhaltern | Finnisch hängt Kasusendungen an das Wort. An einen Platzhalter darf keine Endung (`{name}:ssa` ist verboten – Stammform und Vokalharmonie sind unbekannt). Stattdessen trägt ein Gattungswort den Kasus („kansioon ”{folder}””, „virtuaalikoneen ”{name}” kiintolevy“, „tiedostoa ”{file}” ei voitu lukea“, „asemassa {drive}“), oder Doppelpunkt („Levyjä: {count}“, „Kopioi leikepöydälle: {label}“, „Vapaana kohteessa: {free}“), Klammer („Kirjoitusoikeus ({what})“) bzw. `{what}: ei voi jakaa, koska …`. Produktnamen werden wie im finnischen Windows mit Endung gebeugt, wenn sie fest sind („Hyper-V:hen“, „VirtualBoxista“, „Windows Sandboxia“), sonst mit Gattungswort („Disk2vhd-ohjelma“, „qemu-img-työkalu“). |
| Zahlen, Datum, Größen | Nie im Text festschreiben, nur über Platzhalter (Kultur fi-FI: Dezimalkomma, Tausendertrenner geschütztes Leerzeichen). Einheiten wie im Original („MB“, „GB“) – abweichend von StudyScope nicht „Mt/Gt“, weil die Werte von Hyper-V in MB/GB eingegeben werden; Genitiv mit Doppelpunkt („2 MB:n monikerta“, „4 GB:n tiedostot“). Tage als „pv“ („{days} pv {time}“). |
| Abkürzungen | z. B. → „esim.“; ca./etwa → „noin“; höchstens → „enintään“; mindestens → „vähintään“; Generation in der Spalte → „Sp.“. |
| Tastenkürzel `_` | Wo das Englische ein `_` hat, genau ein `_` vor einem passenden Buchstaben. Menü „+ Uusi“: oberste Ebene „_Virtuaalikone“ (V), „_Hiekkalaatikko“ (H), „_Järjestelmän näköistiedosto“ (J); Untermenü VM „_Luo uusi …“ (L), „_Tuo Hyper-V-vienti …“ (T), „Siirrä _VirtualBoxista/VMwaresta …“ (V); Sandbox „_Uusi profiili …“ (U), „Lisää _aiemmin luotu profiili (.wsb) …“ (A); Abbild „_Luo uusi …“ (L), „Lisää _aiemmin luotu näköistiedosto …“ (A). |
| Länge | Finnische Komposita sind lang; Texte sind etwa 10–30 % länger als Englisch. Knöpfe so kurz wie möglich: „Luo VM“, „Poista VM“, „Luo VM näköistiedostosta“; im Fließtext dagegen „virtuaalikone“ ausschreiben. |
| „To fix:“ | „Ratkaisu:“ (einheitlich in allen Prüfmeldungen). |
| Häkchen entfernen | „poista valinta ”…””. |

### Tasten

| Deutsch | Englisch | Finnisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | finnische Tastaturen tragen „Ctrl“ |
| Umschalt | Shift | Vaihto | Microsoft-Terminologie |
| Alt | Alt | Alt | |
| Leertaste | Space | välilyönti | |
| Eingabetaste | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| F5 | F5 | F5 | „Lataa luettelo uudelleen (F5)“ |
| Doppelklick | double-click | kaksoisnapsautus | Anweisung „kaksoisnapsauta“ |

### Nicht übersetzt

- Produkt- und Dienstnamen: Isolarium, Hyper-V, Windows, Windows Sandbox (siehe Begriffe), VirtualBox, VMware, QEMU, `qemu-img`, Disk2vhd, Sysinternals Suite, PowerShell, `winget`, `vmconnect`, `Compare-VM`, `Export-VM`, `Convert-VHD`, BitLocker, GitHub, PayPal, Ko-fi, Google Pay, Apple Pay, Google Drive, Apache License 2.0. Beugung mit Endung nach finnischer Regel („Isolariumia“, „Hyper-V:ssä“, „wingetillä“) oder mit Gattungswort („Disk2vhd-ohjelma“).
- „Default Switch“; Gruppen- und Featurenamen in der Form des finnischen Windows (siehe Tabelle).
- Formate und Kürzel: VHDX, VHD, VDI, VMDK, ISO, OVA, OVF, `.wsb`, `.vmcx`, UEFI, BIOS, TPM, EFI, MBR, GPT, NTFS, exFAT, FAT32, UNC, UAC, vGPU, VM, IBAN, BIC, SEPA, MB, GB.
- Beschriftungen in Disk2vhd („Use Vhdx“, „Use Volume Shadow Copy“, „VHD File name“, „Create“, „Completed“), der Hyper-V-Exportordner „Virtual Machines“, der Ordner „Snapshots“ von VirtualBox, „Snapshot Manager“ von VMware, „VMware Tools“, „VirtualBox Guest Additions“.
- Elementnamen der `.wsb`-Datei („Configuration“, „MemoryInMB“, „HostFolder“, „LogonCommand“), die Secure-Boot-Vorlagen „Microsoft Windows“, „Microsoft UEFI Certificate Authority“/„Microsoft UEFI CA“.
- Pfade, Befehle, Dateinamen und Kennungen in Platzhaltern; Beispielpfad „C:\Users\WDAGUtilityAccount\Desktop\…“.

### Begriffe

| Deutsch | Englisch | Finnisch | Hinweis |
|---|---|---|---|
| virtuelle Maschine (VM) | virtual machine (VM) | virtuaalikone (VM) | im Fließtext ausschreiben und beugen („virtuaalikoneen“, „virtuaalikonetta“), „VM“ nur auf Knöpfen, in Spalten und im Filter-Kürzel |
| Checkpoint | checkpoint | tarkistuspiste | wie Hyper-V-Manager fi; Plural tarkistuspisteet, Partitiv tarkistuspisteitä |
| Checkpoint anwenden | apply checkpoint | käytä tarkistuspistettä | Knopf „Käytä“; Tooltip „Palauta virtuaalikone valittuun tarkistuspisteeseen“ |
| Sandbox (Eintrag) | sandbox | hiekkalaatikko | klein im Fließtext; Plural hiekkalaatikot – bitte prüfen |
| Windows Sandbox (Feature) | Windows Sandbox | Windows Sandbox | Featurename wie Produktname, gebeugt „Windows Sandboxia/-in“, Kompositum „Windows Sandbox -määritys“ – bitte prüfen |
| Sandbox-Profil | sandbox profile | hiekkalaatikkoprofiili | |
| Freigabe (Ordner für die Sandbox) | shared folder | jaettu kansio | Plural jaetut kansiot / jaettua kansiota; Ordner auf dem Sandbox-Desktop „Jaettu“ |
| Startbefehl (nach der Anmeldung) | logon command | kirjautumiskomento | Beschriftung „Komento kirjautumisen jälkeen (LogonCommand)“ |
| Systemabbild | system image | järjestelmän näköistiedosto | wie die Windows-Sicherung („Luo järjestelmän näköistiedosto“) |
| Abbild (VHDX eines Systems) | image | näköistiedosto | „näköistiedoston luontiprosessi“ für den Imaging-Prozess |
| Festplatte (virtuelle) | hard disk | kiintolevy | „virtuaalinen kiintolevy“ |
| Differenzplatte | differencing disk | erotteleva levy | bitte prüfen |
| Snapshot (VirtualBox/VMware) | snapshot | tilannevedos | Plural tilannevedokset / tilannevedosta |
| Volume | volume | taltio | Plural taltiot / taltiota |
| Laufwerk | drive | asema | optisches Laufwerk „CD/DVD-asema“ |
| Netzlaufwerk | network drive | verkkoasema | |
| Generation 1/2 | generation | sukupolvi | „sukupolvi 1“, „sukupolven 2 virtuaalikone“; Spalte „Sp.“ |
| Arbeitsspeicher | memory | muisti | |
| Arbeitsspeicher beim Start | startup memory | käynnistysmuisti | |
| dynamischer Arbeitsspeicher | dynamic memory | dynaaminen muisti | „Käytä dynaamista muistia“ |
| Prozessor | processor | suoritin | „loogiset suorittimet“ |
| Sicherer Start | Secure Boot | suojattu käynnistys | Beschriftung „Suojattu käynnistys“ |
| virtueller Switch | virtual switch | virtuaalikytkin | kurz „kytkin“; „Default Switch“ bleibt – bitte prüfen |
| Netzwerkkarte | network adapter | verkkosovitin | |
| Integrationsdienste | integration services | integrointipalvelut | |
| Hyper-V-Administratoren (Gruppe) | Hyper-V Administrators | Hyper-V-järjestelmänvalvojat | Gruppenname wie im finnischen Windows – bitte prüfen |
| Starten | start | käynnistä | Status „Käynnistetään …“ |
| Herunterfahren | shut down | sammuta | Status „Sammutetaan …“ |
| Ausschalten | turn off | katkaise virta | Status „Katkaistaan virtaa …“ |
| Anhalten | pause | keskeytä | Status „Keskeytetään …“ |
| Fortsetzen | resume | jatka | Status „Jatketaan …“ |
| Verbinden (Konsole) | connect | yhdistä | |
| Aktualisieren | refresh | päivitä | |
| Laufzeit | uptime | käyttöaika | wie Task-Manager |
| Übersicht | overview | yleiskatsaus | |
| Übernahme (aus VirtualBox/VMware) | adopt | siirrä / siirto | Menü „Siirrä _VirtualBoxista/VMwaresta …“ |
| Import (Hyper-V-Export) | import | tuo / tuonti | „Tuo Hyper-V-vienti“ |
| Umwandlung | conversion | muunto | Verb „muunna“, Knopf „Muunna ja luo VM …“ |
| Prüfung | check | tarkistus | Plural tarkistukset; Knopf „Tarkista uudelleen“ |
| Schreibzugriff / nur lesbar | write access / read-only | kirjoitusoikeus / vain luku | Häkchen „Kirjoitusoikeus“; „vain luku -tilassa“ |
| Zwischenablage | clipboard | leikepöytä | |
| Isolarium unterstützen | Support Isolarium | Tue Isolariumia | |
| Überweisung | bank transfer | tilisiirto | Verwendungszweck „Viesti“ |
| Übersetzungsfehler melden | Report a translation error | Ilmoita käännösvirheestä | |

Weitere feste Formen:

| Deutsch | Englisch | Finnisch | Hinweis |
|---|---|---|---|
| Neu | New | Uusi | Knopf „+ Uusi“ |
| Bearbeiten | Edit | Muokkaa | auch in Meldungen („kohdassa ”Muokkaa””) |
| Löschen / Entfernen (Eintrag) | Delete / Remove entry | Poista / Poista merkintä | |
| Erneut prüfen | Check again | Tarkista uudelleen | |
| Beenden (Sandbox) | Stop | Pysäytä | |
| Gruppenrichtlinie | Group Policy | ryhmäkäytäntö | „IT-osasto“ für „IT department“ |
| Windows-Features aktivieren oder deaktivieren | Turn Windows features on or off | Ota Windowsin ominaisuuksia käyttöön tai poista niitä käytöstä | bitte prüfen |
| Hyper-V-Verwaltungstools | Hyper-V Management Tools | Hyper-V:n hallintatyökalut | bitte prüfen |
| Hyper-V-Manager | Hyper-V Manager | Hyper-V-hallinta | bitte prüfen |
| Datei-Explorer | File Explorer | Resurssienhallinta | |
| Papierkorb | Recycle Bin | Roskakori | |
| UAC-Abfrage | UAC prompt | UAC-kehote | |
| Firmware | firmware | laiteohjelmisto | |
| Gastbetriebssystem | guest operating system | vieraskäyttöjärjestelmä | |
| Kein Netzwerk | No network | Ei verkkoa | |
| Ohne Installationsmedium | No installation media | Ei asennusmediaa | |
| Fehler / Warnung / Info | Error / Warning / Info | Virhe / Varoitus / Tieto | Plural virhettä/varoitusta nach Zahlen |
