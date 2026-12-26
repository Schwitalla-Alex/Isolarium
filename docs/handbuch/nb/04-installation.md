# Installasjon {#installation}

Isolarium finnes i to former. Du finner begge på utgivelsessiden for prosjektet:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Fil | Bruk |
|---|---|
| `Isolarium-<Version>-Setup.exe` (også som `Isolarium-Setup.exe`) | **Installasjonsprogram (anbefales).** Én fil, installerer Isolarium bare for brukerkontoen din eller for alle brukere av datamaskinen. |
| `Isolarium-<Version>-win-x64.zip` | **Uten installasjon (bærbar).** Pakk ut og start. |

I stedet for `<Version>` står versjonsnummeret i filnavnet, for eksempel `0.3.0`.

## Kontroller nedlastingen (anbefales) {#verifying-the-download-recommended}

Ved siden av hver fil ligger det en *kontrollsum* (SHA-256) på utgivelsessiden. Med den kan du fastslå at filen har kommet frem til deg fullstendig og uendret:

1. Åpne mappen med den nedlastede filen i Filutforsker.
2. Høyreklikk på et tomt sted i mappen, og velg **Åpne i Terminal**.
3. Skriv inn følgende kommando (med navnet på filen din), og trykk på Enter:

   ```
   Get-FileHash .\Isolarium-0.3.0-Setup.exe -Algorithm SHA256
   ```

4. Sammenlign den lange tegnstrengen som vises (*hash*), med verdien på utgivelsessiden eller i filen `….sha256`. Hvis de stemmer overens, er alt i orden.

## Installasjonsprogram (Setup) {#installer-setup}

Selve installasjonsprogrammet kjører uten administratorrettigheter. Det endrer ingen virtuelle maskiner, harddisker, kontrollpunkter eller svitsjer.

