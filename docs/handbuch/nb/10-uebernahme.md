# Overfør VM-er fra VirtualBox eller VMware {#migrating-vms-from-virtualbox-or-vmware}

Virtuelle maskiner fra **VirtualBox** eller **VMware** kan brukes videre i Hyper-V. Isolarium leser da innstillingene til VM-en, konverterer harddiskene til VHDX-filer og oppretter en passende Hyper-V-VM. **Kildefilene blir bare lest, aldri endret.**

Støttet er filene `.vbox` (VirtualBox), `.vmx` (VMware), `.ovf` og `.ova` (eksportformatet til begge programmene) samt enkeltstående harddisker i formatene `.vdi`, `.vmdk` og `.vhd`.

Velg **Ny** › **Virtuell maskin** › **Overfør fra VirtualBox/VMware …** og deretter filen til VM-en.

![Overføring av en VMware-VM: leste verdier, ny VM og kontroller.](../images/en/12-uebernahme.png){width=13cm}

**Kilde** – Isolarium viser hva det har lest fra filen: minne, prosessorer, fastvare (BIOS eller UEFI), gjesteoperativsystem og harddisker.

**Ny VM** – navnet på den nye VM-en (det bestemmer også navnene på VHDX-filene), **Målmappe for VHDX-filene** og **Generasjon**. Isolarium foreslår generasjonen som passer til fastvaren i kilden.

**Kontroller før start** – Isolarium kontrollerer blant annet om kilde-VM-en fortsatt kjører, om den har øyeblikksbilder (bare den nåværende tilstanden overføres), om det er nok ledig plass, og om gjesteutvidelsene fra det gamle programmet bør fjernes.

Med **Konverter og opprett VM …** konverterer Isolarium harddiskene til dynamisk voksende VHDX-filer. Deretter åpnes dialogboksen «Ny virtuell maskin» med de overførte verdiene. Nettverket er da bevisst av; velg en svitsj ved behov.

> **Merknad:** For `.vdi`- og `.vmdk`-harddisker trenger Isolarium verktøyet **qemu-img** fra det frie programmet QEMU. Det er ikke en del av Isolarium; hvis det mangler, tilbyr Isolarium å installere det med winget.

> **Tips:** Avinstaller «VirtualBox Guest Additions» eller «VMware Tools» i den gamle VM-en først. I Hyper-V er de overflødige og kan skape problemer ved første oppstart.
