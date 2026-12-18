# Installasjon {#installation}

Isolarium finnes i to former. Du finner begge på utgivelsessiden for prosjektet:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Fil | Bruk |
|---|---|
| `Isolarium-<Version>-Setup.exe` (også som `Isolarium-Setup.exe`) | **Installasjonsprogram (anbefales).** Én fil, installerer Isolarium for brukerkontoen din. |
| `Isolarium-<Version>-win-x64.zip` | **Uten installasjon (bærbar).** Pakk ut og start. |

I stedet for `<Version>` står versjonsnummeret i filnavnet, for eksempel `0.2.5`.

## Kontroller nedlastingen (anbefales) {#verifying-the-download-recommended}

Ved siden av hver fil ligger det en *kontrollsum* (SHA-256) på utgivelsessiden. Med den kan du fastslå at filen har kommet frem til deg fullstendig og uendret:

1. Åpne mappen med den nedlastede filen i Filutforsker.
2. Høyreklikk på et tomt sted i mappen, og velg **Åpne i Terminal**.
3. Skriv inn følgende kommando (med navnet på filen din), og trykk på Enter:

   ```
   Get-FileHash .\Isolarium-0.2.5-Setup.exe -Algorithm SHA256
   ```

4. Sammenlign den lange tegnstrengen som vises (*hash*), med verdien på utgivelsessiden eller i filen `….sha256`. Hvis de stemmer overens, er alt i orden.

## Installasjonsprogram (Setup) {#installer-setup}

Installasjonsprogrammet trenger **ingen administratorrettigheter**: Isolarium installeres bare for brukerkontoen din. Det endrer ingen virtuelle maskiner, harddisker, kontrollpunkter eller svitsjer.

![Installasjonsprogrammet begynner med velkomstsiden og valg av språk.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Velkommen:** Start `Isolarium-<Version>-Setup.exe`. Installasjonsprogrammet bruker språket i Windows. Under **Språk** kan du velge et annet; ved en ny installasjon gjelder det også for Isolarium. Klikk på **Neste**.
2. **Systemkontroll:** Installasjonsprogrammet viser hva som er klart på datamaskinen din: Windows-utgave, Hyper-V, Windows Sandbox og medlemskap i gruppen «Hyper-V-administratorer». Kontrollen endrer ingenting, og installasjonen er mulig i alle tilfeller.

   ![Systemkontrollen viser om Hyper-V og Windows Sandbox er klare.](../images/en/16-setup-systempruefung.png){width=13cm}

   Hvis kontoen din ennå ikke er medlem av gruppen, tilbyr installasjonsprogrammet avmerkingsboksen **Legg til kontoen min i gruppen «Hyper-V-administratorer»**. Hvis du merker av for den, spør brukerkontokontrollen én gang etter installasjonen. Medlemskapet trer først i kraft når du har logget av Windows og logget på igjen.
3. **Installasjonsmappe:** Forhåndsvalgt er `%LOCALAPPDATA%\Programs\Isolarium` (en mappe i brukerprofilen din). Det beste er å beholde den.
4. **Alternativer:** Velg om det skal opprettes snarveier på Start-menyen og på skrivebordet. Sammendraget viser alt en gang til. Klikk på **Installer**.
5. **Ferdig:** Etter noen sekunder er Isolarium installert og vises under **Innstillinger** › **Apper** › **Installerte apper**. Med **Fullfør** lukker du installasjonsprogrammet.

## Oppdatering til en ny versjon {#updating-to-a-new-version}

Last ned installasjonsprogrammet for den nye versjonen, og start det. Det gjenkjenner den eksisterende installasjonen og erstatter programfilene. **Innstillingene og sandkasseprofilene dine beholdes.** Lukk Isolarium først – installasjonsprogrammet gjør deg oppmerksom på det hvis programmet fortsatt kjører.

## Bærbar versjon (ZIP) {#portable-version-zip}

1. Last ned `Isolarium-<Version>-win-x64.zip`, og kontroller kontrollsummen som beskrevet ovenfor.
2. Høyreklikk på ZIP-filen, og velg **Pakk ut alt …**. Velg en mappe, for eksempel `C:\Tools\Isolarium`.
3. Start `Isolarium.exe` i den utpakkede mappen. Ikke start programmet direkte fra ZIP-filen.

Installasjonsprogrammet og ZIP-versjonen bruker samme datamappe. Du kan derfor når som helst bytte fra den ene versjonen til den andre uten å miste innstillinger.

## Advarselen «Windows beskyttet PC-en» {#warning-windows-protected-your-pc}

Isolarium og installasjonsprogrammet er ikke digitalt signert. Ved første oppstart kan Windows derfor vise den blå meldingen **Windows beskyttet PC-en** (SmartScreen). Klikk da på **Mer informasjon** og deretter på **Kjør likevel** – men bare hvis kontrollsummen for filen stemmer med den på utgivelsessiden.
