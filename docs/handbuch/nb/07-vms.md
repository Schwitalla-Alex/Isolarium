# Virtuelle maskiner {#virtual-machines}

En virtuell maskin (VM) er en komplett datamaskin som kjører som et program på datamaskinen din. Den har eget minne, egne prosessorer og en egen harddisk – en *VHDX-fil* på den ekte harddisken din. Det som skjer i VM-en, blir i VM-en.

## Opprett en ny VM {#creating-a-new-vm}

Velg **Ny** › **Virtuell maskin** › **Opprett …**. Dialogboksen **Ny virtuell maskin** åpnes.

![Dialogboksen «Ny virtuell maskin» etter et klikk på «Standardverdier for Windows 11».](../images/en/04-neue-vm.png){width=13cm}

1. **Navn** (Name) – et navn på VM-en, for eksempel «Windows 11 Test». Det vises i oversikten og i Hyper-V-behandling.
2. **Standardverdier for Windows 11** (Windows 11 defaults) – angir med ett klikk alle verdiene Windows 11 trenger som gjest: generasjon 2, 4 GB minne, 2 prosessorer, 64 GB harddisk, sikker oppstart og virtuell TPM. Nettverket er bevisst av, slik at VM-en ikke kommer ut på nettverket ved et uhell.
3. **Opprett VM** (Create VM) – oppretter VM-en. Knappen er først aktiv når alle opplysningene stemmer.

De andre delene av dialogboksen:

| Del | Betydning |
|---|---|
| **Plassering** | Hvor Hyper-V lagrer filene til VM-en. **Standard** bruker mappen fra Hyper-V-innstillingene. Isolarium kontrollerer umiddelbart om kontoen din har lov til å skrive der. |
| **Generasjon** | **Generasjon 2 (UEFI, anbefalt)** for alle nåværende systemer; **Generasjon 1** bare for svært gamle operativsystemer. Generasjonen kan ikke endres senere. |
| **Minne og prosessor** | Oppstartsminne i MB og antall prosessorer. Med **Bruk dynamisk minne** gir VM-en ubrukt minne tilbake til datamaskinen. |
| **Harddisk** | opprette en ny VHDX (den vokser først med innholdet), bruke en eksisterende eller ingen foreløpig |
| **Kontrollpunkter** | **Automatiske kontrollpunkter** oppretter et gjenopprettingspunkt ved hver oppstart (standard: av). |
| **Nettverk og installasjon** | den virtuelle *svitsjen* for nettverket og **Installasjonsmedium**, som regel en ISO-fil for Windows eller Linux |
| **Sikkerhet** | **Sikker oppstart** (Secure Boot) med malen «Microsoft Windows» eller – for mange Linux-systemer – «Microsoft UEFI Certificate Authority», i tillegg **Virtuell TPM** (kreves for Windows 11) |

Isolarium markerer feil inndata umiddelbart og forklarer hva som må endres.

> **Tips:** Hvis VM-en skal ha nettverk, velger du «Default Switch» under **Nettverk**. Da kommer VM-en ut på Internett via datamaskinen din uten å være synlig i bedriftsnettverket.

## Start, koble til og avslutt en VM {#starting-connecting-to-and-stopping-a-vm}

Velg VM-en i listen. Handlingslinjen tilbyr da:

| Knapp | Virkning |
|---|---|
| **Start** | slår på VM-en |
| **Avslutt** | avslutter operativsystemet i VM-en på riktig måte (som «Start» › «Slå av») |
| **Slå av** | slår av VM-en umiddelbart – som å trekke ut kontakten. Data som ikke er lagret i VM-en, går tapt; derfor spør Isolarium først. |
| **Pause** / **Fortsett** | fryser VM-en eller lar den kjøre videre |
| **Koble til** | åpner vinduet til VM-en (skjerm, tastatur, mus) |
| **Slett** | fjerner VM-en (se nedenfor) |

Et dobbeltklikk på en VM åpner også vinduet.

## Kontrollpunkter {#checkpoints}

Et *kontrollpunkt* fanger tilstanden til en VM – som et gjenopprettingspunkt. Før en oppdatering eller et eksperiment oppretter du et; hvis noe går galt, går du tilbake til det.

Kontrollpunktene for den valgte VM-en vises til høyre under **Kontrollpunkter** som et tre (se bildet av oversikten). Merknaden «Den nåværende tilstanden til VM-en er basert på dette» viser hvilket kontrollpunkt VM-en kjører videre fra.

- **Opprett** – oppretter et nytt kontrollpunkt; Isolarium spør etter et navn.
- **Bruk** – tilbakestiller VM-en til det valgte kontrollpunktet. Alle endringer siden det siste kontrollpunktet går da tapt. Opprett et nytt kontrollpunkt først hvis du vil beholde den nåværende tilstanden.
- **Slett** – fjerner det valgte kontrollpunktet. Den nåværende tilstanden til VM-en beholdes, men du kan ikke lenger gå tilbake til dette kontrollpunktet.

> **Merknad:** Kontrollpunkter erstatter ikke sikkerhetskopiering. De ligger ved siden av harddisken til VM-en og går tapt sammen med den.

## Slett en VM {#deleting-a-vm}

Velg VM-en, og klikk på **Slett** på handlingslinjen.

![Før sletting spør Isolarium; uten avmerking beholdes harddiskene.](../images/en/05-vm-loeschen.png){width=11cm}

Isolarium fjerner VM-en og kontrollpunktene dens fra Hyper-V. **De virtuelle harddiskene beholdes**, med mindre du uttrykkelig merker av for **Slett også de virtuelle harddiskene permanent**. Dialogboksen viser da nøyaktig hvilke filer som slettes – permanent, ikke til papirkurven. Hvis VM-en fortsatt kjører, slås den av før slettingen.

## Importer en Hyper-V-eksport {#importing-a-hyper-v-export}

En VM som er sikkerhetskopiert med **Eksporter** i Hyper-V-behandling (for eksempel på en annen datamaskin), henter du tilbake med **Ny** › **Virtuell maskin** › **Importer Hyper-V-eksport …**. Velg først mappen med eksporten.

![Import av en Hyper-V-eksport med kopi, nytt navn og valg av nettverk.](../images/en/11-hyperv-import.png){width=13cm}

- **Kopier med ny ID (anbefales)** – filene kopieres til standardmappene til Hyper-V. Eksporten forblir uendret og kan importeres en gang til.
- **Registrer på stedet** – ingenting kopieres; VM-en kjører direkte fra eksportmappen. Det går raskt og sparer plass, men mappen må ikke flyttes eller slettes etterpå.

Hvis navnet allerede finnes, foreslår Isolarium et ledig navn. Hvis en svitsj som VM-en var koblet til i eksporten, mangler, velger du en eksisterende svitsj eller «Ingen nettverk» under **Nettverkskort**. Før importen kontrollerer Hyper-V om VM-en kan kjøre på denne datamaskinen (**Kontroll (Compare-VM)**). Med **Importer** starter importen; avhengig av størrelsen tar det noen minutter.
