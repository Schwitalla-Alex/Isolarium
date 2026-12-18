## Französisch (fr)

Zielvariante: Französisch (Frankreich, fr-FR). Grundlage ist das Grundglossar [`docs/i18n-glossar.md`](../i18n-glossar.md)
(Deutsch → Englisch); die Texte entstehen maschinell aus den englischen `*.en.resx`. Wo Englisch und Französisch sich
unterscheiden, gilt diese Datei. In den Beispielen stehen vor ; : ! ? % und innerhalb « » echte U+202F-Zeichen – beim
Kopieren erhalten.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Durchgehend **« vous »** (Siezen), wie die Microsoft-Styleguides für Französisch. Direkt und knapp wie im Englischen: „Saisissez un nom pour la VM.“ statt „Veuillez saisir …“. Kein „s’il vous plaît“ in Meldungen. |
| Knöpfe, Menüs, Befehle | **Infinitiv** (Microsoft-Konvention): „Démarrer“, „Créer la VM“, „Vérifier à nouveau“, „Copier le chemin“. Anweisungen in Meldungen im **Imperativ** mit „vous“: „Arrêtez d’abord le bac à sable.“ Der englische Lösungsvorschlag „To fix:“ heißt einheitlich „Solution : “. |
| Groß-/Kleinschreibung | Satzschreibung (*sentence case*): nur das erste Wort groß („Créer un point de contrôle“). Großgeschrieben nur Produktnamen, der Featurename „Bac à sable Windows“ und Windows-Begriffe in der Form von Windows („Bureau“, „Corbeille“, „Explorateur de fichiers“, „Panneau de configuration“, „Gestionnaire Hyper-V“). Großbuchstaben behalten den Akzent („État“, „Éteindre“, „À propos d’Isolarium“). |
| Anführungszeichen | **« … »** mit U+202F innen: « Modifier ». Zitat im Zitat: “…”. Nie "…" oder „…“. Gerades `"` nur, wo das Zeichen selbst gemeint ist (Liste unzulässiger Zeichen in Namen). |
| Leerzeichen vor Satzzeichen | **U+202F** (schmales geschütztes Leerzeichen) vor `;` `:` `!` `?` und `%` („Solution : …“, „{percent} %“). Kein Leerzeichen vor `.` `,` `)`. Ausnahme: Kennungen, Pfade und Befehle („D:\Hyper-V“, „{letter}:“) und die Zeichenliste in den `*_InvalidChars`-Texten (dort nur vor dem einleitenden Doppelpunkt). |
| Auslassung | Wie im Original **„ …“** (U+2026 mit Leerzeichen davor) an Knöpfen, Menüs und Statusmeldungen („Parcourir …“, „Vérification …“), damit alle Sprachen gleich aussehen – abweichend von der sonst üblichen französischen Schreibung ohne Leerzeichen. |
| Platzhalter, Apostroph | Namen unverändert (`{name}`, `{count}`), Reihenfolge frei. Apostroph immer typografisch **’** (U+2019): „l’image“, „d’administrateur“. Ein gerades `'` vor `{` `}` `#` macht in ICU den Rest zum Literal. |
| Mehrzahl (CLDR) | Kategorien **one / many / other** in jeder `plural`-Auswahl: `{count, plural, one {# disque} many {# disques} other {# disques}}`. `one` gilt für 0 und 1 („0 disque“), `many` nur für große runde Zahlen (1 000 000) und hat dieselbe Form wie `other`. Zusätzliche Auswahlen aus dem Englischen (z. B. `=0 {}`) bleiben. |
| Genus | Kongruenz beachten: **la VM**, **l’image** (f.), **le bac à sable**, **le point de contrôle**, **le disque dur**, **la carte réseau**, **le commutateur**. Zustände der VM als Femininum („Désactivée“, „Suspendue“, „Enregistrée“). Bei Platzhaltern unbekannten Geschlechts Sätze ohne angeglichenes Partizip bauen („{device} n’est pas disponible, car cette fonction est bloquée …“). Keine Formen wie „enregistré(e)“ – Ausnahme: „lu(e)“ in `Check_Source_Read` (Review). |
| Zahlen, Datum, Größen | Nie im Text, nur über Platzhalter (Kultur der Oberfläche). Einheiten wie im französischen Windows „Mo“, „Go“, „To“ (seit Dezember 2026, zentral in `ByteUnits`; vorher MB/GB), auch in Feldbeschriftungen („Mémoire (Mo)“). |
| Abkürzungen | z. B. → **p. ex.**; ca. → **environ**; ID bleibt **ID** (m.). Sparsam verwenden. |
| Tastenkürzel `_` | Genau ein `_` je Text, wo das Englische eins hat. Menü „+ Nouveau“: oberste Ebene „_Machine virtuelle“ (M), „_Bac à sable“ (B), „_Image système“ (I); Untermenü VM „_Créer …“ (C), „_Importer un export Hyper-V …“ (I), „Migrer depuis _VirtualBox/VMware …“ (V); Bac à sable „_Nouveau profil …“ (N), „Ajouter un profil _existant (.wsb) …“ (E); Image „_Créer …“ (C), „Ajouter une image _existante …“ (E). „_Créer …“ (statt „Créer nouveau/nouvelle“) passt für beide Untermenüs ohne Genusproblem. Feld „_Nom du profil“ (N). |
| Länge | Französisch ist etwa 20–30 % länger als Englisch. Knöpfe und Spaltenköpfe möglichst kurz („CPU“, „Charge CPU“, „Gén.“, „Masquer“); lieber ein kürzeres Synonym als Abschneiden. |
| Emojis und Zeichen | ❤ ✓ ⚠ ▸ → • · – usw. unverändert an derselben Stelle. |

