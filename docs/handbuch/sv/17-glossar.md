# Ordlista {#glossary}

**Avbildning (systemavbildning)**
: En kopia av det Windows som körs, i form av en virtuell hårddisk (VHDX), skapad med Disk2vhd. Från den kan en virtuell dator skapas.

**Default Switch**
: En virtuell växel som Windows skapar automatiskt med Hyper-V. Via den kommer virtuella datorer ut på internet genom din dators anslutning.

**Delad mapp**
: En mapp eller enhet på din dator som sandlådan får se. Som standard skrivskyddad.

**Disk2vhd**
: Kostnadsfritt program från Microsoft (Sysinternals) som kopierar ett Windows som körs till en VHDX-fil.

**Export (Hyper-V-export)**
: En säkerhetskopia av en virtuell dator med hårddiskar och kontrollpunkter i en mapp, skapad med ”Exportera” i Hyper-V-hanteraren.

**Generation**
: Typ av virtuell dator i Hyper-V. Generation 2 (UEFI) för alla aktuella system, generation 1 (BIOS) bara för mycket gamla. Kan inte ändras efter att den virtuella datorn har skapats.

**Gästoperativsystem**
: Operativsystemet som körs i en virtuell dator – till skillnad från ditt eget Windows, *värden*.

**Hyper-V**
: Den teknik för virtuella datorer som är inbyggd i Windows 11 Pro, Enterprise och Education.

**Hyper-V-administratörer**
: En användargrupp i Windows. Dess medlemmar får styra Hyper-V utan att vara administratörer.

**ISO-fil**
: Avbildning av en installations-DVD, till exempel för Windows eller Linux. Används som installationsmedium för en virtuell dator.

**Kontrollpunkt**
: Ett sparat tillstånd för en virtuell dator som du senare kan gå tillbaka till – som en återställningspunkt. Ersätter inte en säkerhetskopia.

**Migrering (från VirtualBox eller VMware)**
: Att flytta en virtuell dator från VirtualBox eller VMware till Hyper-V: Isolarium konverterar dess hårddiskar till VHDX med qemu-img och skapar en ny virtuell dator med de lästa värdena. Källan läses bara.

**Profil (sandlådeprofil)**
: De sparade inställningarna för en sandlåda som `.wsb`-fil.

**qemu-img**
: Verktyg från det fria programmet QEMU som konverterar hårddiskar från VirtualBox och VMware.

**Sandlåda (Windows-sandlåda)**
: Ett nytt, isolerat Windows som försvinner spårlöst när det stoppas.

**SmartScreen**
: Skyddsfunktion i Windows som varnar för okända, osignerade program.

**Säker start (Secure Boot)**
: Skydd som bara tillåter signerade startprogram när den virtuella datorn startar.

**TPM (virtuell TPM)**
: En säkerhetskomponent som Windows 11 kräver. Hyper-V tillhandahåller den virtuellt för den virtuella datorn.

**UAC (Kontroll av användarkonto)**
: Frågan som Windows ställer innan ett program startar med administratörsbehörighet.

**VHDX**
: Filformat för virtuella hårddiskar i Hyper-V. En *dynamiskt växande* VHDX tar bara upp så mycket utrymme som dess innehåll.

**VM (virtuell dator)**
: En fullständig dator som körs som ett program på din dator.

**Växel (virtuell växel)**
: En virtuell nätverksfördelare i Hyper-V, via vilken virtuella datorer kommer ut i nätverket.

**winget**
: Pakethanteraren i Windows, med vilken Isolarium vid behov installerar Disk2vhd eller qemu-img.

**.wsb-fil**
: Konfigurationsfil för Windows-sandlåda. Ett dubbelklick startar sandlådan med dessa inställningar.
