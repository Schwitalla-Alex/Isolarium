# Slika sistema {#system-image}

Slika sistema je kopija vašega delujočega sistema Windows kot navidezni trdi disk (VHDX). Iz nje lahko pozneje ustvarite navidezni računalnik – na primer, da lahko star računalnik z vsemi njegovimi programi uporabljate naprej tudi po tem, ko je izločen iz uporabe.

Isolarium za to uporablja brezplačni program **Disk2vhd** družbe Microsoft (Sysinternals). Ni del programa Isolarium; če manjka, Isolarium ponudi namestitev.

> **Pomembno – preberite pred prvo sliko:**
>
> - Slika vsebuje **vse podatke** tega računalnika – dokumente, shranjena gesla, potrdila – in to **nešifrirane**. Datoteko VHDX ustrezno zaščitite in je ne posredujte naprej.
> - Na službenem računalniku je treba takšno kopijo morda uskladiti v podjetju (na primer z oddelkom IT).
> - Navidezni računalnik iz slike ima enako ime računalnika in enako članstvo v domeni kot vaš računalnik. Zato **ne sme biti v istem omrežju** – Isolarium ga ustvari brez omrežja.
> - Datoteke VHDX pred prvim zagonom navideznega računalnika ne odpirajte z dvoklikom v svojem računalniku. Dvoklik jo vpne kot pogon in lahko spremeni zagonsko konfiguracijo.

## Ustvarjanje slike {#creating-an-image}

Izberite **Novo** › **Slika sistema** › **Ustvari na novo …**.

![Pogovorno okno „Ustvari sliko sistema“ s preverjanji pred začetkom.](../images/en/10-systemabbild.png){width=13cm}

1. **Ciljna mapa** (Target folder) – z gumbom **Prebrskaj …** (Browse …) izberite mapo z dovolj prostega prostora, najbolje na drugem pogonu ali zunanjem trdem disku. **Ime datoteke** (File name) je vnaprej izpolnjeno z imenom računalnika in datumom.
2. **Preverjanja pred začetkom** (Checks before starting) – Isolarium preveri, ali je Disk2vhd na voljo in pristno podpisan, kateri nosilci spadajo v sliko, ali je funkcija BitLocker aktivna, ali je ciljna mapa primerna (datotečni sistem, prosti prostor) in katere pravice so potrebne. Z gumbom **Preveri znova** (Check again) ponovite preverjanje, na primer po namestitvi orodja Disk2vhd.

Če Disk2vhd manjka, imate tri možnosti: **Namesti Disk2vhd (winget)** namesti „Sysinternals Suite“ družbe Microsoft; **Odpri stran za prenos** odpre Microsoftovo stran; z gumbom **Izberi pot do Disk2vhd …** navedete datoteko, ki že obstaja.

V razdelku **Izbira v Disk2vhd** Isolarium pokaže, katere nosilce označite v orodju Disk2vhd in katerih ne. Nato kliknite **Začni** in potrdite varnostno opozorilo. Po pozivu nadzora uporabniškega računa se odpre Disk2vhd:

1. Označite **Use Vhdx** in **Use Volume Shadow Copy**.
2. Kot **VHD File name** vnesite pot, ki jo prikaže Isolarium (gumb **Kopiraj pot**).
3. Označite samo nosilce, ki jih navede Isolarium, in kliknite **Create**.

Isolarium medtem prikazuje ocenjen napredek; natančno stanje prikaže Disk2vhd v svojem oknu. Glede na količino podatkov traja od nekaj minut do več ur. Slika je dokončana, ko Disk2vhd na koncu sporoči „Completed“.

## Ustvarjanje navideznega računalnika iz slike {#creating-a-vm-from-the-image}

Dokončane slike so v pregledu prikazane z vrsto **Slika**. Izberite eno in kliknite **Ustvari VM iz slike** (ali v pogovornem oknu **Ustvari VM iz te slike**). Odpre se pogovorno okno „Nov navidezni računalnik“ z ustreznimi privzetimi vrednostmi: generacija 2, VHDX kot trdi disk, varni zagon, TPM in **brez omrežja**.

Sliko, ki je bila ustvarjena drugje, dodate na seznam prek menija **Novo** › **Slika sistema** › **Dodaj obstoječo sliko …**.

> **Opomba:** Če se navidezni računalnik iz slike ne zažene, je vaš računalnik morda še nameščen v starem načinu BIOS. Navidezni računalnik potem ustvarite z nastavitvijo **Generacija 1**.
