# Asennuksen poistaminen ja tietokansio {#uninstalling-and-the-data-folder}

## Isolariumin asennuksen poistaminen {#uninstalling-isolarium}

Jos asensit Isolariumin asennusohjelmalla, poistat sen kuten minkä tahansa muun ohjelman:

1. Avaa **Asetukset** › **Sovellukset** › **Asennetut sovellukset**.
2. Valitse kohdan **Isolarium** kolme pistettä ja valitse **Poista asennus**.

![Asennuksen poisto kysyy, poistetaanko myös Isolariumin tiedot.](../images/en/18-deinstallation.png){width=13cm}

Tietokansiossa olevat tietosi säilyvät, ellet valitse kohtaa **Poista myös Isolariumin tiedot** ja vahvista toisen kerran.

Jos Isolarium on asennettu **kaikille käyttäjille**, Windows pyytää asennuksen poiston yhteydessä järjestelmänvalvojan oikeuksia. Isolarium poistuu silloin kaikilta käyttäjätileiltä. Valintaruudun avulla poistetaan vain omat tietosi; muiden käyttäjien tiedot säilyvät. Jos Isolarium on vielä käynnissä – myös toisella sisäänkirjautuneella käyttäjätilillä –, asennuksen poisto ei muuta mitään ja kertoo syyn.

> **Huomautus:** Silloinkaan asennuksen poisto ei **koskaan** poista virtuaalisia kiintolevyjä ja virtuaalikoneiden tiedostoja (`.vhdx`, `.vhd`, `.avhdx`, `.vmcx` …) eikä muuta mitään Hyper-V:ssä. Virtuaalikoneesi, tarkistuspisteesi, kytkimesi ja järjestelmän näköistiedostosi säilyvät ennallaan. Myös jäsenyys ryhmässä ”Hyper-V-järjestelmänvalvojat” säilyy.

Siirrettävän version (ZIP) poistat poistamalla sen kansion – ja halutessasi tietokansion.

## Tietokansio {#the-data-folder}

Isolarium tallentaa kaikki asetuksesi kansioon

`%LOCALAPPDATA%\Isolarium`

Avaat sen kirjoittamalla tämän rivin Resurssienhallinnan osoiteriville. Kansiossa ovat:

| Tiedosto tai kansio | Sisältö |
|---|---|
| `Sandbox\Profile` | hiekkalaatikkoprofiilisi `.wsb`-tiedostoina |
| `einstellungen.json` | valittu kieli |
| `systemabbilder.json` | yleiskatsauksen järjestelmän näköistiedostojen luettelo (itse näköistiedostot ovat siellä, minne loit ne) |
| `systemabbild.json`, `uebernahme.json` | valintaikkunoiden viimeksi käytetyt asetukset |
| `Logs` | lokit vianmääritystä varten |

Väliaikaiset tiedostot ovat kansiossa `%TEMP%\Isolarium`. Asennuksen ohjelmatiedostot ovat tästä erillään kansiossa `%LOCALAPPDATA%\Programs\Isolarium` (vain minulle) tai `C:\Program Files\Isolarium` (kaikille käyttäjille). Jokaisella käyttäjätilillä on oma tietokansionsa.

> **Vinkki:** Poista tietokansio, jos haluat palauttaa Isolariumin alkutilaan. Varmuuskopioi ensin kansio `Sandbox\Profile`, jos haluat säilyttää profiilisi.
