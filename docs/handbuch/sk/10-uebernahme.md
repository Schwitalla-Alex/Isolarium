# Prevzatie virtuálnych počítačov z VirtualBox alebo VMware {#migrating-vms-from-virtualbox-or-vmware}

Virtuálne počítače z programov **VirtualBox** alebo **VMware** môžete ďalej používať v Hyper-V. Isolarium na to načíta nastavenia virtuálneho počítača, skonvertuje jeho pevné disky na súbory VHDX a vytvorí zodpovedajúci virtuálny počítač Hyper-V. **Zdrojové súbory sa pritom iba čítajú, nikdy sa nemenia.**

Podporované sú súbory `.vbox` (VirtualBox), `.vmx` (VMware), `.ovf` a `.ova` (formát exportu oboch programov), ako aj jednotlivé pevné disky vo formáte `.vdi`, `.vmdk` a `.vhd`.

Vyberte **Nový** › **Virtuálny počítač** › **Prevziať z VirtualBox/VMware …** a potom súbor virtuálneho počítača.

![Prevzatie virtuálneho počítača VMware: načítané hodnoty, nový virtuálny počítač a kontroly.](../images/en/12-uebernahme.png){width=13cm}

**Zdroj** – Isolarium ukáže, čo zo súboru načítalo: pamäť, procesory, firmvér (BIOS alebo UEFI), hosťovský systém a pevné disky.

**Nový VM** – názov nového virtuálneho počítača (určuje aj názvy súborov VHDX), **Cieľový priečinok pre súbory VHDX** a **Generácia**. Isolarium navrhne generáciu podľa firmvéru zdroja.

**Kontroly pred spustením** – Isolarium okrem iného kontroluje, či zdrojový virtuálny počítač ešte beží, či má snímky (prevezme sa iba aktuálny stav), či je dosť voľného miesta a či by sa mali odstrániť rozšírenia hosťa z pôvodného programu.

Tlačidlom **Skonvertovať a vytvoriť VM …** Isolarium skonvertuje pevné disky na dynamicky rastúce súbory VHDX. Potom sa otvorí dialógové okno „Nový virtuálny počítač“ s prevzatými hodnotami. Sieť je pritom zámerne vypnutá; v prípade potreby vyberte prepínač.

> **Poznámka:** Pre pevné disky `.vdi` a `.vmdk` potrebuje Isolarium nástroj **qemu-img** z bezplatného programu QEMU. Nie je súčasťou aplikácie Isolarium; ak chýba, Isolarium ponúkne jeho inštaláciu pomocou winget.

> **Tip:** V starom virtuálnom počítači najprv odinštalujte „VirtualBox Guest Additions“, resp. „VMware Tools“. V Hyper-V sú zbytočné a pri prvom spustení môžu prekážať.
