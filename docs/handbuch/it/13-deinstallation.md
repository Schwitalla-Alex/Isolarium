# Disinstallazione e cartella dei dati {#uninstalling-and-the-data-folder}

## Disinstallare Isolarium {#uninstalling-isolarium}

Se hai installato Isolarium con il programma di installazione, lo rimuovi come qualsiasi altro programma:

1. Apri **Impostazioni** › **App** › **App installate**.
2. Accanto a **Isolarium** fai clic sui tre puntini e scegli **Disinstalla**.

![La disinstallazione chiede se eliminare anche i dati di Isolarium.](../images/en/18-deinstallation.png){width=13cm}

I tuoi dati nella cartella dei dati vengono mantenuti, a meno che tu non selezioni la casella **Elimina anche i dati di Isolarium** e confermi una seconda volta.

Se Isolarium è installato **per tutti gli utenti**, durante la disinstallazione Windows chiede i diritti di amministratore. Isolarium scompare quindi per tutti gli account utente. Con la casella selezionata vengono eliminati solo i tuoi dati; i dati degli altri utenti vengono mantenuti. Se Isolarium è ancora in esecuzione – anche in un altro account utente connesso –, la disinstallazione non modifica nulla e ne indica il motivo.

> **Nota:** Anche in questo caso la disinstallazione non elimina **mai** dischi rigidi virtuali e file delle VM (`.vhdx`, `.vhd`, `.avhdx`, `.vmcx` …) e non modifica nulla in Hyper-V. Le tue VM, i checkpoint, i commutatori virtuali e le immagini di sistema restano come sono. Anche l’appartenenza al gruppo “Amministratori Hyper-V” rimane.

La versione portatile (ZIP) si rimuove eliminando la sua cartella – e, se lo desideri, la cartella dei dati.

## La cartella dei dati {#the-data-folder}

Isolarium salva tutto ciò che imposti nella cartella

`%LOCALAPPDATA%\Isolarium`

La apri digitando questa riga nella barra degli indirizzi di Esplora file. Contiene:

| File o cartella | Contenuto |
|---|---|
| `Sandbox\Profile` | i tuoi profili sandbox come file `.wsb` |
| `einstellungen.json` | la lingua scelta |
| `systemabbilder.json` | l’elenco delle immagini di sistema nella Panoramica (le immagini stesse si trovano dove le hai create) |
| `systemabbild.json`, `uebernahme.json` | le ultime impostazioni usate nelle finestre di dialogo |
| `Logs` | registri per la ricerca degli errori |

I file temporanei si trovano in `%TEMP%\Isolarium`. I file di programma dell’installazione si trovano separatamente in `%LOCALAPPDATA%\Programs\Isolarium` (solo per me) o in `C:\Program Files\Isolarium` (per tutti gli utenti). Ogni account utente ha la propria cartella dei dati.

> **Suggerimento:** Elimina la cartella dei dati se vuoi riportare Isolarium allo stato iniziale. Se vuoi conservare i tuoi profili, prima fai una copia della cartella `Sandbox\Profile`.
