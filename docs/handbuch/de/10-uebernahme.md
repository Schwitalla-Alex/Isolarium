# VMs aus VirtualBox oder VMware übernehmen

Virtuelle Maschinen aus **VirtualBox** oder **VMware** lassen sich in Hyper-V weiterverwenden. Isolarium liest dazu die Einstellungen der VM, wandelt ihre Festplatten in VHDX-Dateien um und legt eine passende Hyper-V-VM an. **Die Quelldateien werden dabei nur gelesen, nie verändert.**

Unterstützt werden die Dateien `.vbox` (VirtualBox), `.vmx` (VMware), `.ovf` und `.ova` (Exportformat beider Programme) sowie einzelne Festplatten im Format `.vdi`, `.vmdk` und `.vhd`.

Wählen Sie **Neu** › **Virtuelle Maschine** › **Von VirtualBox/VMware übernehmen …** und anschließend die Datei der VM.

![Übernahme einer VMware-VM: gelesene Werte, neue VM und Prüfungen.](../images/de/12-uebernahme.png){width=13cm}

**Quelle** – Isolarium zeigt, was es aus der Datei gelesen hat: Arbeitsspeicher, Prozessoren, Firmware (BIOS oder UEFI), Gastsystem und Festplatten.

**Neue VM** – Name der neuen VM (er bestimmt auch die Namen der VHDX-Dateien), der **Zielordner für die VHDX-Dateien** und die **Generation**. Isolarium schlägt die Generation passend zur Firmware der Quelle vor.

**Prüfungen vor dem Start** – Isolarium prüft unter anderem, ob die Quell-VM noch läuft, ob sie Snapshots hat (übernommen wird nur der aktuelle Stand), ob genügend Platz frei ist und ob die Gasterweiterungen des alten Programms entfernt werden sollten.

Mit **Umwandeln und VM anlegen …** wandelt Isolarium die Festplatten in dynamisch wachsende VHDX-Dateien um. Danach öffnet sich der Dialog „Neue virtuelle Maschine“ mit den übernommenen Werten. Das Netzwerk ist dabei bewusst aus; wählen Sie bei Bedarf einen Switch aus.

> **Hinweis:** Für `.vdi`- und `.vmdk`-Festplatten braucht Isolarium das Werkzeug **qemu-img** aus dem freien Programm QEMU. Es gehört nicht zu Isolarium; fehlt es, bietet Isolarium die Installation mit winget an.

> **Tipp:** Deinstallieren Sie in der alten VM vorher die „VirtualBox Guest Additions“ bzw. die „VMware Tools“. In Hyper-V sind sie überflüssig und können beim ersten Start stören.
