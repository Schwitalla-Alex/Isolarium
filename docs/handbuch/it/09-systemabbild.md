# Immagine di sistema {#system-image}

Un’immagine di sistema è una copia del tuo Windows in esecuzione sotto forma di disco rigido virtuale (VHDX). In seguito puoi creare una VM a partire da essa – ad esempio per continuare a usare un vecchio computer con tutti i suoi programmi dopo che è stato dismesso.

Per questo Isolarium usa il programma gratuito **Disk2vhd** di Microsoft (Sysinternals). Non fa parte di Isolarium; se manca, Isolarium ne propone l’installazione.

> **Importante – leggi prima della prima immagine:**
>
> - L’immagine contiene **tutti i dati** di questo computer – documenti, password salvate, certificati – e per giunta **non crittografati**. Proteggi di conseguenza il file VHDX e non darlo ad altri.
> - Su un computer di lavoro una copia di questo tipo va eventualmente concordata all’interno dell’azienda (ad esempio con il reparto IT).
> - Una VM creata dall’immagine ha lo stesso nome del computer e la stessa appartenenza al dominio del tuo computer. Per questo **non deve trovarsi nella stessa rete** – Isolarium la crea senza rete.
> - Prima del primo avvio della VM non aprire il VHDX con un doppio clic sul tuo computer. Questo lo collega come unità e può modificare la configurazione di avvio.

## Creare un’immagine {#creating-an-image}

Scegli **Nuovo** › **Immagine di sistema** › **Crea nuova …**.

![La finestra di dialogo “Crea immagine di sistema” con i controlli prima dell’avvio.](../images/en/10-systemabbild.png){width=13cm}

1. **Cartella di destinazione** (Target folder) – con **Sfoglia …** (Browse …) scegli una cartella con spazio libero sufficiente, preferibilmente su un’altra unità o su un disco rigido esterno. **Nome file** è precompilato con il nome del computer e la data.
2. **Controlli prima dell’avvio** (Checks before starting) – Isolarium controlla se Disk2vhd è presente e firmato in modo autentico, quali volumi devono far parte dell’immagine, se BitLocker è attivo, se la cartella di destinazione è adatta (file system, spazio libero) e quali diritti sono necessari. Con **Controlla di nuovo** (Check again) ripeti il controllo, ad esempio dopo aver installato Disk2vhd.

Se manca Disk2vhd, hai tre possibilità: **Installa Disk2vhd (winget)** installa la “Sysinternals Suite” di Microsoft; **Apri pagina di download** porta alla pagina di Microsoft; con **Scegli percorso di Disk2vhd …** indichi un file già presente.

In **Selezione in Disk2vhd** Isolarium mostra quali volumi devi selezionare in Disk2vhd e quali no. Fai quindi clic su **Avvia** e conferma l’avviso di sicurezza. Dopo la richiesta di Controllo dell’account utente si apre Disk2vhd:

1. Seleziona **Use Vhdx** e **Use Volume Shadow Copy**.
2. In **VHD File name** inserisci il percorso mostrato da Isolarium (pulsante **Copia percorso**).
3. Seleziona solo i volumi indicati da Isolarium e fai clic su **Create**.

Nel frattempo Isolarium mostra un avanzamento stimato; lo stato esatto è visibile in Disk2vhd, nella sua finestra. A seconda della quantità di dati, l’operazione dura da alcuni minuti fino a qualche ora. L’immagine è completa quando Disk2vhd segnala per ultimo “Completed”.

## Creare una VM dall’immagine {#creating-a-vm-from-the-image}

Le immagini completate compaiono nella Panoramica con il tipo **Immagine**. Selezionane una e fai clic su **Crea VM da immagine** (oppure, nella finestra di dialogo, su **Crea VM da questa immagine**). Si apre la finestra di dialogo “Nuova macchina virtuale” con le impostazioni adatte: generazione 2, il VHDX come disco rigido, avvio protetto, TPM e **nessuna rete**.

Un’immagine creata altrove la aggiungi all’elenco con **Nuovo** › **Immagine di sistema** › **Aggiungi immagine esistente …**.

> **Nota:** Se la VM creata da un’immagine non si avvia, il tuo computer è forse ancora installato nella vecchia modalità BIOS. In questo caso crea la VM con **Generazione 1**.
