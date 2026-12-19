# Usein kysytyt kysymykset {#frequently-asked-questions}

**Maksaako Isolarium jotain?**
Ei. Isolarium on vapaa ohjelmisto Apache-lisenssin 2.0 alaisena ja pysyy maksuttomana – ilman mainoksia ja ilman tilausta.

**Toimiiko Isolarium Windows 11 Homessa?**
Ei. Windows 11 Home ei sisällä Hyper-V:tä eikä Windows Sandboxia. Isolariumin voi kyllä asentaa, mutta se ei voi hallita siellä mitään.

**Tarvitsenko järjestelmänvalvojan oikeudet?**
Asennukseen ”Vain minulle” et; asennus ”Kaikille käyttäjille” pyytää niitä kerran. Virtuaalikoneiden käyttöön tarvitset joko järjestelmänvalvojan oikeudet tai jäsenyyden ryhmässä ”Hyper-V-järjestelmänvalvojat” (suositus). Hiekkalaatikko toimii ilman kumpaakaan.

**Muuttaako Isolarium olemassa olevia virtuaalikoneitani?**
Vain, jos käsket sitä nimenomaisesti, esimerkiksi komennoilla **Käynnistä**, **Käytä tarkistuspistettä** tai **Poista**. Ennen jokaista vaihetta, joka poistaa tai korvaa jotain, Isolarium kysyy vahvistusta.

**Voinko edelleen käyttää Hyper-V-hallintaa?**
Kyllä. Isolarium käsittelee samoja virtuaalikoneita kuin Hyper-V-hallinta. Toisessa ohjelmassa tehdyt muutokset näkyvät toisessa seuraavan päivityksen jälkeen.

**Mitä eroa on virtuaalikoneella ja hiekkalaatikolla?**
Virtuaalikone on pysyvä tietokone: mitä asennat siihen, säilyy. Siinä voi olla mikä tahansa käyttöjärjestelmä. Hiekkalaatikko on aina uusi Windows, joka katoaa jäljettömiin pysäytettäessä – ihanteellinen kertaluonteisiin, riskialttiisiin asioihin.

**Säilyvätkö hiekkalaatikon tiedostoni?**
Vain, jos tallennat ne jaettuun kansioon **kirjoitusoikeudella**. Kaikki muu katoaa, kun hiekkalaatikko pysäytetään.

**Voinko käynnistää kaksi hiekkalaatikkoa samanaikaisesti?**
En, Windows sallii vain yhden hiekkalaatikon kerrallaan.

**Mihin Isolarium tallentaa asetukseni?**
Kansioon `%LOCALAPPDATA%\Isolarium`. Katso luku [Asennuksen poistaminen ja tietokansio](#uninstalling-and-the-data-folder).

**Voinko ottaa Isolariumin mukaan USB-tikulla?**
Siirrettävä versio (ZIP) toimii ilman asennusta. Asetukset ovat kuitenkin aina kunkin tietokoneen käyttäjäprofiilissa.

**Lähettääkö Isolarium tietoja internetiin?**
Ei. Isolarium ei sisällä telemetriaa. Internetiin se ottaa yhteyttä vain, kun itse käynnistät jotain – esimerkiksi **Ilmoita käännösvirheestä** (avaa selaimen) tai Disk2vhd- tai qemu-img-ohjelman asennuksen wingetillä.

**Onko Isolarium saatavilla myös suomeksi?**
Kyllä – Isolarium on saatavilla 25 kielellä, muun muassa suomeksi (käännetty koneellisesti) ja englanniksi (tarkistettu käsin). Kielen voit vaihtaa tilarivin oikeasta alakulmasta (katso luku [Kielet](#languages)).
