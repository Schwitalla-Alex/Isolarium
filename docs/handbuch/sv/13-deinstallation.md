# Avinstallation och datamapp {#uninstalling-and-the-data-folder}

## Avinstallera Isolarium {#uninstalling-isolarium}

Om du har installerat Isolarium med installationsprogrammet tar du bort det som vilket annat program som helst:

1. Öppna **Inställningar** › **Appar** › **Installerade appar**.
2. Klicka på de tre punkterna bredvid **Isolarium** och välj **Avinstallera**.

![Avinstallationen frågar om även data för Isolarium ska tas bort.](../images/en/18-deinstallation.png){width=13cm}

Dina data i datamappen finns kvar, såvida du inte markerar kryssrutan **Ta även bort data för Isolarium** och bekräftar en gång till.

Om Isolarium är installerat **för alla användare** ber Windows om administratörsbehörighet vid avinstallationen. Isolarium försvinner då för alla användarkonton. Med kryssrutan tas endast dina egna data bort; andra användares data finns kvar. Om Isolarium fortfarande körs – även i ett annat inloggat användarkonto – ändrar avinstallationen ingenting och talar om varför.

> **Anmärkning:** Inte ens då tar avinstallationen **någonsin** bort virtuella hårddiskar och filer för virtuella datorer (`.vhdx`, `.vhd`, `.avhdx`, `.vmcx` …), och den ändrar ingenting i Hyper-V. Dina virtuella datorer, kontrollpunkter, växlar och systemavbildningar förblir som de är. Även medlemskapet i gruppen ”Hyper-V-administratörer” finns kvar.

Den portabla versionen (ZIP) tar du bort genom att ta bort dess mapp – och, om du vill, datamappen.

## Datamappen {#the-data-folder}

Isolarium sparar allt du ställer in i mappen

`%LOCALAPPDATA%\Isolarium`

Du öppnar den genom att skriva den här raden i adressfältet i Utforskaren. Där finns:

| Fil eller mapp | Innehåll |
|---|---|
| `Sandbox\Profile` | dina sandlådeprofiler som `.wsb`-filer |
| `einstellungen.json` | det valda språket |
| `systemabbilder.json` | listan över systemavbildningar i översikten (själva avbildningarna ligger där du skapade dem) |
| `systemabbild.json`, `uebernahme.json` | de senast använda inställningarna i dialogrutorna |
| `Logs` | loggar för felsökning |

Tillfälliga filer finns under `%TEMP%\Isolarium`. Installationens programfiler finns separat under `%LOCALAPPDATA%\Programs\Isolarium` (endast för mig) eller `C:\Program Files\Isolarium` (för alla användare). Varje användarkonto har sin egen datamapp.

> **Tips:** Ta bort datamappen om du vill återställa Isolarium till utgångsläget. Säkerhetskopiera först mappen `Sandbox\Profile` om du vill behålla dina profiler.
