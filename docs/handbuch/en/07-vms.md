# Virtual machines

A virtual machine (VM) is a complete computer that runs as a program on your computer. It has its own memory, its own processors and its own hard disk – a *VHDX file* on your real hard disk. What happens in the VM stays in the VM.

## Creating a new VM

Choose **New** › **Virtual machine** › **Create new …**. The **New virtual machine** dialog opens.

![The “New virtual machine” dialog after clicking “Windows 11 defaults”.](../images/en/04-neue-vm.png){width=13cm}

1. **Name** – a name for the VM, for example “Windows 11 Test”. It appears in the Overview and in Hyper-V Manager.
2. **Windows 11 defaults** – sets all values that Windows 11 needs as a guest with one click: generation 2, 4 GB memory, 2 processors, 64 GB hard disk, Secure Boot and virtual TPM. The network deliberately stays off so that the VM does not get onto the network unintentionally.
3. **Create VM** – creates the VM. The button is only available once all entries are correct.

The other sections of the dialog:

| Section | Meaning |
|---|---|
| **Location** | Where Hyper-V stores the files of the VM. **Default** uses the folder from the Hyper-V settings. Isolarium immediately checks whether your account may write there. |
| **Generation** | **Generation 2 (UEFI, recommended)** for all current systems; **Generation 1** only for very old operating systems. The generation cannot be changed later. |
| **Memory and processor** | Startup memory in MB and number of processors. With **Use dynamic memory**, the VM returns unused memory to the computer. |
| **Hard disk** | create a new VHDX (it only grows with its content), use an existing one, or none for now |
| **Checkpoints** | **Automatic checkpoints** creates a checkpoint each time the VM starts (default: off). |
| **Network and installation** | the virtual *switch* for the network and the **Installation media**, usually a Windows or Linux ISO file |
| **Security** | **Secure Boot** with the template “Microsoft Windows” or – for many Linux systems – “Microsoft UEFI Certificate Authority”, plus the **virtual TPM** (required for Windows 11) |

Isolarium marks incorrect entries immediately and explains what to change.

> **Tip:** For network access in the VM, choose the “Default Switch” under **Network**. The VM then reaches the internet through your computer without being visible on the company network.

## Starting, connecting to and stopping a VM

Select the VM in the list. The toolbar then offers:

| Button | Effect |
|---|---|
| **Start** | turns the VM on |
| **Shut down** | shuts down the operating system in the VM properly (like “Start” › “Shut down”) |
| **Turn off** | turns the VM off immediately – like pulling the plug. Unsaved data in the VM is lost; Isolarium therefore asks first. |
| **Pause** / **Resume** | freezes the VM or lets it continue |
| **Connect** | opens the window of the VM (screen, keyboard, mouse) |
| **Delete** | removes the VM (see below) |

Double-clicking a VM also opens its window.

## Checkpoints

A *checkpoint* captures the state of a VM – like a restore point. Create one before an update or an experiment; if something goes wrong, you return to it.

The checkpoints of the selected VM appear as a tree on the right under **Checkpoints** (see the picture of the Overview). The note “The current state of the VM is based on this” shows from which checkpoint the VM is currently continuing.

- **Create** – creates a new checkpoint; Isolarium asks for a name.
- **Apply** – reverts the VM to the selected checkpoint. All changes since the last checkpoint are lost. Create a new checkpoint first if you want to keep the current state.
- **Delete** – removes the selected checkpoint. The current state of the VM is kept, but you can no longer return to this checkpoint.

> **Note:** Checkpoints are no substitute for a backup. They are stored next to the hard disk of the VM and are lost together with it.

## Deleting a VM

Select the VM and click **Delete** in the toolbar.

![Isolarium asks before deleting; without the check mark, the hard disks are kept.](../images/en/05-vm-loeschen.png){width=11cm}

Isolarium removes the VM and its checkpoints from Hyper-V. The **virtual hard disks are kept** unless you explicitly select **Also permanently delete the virtual hard disks**. The dialog then shows exactly which files will be deleted – permanently, not moved to the Recycle Bin. If the VM is still running, it is turned off before it is deleted.

## Importing a Hyper-V export

A VM that was saved with **Export** in Hyper-V Manager (on another computer, for example) can be brought back with **New** › **Virtual machine** › **Import Hyper-V export …**. First choose the export folder.

![Importing a Hyper-V export with a copy, a new name and a choice of network.](../images/en/11-hyperv-import.png){width=13cm}

- **Copy with new ID (recommended)** – the files are copied to the default Hyper-V folders. The export remains unchanged and can be imported again.
- **Register in place** – nothing is copied; the VM runs directly from the export folder. This is fast and saves space, but the folder must not be moved or deleted afterwards.

If the name already exists, Isolarium suggests a free one. If a switch that the VM was connected to in the export is missing, choose an existing one or “No network” under **Network adapters**. Before the import, Hyper-V checks whether the VM can run on this computer (**Check (Compare-VM)**). Click **Import** to begin; depending on the size, this takes a few minutes.
