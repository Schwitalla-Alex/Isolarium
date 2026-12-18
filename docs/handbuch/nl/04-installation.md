# Installatie {#installation}

Isolarium is er in twee vormen. Je vindt beide op de releasepagina van het project:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Bestand | Waarvoor |
|---|---|
| `Isolarium-<version>-Setup.exe` (ook als `Isolarium-Setup.exe`) | **Installatieprogramma (aanbevolen).** Eén bestand, installeert Isolarium voor je gebruikersaccount. |
| `Isolarium-<version>-win-x64.zip` | **Zonder installatie (draagbaar).** Uitpakken en starten. |

In plaats van `<version>` staat in de bestandsnaam het versienummer, bijvoorbeeld `0.2.3`.

## Download controleren (aanbevolen) {#verifying-the-download-recommended}

Naast elk bestand staat op de releasepagina een *controlesom* (SHA-256). Daarmee stel je vast dat het bestand volledig en ongewijzigd bij je is aangekomen:

1. Open de map met het gedownloade bestand in Verkenner.
2. Klik met de rechtermuisknop op een lege plek in de map en kies **Openen in Terminal**.
3. Typ de volgende opdracht (met de naam van jouw bestand) en druk op Enter:

   ```
   Get-FileHash .\Isolarium-0.2.3-Setup.exe -Algorithm SHA256
   ```

4. Vergelijk de weergegeven lange tekenreeks (*hash*) met de waarde op de releasepagina of in het bestand `….sha256`. Komen beide overeen, dan is alles in orde.

## Installatieprogramma (setup) {#installer-setup}

De setup heeft **geen administratorrechten** nodig: Isolarium wordt alleen voor je gebruikersaccount geïnstalleerd. De setup wijzigt geen virtuele machines, harde schijven, controlepunten of switches.

![De setup begint met de begroeting en de keuze van de taal.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Welkom:** start `Isolarium-<version>-Setup.exe`. De setup gebruikt de taal van je Windows. Onder **Taal** kun je een andere kiezen; bij een nieuwe installatie geldt die ook voor Isolarium. Klik op **Volgende**.
2. **Systeemcontrole:** de setup laat zien wat er op je computer klaarstaat: Windows-editie, Hyper-V, Windows Sandbox en het lidmaatschap van de groep “Hyper-V-administrators”. De controle wijzigt niets, en de installatie is in elk geval mogelijk.

   ![De systeemcontrole laat zien of Hyper-V en Windows Sandbox klaarstaan.](../images/en/16-setup-systempruefung.png){width=13cm}

   Is je account nog geen lid van de groep, dan biedt de setup het selectievakje **Mijn account toevoegen aan de groep “Hyper-V-administrators”** aan. Vink je het aan, dan vraagt Gebruikersaccountbeheer na de installatie één keer om bevestiging. Het lidmaatschap werkt pas nadat je je bij Windows hebt afgemeld en weer aangemeld.
3. **Installatiemap:** standaard is `%LOCALAPPDATA%\Programs\Isolarium` (een map in je gebruikersprofiel). Het best neem je deze over.
4. **Opties:** kies of er snelkoppelingen in het menu Start en op het bureaublad worden gemaakt. Het overzicht toont alles nog een keer. Klik op **Installeren**.
5. **Klaar:** na enkele seconden is Isolarium geïnstalleerd en verschijnt het onder **Instellingen** › **Apps** › **Geïnstalleerde apps**. Met **Voltooien** sluit je de setup.

## Bijwerken naar een nieuwe versie {#updating-to-a-new-version}

Download de setup van de nieuwe versie en start deze. De setup herkent de bestaande installatie en vervangt de programmabestanden. **Je instellingen en sandboxprofielen blijven behouden.** Sluit Isolarium eerst – de setup wijst je erop als het nog actief is.

## Draagbare versie (ZIP) {#portable-version-zip}

1. Download `Isolarium-<version>-win-x64.zip` en controleer de controlesom zoals hierboven.
2. Klik met de rechtermuisknop op het ZIP-bestand en kies **Alles uitpakken …**. Kies een map, bijvoorbeeld `C:\Tools\Isolarium`.
3. Start in de uitgepakte map `Isolarium.exe`. Start het programma niet rechtstreeks vanuit het ZIP-bestand.

Setup en ZIP gebruiken dezelfde gegevensmap. Je kunt dus altijd van de ene naar de andere versie overstappen zonder instellingen te verliezen.

## Waarschuwing “Windows heeft uw pc beschermd” {#warning-windows-protected-your-pc}

Isolarium en de setup zijn niet digitaal ondertekend. Bij de eerste start toont Windows daarom mogelijk de blauwe melding **Windows heeft uw pc beschermd** (SmartScreen). Klik dan op **Meer informatie** en daarna op **Toch uitvoeren** – maar alleen als de controlesom van het bestand overeenkomt met die op de releasepagina.
