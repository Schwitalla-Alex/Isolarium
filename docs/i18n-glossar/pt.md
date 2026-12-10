## Portugiesisch (pt, Portugal)

Gilt für **europäisches Portugiesisch (pt-PT)**, ausdrücklich nicht für brasilianisches Portugiesisch. Rechtschreibung
nach dem *Acordo Ortográfico de 1990* in der in Portugal üblichen Form („ação“, „ativar“, „atual“, „selecionar“,
„carateres“, „detetado“, „respetivo“). Die Texte entstehen maschinell aus den englischen `*.en.resx` und sind nicht von
Muttersprachlern durchgesehen; die Begriffe richten sich nach der Oberfläche von Windows und Hyper-V in pt-PT.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | **Keine Pronomen „você“ oder „tu“** (Microsoft-Styleguide pt-PT). Anweisungen im formellen Imperativ der 3. Person („Selecione …“, „Introduza um nome“, „Escolha outra pasta“), Besitz mit „o seu / a sua“ („a sua conta de utilizador“), sonst unpersönlich („Não foi possível …“, „É necessário …“). Kein „por favor“ – das englische „Please“ entfällt. |
| Knöpfe und Menüs | **Infinitiv** („Guardar“, „Cancelar“, „Criar VM“, „Verificar novamente“). Anweisungen in Meldungen dagegen im Imperativ („Escolha «Verificar novamente».“). |
| Groß-/Kleinschreibung | *Sentence case*: nur das erste Wort groß („Criar ponto de verificação“, „Pastas partilhadas“). Groß nur Eigennamen, Produktnamen und „Internet“. |
| Artikel bei Namen | Produktnamen im Satz mit Artikel: „o Hyper-V“, „o Disk2vhd“, „o qemu-img“, „o winget“, „o Sandbox do Windows“, „o Isolarium“ („Apoiar o Isolarium“, „Acerca do Isolarium“). |
| Anführungszeichen | « … » (Guillemets) **ohne** Leerzeichen innen: «Verificar novamente». Innerhalb davon “ … ”. Gerades `"` nur, wo das Zeichen selbst gemeint ist (Liste unzulässiger Zeichen in Namen). |
| Leerzeichen vor Satzzeichen | Keine vor `: ; ! ?`. |
| Auslassung | Wie im Grundglossar von Isolarium „ …“ (U+2026 **mit** Leerzeichen davor: „Procurar …“, „A verificar …“) – abweichend von der sonst in pt-PT üblichen Schreibweise ohne Leerzeichen, damit alle Sprachen der App einheitlich bleiben. |
| Gedankenstrich | „–“ mit Leerzeichen wie im Englischen. |
| Platzhalter | Namen exakt wie im Englischen (`{name}`, `{path}`), Reihenfolge frei. In `select`-Auswahlen nur die Texte der Zweige übersetzen, die Schlüssel (`startup`, `vmware`, `true`, `other` …) bleiben. |
| Apostroph | Wird im Portugiesischen kaum gebraucht; falls doch, nur typografisch ’ (U+2019). Ein gerades ' vor `{` `}` `#` macht den Rest zum ICU-Literal. |
| Mehrzahl (CLDR) | Kategorien **one / many / other** in jeder `plural`-Auswahl: `{count, plural, one {# disco} many {# discos} other {# discos}}`. „many“ betrifft nur große Zahlen in Kompaktschreibung und hat dieselbe Form wie „other“. Isolarium wertet „pt“ nach den Regeln von pt-PT aus: **0 fällt unter „other“** („0 discos“). Zusätzliche Fälle aus dem Englischen wie `=0 {}` bleiben erhalten. |
| Geschlecht und Kongruenz | Partizipien richten sich nach dem Bezugswort: „a VM“ ist weiblich („A VM foi eliminada“, Status „Desligada“, „Guardada“), ebenso „a imagem“, „a sandbox“, „a pasta“, „a unidade“; männlich „o ponto de verificação“, „o disco rígido“, „o perfil“, „o comutador“. Bei unbekanntem Bezugswort Formulierung ohne Partizip wählen („Não foi possível …“). |
| Abkürzungen | p. ex. (z. B.), aprox. (ca.). In Knöpfen keine Abkürzungen; einzige Ausnahme Spaltenkopf „Ger.“ (Generation). |
| Zahlen, Datum, Größen | Nur über Platzhalter (Kultur der Oberfläche). Zur Orientierung pt-PT: Dezimalkomma, Tausender mit Leerzeichen, Datum „10/12/2026“. Prozent ohne Leerzeichen („{percent}%“) wie im Englischen. |
| Tastenkürzel `_` | Genau ein `_` je Text, wo das Englische eines hat, vor einem Buchstaben der Übersetzung. Menü „+ Novo“: oberste Ebene **_M**áquina virtual / **_S**andbox / **_I**magem do sistema; VM: **_C**riar nova … / **_I**mportar exportação do Hyper-V … / Migrar do **_V**irtualBox/VMware …; Sandbox: **_N**ovo perfil … / Adicionar perfil **_e**xistente (.wsb) …; Abbild: **_C**riar nova … / Adicionar imagem **_e**xistente …. „Criar nova …“ ist ein gemeinsamer Text für VM und Abbild – beide weiblich. |
| Wortschatz pt-PT statt pt-BR | *ficheiro* (nicht arquivo), *utilizador* (nicht usuário), *ecrã* (nicht tela), *rato* (nicht mouse), *definições* (nicht configurações), *guardar* (nicht salvar), *eliminar* (nicht excluir/deletar), *transferir* / *página de transferência* (nicht baixar/download), *ligar / ligação* (nicht conectar/conexão), *partilhar / partilhada* (nicht compartilhar), *registo* (nicht registro), *ambiente de trabalho* (Desktop, nicht área de trabalho), *Reciclagem* (Papierkorb), *Explorador de Ficheiros*, *sistema operativo* (nicht operacional), *carateres*, Verlaufsform *está a ser verificada* / *A verificar …* (nicht verificando). |
| Länge | Portugiesisch ist etwa 20–30 % länger als Englisch. Knöpfe und Spaltenköpfe so kurz wie möglich (Kurzformen unten in der Spalte „Hinweis“), Meldungen dürfen länger sein. |

