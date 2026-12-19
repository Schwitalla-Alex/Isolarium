# Systembillede {#system-image}

Et systembillede er en kopi af dit kørende Windows som virtuel harddisk (VHDX). Ud fra det kan du senere oprette en VM – f.eks. for at kunne blive ved med at bruge en gammel computer med alle dens programmer, efter at den er udfaset.

Isolarium bruger det gratis program **Disk2vhd** fra Microsoft (Sysinternals) til det. Det er ikke en del af Isolarium; hvis det mangler, tilbyder Isolarium at installere det.

> **Vigtigt – læs dette før det første billede:**
>
> - Billedet indeholder **alle data** på denne computer – dokumenter, gemte adgangskoder, certifikater – og det **ukrypteret**. Beskyt VHDX-filen tilsvarende, og giv den ikke videre.
> - På en arbejdscomputer skal en sådan kopi eventuelt aftales internt i virksomheden (f.eks. med it-afdelingen).
> - En VM fra billedet har samme computernavn og samme domænemedlemskab som din computer. Den må derfor **ikke komme på samme netværk** – Isolarium opretter den uden netværk.
> - Åbn ikke VHDX-filen med et dobbeltklik på din computer før VM’ens første start. Det tilknytter den som drev og kan ændre startkonfigurationen.

## Opret et billede {#creating-an-image}

Vælg **Ny** › **Systembillede** › **Opret ny …**.

![Dialogboksen »Opret systembillede« med kontrollerne før start.](../images/en/10-systemabbild.png){width=13cm}

1. **Destinationsmappe** (Target folder) – vælg med **Gennemse …** (Browse …) en mappe med tilstrækkelig ledig plads, helst på et andet drev eller en ekstern harddisk. **Filnavn** (File name) er udfyldt på forhånd med computernavn og dato.
2. **Kontroller før start** (Checks before starting) – Isolarium kontrollerer, om Disk2vhd findes og er ægte signeret, hvilke diskenheder der hører med i billedet, om BitLocker er aktivt, om destinationsmappen egner sig (filsystem, ledig plads), og hvilke rettigheder der er nødvendige. Med **Kontrollér igen** (Check again) gentager du kontrollen, f.eks. når du har installeret Disk2vhd.

Hvis Disk2vhd mangler, har du tre muligheder: **Installer Disk2vhd (winget)** installerer »Sysinternals Suite« fra Microsoft; **Åbn downloadside** fører til Microsofts side; med **Vælg Disk2vhd-sti …** angiver du en fil, der allerede findes.

Under **Vælg i Disk2vhd** viser Isolarium, hvilke diskenheder du skal markere i Disk2vhd, og hvilke ikke. Klik derefter på **Start**, og bekræft sikkerhedsbemærkningen. Efter forespørgslen fra Kontrol af brugerkonti åbnes Disk2vhd:

1. Markér **Use Vhdx** og **Use Volume Shadow Copy**.
2. Angiv den sti, som Isolarium viser, som **VHD File name** (knappen **Kopiér sti**).
3. Markér kun de diskenheder, som Isolarium nævner, og klik på **Create**.

Imens viser Isolarium et anslået forløb; den nøjagtige status viser Disk2vhd i sit eget vindue. Afhængigt af datamængden tager det fra nogle minutter til flere timer. Billedet er komplet, når Disk2vhd til sidst melder »Completed«.

## Opret en VM fra billedet {#creating-a-vm-from-the-image}

Færdige billeder vises i oversigten med typen **Billede**. Vælg et, og klik på **Opret VM fra billede** (eller i dialogboksen på **Opret VM fra dette billede**). Dialogboksen »Ny virtuel maskine« åbnes med passende standardværdier: generation 2, VHDX-filen som harddisk, sikker start, TPM og **intet netværk**.

Et billede, som du har oprettet et andet sted, føjer du til listen med **Ny** › **Systembillede** › **Tilføj eksisterende billede …**.

> **Bemærk:** Hvis VM’en fra et billede ikke starter, er din computer muligvis stadig installeret i den gamle BIOS-tilstand. Opret i så fald VM’en med **Generation 1**.
