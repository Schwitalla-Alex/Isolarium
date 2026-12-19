# Ofte stillede spørgsmål {#frequently-asked-questions}

**Koster Isolarium noget?**
Nej. Isolarium er fri software under Apache-licensen 2.0 og forbliver gratis – uden reklamer og uden abonnement.

**Fungerer Isolarium under Windows 11 Home?**
Nej. Windows 11 Home indeholder hverken Hyper-V eller Windows Sandbox. Isolarium kan godt installeres, men kan ikke administrere noget der.

**Skal jeg have administratorrettigheder?**
Ikke til installationen »Kun for mig«; installationen »For alle brugere« beder én gang om dem. Til arbejdet med VM’er skal du enten have administratorrettigheder eller være medlem af gruppen »Hyper-V-administratorer« (anbefales). Sandkassen fungerer uden begge dele.

**Ændrer Isolarium mine eksisterende VM’er?**
Kun hvis du udtrykkeligt beder om det, f.eks. med **Start**, **Anvend kontrolpunkt** eller **Slet**. Før hvert trin, der sletter eller overskriver noget, spørger Isolarium først.

**Kan jeg stadig bruge Hyper-V-styring?**
Ja. Isolarium arbejder med de samme VM’er som Hyper-V-styring. Ændringer i det ene af de to programmer kan ses i det andet efter næste opdatering.

**Hvad er forskellen på en VM og sandkassen?**
En VM er en permanent computer: Det, du installerer i den, bevares. Den kan have et hvilket som helst operativsystem. Sandkassen er altid et nyt Windows, der forsvinder sporløst, når den stoppes – ideelt til engangsopgaver, der indebærer en risiko.

**Bevares mine filer fra sandkassen?**
Kun hvis du gemmer dem i en delt mappe **med skriveadgang**. Alt andet forsvinder, når sandkassen stoppes.

**Kan jeg starte to sandkasser på samme tid?**
Nej, Windows tillader kun én sandkasse ad gangen.

**Hvor gemmer Isolarium mine indstillinger?**
I mappen `%LOCALAPPDATA%\Isolarium`. Se kapitlet [Afinstallation og datamappe](#uninstalling-and-the-data-folder).

**Kan jeg have Isolarium med på en USB-nøgle?**
Den bærbare version (ZIP) kører uden installation. Indstillingerne ligger dog altid i brugerprofilen på den pågældende computer.

**Sender Isolarium data til internettet?**
Nej. Isolarium indeholder ingen telemetri. Det går kun på internettet, når du selv sætter noget i gang – f.eks. **Rapportér en oversættelsesfejl** (åbner browseren) eller installationen af Disk2vhd eller qemu-img med winget.

**Findes Isolarium også på dansk?**
Ja – Isolarium findes på 25 sprog, herunder dansk (maskinoversat) og engelsk (kontrolleret manuelt). Du kan skifte sprog nederst til højre på statuslinjen (se kapitlet [Sprog](#languages)).
