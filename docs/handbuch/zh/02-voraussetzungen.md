# 系统要求 {#system-requirements}

| 要求 | 说明 |
|---|---|
| Windows 11 **专业版**、**企业版**或**教育版**，64 位 | Windows 11 **家庭版**既不包含 Hyper-V，也不包含 Windows 沙盒。虽然可以在其中安装 Isolarium，但只有升级后才能使用。 |
| 已启用 **Hyper-V** | 用于虚拟机、检查点、迁移和导入 |
| 已启用 **Windows 沙盒** | 用于沙盒配置文件；最好使用带有 `wsb.exe` 命令的新版本，最新的 Windows 11 已自带该版本 |
| 管理员权限**或** **“Hyper-V Administrators”**组的成员身份 | 建议使用该组：这样 Isolarium 启动时不会出现用户帐户控制 (UAC) 提示（请参阅[首次启动和权限](#first-start-and-permissions)一章）。 |
| 内存和磁盘空间 | 每台虚拟机和每个沙盒都需要自己的内存（Windows 11 作为来宾时至少 4 GB），并需要空间存放其虚拟硬盘。 |

**无需**安装 .NET——Isolarium 所需的一切都已包含在下载文件中。

## 启用 Hyper-V 和 Windows 沙盒 {#turning-on-hyper-v-and-windows-sandbox}

Isolarium 安装程序会在系统检查中显示 Hyper-V 和 Windows 沙盒是否已启用（请参阅[安装](#installation)一章）。如果缺少某项功能，请按以下步骤启用：

1. 打开“开始”菜单，键入**启用或关闭 Windows 功能**。
2. 选中 **Hyper-V**（包括所有子项）和/或 **Windows 沙盒**。
3. 单击**确定**，并在 Windows 提示时重新启动电脑。

> **备注：**Hyper-V 需要处理器的虚拟化功能，该功能必须在电脑的 BIOS 或 UEFI 中启用（Intel 称为“VT-x”，AMD 称为“SVM”或“AMD-V”）。大多数较新的电脑已默认启用。如果 Windows 中没有提供 Hyper-V，请参阅电脑的手册或咨询你的 IT 部门。

在公司电脑上，组策略可能会阻止 Hyper-V 或沙盒。此时 Isolarium 会显示一条提示；只有你的 IT 部门才能更改此设置。
