# 术语表 {#glossary}

**.wsb 文件**
: Windows 沙盒的配置文件。双击该文件会使用其中的设置启动沙盒。

**Default Switch**
: Windows 在启用 Hyper-V 时自动创建的虚拟交换机。虚拟机通过它借助你电脑的连接访问 Internet。

**Disk2vhd**
: Microsoft（Sysinternals）的免费程序，可将正在运行的 Windows 复制到 VHDX 文件中。

**Hyper-V**
: Windows 11 专业版、企业版和教育版中内置的虚拟机技术。

**Hyper-V Administrators**
: Windows 的一个用户组。其成员无需是管理员即可控制 Hyper-V。

**ISO 文件**
: 安装 DVD 的映像，例如 Windows 或 Linux 的安装 DVD。用作虚拟机的安装介质。

**qemu-img**
: 免费程序 QEMU 中的工具，用于转换 VirtualBox 和 VMware 的硬盘。

**SmartScreen**
: Windows 的一项保护功能，会对未知的、未签名的程序发出警告。

**TPM（虚拟 TPM）**
: Windows 11 所要求的安全模块。Hyper-V 以虚拟方式向虚拟机提供该模块。

**UAC（用户帐户控制）**
: 在程序以管理员权限启动之前，Windows 显示的确认提示。

**VHDX**
: Hyper-V 中虚拟硬盘的文件格式。*动态扩展*的 VHDX 只占用与其内容相当的空间。

**winget**
: Windows 的包管理器，Isolarium 可根据你的要求使用它安装 Disk2vhd 或 qemu-img。

**安全启动（Secure Boot）**
: 一种保护功能，在虚拟机启动时只允许已签名的启动程序运行。

**代数**
: Hyper-V 虚拟机的类型。第 2 代（UEFI）适用于所有当前的系统，第 1 代（BIOS）仅适用于非常旧的系统。创建虚拟机后无法再更改。

**导出（Hyper-V 导出）**
: 将虚拟机连同其硬盘和检查点一起备份到一个文件夹中，通过 Hyper-V 管理器中的“导出”创建。

**共享文件夹**
: 你电脑上允许沙盒访问的文件夹或驱动器。默认为只读。

**检查点**
: 虚拟机的一个已保存状态，以后可以返回到该状态——类似于还原点。不能代替数据备份。

**交换机（虚拟交换机）**
: Hyper-V 中的虚拟网络交换机，虚拟机通过它接入网络。

**来宾操作系统**
: 在虚拟机中运行的操作系统——与之相对的是你自己的 Windows，即*主机*。

**配置文件（沙盒配置文件）**
: 以 `.wsb` 文件形式保存的沙盒设置。

**迁移（从 VirtualBox 或 VMware）**
: 将虚拟机从 VirtualBox 或 VMware 转移到 Hyper-V：Isolarium 使用 qemu-img 将其硬盘转换为 VHDX，并使用读取的值创建一台新虚拟机。源只会被读取。

**沙盒（Windows 沙盒）**
: 一个全新的、隔离的 Windows，停止后不留任何痕迹。

**虚拟机（VM）**
: 作为程序在你的电脑上运行的一台完整的计算机。

**映像（系统映像）**
: 将正在运行的 Windows 复制为虚拟硬盘（VHDX）的副本，使用 Disk2vhd 创建。可以用它创建虚拟机。
