# Installation {#installation}

Isolarium findes i to former. Du finder begge på projektets udgivelsesside:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Fil | Til hvad |
|---|---|
| `Isolarium-<Version>-Setup.exe` (også som `Isolarium-Setup.exe`) | **Installationsprogram (anbefales).** Én fil, installerer Isolarium kun til din brugerkonto eller til alle brugere af computeren. |
| `Isolarium-<Version>-win-x64.zip` | **Uden installation (bærbar).** Pak ud, og start. |

I stedet for `<Version>` står versionsnummeret i filnavnet, f.eks. `0.3.0`.

## Kontrollér downloaden (anbefales) {#verifying-the-download-recommended}

Ved siden af hver fil ligger der en *kontrolsum* (SHA-256) på udgivelsessiden. Med den kan du kontrollere, at filen er kommet frem til dig fuldstændig og uændret:

1. Åbn mappen med den downloadede fil i Stifinder.
2. Højreklik på et tomt sted i mappen, og vælg **Åbn i Terminal**.
3. Skriv følgende kommando (med navnet på din fil), og tryk på Enter:

   ```
   Get-FileHash .\Isolarium-0.3.0-Setup.exe -Algorithm SHA256
   ```

4. Sammenlign den lange tegnfølge, der vises (*hash*), med værdien på udgivelsessiden eller i filen `….sha256`. Hvis de stemmer overens, er alt i orden.

## Installationsprogram (setup) {#installer-setup}

Selve installationsprogrammet kører uden administratorrettigheder. Det ændrer ingen virtuelle maskiner, harddiske, kontrolpunkter eller switches.

