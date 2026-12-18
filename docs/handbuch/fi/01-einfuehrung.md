# Mikä Isolarium on? {#what-is-isolarium}

Isolarium on maksuton Windows 11 -ohjelma, jolla voit käyttää helposti kahta Windowsin sisäänrakennettua toimintoa:

- **Hyper-V** – sen avulla tietokoneessasi toimii kokonaisia *virtuaalikoneita* (lyhyesti VM), eli toinen (kolmas, neljäs …) tietokone ikkunassa. Virtuaalikone sopii toisen käyttöjärjestelmän kokeilemiseen, ohjelmien testaamiseen tai eristettyyn työympäristöön, joka säilyy.
- **Windows Sandbox** – uusi, tyhjä Windows-ympäristö, joka katoaa jäljettömiin, kun se suljetaan. Ihanteellinen tuntemattoman tiedoston tai ohjelman avaamiseen turvallisesti.

Molemmat toiminnot kuuluvat Windowsiin, mutta ilman apuvälineitä niitä voi käyttää vain hieman sekavan Hyper-V-hallinnan tai PowerShell-komentojen kautta. Isolarium kokoaa kaiken **yhteen ikkunaan** ja kertoo jokaisessa vaiheessa, mitä tapahtuu. Et tarvitse **PowerShell-osaamista**.

Mitä Isolarium osaa:

- luoda, käynnistää, sammuttaa, yhdistää ja poistaa virtuaalikoneita,
- luoda virtuaalikoneen *tarkistuspisteitä* (palautuspisteitä), palauttaa niitä ja poistaa niitä,
- luoda Windows Sandboxin profiileja – jaetuilla kansioilla, internet-yhteydellä ja muilla asetuksilla,
- siirtää virtuaalikoneita **VirtualBoxista** tai **VMwaresta** ja tuoda olemassa olevia **Hyper-V-vientejä**,
- tehdä **järjestelmän näköistiedosto** -toiminnolla kopion käynnissä olevasta Windowsista; kopio toimii myöhemmin virtuaalikoneena.

> **Huomautus:** Isolarium ei muuta virtuaalikoneitasi, kiintolevyjäsi tai asetuksiasi, ellet vahvista sitä nimenomaisesti. Ennen jokaista vaihetta, joka poistaa tai korvaa jotain, ohjelma kysyy vahvistusta.

## Tietoja tästä käyttöoppaasta {#about-this-manual}

Tämä käyttöopas kuvaa Isolariumin nimiösivulla mainitun version. Kuvissa näkyy englanninkielinen käyttöliittymä vaaleassa teemassa (suomenkielisiä kuvia ei vielä ole); kuvien punaiset numerot auttavat yhdistämään elementit tekstin kuvauksiin. **TEST-**-alkuiset nimet ovat esimerkkejä; omilla merkinnöilläsi on eri nimet. Henkilötiedot on korvattu kuvissa paikkamerkeillä: ”User” käyttäjänimen ja ”PC01” tietokoneen nimen tilalla.

Tämän käyttöoppaan merkintätavat:

- **Lihavoituina** ovat painikkeet, valikkokohdat ja kentät sellaisina kuin ne Isolariumissa nimetään, esimerkiksi **Uusi** › **Hiekkalaatikko**.
- Merkki › erottaa valikon vaiheet.
- `Tasalevyinen fontti` merkitsee tiedosto- ja kansionimiä sekä syötteitä.
- **Huomautus**- tai **Vinkki**-laatikot sisältävät tärkeitä lisätietoja.

Termit, kuten *VHDX*, *tarkistuspiste* tai *kytkin*, selitetään lopun [sanastossa](#glossary).
