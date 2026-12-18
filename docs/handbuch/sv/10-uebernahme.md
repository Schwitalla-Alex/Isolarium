# Migrera virtuella datorer från VirtualBox eller VMware {#migrating-vms-from-virtualbox-or-vmware}

Virtuella datorer från **VirtualBox** eller **VMware** kan fortsätta att användas i Hyper-V. Isolarium läser då den virtuella datorns inställningar, konverterar dess hårddiskar till VHDX-filer och skapar en motsvarande virtuell dator i Hyper-V. **Källfilerna läses bara, de ändras aldrig.**

Filerna `.vbox` (VirtualBox), `.vmx` (VMware), `.ovf` och `.ova` (exportformat för båda programmen) stöds, liksom enskilda hårddiskar i formaten `.vdi`, `.vmdk` och `.vhd`.

Välj **Ny** › **Virtuell dator** › **Migrera från VirtualBox/VMware …** och sedan den virtuella datorns fil.

![Migrering av en virtuell dator från VMware: lästa värden, ny virtuell dator och kontroller.](../images/en/12-uebernahme.png){width=13cm}

**Källa** – Isolarium visar vad det har läst från filen: minne, processorer, inbyggd programvara (BIOS eller UEFI), gästoperativsystem och hårddiskar.

**Ny VM** – namnet på den nya virtuella datorn (det bestämmer även namnen på VHDX-filerna), **Målmapp för VHDX-filerna** och **Generation**. Isolarium föreslår den generation som passar källans inbyggda programvara.

**Kontroller före start** – Isolarium kontrollerar bland annat om den virtuella källdatorn fortfarande körs, om den har ögonblicksbilder (bara det aktuella tillståndet migreras), om det finns tillräckligt mycket ledigt utrymme och om det gamla programmets gästtillägg bör tas bort.

Med **Konvertera och skapa VM …** konverterar Isolarium hårddiskarna till dynamiskt växande VHDX-filer. Därefter öppnas dialogrutan ”Ny virtuell dator” med de övertagna värdena. Nätverket är då avsiktligt avstängt; välj en växel vid behov.

> **Anmärkning:** För `.vdi`- och `.vmdk`-hårddiskar behöver Isolarium verktyget **qemu-img** från det fria programmet QEMU. Det ingår inte i Isolarium; om det saknas erbjuder Isolarium att installera det med winget.

> **Tips:** Avinstallera först ”VirtualBox Guest Additions” respektive ”VMware Tools” i den gamla virtuella datorn. I Hyper-V behövs de inte och de kan störa vid den första starten.
