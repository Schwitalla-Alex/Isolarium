# 卸载和数据文件夹 {#uninstalling-and-the-data-folder}

## 卸载 Isolarium {#uninstalling-isolarium}

如果你使用安装程序安装了 Isolarium，可以像卸载任何其他程序一样将其删除：

1. 打开**设置** › **应用** › **已安装的应用**。
2. 单击 **Isolarium** 旁边的三个点，然后选择**卸载**。

![卸载程序询问是否同时删除 Isolarium 的数据。](../images/zh/18-deinstallation.png){width=13cm}

数据文件夹中的数据会保留，除非你勾选**同时删除 Isolarium 数据**并再次确认。

如果 Isolarium 是“**为所有用户**”安装的，卸载时 Windows 会请求管理员权限。之后 Isolarium 会从所有用户帐户中删除。勾选该复选框时，只会删除你自己的数据；其他用户的数据会保留。如果 Isolarium 仍在运行（即使是在另一个已登录的用户帐户中），卸载不会进行任何更改，并会说明原因。

> **备注：**即使如此，卸载也**绝不会**删除虚拟硬盘和虚拟机文件（`.vhdx`、`.vhd`、`.avhdx`、`.vmcx` …），也不会对 Hyper-V 做任何更改。你的虚拟机、检查点、交换机和系统映像都会保持原样。“Hyper-V Administrators”组的成员身份也会保留。

要删除便携版（ZIP），请删除其文件夹，如有需要，再删除数据文件夹。

## 数据文件夹 {#the-data-folder}

Isolarium 将你设置的所有内容保存在以下文件夹中：

`%LOCALAPPDATA%\Isolarium`

要打开它，请在文件资源管理器的地址栏中输入这一行。其中包含：

| 文件或文件夹 | 内容 |
|---|---|
| `Sandbox\Profile` | 你的沙盒配置文件，格式为 `.wsb` 文件 |
| `einstellungen.json` | 所选的语言 |
| `systemabbilder.json` | 概述中的系统映像列表（映像本身位于你创建它们的位置） |
| `systemabbild.json`、`uebernahme.json` | 对话框最近使用的设置 |
| `Logs` | 用于故障排除的日志 |

临时文件位于 `%TEMP%\Isolarium` 下。安装的程序文件单独位于 `%LOCALAPPDATA%\Programs\Isolarium`（仅为我）或 `C:\Program Files\Isolarium`（为所有用户）下。每个用户帐户都有自己的数据文件夹。

> **提示：**如果要将 Isolarium 重置为初始状态，请删除数据文件夹。如果要保留配置文件，请先备份 `Sandbox\Profile` 文件夹。
