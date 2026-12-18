# Installation {#installation}

Isolarium findes i to former. Du finder begge på projektets udgivelsesside:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Fil | Til hvad |
|---|---|
| `Isolarium-<Version>-Setup.exe` (også som `Isolarium-Setup.exe`) | **Installationsprogram (anbefales).** Én fil, installerer Isolarium til din brugerkonto. |
| `Isolarium-<Version>-win-x64.zip` | **Uden installation (bærbar).** Pak ud, og start. |

I stedet for `<Version>` står versionsnummeret i filnavnet, f.eks. `0.2.5`.

## Kontrollér downloaden (anbefales) {#verifying-the-download-recommended}

Ved siden af hver fil ligger der en *kontrolsum* (SHA-256) på udgivelsessiden. Med den kan du kontrollere, at filen er kommet frem til dig fuldstændig og uændret:

1. Åbn mappen med den downloadede fil i Stifinder.
2. Højreklik på et tomt sted i mappen, og vælg **Åbn i Terminal**.
3. Skriv følgende kommando (med navnet på din fil), og tryk på Enter:

   ```
   Get-FileHash .\Isolarium-0.2.5-Setup.exe -Algorithm SHA256
   ```

4. Sammenlign den lange tegnfølge, der vises (*hash*), med værdien på udgivelsessiden eller i filen `….sha256`. Hvis de stemmer overens, er alt i orden.

## Installationsprogram (setup) {#installer-setup}

Installationsprogrammet kræver **ingen administratorrettigheder**: Isolarium installeres kun til din brugerkonto. Det ændrer ingen virtuelle maskiner, harddiske, kontrolpunkter eller switches.

![Installationsprogrammet begynder med velkomsten og valget af sprog.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Velkommen:** Start `Isolarium-<Version>-Setup.exe`. Installationsprogrammet vises på samme sprog som dit Windows. Under **Sprog** kan du vælge et andet; ved en ny installation gælder det også for Isolarium. Klik på **Næste**.
2. **Systemkontrol:** Installationsprogrammet viser, hvad der er klar på din computer: Windows-udgave, Hyper-V, Windows Sandbox og medlemskab af gruppen »Hyper-V-administratorer«. Kontrollen ændrer ingenting, og installationen er mulig under alle omstændigheder.

   ![Systemkontrollen viser, om Hyper-V og Windows Sandbox er klar.](../images/en/16-setup-systempruefung.png){width=13cm}

   Hvis din konto endnu ikke er medlem af gruppen, tilbyder installationsprogrammet afkrydsningsfeltet **Føj min konto til gruppen »Hyper-V-administratorer«**. Hvis du markerer det, spørger Kontrol af brugerkonti én gang efter installationen. Medlemskabet træder først i kraft, når du har logget af Windows og logget på igen.
3. **Installationsmappe:** Forvalgt er `%LOCALAPPDATA%\Programs\Isolarium` (en mappe i din brugerprofil). Det er bedst at beholde den.
4. **Indstillinger:** Vælg, om der skal oprettes genveje i menuen Start og på skrivebordet. Oversigten viser alt én gang til. Klik på **Installer**.
5. **Færdig:** Efter få sekunder er Isolarium installeret og vises under **Indstillinger** › **Apps** › **Installerede apps**. Med **Udfør** lukker du installationsprogrammet.

## Opdatering til en ny version {#updating-to-a-new-version}

Download installationsprogrammet til den nye version, og start det. Det genkender den eksisterende installation og erstatter programfilerne. **Dine indstillinger og sandkasseprofiler bevares.** Luk Isolarium først – installationsprogrammet gør dig opmærksom på det, hvis det stadig kører.

## Bærbar version (ZIP) {#portable-version-zip}

1. Download `Isolarium-<Version>-win-x64.zip`, og kontrollér kontrolsummen som beskrevet ovenfor.
2. Højreklik på ZIP-filen, og vælg **Udpak alle…**. Vælg en mappe, f.eks. `C:\Tools\Isolarium`.
3. Start `Isolarium.exe` i den udpakkede mappe. Start ikke programmet direkte fra ZIP-filen.

Installationsprogrammet og ZIP-filen bruger den samme datamappe. Du kan altså når som helst skifte fra den ene version til den anden uden at miste indstillinger.

## Advarslen »Windows beskyttede din pc« {#warning-windows-protected-your-pc}

Isolarium og installationsprogrammet er ikke signeret digitalt. Første gang de startes, viser Windows derfor muligvis den blå meddelelse **Windows beskyttede din pc** (SmartScreen). Klik i så fald på **Flere oplysninger** og derefter på **Kør alligevel** – men kun, hvis filens kontrolsum stemmer overens med den på udgivelsessiden.
