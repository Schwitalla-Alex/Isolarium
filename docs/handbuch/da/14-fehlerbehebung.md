# Fejlfinding {#troubleshooting}

## Læs fejlmeddelelser {#reading-error-messages}

Hvis noget går galt, viser Isolarium en meddelelse, der forklarer årsagen i forståelige ord og fortæller, hvad du kan gøre. Med **Vis detaljer** ser du desuden den tekniske tekst og relevante poster fra Hyper-V’s hændelseslog. **Kopiér** lægger det hele i udklipsholderen – praktisk, når du søger hjælp eller rapporterer en fejl.

Uventede fejl skriver Isolarium desuden i en logfil i mappen `%LOCALAPPDATA%\Isolarium\Logs`.

## Almindelige problemer og løsninger {#common-problems-and-solutions}

| Problem | Årsag og løsning |
|---|---|
| Ved starten vises »Ingen tilladelse til Hyper-V«. | Din konto er hverken administrator eller medlem af gruppen »Hyper-V-administratorer« – eller medlemskabet er endnu ikke trådt i kraft. Log af Windows én gang, og log på igen. Se kapitlet [Første start og rettigheder](#first-start-and-permissions). |
| Der vises ingen VM’er i oversigten. | Hyper-V er ikke slået til, eller Isolarium kører uden de nødvendige rettigheder (»Fortsæt alligevel«). Kontrollér statuslinjen nederst til venstre og kapitlet [Systemkrav](#system-requirements). |
| En VM starter ikke: »ikke nok hukommelse«. | Reducer VM’ens hukommelse, stop andre VM’er eller sandkassen, eller luk programmer, der bruger meget hukommelse. |
| En VM starter, men viser kun »No operating system was loaded« eller starter ikke op. | Der er ikke indsat noget installationsmedie, eller sikker start passer ikke til gæstesystemet. Til Linux vælger du skabelonen »Microsoft UEFI Certificate Authority« eller slår sikker start fra. |
| Windows 11 kan ikke installeres i VM’en (»Denne pc opfylder i øjeblikket ikke systemkravene til Windows 11«). | VM’en kræver generation 2, sikker start, et virtuelt TPM og mindst 4 GB hukommelse. Det nemmeste er at oprette den med **Standardværdier for Windows 11**. |
| VM’en har ikke internet. | Der er ikke tildelt den nogen switch. Vælg »Default Switch« i Hyper-V-styring eller under **Netværk**, når du opretter den. |
| Sandkassen starter ikke, profilen viser en fejl. | Læs kontrolresultatet i profilen: Som regel mangler en delt mappe, et netværksdrev er afbrudt, eller hukommelsen er sat for højt. Ret fejlen, og klik på **Kontrollér igen**. |
| »Der kører allerede en sandkasse … – stop den først.« | Windows tillader kun én sandkasse ad gangen. Stop den kørende via **Stop** på statuslinjen. |
| Sandkassens vindue er lukket, men computeren er stadig langsom. | Sandkassen kører videre i baggrunden. Stop den med **Stop** på statuslinjen. |
| Systembillede: »Disk2vhd tilgængelig – Fejl«. | Disk2vhd er ikke installeret. Klik på **Installer Disk2vhd (winget)** og derefter på **Kontrollér igen**. |
| Overførsel: `.vdi` eller `.vmdk` kan ikke konverteres. | Værktøjet qemu-img mangler. Isolarium tilbyder at installere det; derefter **Kontrollér igen**. |
| Windows viser ved starten »Windows beskyttede din pc«. | Isolarium er ikke signeret digitalt. Se kapitlet [Installation](#installation), afsnittet om SmartScreen-advarslen. |

## Rapportér en fejl {#reporting-a-problem}

Hvis intet af dette hjælper, skal du rapportere fejlen via projektets *Issues* på GitHub (se kapitlet [Licens, beskyttelse af personlige oplysninger og kontakt](#license-privacy-and-contact)). Det er nyttigt med:

- versionen fra **Hjælp** › **Om Isolarium**,
- hvad du gjorde, og hvad der skete i stedet,
- teksten i fejlmeddelelsen (knappen **Kopiér**).

> **Bemærk:** Fejlmeddelelser og logfiler kan indeholde bruger-, computer- eller mappenavne. Kontrollér teksten, før du offentliggør den, og erstat personlige oplysninger. Til skærmbilleder kan du starte Isolarium med `--screenshot`; så erstatter programmet selv disse oplysninger med pladsholdere.
