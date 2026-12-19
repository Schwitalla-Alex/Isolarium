# Deinstalacija i mapa podataka {#uninstalling-and-the-data-folder}

## Deinstalacija programa Isolarium {#uninstalling-isolarium}

Ako ste Isolarium instalirali pomoću instalacijskog programa, uklanjate ga kao i svaki drugi program:

1. Otvorite **Postavke** › **Aplikacije** › **Instalirane aplikacije**.
2. Kod stavke **Isolarium** kliknite tri točke i odaberite **Deinstaliraj**.

![Deinstalacija pita treba li izbrisati i podatke programa Isolarium.](../images/en/18-deinstallation.png){width=13cm}

Vaši podaci u mapi podataka zadržavaju se, osim ako potvrdite okvir **Izbriši i podatke programa Isolarium** i potvrdite još jednom.

Ako je Isolarium instaliran **za sve korisnike**, Windows pri deinstalaciji traži administratorska prava. Isolarium tada nestaje za sve korisničke račune. Okvir briše samo vaše vlastite podatke; podaci drugih korisnika ostaju sačuvani. Ako je Isolarium još pokrenut – čak i u drugom prijavljenom korisničkom računu –, deinstalacija ništa ne mijenja i javlja u čemu je problem.

> **Napomena:** Ni tada deinstalacija **nikada** ne briše virtualne tvrde diskove ni datoteke virtualnih strojeva (`.vhdx`, `.vhd`, `.avhdx`, `.vmcx` …) i ništa ne mijenja u sustavu Hyper-V. Vaši virtualni strojevi, kontrolne točke, prekidači i slike sustava ostaju kakvi jesu. I članstvo u grupi „Hyper-V administratori“ ostaje.

Prijenosnu verziju (ZIP) uklanjate brisanjem njezine mape – i, po želji, mape podataka.

## Mapa podataka {#the-data-folder}

Isolarium sve što postavite sprema u mapu

`%LOCALAPPDATA%\Isolarium`

Otvarate je tako da taj redak unesete u adresnu traku Eksplorera za datoteke. U njoj se nalaze:

| Datoteka ili mapa | Sadržaj |
|---|---|
| `Sandbox\Profile` | vaši profili sandboxa kao datoteke `.wsb` |
| `einstellungen.json` | odabrani jezik |
| `systemabbilder.json` | popis slika sustava u pregledu (same slike nalaze se ondje gdje ste ih stvorili) |
| `systemabbild.json`, `uebernahme.json` | posljednje korištene postavke dijaloških okvira |
| `Logs` | zapisnici za otklanjanje pogrešaka |

Privremene datoteke nalaze se pod `%TEMP%\Isolarium`. Programske datoteke instalacije nalaze se odvojeno od toga pod `%LOCALAPPDATA%\Programs\Isolarium` (samo za mene) odnosno `C:\Program Files\Isolarium` (za sve korisnike). Svaki korisnički račun ima vlastitu mapu podataka.

> **Savjet:** Izbrišite mapu podataka ako Isolarium želite vratiti u početno stanje. Prethodno spremite mapu `Sandbox\Profile` ako želite zadržati svoje profile.
