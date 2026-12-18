# Problemen oplossen {#troubleshooting}

## Foutmeldingen lezen {#reading-error-messages}

Gaat er iets mis, dan toont Isolarium een melding die de oorzaak in begrijpelijke woorden uitlegt en zegt wat je kunt doen. Met **Details tonen** zie je daarnaast de technische tekst en passende items uit het gebeurtenislogboek van Hyper-V. **Kopiëren** zet alles op het klembord – handig als je hulp zoekt of een fout meldt.

Onverwachte fouten schrijft Isolarium bovendien naar een logbestand in de map `%LOCALAPPDATA%\Isolarium\Logs`.

## Veelvoorkomende problemen en oplossingen {#common-problems-and-solutions}

| Probleem | Oorzaak en oplossing |
|---|---|
| Bij de start verschijnt “Geen machtiging voor Hyper-V”. | Je account is geen administrator en geen lid van de groep “Hyper-V-administrators” – of het lidmaatschap werkt nog niet. Meld je één keer af bij Windows en weer aan. Zie het hoofdstuk [Eerste start en rechten](#first-start-and-permissions). |
| In het overzicht verschijnen geen VM’s. | Hyper-V is niet ingeschakeld, of Isolarium draait zonder de benodigde rechten (“Toch doorgaan”). Controleer de statusbalk linksonder en het hoofdstuk [Systeemvereisten](#system-requirements). |
| Een VM start niet: “onvoldoende geheugen”. | Verlaag het geheugen van de VM, stop andere VM’s of de sandbox, of sluit programma’s die veel geheugen gebruiken. |
| Een VM start, maar toont alleen “No operating system was loaded” of start het besturingssysteem niet op. | Er is geen installatiemedium geplaatst, of beveiligd opstarten past niet bij het gastbesturingssysteem. Kies voor Linux de sjabloon “Microsoft UEFI Certificate Authority” of schakel beveiligd opstarten uit. |
| Windows 11 kan niet in de VM worden geïnstalleerd (“Deze pc voldoet niet aan de vereisten”). | De VM heeft generatie 2, beveiligd opstarten, een virtuele TPM en minimaal 4 GB geheugen nodig. Het eenvoudigst maak je hem met **Standaardwaarden Windows 11**. |
| De VM heeft geen internet. | Er is geen switch aan toegewezen. Kies in Hyper-V-beheer of bij het maken onder **Netwerk** de “Default Switch”. |
| De sandbox start niet, het profiel toont een fout. | Lees het resultaat van de controle in het profiel: meestal ontbreekt een gedeelde map, is een netwerkstation losgekoppeld of is het geheugen te hoog ingesteld. Los de fout op en klik op **Opnieuw controleren**. |
| “Er is al een sandbox actief … – stop die eerst.” | Windows staat maar één sandbox tegelijk toe. Stop de actieve via **Stoppen** in de statusbalk. |
| Het sandboxvenster is gesloten, maar de computer blijft traag. | De sandbox draait op de achtergrond verder. Stop hem met **Stoppen** in de statusbalk. |
| Systeemimage: “Disk2vhd beschikbaar – Fout”. | Disk2vhd is niet geïnstalleerd. Klik op **Disk2vhd installeren (winget)** en daarna op **Opnieuw controleren**. |
| Overname: `.vdi` of `.vmdk` kan niet worden geconverteerd. | Het hulpprogramma qemu-img ontbreekt. Isolarium biedt aan het te installeren; daarna **Opnieuw controleren**. |
| Windows meldt bij de start “Windows heeft uw pc beschermd”. | Isolarium is niet digitaal ondertekend. Zie het hoofdstuk [Installatie](#installation), de sectie over de SmartScreen-waarschuwing. |

## Een fout melden {#reporting-a-problem}

Helpt niets hiervan, meld de fout dan via de *Issues* van het project op GitHub (zie het hoofdstuk [Licentie, privacy en contact](#license-privacy-and-contact)). Nuttig zijn:

- de versie uit **Help** › **Over Isolarium**,
- wat je hebt gedaan en wat er in plaats daarvan is gebeurd,
- de tekst van de foutmelding (knop **Kopiëren**).

> **Opmerking:** Foutmeldingen en logboeken kunnen namen van gebruikers, computers of mappen bevatten. Controleer de tekst voordat je hem publiceert en vervang persoonlijke gegevens. Voor schermafbeeldingen kun je Isolarium starten met `--screenshot`; dan vervangt het deze gegevens zelf door tijdelijke aanduidingen.
