# Vianmääritys {#troubleshooting}

## Virheilmoitusten lukeminen {#reading-error-messages}

Jos jokin menee pieleen, Isolarium näyttää ilmoituksen, joka selittää syyn ymmärrettävästi ja kertoo, mitä voit tehdä. **Näytä tiedot** näyttää lisäksi teknisen tekstin ja sopivat merkinnät Hyper-V:n tapahtumalokista. **Kopioi** vie kaiken leikepöydälle – kätevää, kun haet apua tai ilmoitat virheestä.

Odottamattomat virheet Isolarium kirjoittaa lisäksi lokitiedostoon kansiossa `%LOCALAPPDATA%\Isolarium\Logs`.

## Yleisiä ongelmia ja ratkaisuja {#common-problems-and-solutions}

| Ongelma | Syy ja ratkaisu |
|---|---|
| Käynnistettäessä näkyy ”Ei käyttöoikeutta Hyper-V:hen”. | Tilisi ei ole järjestelmänvalvoja eikä ryhmän ”Hyper-V-järjestelmänvalvojat” jäsen – tai jäsenyys ei ole vielä voimassa. Kirjaudu kerran ulos Windowsista ja takaisin sisään. Katso luku [Ensimmäinen käynnistys ja oikeudet](#first-start-and-permissions). |
| Yleiskatsauksessa ei näy virtuaalikoneita. | Hyper-V ei ole käytössä, tai Isolarium toimii ilman tarvittavia oikeuksia (”Jatka silti”). Tarkista tilarivin vasen alakulma ja luku [Järjestelmävaatimukset](#system-requirements). |
| Virtuaalikone ei käynnisty: ”muisti ei riitä”. | Pienennä virtuaalikoneen muistia, pysäytä muita virtuaalikoneita tai hiekkalaatikko tai sulje paljon muistia käyttäviä ohjelmia. |
| Virtuaalikone käynnistyy, mutta näyttää vain ”No operating system was loaded” tai ei käynnisty käyttöjärjestelmään. | Asennusmediaa ei ole asetettu, tai suojattu käynnistys ei sovi vieraskäyttöjärjestelmään. Valitse Linuxille malli ”Microsoft UEFI Certificate Authority” tai poista suojattu käynnistys käytöstä. |
| Windows 11:tä ei voi asentaa virtuaalikoneeseen (”Tämä tietokone ei tällä hetkellä täytä Windows 11:n järjestelmävaatimuksia”). | Virtuaalikone tarvitsee sukupolven 2, suojatun käynnistyksen, virtuaalisen TPM:n ja vähintään 4 Gt muistia. Helpointa on luoda se valitsemalla **Windows 11 -oletukset**. |
| Virtuaalikoneella ei ole internet-yhteyttä. | Sille ei ole määritetty kytkintä. Valitse Hyper-V-hallinnassa tai luotaessa kohdassa **Verkko** ”Default Switch”. |
| Hiekkalaatikko ei käynnisty, profiili näyttää virheen. | Lue profiilin tarkistuksen tulos: yleensä jaettu kansio puuttuu, verkkoasema on irrotettu tai muistia on asetettu liikaa. Korjaa virhe ja valitse **Tarkista uudelleen**. |
| ”Hiekkalaatikko on jo käynnissä … – pysäytä se ensin.” | Windows sallii vain yhden hiekkalaatikon kerrallaan. Pysäytä käynnissä oleva valitsemalla tilariviltä **Pysäytä**. |
| Hiekkalaatikon ikkuna on suljettu, mutta tietokone pysyy hitaana. | Hiekkalaatikko jatkaa toimintaansa taustalla. Pysäytä se valitsemalla tilariviltä **Pysäytä**. |
| Järjestelmän näköistiedosto: ”Disk2vhd käytettävissä – Virhe”. | Disk2vhd-ohjelmaa ei ole asennettu. Valitse **Asenna Disk2vhd (winget)** ja sen jälkeen **Tarkista uudelleen**. |
| Siirto: `.vdi`- tai `.vmdk`-tiedostoa ei voi muuntaa. | qemu-img-työkalu puuttuu. Isolarium tarjoutuu asentamaan sen; valitse sen jälkeen **Tarkista uudelleen**. |
| Windows ilmoittaa käynnistettäessä ”Windows suojasi tietokonettasi”. | Isolariumia ei ole allekirjoitettu digitaalisesti. Katso luku [Asennus](#installation), SmartScreen-varoitusta käsittelevä osio. |

## Virheestä ilmoittaminen {#reporting-a-problem}

Jos mikään näistä ei auta, ilmoita virheestä projektin GitHub-sivun *Issues*-osiossa (katso luku [Käyttöoikeus, tietosuoja ja yhteystiedot](#license-privacy-and-contact)). Hyödyllisiä tietoja ovat:

- versio kohdasta **Ohje** › **Tietoja Isolariumista**,
- mitä teit ja mitä tapahtui sen sijaan,
- virheilmoituksen teksti (painike **Kopioi**).

> **Huomautus:** Virheilmoitukset ja lokit voivat sisältää käyttäjä-, tietokone- tai kansionimiä. Tarkista teksti ennen julkaisemista ja korvaa henkilötiedot. Kuvakaappauksia varten voit käynnistää Isolariumin valitsimella `--screenshot`; silloin se korvaa nämä tiedot itse paikkamerkeillä.
