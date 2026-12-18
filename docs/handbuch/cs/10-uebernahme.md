# Převzetí virtuálních počítačů z VirtualBox nebo VMware {#migrating-vms-from-virtualbox-or-vmware}

Virtuální počítače z programů **VirtualBox** nebo **VMware** lze dál používat v Hyper-V. Isolarium k tomu přečte nastavení virtuálního počítače, převede jeho disky na soubory VHDX a vytvoří odpovídající virtuální počítač Hyper-V. **Zdrojové soubory se přitom jen čtou, nikdy se nemění.**

Podporovány jsou soubory `.vbox` (VirtualBox), `.vmx` (VMware), `.ovf` a `.ova` (formát exportu obou programů) a také jednotlivé disky ve formátu `.vdi`, `.vmdk` a `.vhd`.

Zvolte **Nový** › **Virtuální počítač** › **Převzít z VirtualBox/VMware …** a potom soubor virtuálního počítače.

![Převzetí virtuálního počítače VMware: načtené hodnoty, nový virtuální počítač a kontroly.](../images/en/12-uebernahme.png){width=13cm}

**Zdroj** – Isolarium ukáže, co ze souboru přečetlo: paměť, procesory, firmware (BIOS nebo UEFI), hostovaný operační systém a disky.

**Nový virtuální počítač** – název nového virtuálního počítače (určuje i názvy souborů VHDX), **Cílová složka pro soubory VHDX** a **Generace**. Isolarium navrhne generaci odpovídající firmwaru zdroje.

**Kontroly před spuštěním** – Isolarium mimo jiné zkontroluje, zda zdrojový virtuální počítač ještě běží, zda má snímky (převezme se jen aktuální stav), zda je volné dostatečné místo a zda by se měla odebrat rozšíření hosta ze starého programu.

Tlačítkem **Převést a vytvořit VM …** převede Isolarium disky na dynamicky rostoucí soubory VHDX. Potom se otevře dialogové okno „Nový virtuální počítač“ s převzatými hodnotami. Síť je přitom záměrně vypnutá; v případě potřeby vyberte přepínač.

> **Poznámka:** Pro disky `.vdi` a `.vmdk` potřebuje Isolarium nástroj **qemu-img** z bezplatného programu QEMU. Není součástí Isolarium; pokud chybí, Isolarium nabídne jeho instalaci pomocí winget.

> **Tip:** Ve starém virtuálním počítači nejprve odinstalujte „VirtualBox Guest Additions“, případně „VMware Tools“. V Hyper-V jsou zbytečné a při prvním spuštění mohou překážet.