### Tasten

| Deutsch | Englisch | Portugiesisch (pt-PT) | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Eingabetaste | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| F5 | F5 | F5 | „Recarregar a lista (F5)“ |
| Doppelklick | double-click | duplo clique | „com um duplo clique“ |
| Maus | mouse | rato | |

### Nicht übersetzt

- Produkt- und Dienstnamen: Isolarium, Hyper-V, Windows, VirtualBox, VMware, QEMU, `qemu-img`, Disk2vhd, Sysinternals
  Suite, PowerShell, `winget`, `vmconnect`, `Compare-VM`, `Export-VM`, `Convert-VHD`, BitLocker, GitHub, PayPal, Ko-fi,
  Google Pay, Apple Pay, Google Drive, Apache License 2.0, VMware Tools, VirtualBox Guest Additions.
- „Default Switch“ und die Namen der Secure-Boot-Vorlagen („Microsoft Windows“, „Microsoft UEFI Certificate Authority“,
  „Microsoft UEFI CA“).
- Formate und Kürzel: VHDX, VHD, VDI, VMDK, ISO, OVA, OVF, `.wsb`, `.vmcx`, UEFI, BIOS, TPM, EFI, WinRE, UAC, NTFS, exFAT,
  FAT32, MBR, GPT, UNC, vGPU, CPU, USB, CD/DVD, VPN, IBAN, BIC, SEPA, MB, GB, ID, VM (Mehrzahl „VMs“).
- Disk2vhd-Beschriftungen („Use Vhdx“, „Use Volume Shadow Copy“, „VHD File name“, „Create“, „Completed“) – das Programm
  ist nur englisch.
- Elementnamen der `.wsb`-Datei („Configuration“, „HostFolder“, „MemoryInMB“, „LogonCommand“), Ordnernamen von Hyper-V
  („Virtual Machines“, „Snapshots“), Pfade, Befehle, Dateinamen, Kennungen in Platzhaltern.

### Begriffe

