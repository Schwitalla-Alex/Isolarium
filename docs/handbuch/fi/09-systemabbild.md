# Järjestelmän näköistiedosto {#system-image}

Järjestelmän näköistiedosto on kopio käynnissä olevasta Windowsistasi virtuaalisena kiintolevynä (VHDX). Siitä voit myöhemmin luoda virtuaalikoneen – esimerkiksi jotta voit jatkaa vanhan tietokoneen käyttöä kaikkine ohjelmineen sen jälkeen, kun se on poistettu käytöstä.

Isolarium käyttää tähän Microsoftin (Sysinternals) maksutonta **Disk2vhd**-ohjelmaa. Se ei kuulu Isolariumiin; jos se puuttuu, Isolarium tarjoutuu asentamaan sen.

> **Tärkeää – lue ennen ensimmäistä näköistiedostoa:**
>
> - Näköistiedosto sisältää tämän tietokoneen **kaikki tiedot** – asiakirjat, tallennetut salasanat, varmenteet – ja **salaamattomina**. Suojaa VHDX-tiedosto sen mukaisesti äläkä anna sitä eteenpäin.
> - Työtietokoneessa tällaisesta kopiosta on tarvittaessa sovittava yrityksen sisällä (esimerkiksi IT-osaston kanssa).
> - Näköistiedostosta luodulla virtuaalikoneella on sama tietokoneen nimi ja sama toimialuejäsenyys kuin tietokoneellasi. Siksi se **ei saa olla samassa verkossa** – Isolarium luo sen ilman verkkoa.
> - Älä avaa VHDX-tiedostoa kaksoisnapsauttamalla tietokoneessasi ennen virtuaalikoneen ensimmäistä käynnistystä. Se liittää tiedoston asemaksi ja voi muuttaa käynnistysmääritystä.

## Näköistiedoston luominen {#creating-an-image}

Valitse **Uusi** › **Järjestelmän näköistiedosto** › **Luo uusi …**.

![Valintaikkuna ”Luo järjestelmän näköistiedosto” ja tarkistukset ennen aloittamista.](../images/en/10-systemabbild.png){width=13cm}

1. **Kohdekansio** (Target folder) – valitse painikkeella **Selaa …** (Browse …) kansio, jossa on riittävästi vapaata tilaa, mieluiten toisella asemalla tai ulkoisella kiintolevyllä. **Tiedostonimi** (File name) on esitäytetty tietokoneen nimellä ja päivämäärällä.
2. **Tarkistukset ennen aloittamista** (Checks before starting) – Isolarium tarkistaa, onko Disk2vhd käytettävissä ja aidosti allekirjoitettu, mitkä taltiot kuuluvat näköistiedostoon, onko BitLocker käytössä, sopiiko kohdekansio (tiedostojärjestelmä, vapaa tila) ja mitä oikeuksia tarvitaan. **Tarkista uudelleen** (Check again) toistaa tarkistuksen, esimerkiksi kun olet asentanut Disk2vhd-ohjelman.

Jos Disk2vhd puuttuu, vaihtoehtoja on kolme: **Asenna Disk2vhd (winget)** asentaa Microsoftin ”Sysinternals Suite” -paketin; **Avaa lataussivu** vie Microsoftin sivulle; painikkeella **Valitse Disk2vhd-polku …** ilmoitat jo olemassa olevan tiedoston.

Kohdassa **Valitse Disk2vhd-ohjelmassa** Isolarium näyttää, mitkä taltiot sinun pitää valita Disk2vhd-ohjelmassa ja mitkä ei. Valitse sen jälkeen **Aloita** ja vahvista turvallisuusilmoitus. Käyttäjätilien valvonnan kehotteen jälkeen Disk2vhd avautuu:

1. Valitse **Use Vhdx** ja **Use Volume Shadow Copy**.
2. Kirjoita kohtaan **VHD File name** polku, jonka Isolarium näyttää (painike **Kopioi polku**).
3. Valitse vain ne taltiot, jotka Isolarium mainitsee, ja valitse **Create**.

Isolarium näyttää sillä välin arvioidun edistymisen; tarkan tilanteen Disk2vhd näyttää omassa ikkunassaan. Tietomäärästä riippuen tämä kestää muutamasta minuutista tunteihin. Näköistiedosto on valmis, kun Disk2vhd ilmoittaa lopuksi ”Completed”.

## Virtuaalikoneen luominen näköistiedostosta {#creating-a-vm-from-the-image}

Valmiit näköistiedostot näkyvät yleiskatsauksessa tyypillä **Näköistiedosto**. Valitse yksi ja valitse **Luo VM näköistiedostosta** (tai valintaikkunassa **Luo VM tästä näköistiedostosta**). Näkyviin tulee valintaikkuna ”Uusi virtuaalikone” sopivin oletuksin: sukupolvi 2, VHDX kiintolevynä, suojattu käynnistys, TPM ja **ei verkkoa**.

Muualla luomasi näköistiedoston lisäät luetteloon valitsemalla **Uusi** › **Järjestelmän näköistiedosto** › **Lisää aiemmin luotu näköistiedosto …**.

> **Huomautus:** Jos näköistiedostosta luotu virtuaalikone ei käynnisty, tietokoneesi on ehkä asennettu vielä vanhaan BIOS-tilaan. Luo virtuaalikone silloin valitsemalla **Sukupolvi 1**.