![Installasjonsprogrammet begynner med velkomstsiden og valg av språk.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Velkommen:** Start `Isolarium-<Version>-Setup.exe`. Installasjonsprogrammet bruker språket i Windows. Under **Språk** kan du velge et annet; ved en ny installasjon gjelder det også for Isolarium. Klikk på **Neste**.
2. **Systemkontroll:** Installasjonsprogrammet viser hva som er klart på datamaskinen din: Windows-utgave, Hyper-V, Windows Sandbox og medlemskap i gruppen «Hyper-V-administratorer». Kontrollen endrer ingenting, og installasjonen er mulig i alle tilfeller.

   ![Systemkontrollen viser om Hyper-V og Windows Sandbox er klare.](../images/en/16-setup-systempruefung.png){width=13cm}

   Hvis kontoen din ennå ikke er medlem av gruppen, tilbyr installasjonsprogrammet avmerkingsboksen **Legg til kontoen min i gruppen «Hyper-V-administratorer»**. Hvis du merker av for den, spør brukerkontokontrollen én gang etter installasjonen. Medlemskapet trer først i kraft når du har logget av Windows og logget på igjen.
3. **Installasjonstype og mappe:** Velg hvem Isolarium skal installeres for (se nedenfor).

   ![På denne siden velger du «Bare for meg» eller «For alle brukere».](../images/en/20-setup-installationsart.png){width=13cm}

4. **Alternativer:** Velg om det skal opprettes snarveier på Start-menyen og på skrivebordet. Sammendraget viser alt en gang til. Klikk på **Installer**.
5. **Ferdig:** Etter noen sekunder er Isolarium installert og vises under **Innstillinger** › **Apper** › **Installerte apper**. Med **Fullfør** lukker du installasjonsprogrammet.

### Bare for meg eller for alle brukere? {#just-for-me-or-for-all-users}

| Installasjonstype | Mappe | Hva det betyr |
|-----|------------|--------|
| **Bare for meg** (forhåndsvalgt) | `%LOCALAPPDATA%\Programs\Isolarium` (i brukerprofilen din, kan endres) | Krever ingen administratorrettigheter. Isolarium er bare tilgjengelig for brukerkontoen din. |
| **For alle brukere** | `C:\Program Files\Isolarium` (fast) | Isolarium er tilgjengelig for alle brukerkontoer på datamaskinen. Bare administratorer kan endre programfilene. Windows ber én gang om administratorrettigheter under installasjonen. |

**For alle brukere** er det tryggeste valget hvis Isolarium av og til skal kjøre med administratorrettigheter: En mappe i brukerprofilen din kan også endres av andre programmer uten administratorrettigheter (se kapittelet [Første oppstart og rettigheter](#first-start-and-permissions)).

Ved **For alle brukere** (og når kontoen legges til i gruppen) nevner forespørselen fra brukerkontokontrollen programmet **Windows PowerShell** fra Microsoft. Det er med vilje: Windows PowerShell kopierer først installasjonsprogrammet til en mappe som bare administratorer kan endre, og starter det først der med administratorrettigheter. Slik kan ingen fil fra mappen Nedlastinger lastes inn med administratorrettigheter. Før det kontrollerer det at kopien er nøyaktig det installasjonsprogrammet du startet; hvis filen er endret i mellomtiden, avbryter det uten å installere noe. Sammendraget før **Installer** gjør oppmerksom på denne forespørselen.

Hvis Isolarium allerede er installert **bare for deg** og du velger **For alle brukere**, tilbyr installasjonsprogrammet å fjerne den tidligere installasjonen. Innstillingene og sandkasseprofilene dine beholdes. Hvis du beholder begge, heter din egen installasjon «Isolarium (bare for meg)» på Start-menyen.

## Oppdatering til en ny versjon {#updating-to-a-new-version}

Last ned installasjonsprogrammet for den nye versjonen, og start det. Det gjenkjenner den eksisterende installasjonen, inkludert installasjonstypen, og erstatter programfilene i samme mappe. **Innstillingene og sandkasseprofilene dine beholdes.**

Installasjonsprogrammet pakker først ut hele den nye versjonen og bytter først deretter ut filene. Hvis noe går galt underveis, er den tidligere versjonen tilbake uendret.

Lukk Isolarium først. Hvis Isolarium fortsatt kjører – også i en annen pålogget brukerkonto –, endrer installasjonsprogrammet ingenting og forteller hva som er årsaken.

## Bærbar versjon (ZIP) {#portable-version-zip}

1. Last ned `Isolarium-<Version>-win-x64.zip`, og kontroller kontrollsummen som beskrevet ovenfor.
2. Høyreklikk på ZIP-filen, og velg **Pakk ut alt …**. Velg en mappe, for eksempel `C:\Tools\Isolarium`.
3. Start `Isolarium.exe` i den utpakkede mappen. Ikke start programmet direkte fra ZIP-filen.

Installasjonsprogrammet og ZIP-versjonen bruker samme datamappe. Du kan derfor når som helst bytte fra den ene versjonen til den andre uten å miste innstillinger.

## Advarselen «Windows beskyttet PC-en» {#warning-windows-protected-your-pc}

Isolarium og installasjonsprogrammet er ikke digitalt signert. Ved første oppstart kan Windows derfor vise den blå meldingen **Windows beskyttet PC-en** (SmartScreen). Klikk da på **Mer informasjon** og deretter på **Kjør likevel** – men bare hvis kontrollsummen for filen stemmer med den på utgivelsessiden.

## Stille installasjon (for administratorer) {#silent-installation-for-administrators}

For programvaredistribusjon og skript kan installasjonsprogrammet også installere uten vindu. Resultatet står i returkoden.

```
Isolarium-Setup.exe --silent [--all-users] [--no-start-menu-shortcut] [--no-desktop-shortcut] [--language nb] [--log C:\Path\setup.log]
```

| Parameter | Virkning |
|---|---|
| `--silent` | Installer eller oppdater uten vindu. Uten flere parametere: bare for kontoen som kjører kommandoen. |
| `--all-users` | For alle brukere, i `C:\Program Files\Isolarium`. Kommandoen må da allerede kjøre med administratorrettigheter (for eksempel som SYSTEM i programvaredistribusjonen); uten vindu kommer det ingen forespørsel fra brukerkontokontrollen. |
| `--no-start-menu-shortcut` | Ingen snarvei på Start-menyen. |
| `--no-desktop-shortcut` | Ingen snarvei på skrivebordet. |
| `--language <code>` | Språk for loggen og snarveiene, for eksempel `nb` eller `en`. Hvis kontoen som kjører kommandoen, ennå ikke har noen innstillinger, starter Isolarium også på dette språket der. Uten parameteren gjelder språket i Windows. |
| `--log <file>` | Skriver resultatet og meldingen til denne filen. |

Avinstallering fungerer også stille, med avinstallasjonsprogrammet i programmappen:

```
"C:\Program Files\Isolarium\Isolarium.Setup.exe" --uninstall --silent --all-users [--log C:\Path\uninstall.log]
```

Uten `--all-users` fjerner kommandoen installasjonen «bare for meg» for kontoen som kjører kommandoen. Den stille avinstalleringen sletter aldri brukernes data.

**Returkoder:**

| Kode | Betydning |
|---|---|
| `0` | Vellykket. |
| `10` | Isolarium kjører fortsatt (i kontoen som kjører kommandoen). Ingenting er endret. |
| `11` | Isolarium kjører fortsatt i en annen pålogget brukerkonto. Ingenting er endret. |
| `12` | Fant ingen installasjon (avinstallering). |
| `13` | Manglende eller skadet installasjonspakke – for eksempel ble avinstallasjonsprogrammet startet i stedet for installasjonsprogrammet. |
| `14` | Ingen skrivetilgang til installasjonsmappen. |
| `15` | Installasjonsmappen kan ikke brukes (for eksempel en fremmed mappe som ikke er tom). |
| `16` | Installasjonsfilen ble endret under forespørselen fra brukerkontokontrollen; av sikkerhetshensyn er ingenting installert (bare med vindu). |
| `87` | Ukjente eller ugyldige parametere. |
| `740` | «For alle brukere» uten administratorrettigheter. |
| `1223` | Forespørselen fra brukerkontokontrollen ble avslått (bare med vindu). |
| `1603` | Annen feil; detaljer i loggen (`--log`). |
| `1618` | Et annet installasjonsprogram for Isolarium kjører allerede. |

> **Sikkerhet:** Start den stille installasjonen for alle brukere bare fra en mappe som utelukkende administratorer kan endre – ikke fra mappen Nedlastinger til en bruker. Ellers kan en fremmed DLL som er lagt der, bli lastet inn med administratorrettigheter. Programvaredistribusjoner som kjører som SYSTEM, oppfyller som regel allerede dette.
