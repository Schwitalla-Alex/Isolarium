# 从 VirtualBox 或 VMware 迁移虚拟机 {#migrating-vms-from-virtualbox-or-vmware}

来自 **VirtualBox** 或 **VMware** 的虚拟机可以在 Hyper-V 中继续使用。为此，Isolarium 会读取虚拟机的设置，将其硬盘转换为 VHDX 文件，并创建一台相应的 Hyper-V 虚拟机。**源文件只会被读取，绝不会被更改。**

支持的文件有 `.vbox`（VirtualBox）、`.vmx`（VMware）、`.ovf` 和 `.ova`（两个程序的导出格式），以及 `.vdi`、`.vmdk` 和 `.vhd` 格式的单个硬盘。

选择**新建** › **虚拟机** › **从 VirtualBox/VMware 迁移…**，然后选择虚拟机的文件。

![迁移 VMware 虚拟机：读取的值、新建虚拟机和检查。](../images/zh/12-uebernahme.png){width=13cm}

**源**——Isolarium 显示它从文件中读取的内容：内存、处理器、固件（BIOS 或 UEFI）、来宾操作系统和硬盘。

**新建虚拟机**——新虚拟机的名称（它也决定 VHDX 文件的名称）、**VHDX 文件的目标文件夹**和**代数**。Isolarium 会根据源的固件建议合适的代数。

**启动前检查**——Isolarium 会检查源虚拟机是否仍在运行、它是否有快照（只迁移当前状态）、可用空间是否足够，以及是否应删除旧程序的来宾扩展等。

使用**转换并创建虚拟机…**，Isolarium 会将硬盘转换为动态扩展的 VHDX 文件。随后会打开“新建虚拟机”对话框，其中已填入迁移的值。此时网络特意设为关闭；如有需要，请选择一个交换机。

> **备注：**对于 `.vdi` 和 `.vmdk` 硬盘，Isolarium 需要免费程序 QEMU 中的 **qemu-img** 工具。它不属于 Isolarium；如果缺少该工具，Isolarium 会提供使用 winget 进行安装。

> **提示：**请事先在旧虚拟机中卸载“VirtualBox Guest Additions”或“VMware Tools”。它们在 Hyper-V 中是多余的，并可能在首次启动时造成干扰。
