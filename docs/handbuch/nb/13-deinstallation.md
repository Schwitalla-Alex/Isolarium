# Avinstallering og datamappe {#uninstalling-and-the-data-folder}

## Avinstaller Isolarium {#uninstalling-isolarium}

Hvis du har installert Isolarium med installasjonsprogrammet, fjerner du det som alle andre programmer:

1. Åpne **Innstillinger** › **Apper** › **Installerte apper**.
2. Klikk på de tre prikkene ved **Isolarium**, og velg **Avinstaller**.

![Avinstalleringen spør om dataene til Isolarium også skal slettes.](../images/en/18-deinstallation.png){width=13cm}

Dataene dine i datamappen beholdes, med mindre du merker av for **Slett også Isolarium-data** og bekrefter en gang til.

Hvis Isolarium er installert **for alle brukere**, ber Windows om administratorrettigheter ved avinstalleringen. Isolarium forsvinner da for alle brukerkontoer. Med avmerkingsboksen slettes bare dine egne data; dataene til andre brukere beholdes. Hvis Isolarium fortsatt kjører – også i en annen pålogget brukerkonto –, endrer avinstalleringen ingenting og forteller hva som er årsaken.

> **Merknad:** Selv da sletter avinstalleringen **aldri** virtuelle harddisker og VM-filer (`.vhdx`, `.vhd`, `.avhdx`, `.vmcx` …) og endrer ingenting i Hyper-V. VM-ene, kontrollpunktene, svitsjene og systembildene dine forblir som de er. Medlemskapet i gruppen «Hyper-V-administratorer» består også.

Den bærbare versjonen (ZIP) fjerner du ved å slette mappen – og, om ønskelig, datamappen.

## Datamappen {#the-data-folder}

Isolarium lagrer alt du stiller inn, i mappen

`%LOCALAPPDATA%\Isolarium`

Du åpner den ved å skrive inn denne linjen i adresselinjen i Filutforsker. Der ligger:

| Fil eller mappe | Innhold |
|---|---|
| `Sandbox\Profile` | sandkasseprofilene dine som `.wsb`-filer |
| `einstellungen.json` | det valgte språket |
| `systemabbilder.json` | listen over systembilder i oversikten (selve bildene ligger der du opprettet dem) |
| `systemabbild.json`, `uebernahme.json` | sist brukte innstillinger i dialogboksene |
| `Logs` | logger for feilsøking |

Midlertidige filer ligger under `%TEMP%\Isolarium`. Programfilene fra installasjonen ligger atskilt fra dette under `%LOCALAPPDATA%\Programs\Isolarium` (bare for meg) eller `C:\Program Files\Isolarium` (for alle brukere). Hver brukerkonto har sin egen datamappe.

> **Tips:** Slett datamappen hvis du vil tilbakestille Isolarium til utgangstilstanden. Sikkerhetskopier mappen `Sandbox\Profile` først hvis du vil beholde profilene dine.
