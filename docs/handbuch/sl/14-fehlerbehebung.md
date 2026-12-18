# Odpravljanje težav {#troubleshooting}

## Branje sporočil o napakah {#reading-error-messages}

Če gre kaj narobe, Isolarium prikaže sporočilo, ki vzrok pojasni z razumljivimi besedami in pove, kaj lahko storite. Z gumbom **Pokaži podrobnosti** vidite še tehnično besedilo in ustrezne vnose iz dnevnika dogodkov Hyper-V. Gumb **Kopiraj** vse kopira v odložišče – priročno, ko iščete pomoč ali prijavljate napako.

Nepričakovane napake Isolarium zapiše tudi v datoteko dnevnika v mapi `%LOCALAPPDATA%\Isolarium\Logs`.

## Pogoste težave in rešitve {#common-problems-and-solutions}

| Težava | Vzrok in rešitev |
|---|---|
| Ob zagonu se prikaže „Ni dovoljenja za Hyper-V“. | Vaš račun ni niti skrbnik niti član skupine „Skrbniki za Hyper-V“ – ali pa članstvo še ne velja. Enkrat se odjavite iz sistema Windows in se znova prijavite. Glejte poglavje [Prvi zagon in pravice](#first-start-and-permissions). |
| V pregledu ni prikazan noben navidezni računalnik. | Hyper-V ni omogočen ali pa se Isolarium izvaja brez potrebnih pravic („Vseeno nadaljuj“). Preverite vrstico stanja levo spodaj in poglavje [Sistemske zahteve](#system-requirements). |
| Navidezni računalnik se ne zažene: „ni dovolj pomnilnika“. | Zmanjšajte pomnilnik navideznega računalnika, ustavite druge navidezne računalnike ali peskovnik ali zaprite programe, ki porabijo veliko pomnilnika. |
| Navidezni računalnik se zažene, vendar prikaže samo „No operating system was loaded“ oziroma se sistem ne zažene. | Ni vstavljenega namestitvenega medija ali pa varni zagon ne ustreza gostujočemu sistemu. Za Linux izberite predlogo „Microsoft UEFI Certificate Authority“ ali izklopite varni zagon. |
| Sistema Windows 11 v navideznem računalniku ni mogoče namestiti („Ta računalnik ne izpolnjuje zahtev“). | Navidezni računalnik potrebuje generacijo 2, varni zagon, navidezni TPM in najmanj 4 GB pomnilnika. Najlaže ga ustvarite z gumbom **Privzete vrednosti za Windows 11**. |
| Navidezni računalnik nima dostopa do interneta. | Dodeljeno mu ni nobeno stikalo. V upravitelju Hyper-V ali pri ustvarjanju v polju **Omrežje** izberite „Default Switch“. |
| Peskovnik se ne zažene, profil prikazuje napako. | Preberite rezultat preverjanja v profilu: običajno manjka mapa v skupni rabi, omrežni pogon je prekinjen ali pa je pomnilnik nastavljen previsoko. Odpravite napako in kliknite **Preveri znova**. |
| „Peskovnik se že izvaja … – najprej ga ustavite.“ | Windows dovoljuje samo en peskovnik hkrati. Ustavite tistega, ki se izvaja, z gumbom **Ustavi** v vrstici stanja. |
| Okno peskovnika je zaprto, vendar je računalnik še vedno počasen. | Peskovnik se izvaja naprej v ozadju. Ustavite ga z gumbom **Ustavi** v vrstici stanja. |
| Slika sistema: „Disk2vhd je na voljo – Napaka“. | Disk2vhd ni nameščen. Kliknite **Namesti Disk2vhd (winget)** in nato **Preveri znova**. |
| Prenos: datoteke `.vdi` ali `.vmdk` ni mogoče pretvoriti. | Orodje qemu-img manjka. Isolarium ponudi namestitev; nato **Preveri znova**. |
| Windows ob zagonu sporoči „Windows je zaščitil vaš računalnik“. | Isolarium ni digitalno podpisan. Glejte poglavje [Namestitev](#installation), razdelek o opozorilu SmartScreen. |

## Prijava napake {#reporting-a-problem}

Če nič od tega ne pomaga, napako prijavite prek razdelka *Issues* projekta v GitHubu (glejte poglavje [Licenca, zasebnost in stik](#license-privacy-and-contact)). V pomoč so:

- različica iz menija **Pomoč** › **O aplikaciji Isolarium**,
- katera dejanja so bila izvedena in kaj se je zgodilo namesto pričakovanega,
- besedilo sporočila o napaki (gumb **Kopiraj**).

> **Opomba:** Sporočila o napakah in dnevniki lahko vsebujejo imena uporabnikov, računalnikov ali map. Pred objavo preverite besedilo in nadomestite osebne podatke. Za posnetke zaslona lahko Isolarium zaženete s `--screenshot`; takrat te podatke sam nadomesti z nadomestnimi besedili.
