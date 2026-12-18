# Sandbox di Windows {#windows-sandbox}

Sandbox di Windows è un Windows nuovo e vuoto in una finestra. Tutto quello che fai al suo interno scompare quando la arresti – programmi, file, impostazioni. Per questo è adatta per aprire un file proveniente da una fonte sconosciuta o per provare un programma senza modificare il tuo Windows.

In Isolarium, a questo scopo crei dei **profili sandbox**. Un profilo stabilisce quali cartelle del tuo computer la sandbox può vedere, se può accedere a Internet e quanta memoria riceve. I profili vengono salvati come file `.wsb` e si possono avviare anche con un doppio clic in Esplora file.

![Un profilo sandbox selezionato nella Panoramica con i suoi dettagli.](../images/en/06-sandbox-details.png)

1. **Avvia** (Start) – controlla il profilo e avvia la sandbox.
2. **Modifica** (Edit) – apre il profilo per modificarlo (come un doppio clic sul profilo).

I dettagli a destra mostrano le cartelle condivise, l’accesso a Internet, la memoria, i dispositivi attivati, un eventuale comando di accesso e il percorso del file del profilo.

## Creare e modificare un profilo {#creating-and-editing-a-profile}

Scegli **Nuovo** › **Sandbox** › **Nuovo profilo …** oppure seleziona un profilo esistente e fai clic su **Modifica**.

![Un profilo sandbox con due cartelle condivise.](../images/en/07-sandbox-profil.png){width=13cm}

**Nome profilo** – con questo nome il profilo compare nella Panoramica.

**Cartelle condivise** – cartelle del tuo computer che nella sandbox compaiono sul desktop:

1. **Aggiungi cartella …** (Add folder …) condivide una cartella.
2. **Aggiungi unità …** (Add drive …) condivide un’intera unità, anche un’unità USB o un’unità di rete. Le unità di rete vengono collegate tramite il loro percorso sul server.
3. **Accesso in scrittura** (Write access) – le nuove cartelle condivise sono sempre di **sola lettura**: i programmi nella sandbox possono aprire i file, ma non modificarli né eliminarli. Seleziona la casella solo dove la sandbox deve davvero scrivere, ad esempio per una cartella di deposito. Isolarium segnala ogni cartella condivisa con accesso in scrittura.

Con il simbolo del cestino rimuovi una cartella condivisa. I file sul tuo computer restano invariati.

**Impostazioni** – **Accesso a Internet** (la sandbox può accedere a Internet e alla rete; per le cartelle condivise non è necessario) e **Memoria (MB)**.

**Avanzate** – mostra altre impostazioni:

![Le impostazioni avanzate di un profilo sandbox.](../images/en/08-sandbox-erweitert.png){width=13cm}

| Impostazione | Significato | Predefinito |
|---|---|---|
| **Appunti** | copia e incolla tra il tuo computer e la sandbox | attivato |
| **Stampante** | le stampanti del tuo computer nella sandbox | disattivato |
| **Microfono**, **Fotocamera** | i programmi nella sandbox possono usarli | disattivato |
| **Scheda grafica (vGPU)** | più veloce, ma meno isolata | disattivato |
| **Comando dopo l’accesso** | un programma che viene eseguito automaticamente dopo l’avvio. Il file deve trovarsi in una cartella condivisa ed essere indicato con il suo percorso *nella sandbox*. Se lasci vuoto, si apre la prima cartella condivisa in Esplora file. | vuoto |

In basso nella finestra di dialogo si trova il **Risultato del controllo** (numero 2 nell’immagine: **Controlla di nuovo** (Check again)). Con **Salva** salvi il profilo, con **Salva e avvia** avvii subito la sandbox.

## Il controllo prima dell’avvio {#the-check-before-starting}

Isolarium controlla un profilo a ogni modifica, quando un’unità viene collegata o rimossa e ogni dieci secondi – senza che la finestra si blocchi.

- **Errore** – gli errori impediscono l’avvio, ad esempio una cartella condivisa che non esiste più, un’unità di rete disconnessa, un server non raggiungibile, più memoria di quella installata o un’impostazione bloccata da Criteri di gruppo. Ogni messaggio spiega come correggere l’errore.
- **Avviso** – gli avvisi consentono l’avvio dopo una richiesta di conferma, ad esempio con accesso in scrittura a una cartella condivisa, a un’unità di rete o a un’unità USB.

## Mentre la sandbox è in esecuzione {#while-the-sandbox-is-running}

Può essere in esecuzione **una sola** sandbox alla volta. La barra di stato di Isolarium mostra la sandbox in esecuzione e offre **Arresta** e **Apri finestra**.

> **Nota:** Chiudere la finestra della sandbox non la arresta – continua a funzionare in background e occupa memoria. Per arrestarla scegli **Arresta** nella barra di stato oppure **Disattiva** nella barra delle azioni. Tutti i programmi e le modifiche nella sandbox vanno persi; le cartelle condivise sul tuo computer vengono mantenute.

## Aggiungere un profilo esistente {#adding-an-existing-profile}

Se hai già un file `.wsb` (ad esempio da un collega), lo aggiungi con **Nuovo** › **Sandbox** › **Aggiungi profilo esistente (.wsb) …**.

![Un file .wsb esistente viene controllato prima di essere aggiunto.](../images/en/09-sandbox-hinzufuegen.png){width=12cm}

Isolarium controlla prima il file: formato, voci sconosciute, cartelle condivise e comando di accesso. Fai particolare attenzione alle cartelle condivise con accesso in scrittura e a un comando di accesso – entrambi dovrebbero provenire da una fonte attendibile. Con **Aggiungi** il file viene copiato senza modifiche nella cartella dei profili di Isolarium; l’originale resta com’è.

> **Suggerimento:** Senza la nuova versione di Sandbox di Windows (comando `wsb.exe`), Isolarium avvia i profili tramite un file `.wsb`. In tal caso la sandbox si può arrestare solo dalla sua finestra. Un Windows 11 aggiornato include la nuova versione.
