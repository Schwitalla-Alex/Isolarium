# What is Isolarium?

Isolarium is a free program for Windows 11 that makes two built-in Windows features easy to use:

- **Hyper-V** – runs complete *virtual machines* (VMs for short) on your computer: a second (third, fourth …) computer in a window. A VM is the right tool for trying out another operating system, for testing programs or for an isolated working environment that you want to keep.
- **Windows Sandbox** – a fresh, empty Windows environment that disappears without a trace when you close it. Ideal for opening an unknown file or program safely.

Both features are part of Windows, but without help they can only be used through the rather cluttered Hyper-V Manager or through PowerShell commands. Isolarium brings everything together in **one window** and explains what happens at every step. You **do not need to know PowerShell**.

What Isolarium can do:

- create, start, shut down, connect to and delete virtual machines,
- create, apply and delete *checkpoints* (restore points) of a VM,
- create profiles for Windows Sandbox – with shared folders, internet access and other settings,
- migrate VMs from **VirtualBox** or **VMware** and import existing **Hyper-V exports**,
- create a **system image** of the running Windows that can later continue to run as a VM.

> **Note:** Isolarium never changes your VMs, disks or settings unless you explicitly confirm it. Before any step that deletes or overwrites something, the program asks you first.

## About this manual

This manual describes the version of Isolarium shown on the cover page. The pictures show the English interface in the light theme. Names that begin with **TEST-** are examples; your own entries will have different names. Personal details in the pictures have been replaced by placeholders: “User” for the user name and “PC01” for the computer name.

Conventions used in this manual:

- **Bold** marks buttons, menu items and fields as they are named in Isolarium, for example **New** › **Sandbox**.
- The › character separates the steps of a menu.
- `Monospace` marks file and folder names as well as text you type.
- Boxes with **Note** or **Tip** contain important additional information.

Terms such as *VHDX*, *checkpoint* or *switch* are explained in the [Glossary](#glossary) at the end.
