# Glossario {#glossary}

**Amministratori Hyper-V**
: Un gruppo di utenti di Windows. I suoi membri possono controllare Hyper-V senza essere amministratori.

**Avvio protetto (Secure Boot)**
: Protezione che all’avvio della VM consente solo programmi di avvio firmati.

**Cartella condivisa**
: Una cartella o un’unità del tuo computer che la sandbox può vedere. Per impostazione predefinita di sola lettura.

**Checkpoint**
: Uno stato fissato di una VM a cui puoi tornare in seguito – come un punto di ripristino. Non sostituisce un backup.

**Commutatore virtuale (switch)**
: Un distributore di rete virtuale in Hyper-V, attraverso il quale le VM accedono alla rete.

**Default Switch**
: Un commutatore virtuale che Windows crea automaticamente con Hyper-V. Attraverso di esso le VM accedono a Internet tramite la connessione del tuo computer.

**Disk2vhd**
: Programma gratuito di Microsoft (Sysinternals) che copia un Windows in esecuzione in un file VHDX.

**Esportazione (esportazione Hyper-V)**
: Un salvataggio di una VM, insieme ai suoi dischi rigidi e checkpoint, in una cartella, creato con “Esporta” in Gestione di Hyper-V.

**File .wsb**
: File di configurazione di Sandbox di Windows. Un doppio clic avvia la sandbox con queste impostazioni.

**File ISO**
: Immagine di un DVD di installazione, ad esempio di Windows o Linux. Serve come supporto di installazione di una VM.

**Generazione**
: Tipo di costruzione di una VM Hyper-V. Generazione 2 (UEFI) per tutti i sistemi attuali, generazione 1 (BIOS) solo per quelli molto vecchi. Non si può cambiare dopo la creazione.

**Hyper-V**
: La tecnologia per le macchine virtuali integrata in Windows 11 Pro, Enterprise ed Education.

**Immagine (immagine di sistema)**
: Una copia del Windows in esecuzione sotto forma di disco rigido virtuale (VHDX), creata con Disk2vhd. Da essa si può creare una VM.

**Migrazione (da VirtualBox o VMware)**
: Portare una VM da VirtualBox o VMware in Hyper-V: Isolarium converte i suoi dischi rigidi in VHDX con qemu-img e crea una nuova VM con i valori letti. L’origine viene solo letta.

**Profilo (profilo sandbox)**
: Le impostazioni salvate di una sandbox come file `.wsb`.

**qemu-img**
: Strumento del programma libero QEMU che converte i dischi rigidi di VirtualBox e VMware.

**Sandbox (Sandbox di Windows)**
: Un Windows nuovo e isolato che scompare senza lasciare traccia quando lo arresti.

**Sistema operativo guest**
: Il sistema operativo che gira in una VM – a differenza del tuo Windows, l’*host*.

**SmartScreen**
: Funzione di protezione di Windows che avvisa in caso di programmi sconosciuti e non firmati.

**TPM (TPM virtuale)**
: Un componente di sicurezza richiesto da Windows 11. Hyper-V lo mette a disposizione della VM in forma virtuale.

**UAC (Controllo dell’account utente)**
: La richiesta di conferma di Windows prima che un programma si avvii con diritti di amministratore.

**VHDX**
: Formato di file per i dischi rigidi virtuali in Hyper-V. Un VHDX *a espansione dinamica* occupa solo lo spazio del suo contenuto.

**VM (macchina virtuale)**
: Un computer completo che gira come programma sul tuo computer.

**winget**
: Il gestore di pacchetti di Windows, con cui Isolarium installa su richiesta Disk2vhd o qemu-img.
