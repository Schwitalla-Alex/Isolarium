# Windows Sandbox {#windows-sandbox}

Windows Sandbox on uusi, tyhjä Windows ikkunassa. Kaikki, mitä teet siinä, katoaa pysäytettäessä – ohjelmat, tiedostot, asetukset. Siksi se sopii tuntemattomasta lähteestä peräisin olevan tiedoston avaamiseen tai ohjelman kokeilemiseen muuttamatta omaa Windowsiasi.

Isolariumissa luot tätä varten **hiekkalaatikkoprofiileja**. Profiili määrittää, mitä tietokoneesi kansioita hiekkalaatikko saa nähdä, saako se käyttää internetiä ja kuinka paljon muistia se saa. Profiilit tallennetaan `.wsb`-tiedostoina, ja ne voi käynnistää myös kaksoisnapsauttamalla Resurssienhallinnassa.

![Valittu hiekkalaatikkoprofiili yleiskatsauksessa tietoineen.](../images/en/06-sandbox-details.png)

1. **Käynnistä** (Start) – tarkistaa profiilin ja käynnistää hiekkalaatikon.
2. **Muokkaa** (Edit) – avaa profiilin muokattavaksi (samoin profiilin kaksoisnapsautus).

Oikealla olevat tiedot näyttävät jaetut kansiot, internet-yhteyden, muistin, käyttöön otetut laitteet, mahdollisen kirjautumiskomennon ja profiilitiedoston sijainnin.

## Profiilin luominen ja muokkaaminen {#creating-and-editing-a-profile}

Valitse **Uusi** › **Hiekkalaatikko** › **Uusi profiili …** tai valitse olemassa oleva profiili ja valitse **Muokkaa**.

![Hiekkalaatikkoprofiili, jossa on kaksi jaettua kansiota.](../images/en/07-sandbox-profil.png){width=13cm}

**Profiilin nimi** – tällä nimellä profiili näkyy yleiskatsauksessa.

**Jaetut kansiot** – tietokoneesi kansiot, jotka näkyvät hiekkalaatikon työpöydällä:

1. **Lisää kansio …** (Add folder …) jakaa kansion.
2. **Lisää asema …** (Add drive …) jakaa kokonaisen aseman, myös USB-aseman tai verkkoaseman. Verkkoasemat liitetään palvelinpolkunsa kautta.
3. **Kirjoitusoikeus** (Write access) – uudet jaetut kansiot ovat aina **vain luku** -tilassa: hiekkalaatikon ohjelmat voivat avata tiedostot, mutta eivät muuttaa tai poistaa niitä. Valitse tämä vain siellä, missä hiekkalaatikon todella täytyy kirjoittaa, esimerkiksi tulosten tallennuskansioon. Isolarium huomauttaa jokaisesta jaetusta kansiosta, jolla on kirjoitusoikeus.

Roskakorikuvakkeella poistat jaetun kansion. Tietokoneesi tiedostot säilyvät tällöin muuttumattomina.

**Asetukset** – **Internet-yhteys** (hiekkalaatikko saa käyttää internetiä ja verkkoa; jaettuja kansioita varten sitä ei tarvita) ja **Muisti (Mt)**.

**Lisäasetukset** – avaa lisää asetuksia:

![Hiekkalaatikkoprofiilin lisäasetukset.](../images/en/08-sandbox-erweitert.png){width=13cm}

| Asetus | Merkitys | Oletus |
|---|---|---|
| **Leikepöytä** | kopioiminen ja liittäminen tietokoneesi ja hiekkalaatikon välillä | käytössä |
| **Tulostin** | tietokoneesi tulostimet hiekkalaatikossa | ei käytössä |
| **Mikrofoni**, **Kamera** | hiekkalaatikon ohjelmat saavat käyttää niitä | ei käytössä |
| **Näytönohjain (vGPU)** | nopeampi, mutta heikommin eristetty | ei käytössä |
| **Komento kirjautumisen jälkeen** | ohjelma, joka suoritetaan automaattisesti käynnistyksen jälkeen. Tiedoston on oltava jaetussa kansiossa, ja se on annettava polulla, joka sillä on *hiekkalaatikossa*. Jos kenttä jätetään tyhjäksi, ensimmäinen jaettu kansio avautuu Resurssienhallinnassa. | tyhjä |

Valintaikkunan alaosassa on **Tarkistuksen tulos** (kuvan numero 2: **Tarkista uudelleen** (Check again)). **Tallenna** tallentaa profiilin, **Tallenna ja käynnistä** käynnistää hiekkalaatikon heti.

## Tarkistus ennen käynnistystä {#the-check-before-starting}

Isolarium tarkistaa profiilin jokaisen muutoksen yhteydessä, kun asema liitetään tai irrotetaan, sekä kymmenen sekunnin välein – ilman että ikkuna jumittuu.

- Tarkistukset, joiden merkintä on **Virhe**, estävät käynnistyksen, esimerkiksi jaettu kansio, jota ei enää ole, irrotettu verkkoasema, palvelin, johon ei saada yhteyttä, enemmän muistia kuin tietokoneessa on tai asetus, jonka ryhmäkäytäntö estää. Jokainen ilmoitus kertoo, miten korjaat virheen.
- Tarkistukset, joiden merkintä on **Varoitus**, sallivat käynnistyksen vahvistuksen jälkeen, esimerkiksi kun jaetulla kansiolla, verkkoasemalla tai USB-asemalla on kirjoitusoikeus.

## Kun hiekkalaatikko on käynnissä {#while-the-sandbox-is-running}

Käynnissä voi olla vain **yksi** hiekkalaatikko kerrallaan. Isolariumin tilarivi näyttää käynnissä olevan hiekkalaatikon ja tarjoaa painikkeet **Pysäytä** ja **Avaa ikkuna**.

> **Huomautus:** Hiekkalaatikon ikkunan sulkeminen ei pysäytä hiekkalaatikkoa – se jatkaa toimintaansa taustalla ja varaa muistia. Pysäytä se valitsemalla tilariviltä **Pysäytä** tai toimintopalkista **Katkaise virta**. Kaikki hiekkalaatikon ohjelmat ja muutokset menetetään; tietokoneesi jaetut kansiot säilyvät.

## Aiemmin luodun profiilin lisääminen {#adding-an-existing-profile}

Jos sinulla on jo `.wsb`-tiedosto (esimerkiksi kollegalta), lisää se valitsemalla **Uusi** › **Hiekkalaatikko** › **Lisää aiemmin luotu profiili (.wsb) …**.

![Aiemmin luotu .wsb-tiedosto tarkistetaan ennen lisäämistä.](../images/en/09-sandbox-hinzufuegen.png){width=12cm}

Isolarium tarkistaa tiedoston ensin: muodon, tuntemattomat merkinnät, jaetut kansiot ja kirjautumiskomennon. Kiinnitä erityistä huomiota jaettuihin kansioihin, joilla on kirjoitusoikeus, sekä kirjautumiskomentoon – molempien pitäisi olla peräisin luotettavasta lähteestä. **Lisää** kopioi tiedoston muuttamattomana Isolariumin profiilikansioon; alkuperäinen säilyy ennallaan.

> **Vinkki:** Ilman Windows Sandboxin uutta versiota (komento `wsb.exe`) Isolarium käynnistää profiilit `.wsb`-tiedoston kautta. Hiekkalaatikon voi silloin pysäyttää vain sen omasta ikkunasta. Ajantasainen Windows 11 sisältää uuden version.
