# Sanasto {#glossary}

**Näköistiedosto (järjestelmän näköistiedosto)**
: Kopio käynnissä olevasta Windowsista virtuaalisena kiintolevynä (VHDX), luotu Disk2vhd-ohjelmalla. Siitä voi luoda virtuaalikoneen.

**Tarkistuspiste**
: Virtuaalikoneen tallennettu tila, johon voit myöhemmin palata – kuin palautuspiste. Ei korvaa varmuuskopiota.

**Default Switch**
: Virtuaalikytkin, jonka Windows luo automaattisesti Hyper-V:n kanssa. Sen kautta virtuaalikoneet pääsevät internetiin tietokoneesi yhteyden kautta.

**Disk2vhd**
: Microsoftin (Sysinternals) maksuton ohjelma, joka kopioi käynnissä olevan Windowsin VHDX-tiedostoon.

**Vienti (Hyper-V-vienti)**
: Virtuaalikoneen varmuuskopio kiintolevyineen ja tarkistuspisteineen kansiossa, luotu Hyper-V-hallinnan komennolla ”Vie”.

**Jaettu kansio**
: Tietokoneesi kansio tai asema, jonka hiekkalaatikko saa nähdä. Oletuksena vain luku -tilassa.

**Vieraskäyttöjärjestelmä**
: Käyttöjärjestelmä, joka toimii virtuaalikoneessa – erotuksena omasta Windowsistasi, *isännästä*.

**Sukupolvi**
: Hyper-V-virtuaalikoneen rakennetyyppi. Sukupolvi 2 (UEFI) kaikille nykyisille järjestelmille, sukupolvi 1 (BIOS) vain hyvin vanhoille. Sitä ei voi muuttaa luomisen jälkeen.

**Hyper-V**
: Windows 11 Pro-, Enterprise- ja Education-versioihin sisäänrakennettu virtuaalikonetekniikka.

**Hyper-V-järjestelmänvalvojat**
: Windowsin käyttäjäryhmä. Sen jäsenet saavat ohjata Hyper-V:tä olematta järjestelmänvalvojia.

**ISO-tiedosto**
: Asennus-DVD:n näköistiedosto, esimerkiksi Windowsista tai Linuxista. Toimii virtuaalikoneen asennusmediana.

**Profiili (hiekkalaatikkoprofiili)**
: Hiekkalaatikon tallennetut asetukset `.wsb`-tiedostona.

**qemu-img**
: Vapaan QEMU-ohjelman työkalu, joka muuntaa VirtualBoxin ja VMwaren kiintolevyjä.

**Hiekkalaatikko (Windows Sandbox)**
: Uusi, eristetty Windows, joka katoaa jäljettömiin pysäytettäessä.

**Suojattu käynnistys (Secure Boot)**
: Suojaus, joka sallii virtuaalikoneen käynnistyksessä vain allekirjoitetut käynnistysohjelmat.

**SmartScreen**
: Windowsin suojaustoiminto, joka varoittaa tuntemattomista, allekirjoittamattomista ohjelmista.

**Kytkin (virtuaalikytkin)**
: Hyper-V:n virtuaalinen verkkokeskitin, jonka kautta virtuaalikoneet pääsevät verkkoon.

**TPM (virtuaalinen TPM)**
: Suojauspiiri, jota Windows 11 edellyttää. Hyper-V tarjoaa sen virtuaalikoneelle virtuaalisena.

**UAC (käyttäjätilien valvonta)**
: Windowsin kehote ennen kuin ohjelma käynnistyy järjestelmänvalvojan oikeuksin.

**Siirto (VirtualBoxista tai VMwaresta)**
: Virtuaalikoneen tuominen VirtualBoxista tai VMwaresta Hyper-V:hen: Isolarium muuntaa sen kiintolevyt qemu-img-työkalulla VHDX-muotoon ja luo uuden virtuaalikoneen luetuilla arvoilla. Lähdettä vain luetaan.

**VHDX**
: Hyper-V:n virtuaalisten kiintolevyjen tiedostomuoto. *Dynaamisesti laajeneva* VHDX vie vain niin paljon tilaa kuin sen sisältö.

**VM (virtuaalikone)**
: Kokonainen tietokone, joka toimii ohjelmana tietokoneessasi.

**winget**
: Windowsin paketinhallinta, jolla Isolarium asentaa pyynnöstä Disk2vhd- tai qemu-img-ohjelman.

**.wsb-tiedosto**
: Windows Sandboxin määritystiedosto. Kaksoisnapsautus käynnistää hiekkalaatikon näillä asetuksilla.
