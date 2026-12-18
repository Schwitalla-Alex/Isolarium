# Slovník pojmov {#glossary}

**Default Switch**
: Virtuálny prepínač, ktorý Windows s Hyper-V vytvorí automaticky. Cez neho sa virtuálne počítače dostanú na internet prostredníctvom pripojenia vášho počítača.

**Disk2vhd**
: Bezplatný program od spoločnosti Microsoft (Sysinternals), ktorý skopíruje spustený Windows do súboru VHDX.

**Export (export Hyper-V)**
: Záloha virtuálneho počítača aj s pevnými diskami a kontrolnými bodmi v priečinku, vytvorená príkazom „Exportovať“ v Správcovi technológie Hyper-V.

**Generácia**
: Typ virtuálneho počítača Hyper-V. Generácia 2 (UEFI) pre všetky aktuálne systémy, generácia 1 (BIOS) iba pre veľmi staré. Po vytvorení sa už nedá zmeniť.

**Hosťovský systém**
: Operačný systém, ktorý beží vo virtuálnom počítači – na rozdiel od vášho vlastného systému Windows, *hostiteľa*.

**Hyper-V**
: Technológia pre virtuálne počítače vstavaná do systémov Windows 11 Pro, Enterprise a Education.

**Kontrola používateľských kont (UAC)**
: Výzva systému Windows pred spustením programu s právami správcu.

**Kontrolný bod**
: Zachytený stav virtuálneho počítača, ku ktorému sa môžete neskôr vrátiť – ako bod obnovenia. Nenahrádza zálohovanie údajov.

**Obraz (obraz systému)**
: Kópia spusteného systému Windows ako virtuálny pevný disk (VHDX), vytvorená pomocou Disk2vhd. Dá sa z nej vytvoriť virtuálny počítač.

**Prepínač (virtuálny prepínač)**
: Virtuálny sieťový rozbočovač v Hyper-V, cez ktorý sa virtuálne počítače dostanú do siete.

**Prevzatie (z VirtualBox alebo VMware)**
: Presunutie virtuálneho počítača z VirtualBox alebo VMware do Hyper-V: Isolarium skonvertuje jeho pevné disky pomocou qemu-img na VHDX a vytvorí nový virtuálny počítač s načítanými hodnotami. Zdroj sa iba číta.

**Profil (profil sandboxu)**
: Uložené nastavenia sandboxu ako súbor `.wsb`.

**qemu-img**
: Nástroj z bezplatného programu QEMU, ktorý konvertuje pevné disky z VirtualBox a VMware.

**Sandbox (Windows Sandbox)**
: Čerstvý, izolovaný Windows, ktorý po ukončení zmizne bez stopy.

**SmartScreen**
: Ochranná funkcia systému Windows, ktorá varuje pred neznámymi, nepodpísanými programami.

**Správcovia technológie Hyper-V**
: Skupina používateľov systému Windows. Jej členovia smú ovládať Hyper-V bez toho, aby boli správcami.

**Súbor ISO**
: Obraz inštalačného disku DVD, napríklad systému Windows alebo Linux. Slúži ako inštalačné médium virtuálneho počítača.

**Súbor .wsb**
: Konfiguračný súbor Windows Sandbox. Dvojitým kliknutím sa spustí sandbox s týmito nastaveniami.

**TPM (virtuálny modul TPM)**
: Bezpečnostný modul, ktorý Windows 11 vyžaduje. Hyper-V ho virtuálnemu počítaču poskytuje virtuálne.

**VHDX**
: Formát súborov pre virtuálne pevné disky v Hyper-V. *Dynamicky rastúci* VHDX zaberá iba toľko miesta, koľko jeho obsah.

**VM (virtuálny počítač)**
: Úplný počítač, ktorý beží ako program na vašom počítači.

**winget**
: Správca balíkov systému Windows, pomocou ktorého Isolarium na požiadanie nainštaluje Disk2vhd alebo qemu-img.

**Zabezpečené spustenie (Secure Boot)**
: Ochrana, ktorá pri spustení virtuálneho počítača povolí iba podpísané spúšťacie programy.

**Zdieľaný priečinok**
: Priečinok alebo jednotka vášho počítača, ktorú smie sandbox vidieť. Predvolene iba na čítanie.
