# Installatie {#installation}

Isolarium is er in twee vormen. Je vindt beide op de releasepagina van het project:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Bestand | Waarvoor |
|---|---|
| `Isolarium-<version>-Setup.exe` (ook als `Isolarium-Setup.exe`) | **Installatieprogramma (aanbevolen).** Eén bestand, installeert Isolarium alleen voor je gebruikersaccount of voor alle gebruikers van de computer. |
| `Isolarium-<version>-win-x64.zip` | **Zonder installatie (draagbaar).** Uitpakken en starten. |

In plaats van `<version>` staat in de bestandsnaam het versienummer, bijvoorbeeld `0.3.0`.

## Download controleren (aanbevolen) {#verifying-the-download-recommended}

Naast elk bestand staat op de releasepagina een *controlesom* (SHA-256). Daarmee stel je vast dat het bestand volledig en ongewijzigd bij je is aangekomen:

1. Open de map met het gedownloade bestand in Verkenner.
2. Klik met de rechtermuisknop op een lege plek in de map en kies **Openen in Terminal**.
3. Typ de volgende opdracht (met de naam van jouw bestand) en druk op Enter:

   ```
   Get-FileHash .\Isolarium-0.3.0-Setup.exe -Algorithm SHA256
   ```

4. Vergelijk de weergegeven lange tekenreeks (*hash*) met de waarde op de releasepagina of in het bestand `….sha256`. Komen beide overeen, dan is alles in orde.

## Installatieprogramma (setup) {#installer-setup}

De setup zelf draait zonder administratorrechten. De setup wijzigt geen virtuele machines, harde schijven, controlepunten of switches.

