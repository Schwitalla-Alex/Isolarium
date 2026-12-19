# Systembilde {#system-image}

Et systembilde er en kopi av Windows som kjører, i form av en virtuell harddisk (VHDX). Fra det kan du senere opprette en VM – for eksempel for å kunne fortsette å bruke en gammel datamaskin med alle programmene etter at den er tatt ut av bruk.

Isolarium bruker til dette det gratis programmet **Disk2vhd** fra Microsoft (Sysinternals). Det er ikke en del av Isolarium; hvis det mangler, tilbyr Isolarium å installere det.

> **Viktig – les dette før det første bildet:**
>
> - Bildet inneholder **alle data** på denne datamaskinen – dokumenter, lagrede passord, sertifikater – og det **ukryptert**. Beskytt VHDX-filen godt, og ikke gi den videre.
> - På en jobbdatamaskin må en slik kopi eventuelt avklares internt i virksomheten (for eksempel med IT-avdelingen).
> - En VM fra bildet har samme datamaskinnavn og samme domenemedlemskap som datamaskinen din. Den må derfor **ikke kobles til samme nettverk** – Isolarium oppretter den uten nettverk.
> - Ikke åpne VHDX-filen med et dobbeltklikk på datamaskinen din før VM-en startes første gang. Det kobler den til som stasjon og kan endre oppstartskonfigurasjonen.

## Opprett et bilde {#creating-an-image}

Velg **Ny** › **Systembilde** › **Opprett …**.

![Dialogboksen «Opprett systembilde» med kontrollene før start.](../images/en/10-systemabbild.png){width=13cm}

1. **Målmappe** (Target folder) – velg med **Bla gjennom …** (Browse …) en mappe med nok ledig plass, helst på en annen stasjon eller en ekstern harddisk. **Filnavn** (File name) er forhåndsutfylt med datamaskinnavn og dato.
2. **Kontroller før start** (Checks before starting) – Isolarium kontrollerer om Disk2vhd finnes og er ekte signert, hvilke volumer som hører med i bildet, om BitLocker er aktivt, om målmappen egner seg (filsystem, ledig plass) og hvilke rettigheter som trengs. Med **Kontroller på nytt** (Check again) gjentar du kontrollen, for eksempel etter at du har installert Disk2vhd.

Hvis Disk2vhd mangler, har du tre muligheter: **Installer Disk2vhd (winget)** installerer «Sysinternals Suite» fra Microsoft; **Åpne nedlastingssiden** fører til siden til Microsoft; med **Velg Disk2vhd-bane …** angir du en fil som allerede finnes.

Under **Velg i Disk2vhd** viser Isolarium hvilke volumer du skal merke av i Disk2vhd, og hvilke ikke. Klikk deretter på **Start**, og bekreft sikkerhetsmerknaden. Etter forespørselen fra brukerkontokontrollen åpnes Disk2vhd:

1. Merk av for **Use Vhdx** og **Use Volume Shadow Copy**.
2. Skriv inn banen som Isolarium viser, som **VHD File name** (knappen **Kopier bane**).
3. Merk bare av for volumene som Isolarium nevner, og klikk på **Create**.

Isolarium viser imens en anslått fremdrift; den nøyaktige statusen viser Disk2vhd i sitt eget vindu. Avhengig av datamengden tar det fra noen minutter til flere timer. Bildet er fullstendig når Disk2vhd til slutt melder «Completed».

## Opprett en VM fra bildet {#creating-a-vm-from-the-image}

Ferdige bilder vises i oversikten med typen **Bilde**. Velg et, og klikk på **Opprett VM fra bilde** (eller i dialogboksen på **Opprett VM fra dette bildet**). Dialogboksen «Ny virtuell maskin» åpnes med passende standardverdier: generasjon 2, VHDX-filen som harddisk, sikker oppstart, TPM og **ingen nettverk**.

Et bilde som du har opprettet et annet sted, legger du til i listen med **Ny** › **Systembilde** › **Legg til eksisterende bilde …**.

> **Merknad:** Hvis VM-en fra et bilde ikke starter, er datamaskinen din kanskje fortsatt installert i den gamle BIOS-modusen. Opprett da VM-en med **Generasjon 1**.
