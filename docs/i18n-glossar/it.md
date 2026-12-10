## Italienisch (it)

Verbindliche Begriffe und Regeln für die italienische Oberfläche von Isolarium. Grundlage ist das Grundglossar
[`docs/i18n-glossar.md`](../i18n-glossar.md); die `*.it.resx` entstehen aus den englischen `*.en.resx`, übersetzt wird
mit Blick auf Deutsch **und** Englisch. Die Texte sind maschinell übersetzt und nicht von Muttersprachlern durchgesehen.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Durchgehend **„tu“** (informell, direkt), wie Windows 11 und Microsoft-Software auf Italienisch („Puoi …“, „Scegli …“). Kein „per favore“ in jeder Meldung: „Please enter a name“ → „Inserisci un nome.“ Pronomen klein („ti“, „tuo“). |
| Knöpfe und Menüs | **Imperativ 2. Person Singular** wie in Windows: „Avvia“, „Arresta“, „Disattiva“, „Salva“, „Annulla“, „Elimina“, „Controlla di nuovo“. Nicht Infinitiv („Salvare“). Anweisungen in Meldungen ebenfalls im Imperativ. Fehlermeldungen „Could not …“ → „Impossibile …“. Ersatz für „To fix:“ → „Soluzione:“. |
| Groß-/Kleinschreibung | *Sentence case* für Knöpfe, Menüs, Überschriften und Beschriftungen („Crea checkpoint“, „Cartella di destinazione“). Groß nur am Satzanfang und bei Eigennamen; „Sandbox di Windows“ als Featurename groß, „la sandbox“ als Eintrag klein. |
| Anführungszeichen | “…” (typografisch, wie der Microsoft-Styleguide Italienisch); innen ‘…’. Keine « ». Gerades `"` nur, wo das Zeichen selbst gemeint ist (Liste unzulässiger Zeichen in Namen). |
| Auslassung | Wie im Original „ …“ (U+2026 mit Leerzeichen davor): „Sfoglia …“, „Avvio in corso …“. |
| Platzhalter und Apostroph | Dieselben ICU-Namen (`{name}`, `{count}`), Reihenfolge frei. Apostroph **immer** typografisch ’ (U+2019): „l’immagine“, „dell’host“, „un’unità“. Ein gerades ' vor `{` `}` `#` würde den Rest als ICU-Literal verschlucken. Großes È als „È“, nie „E'“. |
| Mehrzahl (CLDR) | Kategorien **`one`, `many`, `other`** in jeder `plural`-Auswahl; `many` (große runde Zahlen, „1 milione di …“) hat dieselbe Form wie `other`. `=0` usw. aus dem Englischen bleiben. Beispiel: `{count, plural, one {# disco} many {# dischi} other {# dischi}}`. Lehnwörter sind unveränderlich: „1 checkpoint / 3 checkpoint“, „2 snapshot“, „le VM“. |
| Genus-Angleichung | Adjektive und Partizipien richten sich nach dem Bezugswort: „la VM … disattivata“, „l’immagine … usata“, „il disco … creato“, „la cartella … condivisa“. Für Platzhalter mit wechselndem Inhalt (`{device}`, `{what}`) Sätze so bauen, dass keine Angleichung nötig ist („Impossibile usare “{device}” perché …“) oder alle möglichen Werte dasselbe Genus haben (`{what}` ist immer „unità“/„cartella“ → feminin). |
| Zahlen, Datum, Größen | Nie im Text, nur über Platzhalter (Kultur it: 1.234,5; „50%“ ohne Leerzeichen). Uhrzeit „alle {time}“, Datum „dal …“. |
| Tastenkürzel `_` | Genau ein `_` je Text, wenn das Englische eines hat; innerhalb einer Menüebene verschiedene Buchstaben. Menü „+ Nuovo“: *_Macchina virtuale / _Sandbox / _Immagine di sistema* (m, s, i); VM: *_Crea nuova … / _Importa esportazione Hyper-V … / Migra da _VirtualBox/VMware …* (c, i, v); Sandbox: *_Nuovo profilo … / Aggiungi profilo _esistente (.wsb) …* (n, e); Abbild: *_Crea nuova … / Aggiungi immagine _esistente …* (c, e). „_Crea nuova“ ist feminin, weil es für „VM“ und „immagine“ gilt. |
| Länge | Italienisch ist etwa 15–30 % länger als Englisch. Knöpfe kurz halten (feste Breiten): „Riavvia come amministratore“, „Converti e crea VM …“, „Ho capito, avvia“; Spaltenköpfe abkürzen („Gen.“, „Tempo attività“). Längere Erklärungen gehören in Tooltips. |

