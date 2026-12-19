# Primo avvio e diritti {#first-start-and-permissions}

Avvia Isolarium dal menu Start o dal collegamento sul desktop.

In Windows, Hyper-V può essere controllato solo da due gruppi di utenti:

- dagli **amministratori** – in questo caso Isolarium deve essere eseguito “come amministratore” e Controllo dell’account utente chiede conferma a ogni avvio, oppure
- dai membri del gruppo **“Amministratori Hyper-V”** – in questo caso Isolarium si avvia normalmente, senza richieste di conferma.

Il gruppo è la strada consigliata. Il modo più semplice è aggiungere il tuo account durante l’installazione (casella nel controllo del sistema, vedi il capitolo [Installazione](#installation)) e poi disconnetterti una volta da Windows e accedere di nuovo.

## Avviso “Nessuna autorizzazione per Hyper-V” {#the-no-permission-for-hyper-v-message}

Se all’avvio mancano i diritti, Isolarium mostra questo avviso:

![Senza diritti per Hyper-V, all’avvio Isolarium spiega che cosa fare.](../images/en/17-rechte-fenster.png){width=12cm}

Hai tre possibilità:

- **Riavvia come amministratore** – Isolarium si riavvia con diritti di amministratore; Windows chiede il tuo consenso.
- **Continua comunque** – Isolarium si apre senza accesso a Hyper-V. Puoi comunque usare i profili sandbox e le immagini di sistema; le VM non vengono visualizzate.
- **Esci** – Isolarium viene chiuso.

> **Consiglio:** Se Isolarium è installato solo per il tuo account utente (programma di installazione “Solo per me” o ZIP in una cartella propria), l’avviso consiglia il gruppo invece dei diritti di amministratore. Il motivo: anche altri programmi senza diritti di amministratore potrebbero modificare la cartella del programma – se Isolarium venisse avviato con diritti di amministratore, una tale modifica verrebbe eseguita con diritti completi. In questo caso esegui di nuovo il programma di installazione e seleziona lì la casella per il gruppo. Oppure installa Isolarium con il programma di installazione **Per tutti gli utenti**: in questo modo solo gli amministratori possono modificare i file del programma (vedi il capitolo [Installazione](#installation)).

> **Suggerimento:** Se il tuo account è stato appena aggiunto al gruppo e l’avviso compare comunque, disconnettiti una volta da Windows e accedi di nuovo. Solo allora l’appartenenza diventa effettiva.

Sui computer aziendali di solito è il reparto IT a decidere chi diventa membro del gruppo.
