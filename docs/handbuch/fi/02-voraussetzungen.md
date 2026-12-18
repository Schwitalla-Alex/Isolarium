# Järjestelmävaatimukset {#system-requirements}

| Vaatimus | Selitys |
|---|---|
| Windows 11 **Pro**, **Enterprise** tai **Education**, 64-bittinen | Windows 11 **Home** ei sisällä Hyper-V:tä eikä Windows Sandboxia. Isolariumin voi asentaa siihen, mutta siitä on hyötyä vasta päivityksen jälkeen. |
| **Hyper-V** käytössä | virtuaalikoneita, tarkistuspisteitä, siirtoa ja tuontia varten |
| **Windows Sandbox** käytössä | hiekkalaatikkoprofiileja varten; mieluiten uusi versio, jossa on komento `wsb.exe` ja joka sisältyy ajantasaiseen Windows 11:een |
| Järjestelmänvalvojan oikeudet **tai** jäsenyys ryhmässä **”Hyper-V-järjestelmänvalvojat”** | Ryhmää suositellaan: silloin Isolarium käynnistyy ilman käyttäjätilien valvonnan kehotetta (katso luku [Ensimmäinen käynnistys ja oikeudet](#first-start-and-permissions)). |
| Muisti ja levytila | Jokainen virtuaalikone ja hiekkalaatikko tarvitsee omaa muistia (Windows 11 vieraana vähintään 4 Gt) ja tilaa virtuaalisille kiintolevyilleen. |

.NETiä **ei** tarvitse asentaa – kaikki, mitä Isolarium tarvitsee, sisältyy latauspakettiin.

## Hyper-V:n ja Windows Sandboxin ottaminen käyttöön {#turning-on-hyper-v-and-windows-sandbox}

Isolariumin asennusohjelman järjestelmän tarkistus näyttää, ovatko Hyper-V ja Windows Sandbox jo käytössä (katso luku [Asennus](#installation)). Jos jotain puuttuu, ota se käyttöön näin:

1. Avaa Käynnistä-valikko ja kirjoita **Ota Windowsin ominaisuuksia käyttöön tai poista niitä käytöstä**.
2. Valitse **Hyper-V** (kaikkine alakohtineen) ja/tai **Windows Sandbox**.
3. Valitse **OK** ja käynnistä tietokone uudelleen, jos Windows pyytää sitä.

> **Huomautus:** Hyper-V tarvitsee suorittimen virtualisointitoiminnon, joka on otettava käyttöön tietokoneen BIOSissa tai UEFI:ssä (Intelillä ”VT-x”, AMD:llä ”SVM” tai ”AMD-V”). Useimmissa uudemmissa tietokoneissa se on jo käytössä. Jos Windows ei tarjoa Hyper-V:tä, apua saat tietokoneesi käyttöoppaasta tai IT-osastoltasi.

Yritysten tietokoneissa ryhmäkäytännöt voivat estää Hyper-V:n tai hiekkalaatikon. Isolarium näyttää silloin huomautuksen; asetusta voi muuttaa vain IT-osastosi.