![De setup begint met de begroeting en de keuze van de taal.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Welkom:** start `Isolarium-<version>-Setup.exe`. De setup gebruikt de taal van je Windows. Onder **Taal** kun je een andere kiezen; bij een nieuwe installatie geldt die ook voor Isolarium. Klik op **Volgende**.
2. **Systeemcontrole:** de setup laat zien wat er op je computer klaarstaat: Windows-editie, Hyper-V, Windows Sandbox en het lidmaatschap van de groep “Hyper-V-administrators”. De controle wijzigt niets, en de installatie is in elk geval mogelijk.

   ![De systeemcontrole laat zien of Hyper-V en Windows Sandbox klaarstaan.](../images/en/16-setup-systempruefung.png){width=13cm}

   Is je account nog geen lid van de groep, dan biedt de setup het selectievakje **Mijn account toevoegen aan de groep “Hyper-V-administrators”** aan. Vink je het aan, dan vraagt Gebruikersaccountbeheer na de installatie één keer om bevestiging. Het lidmaatschap werkt pas nadat je je bij Windows hebt afgemeld en weer aangemeld.
3. **Installatietype en map:** kies voor wie Isolarium wordt geïnstalleerd (zie hieronder).

   ![Op deze pagina kies je “Alleen voor mij” of “Voor alle gebruikers”.](../images/en/20-setup-installationsart.png){width=13cm}

4. **Opties:** kies of er snelkoppelingen in het menu Start en op het bureaublad worden gemaakt. Het overzicht toont alles nog een keer. Klik op **Installeren**.
5. **Klaar:** na enkele seconden is Isolarium geïnstalleerd en verschijnt het onder **Instellingen** › **Apps** › **Geïnstalleerde apps**. Met **Voltooien** sluit je de setup.

### Alleen voor mij of voor alle gebruikers? {#just-for-me-or-for-all-users}

| Installatietype | Map | Wat dit betekent |
|-----|------------|--------|
| **Alleen voor mij** (vooraf geselecteerd) | `%LOCALAPPDATA%\Programs\Isolarium` (in je gebruikersprofiel, te wijzigen) | Geen administratorrechten nodig. Isolarium is alleen beschikbaar voor je gebruikersaccount. |
| **Voor alle gebruikers** | `C:\Program Files\Isolarium` (vast) | Isolarium is beschikbaar voor alle gebruikersaccounts van de computer. Alleen administrators kunnen de programmabestanden wijzigen. Windows vraagt bij het installeren één keer om administratorrechten. |

**Voor alle gebruikers** is de veiligere keuze als Isolarium af en toe met administratorrechten moet draaien: een map in je gebruikersprofiel kan ook door andere programma’s zonder administratorrechten worden gewijzigd (zie het hoofdstuk [Eerste start en rechten](#first-start-and-permissions)).

Bij **Voor alle gebruikers** (en bij het toevoegen aan de groep) noemt de vraag van Gebruikersaccountbeheer het programma **Windows PowerShell** van Microsoft. Dat is zo bedoeld: Windows PowerShell kopieert de setup eerst naar een map die alleen administrators kunnen wijzigen, en start deze pas daar met administratorrechten. Zo kan geen bestand uit je map Downloads met administratorrechten worden geladen. Vooraf controleert het dat de kopie precies overeenkomt met de setup die je hebt gestart; is het bestand intussen gewijzigd, dan stopt het zonder iets te installeren. Het overzicht vóór **Installeren** wijst op deze vraag.

Is Isolarium al **alleen voor jou** geïnstalleerd en kies je **Voor alle gebruikers**, dan biedt de setup aan de vorige installatie te verwijderen. Je instellingen en sandboxprofielen blijven daarbij behouden. Houd je beide, dan heet je eigen installatie in het menu Start “Isolarium (alleen voor mij)”.

## Bijwerken naar een nieuwe versie {#updating-to-a-new-version}

Download de setup van de nieuwe versie en start deze. De setup herkent de bestaande installatie, inclusief het installatietype, en vervangt de programmabestanden in dezelfde map. **Je instellingen en sandboxprofielen blijven behouden.**

De setup pakt de nieuwe versie eerst volledig uit en verwisselt pas daarna de bestanden. Gaat daarbij iets mis, dan is de vorige versie ongewijzigd terug.

Sluit Isolarium eerst. Is Isolarium nog actief – ook in een ander aangemeld gebruikersaccount –, dan wijzigt de setup niets en meldt waarom.

## Draagbare versie (ZIP) {#portable-version-zip}

1. Download `Isolarium-<version>-win-x64.zip` en controleer de controlesom zoals hierboven.
2. Klik met de rechtermuisknop op het ZIP-bestand en kies **Alles uitpakken …**. Kies een map, bijvoorbeeld `C:\Tools\Isolarium`.
3. Start in de uitgepakte map `Isolarium.exe`. Start het programma niet rechtstreeks vanuit het ZIP-bestand.

Setup en ZIP gebruiken dezelfde gegevensmap. Je kunt dus altijd van de ene naar de andere versie overstappen zonder instellingen te verliezen.

## Waarschuwing “Windows heeft uw pc beschermd” {#warning-windows-protected-your-pc}

Isolarium en de setup zijn niet digitaal ondertekend. Bij de eerste start toont Windows daarom mogelijk de blauwe melding **Windows heeft uw pc beschermd** (SmartScreen). Klik dan op **Meer informatie** en daarna op **Toch uitvoeren** – maar alleen als de controlesom van het bestand overeenkomt met die op de releasepagina.

## Stille installatie (voor administrators) {#silent-installation-for-administrators}

Voor softwaredistributie en scripts installeert de setup ook zonder venster. Het resultaat staat in de afsluitcode.

```
Isolarium-Setup.exe --silent [--all-users] [--no-start-menu-shortcut] [--no-desktop-shortcut] [--language nl] [--log C:\Pad\setup.log]
```

| Optie | Effect |
|---|---|
| `--silent` | Zonder venster installeren of bijwerken. Zonder verdere optie: alleen voor het account dat de opdracht uitvoert. |
| `--all-users` | Voor alle gebruikers, naar `C:\Program Files\Isolarium`. De opdracht moet daarvoor al met administratorrechten draaien (bijvoorbeeld als SYSTEM in de softwaredistributie); zonder venster is er geen vraag van Gebruikersaccountbeheer. |
| `--no-start-menu-shortcut` | Geen snelkoppeling in het menu Start. |
| `--no-desktop-shortcut` | Geen snelkoppeling op het bureaublad. |
| `--language <code>` | Taal van het logboek en de snelkoppelingen, bijvoorbeeld `de` of `en`. Heeft het uitvoerende account nog geen instellingen, dan start Isolarium daar ook in deze taal. Zonder de optie geldt de taal van Windows. |
| `--log <bestand>` | Schrijft resultaat en melding naar dit bestand. |

Verwijderen kan ook stil, met het verwijderprogramma in de programmamap:

```
"C:\Program Files\Isolarium\Isolarium.Setup.exe" --uninstall --silent --all-users [--log C:\Pad\verwijderen.log]
```

Zonder `--all-users` verwijdert de opdracht de installatie “alleen voor mij” van het uitvoerende account. Gegevens van gebruikers verwijdert de stille verwijdering nooit.

**Afsluitcodes:**

| Code | Betekenis |
|---|---|
| `0` | Geslaagd. |
| `10` | Isolarium is nog actief (in het uitvoerende account). Er is niets gewijzigd. |
| `11` | Isolarium is nog actief in een ander aangemeld gebruikersaccount. Er is niets gewijzigd. |
| `12` | Geen installatie gevonden (verwijderen). |
| `13` | Geen of beschadigd installatiepakket – bijvoorbeeld is het verwijderprogramma gestart in plaats van de setup. |
| `14` | Geen schrijftoegang tot de installatiemap. |
| `15` | De installatiemap is niet bruikbaar (bijvoorbeeld een vreemde map die niet leeg is). |
| `16` | Het setupbestand is gewijzigd tijdens de vraag van Gebruikersaccountbeheer; om veiligheidsredenen is er niets geïnstalleerd (alleen met venster). |
| `87` | Onbekende of ongeldige opties. |
| `740` | “Voor alle gebruikers” zonder administratorrechten. |
| `1223` | De vraag van Gebruikersaccountbeheer is geweigerd (alleen met venster). |
| `1603` | Overige fout; details in het logboek (`--log`). |
| `1618` | Er draait al een andere setup van Isolarium. |

> **Beveiliging:** Start de stille installatie voor alle gebruikers alleen vanuit een map die uitsluitend administrators kunnen wijzigen – niet vanuit de map Downloads van een gebruiker. Anders kan een daar geplaatste vreemde DLL met administratorrechten worden geladen. Softwaredistributie die als SYSTEM draait, voldoet daar meestal al aan.
