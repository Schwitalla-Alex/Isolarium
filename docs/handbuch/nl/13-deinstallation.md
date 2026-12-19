# Verwijderen en gegevensmap {#uninstalling-and-the-data-folder}

## Isolarium verwijderen {#uninstalling-isolarium}

Heb je Isolarium met de setup geïnstalleerd, dan verwijder je het zoals elk ander programma:

1. Open **Instellingen** › **Apps** › **Geïnstalleerde apps**.
2. Klik bij **Isolarium** op de drie puntjes en kies **Verwijderen**.

![Bij het verwijderen wordt gevraagd of ook de gegevens van Isolarium moeten worden verwijderd.](../images/en/18-deinstallation.png){width=13cm}

Je gegevens in de gegevensmap blijven behouden, tenzij je **Ook de gegevens van Isolarium verwijderen** aanvinkt en een tweede keer bevestigt.

Is Isolarium **voor alle gebruikers** geïnstalleerd, dan vraagt Windows bij het verwijderen om administratorrechten. Isolarium verdwijnt dan voor alle gebruikersaccounts. Met het selectievakje worden alleen je eigen gegevens verwijderd; de gegevens van andere gebruikers blijven behouden. Is Isolarium nog actief – ook in een ander aangemeld gebruikersaccount –, dan wijzigt het verwijderen niets en meldt waarom.

> **Opmerking:** Ook dan verwijdert het verwijderprogramma **nooit** virtuele harde schijven en VM-bestanden (`.vhdx`, `.vhd`, `.avhdx`, `.vmcx` …) en wijzigt het niets aan Hyper-V. Je VM’s, controlepunten, switches en systeemimages blijven zoals ze zijn. Ook het lidmaatschap van de groep “Hyper-V-administrators” blijft bestaan.

De draagbare versie (ZIP) verwijder je door de map ervan te verwijderen – en, als je dat wilt, de gegevensmap.

## De gegevensmap {#the-data-folder}

Isolarium slaat alles wat je instelt op in de map

`%LOCALAPPDATA%\Isolarium`

Je opent deze door deze regel in de adresbalk van Verkenner in te voeren. Daarin staan:

| Bestand of map | Inhoud |
|---|---|
| `Sandbox\Profile` | je sandboxprofielen als `.wsb`-bestanden |
| `einstellungen.json` | de gekozen taal |
| `systemabbilder.json` | de lijst met systeemimages in het overzicht (de images zelf staan waar je ze hebt gemaakt) |
| `systemabbild.json`, `uebernahme.json` | laatst gebruikte instellingen van de dialoogvensters |
| `Logs` | logboeken voor het oplossen van problemen |

Tijdelijke bestanden staan onder `%TEMP%\Isolarium`. De programmabestanden van de installatie staan daar los van onder `%LOCALAPPDATA%\Programs\Isolarium` (alleen voor mij) of `C:\Program Files\Isolarium` (voor alle gebruikers). Elk gebruikersaccount heeft een eigen gegevensmap.

> **Tip:** Verwijder de gegevensmap als je Isolarium wilt terugzetten naar de begintoestand. Maak eerst een kopie van de map `Sandbox\Profile` als je je profielen wilt behouden.
