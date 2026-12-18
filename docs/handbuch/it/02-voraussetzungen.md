# Requisiti di sistema {#system-requirements}

| Requisito | Spiegazione |
|---|---|
| Windows 11 **Pro**, **Enterprise** o **Education**, 64 bit | Windows 11 **Home** non include né Hyper-V né Sandbox di Windows. Isolarium si può installare anche lì, ma è utile solo dopo un aggiornamento dell’edizione. |
| **Hyper-V** attivato | per macchine virtuali, checkpoint, migrazione e importazione |
| **Sandbox di Windows** attivata | per i profili sandbox; meglio la nuova versione con il comando `wsb.exe`, inclusa in un Windows 11 aggiornato |
| Diritti di amministratore **oppure** appartenenza al gruppo **“Amministratori Hyper-V”** | Il gruppo è consigliato: in questo modo Isolarium si avvia senza la richiesta di Controllo dell’account utente (vedi il capitolo [Primo avvio e diritti](#first-start-and-permissions)). |
| Memoria e spazio su disco | Ogni VM e ogni sandbox ha bisogno di memoria propria (per Windows 11 come guest almeno 4 GB) e di spazio per i suoi dischi rigidi virtuali. |

**Non** è necessario installare .NET – tutto ciò che serve a Isolarium è incluso nel download.

## Attivare Hyper-V e Sandbox di Windows {#turning-on-hyper-v-and-windows-sandbox}

Se Hyper-V e Sandbox di Windows sono già attivati te lo mostra il programma di installazione di Isolarium nel controllo del sistema (vedi il capitolo [Installazione](#installation)). Se manca qualcosa, attivalo così:

1. Apri il menu Start e digita **Attiva o disattiva funzionalità di Windows**.
2. Seleziona la casella **Hyper-V** (con tutte le sottovoci) e/o **Sandbox di Windows**.
3. Fai clic su **OK** e riavvia il computer quando Windows te lo chiede.

> **Nota:** Hyper-V richiede una funzione di virtualizzazione del processore che deve essere attivata nel BIOS o nell’UEFI del computer (per Intel “VT-x”, per AMD “SVM” o “AMD-V”). Nella maggior parte dei computer recenti è già attiva. Se Windows non offre Hyper-V, puoi trovare aiuto nel manuale del computer o rivolgerti al tuo reparto IT.

Sui computer aziendali i Criteri di gruppo possono bloccare Hyper-V o la sandbox. Isolarium mostra allora un avviso; questa impostazione può essere modificata solo dal tuo reparto IT.