| Deutsch | Englisch | Portugiesisch | Hinweis |
|---|---|---|---|
| virtuelle Maschine (VM) | virtual machine (VM) | máquina virtual (VM) | f.; „a VM“, Mehrzahl „VMs“; „Nova VM“, „Criar VM“ |
| Checkpoint | checkpoint | ponto de verificação | m.; Mehrzahl „pontos de verificação“; Knopf nur „Criar“/„Aplicar“, wenn der Bereich schon so heißt |
| Checkpoint anwenden | apply checkpoint | aplicar o ponto de verificação | Knopf „Aplicar“; Beschreibung „Repor a VM no ponto de verificação …“ |
| Sandbox (Eintrag) | sandbox | sandbox | f. („a sandbox“), Mehrzahl „sandboxes“ |
| Windows Sandbox (Feature) | Windows Sandbox | Sandbox do Windows | m. („o Sandbox do Windows“, wie in Windows pt-PT) |
| Sandbox-Profil | sandbox profile | perfil de sandbox | m. |
| Freigabe (Ordner für die Sandbox) | shared folder | pasta partilhada | f.; Mehrzahl „pastas partilhadas“ |
| Startbefehl (nach der Anmeldung) | logon command | comando de início de sessão | m.; Formularfeld „Comando após o início de sessão“ |
| Systemabbild | system image | imagem do sistema | f. |
| Abbild (VHDX eines Systems) | image | imagem | f.; Filter „Imagens“ |
| Festplatte (virtuelle) | hard disk | disco rígido | m.; „disco rígido virtual“; bei Übernahme kurz „disco“ |
| Differenzplatte | differencing disk | disco diferenciador | m.; übergeordnete Platte „disco principal“ |
| Snapshot (VirtualBox/VMware) | snapshot | instantâneo | m. |
| Volume | volume | volume | m. |
| Laufwerk | drive | unidade | f.; „letra de unidade“ (Laufwerksbuchstabe), „unidade USB/amovível“ |
| Netzlaufwerk | network drive | unidade de rede | f.; „unidade de rede mapeada“ |
| Generation 1/2 | generation | geração | f.; Spaltenkopf „Ger.“ |
| Arbeitsspeicher | memory | memória | f. |
| Arbeitsspeicher beim Start | startup memory | memória de arranque | f. |
| dynamischer Arbeitsspeicher | dynamic memory | memória dinâmica | f. |
| Prozessor | processor | processador | m.; „processadores lógicos“ |
| Sicherer Start | Secure Boot | arranque seguro | m.; im Satz klein |
| virtueller Switch | virtual switch | comutador virtual | m.; Typen „Externo/Interno/Privado“ |
| Netzwerkkarte | network adapter | placa de rede | f.; Mehrzahl „placas de rede“ |
| Integrationsdienste | integration services | serviços de integração | m. Pl. |
| Hyper-V-Administratoren (Gruppe) | Hyper-V Administrators | Administradores do Hyper-V | Gruppenname wie in Windows pt-PT, in «…» |
| Starten | start | iniciar | Knopf „Iniciar“; Verlauf „A iniciar …“; Status „Em execução“ |
| Herunterfahren | shut down | encerrar | Knopf „Encerrar“; „A encerrar …“ |
| Ausschalten | turn off | desligar | Knopf „Desligar“; Status „Desligada“ |
| Anhalten | pause | colocar em pausa | Kurzform für den Knopf der Werkzeugleiste: „Pausar“; Status „Em pausa“ |
| Fortsetzen | resume | retomar | Knopf „Retomar“ |
| Verbinden (Konsole) | connect | ligar | Knopf „Ligar“; „Abrir a consola da VM“ |
| Aktualisieren | refresh | atualizar | Knopf „Atualizar“ |
| Laufzeit | uptime | tempo de atividade | Spaltenkopf kurz „Tempo ativo“ |
| Übersicht | overview | descrição geral | f. |
| Übernahme (aus VirtualBox/VMware) | adopt | migrar / migração | „Migrar do VirtualBox/VMware …“ |
| Import (Hyper-V-Export) | import | importar | „Importar exportação do Hyper-V“; „Gestor de Hyper-V“ (Hyper-V-Manager) |
| Umwandlung | conversion | conversão | f. |
| Prüfung | check | verificação | f.; Knopf „Verificar novamente“; Liste „Verificações“ |
| Schreibzugriff / nur lesbar | write access / read-only | acesso de escrita / só de leitura | Kontrollkästchen «Acesso de escrita»; abwählen = „desmarque“ |
| Zwischenablage | clipboard | área de transferência | f. |
| Isolarium unterstützen | Support Isolarium | Apoiar o Isolarium | |
| Überweisung | bank transfer | transferência bancária | Verwendungszweck = „Descritivo“ |
| Übersetzungsfehler melden | Report a translation error | Comunicar um erro de tradução | |

Weitere feste Wendungen: „To fix:“ → „Solução:“; „Group Policy“ → „Política de Grupo“; „Turn Windows features on or
off“ → «Ativar ou desativar funcionalidades do Windows»; „UAC prompt“ → „pedido do UAC“; „Recycle Bin“ → „Reciclagem“;
„default location“ → „localização predefinida“; „Default: on/off“ → „Predefinição: ativado/desativado“.
