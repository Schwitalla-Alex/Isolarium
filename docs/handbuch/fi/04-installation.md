# Asennus {#installation}

Isolariumista on kaksi versiota. Molemmat löytyvät projektin julkaisusivulta:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Tiedosto | Käyttötarkoitus |
|---|---|
| `Isolarium-<Version>-Setup.exe` (myös nimellä `Isolarium-Setup.exe`) | **Asennusohjelma (suositus).** Yksi tiedosto; asentaa Isolariumin käyttäjätilillesi. |
| `Isolarium-<Version>-win-x64.zip` | **Ilman asennusta (siirrettävä).** Pura ja käynnistä. |

Tiedostonimessä on `<Version>`-kohdan tilalla versionumero, esimerkiksi `0.2.3`.

## Latauksen tarkistaminen (suositus) {#verifying-the-download-recommended}

Julkaisusivulla on jokaisen tiedoston vieressä *tarkistussumma* (SHA-256). Sen avulla varmistat, että tiedosto on tullut perille kokonaisena ja muuttumattomana:

1. Avaa ladatun tiedoston sisältävä kansio Resurssienhallinnassa.
2. Napsauta kansion tyhjää kohtaa hiiren kakkospainikkeella ja valitse **Avaa päätteessä**.
3. Kirjoita seuraava komento (oman tiedostosi nimellä) ja paina Enter-näppäintä:

   ```
   Get-FileHash .\Isolarium-0.2.3-Setup.exe -Algorithm SHA256
   ```

4. Vertaa näytettyä pitkää merkkijonoa (*hajautusarvoa*) julkaisusivun tai tiedoston `….sha256` arvoon. Jos ne ovat samat, kaikki on kunnossa.

## Asennusohjelma (Setup) {#installer-setup}

Asennusohjelma **ei tarvitse järjestelmänvalvojan oikeuksia**: Isolarium asennetaan vain käyttäjätilillesi. Se ei muuta virtuaalikoneita, kiintolevyjä, tarkistuspisteitä tai kytkimiä.

![Asennusohjelma alkaa tervetulosivulla ja kielen valinnalla.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Tervetuloa:** Käynnistä `Isolarium-<Version>-Setup.exe`. Asennusohjelma käyttää Windowsin kieltä. Kohdassa **Kieli** voit valita toisen kielen; uudessa asennuksessa se koskee myös Isolariumia. Valitse **Seuraava**.
2. **Järjestelmän tarkistus:** Asennusohjelma näyttää, mitä tietokoneessasi on valmiina: Windows-versio, Hyper-V, Windows Sandbox ja jäsenyys ryhmässä ”Hyper-V-järjestelmänvalvojat”. Tarkistus ei muuta mitään, ja asennus on joka tapauksessa mahdollinen.

   ![Järjestelmän tarkistus näyttää, ovatko Hyper-V ja Windows Sandbox valmiina.](../images/en/16-setup-systempruefung.png){width=13cm}

   Jos tilisi ei vielä ole ryhmän jäsen, asennusohjelma tarjoaa valintaruudun **Lisää tilini ryhmään ”Hyper-V-järjestelmänvalvojat”**. Jos valitset sen, käyttäjätilien valvonta kysyy asennuksen jälkeen kerran vahvistusta. Jäsenyys tulee voimaan vasta, kun olet kirjautunut ulos Windowsista ja takaisin sisään.
3. **Asennuskansio:** Oletus on `%LOCALAPPDATA%\Programs\Isolarium` (kansio käyttäjäprofiilissasi). Se kannattaa pitää.
4. **Vaihtoehdot:** Valitse, luodaanko pikakuvakkeet Käynnistä-valikkoon ja työpöydälle. Yhteenveto näyttää vielä kerran kaiken. Valitse **Asenna**.
5. **Valmis:** Muutaman sekunnin kuluttua Isolarium on asennettu ja näkyy kohdassa **Asetukset** › **Sovellukset** › **Asennetut sovellukset**. Suljet asennusohjelman valitsemalla **Valmis**.

## Päivittäminen uuteen versioon {#updating-to-a-new-version}

Lataa uuden version asennusohjelma ja käynnistä se. Se tunnistaa olemassa olevan asennuksen ja korvaa ohjelmatiedostot. **Asetuksesi ja hiekkalaatikkoprofiilisi säilyvät.** Sulje Isolarium ensin – asennusohjelma huomauttaa, jos se on vielä käynnissä.

## Siirrettävä versio (ZIP) {#portable-version-zip}

1. Lataa `Isolarium-<Version>-win-x64.zip` ja tarkista tarkistussumma kuten edellä.
2. Napsauta ZIP-tiedostoa hiiren kakkospainikkeella ja valitse **Pura kaikki …**. Valitse kansio, esimerkiksi `C:\Tools\Isolarium`.
3. Käynnistä puretussa kansiossa `Isolarium.exe`. Älä käynnistä ohjelmaa suoraan ZIP-tiedoston sisältä.

Asennusohjelma ja ZIP käyttävät samaa tietokansiota. Voit siis milloin tahansa vaihtaa versiosta toiseen menettämättä asetuksia.

## Varoitus ”Windows suojasi tietokonettasi” {#warning-windows-protected-your-pc}

Isolariumia ja asennusohjelmaa ei ole allekirjoitettu digitaalisesti. Siksi Windows saattaa ensimmäisellä käynnistyskerralla näyttää sinisen ilmoituksen **Windows suojasi tietokonettasi** (SmartScreen). Valitse silloin **Lisätietoja** ja sen jälkeen **Suorita silti** – mutta vain, jos tiedoston tarkistussumma vastaa julkaisusivulla olevaa.
