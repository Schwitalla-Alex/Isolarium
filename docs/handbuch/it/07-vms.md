# Macchine virtuali {#virtual-machines}

Una macchina virtuale (VM) è un computer completo che gira come programma sul tuo computer. Ha memoria propria, processori propri e un proprio disco rigido – un *file VHDX* sul tuo disco rigido reale. Quello che succede nella VM resta nella VM.

## Creare una nuova VM {#creating-a-new-vm}

Scegli **Nuovo** › **Macchina virtuale** › **Crea nuova …**. Si apre la finestra di dialogo **Nuova macchina virtuale**.

![La finestra di dialogo “Nuova macchina virtuale” dopo un clic su “Impostazioni per Windows 11”.](../images/en/04-neue-vm.png){width=13cm}

1. **Nome** (Name) – un nome per la VM, ad esempio “Windows 11 Test”. Compare nella Panoramica e in Gestione di Hyper-V.
2. **Impostazioni per Windows 11** (Windows 11 defaults) – imposta con un clic tutti i valori di cui Windows 11 ha bisogno come guest: generazione 2, 4 GB di memoria, 2 processori, disco rigido da 64 GB, avvio protetto e TPM virtuale. La rete resta volutamente disattivata, in modo che la VM non finisca in rete involontariamente.
3. **Crea VM** (Create VM) – crea la VM. Il pulsante è attivo solo quando tutti i dati sono corretti.

Le altre sezioni della finestra di dialogo:

| Sezione | Significato |
|---|---|
| **Percorso** | Dove Hyper-V salva i file della VM. **Predefinito** usa la cartella delle impostazioni di Hyper-V. Isolarium controlla subito se il tuo account può scrivere lì. |
| **Generazione** | **Generazione 2 (UEFI, consigliata)** per tutti i sistemi attuali; **Generazione 1** solo per sistemi operativi molto vecchi. La generazione non si può cambiare in seguito. |
| **Memoria e processore** | Memoria di avvio in MB e numero di processori. Con **Usa memoria dinamica** la VM restituisce al computer la memoria non utilizzata. |
| **Disco rigido** | creare un nuovo VHDX (cresce solo con il contenuto), usarne uno esistente o per ora nessuno |
| **Checkpoint** | **Checkpoint automatici** crea un punto di ripristino a ogni avvio (impostazione predefinita: disattivato). |
| **Rete e installazione** | il *commutatore virtuale* per la rete e il **Supporto di installazione**, di solito un file ISO di Windows o Linux |
| **Sicurezza** | **Avvio protetto** (Secure Boot) con il modello “Microsoft Windows” oppure – per molti sistemi Linux – “Microsoft UEFI Certificate Authority”, più il **TPM virtuale** (necessario per Windows 11) |

Isolarium segnala subito i dati non validi e spiega che cosa cambiare.

> **Suggerimento:** Per avere la rete nella VM, in **Rete** scegli il “Default Switch”. Così la VM accede a Internet attraverso il tuo computer, senza essere visibile nella rete aziendale.

## Avviare, connettere e arrestare una VM {#starting-connecting-to-and-stopping-a-vm}

Seleziona la VM nell’elenco. La barra delle azioni offre allora:

| Pulsante | Effetto |
|---|---|
| **Avvia** | accende la VM |
| **Arresta** | arresta correttamente il sistema operativo nella VM (come “Start” › “Arresta il sistema”) |
| **Disattiva** | spegne subito la VM – come staccare la spina. I dati non salvati nella VM vanno persi; per questo Isolarium chiede conferma. |
| **Sospendi** / **Riprendi** | blocca la VM o la fa proseguire |
| **Connetti** | apre la finestra della VM (schermo, tastiera, mouse) |
| **Elimina** | rimuove la VM (vedi sotto) |

Anche un doppio clic su una VM apre la sua finestra.

## Checkpoint {#checkpoints}

Un *checkpoint* fissa lo stato di una VM – come un punto di ripristino. Ne crei uno prima di un aggiornamento o di un esperimento; se qualcosa va storto, torni a quel punto.

I checkpoint della VM selezionata compaiono a destra in **Checkpoint** sotto forma di albero (vedi l’immagine della Panoramica). L’indicazione “Lo stato attuale della VM si basa su questo” mostra da quale checkpoint la VM sta proseguendo.

- **Crea** – crea un nuovo checkpoint; Isolarium chiede un nome.
- **Applica** – riporta la VM al checkpoint selezionato. Tutte le modifiche dall’ultimo checkpoint vanno perse. Se vuoi conservare lo stato attuale, crea prima un nuovo checkpoint.
- **Elimina** – rimuove il checkpoint selezionato. Lo stato attuale della VM viene mantenuto, ma non puoi più tornare a quel checkpoint.

> **Nota:** I checkpoint non sostituiscono un backup. Si trovano accanto al disco rigido della VM e vanno persi insieme a esso.

## Eliminare una VM {#deleting-a-vm}

Seleziona la VM e fai clic su **Elimina** nella barra delle azioni.

![Prima dell’eliminazione Isolarium chiede conferma; senza la casella selezionata i dischi rigidi vengono mantenuti.](../images/en/05-vm-loeschen.png){width=11cm}

Isolarium rimuove da Hyper-V la VM e i suoi checkpoint. I **dischi rigidi virtuali vengono mantenuti**, a meno che tu non selezioni espressamente la casella **Elimina definitivamente anche i dischi rigidi virtuali**. In tal caso la finestra di dialogo mostra esattamente quali file vengono eliminati – definitivamente, non nel Cestino. Se la VM è ancora in esecuzione, viene disattivata prima dell’eliminazione.

## Importare un’esportazione Hyper-V {#importing-a-hyper-v-export}

Una VM salvata con **Esporta** in Gestione di Hyper-V (ad esempio su un altro computer) si recupera con **Nuovo** › **Macchina virtuale** › **Importa esportazione Hyper-V …**. Scegli prima la cartella dell’esportazione.

![Importazione di un’esportazione Hyper-V con copia, nuovo nome e scelta della rete.](../images/en/11-hyperv-import.png){width=13cm}

- **Copia con nuovo ID (consigliato)** – i file vengono copiati nelle cartelle predefinite di Hyper-V. L’esportazione resta invariata e si può importare di nuovo.
- **Registra sul posto** – non viene copiato nulla; la VM viene eseguita direttamente dalla cartella dell’esportazione. È veloce e fa risparmiare spazio, ma in seguito la cartella non deve essere spostata né eliminata.

Se il nome esiste già, Isolarium ne propone uno libero. Se manca un commutatore virtuale a cui la VM era connessa nell’esportazione, in **Schede di rete** scegli uno di quelli esistenti oppure “Nessuna rete”. Prima dell’importazione Hyper-V controlla se la VM può funzionare su questo computer (**Controllo (Compare-VM)**). Con **Importa** si parte; a seconda delle dimensioni ci vogliono alcuni minuti.
