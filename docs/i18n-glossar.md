# Glossar der Oberfläche

Verbindliche Begriffe und Regeln für die Übersetzung von Isolarium (Muster: Glossar von StudyScope). Das Original ist
Deutsch (neutrale `*.resx`), Englisch steht in `*.en.resx` und ist von Hand geprüft. Jede weitere Sprache hat ein
eigenes Glossar unter [`docs/i18n-glossar/`](i18n-glossar/) mit Grundregeln (Anrede, Anführungszeichen, Mehrzahl,
Tasten) und denselben Begriffen; ihre Texte entstehen maschinell aus den englischen `*.en.resx` und sind nicht von
Muttersprachlern durchgesehen (Hinweis in README und Sprachmenü). Was in einer Sprache fehlt, ergänzt der Build aus dem
Englischen (`build/i18n/FillTranslationGaps.cs`).

Wer einen Begriff hier findet, nimmt genau diese Form – auch in Meldungen, die ihn nur erwähnen (Knopf und Meldung
müssen übereinstimmen).

## Grundregeln

| Thema | Deutsch | Englisch |
|---|---|---|
| Anrede | „Sie“ | „you“, direkt; kein „please“ in jeder Meldung |
| Groß-/Kleinschreibung | normale Rechtschreibung | *sentence case* („Create checkpoint“) |
| Anführungszeichen | „…“ | “…” (typografisch; gerades `"` nur, wo das Zeichen selbst gemeint ist) |
| Auslassung | „ …“ (ein Zeichen U+2026, mit Leerzeichen davor) | ebenso |
| Platzhalter | benannt im ICU-Format: `{count}`, `{name}` | dieselben Namen, Reihenfolge frei |
| Mehrzahl | `{count, plural, one {# Checkpoint} other {# Checkpoints}}` | jede Sprache nennt genau ihre CLDR-Kategorien |
| Apostroph | in Texten mit Platzhaltern nur typografisch ’ (ein gerades ' vor `{` `}` `#` macht den Rest zum Literal) | ebenso |
| Tastenkürzel | `_` vor dem Buchstaben („_Virtuelle Maschine“) | in jeder Sprache genau ein `_`; innerhalb eines Menüs verschiedene Buchstaben |
| Zahlen, Datum, Größen | nie im Text, nur über Platzhalter (Kultur der Oberfläche) | ebenso |

Tastenkürzel im Menü „+ Neu“: oberste Ebene *Virtuelle Maschine / Sandbox / Systemabbild*; darunter je Untermenü
*Neu erstellen / Hyper-V-Export importieren / Übernahme aus VirtualBox/VMware*, *Neues Profil / Vorhandenes Profil*,
*Neu erstellen / Vorhandenes Abbild*. Innerhalb jeder Ebene müssen die Buchstaben verschieden sein.

## Nicht übersetzt

- Produkt- und Dienstnamen: Isolarium, Hyper-V, Windows, VirtualBox, VMware, QEMU, `qemu-img`, Disk2vhd, PowerShell,
  `winget`, `vmconnect`, `Compare-VM`, BitLocker, GitHub, PayPal, Ko-fi, Google Pay, Apple Pay, Apache License 2.0.
- „Default Switch“ (Name des Switches in Hyper-V), Gruppen- und Featurenamen nur in der Form, die Windows in der
  jeweiligen Sprache zeigt (siehe Tabelle).
- Formate und Kürzel: VHDX, VHD, VDI, VMDK, ISO, OVA, OVF, `.wsb`, `.vmcx`, UEFI, BIOS, TPM, NTFS, FAT32, vGPU, IBAN,
  SEPA, MB, GB.
- Beschriftungen in Disk2vhd („Use Vhdx“, „Use Volume Shadow Copy“, „VHD File name“, „Create“) – das Programm ist nur
  englisch.
- Pfade, Befehle, Dateinamen, Kennungen in Platzhaltern.

## Begriffe

| Deutsch | Englisch | Französisch | Spanisch | Italienisch | Portugiesisch (PT) | Niederländisch | Polnisch |
|---|---|---|---|---|---|---|---|
| virtuelle Maschine (VM) | virtual machine (VM) | machine virtuelle (VM) | máquina virtual (VM) | macchina virtuale (VM) | máquina virtual (VM) | virtuele machine (VM) | maszyna wirtualna (VM) |
| Checkpoint | checkpoint | point de contrôle | punto de control | checkpoint | ponto de verificação | controlepunt | punkt kontrolny |
| Checkpoint anwenden | apply checkpoint | appliquer le point de contrôle | aplicar el punto de control | applica checkpoint | aplicar o ponto de verificação | controlepunt toepassen | zastosuj punkt kontrolny |
| Sandbox (Eintrag) | sandbox | bac à sable | espacio aislado | sandbox | sandbox | sandbox | piaskownica |
| Windows Sandbox (Feature) | Windows Sandbox | Bac à sable Windows | Espacio aislado de Windows | Sandbox di Windows | Sandbox do Windows | Windows Sandbox | Piaskownica systemu Windows |
| Sandbox-Profil | sandbox profile | profil de bac à sable | perfil de espacio aislado | profilo sandbox | perfil de sandbox | sandboxprofiel | profil piaskownicy |
| Freigabe (Ordner für die Sandbox) | shared folder | dossier partagé | carpeta compartida | cartella condivisa | pasta partilhada | gedeelde map | folder udostępniony |
| Startbefehl (nach der Anmeldung) | logon command | commande d’ouverture de session | comando de inicio de sesión | comando di accesso | comando de início de sessão | aanmeldopdracht | polecenie logowania |
| Systemabbild | system image | image système | imagen del sistema | immagine di sistema | imagem do sistema | systeemimage | obraz systemu |
| Abbild (VHDX eines Systems) | image | image | imagen | immagine | imagem | image | obraz |
| Festplatte (virtuelle) | hard disk | disque dur | disco duro | disco rigido | disco rígido | harde schijf | dysk twardy |
| Differenzplatte | differencing disk | disque de différenciation | disco de diferenciación | disco differenze | disco diferenciador | differentiërende schijf | dysk różnicowy |
| Snapshot (VirtualBox/VMware) | snapshot | instantané | instantánea | snapshot | instantâneo | momentopname | migawka |
| Volume | volume | volume | volumen | volume | volume | volume | wolumin |
| Laufwerk | drive | lecteur | unidad | unità | unidade | station | dysk |
| Netzlaufwerk | network drive | lecteur réseau | unidad de red | unità di rete | unidade de rede | netwerkstation | dysk sieciowy |
| Generation 1/2 | generation | génération | generación | generazione | geração | generatie | generacja |
| Arbeitsspeicher | memory | mémoire | memoria | memoria | memória | geheugen | pamięć |
| Arbeitsspeicher beim Start | startup memory | mémoire de démarrage | memoria de inicio | memoria di avvio | memória de arranque | opstartgeheugen | pamięć początkowa |
| dynamischer Arbeitsspeicher | dynamic memory | mémoire dynamique | memoria dinámica | memoria dinamica | memória dinâmica | dynamisch geheugen | pamięć dynamiczna |
| Prozessor | processor | processeur | procesador | processore | processador | processor | procesor |
| Sicherer Start | Secure Boot | démarrage sécurisé | arranque seguro | avvio protetto | arranque seguro | beveiligd opstarten | bezpieczny rozruch |
| virtueller Switch | virtual switch | commutateur virtuel | conmutador virtual | commutatore virtuale | comutador virtual | virtuele switch | przełącznik wirtualny |
| Netzwerkkarte | network adapter | carte réseau | adaptador de red | scheda di rete | placa de rede | netwerkadapter | karta sieciowa |
| Integrationsdienste | integration services | services d’intégration | servicios de integración | servizi di integrazione | serviços de integração | integratieservices | usługi integracji |
| Hyper-V-Administratoren (Gruppe) | Hyper-V Administrators | Administrateurs Hyper-V | Administradores de Hyper-V | Amministratori Hyper-V | Administradores do Hyper-V | Hyper-V-administrators | Administratorzy funkcji Hyper-V |
| Starten | start | démarrer | iniciar | avvia | iniciar | starten | uruchom |
| Herunterfahren | shut down | arrêter | apagar | arresta | encerrar | afsluiten | zamknij |
| Ausschalten | turn off | éteindre | desactivar | disattiva | desligar | uitschakelen | wyłącz |
| Anhalten | pause | suspendre | pausar | sospendi | colocar em pausa | onderbreken | wstrzymaj |
| Fortsetzen | resume | reprendre | reanudar | riprendi | retomar | hervatten | wznów |
| Verbinden (Konsole) | connect | se connecter | conectar | connetti | ligar | verbinden | połącz |
| Aktualisieren | refresh | actualiser | actualizar | aggiorna | atualizar | vernieuwen | odśwież |
| Laufzeit | uptime | durée de fonctionnement | tiempo de actividad | tempo di attività | tempo de atividade | actieve tijd | czas działania |
| Übersicht | overview | vue d’ensemble | información general | panoramica | descrição geral | overzicht | przegląd |
| Übernahme (aus VirtualBox/VMware) | migrate / migration | migrer / migration | migrar / migración | migra / migrazione | migrar / migração | overnemen / overname | przenieś / przeniesienie |
| Import (Hyper-V-Export) | import | importer | importar | importa | importar | importeren | importuj |
| Umwandlung | conversion | conversion | conversión | conversione | conversão | conversie | konwersja |
| Prüfung | check | vérification | comprobación | controllo | verificação | controle | sprawdzenie |
| Schreibzugriff / nur lesbar | write access / read-only | accès en écriture / lecture seule | acceso de escritura / solo lectura | accesso in scrittura / sola lettura | acesso de escrita / só de leitura | schrijftoegang / alleen-lezen | dostęp do zapisu / tylko do odczytu |
| Zwischenablage | clipboard | presse-papiers | portapapeles | Appunti | área de transferência | klembord | schowek |
| Isolarium unterstützen | Support Isolarium | Soutenir Isolarium | Apoyar Isolarium | Sostieni Isolarium | Apoiar o Isolarium | Isolarium steunen | Wesprzyj Isolarium |
| Überweisung | bank transfer | virement bancaire | transferencia bancaria | bonifico bancario | transferência bancária | bankoverschrijving | przelew bankowy |
| Übersetzungsfehler melden | Report a translation error | Signaler une erreur de traduction | Informar de un error de traducción | Segnala un errore di traduzione | Comunicar um erro de tradução | Vertaalfout melden | Zgłoś błąd tłumaczenia |

Die Glossare der einzelnen Sprachen wiederholen diese Spalte mit Hinweisen (Genus, Mehrzahl, Kurzformen für Knöpfe).
