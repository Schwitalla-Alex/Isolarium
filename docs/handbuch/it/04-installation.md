# Installazione {#installation}

Isolarium è disponibile in due forme. Le trovi entrambe nella pagina delle release del progetto:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| File | A che cosa serve |
|---|---|
| `Isolarium-<Version>-Setup.exe` (anche come `Isolarium-Setup.exe`) | **Programma di installazione (consigliato).** Un solo file, installa Isolarium per il tuo account utente. |
| `Isolarium-<Version>-win-x64.zip` | **Senza installazione (portatile).** Estrai e avvia. |

Al posto di `<Version>` il nome del file contiene il numero di versione, ad esempio `0.2.3`.

## Verificare il download (consigliato) {#verifying-the-download-recommended}

Accanto a ogni file, nella pagina delle release si trova un *checksum* (SHA-256). Con questo puoi accertarti che il file ti sia arrivato completo e senza modifiche:

1. Apri in Esplora file la cartella con il file scaricato.
2. Fai clic con il pulsante destro del mouse su un punto vuoto della cartella e scegli **Apri nel terminale**.
3. Digita il comando seguente (con il nome del tuo file) e premi Invio:

   ```
   Get-FileHash .\Isolarium-0.2.3-Setup.exe -Algorithm SHA256
   ```

4. Confronta la lunga sequenza di caratteri visualizzata (l’*hash*) con il valore riportato nella pagina delle release o nel file `….sha256`. Se coincidono, è tutto in ordine.

## Programma di installazione (setup) {#installer-setup}

Il programma di installazione **non richiede diritti di amministratore**: Isolarium viene installato solo per il tuo account utente. Non modifica macchine virtuali, dischi rigidi, checkpoint o commutatori virtuali.

![Il programma di installazione inizia con il benvenuto e la scelta della lingua.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Ti diamo il benvenuto:** Avvia `Isolarium-<Version>-Setup.exe`. Il programma di installazione usa la lingua del tuo Windows. In **Lingua** puoi sceglierne un’altra; in caso di nuova installazione vale anche per Isolarium. Fai clic su **Avanti**.
2. **Controllo del sistema:** Il programma di installazione mostra che cosa è disponibile sul tuo computer: edizione di Windows, Hyper-V, Sandbox di Windows e l’appartenenza al gruppo “Amministratori Hyper-V”. Il controllo non modifica nulla e l’installazione è possibile in ogni caso.

   ![Il controllo del sistema mostra se Hyper-V e Sandbox di Windows sono disponibili.](../images/en/16-setup-systempruefung.png){width=13cm}

   Se il tuo account non è ancora membro del gruppo, il programma di installazione propone la casella **Aggiungi il mio account al gruppo “Amministratori Hyper-V”**. Se la selezioni, dopo l’installazione Controllo dell’account utente chiede conferma una volta. L’appartenenza diventa effettiva solo dopo che ti disconnetti da Windows ed esegui di nuovo l’accesso.
3. **Cartella di installazione:** La cartella predefinita è `%LOCALAPPDATA%\Programs\Isolarium` (una cartella nel tuo profilo utente). È meglio mantenerla.
4. **Opzioni:** Scegli se creare collegamenti nel menu Start e sul desktop. Il riepilogo mostra di nuovo tutte le scelte. Fai clic su **Installa**.
5. **Completato:** Dopo pochi secondi Isolarium è installato e compare in **Impostazioni** › **App** › **App installate**. Con **Fine** chiudi il programma di installazione.

## Aggiornamento a una nuova versione {#updating-to-a-new-version}

Scarica il programma di installazione della nuova versione e avvialo. Riconosce l’installazione esistente e sostituisce i file del programma. **Le tue impostazioni e i tuoi profili sandbox vengono mantenuti.** Chiudi prima Isolarium – il programma di installazione ti avvisa se è ancora in esecuzione.

## Versione portatile (ZIP) {#portable-version-zip}

1. Scarica `Isolarium-<Version>-win-x64.zip` e verifica il checksum come descritto sopra.
2. Fai clic con il pulsante destro del mouse sul file ZIP e scegli **Estrai tutto …**. Scegli una cartella, ad esempio `C:\Tools\Isolarium`.
3. Nella cartella estratta avvia `Isolarium.exe`. Non avviare il programma direttamente dall’interno del file ZIP.

Il programma di installazione e il file ZIP usano la stessa cartella dei dati. Puoi quindi passare in qualsiasi momento da una versione all’altra senza perdere le impostazioni.

## Avviso “Windows ha protetto il PC” {#warning-windows-protected-your-pc}

Isolarium e il programma di installazione non sono firmati digitalmente. Al primo avvio, quindi, Windows potrebbe mostrare il messaggio blu **Windows ha protetto il PC** (SmartScreen). Fai clic su **Ulteriori informazioni** e poi su **Esegui comunque** – ma solo se il checksum del file corrisponde a quello riportato nella pagina delle release.
