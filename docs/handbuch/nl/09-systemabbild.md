# Systeemimage {#system-image}

Een systeemimage is een kopie van je actieve Windows als virtuele harde schijf (VHDX). Daarvan kun je later een VM maken – bijvoorbeeld om een oude computer met al zijn programma’s te blijven gebruiken nadat hij is afgedankt.

Isolarium gebruikt daarvoor het gratis programma **Disk2vhd** van Microsoft (Sysinternals). Het hoort niet bij Isolarium; ontbreekt het, dan biedt Isolarium aan het te installeren.

> **Belangrijk – lees dit vóór de eerste image:**
>
> - De image bevat **alle gegevens** van deze computer – documenten, opgeslagen wachtwoorden, certificaten – en wel **onversleuteld**. Bescherm het VHDX-bestand daarom goed en geef het niet door.
> - Op een werkcomputer moet je zo’n kopie zo nodig binnen het bedrijf afstemmen (bijvoorbeeld met de IT-afdeling).
> - Een VM uit de image heeft dezelfde computernaam en hetzelfde domeinlidmaatschap als je computer. Hij mag daarom **niet op hetzelfde netwerk** – Isolarium maakt hem zonder netwerk.
> - Open de VHDX vóór de eerste start van de VM niet met een dubbelklik op je computer. Dat koppelt hem als station en kan de opstartconfiguratie wijzigen.

## Image maken {#creating-an-image}

Kies **Nieuw** › **Systeemimage** › **Nieuw maken …**.

![Het dialoogvenster “Systeemimage maken” met de controles vóór de start.](../images/en/10-systemabbild.png){width=13cm}

1. **Doelmap** (Target folder) – kies met **Bladeren …** (Browse …) een map met voldoende vrije ruimte, het best op een ander station of een externe harde schijf. **Bestandsnaam** (File name) is vooraf ingevuld met computernaam en datum.
2. **Controles vooraf** (Checks before starting) – Isolarium controleert of Disk2vhd aanwezig en echt ondertekend is, welke volumes in de image horen, of BitLocker actief is, of de doelmap geschikt is (bestandssysteem, vrije ruimte) en welke rechten nodig zijn. Met **Opnieuw controleren** (Check again) herhaal je de controle, bijvoorbeeld nadat je Disk2vhd hebt geïnstalleerd.

Ontbreekt Disk2vhd, dan heb je drie mogelijkheden: **Disk2vhd installeren (winget)** installeert de “Sysinternals Suite” van Microsoft; **Downloadpagina openen** gaat naar de pagina van Microsoft; met **Pad naar Disk2vhd kiezen …** geef je een al aanwezig bestand op.

Onder **Selecteren in Disk2vhd** toont Isolarium welke volumes je in Disk2vhd moet aanvinken en welke niet. Klik daarna op **Starten** en bevestig de beveiligingsmelding. Na het venster van Gebruikersaccountbeheer wordt Disk2vhd geopend:

1. Vink **Use Vhdx** en **Use Volume Shadow Copy** aan.
2. Vul als **VHD File name** het pad in dat Isolarium toont (knop **Pad kopiëren**).
3. Vink alleen de volumes aan die Isolarium noemt en klik op **Create**.

Isolarium toont intussen een geschatte voortgang; de precieze stand toont Disk2vhd in zijn eigen venster. Afhankelijk van de hoeveelheid gegevens duurt dat van enkele minuten tot uren. De image is volledig wanneer Disk2vhd ten slotte “Completed” meldt.

## VM maken van de image {#creating-a-vm-from-the-image}

Voltooide images verschijnen in het overzicht met het type **Image**. Selecteer er een en klik op **VM maken van image** (of in het dialoogvenster op **VM maken van deze image**). Het dialoogvenster “Nieuwe virtuele machine” wordt geopend met passende standaardwaarden: generatie 2, de VHDX als harde schijf, beveiligd opstarten, TPM en **geen netwerk**.

Een image die je ergens anders hebt gemaakt, neem je met **Nieuw** › **Systeemimage** › **Bestaande image toevoegen …** op in de lijst.

> **Opmerking:** Start de VM uit een image niet, dan is je computer mogelijk nog in de oude BIOS-modus geïnstalleerd. Maak de VM dan met **Generatie 1**.
