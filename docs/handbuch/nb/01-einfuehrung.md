# Hva er Isolarium? {#what-is-isolarium}

Isolarium er et gratis program for Windows 11 som gjør det enkelt å bruke to innebygde funksjoner i Windows:

- **Hyper-V** – med denne kjører du komplette *virtuelle maskiner* (VM-er) på datamaskinen din, altså en andre (tredje, fjerde …) datamaskin i et vindu. En VM passer til å prøve et annet operativsystem, teste programmer eller ha et avskjermet arbeidsmiljø som blir bevart.
- **Windows Sandbox** – et nytt, tomt Windows-miljø som forsvinner sporløst når du lukker det. Ideelt for å åpne en ukjent fil eller et ukjent program uten risiko.

Begge funksjonene er en del av Windows, men uten hjelpemidler kan de bare brukes via den litt uoversiktlige Hyper-V-administrasjonen eller med kommandoer i PowerShell. Isolarium samler alt i **ett vindu** og forklarer i hvert trinn hva som skjer. Du trenger **ingen kunnskaper om PowerShell**.

Dette kan Isolarium:

- opprette, starte, avslutte, koble til og slette virtuelle maskiner,
- opprette, bruke og slette *kontrollpunkter* (gjenopprettingspunkter) for en VM,
- opprette profiler for Windows Sandbox – med delte mapper, internettilgang og andre innstillinger,
- overføre VM-er fra **VirtualBox** eller **VMware** og importere eksisterende **Hyper-V-eksporter**,
- lage et **systembilde** av Windows som kjører, som senere kan kjøres videre som VM.

> **Merknad:** Isolarium endrer ingenting ved VM-ene, harddiskene eller innstillingene dine uten at du uttrykkelig bekrefter det. Før hvert trinn som sletter eller overskriver noe, spør programmet deg.

## Om denne håndboken {#about-this-manual}

Håndboken beskriver Isolarium i versjonen som står på tittelsiden. Bildene viser det engelske grensesnittet med lyst tema (det finnes ennå ingen bilder på norsk (bokmål)), og de røde tallene i bildene hjelper deg med å knytte elementene til beskrivelsene i teksten. Navn som begynner med **TEST-**, er eksempler; dine egne oppføringer heter noe annet. Personlige opplysninger er erstattet med plassholdere i bildene: «User» for brukernavnet og «PC01» for navnet på datamaskinen.

Skrivemåter i denne håndboken:

- Knapper, menyelementer og felt er satt i **fet** skrift, slik de heter i Isolarium, for eksempel **Ny** › **Sandkasse**.
- Tegnet › skiller trinnene i en meny.
- `Skrift med fast bredde` markerer fil- og mappenavn samt det du skriver inn.
- Bokser med **Merknad** eller **Tips** inneholder viktige tillegg.

Begreper som *VHDX*, *kontrollpunkt* eller *svitsj* forklares i [ordlisten](#glossary) til slutt.
