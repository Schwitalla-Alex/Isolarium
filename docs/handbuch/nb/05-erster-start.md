# Første oppstart og rettigheter {#first-start-and-permissions}

Start Isolarium fra Start-menyen eller med snarveien på skrivebordet.

I Windows kan Hyper-V bare styres av to grupper brukere:

- av **Administratorer** – da må Isolarium kjøre «som administrator», og brukerkontokontrollen spør ved hver oppstart, eller
- av medlemmer av gruppen **«Hyper-V-administratorer»** – da starter Isolarium helt vanlig, uten forespørsel.

Gruppen er den anbefalte måten. Det enkleste er å legge til kontoen din i installasjonsprogrammet (avmerkingsboksen i systemkontrollen, se kapittelet [Installasjon](#installation)) og deretter logge av Windows én gang og logge på igjen.

## Meldingen «Ingen tillatelse for Hyper-V» {#the-no-permission-for-hyper-v-message}

Hvis rettighetene mangler ved oppstart, viser Isolarium denne meldingen:

![Uten rettigheter for Hyper-V forklarer Isolarium ved oppstart hva du må gjøre.](../images/en/17-rechte-fenster.png){width=12cm}

Du har tre muligheter:

- **Start på nytt som administrator** – Isolarium starter på nytt med administratorrettigheter; Windows ber om samtykket ditt.
- **Fortsett likevel** – Isolarium åpnes uten tilgang til Hyper-V. Sandkasseprofiler og systembilder kan du likevel bruke; VM-er vises ikke.
- **Avslutt** – Isolarium lukkes.

> **Anbefaling:** Hvis Isolarium bare er installert for brukerkontoen din (installasjonsprogrammet med «Bare for meg» eller ZIP i en egen mappe), anbefaler meldingen gruppen i stedet for administratorrettigheter. Grunnen: Programmappen kan også endres av andre programmer uten administratorrettigheter – startet med administratorrettigheter ville en slik endring kjøre med fulle rettigheter. Kjør i så fall installasjonsprogrammet på nytt, og merk av for gruppen der. Eller installer Isolarium med installasjonsprogrammet og **For alle brukere**: Da kan bare administratorer endre programfilene (se kapittelet [Installasjon](#installation)).

> **Tips:** Hvis du nettopp er lagt til i gruppen og meldingen likevel vises, logger du av Windows én gang og logger på igjen. Først da gjelder medlemskapet.

På jobbdatamaskiner er det som regel IT-avdelingen som bestemmer hvem som blir medlem av gruppen.
