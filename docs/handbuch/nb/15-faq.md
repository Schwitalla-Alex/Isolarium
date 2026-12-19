# Vanlige spørsmål {#frequently-asked-questions}

**Koster Isolarium noe?**
Nei. Isolarium er fri programvare under Apache License 2.0 og forblir gratis – uten reklame og uten abonnement.

**Fungerer Isolarium på Windows 11 Home?**
Nei. Windows 11 Home inneholder verken Hyper-V eller Windows Sandbox. Isolarium kan riktignok installeres, men kan ikke administrere noe der.

**Trenger jeg administratorrettigheter?**
Ikke for installasjonen «Bare for meg»; installasjonen «For alle brukere» ber om dem én gang. For å arbeide med VM-er trenger du enten administratorrettigheter eller medlemskap i gruppen «Hyper-V-administratorer» (anbefales). Sandkassen fungerer uten begge deler.

**Endrer Isolarium de eksisterende VM-ene mine?**
Bare når du uttrykkelig ber om det, for eksempel med **Start**, **Bruk kontrollpunkt** eller **Slett**. Før hvert trinn som sletter eller overskriver noe, spør Isolarium deg.

**Kan jeg fortsatt bruke Hyper-V-behandling?**
Ja. Isolarium arbeider med de samme VM-ene som Hyper-V-behandling. Endringer i det ene programmet vises i det andre etter neste oppdatering.

**Hva er forskjellen mellom en VM og sandkassen?**
En VM er en permanent datamaskin: Det du installerer i den, blir bevart. Den kan ha et hvilket som helst operativsystem. Sandkassen er alltid et nytt Windows som forsvinner sporløst når du stopper den – ideelt for engangsoppgaver med risiko.

**Blir filene mine fra sandkassen bevart?**
Bare hvis du lagrer dem i en delt mappe **med skrivetilgang**. Alt annet forsvinner når sandkassen stoppes.

**Kan jeg starte to sandkasser samtidig?**
Nei, Windows tillater bare én sandkasse om gangen.

**Hvor lagrer Isolarium innstillingene mine?**
I mappen `%LOCALAPPDATA%\Isolarium`. Se kapittelet [Avinstallering og datamappe](#uninstalling-and-the-data-folder).

**Kan jeg ta med Isolarium på en USB-minnepinne?**
Den bærbare versjonen (ZIP) kjører uten installasjon. Innstillingene ligger likevel alltid i brukerprofilen på den aktuelle datamaskinen.

**Sender Isolarium data til Internett?**
Nei. Isolarium inneholder ingen telemetri. Programmet går bare ut på Internett når du selv setter noe i gang – for eksempel **Rapporter oversettelsesfeil** (åpner nettleseren) eller installasjonen av Disk2vhd eller qemu-img med winget.

**Finnes Isolarium også på norsk?**
Ja – Isolarium finnes på 25 språk, blant dem norsk (bokmål, maskinoversatt) og engelsk (kontrollert manuelt). Du bytter språk nederst til høyre på statuslinjen (se kapittelet [Språk](#languages)).
