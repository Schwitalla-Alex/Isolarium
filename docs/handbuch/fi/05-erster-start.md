# Ensimmäinen käynnistys ja oikeudet {#first-start-and-permissions}

Käynnistä Isolarium Käynnistä-valikosta tai työpöydän pikakuvakkeesta.

Windowsissa Hyper-V:tä voivat ohjata vain kaksi käyttäjäryhmää:

- **järjestelmänvalvojat** – silloin Isolariumin täytyy toimia ”järjestelmänvalvojana”, ja käyttäjätilien valvonta kysyy vahvistusta joka käynnistyksellä, tai
- ryhmän **”Hyper-V-järjestelmänvalvojat”** jäsenet – silloin Isolarium käynnistyy aivan tavallisesti ilman kehotetta.

Ryhmä on suositeltu tapa. Helpointa on lisätä tilisi ryhmään asennusohjelmassa (valintaruutu järjestelmän tarkistuksessa, katso luku [Asennus](#installation)) ja kirjautua sen jälkeen kerran ulos Windowsista ja takaisin sisään.

## Ilmoitus ”Ei käyttöoikeutta Hyper-V:hen” {#the-no-permission-for-hyper-v-message}

Jos oikeudet puuttuvat käynnistettäessä, Isolarium näyttää tämän ilmoituksen:

![Ilman Hyper-V-oikeuksia Isolarium kertoo käynnistettäessä, mitä on tehtävä.](../images/en/17-rechte-fenster.png){width=12cm}

Vaihtoehtoja on kolme:

- **Käynnistä uudelleen järjestelmänvalvojana** – Isolarium käynnistyy uudelleen järjestelmänvalvojan oikeuksin; Windows pyytää hyväksyntääsi.
- **Jatka silti** – Isolarium avautuu ilman pääsyä Hyper-V:hen. Hiekkalaatikkoprofiileja ja järjestelmän näköistiedostoja voit silti käyttää; virtuaalikoneita ei näytetä.
- **Lopeta** – Isolarium suljetaan.

> **Suositus:** Jos Isolarium on asennettu vain käyttäjätilillesi (asennusohjelma vaihtoehdolla ”Vain minulle” tai ZIP omassa kansiossa), ilmoitus suosittelee ryhmää järjestelmänvalvojan oikeuksien sijaan. Syy: myös muut ohjelmat voisivat muuttaa ohjelmakansiota ilman järjestelmänvalvojan oikeuksia – järjestelmänvalvojan oikeuksin käynnistettynä tällainen muutos suoritettaisiin täysin oikeuksin. Suorita tässä tapauksessa asennusohjelma uudelleen ja valitse siinä ryhmän valintaruutu. Tai asenna Isolarium asennusohjelmalla vaihtoehdolla **Kaikille käyttäjille**: silloin vain järjestelmänvalvojat voivat muuttaa ohjelmatiedostoja (katso luku [Asennus](#installation)).

> **Vinkki:** Jos sinut on juuri lisätty ryhmään ja ilmoitus tulee silti näkyviin, kirjaudu kerran ulos Windowsista ja takaisin sisään. Vasta silloin jäsenyys tulee voimaan.

Yritysten tietokoneissa ryhmän jäsenistä päättää yleensä IT-osasto.
