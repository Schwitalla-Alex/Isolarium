# Windows Sandbox {#windows-sandbox}

Windows Sandbox er et nytt, tomt Windows i et vindu. Alt du gjør der, forsvinner når du stopper den – programmer, filer, innstillinger. Den egner seg derfor til å åpne en fil fra en ukjent kilde eller prøve et program uten å endre ditt eget Windows.

I Isolarium oppretter du **sandkasseprofiler** for dette. En profil bestemmer hvilke mapper på datamaskinen din sandkassen kan se, om den får gå ut på Internett, og hvor mye minne den får. Profiler lagres som `.wsb`-fil og kan også startes med et dobbeltklikk i Filutforsker.

![En valgt sandkasseprofil i oversikten med detaljene.](../images/en/06-sandbox-details.png)

1. **Start** (Start) – kontrollerer profilen og starter sandkassen.
2. **Rediger** (Edit) – åpner profilen for endring (et dobbeltklikk på profilen gjør det samme).

Detaljene til høyre viser de delte mappene, internettilgangen, minnet, enhetene som er slått på, en eventuell påloggingskommando og plasseringen av profilfilen.

## Opprett og rediger en profil {#creating-and-editing-a-profile}

Velg **Ny** › **Sandkasse** › **Ny profil …**, eller velg en eksisterende profil og klikk på **Rediger**.

![En sandkasseprofil med to delte mapper.](../images/en/07-sandbox-profil.png){width=13cm}

**Profilnavn** – under dette navnet vises profilen i oversikten.

**Delte mapper** – mapper på datamaskinen din som vises på skrivebordet i sandkassen:

1. **Legg til mappe …** (Add folder …) deler en mappe.
2. **Legg til stasjon …** (Add drive …) deler en hel stasjon, også en USB-stasjon eller en nettverksstasjon. Nettverksstasjoner kobles til via serverbanen sin.
3. **Skrivetilgang** (Write access) – nye delte mapper er alltid **skrivebeskyttet**: Programmer i sandkassen kan åpne filene, men ikke endre eller slette dem. Merk bare av der sandkassen virkelig må skrive, for eksempel for en mappe til lagring av resultater. Isolarium gjør oppmerksom på hver delte mappe med skrivetilgang.

Med papirkurvsymbolet fjerner du en delt mappe. Filene på datamaskinen din forblir uendret.

**Innstillinger** – **Internettilgang** (sandkassen får gå ut på Internett og nettverket; for delte mapper er det ikke nødvendig) og **Minne (MB)**.

**Avansert** – viser flere innstillinger:

![De avanserte innstillingene for en sandkasseprofil.](../images/en/08-sandbox-erweitert.png){width=13cm}

| Innstilling | Betydning | Standard |
|---|---|---|
| **Utklippstavle** | kopiere og lime inn mellom datamaskinen din og sandkassen | på |
| **Skriver** | skriverne på datamaskinen din i sandkassen | av |
| **Mikrofon**, **Kamera** | programmer i sandkassen får bruke dem | av |
| **Grafikkort (vGPU)** | raskere, men mindre avskjermet | av |
| **Kommando etter pålogging** | et program som kjører automatisk etter oppstart. Filen må ligge i en delt mappe og angis med banen sin *i sandkassen*. Hvis feltet er tomt, åpnes den første delte mappen i Filutforsker. | tom |

Nederst i dialogboksen står **Kontrollresultat** (nummer 2 i bildet: **Kontroller på nytt** (Check again)). Med **Lagre** lagrer du profilen, med **Lagre og start** starter du sandkassen med en gang.

## Kontrollen før start {#the-check-before-starting}

Isolarium kontrollerer en profil ved hver endring, når en stasjon kobles til eller fjernes, og hvert tiende sekund – uten at vinduet henger.

- **Feil** sperrer oppstarten, for eksempel en delt mappe som ikke finnes lenger, en frakoblet nettverksstasjon, en server som ikke kan nås, mer minne enn datamaskinen har, eller en innstilling som en gruppepolicy sperrer. Hver melding forteller hvordan du retter feilen.
- **Advarsler** tillater oppstart etter en bekreftelse, for eksempel ved skrivetilgang til en delt mappe, til en nettverksstasjon eller til en USB-stasjon.

## Mens sandkassen kjører {#while-the-sandbox-is-running}

Det kan bare kjøre **én** sandkasse om gangen. Statuslinjen i Isolarium viser sandkassen som kjører, og tilbyr **Stopp** og **Åpne vindu**.

> **Merknad:** Når du lukker sandkassevinduet, stoppes ikke sandkassen – den kjører videre i bakgrunnen og bruker minne. Du stopper den med **Stopp** på statuslinjen eller **Slå av** på handlingslinjen. Alle programmer og endringer i sandkassen går da tapt; de delte mappene på datamaskinen din beholdes.

## Legg til en eksisterende profil {#adding-an-existing-profile}

Hvis du allerede har en `.wsb`-fil (for eksempel fra teamet ditt), legger du den til med **Ny** › **Sandkasse** › **Legg til eksisterende profil (.wsb) …**.

![En eksisterende .wsb-fil kontrolleres før den legges til.](../images/en/09-sandbox-hinzufuegen.png){width=12cm}

Isolarium kontrollerer filen først: format, ukjente oppføringer, delte mapper og påloggingskommando. Vær spesielt oppmerksom på delte mapper med skrivetilgang og på en påloggingskommando – begge deler bør komme fra en pålitelig kilde. Med **Legg til** kopieres filen uendret til profilmappen til Isolarium; originalen forblir som den er.

> **Tips:** Uten den nye versjonen av Windows Sandbox (kommandoen `wsb.exe`) starter Isolarium profiler via en `.wsb`-fil. Sandkassen kan da bare stoppes fra sitt eget vindu. Et oppdatert Windows 11 har den nye versjonen.
