# Ordliste {#glossary}

**Bilde (systembilde)**
: En kopi av Windows som kjører, i form av en virtuell harddisk (VHDX), opprettet med Disk2vhd. Fra den kan du opprette en VM.

**Brukerkontokontroll (UAC)**
: Forespørselen fra Windows før et program starter med administratorrettigheter.

**Default Switch**
: En virtuell svitsj som Windows oppretter automatisk sammen med Hyper-V. Via den kommer VM-er ut på Internett gjennom tilkoblingen til datamaskinen din.

**Delt mappe**
: En mappe eller stasjon på datamaskinen din som sandkassen får se. Som standard skrivebeskyttet.

**Disk2vhd**
: Gratis program fra Microsoft (Sysinternals) som kopierer et Windows som kjører, til en VHDX-fil.

**Eksport (Hyper-V-eksport)**
: En sikkerhetskopi av en VM med harddisker og kontrollpunkter i en mappe, opprettet med «Eksporter» i Hyper-V-behandling.

**Generasjon**
: Typen Hyper-V-VM. Generasjon 2 (UEFI) for alle nåværende systemer, generasjon 1 (BIOS) bare for svært gamle. Kan ikke endres etter at VM-en er opprettet.

**Gjesteoperativsystem**
: Operativsystemet som kjører i en VM – til forskjell fra ditt eget Windows, *verten*.

**Hyper-V**
: Teknikken for virtuelle maskiner som er innebygd i Windows 11 Pro, Enterprise og Education.

**Hyper-V-administratorer**
: En brukergruppe i Windows. Medlemmene kan styre Hyper-V uten å være administrator.

**ISO-fil**
: Bilde av en installasjons-DVD, for eksempel for Windows eller Linux. Brukes som installasjonsmedium for en VM.

**Kontrollpunkt**
: En lagret tilstand for en VM som du senere kan gå tilbake til – som et gjenopprettingspunkt. Ingen erstatning for sikkerhetskopiering.

**Overføring (fra VirtualBox eller VMware)**
: Hente en VM fra VirtualBox eller VMware til Hyper-V: Isolarium konverterer harddiskene med qemu-img til VHDX og oppretter en ny VM med de leste verdiene. Kilden blir bare lest.

**Profil (sandkasseprofil)**
: De lagrede innstillingene for en sandkasse som `.wsb`-fil.

**qemu-img**
: Verktøy fra det frie programmet QEMU som konverterer harddisker fra VirtualBox og VMware.

**Sandkasse (Windows Sandbox)**
: Et nytt, avskjermet Windows som forsvinner sporløst når det stoppes.

**Sikker oppstart (Secure Boot)**
: Beskyttelse som bare tillater signerte oppstartsprogrammer når VM-en starter.

**SmartScreen**
: Beskyttelsesfunksjon i Windows som advarer mot ukjente, usignerte programmer.

**Svitsj (virtuell svitsj)**
: En virtuell nettverksfordeler i Hyper-V som VM-er kommer ut på nettverket gjennom.

**TPM (virtuell TPM)**
: En sikkerhetskomponent som Windows 11 krever. Hyper-V stiller den virtuelt til rådighet for VM-en.

**VHDX**
: Filformat for virtuelle harddisker i Hyper-V. En *dynamisk voksende* VHDX bruker bare så mye plass som innholdet.

**VM (virtuell maskin)**
: En komplett datamaskin som kjører som et program på datamaskinen din.

**winget**
: Pakkebehandlingen i Windows, som Isolarium bruker til å installere Disk2vhd eller qemu-img når du ønsker det.

**.wsb-fil**
: Konfigurasjonsfil for Windows Sandbox. Et dobbeltklikk starter sandkassen med disse innstillingene.
