# Windows Sandbox {#windows-sandbox}

Windows Sandbox er et nyt, tomt Windows i et vindue. Alt, hvad du gør i det, forsvinder, når den stoppes – programmer, filer, indstillinger. Derfor er den velegnet til at åbne en fil fra en ukendt kilde eller afprøve et program uden at ændre dit eget Windows.

I Isolarium opretter du **sandkasseprofiler** til det. En profil bestemmer, hvilke mapper på din computer sandkassen må se, om den må komme på internettet, og hvor meget hukommelse den får. Profiler gemmes som `.wsb`-fil og kan også startes med et dobbeltklik i Stifinder.

![En valgt sandkasseprofil i oversigten med dens detaljer.](../images/en/06-sandbox-details.png)

1. **Start** (Start) – kontrollerer profilen og starter sandkassen.
2. **Rediger** (Edit) – åbner profilen, så du kan ændre den (det samme gør et dobbeltklik på profilen).

Detaljerne til højre viser de delte mapper, internetadgangen, hukommelsen, de enheder, der er slået til, en eventuel logonkommando og placeringen af profilfilen.

## Opret og rediger en ny profil {#creating-and-editing-a-profile}

Vælg **Ny** › **Sandkasse** › **Ny profil …**, eller vælg en eksisterende profil, og klik på **Rediger**.

![En sandkasseprofil med to delte mapper.](../images/en/07-sandbox-profil.png){width=13cm}

**Profilnavn** – under dette navn vises profilen i oversigten.

**Delte mapper** – mapper på din computer, som vises på skrivebordet i sandkassen:

1. **Tilføj mappe …** (Add folder …) deler en mappe.
2. **Tilføj drev …** (Add drive …) deler et helt drev, også et USB-drev eller et netværksdrev. Netværksdrev tilknyttes via deres serversti.
3. **Skriveadgang** (Write access) – nye delte mapper er altid **skrivebeskyttet**: Programmer i sandkassen kan åbne filerne, men ikke ændre eller slette dem. Markér kun afkrydsningsfeltet der, hvor sandkassen virkelig skal skrive, f.eks. for en mappe til resultater. Isolarium gør opmærksom på hver delt mappe med skriveadgang.

Med papirkurvsikonet fjerner du en delt mappe. Filerne på din computer forbliver uændrede.

**Indstillinger** – **Internetadgang** (sandkassen må komme på internettet og netværket; det er ikke nødvendigt for delte mapper) og **Hukommelse (MB)**.

**Avanceret** – folder flere indstillinger ud:

![De avancerede indstillinger for en sandkasseprofil.](../images/en/08-sandbox-erweitert.png){width=13cm}

| Indstilling | Betydning | Standard |
|---|---|---|
| **Udklipsholder** | kopiér og indsæt mellem din computer og sandkassen | til |
| **Printer** | din computers printere i sandkassen | fra |
| **Mikrofon**, **Kamera** | programmer i sandkassen må bruge dem | fra |
| **Grafikkort (vGPU)** | hurtigere, men mindre isoleret | fra |
| **Kommando efter logon** | et program, der kører automatisk efter starten. Filen skal ligge i en delt mappe og angives med sin sti *i sandkassen*. Hvis feltet er tomt, åbnes den første delte mappe i Stifinder. | tom |

Nederst i dialogboksen står **Kontrolresultat** (nummer 2 i billedet: **Kontrollér igen** (Check again)). Med **Gem** gemmer du profilen, med **Gem og start** starter du sandkassen med det samme.

## Kontrollen før start {#the-check-before-starting}

Isolarium kontrollerer en profil ved hver ændring, når et drev tilsluttes eller fjernes, og hvert tiende sekund – uden at vinduet hænger imens.

- **Fejl** spærrer starten, f.eks. en delt mappe, der ikke findes længere, et afbrudt netværksdrev, en server, der ikke kan nås, mere hukommelse end der er installeret, eller en indstilling, som en gruppepolitik spærrer. Hver meddelelse fortæller, hvordan du retter fejlen.
- **Advarsler** tillader starten efter en forespørgsel, f.eks. ved skriveadgang til en delt mappe, til et netværksdrev eller til et USB-drev.

## Mens sandkassen kører {#while-the-sandbox-is-running}

Der kan kun køre **én** sandkasse ad gangen. Statuslinjen i Isolarium viser den kørende sandkasse og tilbyder **Stop** og **Åbn vindue**.

> **Bemærk:** Når du lukker sandkassens vindue, stoppes sandkassen ikke – den kører videre i baggrunden og optager hukommelse. Du stopper den med **Stop** på statuslinjen eller **Sluk** på værktøjslinjen. Alle programmer og ændringer i sandkassen går tabt; de delte mapper på din computer bevares.

## Tilføj en eksisterende profil {#adding-an-existing-profile}

Hvis du allerede har en `.wsb`-fil (f.eks. fra en kollega), overfører du den med **Ny** › **Sandkasse** › **Tilføj eksisterende profil (.wsb) …**.

![En eksisterende .wsb-fil kontrolleres før overførslen.](../images/en/09-sandbox-hinzufuegen.png){width=12cm}

Isolarium kontrollerer filen først: format, ukendte poster, delte mapper og logonkommando. Vær især opmærksom på delte mapper med skriveadgang og på en logonkommando – begge dele bør komme fra en pålidelig kilde. Med **Tilføj** kopieres filen uændret til profilmappen i Isolarium; originalen forbliver, som den er.

> **Tip:** Uden den nye version af Windows Sandbox (kommandoen `wsb.exe`) starter Isolarium profiler via en `.wsb`-fil. Sandkassen kan så kun stoppes fra sit eget vindue. Et opdateret Windows 11 har den nye version med.