### Tasten

| Deutsch | Englisch | Französisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | Beschriftung französischer Tastaturen/Windows |
| Umschalt | Shift | Maj | |
| Alt | Alt | Alt | |
| Leertaste | Space | Espace | |
| Eingabetaste | Enter | Entrée | |
| Esc | Esc | Échap | |
| Entf | Del | Suppr | |
| F5 | F5 | F5 | „Recharger la liste (F5)“ |
| Doppelklick | double-click | double-clic | „en double-cliquant dessus“ |

### Nicht übersetzt

- Produkt- und Dienstnamen wie im Grundglossar: Isolarium, Hyper-V, Windows, VirtualBox, VMware, QEMU, `qemu-img`,
  Disk2vhd, Sysinternals Suite, PowerShell, `winget`, `vmconnect`, `Compare-VM`, `Export-VM`, `Convert-VHD`, BitLocker,
  GitHub, PayPal, Ko-fi, Google Pay, Apple Pay, Apache License 2.0, VMware Tools, VirtualBox Guest Additions.
- „Default Switch“ (Name des Switches in Hyper-V).
- Formate und Kürzel: VHDX, VHD, VDI, VMDK, ISO, OVA, OVF, `.wsb`, `.vmcx`, UEFI, BIOS, TPM, EFI, WinRE, NTFS, exFAT,
  FAT32, UNC, vGPU, UAC, IBAN, BIC, SEPA, VPN.
- Beschriftungen in Disk2vhd („Use Vhdx“, „Use Volume Shadow Copy“, „VHD File name“, „Create“, „Completed“) und
  Ordnernamen fremder Programme („Snapshots“, „Virtual Machines“, Snapshot Manager).
- Elementnamen der `.wsb`-Datei (`Configuration`, `MemoryInMB`, `HostFolder`, `LogonCommand`).
- Pfade, Befehle, Dateinamen, Kennungen in Platzhaltern.

### Begriffe

