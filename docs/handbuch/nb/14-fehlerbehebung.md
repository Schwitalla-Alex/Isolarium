# Feilsøking {#troubleshooting}

## Les feilmeldinger {#reading-error-messages}

Hvis noe går galt, viser Isolarium en melding som forklarer årsaken med forståelige ord og sier hva du kan gjøre. Med **Vis detaljer** ser du i tillegg den tekniske teksten og relevante oppføringer fra hendelsesloggen for Hyper-V. **Kopier** legger alt på utklippstavlen – praktisk når du søker hjelp eller rapporterer en feil.

Uventede feil skriver Isolarium dessuten til en loggfil i mappen `%LOCALAPPDATA%\Isolarium\Logs`.

## Vanlige problemer og løsninger {#common-problems-and-solutions}

| Problem | Årsak og løsning |
|---|---|
| Ved oppstart vises «Ingen tillatelse for Hyper-V». | Kontoen din er verken administrator eller medlem av gruppen «Hyper-V-administratorer» – eller medlemskapet gjelder ennå ikke. Logg av Windows én gang og logg på igjen. Se kapittelet [Første oppstart og rettigheter](#first-start-and-permissions). |
| Ingen VM-er vises i oversikten. | Hyper-V er ikke aktivert, eller Isolarium kjører uten de nødvendige rettighetene («Fortsett likevel»). Kontroller statuslinjen nederst til venstre og kapittelet [Systemkrav](#system-requirements). |
| En VM starter ikke: «ikke nok minne». | Reduser minnet til VM-en, stopp andre VM-er eller sandkassen, eller lukk programmer som bruker mye minne. |
| En VM starter, men viser bare «No operating system was loaded» eller starter ikke opp. | Det er ikke satt inn noe installasjonsmedium, eller sikker oppstart passer ikke til gjesteoperativsystemet. For Linux velger du malen «Microsoft UEFI Certificate Authority» eller slår av sikker oppstart. |
| Windows 11 kan ikke installeres i VM-en («Denne PC-en oppfyller for øyeblikket ikke systemkravene for Windows 11»). | VM-en trenger generasjon 2, sikker oppstart, en virtuell TPM og minst 4 GB minne. Det enkleste er å opprette den med **Standardverdier for Windows 11**. |
| VM-en har ikke Internett. | Den er ikke koblet til noen svitsj. Velg «Default Switch» i Hyper-V-behandling eller under **Nettverk** når du oppretter den. |
| Sandkassen starter ikke, profilen viser en feil. | Les kontrollresultatet i profilen: Som regel mangler en delt mappe, en nettverksstasjon er frakoblet, eller minnet er satt for høyt. Rett feilen, og klikk på **Kontroller på nytt**. |
| «En sandkasse kjører allerede … – stopp den først.» | Windows tillater bare én sandkasse om gangen. Stopp den som kjører, med **Stopp** på statuslinjen. |
| Sandkassevinduet er lukket, men datamaskinen er fortsatt treg. | Sandkassen kjører videre i bakgrunnen. Stopp den med **Stopp** på statuslinjen. |
| Systembilde: «Disk2vhd tilgjengelig – Feil». | Disk2vhd er ikke installert. Klikk på **Installer Disk2vhd (winget)** og deretter på **Kontroller på nytt**. |
| Overføring: `.vdi` eller `.vmdk` kan ikke konverteres. | Verktøyet qemu-img mangler. Isolarium tilbyr å installere det; klikk deretter på **Kontroller på nytt**. |
| Windows viser «Windows beskyttet PC-en» ved oppstart. | Isolarium er ikke digitalt signert. Se kapittelet [Installasjon](#installation), avsnittet om SmartScreen-advarselen. |

## Rapporter en feil {#reporting-a-problem}

Hvis ingenting av dette hjelper, må du rapportere feilen via *Issues* for prosjektet på GitHub (se kapittelet [Lisens, personvern og kontakt](#license-privacy-and-contact)). Nyttig er:

- versjonen fra **Hjelp** › **Om Isolarium**,
- hva du gjorde, og hva som skjedde i stedet,
- teksten i feilmeldingen (knappen **Kopier**).

> **Merknad:** Feilmeldinger og logger kan inneholde bruker-, datamaskin- eller mappenavn. Kontroller teksten før du publiserer den, og erstatt personlige opplysninger. For skjermbilder kan du starte Isolarium med `--screenshot`; da erstatter programmet selv disse opplysningene med plassholdere.
