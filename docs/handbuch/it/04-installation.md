# Installazione {#installation}

Isolarium è disponibile in due forme. Le trovi entrambe nella pagina delle release del progetto:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| File | A che cosa serve |
|---|---|
| `Isolarium-<Version>-Setup.exe` (anche come `Isolarium-Setup.exe`) | **Programma di installazione (consigliato).** Un solo file, installa Isolarium solo per il tuo account utente o per tutti gli utenti del computer. |
| `Isolarium-<Version>-win-x64.zip` | **Senza installazione (portatile).** Estrai e avvia. |

Al posto di `<Version>` il nome del file contiene il numero di versione, ad esempio `0.3.0`.

## Verificare il download (consigliato) {#verifying-the-download-recommended}

Accanto a ogni file, nella pagina delle release si trova un *checksum* (SHA-256). Con questo puoi accertarti che il file ti sia arrivato completo e senza modifiche:

1. Apri in Esplora file la cartella con il file scaricato.
2. Fai clic con il pulsante destro del mouse su un punto vuoto della cartella e scegli **Apri nel terminale**.
3. Digita il comando seguente (con il nome del tuo file) e premi Invio:

   ```
   Get-FileHash .\Isolarium-0.3.0-Setup.exe -Algorithm SHA256
   ```

4. Confronta la lunga sequenza di caratteri visualizzata (l’*hash*) con il valore riportato nella pagina delle release o nel file `….sha256`. Se coincidono, è tutto in ordine.

## Programma di installazione (setup) {#installer-setup}

Il programma di installazione stesso viene eseguito senza diritti di amministratore. Non modifica macchine virtuali, dischi rigidi, checkpoint o commutatori virtuali.

