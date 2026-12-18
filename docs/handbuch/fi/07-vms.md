# Virtuaalikoneet {#virtual-machines}

Virtuaalikone (VM) on kokonainen tietokone, joka toimii ohjelmana tietokoneessasi. Sillä on oma muisti, omat suorittimet ja oma kiintolevy – *VHDX-tiedosto* todellisella kiintolevylläsi. Mitä virtuaalikoneessa tapahtuu, pysyy virtuaalikoneessa.

## Uuden virtuaalikoneen luominen {#creating-a-new-vm}

Valitse **Uusi** › **Virtuaalikone** › **Luo uusi …**. Näkyviin tulee valintaikkuna **Uusi virtuaalikone**.

![Valintaikkuna ”Uusi virtuaalikone”, kun on valittu ”Windows 11 -oletukset”.](../images/en/04-neue-vm.png){width=13cm}

1. **Nimi** (Name) – virtuaalikoneen nimi, esimerkiksi ”Windows 11 Test”. Se näkyy yleiskatsauksessa ja Hyper-V-hallinnassa.
2. **Windows 11 -oletukset** (Windows 11 defaults) – asettaa yhdellä napsautuksella kaikki arvot, joita Windows 11 tarvitsee vieraana: sukupolvi 2, 4 Gt muistia, 2 suoritinta, 64 Gt:n kiintolevy, suojattu käynnistys ja virtuaalinen TPM. Verkko jätetään tarkoituksella pois käytöstä, jotta virtuaalikone ei pääse verkkoon vahingossa.
3. **Luo VM** (Create VM) – luo virtuaalikoneen. Painike on käytettävissä vasta, kun kaikki tiedot ovat kunnossa.

Valintaikkunan muut osat:

| Osa | Merkitys |
|---|---|
| **Sijainti** | Mihin Hyper-V tallentaa virtuaalikoneen tiedostot. **Oletus** käyttää Hyper-V-asetusten kansiota. Isolarium tarkistaa heti, saako tilisi kirjoittaa sinne. |
| **Sukupolvi** | **Sukupolvi 2 (UEFI, suositus)** kaikille nykyisille järjestelmille; **sukupolvi 1** vain hyvin vanhoille käyttöjärjestelmille. Sukupolvea ei voi muuttaa myöhemmin. |
| **Muisti ja suoritin** | Käynnistysmuisti megatavuina (Mt) ja suorittimien määrä. Kun **Käytä dynaamista muistia** on valittuna, virtuaalikone palauttaa käyttämättömän muistin tietokoneelle. |
| **Kiintolevy** | uuden VHDX:n luominen (se kasvaa vasta sisällön mukana), olemassa olevan käyttäminen tai toistaiseksi ei levyä |
| **Tarkistuspisteet** | **Automaattiset tarkistuspisteet** luo palautuspisteen jokaisella käynnistyksellä (oletus: ei käytössä). |
| **Verkko ja asennus** | verkon virtuaalinen *kytkin* ja **Asennusmedia**, yleensä Windowsin tai Linuxin ISO-tiedosto |
| **Suojaus** | **Suojattu käynnistys** mallilla ”Microsoft Windows” tai – monille Linux-järjestelmille – ”Microsoft UEFI Certificate Authority” sekä **virtuaalinen TPM** (pakollinen Windows 11:lle) |

Isolarium merkitsee virheelliset tiedot heti ja kertoo, mitä on muutettava.

> **Vinkki:** Jos haluat verkon virtuaalikoneeseen, valitse kohdassa **Verkko** ”Default Switch”. Silloin virtuaalikone pääsee internetiin tietokoneesi kautta näkymättä yrityksen verkossa.

## Virtuaalikoneen käynnistäminen, yhdistäminen ja pysäyttäminen {#starting-connecting-to-and-stopping-a-vm}

Valitse virtuaalikone luettelosta. Toimintopalkissa on silloin seuraavat painikkeet:

| Painike | Toiminto |
|---|---|
| **Käynnistä** | käynnistää virtuaalikoneen |
| **Sammuta** | sammuttaa virtuaalikoneen käyttöjärjestelmän hallitusti (kuten ”Käynnistä” › ”Sammuta”) |
| **Katkaise virta** | sammuttaa virtuaalikoneen heti – kuin pistoke vedettäisiin irti. Virtuaalikoneen tallentamattomat tiedot menetetään; siksi Isolarium kysyy vahvistusta. |
| **Keskeytä** / **Jatka** | pysäyttää virtuaalikoneen hetkeksi tai antaa sen jatkaa |
| **Yhdistä** | avaa virtuaalikoneen ikkunan (näyttö, näppäimistö, hiiri) |
| **Poista** | poistaa virtuaalikoneen (katso alla) |

Virtuaalikoneen kaksoisnapsautus avaa myös sen ikkunan.

## Tarkistuspisteet {#checkpoints}

*Tarkistuspiste* tallentaa virtuaalikoneen tilan – kuin palautuspiste. Luo sellainen ennen päivitystä tai kokeilua; jos jokin menee pieleen, palaat siihen.

Valitun virtuaalikoneen tarkistuspisteet näkyvät oikealla kohdassa **Tarkistuspisteet** puuna (katso yleiskatsauksen kuva). Merkintä ”Virtuaalikoneen nykyinen tila perustuu tähän” näyttää, mistä tarkistuspisteestä virtuaalikone parhaillaan jatkaa.

- **Luo** – luo uuden tarkistuspisteen; Isolarium kysyy nimeä.
- **Käytä** – palauttaa virtuaalikoneen valittuun tarkistuspisteeseen. Kaikki edellisen tarkistuspisteen jälkeiset muutokset menetetään. Luo ensin uusi tarkistuspiste, jos haluat säilyttää nykyisen tilan.
- **Poista** – poistaa valitun tarkistuspisteen. Virtuaalikoneen nykyinen tila säilyy, mutta et voi enää palata tähän tarkistuspisteeseen.

> **Huomautus:** Tarkistuspisteet eivät korvaa varmuuskopiota. Ne sijaitsevat virtuaalikoneen kiintolevyn vieressä ja menetetään sen mukana.

## Virtuaalikoneen poistaminen {#deleting-a-vm}

Valitse virtuaalikone ja valitse toimintopalkista **Poista**.

![Isolarium kysyy vahvistusta ennen poistamista; ilman valintaa kiintolevyt säilyvät.](../images/en/05-vm-loeschen.png){width=11cm}

Isolarium poistaa virtuaalikoneen ja sen tarkistuspisteet Hyper-V:stä. **Virtuaaliset kiintolevyt säilyvät**, ellet nimenomaisesti valitse kohtaa **Poista myös virtuaaliset kiintolevyt pysyvästi**. Valintaikkuna näyttää silloin tarkasti, mitkä tiedostot poistetaan – pysyvästi, ei Roskakoriin. Jos virtuaalikone on vielä käynnissä, sen virta katkaistaan ennen poistamista.

## Hyper-V-viennin tuominen {#importing-a-hyper-v-export}

Virtuaalikoneen, joka on tallennettu Hyper-V-hallinnassa komennolla **Vie** (esimerkiksi toisessa tietokoneessa), saat takaisin valitsemalla **Uusi** › **Virtuaalikone** › **Tuo Hyper-V-vienti …**. Valitse ensin viennin kansio.

![Hyper-V-viennin tuonti kopiona, uudella nimellä ja verkon valinnalla.](../images/en/11-hyperv-import.png){width=13cm}

- **Kopioi uudella tunnuksella (suositus)** – tiedostot kopioidaan Hyper-V:n oletuskansioihin. Vienti säilyy muuttumattomana, ja sen voi tuoda uudelleen.
- **Rekisteröi paikallaan** – mitään ei kopioida; virtuaalikone toimii suoraan vientikansiosta. Tämä on nopeaa ja säästää tilaa, mutta kansiota ei saa sen jälkeen siirtää eikä poistaa.

Jos nimi on jo olemassa, Isolarium ehdottaa vapaata nimeä. Jos kytkin, johon virtuaalikone oli viennissä yhdistetty, puuttuu, valitse kohdassa **Verkkosovittimet** olemassa oleva kytkin tai ”Ei verkkoa”. Ennen tuontia Hyper-V tarkistaa, voiko virtuaalikone toimia tässä tietokoneessa (**Tarkistus (Compare-VM)**). Tuonti alkaa valitsemalla **Tuo**; koosta riippuen se kestää muutaman minuutin.