| Deutsch | Englisch | Französisch | Hinweis |
|---|---|---|---|
| virtuelle Maschine (VM) | virtual machine (VM) | machine virtuelle (VM) | f.; „la VM“, Mehrzahl „les VM“ (unverändert) |
| Checkpoint | checkpoint | point de contrôle | m.; Mehrzahl „points de contrôle“ |
| Checkpoint anwenden | apply checkpoint | appliquer le point de contrôle | Knopf kurz „Appliquer“; „rétablir la VM au point de contrôle“ im Tooltip |
| Sandbox (Eintrag) | sandbox | bac à sable | m.; Mehrzahl „bacs à sable“; klein, außer im Featurenamen |
| Windows Sandbox (Feature) | Windows Sandbox | Bac à sable Windows | Name des Features in Windows; mit Artikel „le Bac à sable Windows“ |
| Sandbox-Profil | sandbox profile | profil de bac à sable | m. |
| Freigabe (Ordner für die Sandbox) | shared folder | dossier partagé | m.; Ansicht auf dem Bureau des Bac à sable: „Partage“ |
| Startbefehl (nach der Anmeldung) | logon command | commande d’ouverture de session | f.; Feld „Commande d’ouverture de session (LogonCommand)“ |
| Systemabbild | system image | image système | f. |
| Abbild (VHDX eines Systems) | image | image | f.; „l’image“ |
| Festplatte (virtuelle) | hard disk | disque dur | m.; „disque dur virtuel“; bei Übernahme kurz „disque“ |
| Differenzplatte | differencing disk | disque de différenciation | m. |
| Snapshot (VirtualBox/VMware) | snapshot | instantané | m. |
| Volume | volume | volume | m. |
| Laufwerk | drive | lecteur | m. |
| Netzlaufwerk | network drive | lecteur réseau | m.; „lecteur réseau mappé“ für verbundene Laufwerksbuchstaben |
| Generation 1/2 | generation | génération | f.; Spaltenkopf „Gén.“ |
| Arbeitsspeicher | memory | mémoire | f. |
| Arbeitsspeicher beim Start | startup memory | mémoire de démarrage | f. |
| dynamischer Arbeitsspeicher | dynamic memory | mémoire dynamique | f. |
| Prozessor | processor | processeur | m.; Spaltenkopf „CPU“ |
| Sicherer Start | Secure Boot | démarrage sécurisé | m.; klein im Satz, Feldbeschriftung „Démarrage sécurisé“ |
| virtueller Switch | virtual switch | commutateur virtuel | m.; kurz „commutateur“ |
| Netzwerkkarte | network adapter | carte réseau | f. |
| Integrationsdienste | integration services | services d’intégration | m. Pl. |
| Hyper-V-Administratoren (Gruppe) | Hyper-V Administrators | Administrateurs Hyper-V | Gruppenname wie in Windows, in « » |
| Starten | start | démarrer | Knopf „Démarrer“; Zustand „Démarrage …“ |
| Herunterfahren | shut down | arrêter | Knopf „Arrêter“; auch für das Beenden der Sandbox |
| Ausschalten | turn off | éteindre | Knopf „Éteindre“; Zustand „Extinction …“ |
| Anhalten | pause | suspendre | Knopf „Suspendre“; Zustand „Suspendue“ |
| Fortsetzen | resume | reprendre | Knopf „Reprendre“; Zustand „Reprise“ |
| Verbinden (Konsole) | connect | se connecter | Knopf „Se connecter“ |
| Aktualisieren | refresh | actualiser | Knopf „Actualiser“; „Actualisé à {time}“ |
| Laufzeit | uptime | durée de fonctionnement | f. |
| Übersicht | overview | vue d’ensemble | f. |
| Übernahme (aus VirtualBox/VMware) | adopt | migrer / migration | „Migrer une VM depuis VirtualBox ou VMware“; „reprendre“ nur für übernommene Werte („Valeurs reprises de …“) |
| Import (Hyper-V-Export) | import | importer | „Importer un export Hyper-V“; Hauptwort „importation“ |
| Umwandlung | conversion | conversion | f. |
| Prüfung | check | vérification | f.; „Vérifier à nouveau“ |
| Schreibzugriff / nur lesbar | write access / read-only | accès en écriture / lecture seule | Kontrollkästchen „Accès en écriture“ |
| Zwischenablage | clipboard | presse-papiers | m., unveränderlich |
| Isolarium unterstützen | Support Isolarium | Soutenir Isolarium | |
| Überweisung | bank transfer | virement bancaire | m. |
| Übersetzungsfehler melden | Report a translation error | Signaler une erreur de traduction | |
| Gruppenrichtlinie | Group Policy | stratégie de groupe | wie Windows |
| Windows-Features aktivieren oder deaktivieren | Turn Windows features on or off | Activer ou désactiver des fonctionnalités Windows | Name des Dialogs in Windows |
| Hyper-V-Verwaltungstools | Hyper-V Management Tools | Outils de gestion Hyper-V | Featurename in Windows |
| Benutzerkontensteuerung | UAC prompt | invite UAC | f. |
| Firmware | firmware | microprogramme | m. |
| Gastbetriebssystem | guest operating system | système d’exploitation invité | m.; kurz „l’invité“ |
| Vorlage (Sicherer Start) | template | modèle | „Autorité de certification UEFI Microsoft“ wie im Hyper-V-Manager |