![Il programma di installazione inizia con il benvenuto e la scelta della lingua.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Ti diamo il benvenuto:** Avvia `Isolarium-<Version>-Setup.exe`. Il programma di installazione usa la lingua del tuo Windows. In **Lingua** puoi sceglierne un’altra; in caso di nuova installazione vale anche per Isolarium. Fai clic su **Avanti**.
2. **Controllo del sistema:** Il programma di installazione mostra che cosa è disponibile sul tuo computer: edizione di Windows, Hyper-V, Sandbox di Windows e l’appartenenza al gruppo “Amministratori Hyper-V”. Il controllo non modifica nulla e l’installazione è possibile in ogni caso.

   ![Il controllo del sistema mostra se Hyper-V e Sandbox di Windows sono disponibili.](../images/en/16-setup-systempruefung.png){width=13cm}

   Se il tuo account non è ancora membro del gruppo, il programma di installazione propone la casella **Aggiungi il mio account al gruppo “Amministratori Hyper-V”**. Se la selezioni, dopo l’installazione Controllo dell’account utente chiede conferma una volta. L’appartenenza diventa effettiva solo dopo che ti disconnetti da Windows ed esegui di nuovo l’accesso.
3. **Tipo di installazione e cartella:** Scegli per chi viene installato Isolarium (vedi sotto).

   ![In questa pagina scegli “Solo per me” o “Per tutti gli utenti”.](../images/en/20-setup-installationsart.png){width=13cm}

4. **Opzioni:** Scegli se creare collegamenti nel menu Start e sul desktop. Il riepilogo mostra di nuovo tutte le scelte. Fai clic su **Installa**.
5. **Completato:** Dopo pochi secondi Isolarium è installato e compare in **Impostazioni** › **App** › **App installate**. Con **Fine** chiudi il programma di installazione.

### Solo per me o per tutti gli utenti? {#just-for-me-or-for-all-users}

| Tipo di installazione | Cartella | Che cosa significa |
|-----|------------|--------|
| **Solo per me** (preselezionato) | `%LOCALAPPDATA%\Programs\Isolarium` (nel tuo profilo utente, modificabile) | Non servono diritti di amministratore. Isolarium è disponibile solo per il tuo account utente. |
| **Per tutti gli utenti** | `C:\Program Files\Isolarium` (fissa) | Isolarium è disponibile per tutti gli account utente del computer. Solo gli amministratori possono modificare i file del programma. Durante l’installazione Windows chiede una volta i diritti di amministratore. |

**Per tutti gli utenti** è la scelta più sicura se Isolarium deve essere eseguito di tanto in tanto con diritti di amministratore: una cartella nel tuo profilo utente potrebbe essere modificata anche da altri programmi senza diritti di amministratore (vedi il capitolo [Primo avvio e diritti](#first-start-and-permissions)).

Con **Per tutti gli utenti** (e per l’aggiunta al gruppo), la richiesta di Controllo dell’account utente indica il programma **Windows PowerShell** di Microsoft. È voluto: Windows PowerShell copia prima il programma di installazione in una cartella che solo gli amministratori possono modificare e lo avvia con diritti di amministratore solo da lì. Così nessun file della tua cartella Download può essere caricato con diritti di amministratore. Prima verifica che la copia corrisponda esattamente al programma di installazione che hai avviato; se nel frattempo il file è stato modificato, si interrompe senza installare nulla. Il riepilogo prima di **Installa** segnala questa richiesta.

Se Isolarium è già installato **solo per te** e scegli **Per tutti gli utenti**, il programma di installazione propone di rimuovere l’installazione precedente. Le tue impostazioni e i tuoi profili sandbox vengono mantenuti. Se tieni entrambe, la tua installazione personale si chiama “Isolarium (solo per me)” nel menu Start.

## Aggiornamento a una nuova versione {#updating-to-a-new-version}

Scarica il programma di installazione della nuova versione e avvialo. Riconosce l’installazione esistente, compreso il tipo di installazione, e sostituisce i file del programma nella stessa cartella. **Le tue impostazioni e i tuoi profili sandbox vengono mantenuti.**

Il programma di installazione estrae prima completamente la nuova versione e solo dopo sostituisce i file. Se qualcosa va storto, la versione precedente torna disponibile senza modifiche.

Chiudi prima Isolarium. Se Isolarium è ancora in esecuzione – anche in un altro account utente connesso –, il programma di installazione non modifica nulla e ne indica il motivo.

## Versione portatile (ZIP) {#portable-version-zip}

1. Scarica `Isolarium-<Version>-win-x64.zip` e verifica il checksum come descritto sopra.
2. Fai clic con il pulsante destro del mouse sul file ZIP e scegli **Estrai tutto …**. Scegli una cartella, ad esempio `C:\Tools\Isolarium`.
3. Nella cartella estratta avvia `Isolarium.exe`. Non avviare il programma direttamente dall’interno del file ZIP.

Il programma di installazione e il file ZIP usano la stessa cartella dei dati. Puoi quindi passare in qualsiasi momento da una versione all’altra senza perdere le impostazioni.

## Avviso “Windows ha protetto il PC” {#warning-windows-protected-your-pc}

Isolarium e il programma di installazione non sono firmati digitalmente. Al primo avvio, quindi, Windows potrebbe mostrare il messaggio blu **Windows ha protetto il PC** (SmartScreen). Fai clic su **Ulteriori informazioni** e poi su **Esegui comunque** – ma solo se il checksum del file corrisponde a quello riportato nella pagina delle release.

## Installazione silenziosa (per amministratori) {#silent-installation-for-administrators}

Per la distribuzione del software e gli script, il programma di installazione installa anche senza alcuna finestra. Il risultato è indicato dal codice di uscita.

```
Isolarium-Setup.exe --silent [--all-users] [--no-start-menu-shortcut] [--no-desktop-shortcut] [--language it] [--log C:\Percorso\setup.log]
```

| Opzione | Effetto |
|---|---|
| `--silent` | Installa o aggiorna senza finestra. Senza altre opzioni: solo per l’account che esegue il comando. |
| `--all-users` | Per tutti gli utenti, in `C:\Program Files\Isolarium`. A questo scopo il comando deve già essere eseguito con diritti di amministratore (ad esempio come SYSTEM nella distribuzione del software); senza finestra non c’è alcuna richiesta di Controllo dell’account utente. |
| `--no-start-menu-shortcut` | Nessun collegamento nel menu Start. |
| `--no-desktop-shortcut` | Nessun collegamento sul desktop. |
| `--language <codice>` | Lingua del registro e dei collegamenti, ad esempio `de` o `en`. Se l’account che esegue il comando non ha ancora impostazioni, anche Isolarium si avvia lì in questa lingua. Senza l’opzione vale la lingua di Windows. |
| `--log <file>` | Scrive il risultato e il messaggio in questo file. |

Anche la disinstallazione può essere eseguita in modo silenzioso, con il programma di disinstallazione nella cartella del programma:

```
"C:\Program Files\Isolarium\Isolarium.Setup.exe" --uninstall --silent --all-users [--log C:\Percorso\disinstallazione.log]
```

Senza `--all-users` il comando rimuove l’installazione “solo per me” dell’account che lo esegue. La disinstallazione silenziosa non elimina mai i dati degli utenti.

**Codici di uscita:**

| Codice | Significato |
|---|---|
| `0` | Operazione riuscita. |
| `10` | Isolarium è ancora in esecuzione (nell’account che esegue il comando). Non è stato modificato nulla. |
| `11` | Isolarium è ancora in esecuzione in un altro account utente connesso. Non è stato modificato nulla. |
| `12` | Nessuna installazione trovata (disinstallazione). |
| `13` | Pacchetto di installazione mancante o danneggiato – ad esempio è stato avviato il programma di disinstallazione invece del programma di installazione. |
| `14` | Nessun accesso in scrittura alla cartella di installazione. |
| `15` | La cartella di installazione non è utilizzabile (ad esempio una cartella estranea non vuota). |
| `16` | Il file di installazione è stato modificato durante la richiesta di Controllo dell’account utente; per motivi di sicurezza non è stato installato nulla (solo con finestra). |
| `87` | Opzioni sconosciute o non valide. |
| `740` | “Per tutti gli utenti” senza diritti di amministratore. |
| `1223` | La richiesta di Controllo dell’account utente è stata rifiutata (solo con finestra). |
| `1603` | Altro errore; dettagli nel registro (`--log`). |
| `1618` | È già in esecuzione un altro programma di installazione di Isolarium. |

> **Sicurezza:** Avvia l’installazione silenziosa per tutti gli utenti solo da una cartella che possono modificare esclusivamente gli amministratori – non dalla cartella Download di un utente. Altrimenti una DLL estranea depositata lì potrebbe essere caricata con diritti di amministratore. Gli strumenti di distribuzione del software eseguiti come SYSTEM di solito soddisfano già questo requisito.
