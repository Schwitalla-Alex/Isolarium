# Virtuele machines {#virtual-machines}

Een virtuele machine (VM) is een volledige computer die als programma op je computer draait. Hij heeft eigen geheugen, eigen processors en een eigen harde schijf – een *VHDX-bestand* op je echte harde schijf. Wat er in de VM gebeurt, blijft in de VM.

## Nieuwe VM maken {#creating-a-new-vm}

Kies **Nieuw** › **Virtuele machine** › **Nieuw maken …**. Het dialoogvenster **Nieuwe virtuele machine** wordt geopend.

![Het dialoogvenster “Nieuwe virtuele machine” na een klik op “Standaardwaarden Windows 11”.](../images/en/04-neue-vm.png){width=13cm}

1. **Naam** (Name) – een naam voor de VM, bijvoorbeeld “Windows 11 Test”. Hij verschijnt in het overzicht en in Hyper-V-beheer.
2. **Standaardwaarden Windows 11** (Windows 11 defaults) – stelt met één klik alle waarden in die Windows 11 als gast nodig heeft: generatie 2, 4 GB geheugen, 2 processors, harde schijf van 64 GB, beveiligd opstarten en virtuele TPM. Het netwerk blijft bewust uit, zodat de VM niet onbedoeld op het netwerk komt.
3. **VM maken** (Create VM) – maakt de VM. De knop is pas actief als alle gegevens kloppen.

De overige secties van het dialoogvenster:

| Sectie | Betekenis |
|---|---|
| **Locatie** | Waar Hyper-V de bestanden van de VM opslaat. **Standaard** neemt de map uit de Hyper-V-instellingen over. Isolarium controleert meteen of je account daar mag schrijven. |
| **Generatie** | **Generatie 2 (UEFI, aanbevolen)** voor alle actuele systemen; **Generatie 1** alleen voor zeer oude besturingssystemen. De generatie kan later niet meer worden gewijzigd. |
| **Geheugen en processor** | Opstartgeheugen in MB en aantal processors. Met **Dynamisch geheugen gebruiken** geeft de VM ongebruikt geheugen terug aan de computer. |
| **Harde schijf** | een nieuwe VHDX maken (die pas groeit met de inhoud), een bestaande gebruiken of voorlopig geen |
| **Controlepunten** | **Automatische controlepunten** maakt bij elke start een controlepunt (standaard: uit). |
| **Netwerk en installatie** | de virtuele *switch* voor het netwerk en het **Installatiemedium**, meestal een ISO-bestand van Windows of Linux |
| **Beveiliging** | **Beveiligd opstarten** met de sjabloon “Microsoft Windows” of – voor veel Linux-systemen – “Microsoft UEFI Certificate Authority”, plus de **Virtuele TPM** (vereist voor Windows 11) |

Onjuiste invoer markeert Isolarium meteen, met uitleg over wat je moet wijzigen.

> **Tip:** Voor netwerk in de VM kies je onder **Netwerk** de “Default Switch”. Daarmee komt de VM via je computer op internet, zonder zichtbaar te zijn in het bedrijfsnetwerk.

## VM starten, verbinden en stoppen {#starting-connecting-to-and-stopping-a-vm}

Selecteer de VM in de lijst. De werkbalk biedt dan:

| Knop | Werking |
|---|---|
| **Starten** | schakelt de VM in |
| **Afsluiten** | sluit het besturingssysteem in de VM netjes af (zoals “Start” › “Afsluiten”) |
| **Uitschakelen** | schakelt de VM meteen uit – alsof je de stekker eruit trekt. Niet-opgeslagen gegevens in de VM gaan verloren; Isolarium vraagt daarom om bevestiging. |
| **Onderbreken** / **Hervatten** | bevriest de VM of laat hem verder draaien |
| **Verbinden** | opent het venster van de VM (scherm, toetsenbord, muis) |
| **Verwijderen** | verwijdert de VM (zie hieronder) |

Dubbelklikken op een VM opent ook het venster ervan.

## Controlepunten {#checkpoints}

Een *controlepunt* legt de toestand van een VM vast – zoals een herstelpunt. Vóór een update of een experiment maak je er een; gaat er iets mis, dan keer je ernaar terug.

De controlepunten van de geselecteerde VM verschijnen rechts onder **Controlepunten** als boomstructuur (zie de afbeelding van het overzicht). De aanduiding “De huidige status van de VM is hierop gebaseerd” laat zien vanaf welk controlepunt de VM op dit moment verder draait.

- **Maken** – maakt een nieuw controlepunt; Isolarium vraagt om een naam.
- **Toepassen** – zet de VM terug naar het geselecteerde controlepunt. Alle wijzigingen sinds het laatste controlepunt gaan daarbij verloren. Maak eerst een nieuw controlepunt als je de huidige status wilt behouden.
- **Verwijderen** – verwijdert het geselecteerde controlepunt. De huidige toestand van de VM blijft behouden, maar je kunt niet meer naar dit controlepunt terugkeren.

> **Opmerking:** Controlepunten zijn geen vervanging voor een back-up. Ze staan naast de harde schijf van de VM en gaan samen met die schijf verloren.

## VM verwijderen {#deleting-a-vm}

Selecteer de VM en klik in de werkbalk op **Verwijderen**.

![Vóór het verwijderen vraagt Isolarium om bevestiging; zonder vinkje blijven de harde schijven behouden.](../images/en/05-vm-loeschen.png){width=11cm}

Isolarium verwijdert de VM en zijn controlepunten uit Hyper-V. De **virtuele harde schijven blijven behouden**, tenzij je uitdrukkelijk **Ook de virtuele harde schijven definitief verwijderen** aanvinkt. Het dialoogvenster toont dan precies welke bestanden worden verwijderd – definitief, niet naar de Prullenbak. Is de VM nog actief, dan wordt hij vóór het verwijderen uitgeschakeld.

## Hyper-V-export importeren {#importing-a-hyper-v-export}

Een VM die met **Exporteren** in Hyper-V-beheer is opgeslagen (bijvoorbeeld op een andere computer), haal je terug met **Nieuw** › **Virtuele machine** › **Hyper-V-export importeren …**. Kies eerst de map van de export.

![Import van een Hyper-V-export met kopie, nieuwe naam en netwerkkeuze.](../images/en/11-hyperv-import.png){width=13cm}

- **Kopiëren met nieuwe ID (aanbevolen)** – de bestanden worden naar de standaardmappen van Hyper-V gekopieerd. De export blijft ongewijzigd en kan nog een keer worden geïmporteerd.
- **Ter plaatse registreren** – er wordt niets gekopieerd; de VM draait rechtstreeks vanuit de exportmap. Dat gaat snel en bespaart ruimte, maar de map mag daarna niet worden verplaatst of verwijderd.

Bestaat de naam al, dan stelt Isolarium een vrije naam voor. Ontbreekt een switch waarmee de VM in de export verbonden was, kies dan onder **Netwerkadapters** een bestaande of “Geen netwerk”. Hyper-V controleert vóór het importeren of de VM op deze computer kan draaien (**Controle (Compare-VM)**). Met **Importeren** begint het; afhankelijk van de grootte duurt dat enkele minuten.
