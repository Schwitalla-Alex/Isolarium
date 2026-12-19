# Peskovnik Windows {#windows-sandbox}

Peskovnik Windows je sveže, prazno okolje Windows v oknu. Vse, kar v njem naredite, ob ustavitvi izgine – programi, datoteke, nastavitve. Zato je primeren za odpiranje datoteke iz neznanega vira ali za preizkus programa brez spreminjanja vašega sistema Windows.

V programu Isolarium za to ustvarite **profile peskovnika**. Profil določa, katere mape vašega računalnika lahko peskovnik vidi, ali sme dostopati do interneta in koliko pomnilnika dobi. Profili se shranijo kot datoteka `.wsb` in jih je mogoče zagnati tudi z dvoklikom v Raziskovalcu.

![Izbran profil peskovnika v pregledu z njegovimi podrobnostmi.](../images/en/06-sandbox-details.png)

1. **Zaženi** (Start) – preveri profil in zažene peskovnik.
2. **Uredi** (Edit) – odpre profil za spreminjanje (prav tako dvoklik na profil).

Podrobnosti na desni prikazujejo mape v skupni rabi, dostop do interneta, pomnilnik, vklopljene naprave, morebitni ukaz ob prijavi in mesto datoteke profila.

## Ustvarjanje in urejanje profila {#creating-and-editing-a-profile}

Izberite **Novo** › **Peskovnik** › **Nov profil …** ali izberite obstoječi profil in kliknite **Uredi**.

![Profil peskovnika z dvema mapama v skupni rabi.](../images/en/07-sandbox-profil.png){width=13cm}

**Ime profila** – pod tem imenom je profil prikazan v pregledu.

**Mape v skupni rabi** – mape vašega računalnika, ki so v peskovniku prikazane na namizju:

1. **Dodaj mapo …** (Add folder …) da mapo v skupno rabo.
2. **Dodaj pogon …** (Add drive …) da v skupno rabo cel pogon, tudi pogon USB ali omrežni pogon. Omrežni pogoni so vključeni prek svoje poti do strežnika.
3. **Dostop za pisanje** (Write access) – nove mape v skupni rabi so vedno **samo za branje**: programi v peskovniku lahko datoteke odprejo, ne morejo pa jih spremeniti ali izbrisati. Polje potrdite samo tam, kjer mora peskovnik res pisati, na primer za mapo za odlaganje. Isolarium opozori na vsako mapo v skupni rabi z dostopom za pisanje.

Z ikono koša odstranite mapo iz skupne rabe. Datoteke v vašem računalniku pri tem ostanejo nespremenjene.

**Nastavitve** – **Dostop do interneta** (peskovnik sme dostopati do interneta in omrežja; za mape v skupni rabi to ni potrebno) in **Pomnilnik (MB)**.

**Dodatno** – razpre dodatne nastavitve:

![Dodatne nastavitve profila peskovnika.](../images/en/08-sandbox-erweitert.png){width=13cm}

| Nastavitev | Pomen | Privzeto |
|---|---|---|
| **Odložišče** | kopiranje in lepljenje med vašim računalnikom in peskovnikom | vklopljeno |
| **Tiskalnik** | tiskalniki vašega računalnika v peskovniku | izklopljeno |
| **Mikrofon**, **Kamera** | programi v peskovniku ju smejo uporabljati | izklopljeno |
| **Grafična kartica (vGPU)** | hitreje, vendar manj izolirano | izklopljeno |
| **Ukaz po prijavi** | program, ki se po zagonu samodejno izvede. Datoteka mora biti v mapi v skupni rabi in navedena s svojo potjo *v peskovniku*. Če polje ostane prazno, se v Raziskovalcu odpre prva mapa v skupni rabi. | prazno |

Na dnu pogovornega okna je **Rezultat preverjanja** (številka 2 na sliki: **Preveri znova** (Check again)). Z gumbom **Shrani** shranite profil, z gumbom **Shrani in zaženi** pa takoj zaženete peskovnik.

## Preverjanje pred zagonom {#the-check-before-starting}

Isolarium preveri profil ob vsaki spremembi, ob priključitvi ali odstranitvi pogona in vsakih deset sekund – ne da bi se okno pri tem zataknilo.

- **Napaka** prepreči zagon, na primer mapa v skupni rabi, ki ne obstaja več, prekinjen omrežni pogon, nedosegljiv strežnik, več pomnilnika, kot ga je vgrajenega, ali nastavitev, ki jo zaklene pravilnik skupine. Vsako sporočilo pove, kako odpravite napako.
- **Opozorilo** omogoči zagon po potrditvi, na primer pri dostopu za pisanje do mape v skupni rabi, omrežnega pogona ali pogona USB.

## Med izvajanjem peskovnika {#while-the-sandbox-is-running}

Hkrati se lahko izvaja samo **en** peskovnik. Vrstica stanja programa Isolarium prikaže peskovnik, ki se izvaja, in ponuja gumba **Ustavi** in **Odpri okno**.

> **Opomba:** Zaprtje okna peskovnika peskovnika ne ustavi – ta se izvaja naprej v ozadju in zaseda pomnilnik. Za ustavitev izberite **Ustavi** v vrstici stanja ali **Izklopi** v vrstici z dejanji. Vsi programi in spremembe v peskovniku se pri tem izgubijo; mape v skupni rabi v vašem računalniku se ohranijo.

## Dodajanje obstoječega profila {#adding-an-existing-profile}

Če že imate datoteko `.wsb` (na primer od nekoga iz vaše ekipe), jo prevzamete prek menija **Novo** › **Peskovnik** › **Dodaj obstoječi profil (.wsb) …**.

![Obstoječa datoteka .wsb se pred prevzemom preveri.](../images/en/09-sandbox-hinzufuegen.png){width=12cm}

Isolarium datoteko najprej preveri: obliko, neznane vnose, mape v skupni rabi in ukaz ob prijavi. Posebno pozornost namenite mapam v skupni rabi z dostopom za pisanje in ukazu ob prijavi – oboje mora izvirati iz zaupanja vrednega vira. Z gumbom **Dodaj** se datoteka nespremenjena kopira v mapo profilov programa Isolarium; izvirnik ostane, kakršen je.

> **Namig:** Brez nove različice Peskovnika Windows (ukaz `wsb.exe`) Isolarium zaganja profile prek datoteke `.wsb`. Peskovnik je potem mogoče ustaviti samo prek njegovega lastnega okna. Posodobljeni Windows 11 vključuje novo različico.
