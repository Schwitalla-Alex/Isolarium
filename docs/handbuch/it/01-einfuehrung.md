# Che cos’è Isolarium? {#what-is-isolarium}

Isolarium è un programma gratuito per Windows 11 con cui puoi usare comodamente due funzionalità integrate di Windows:

- **Hyper-V** – con questa funzionalità sul tuo computer girano *macchine virtuali* complete (in breve VM), cioè un secondo (terzo, quarto …) computer in una finestra. Una VM è adatta per provare un altro sistema operativo, per testare programmi o come ambiente di lavoro isolato che resta conservato.
- **Sandbox di Windows** – un ambiente Windows nuovo e vuoto che, una volta chiuso, scompare senza lasciare traccia. Ideale per aprire senza rischi un file o un programma sconosciuto.

Entrambe le funzionalità fanno parte di Windows, ma senza strumenti di supporto si possono usare solo tramite Gestione di Hyper-V, un po’ dispersiva, o tramite comandi in PowerShell. Isolarium riunisce tutto in **una sola finestra** e spiega a ogni passaggio che cosa succede. **Non servono conoscenze di PowerShell**.

Che cosa sa fare Isolarium:

- creare, avviare, arrestare, connettere ed eliminare macchine virtuali,
- creare, applicare ed eliminare i *checkpoint* (punti di ripristino) di una VM,
- creare profili per Sandbox di Windows – con cartelle condivise, accesso a Internet e altre impostazioni,
- migrare VM da **VirtualBox** o **VMware** e importare **esportazioni Hyper-V** esistenti,
- creare un’**immagine di sistema** del Windows in esecuzione, che in seguito continua a funzionare come VM.

> **Nota:** Isolarium non modifica le tue VM, i tuoi dischi rigidi o le tue impostazioni senza che tu lo confermi espressamente. Prima di ogni passaggio che elimina o sovrascrive qualcosa, il programma chiede conferma.

## Informazioni su questo manuale {#about-this-manual}

Il manuale descrive Isolarium nella versione indicata sul frontespizio. Le immagini mostrano l’interfaccia inglese con il tema chiaro (non ci sono ancora immagini in italiano); i numeri rossi nelle immagini aiutano ad associare gli elementi alle descrizioni nel testo. I nomi che iniziano con **TEST-** sono esempi; le tue voci avranno nomi diversi. Nelle immagini i dati personali sono sostituiti da segnaposto: “User” per il nome utente e “PC01” per il nome del computer.

Convenzioni usate in questo manuale:

- In **grassetto** sono indicati pulsanti, voci di menu e campi con il nome che hanno in Isolarium, ad esempio **Nuovo** › **Sandbox**.
- Il carattere › separa i passaggi di un menu.
- Il `carattere a spaziatura fissa` indica nomi di file e cartelle e il testo da digitare.
- I riquadri con **Nota** o **Suggerimento** contengono integrazioni importanti.

Termini come *VHDX*, *checkpoint* o *commutatore virtuale* sono spiegati nel [glossario](#glossary) alla fine.
