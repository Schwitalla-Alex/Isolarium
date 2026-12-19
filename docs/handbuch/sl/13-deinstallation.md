# Odstranitev in podatkovna mapa {#uninstalling-and-the-data-folder}

## Odstranitev programa Isolarium {#uninstalling-isolarium}

Če je bil Isolarium nameščen z namestitvenim programom, ga odstranite kot vsak drug program:

1. Odprite **Nastavitve** › **Aplikacije** › **Nameščene aplikacije**.
2. Pri vnosu **Isolarium** kliknite tri pike in izberite **Odstrani**.

![Odstranitev vpraša, ali naj se izbrišejo tudi podatki programa Isolarium.](../images/en/18-deinstallation.png){width=13cm}

Vaši podatki v podatkovni mapi se ohranijo, razen če potrdite polje **Izbriši tudi podatke programa Isolarium** in še enkrat potrdite.

Če je Isolarium nameščen **za vse uporabnike**, Windows pri odstranitvi zahteva skrbniške pravice. Isolarium nato izgine za vse uporabniške račune. S potrditvenim poljem se izbrišejo samo vaši lastni podatki; podatki drugih uporabnikov se ohranijo. Če se Isolarium še izvaja – tudi v drugem prijavljenem uporabniškem računu –, odstranitev ničesar ne spremeni in sporoči, zakaj.

> **Opomba:** Tudi takrat odstranitev **nikoli** ne izbriše navideznih trdih diskov in datotek navideznih računalnikov (`.vhdx`, `.vhd`, `.avhdx`, `.vmcx` …) in ničesar ne spremeni v Hyper-V. Vaši navidezni računalniki, kontrolne točke, stikala in slike sistema ostanejo, kakršni so. Tudi članstvo v skupini „Skrbniki za Hyper-V“ ostane.

Prenosno različico (ZIP) odstranite tako, da izbrišete njeno mapo – in po želji podatkovno mapo.

## Podatkovna mapa {#the-data-folder}

Isolarium vse, kar nastavite, shrani v mapo

`%LOCALAPPDATA%\Isolarium`

Odprete jo tako, da to vrstico vnesete v naslovno vrstico Raziskovalca. V njej so:

| Datoteka ali mapa | Vsebina |
|---|---|
| `Sandbox\Profile` | vaši profili peskovnika kot datoteke `.wsb` |
| `einstellungen.json` | izbrani jezik |
| `systemabbilder.json` | seznam slik sistema v pregledu (same slike so tam, kjer so bile ustvarjene) |
| `systemabbild.json`, `uebernahme.json` | nazadnje uporabljene nastavitve pogovornih oken |
| `Logs` | dnevniki za odpravljanje težav |

Začasne datoteke so v `%TEMP%\Isolarium`. Programske datoteke namestitve so ločeno od tega v `%LOCALAPPDATA%\Programs\Isolarium` (samo zame) oziroma v `C:\Program Files\Isolarium` (za vse uporabnike). Vsak uporabniški račun ima svojo podatkovno mapo.

> **Namig:** Če želite Isolarium ponastaviti na začetno stanje, izbrišite podatkovno mapo. Če želite obdržati svoje profile, prej varnostno kopirajte mapo `Sandbox\Profile`.
