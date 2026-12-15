# System image

A system image is a copy of your running Windows as a virtual hard disk (VHDX). You can later create a VM from it – for example, to keep using an old computer with all its programs after it has been retired.

For this, Isolarium uses the free program **Disk2vhd** from Microsoft (Sysinternals). It is not part of Isolarium; if it is missing, Isolarium offers to install it.

> **Important – please read before your first image:**
>
> - The image contains **all data** of this computer – documents, saved passwords, certificates – and it is **not encrypted**. Protect the VHDX file accordingly and do not pass it on.
> - On a work computer, you may need to clear such a copy with your employer.
> - A VM created from the image has the same computer name and the same domain membership as your computer. It must therefore **not be on the same network** – Isolarium creates it without a network.
> - Do not open the VHDX by double-clicking it on your computer before the VM starts for the first time. That mounts it as a drive and can change the boot configuration.

## Creating an image

Choose **New** › **System image** › **Create new …**.

![The “Create system image” dialog with the checks before starting.](../images/en/10-systemabbild.png){width=13cm}

1. **Target folder** – use **Browse …** to choose a folder with enough free space, ideally on another drive or an external hard disk. **File name** is prefilled with the computer name and the date.
2. **Checks before starting** – Isolarium checks whether Disk2vhd is present and genuinely signed, which volumes belong in the image, whether BitLocker is active, whether the target folder is suitable (file system, free space) and which rights are needed. Click **Check again** to repeat the checks, for example after installing Disk2vhd.

If Disk2vhd is missing, you have three options: **Install Disk2vhd (winget)** installs Microsoft's “Sysinternals Suite”; **Open download page** takes you to Microsoft's page; with **Choose Disk2vhd path …** you specify a file you already have.

Under **Select in Disk2vhd**, Isolarium shows which volumes you should select in Disk2vhd and which you should not. Then click **Start** and confirm the security notice. After the User Account Control prompt, Disk2vhd opens:

1. Select **Use Vhdx** and **Use Volume Shadow Copy**.
2. Enter the path that Isolarium shows as the **VHD File name** (button **Copy path**).
3. Select only the volumes that Isolarium names and click **Create**.

Meanwhile, Isolarium shows an estimated progress; Disk2vhd shows the exact status in its own window. Depending on the amount of data, this takes from a few minutes to hours. The image is complete when Disk2vhd last reported “Completed”.

## Creating a VM from the image

Finished images appear in the Overview with the type **Image**. Select one and click **Create VM from image** (or **Create VM from this image** in the dialog). The “New virtual machine” dialog opens with suitable defaults: generation 2, the VHDX as hard disk, Secure Boot, TPM and **no network**.

To add an image that you created elsewhere to the list, use **New** › **System image** › **Add existing image …**.

> **Note:** If the VM created from an image does not start, your computer may still be installed in the old BIOS mode. In that case, create the VM with **Generation 1**.
