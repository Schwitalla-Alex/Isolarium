# Asennus {#installation}

Isolariumista on kaksi versiota. Molemmat löytyvät projektin julkaisusivulta:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Tiedosto | Käyttötarkoitus |
|---|---|
| `Isolarium-<Version>-Setup.exe` (myös nimellä `Isolarium-Setup.exe`) | **Asennusohjelma (suositus).** Yksi tiedosto; asentaa Isolariumin vain käyttäjätilillesi tai kaikille tietokoneen käyttäjille. |
| `Isolarium-<Version>-win-x64.zip` | **Ilman asennusta (siirrettävä).** Pura ja käynnistä. |

Tiedostonimessä on `<Version>`-kohdan tilalla versionumero, esimerkiksi `0.3.0`.

## Latauksen tarkistaminen (suositus) {#verifying-the-download-recommended}

Julkaisusivulla on jokaisen tiedoston vieressä *tarkistussumma* (SHA-256). Sen avulla varmistat, että tiedosto on tullut perille kokonaisena ja muuttumattomana:

1. Avaa ladatun tiedoston sisältävä kansio Resurssienhallinnassa.
2. Napsauta kansion tyhjää kohtaa hiiren kakkospainikkeella ja valitse **Avaa päätteessä**.
3. Kirjoita seuraava komento (oman tiedostosi nimellä) ja paina Enter-näppäintä:

   ```
   Get-FileHash .\Isolarium-0.3.0-Setup.exe -Algorithm SHA256
   ```

4. Vertaa näytettyä pitkää merkkijonoa (*hajautusarvoa*) julkaisusivun tai tiedoston `….sha256` arvoon. Jos ne ovat samat, kaikki on kunnossa.

## Asennusohjelma (Setup) {#installer-setup}

Itse asennusohjelma toimii ilman järjestelmänvalvojan oikeuksia. Se ei muuta virtuaalikoneita, kiintolevyjä, tarkistuspisteitä tai kytkimiä.