### Tasten

| Deutsch | Englisch | Italienisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Maiusc | wie Windows it |
| Alt | Alt | Alt | |
| Eingabetaste | Enter | Invio | |
| Esc | Esc | Esc | |
| Entf | Del | Canc | |
| F5 | F5 | F5 | „Ricarica l’elenco (F5)“ |
| Doppelklick | double-click | doppio clic | „con un doppio clic“ |

### Nicht übersetzt

- Produkt- und Dienstnamen: Isolarium, Hyper-V, Windows, VirtualBox, VMware, QEMU, `qemu-img`, Disk2vhd, Sysinternals Suite,
  PowerShell, `winget`, `vmconnect`, `Compare-VM`, `Export-VM`, `Convert-VHD`, BitLocker, GitHub, PayPal, Ko-fi,
  Google Pay, Apple Pay, Google Drive, Apache License 2.0.
- „Default Switch“ und Ordnernamen wie „Virtual Machines“, „Snapshots“.
- Windows-Namen in der Form, die Windows auf Italienisch zeigt: „Amministratori Hyper-V“, „Sandbox di Windows“,
  „Attiva o disattiva funzionalità di Windows“, „Gestione di Hyper-V“, „Esplora file“, „Criteri di gruppo“, „Cestino“,
  „Pannello di controllo › Crittografia unità BitLocker“, „Strumenti di gestione di Hyper-V“, Dateidialog „Seleziona cartella“.
- Formate und Kürzel: VHDX, VHD, VDI, VMDK, ISO, OVA, OVF, `.wsb`, `.vmcx`, UEFI, BIOS, TPM, EFI, WinRE, UNC, NTFS,
  exFAT, FAT32, vGPU, UAC, IBAN, BIC, SEPA, MB, GB, ID.
- Beschriftungen in Disk2vhd („Use Vhdx“, „Use Volume Shadow Copy“, „VHD File name“, „Create“, „Completed“) und
  Secure-Boot-Vorlagen („Microsoft Windows“, „Microsoft UEFI Certificate Authority“, „Microsoft UEFI CA“).
- Elementnamen der `.wsb`-Dateien („Configuration“, „HostFolder“, „MemoryInMB“, „LogonCommand“), Pfade, Befehle,
  Dateinamen, Kennungen in Platzhaltern.

### Begriffe

