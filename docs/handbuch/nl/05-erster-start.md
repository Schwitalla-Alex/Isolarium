# Eerste start en rechten {#first-start-and-permissions}

Start Isolarium via het menu Start of via de snelkoppeling op het bureaublad.

Hyper-V kan in Windows maar door twee groepen gebruikers worden bestuurd:

- door **administrators** – dan moet Isolarium “als administrator” draaien, en Gebruikersaccountbeheer vraagt bij elke start om bevestiging, of
- door leden van de groep **“Hyper-V-administrators”** – dan start Isolarium heel gewoon, zonder bevestiging.

De groep is de aanbevolen weg. Het eenvoudigst voeg je je account toe in de setup (selectievakje in de systeemcontrole, zie het hoofdstuk [Installatie](#installation)) en meld je je daarna één keer af bij Windows en weer aan.

## Melding “Geen machtiging voor Hyper-V” {#the-no-permission-for-hyper-v-message}

Ontbreken bij de start de rechten, dan toont Isolarium deze melding:

![Zonder rechten voor Hyper-V legt Isolarium bij de start uit wat je moet doen.](../images/en/17-rechte-fenster.png){width=12cm}

Je hebt drie mogelijkheden:

- **Opnieuw starten als administrator** – Isolarium start opnieuw met administratorrechten; Windows vraagt om je toestemming.
- **Toch doorgaan** – Isolarium opent zonder toegang tot Hyper-V. Sandboxprofielen en systeemimages kun je toch gebruiken; VM’s worden niet weergegeven.
- **Afsluiten** – Isolarium wordt gesloten.

> **Aanbeveling:** Is Isolarium alleen voor je gebruikersaccount geïnstalleerd (setup “Alleen voor mij” of ZIP in een eigen map), dan raadt de melding de groep aan in plaats van administratorrechten. De reden: de programmamap kan ook door andere programma’s zonder administratorrechten worden gewijzigd – als Isolarium met administratorrechten wordt gestart, zou zo’n wijziging met volledige rechten draaien. Voer in dat geval de setup opnieuw uit en vink daar het selectievakje voor de groep aan. Of installeer Isolarium met de setup **Voor alle gebruikers**: dan kunnen alleen administrators de programmabestanden wijzigen (zie het hoofdstuk [Installatie](#installation)).

> **Tip:** Ben je net aan de groep toegevoegd en verschijnt de melding toch, meld je dan één keer af bij Windows en weer aan. Pas dan geldt het lidmaatschap.

Op bedrijfscomputers beslist meestal de IT-afdeling wie lid van de groep wordt.
