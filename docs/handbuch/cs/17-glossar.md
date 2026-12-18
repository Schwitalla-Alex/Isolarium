# Glosář {#glossary}

**Bitová kopie (bitová kopie systému)**
: Kopie běžícího systému Windows ve formě virtuálního pevného disku (VHDX), vytvořená pomocí Disk2vhd. Lze z ní vytvořit virtuální počítač.

**Default Switch**
: Virtuální přepínač, který Windows s Hyper-V vytvoří automaticky. Přes něj se virtuální počítače dostanou na internet prostřednictvím připojení vašeho počítače.

**Disk2vhd**
: Bezplatný program od Microsoftu (Sysinternals), který zkopíruje běžící systém Windows do souboru VHDX.

**Export (export Hyper-V)**
: Záloha virtuálního počítače včetně disků a kontrolních bodů v jedné složce, vytvořená příkazem „Exportovat“ ve Správci technologie Hyper-V.

**Generace**
: Typ virtuálního počítače Hyper-V. Generace 2 (UEFI) pro všechny aktuální systémy, generace 1 (BIOS) jen pro velmi staré. Po vytvoření ji už nelze změnit.

**Hostovaný operační systém**
: Operační systém, který běží ve virtuálním počítači – na rozdíl od vašeho vlastního systému Windows, *hostitele*.

**Hyper-V**
: Technologie pro virtuální počítače vestavěná ve Windows 11 Pro, Enterprise a Education.

**Kontrolní bod**
: Zachycený stav virtuálního počítače, ke kterému se můžete později vrátit – jako bod obnovení. Nenahrazuje zálohování dat.

**Profil (profil sandboxu)**
: Uložená nastavení sandboxu jako soubor `.wsb`.

**Přepínač (virtuální přepínač)**
: Virtuální síťový rozbočovač v Hyper-V, přes který se virtuální počítače dostanou do sítě.

**Převzetí (z VirtualBox nebo VMware)**
: Přenesení virtuálního počítače z VirtualBox nebo VMware do Hyper-V: Isolarium převede jeho disky pomocí qemu-img na VHDX a vytvoří nový virtuální počítač s načtenými hodnotami. Zdroj se jen čte.

**qemu-img**
: Nástroj ze svobodného programu QEMU, který převádí disky z VirtualBox a VMware.

**Sandbox (Windows Sandbox)**
: Čistý, oddělený systém Windows, který při zastavení beze stopy zmizí.

**Sdílená složka**
: Složka nebo jednotka vašeho počítače, kterou smí sandbox vidět. Ve výchozím nastavení jen pro čtení.

**SmartScreen**
: Ochranná funkce systému Windows, která varuje před neznámými, nepodepsanými programy.

**Soubor ISO**
: Bitová kopie instalačního DVD, například se systémem Windows nebo Linux. Slouží jako instalační médium virtuálního počítače.

**Soubor .wsb**
: Konfigurační soubor funkce Windows Sandbox. Poklikáním se spustí sandbox s těmito nastaveními.

**Správci technologie Hyper-V**
: Skupina uživatelů systému Windows. Její členové smí ovládat Hyper-V, aniž by byli správci.

**TPM (virtuální TPM)**
: Bezpečnostní součást, kterou Windows 11 vyžaduje. Hyper-V ji virtuálnímu počítači poskytuje virtuálně.

**UAC (Řízení uživatelských účtů)**
: Dotaz systému Windows předtím, než se program spustí s právy správce.

**VHDX**
: Formát souborů pro virtuální pevné disky v Hyper-V. *Dynamicky rostoucí* soubor VHDX zabírá jen tolik místa, kolik jeho obsah.

**VM (virtuální počítač)**
: Plnohodnotný počítač, který běží jako program ve vašem počítači.

**winget**
: Správce balíčků systému Windows, pomocí kterého Isolarium na přání nainstaluje Disk2vhd nebo qemu-img.

**Zabezpečené spouštění (Secure Boot)**
: Ochrana, která při spuštění virtuálního počítače povolí jen podepsané spouštěcí programy.