| Deutsch | Englisch | Italienisch | Hinweis |
|---|---|---|---|
| virtuelle Maschine (VM) | virtual machine (VM) | macchina virtuale (VM) | „la VM“, Mehrzahl „le VM“ (unveränderlich) |
| Checkpoint | checkpoint | checkpoint | mask., unveränderlich („il checkpoint“, „i checkpoint“), wie Hyper-V it |
| Checkpoint anwenden | apply checkpoint | applica checkpoint | Knopf „Applica“; Tooltip „Riporta la VM al checkpoint …“ |
| Sandbox (Eintrag) | sandbox | sandbox | fem., unveränderlich („la sandbox“, „le sandbox“); Status „Pronta“ |
| Windows Sandbox (Feature) | Windows Sandbox | Sandbox di Windows | fem.; ohne Artikel als Subjekt („Sandbox di Windows non è installata“) |
| Sandbox-Profil | sandbox profile | profilo sandbox | mask. |
| Freigabe (Ordner für die Sandbox) | shared folder | cartella condivisa | fem.; Ordner auf dem Desktop der Sandbox kurz „Condivisione“ |
| Startbefehl (nach der Anmeldung) | logon command | comando di accesso | Beschriftung „Comando dopo l’accesso (LogonCommand)“ |
| Systemabbild | system image | immagine di sistema | fem. |
| Abbild (VHDX eines Systems) | image | immagine | fem.; „Crea VM da immagine“ |
| Festplatte (virtuelle) | hard disk | disco rigido | mask.; „disco rigido virtuale“; bei Übernahme kurz „disco“ |
| Differenzplatte | differencing disk | disco differenze | mask., wie Hyper-V it |
| Snapshot (VirtualBox/VMware) | snapshot | snapshot | mask., unveränderlich („lo snapshot“, „gli snapshot“) |
| Volume | volume | volume | mask., Mehrzahl „volumi“ |
| Laufwerk | drive | unità | fem., unveränderlich; „lettera di unità“ |
| Netzlaufwerk | network drive | unità di rete | fem. |
| Generation 1/2 | generation | generazione | fem.; Spaltenkopf „Gen.“ |
| Arbeitsspeicher | memory | memoria | fem. |
| Arbeitsspeicher beim Start | startup memory | memoria di avvio | |
| dynamischer Arbeitsspeicher | dynamic memory | memoria dinamica | |
| Prozessor | processor | processore | mask. |
| Sicherer Start | Secure Boot | avvio protetto | mask., wie Windows it |
| virtueller Switch | virtual switch | commutatore virtuale | mask., wie Hyper-V it; Eigenname „Default Switch“ bleibt |
| Netzwerkkarte | network adapter | scheda di rete | fem.; „connessa“/„non connessa“ |
| Integrationsdienste | integration services | servizi di integrazione | |
| Hyper-V-Administratoren (Gruppe) | Hyper-V Administrators | Amministratori Hyper-V | Gruppenname, in Anführungszeichen |
| Starten | start | avvia | Status „Avvio in corso …“ |
| Herunterfahren | shut down | arresta | Status „Arresto in corso …“; auch „Stop“ der Sandbox → „Arresta“ |
| Ausschalten | turn off | disattiva | Status VM „Disattivata“ |
| Anhalten | pause | sospendi | Status „In pausa“ |
| Fortsetzen | resume | riprendi | |
| Verbinden (Konsole) | connect | connetti | |
| Aktualisieren | refresh | aggiorna | „Aggiornato alle {time}“ |
| Laufzeit | uptime | tempo di attività | Spaltenkopf kurz „Tempo attività“ |
| Übersicht | overview | panoramica | |
| Übernahme (aus VirtualBox/VMware) | adopt | migra / migrazione | „Migra da VirtualBox/VMware …“; „non verrà migrato“ |
| Import (Hyper-V-Export) | import | importa / importazione | „Importa esportazione Hyper-V“ |
| Umwandlung | conversion | conversione | fem. |
| Prüfung | check | controllo | mask.; „Controlli prima dell’avvio“, Knopf „Controlla di nuovo“ |
| Schreibzugriff / nur lesbar | write access / read-only | accesso in scrittura / sola lettura | „di sola lettura“ als Adjektiv |
| Zwischenablage | clipboard | Appunti | groß wie in Windows it, Mehrzahl („Gli Appunti sono in uso“) |
| Isolarium unterstützen | Support Isolarium | Sostieni Isolarium | |
| Überweisung | bank transfer | bonifico bancario | „Causale“ = Verwendungszweck |
| Übersetzungsfehler melden | Report a translation error | Segnala un errore di traduzione | |
| Zielordner | destination folder / target folder | cartella di destinazione | |
| Quelle (der Übernahme) | source | origine | fem. („l’origine“) |
| Gastbetriebssystem | guest operating system | sistema operativo guest | „guest“ mask., unveränderlich |
| Installationsmedium | installation media | supporto di installazione | |
| Gruppenrichtlinie | Group Policy | Criteri di gruppo | |
| IT-Abteilung | IT department | reparto IT | „il tuo reparto IT“ |
| Eintrag (Liste) | entry | voce | fem.; „Rimuovi voce“ |
| Benutzerkontensteuerung | UAC prompt | richiesta UAC | |