![Asennusohjelma alkaa tervetulosivulla ja kielen valinnalla.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Tervetuloa:** Käynnistä `Isolarium-<Version>-Setup.exe`. Asennusohjelma käyttää Windowsin kieltä. Kohdassa **Kieli** voit valita toisen kielen; uudessa asennuksessa se koskee myös Isolariumia. Valitse **Seuraava**.
2. **Järjestelmän tarkistus:** Asennusohjelma näyttää, mitä tietokoneessasi on valmiina: Windows-versio, Hyper-V, Windows Sandbox ja jäsenyys ryhmässä ”Hyper-V-järjestelmänvalvojat”. Tarkistus ei muuta mitään, ja asennus on joka tapauksessa mahdollinen.

   ![Järjestelmän tarkistus näyttää, ovatko Hyper-V ja Windows Sandbox valmiina.](../images/en/16-setup-systempruefung.png){width=13cm}

   Jos tilisi ei vielä ole ryhmän jäsen, asennusohjelma tarjoaa valintaruudun **Lisää tilini ryhmään ”Hyper-V-järjestelmänvalvojat”**. Jos valitset sen, käyttäjätilien valvonta kysyy asennuksen jälkeen kerran vahvistusta. Jäsenyys tulee voimaan vasta, kun olet kirjautunut ulos Windowsista ja takaisin sisään.
3. **Asennustapa ja kansio:** Valitse, kenelle Isolarium asennetaan (katso alla).

   ![Tällä sivulla valitset ”Vain minulle” tai ”Kaikille käyttäjille”.](../images/en/20-setup-installationsart.png){width=13cm}

4. **Vaihtoehdot:** Valitse, luodaanko pikakuvakkeet Käynnistä-valikkoon ja työpöydälle. Yhteenveto näyttää vielä kerran kaiken. Valitse **Asenna**.
5. **Valmis:** Muutaman sekunnin kuluttua Isolarium on asennettu ja näkyy kohdassa **Asetukset** › **Sovellukset** › **Asennetut sovellukset**. Suljet asennusohjelman valitsemalla **Valmis**.

### Vain minulle vai kaikille käyttäjille? {#just-for-me-or-for-all-users}

| Asennustapa | Kansio | Mitä se tarkoittaa |
|-----|------------|--------|
| **Vain minulle** (oletus) | `%LOCALAPPDATA%\Programs\Isolarium` (käyttäjäprofiilissasi, voi muuttaa) | Järjestelmänvalvojan oikeuksia ei tarvita. Isolarium on käytettävissä vain käyttäjätililläsi. |
| **Kaikille käyttäjille** | `C:\Program Files\Isolarium` (kiinteä) | Isolarium on käytettävissä kaikilla tietokoneen käyttäjätileillä. Vain järjestelmänvalvojat voivat muuttaa ohjelmatiedostoja. Windows pyytää asennuksen aikana kerran järjestelmänvalvojan oikeuksia. |

**Kaikille käyttäjille** on turvallisempi valinta, jos Isolariumia on tarkoitus käyttää silloin tällöin järjestelmänvalvojan oikeuksin: käyttäjäprofiilissasi olevaa kansiota voisivat muuttaa myös muut ohjelmat ilman järjestelmänvalvojan oikeuksia (katso luku [Ensimmäinen käynnistys ja oikeudet](#first-start-and-permissions)).

Kun valitset **Kaikille käyttäjille** (ja kun tilisi lisätään ryhmään), käyttäjätilien valvonnan kehote mainitsee Microsoftin ohjelman **Windows PowerShell**. Tämä on tarkoituksellista: Windows PowerShell kopioi asennusohjelman ensin kansioon, jota vain järjestelmänvalvojat voivat muuttaa, ja käynnistää sen vasta siellä järjestelmänvalvojan oikeuksin. Näin mitään Lataukset-kansiosi tiedostoa ei voida ladata järjestelmänvalvojan oikeuksin. Sitä ennen se tarkistaa, että kopio vastaa täsmälleen käynnistämääsi asennusohjelmaa; jos tiedostoa on sillä välin muutettu, se keskeyttää asentamatta mitään. Yhteenveto, joka näkyy ennen kuin valitset **Asenna**, mainitsee tästä kehotteesta.

Jos Isolarium on jo asennettu **vain sinulle** ja valitset **Kaikille käyttäjille**, asennusohjelma tarjoaa aiemman asennuksen poistamista. Asetuksesi ja hiekkalaatikkoprofiilisi säilyvät. Jos säilytät molemmat, oman asennuksesi nimi Käynnistä-valikossa on ”Isolarium (vain minulle)”.

## Päivittäminen uuteen versioon {#updating-to-a-new-version}

Lataa uuden version asennusohjelma ja käynnistä se. Se tunnistaa olemassa olevan asennuksen ja sen asennustavan ja korvaa ohjelmatiedostot samassa kansiossa. **Asetuksesi ja hiekkalaatikkoprofiilisi säilyvät.**

Asennusohjelma purkaa uuden version ensin kokonaan ja vaihtaa tiedostot vasta sitten. Jos jokin menee vikaan, aiempi versio on taas käytössä muuttumattomana.

Sulje Isolarium ensin. Jos Isolarium on vielä käynnissä – myös toisella sisäänkirjautuneella käyttäjätilillä –, asennusohjelma ei muuta mitään ja kertoo syyn.

## Siirrettävä versio (ZIP) {#portable-version-zip}

1. Lataa `Isolarium-<Version>-win-x64.zip` ja tarkista tarkistussumma kuten edellä.
2. Napsauta ZIP-tiedostoa hiiren kakkospainikkeella ja valitse **Pura kaikki …**. Valitse kansio, esimerkiksi `C:\Tools\Isolarium`.
3. Käynnistä puretussa kansiossa `Isolarium.exe`. Älä käynnistä ohjelmaa suoraan ZIP-tiedoston sisältä.

Asennusohjelma ja ZIP käyttävät samaa tietokansiota. Voit siis milloin tahansa vaihtaa versiosta toiseen menettämättä asetuksia.

## Varoitus ”Windows suojasi tietokonettasi” {#warning-windows-protected-your-pc}

Isolariumia ja asennusohjelmaa ei ole allekirjoitettu digitaalisesti. Siksi Windows saattaa ensimmäisellä käynnistyskerralla näyttää sinisen ilmoituksen **Windows suojasi tietokonettasi** (SmartScreen). Valitse silloin **Lisätietoja** ja sen jälkeen **Suorita silti** – mutta vain, jos tiedoston tarkistussumma vastaa julkaisusivulla olevaa.

## Hiljainen asennus (järjestelmänvalvojille) {#silent-installation-for-administrators}

Ohjelmistojen jakelua ja komentosarjoja varten asennusohjelma asentaa myös ilman ikkunaa. Tulos ilmoitetaan paluukoodina.

```
Isolarium-Setup.exe --silent [--all-users] [--no-start-menu-shortcut] [--no-desktop-shortcut] [--language fi] [--log C:\Path\setup.log]
```

| Valitsin | Vaikutus |
|---|---|
| `--silent` | Asentaa tai päivittää ilman ikkunaa. Ilman muita valitsimia: vain sille tilille, joka suorittaa komennon. |
| `--all-users` | Kaikille käyttäjille kansioon `C:\Program Files\Isolarium`. Komennon on tällöin jo suoritettava järjestelmänvalvojan oikeuksin (esimerkiksi SYSTEM-tilinä ohjelmistojen jakelussa); ilman ikkunaa käyttäjätilien valvonnan kehotetta ei tule. |
| `--no-start-menu-shortcut` | Ei pikakuvaketta Käynnistä-valikkoon. |
| `--no-desktop-shortcut` | Ei pikakuvaketta työpöydälle. |
| `--language <code>` | Lokin ja pikakuvakkeiden kieli, esimerkiksi `fi` tai `en`. Jos komennon suorittavalla tilillä ei vielä ole asetuksia, Isolarium käynnistyy siellä myös tällä kielellä. Ilman valitsinta käytetään Windowsin kieltä. |
| `--log <file>` | Kirjoittaa tuloksen ja ilmoituksen tähän tiedostoon. |

Asennuksen poisto onnistuu yhtä lailla hiljaisesti, ohjelmakansiossa olevalla asennuksen poisto-ohjelmalla:

```
"C:\Program Files\Isolarium\Isolarium.Setup.exe" --uninstall --silent --all-users [--log C:\Path\uninstall.log]
```

Ilman valitsinta `--all-users` komento poistaa komennon suorittavan tilin ”vain minulle” -asennuksen. Hiljainen asennuksen poisto ei koskaan poista käyttäjien tietoja.

**Paluukoodit:**

| Koodi | Merkitys |
|---|---|
| `0` | Onnistui. |
| `10` | Isolarium on vielä käynnissä (komennon suorittavalla tilillä). Mitään ei muutettu. |
| `11` | Isolarium on vielä käynnissä toisella sisäänkirjautuneella käyttäjätilillä. Mitään ei muutettu. |
| `12` | Asennusta ei löytynyt (asennuksen poisto). |
| `13` | Asennuspaketti puuttuu tai on vioittunut – esimerkiksi asennusohjelman sijaan käynnistettiin asennuksen poisto-ohjelma. |
| `14` | Asennuskansioon ei ole kirjoitusoikeutta. |
| `15` | Asennuskansiota ei voi käyttää (esimerkiksi vieras kansio, joka ei ole tyhjä). |
| `16` | Asennustiedostoa muutettiin käyttäjätilien valvonnan kehotteen aikana; turvallisuussyistä mitään ei asennettu (vain ikkunan kanssa). |
| `87` | Tuntemattomia tai virheellisiä valitsimia. |
| `740` | ”Kaikille käyttäjille” ilman järjestelmänvalvojan oikeuksia. |
| `1223` | Käyttäjätilien valvonnan kehote hylättiin (vain ikkunan kanssa). |
| `1603` | Muu virhe; lisätietoja lokissa (`--log`). |
| `1618` | Toinen Isolariumin asennusohjelma on jo käynnissä. |

> **Suojaus:** Käynnistä hiljainen asennus kaikille käyttäjille vain kansiosta, jota ainoastaan järjestelmänvalvojat voivat muuttaa – ei käyttäjän Lataukset-kansiosta. Muuten sinne sijoitettu vieras DLL-tiedosto voitaisiin ladata järjestelmänvalvojan oikeuksin. Ohjelmistojen jakelujärjestelmät, jotka toimivat SYSTEM-tilinä, täyttävät tämän yleensä jo valmiiksi.
