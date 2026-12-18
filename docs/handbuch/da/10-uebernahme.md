# Overfør VM’er fra VirtualBox eller VMware {#migrating-vms-from-virtualbox-or-vmware}

Virtuelle maskiner fra **VirtualBox** eller **VMware** kan bruges videre i Hyper-V. Isolarium læser VM’ens indstillinger, konverterer dens harddiske til VHDX-filer og opretter en passende Hyper-V-VM. **Kildefilerne læses kun og ændres aldrig.**

Understøttet er filerne `.vbox` (VirtualBox), `.vmx` (VMware), `.ovf` og `.ova` (eksportformat for begge programmer) samt enkelte harddiske i formaterne `.vdi`, `.vmdk` og `.vhd`.

Vælg **Ny** › **Virtuel maskine** › **Overfør fra VirtualBox/VMware …** og derefter VM’ens fil.

![Overførsel af en VMware-VM: læste værdier, ny VM og kontroller.](../images/en/12-uebernahme.png){width=13cm}

**Kilde** – Isolarium viser, hvad det har læst fra filen: hukommelse, processorer, firmware (BIOS eller UEFI), gæstesystem og harddiske.

**Ny VM** – navnet på den nye VM (det bestemmer også navnene på VHDX-filerne), **Destinationsmappe til VHDX-filerne** og **Generation**. Isolarium foreslår den generation, der passer til kildens firmware.

**Kontroller før start** – Isolarium kontrollerer bl.a., om kilde-VM’en stadig kører, om den har snapshots (kun den aktuelle tilstand overføres), om der er nok ledig plads, og om det gamle programs gæsteudvidelser bør fjernes.

Med **Konvertér og opret VM …** konverterer Isolarium harddiskene til dynamisk voksende VHDX-filer. Derefter åbnes dialogboksen »Ny virtuel maskine« med de overførte værdier. Netværket er bevidst slået fra; vælg en switch efter behov.

> **Bemærk:** Til `.vdi`- og `.vmdk`-harddiske har Isolarium brug for værktøjet **qemu-img** fra det frie program QEMU. Det er ikke en del af Isolarium; hvis det mangler, tilbyder Isolarium at installere det med winget.

> **Tip:** Afinstaller først »VirtualBox Guest Additions« eller »VMware Tools« i den gamle VM. I Hyper-V er de overflødige og kan forstyrre ved den første start.
