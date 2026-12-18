# Ordliste {#glossary}

**Billede (systembillede)**
: En kopi af det kørende Windows som virtuel harddisk (VHDX), oprettet med Disk2vhd. Ud fra den kan der oprettes en VM.

**Default Switch**
: En virtuel switch, som Windows opretter automatisk sammen med Hyper-V. Via den kommer VM’er på internettet gennem din computers forbindelse.

**Delt mappe**
: En mappe eller et drev på din computer, som sandkassen må se. Som standard skrivebeskyttet.

**Disk2vhd**
: Gratis program fra Microsoft (Sysinternals), der kopierer et kørende Windows til en VHDX-fil.

**Eksport (Hyper-V-eksport)**
: En sikkerhedskopi af en VM med harddiske og kontrolpunkter i en mappe, oprettet med »Eksportér« i Hyper-V-styring.

**Generation**
: En Hyper-V-VM’s type. Generation 2 (UEFI) til alle aktuelle systemer, generation 1 (BIOS) kun til meget gamle. Kan ikke ændres, efter at VM’en er oprettet.

**Gæstesystem**
: Det operativsystem, der kører i en VM – i modsætning til dit eget Windows, *værten*.

**Hyper-V**
: Den teknik til virtuelle maskiner, der er indbygget i Windows 11 Pro, Enterprise og Education.

**Hyper-V-administratorer**
: En brugergruppe i Windows. Dens medlemmer må styre Hyper-V uden at være administratorer.

**ISO-fil**
: Billede af en installations-dvd, f.eks. med Windows eller Linux. Bruges som installationsmedie til en VM.

**Kontrol af brugerkonti (UAC)**
: Windows’ forespørgsel, før et program starter med administratorrettigheder.

**Kontrolpunkt**
: En fastholdt tilstand for en VM, som du senere kan vende tilbage til – som et gendannelsespunkt. Ikke en erstatning for en sikkerhedskopi.

**Overførsel (fra VirtualBox eller VMware)**
: At hente en VM fra VirtualBox eller VMware over i Hyper-V: Isolarium konverterer dens harddiske til VHDX med qemu-img og opretter en ny VM med de læste værdier. Kilden læses kun.

**Profil (sandkasseprofil)**
: En sandkasses gemte indstillinger som `.wsb`-fil.

**qemu-img**
: Værktøj fra det frie program QEMU, der konverterer harddiske fra VirtualBox og VMware.

**Sandkasse (Windows Sandbox)**
: Et nyt, isoleret Windows, der forsvinder sporløst, når det stoppes.

**Sikker start (Secure Boot)**
: Beskyttelse, der kun tillader signerede startprogrammer, når VM’en starter.

**SmartScreen**
: Beskyttelsesfunktion i Windows, der advarer mod ukendte, ikke-signerede programmer.

**Switch (virtuel switch)**
: En virtuel netværksfordeler i Hyper-V, som VM’er kommer på netværket gennem.

**TPM (virtuelt TPM)**
: En sikkerhedskomponent, som Windows 11 kræver. Hyper-V stiller den virtuelt til rådighed for VM’en.

**VHDX**
: Filformat til virtuelle harddiske i Hyper-V. En *dynamisk voksende* VHDX optager kun så meget plads som dens indhold.

**VM (virtuel maskine)**
: En komplet computer, der kører som et program på din computer.

**winget**
: Windows’ pakkehåndtering, som Isolarium bruger til at installere Disk2vhd eller qemu-img, hvis du ønsker det.

**.wsb-fil**
: Konfigurationsfil til Windows Sandbox. Et dobbeltklik starter sandkassen med disse indstillinger.
