# Wat is Isolarium? {#what-is-isolarium}

Isolarium is een gratis programma voor Windows 11 waarmee je twee ingebouwde functies van Windows gemakkelijk kunt bedienen:

- **Hyper-V** – hiermee draaien volledige *virtuele machines* (kort VM’s) op je computer, dus een tweede (derde, vierde …) computer in een venster. Een VM is geschikt om een ander besturingssysteem uit te proberen, programma’s te testen of als afgeschermde werkomgeving die behouden blijft.
- **Windows Sandbox** – een nieuwe, lege Windows-omgeving die na het sluiten spoorloos verdwijnt. Ideaal om een onbekend bestand of programma zonder risico te openen.

Beide functies horen bij Windows, maar zonder hulpmiddelen zijn ze alleen te bedienen via het wat onoverzichtelijke Hyper-V-beheer of via opdrachten in PowerShell. Isolarium brengt alles samen in **één venster** en legt bij elke stap uit wat er gebeurt. Je hebt daarvoor **geen kennis van PowerShell** nodig.

Wat Isolarium kan:

- virtuele machines maken, starten, afsluiten, verbinden en verwijderen,
- *controlepunten* (herstelpunten) van een VM maken, terugzetten en verwijderen,
- profielen voor Windows Sandbox maken – met gedeelde mappen, internettoegang en andere instellingen,
- VM’s overnemen uit **VirtualBox** of **VMware** en bestaande **Hyper-V-exports** importeren,
- een **systeemimage** van de actieve Windows maken, die later als VM verder draait.

> **Opmerking:** Isolarium wijzigt niets aan je VM’s, harde schijven of instellingen zonder dat je dat uitdrukkelijk bevestigt. Vóór elke stap die iets verwijdert of overschrijft, vraagt het programma om bevestiging.

## Over deze handleiding {#about-this-manual}

Deze handleiding beschrijft Isolarium in de versie die op het titelblad staat. De afbeeldingen tonen de Engelse interface in de lichte modus (er zijn nog geen afbeeldingen in het Nederlands); de rode nummers in de afbeeldingen helpen je om de elementen te koppelen aan de beschrijvingen in de tekst. Namen die met **TEST-** beginnen, zijn voorbeelden; je eigen items hebben andere namen. Persoonlijke gegevens in de afbeeldingen zijn vervangen door tijdelijke aanduidingen: “User” voor de gebruikersnaam en “PC01” voor de computernaam.

Schrijfwijzen in deze handleiding:

- **Vet** staan knoppen, menu-items en velden zoals ze in Isolarium heten, bijvoorbeeld **Nieuw** › **Sandbox**.
- Het teken › scheidt de stappen van een menu.
- `Monospace` geeft namen van bestanden en mappen en invoer aan.
- Kaders met **Opmerking** of **Tip** bevatten belangrijke aanvullingen.

Begrippen zoals *VHDX*, *controlepunt* of *switch* worden uitgelegd in de [Woordenlijst](#glossary) aan het einde.