![Installationsprogrammet begynder med velkomsten og valget af sprog.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Velkommen:** Start `Isolarium-<Version>-Setup.exe`. Installationsprogrammet vises på samme sprog som dit Windows. Under **Sprog** kan du vælge et andet; ved en ny installation gælder det også for Isolarium. Klik på **Næste**.
2. **Systemkontrol:** Installationsprogrammet viser, hvad der er klar på din computer: Windows-udgave, Hyper-V, Windows Sandbox og medlemskab af gruppen »Hyper-V-administratorer«. Kontrollen ændrer ingenting, og installationen er mulig under alle omstændigheder.

   ![Systemkontrollen viser, om Hyper-V og Windows Sandbox er klar.](../images/en/16-setup-systempruefung.png){width=13cm}

   Hvis din konto endnu ikke er medlem af gruppen, tilbyder installationsprogrammet afkrydsningsfeltet **Føj min konto til gruppen »Hyper-V-administratorer«**. Hvis du markerer det, spørger Kontrol af brugerkonti én gang efter installationen. Medlemskabet træder først i kraft, når du har logget af Windows og logget på igen.
3. **Installationstype og mappe:** Vælg, hvem Isolarium skal installeres for (se nedenfor).

   ![På denne side vælger du »Kun for mig« eller »For alle brugere«.](../images/en/20-setup-installationsart.png){width=13cm}

4. **Indstillinger:** Vælg, om der skal oprettes genveje i menuen Start og på skrivebordet. Oversigten viser alt én gang til. Klik på **Installer**.
5. **Færdig:** Efter få sekunder er Isolarium installeret og vises under **Indstillinger** › **Apps** › **Installerede apps**. Med **Udfør** lukker du installationsprogrammet.

### Kun for mig eller for alle brugere? {#just-for-me-or-for-all-users}

| Installationstype | Mappe | Hvad det betyder |
|-----|------------|--------|
| **Kun for mig** (forvalgt) | `%LOCALAPPDATA%\Programs\Isolarium` (i din brugerprofil, kan ændres) | Kræver ingen administratorrettigheder. Isolarium er kun tilgængelig for din brugerkonto. |
| **For alle brugere** | `C:\Program Files\Isolarium` (fast) | Isolarium er tilgængelig for alle brugerkonti på computeren. Kun administratorer kan ændre programfilerne. Windows beder én gang om administratorrettigheder under installationen. |

**For alle brugere** er det sikreste valg, hvis Isolarium indimellem skal køre med administratorrettigheder: En mappe i din brugerprofil kan også ændres af andre programmer uden administratorrettigheder (se kapitlet [Første start og rettigheder](#first-start-and-permissions)).

Ved **For alle brugere** (og ved optagelse i gruppen) nævner prompten fra Kontrol af brugerkonti programmet **Windows PowerShell** fra Microsoft. Det er med vilje: Windows PowerShell kopierer først installationsprogrammet til en mappe, som kun administratorer kan ændre, og starter det først der med administratorrettigheder. På den måde kan ingen fil fra din mappe Overførsler indlæses med administratorrettigheder. Forinden kontrollerer det, at kopien svarer nøjagtigt til det installationsprogram, du har startet; hvis filen er blevet ændret i mellemtiden, afbryder det uden at installere noget. Oversigten før **Installer** gør opmærksom på denne prompt.

Hvis Isolarium allerede er installeret **kun for dig**, og du vælger **For alle brugere**, tilbyder installationsprogrammet at fjerne den hidtidige installation. Dine indstillinger og sandkasseprofiler bevares. Hvis du beholder begge, hedder din egen installation »Isolarium (kun for mig)« i menuen Start.

## Opdatering til en ny version {#updating-to-a-new-version}

Download installationsprogrammet til den nye version, og start det. Det genkender den eksisterende installation inklusive installationstypen og erstatter programfilerne i samme mappe. **Dine indstillinger og sandkasseprofiler bevares.**

Installationsprogrammet pakker først den nye version helt ud og udskifter først derefter filerne. Hvis noget går galt undervejs, er den hidtidige version uændret tilbage.

Luk Isolarium først. Hvis Isolarium stadig kører – også i en anden brugerkonto, der er logget på –, ændrer installationsprogrammet intet og fortæller, hvad årsagen er.

## Bærbar version (ZIP) {#portable-version-zip}

1. Download `Isolarium-<Version>-win-x64.zip`, og kontrollér kontrolsummen som beskrevet ovenfor.
2. Højreklik på ZIP-filen, og vælg **Udpak alle…**. Vælg en mappe, f.eks. `C:\Tools\Isolarium`.
3. Start `Isolarium.exe` i den udpakkede mappe. Start ikke programmet direkte fra ZIP-filen.

Installationsprogrammet og ZIP-filen bruger den samme datamappe. Du kan altså når som helst skifte fra den ene version til den anden uden at miste indstillinger.

## Advarslen »Windows beskyttede din pc« {#warning-windows-protected-your-pc}

Isolarium og installationsprogrammet er ikke signeret digitalt. Første gang de startes, viser Windows derfor muligvis den blå meddelelse **Windows beskyttede din pc** (SmartScreen). Klik i så fald på **Flere oplysninger** og derefter på **Kør alligevel** – men kun, hvis filens kontrolsum stemmer overens med den på udgivelsessiden.

## Lydløs installation (for administratorer) {#silent-installation-for-administrators}

Til softwaredistribution og scripts kan installationsprogrammet også installere uden vindue. Resultatet fremgår af returkoden.

```
Isolarium-Setup.exe --silent [--all-users] [--no-start-menu-shortcut] [--no-desktop-shortcut] [--language da] [--log C:\Path\setup.log]
```

| Parameter | Virkning |
|---|---|
| `--silent` | Installer eller opdater uden vindue. Uden yderligere parametre: kun for den konto, der kører kommandoen. |
| `--all-users` | For alle brugere i `C:\Program Files\Isolarium`. Kommandoen skal i så fald allerede køre med administratorrettigheder (f.eks. som SYSTEM i softwaredistributionen); uden vindue kommer der ingen prompt fra Kontrol af brugerkonti. |
| `--no-start-menu-shortcut` | Ingen genvej i menuen Start. |
| `--no-desktop-shortcut` | Ingen genvej på skrivebordet. |
| `--language <code>` | Sprog for logfil og genveje, f.eks. `da` eller `en`. Hvis den konto, der kører kommandoen, endnu ikke har nogen indstillinger, starter Isolarium også på dette sprog der. Uden parameteren gælder Windows-sproget. |
| `--log <file>` | Skriver resultat og meddelelse til denne fil. |

Afinstallation kan også ske lydløst, med afinstallationsprogrammet i programmappen:

```
"C:\Program Files\Isolarium\Isolarium.Setup.exe" --uninstall --silent --all-users [--log C:\Path\uninstall.log]
```

Uden `--all-users` fjerner kommandoen installationen »kun for mig« for den konto, der kører kommandoen. Den lydløse afinstallation sletter aldrig brugernes data.

**Returkoder:**

| Kode | Betydning |
|---|---|
| `0` | Gennemført. |
| `10` | Isolarium kører stadig (i den konto, der kører kommandoen). Intet er blevet ændret. |
| `11` | Isolarium kører stadig i en anden brugerkonto, der er logget på. Intet er blevet ændret. |
| `12` | Ingen installation fundet (afinstallation). |
| `13` | Manglende eller beskadiget installationspakke – f.eks. blev afinstallationsprogrammet startet i stedet for installationsprogrammet. |
| `14` | Ingen skriveadgang til installationsmappen. |
| `15` | Installationsmappen kan ikke bruges (f.eks. en fremmed mappe, der ikke er tom). |
| `16` | Installationsfilen blev ændret under prompten fra Kontrol af brugerkonti; af sikkerhedshensyn er intet blevet installeret (kun med vindue). |
| `87` | Ukendte eller ugyldige parametre. |
| `740` | »For alle brugere« uden administratorrettigheder. |
| `1223` | Prompten fra Kontrol af brugerkonti blev afvist (kun med vindue). |
| `1603` | Anden fejl; detaljer i logfilen (`--log`). |
| `1618` | Et andet installationsprogram til Isolarium kører allerede. |

> **Sikkerhed:** Start kun den lydløse installation for alle brugere fra en mappe, som udelukkende administratorer kan ændre – ikke fra en brugers mappe Overførsler. Ellers kunne en fremmed DLL, der er placeret der, blive indlæst med administratorrettigheder. Softwaredistributioner, der kører som SYSTEM, opfylder normalt allerede dette.
