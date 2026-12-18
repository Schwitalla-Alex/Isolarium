# Woordenlijst {#glossary}

**.wsb-bestand**
: Configuratiebestand van Windows Sandbox. Een dubbelklik start de sandbox met deze instellingen.

**Controlepunt**
: Een vastgelegde toestand van een VM waarnaar je later kunt terugkeren – zoals een herstelpunt. Geen vervanging voor een back-up.

**Default Switch**
: Een virtuele switch die Windows met Hyper-V automatisch maakt. Daarmee komen VM’s via de verbinding van je computer op internet.

**Disk2vhd**
: Gratis programma van Microsoft (Sysinternals) dat een actieve Windows naar een VHDX-bestand kopieert.

**Export (Hyper-V-export)**
: Een back-up van een VM inclusief harde schijven en controlepunten in een map, gemaakt met “Exporteren” in Hyper-V-beheer.

**Gastbesturingssysteem**
: Het besturingssysteem dat in een VM draait – in tegenstelling tot je eigen Windows, de *host*.

**Gedeelde map**
: Een map of station van je computer dat de sandbox mag zien. Standaard alleen-lezen.

**Generatie**
: Bouwwijze van een Hyper-V-VM. Generatie 2 (UEFI) voor alle actuele systemen, generatie 1 (BIOS) alleen voor zeer oude. Kan na het maken niet meer worden gewijzigd.

**Hyper-V**
: De in Windows 11 Pro, Enterprise en Education ingebouwde technologie voor virtuele machines.

**Hyper-V-administrators**
: Een gebruikersgroep van Windows. De leden ervan mogen Hyper-V besturen zonder administrator te zijn.

**Image (systeemimage)**
: Een kopie van de actieve Windows als virtuele harde schijf (VHDX), gemaakt met Disk2vhd. Daarvan kan een VM worden gemaakt.

**ISO-bestand**
: Image van een installatie-dvd, bijvoorbeeld van Windows of Linux. Dient als installatiemedium van een VM.

**Overname (uit VirtualBox of VMware)**
: Een VM uit VirtualBox of VMware naar Hyper-V halen: Isolarium converteert de harde schijven met qemu-img naar VHDX en maakt een nieuwe VM met de gelezen waarden. De bron wordt alleen gelezen.

**Profiel (sandboxprofiel)**
: De opgeslagen instellingen van een sandbox als `.wsb`-bestand.

**qemu-img**
: Hulpprogramma uit het vrije programma QEMU dat harde schijven van VirtualBox en VMware converteert.

**Sandbox (Windows Sandbox)**
: Een nieuwe, afgeschermde Windows die bij het stoppen spoorloos verdwijnt.

**Secure Boot (beveiligd opstarten)**
: Beveiliging die bij de start van de VM alleen ondertekende opstartprogramma’s toestaat.

**SmartScreen**
: Beveiligingsfunctie van Windows die waarschuwt voor onbekende, niet-ondertekende programma’s.

**Switch (virtuele switch)**
: Een virtuele netwerkverdeler in Hyper-V waarmee VM’s op het netwerk komen.

**TPM (virtuele TPM)**
: Een beveiligingschip die Windows 11 vereist. Hyper-V stelt hem virtueel beschikbaar aan de VM.

**UAC (Gebruikersaccountbeheer)**
: De vraag van Windows om bevestiging voordat een programma met administratorrechten start.

**VHDX**
: Bestandsindeling voor virtuele harde schijven in Hyper-V. Een *dynamisch groeiende* VHDX neemt maar zoveel ruimte in als de inhoud.

**VM (virtuele machine)**
: Een volledige computer die als programma op je computer draait.

**winget**
: Het pakketbeheer van Windows, waarmee Isolarium op verzoek Disk2vhd of qemu-img installeert.
