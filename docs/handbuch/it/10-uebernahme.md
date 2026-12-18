# Migrare VM da VirtualBox o VMware {#migrating-vms-from-virtualbox-or-vmware}

Le macchine virtuali di **VirtualBox** o **VMware** si possono continuare a usare in Hyper-V. A questo scopo Isolarium legge le impostazioni della VM, converte i suoi dischi rigidi in file VHDX e crea una VM Hyper-V corrispondente. **I file di origine vengono solo letti, mai modificati.**

Sono supportati i file `.vbox` (VirtualBox), `.vmx` (VMware), `.ovf` e `.ova` (formato di esportazione di entrambi i programmi) e singoli dischi rigidi nei formati `.vdi`, `.vmdk` e `.vhd`.

Scegli **Nuovo** › **Macchina virtuale** › **Migra da VirtualBox/VMware …** e poi il file della VM.

![Migrazione di una VM VMware: valori letti, nuova VM e controlli.](../images/en/12-uebernahme.png){width=13cm}

**Origine** – Isolarium mostra che cosa ha letto dal file: memoria, processori, firmware (BIOS o UEFI), sistema operativo guest e dischi rigidi.

**Nuova VM** – il nome della nuova VM (determina anche i nomi dei file VHDX), la **Cartella di destinazione per i file VHDX** e la **Generazione**. Isolarium propone la generazione adatta al firmware dell’origine.

**Controlli prima dell’avvio** – Isolarium controlla, tra l’altro, se la VM di origine è ancora in esecuzione, se ha snapshot (viene migrato solo lo stato attuale), se c’è abbastanza spazio libero e se è opportuno rimuovere le estensioni guest del vecchio programma.

Con **Converti e crea VM …** Isolarium converte i dischi rigidi in file VHDX a espansione dinamica. Poi si apre la finestra di dialogo “Nuova macchina virtuale” con i valori migrati. La rete è volutamente disattivata; se necessario, scegli un commutatore virtuale.

> **Nota:** Per i dischi rigidi `.vdi` e `.vmdk` Isolarium ha bisogno dello strumento **qemu-img** del programma libero QEMU. Non fa parte di Isolarium; se manca, Isolarium ne propone l’installazione con winget.

> **Suggerimento:** Nella vecchia VM disinstalla prima le “VirtualBox Guest Additions” o i “VMware Tools”. In Hyper-V sono superflui e possono creare problemi al primo avvio.
