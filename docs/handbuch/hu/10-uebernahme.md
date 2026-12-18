# Virtuális gépek átvétele a VirtualBox vagy a VMware programból {#migrating-vms-from-virtualbox-or-vmware}

A **VirtualBox** vagy a **VMware** programban létrehozott virtuális gépek a Hyper-V szolgáltatásban tovább használhatók. Az Isolarium ehhez beolvassa a virtuális gép beállításait, VHDX-fájlokká konvertálja a merevlemezeit, és létrehoz egy megfelelő Hyper-V virtuális gépet. **A forrásfájlokat közben csak olvassa, soha nem módosítja.**

Támogatottak a `.vbox` (VirtualBox), a `.vmx` (VMware), valamint az `.ovf` és az `.ova` (mindkét program exportformátuma) kiterjesztésű fájlok, továbbá az egyes merevlemezek `.vdi`, `.vmdk` és `.vhd` formátumban.

Válassza az **Új** › **Virtuális gép** › **Átvétel innen: VirtualBox/VMware …** lehetőséget, majd a virtuális gép fájlját.

![VMware virtuális gép átvétele: beolvasott értékek, új virtuális gép és ellenőrzések.](../images/en/12-uebernahme.png){width=13cm}

**Forrás** – az Isolarium megmutatja, mit olvasott be a fájlból: memória, processzorok, belső vezérlőprogram (BIOS vagy UEFI), vendég operációs rendszer és merevlemezek.

**Új virtuális gép** – az új virtuális gép neve (ez határozza meg a VHDX-fájlok nevét is), a **Célmappa a VHDX-fájlok számára** és a **Generáció**. Az Isolarium a forrás belső vezérlőprogramjához illő generációt javasol.

**Ellenőrzések indítás előtt** – az Isolarium többek között azt ellenőrzi, hogy a forrás virtuális gép fut-e még, vannak-e pillanatképei (csak az aktuális állapot kerül átvételre), van-e elég szabad hely, és el kellene-e távolítani a régi program vendégbővítményeit.

A **Konvertálás és VM létrehozása …** gombbal az Isolarium dinamikusan bővülő VHDX-fájlokká konvertálja a merevlemezeket. Ezután megnyílik az „Új virtuális gép” párbeszédpanel az átvett értékekkel. A hálózat ekkor szándékosan ki van kapcsolva; szükség esetén válasszon ki egy kapcsolót.

> **Megjegyzés:** A `.vdi` és `.vmdk` formátumú merevlemezekhez az Isolarium programnak szüksége van a szabad QEMU program **qemu-img** eszközére. Ez nem része az Isolarium programnak; ha hiányzik, az Isolarium felajánlja a telepítését a winget segítségével.

> **Tipp:** A régi virtuális gépen előbb távolítsa el a „VirtualBox Guest Additions”, illetve a „VMware Tools” csomagot. A Hyper-V rendszerben ezekre nincs szükség, és az első indításkor zavarhatnak.
