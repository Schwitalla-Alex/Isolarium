# Domande frequenti {#frequently-asked-questions}

**Isolarium costa qualcosa?**
No. Isolarium è software libero con licenza Apache 2.0 e resta gratuito – senza pubblicità e senza abbonamento.

**Isolarium funziona con Windows 11 Home?**
No. Windows 11 Home non include né Hyper-V né Sandbox di Windows. Isolarium si può installare, ma lì non può gestire nulla.

**Mi servono diritti di amministratore?**
Per l’installazione “Solo per me” no; l’installazione “Per tutti gli utenti” li chiede una volta. Per lavorare con le VM ti servono i diritti di amministratore oppure l’appartenenza al gruppo “Amministratori Hyper-V” (consigliata). La sandbox funziona senza nessuno dei due.

**Isolarium modifica le mie VM esistenti?**
Solo se glielo chiedi espressamente, ad esempio con **Avvia**, **Applica checkpoint** o **Elimina**. Prima di ogni passaggio che elimina o sovrascrive qualcosa, Isolarium chiede conferma.

**Posso continuare a usare Gestione di Hyper-V?**
Sì. Isolarium lavora con le stesse VM di Gestione di Hyper-V. Le modifiche fatte in uno dei due programmi sono visibili nell’altro dopo il successivo aggiornamento.

**Qual è la differenza tra una VM e la sandbox?**
Una VM è un computer permanente: quello che ci installi resta. Può avere un sistema operativo qualsiasi. La sandbox è sempre un Windows nuovo che scompare senza lasciare traccia quando la arresti – ideale per operazioni rischiose da fare una volta sola.

**I miei file della sandbox vengono conservati?**
Solo se li salvi in una cartella condivisa **con accesso in scrittura**. Tutto il resto scompare quando arresti la sandbox.

**Posso avviare due sandbox contemporaneamente?**
No, Windows consente una sola sandbox alla volta.

**Dove salva Isolarium le mie impostazioni?**
Nella cartella `%LOCALAPPDATA%\Isolarium`. Vedi il capitolo [Disinstallazione e cartella dei dati](#uninstalling-and-the-data-folder).

**Posso portare Isolarium con me su una chiavetta USB?**
La versione portatile (ZIP) funziona senza installazione. Le impostazioni però si trovano sempre nel profilo utente del rispettivo computer.

**Isolarium invia dati su Internet?**
No. Isolarium non contiene telemetria. Accede a Internet solo se sei tu ad avviare qualcosa – ad esempio **Segnala un errore di traduzione** (apre il browser) o l’installazione di Disk2vhd o qemu-img con winget.

**Isolarium è disponibile anche in italiano?**
Sì – Isolarium è disponibile in 25 lingue, tra cui l’italiano (tradotto automaticamente) e l’inglese (verificato a mano). Puoi cambiare lingua in basso a destra nella barra di stato (vedi il capitolo [Lingue](#languages)).
