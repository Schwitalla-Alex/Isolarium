# Glossary

**.wsb file**
: Configuration file of Windows Sandbox. Double-clicking it starts the sandbox with these settings.

**Checkpoint**
: A saved state of a VM that you can return to later – like a restore point. No substitute for a backup.

**Default Switch**
: A virtual switch that Windows creates automatically with Hyper-V. Through it, VMs reach the internet via your computer's connection.

**Disk2vhd**
: Free program from Microsoft (Sysinternals) that copies a running Windows into a VHDX file.

**Export (Hyper-V export)**
: A backup of a VM including its disks and checkpoints in a folder, created with “Export” in Hyper-V Manager.

**Generation**
: Design of a Hyper-V VM. Generation 2 (UEFI) for all current systems, generation 1 (BIOS) only for very old ones. Cannot be changed after the VM is created.

**Guest operating system**
: The operating system that runs in a VM – as opposed to your own Windows, the *host*.

**Hyper-V**
: The technology for virtual machines built into Windows 11 Pro, Enterprise and Education.

**Hyper-V Administrators**
: A Windows user group. Its members may control Hyper-V without being administrators.

**Image (system image)**
: A copy of the running Windows as a virtual hard disk (VHDX), created with Disk2vhd. A VM can be created from it.

**ISO file**
: Image of an installation DVD, for example of Windows or Linux. Serves as the installation media of a VM.

**Migration (from VirtualBox or VMware)**
: Moving a VM from VirtualBox or VMware to Hyper-V: Isolarium converts its disks to VHDX with qemu-img and creates a new VM with the values read. The source is only read.

**Profile (sandbox profile)**
: The saved settings of a sandbox as a `.wsb` file.

**qemu-img**
: Tool from the free program QEMU that converts disks from VirtualBox and VMware.

**Sandbox (Windows Sandbox)**
: A fresh, isolated Windows that disappears without a trace when it is stopped.

**Secure Boot**
: Protection that only allows signed boot programs when the VM starts.

**Shared folder**
: A folder or drive of your computer that the sandbox may see. Read-only by default.

**SmartScreen**
: Windows protection feature that warns about unknown, unsigned programs.

**Switch (virtual switch)**
: A virtual network switch in Hyper-V through which VMs reach the network.

**TPM (virtual TPM)**
: A security module that Windows 11 requires. Hyper-V provides it to the VM virtually.

**UAC (User Account Control)**
: The Windows prompt before a program starts with administrator rights.

**VHDX**
: File format for virtual hard disks in Hyper-V. A *dynamically expanding* VHDX only takes up as much space as its content.

**VM (virtual machine)**
: A complete computer that runs as a program on your computer.

**winget**
: The Windows package manager, which Isolarium uses on request to install Disk2vhd or qemu-img.
