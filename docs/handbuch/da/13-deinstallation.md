# Afinstallation og datamappe {#uninstalling-and-the-data-folder}

## Afinstaller Isolarium {#uninstalling-isolarium}

Hvis du har installeret Isolarium med installationsprogrammet, fjerner du det som alle andre programmer:

1. Åbn **Indstillinger** › **Apps** › **Installerede apps**.
2. Klik på de tre prikker ud for **Isolarium**, og vælg **Afinstaller**.

![Afinstallationen spørger, om Isolariums data også skal slettes.](../images/en/18-deinstallation.png){width=13cm}

Dine data i datamappen bevares, medmindre du markerer **Slet også Isolarium-data** og bekræfter en gang til.

Hvis Isolarium er installeret **for alle brugere**, beder Windows om administratorrettigheder ved afinstallationen. Isolarium forsvinder så for alle brugerkonti. Med afkrydsningsfeltet slettes kun dine egne data; andre brugeres data bevares. Hvis Isolarium stadig kører – også i en anden brugerkonto, der er logget på –, ændrer afinstallationen intet og fortæller, hvad årsagen er.

> **Bemærk:** Heller ikke da sletter afinstallationen **nogensinde** virtuelle harddiske og VM-filer (`.vhdx`, `.vhd`, `.avhdx`, `.vmcx` …), og den ændrer intet ved Hyper-V. Dine VM’er, kontrolpunkter, switches og systembilleder forbliver, som de er. Medlemskabet af gruppen »Hyper-V-administratorer« bevares også.

Den bærbare version (ZIP) fjerner du ved at slette dens mappe – og, hvis du ønsker det, datamappen.

## Datamappen {#the-data-folder}

Isolarium gemmer alt, hvad du indstiller, i mappen

`%LOCALAPPDATA%\Isolarium`

Du åbner den ved at skrive denne linje i adresselinjen i Stifinder. Den indeholder:

| Fil eller mappe | Indhold |
|---|---|
| `Sandbox\Profile` | dine sandkasseprofiler som `.wsb`-filer |
| `einstellungen.json` | det valgte sprog |
| `systemabbilder.json` | listen over systembilleder i oversigten (selve billederne ligger der, hvor du har oprettet dem) |
| `systemabbild.json`, `uebernahme.json` | de senest brugte indstillinger i dialogboksene |
| `Logs` | logfiler til fejlfinding |

Midlertidige filer ligger under `%TEMP%\Isolarium`. Installationens programfiler ligger adskilt fra dem under `%LOCALAPPDATA%\Programs\Isolarium` (kun for mig) eller `C:\Program Files\Isolarium` (for alle brugere). Hver brugerkonto har sin egen datamappe.

> **Tip:** Slet datamappen, hvis du vil nulstille Isolarium til udgangstilstanden. Sikkerhedskopiér først mappen `Sandbox\Profile`, hvis du vil beholde dine profiler.
