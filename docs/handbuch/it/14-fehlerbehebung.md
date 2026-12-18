# Risoluzione dei problemi {#troubleshooting}

## Leggere i messaggi di errore {#reading-error-messages}

Se qualcosa va storto, Isolarium mostra un messaggio che spiega la causa con parole comprensibili e dice che cosa puoi fare. Con **Mostra dettagli** vedi anche il testo tecnico e le voci pertinenti del registro eventi di Hyper-V. **Copia** copia tutto negli Appunti – utile quando cerchi aiuto o segnali un errore.

Inoltre Isolarium scrive gli errori imprevisti in un file di registro nella cartella `%LOCALAPPDATA%\Isolarium\Logs`.

## Problemi frequenti e soluzioni {#common-problems-and-solutions}

| Problema | Causa e soluzione |
|---|---|
| All’avvio compare “Nessuna autorizzazione per Hyper-V”. | Il tuo account non è né amministratore né membro del gruppo “Amministratori Hyper-V” – oppure l’appartenenza non è ancora effettiva. Disconnettiti una volta da Windows e accedi di nuovo. Vedi il capitolo [Primo avvio e diritti](#first-start-and-permissions). |
| Nella Panoramica non compaiono VM. | Hyper-V non è attivato, oppure Isolarium è in esecuzione senza i diritti necessari (“Continua comunque”). Controlla la barra di stato in basso a sinistra e il capitolo [Requisiti di sistema](#system-requirements). |
| Una VM non si avvia: “memoria insufficiente”. | Riduci la memoria della VM, arresta altre VM o la sandbox, oppure chiudi i programmi che usano molta memoria. |
| Una VM si avvia, ma mostra solo “No operating system was loaded” oppure non si avvia il sistema. | Non è inserito alcun supporto di installazione, oppure l’avvio protetto non è adatto al sistema operativo guest. Per Linux scegli il modello “Microsoft UEFI Certificate Authority” oppure disattiva l’avvio protetto. |
| Windows 11 non si può installare nella VM (“Questo PC al momento non soddisfa i requisiti di sistema di Windows 11”). | La VM ha bisogno della generazione 2, dell’avvio protetto, di un TPM virtuale e di almeno 4 GB di memoria. Il modo più semplice è crearla con **Impostazioni per Windows 11**. |
| La VM non ha accesso a Internet. | Non le è assegnato alcun commutatore virtuale. In Gestione di Hyper-V oppure durante la creazione, in **Rete**, scegli il “Default Switch”. |
| La sandbox non si avvia, il profilo mostra un errore. | Leggi il risultato del controllo nel profilo: di solito manca una cartella condivisa, un’unità di rete è disconnessa oppure la memoria impostata è troppo alta. Correggi l’errore e fai clic su **Controlla di nuovo**. |
| “È già in esecuzione una sandbox (…): arrestala prima.” | Windows consente una sola sandbox alla volta. Arresta quella in esecuzione con **Arresta** nella barra di stato. |
| La finestra della sandbox è chiusa, ma il computer resta lento. | La sandbox continua a funzionare in background. Arrestala con **Arresta** nella barra di stato. |
| Immagine di sistema: “Disk2vhd disponibile – Errore”. | Disk2vhd non è installato. Fai clic su **Installa Disk2vhd (winget)** e poi su **Controlla di nuovo**. |
| Migrazione: `.vdi` o `.vmdk` non si riesce a convertire. | Manca lo strumento qemu-img. Isolarium ne propone l’installazione; poi **Controlla di nuovo**. |
| All’avvio Windows segnala “Windows ha protetto il PC”. | Isolarium non è firmato digitalmente. Vedi il capitolo [Installazione](#installation), sezione sull’avviso SmartScreen. |

## Segnalare un errore {#reporting-a-problem}

Se niente di tutto questo aiuta, segnala l’errore tramite le *Issues* del progetto su GitHub (vedi il capitolo [Licenza, privacy e contatti](#license-privacy-and-contact)). Sono utili:

- la versione indicata in **Guida** › **Informazioni su Isolarium**,
- che cosa hai fatto e che cosa è successo invece,
- il testo del messaggio di errore (pulsante **Copia**).

> **Nota:** I messaggi di errore e i registri possono contenere nomi di utenti, computer o cartelle. Controlla il testo prima di pubblicarlo e sostituisci i dati personali. Per le schermate puoi avviare Isolarium con `--screenshot`; in tal caso sostituisce da solo questi dati con segnaposto.
