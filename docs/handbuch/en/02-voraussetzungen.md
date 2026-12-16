# System requirements

| Requirement | Details |
|---|---|
| Windows 11 **Pro**, **Enterprise** or **Education**, 64-bit | Windows 11 **Home** includes neither Hyper-V nor Windows Sandbox. You can install Isolarium there, but it is only useful after an upgrade. |
| **Hyper-V** enabled | for virtual machines, checkpoints, migrating and importing VMs |
| **Windows Sandbox** enabled | for sandbox profiles; ideally the new version with the `wsb.exe` command that comes with a current Windows 11 |
| Administrator rights **or** membership in the **“Hyper-V Administrators”** group | The group is recommended: Isolarium then starts without a User Account Control prompt (see chapter [First start and permissions](#first-start-and-permissions)). |
| Memory and disk space | Every VM and every sandbox needs its own memory (at least 4 GB for Windows 11 as a guest) and space for its virtual hard disks. |

You do **not** need to install .NET – everything Isolarium needs is included in the download.

## Turning on Hyper-V and Windows Sandbox

The Isolarium setup shows you in its system check whether Hyper-V and Windows Sandbox are already enabled (see chapter [Installation](#installation)). If something is missing, turn it on like this:

1. Open the Start menu and type **Turn Windows features on or off**.
2. Select **Hyper-V** (with all its sub-items) and/or **Windows Sandbox**.
3. Click **OK** and restart the computer when Windows asks you to.

> **Note:** Hyper-V needs a virtualization feature of the processor that must be turned on in the computer's BIOS or UEFI (called “VT-x” on Intel, “SVM” or “AMD-V” on AMD). On most newer computers it is already on. If Windows does not offer Hyper-V, the manual of your computer or your IT department can help.

On company computers, group policies can block Hyper-V or Windows Sandbox. Isolarium then shows a note; only your IT department can change this.
