# Virtuaalikoneiden siirtäminen VirtualBoxista tai VMwaresta {#migrating-vms-from-virtualbox-or-vmware}

**VirtualBoxin** tai **VMwaren** virtuaalikoneita voi käyttää edelleen Hyper-V:ssä. Isolarium lukee tätä varten virtuaalikoneen asetukset, muuntaa sen kiintolevyt VHDX-tiedostoiksi ja luo sopivan Hyper-V-virtuaalikoneen. **Lähdetiedostoja vain luetaan, niitä ei koskaan muuteta.**

Tuettuja ovat tiedostot `.vbox` (VirtualBox), `.vmx` (VMware), `.ovf` ja `.ova` (molempien ohjelmien vientimuoto) sekä yksittäiset kiintolevyt muodoissa `.vdi`, `.vmdk` ja `.vhd`.

Valitse **Uusi** › **Virtuaalikone** › **Siirrä VirtualBoxista/VMwaresta …** ja sen jälkeen virtuaalikoneen tiedosto.

![VMware-virtuaalikoneen siirto: luetut arvot, uusi virtuaalikone ja tarkistukset.](../images/en/12-uebernahme.png){width=13cm}

**Lähde** – Isolarium näyttää, mitä se luki tiedostosta: muistin, suorittimet, laiteohjelmiston (BIOS tai UEFI), vieraskäyttöjärjestelmän ja kiintolevyt.

**Uusi VM** – uuden virtuaalikoneen nimi (se määrää myös VHDX-tiedostojen nimet), **VHDX-tiedostojen kohdekansio** ja **Sukupolvi**. Isolarium ehdottaa sukupolvea lähteen laiteohjelmiston mukaan.

**Tarkistukset ennen aloittamista** – Isolarium tarkistaa muun muassa, onko lähdevirtuaalikone vielä käynnissä, onko sillä tilannevedoksia (siirretään vain nykyinen tila), onko vapaata tilaa riittävästi ja pitäisikö vanhan ohjelman vierasohjelmistolaajennukset poistaa.

**Muunna ja luo VM …** -painikkeella Isolarium muuntaa kiintolevyt dynaamisesti laajeneviksi VHDX-tiedostoiksi. Sen jälkeen avautuu valintaikkuna ”Uusi virtuaalikone” siirretyin arvoin. Verkko on tällöin tarkoituksella pois käytöstä; valitse tarvittaessa kytkin.

> **Huomautus:** `.vdi`- ja `.vmdk`-kiintolevyjä varten Isolarium tarvitsee **qemu-img**-työkalun vapaasta QEMU-ohjelmasta. Se ei kuulu Isolariumiin; jos se puuttuu, Isolarium tarjoutuu asentamaan sen wingetillä.

> **Vinkki:** Poista vanhasta virtuaalikoneesta ensin ”VirtualBox Guest Additions” tai ”VMware Tools”. Hyper-V:ssä niitä ei tarvita, ja ne voivat häiritä ensimmäistä käynnistystä.
