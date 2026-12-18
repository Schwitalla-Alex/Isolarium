# Windows Sandbox {#windows-sandbox}

Windows Sandbox is een nieuwe, lege Windows in een venster. Alles wat je erin doet, verdwijnt bij het stoppen – programma’s, bestanden, instellingen. Daardoor is de sandbox geschikt om een bestand uit een onbekende bron te openen of een programma uit te proberen zonder je eigen Windows te wijzigen.

In Isolarium maak je daarvoor **sandboxprofielen**. Een profiel legt vast welke mappen van je computer de sandbox mag zien, of hij op internet mag en hoeveel geheugen hij krijgt. Profielen worden opgeslagen als `.wsb`-bestand en kunnen ook met een dubbelklik in Verkenner worden gestart.

![Een geselecteerd sandboxprofiel in het overzicht met de details ervan.](../images/en/06-sandbox-details.png)

1. **Starten** (Start) – controleert het profiel en start de sandbox.
2. **Bewerken** (Edit) – opent het profiel om het te wijzigen (net als dubbelklikken op het profiel).

De details rechts tonen de gedeelde mappen, de internettoegang, het geheugen, de ingeschakelde apparaten, een eventuele aanmeldopdracht en de locatie van het profielbestand.

## Nieuw profiel maken en bewerken {#creating-and-editing-a-profile}

Kies **Nieuw** › **Sandbox** › **Nieuw profiel …** of selecteer een bestaand profiel en klik op **Bewerken**.

![Een sandboxprofiel met twee gedeelde mappen.](../images/en/07-sandbox-profil.png){width=13cm}

**Profielnaam** – onder deze naam verschijnt het profiel in het overzicht.

**Gedeelde mappen** – mappen van je computer die in de sandbox op het bureaublad verschijnen:

1. **Map toevoegen …** (Add folder …) deelt een map.
2. **Station toevoegen …** (Add drive …) deelt een heel station, ook een USB-station of een netwerkstation. Netwerkstations worden via hun serverpad gekoppeld.
3. **Schrijftoegang** (Write access) – nieuwe gedeelde mappen zijn altijd **alleen-lezen** (read-only): programma’s in de sandbox kunnen de bestanden openen, maar niet wijzigen of verwijderen. Vink deze optie alleen aan waar de sandbox echt moet schrijven, bijvoorbeeld voor een map om resultaten op te slaan. Isolarium wijst op elke gedeelde map met schrijftoegang.

Met het prullenbakpictogram verwijder je een gedeelde map. De bestanden op je computer blijven daarbij ongewijzigd.

**Instellingen** – **Internettoegang** (de sandbox mag op internet en op het netwerk; voor gedeelde mappen is dat niet nodig) en **Geheugen (MB)**.

**Geavanceerd** – klapt meer instellingen uit:

![De geavanceerde instellingen van een sandboxprofiel.](../images/en/08-sandbox-erweitert.png){width=13cm}

| Instelling | Betekenis | Standaard |
|---|---|---|
| **Klembord** | Kopiëren en plakken tussen je computer en de sandbox | aan |
| **Printer** | de printers van je computer in de sandbox | uit |
| **Microfoon**, **Camera** | programma’s in de sandbox mogen ze gebruiken | uit |
| **Grafische kaart (vGPU)** | sneller, maar minder afgeschermd | uit |
| **Opdracht na aanmelding** | een programma dat na de start automatisch draait. Het bestand moet in een gedeelde map staan en worden opgegeven met zijn pad *in de sandbox*. Leeg gelaten wordt de eerste gedeelde map in Verkenner geopend. | leeg |

Onder in het dialoogvenster staat het **Resultaat van de controle** (nummer 2 in de afbeelding: **Opnieuw controleren** (Check again)). Met **Opslaan** sla je het profiel op, met **Opslaan en starten** start je de sandbox meteen.

## De controle vóór de start {#the-check-before-starting}

Isolarium controleert een profiel bij elke wijziging, bij het aansluiten of verwijderen van een station en elke tien seconden – zonder dat het venster daarbij blijft hangen.

- Meldingen met **Fout** blokkeren de start, bijvoorbeeld een gedeelde map die niet meer bestaat, een losgekoppeld netwerkstation, een onbereikbare server, meer geheugen dan er is ingebouwd of een instelling die door groepsbeleid wordt geblokkeerd. Elke melding zegt hoe je de fout oplost.
- Meldingen met **Waarschuwing** staan de start toe na een bevestiging, bijvoorbeeld bij schrijftoegang tot een gedeelde map, een netwerkstation of een USB-station.

## Terwijl de sandbox actief is {#while-the-sandbox-is-running}

Er kan altijd maar **één** sandbox tegelijk actief zijn. De statusbalk van Isolarium toont de actieve sandbox en biedt **Stoppen** en **Venster openen**.

> **Opmerking:** Het sluiten van het sandboxvenster stopt de sandbox niet – hij draait op de achtergrond verder en gebruikt geheugen. Om te stoppen kies je **Stoppen** in de statusbalk of **Uitschakelen** in de werkbalk. Alle programma’s en wijzigingen in de sandbox gaan daarbij verloren; de gedeelde mappen op je computer blijven behouden.

## Bestaand profiel toevoegen {#adding-an-existing-profile}

Heb je al een `.wsb`-bestand (bijvoorbeeld van een collega), neem het dan over met **Nieuw** › **Sandbox** › **Bestaand profiel toevoegen (.wsb) …**.

![Een bestaand .wsb-bestand wordt vóór de overname gecontroleerd.](../images/en/09-sandbox-hinzufuegen.png){width=12cm}

Isolarium controleert het bestand vooraf: indeling, onbekende items, gedeelde mappen en aanmeldopdracht. Let vooral op gedeelde mappen met schrijftoegang en op een aanmeldopdracht – beide moeten uit een betrouwbare bron komen. Met **Toevoegen** wordt het bestand ongewijzigd naar de profielmap van Isolarium gekopieerd; het origineel blijft zoals het is.

> **Tip:** Zonder de nieuwe versie van Windows Sandbox (opdracht `wsb.exe`) start Isolarium profielen via een `.wsb`-bestand. De sandbox kan dan alleen via zijn eigen venster worden gestopt. Een actuele Windows 11 brengt de nieuwe versie mee.
