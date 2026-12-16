# Migrating VMs from VirtualBox or VMware

Virtual machines from **VirtualBox** or **VMware** can continue to be used in Hyper-V. Isolarium reads the settings of the VM, converts its disks into VHDX files and creates a matching Hyper-V VM. **The source files are only read, never changed.**

Supported are `.vbox` files (VirtualBox), `.vmx` files (VMware), `.ovf` and `.ova` files (the export format of both programs) as well as single disks in the `.vdi`, `.vmdk` and `.vhd` formats.

Choose **New** › **Virtual machine** › **Migrate from VirtualBox/VMware …** and then the file of the VM.

![Migrating a VMware VM: values read, new VM and checks.](../images/en/12-uebernahme.png){width=13cm}

**Source** – Isolarium shows what it has read from the file: memory, processors, firmware (BIOS or UEFI), guest operating system and disks.

**New VM** – the name of the new VM (it also determines the names of the VHDX files), the **Destination folder for the VHDX files** and the **Generation**. Isolarium suggests the generation that matches the firmware of the source.

**Checks before starting** – among other things, Isolarium checks whether the source VM is still running, whether it has snapshots (only the current state is migrated), whether there is enough free space and whether the guest additions of the old program should be removed.

With **Convert and create VM …**, Isolarium converts the disks into dynamically expanding VHDX files. Then the “New virtual machine” dialog opens with the migrated values. The network is deliberately off; choose a switch if needed.

> **Note:** For `.vdi` and `.vmdk` disks, Isolarium needs the **qemu-img** tool from the free program QEMU. It is not part of Isolarium; if it is missing, Isolarium offers to install it with winget.

> **Tip:** Uninstall the “VirtualBox Guest Additions” or the “VMware Tools” in the old VM beforehand. They are not needed in Hyper-V and can cause problems at the first start.
