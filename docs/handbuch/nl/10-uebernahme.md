# VM’s overnemen uit VirtualBox of VMware {#migrating-vms-from-virtualbox-or-vmware}

Virtuele machines uit **VirtualBox** of **VMware** kun je in Hyper-V verder gebruiken. Isolarium leest daarvoor de instellingen van de VM, converteert de harde schijven naar VHDX-bestanden en maakt een passende Hyper-V-VM. **De bronbestanden worden daarbij alleen gelezen, nooit gewijzigd.**

Ondersteund worden de bestanden `.vbox` (VirtualBox), `.vmx` (VMware), `.ovf` en `.ova` (exportindeling van beide programma’s) en losse harde schijven in de indeling `.vdi`, `.vmdk` en `.vhd`.

Kies **Nieuw** › **Virtuele machine** › **Overnemen uit VirtualBox/VMware …** en daarna het bestand van de VM.

![Overname van een VMware-VM: gelezen waarden, nieuwe VM en controles.](../images/en/12-uebernahme.png){width=13cm}

**Bron** – Isolarium toont wat het uit het bestand heeft gelezen: geheugen, processors, firmware (BIOS of UEFI), gastbesturingssysteem en harde schijven.

**Nieuwe VM** – de naam van de nieuwe VM (die ook de namen van de VHDX-bestanden bepaalt), de **Doelmap voor de VHDX-bestanden** en de **Generatie**. Isolarium stelt de generatie voor die past bij de firmware van de bron.

**Controles vooraf** – Isolarium controleert onder meer of de bron-VM nog actief is, of hij momentopnamen heeft (alleen de huidige status wordt overgenomen), of er genoeg vrije ruimte is en of de gastuitbreidingen van het oude programma moeten worden verwijderd.

Met **Converteren en VM maken …** converteert Isolarium de harde schijven naar dynamisch groeiende VHDX-bestanden. Daarna wordt het dialoogvenster “Nieuwe virtuele machine” geopend met de overgenomen waarden. Het netwerk staat daarbij bewust uit; kies zo nodig een switch.

> **Opmerking:** Voor `.vdi`- en `.vmdk`-schijven heeft Isolarium het hulpprogramma **qemu-img** uit het vrije programma QEMU nodig. Het hoort niet bij Isolarium; ontbreekt het, dan biedt Isolarium aan het met winget te installeren.

> **Tip:** Verwijder in de oude VM eerst de “VirtualBox Guest Additions” of de “VMware Tools”. In Hyper-V zijn ze overbodig en kunnen ze bij de eerste start storen.
