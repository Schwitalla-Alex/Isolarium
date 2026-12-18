# 故障排除 {#troubleshooting}

## 阅读错误消息 {#reading-error-messages}

如果出现问题，Isolarium 会显示一条消息，用通俗易懂的语言说明原因，并告诉你可以怎么做。使用**显示详细信息**还可以查看技术文本以及 Hyper-V 事件日志中的相关条目。**复制**会将所有内容放到剪贴板上——在寻求帮助或报告错误时非常方便。

此外，Isolarium 还会将意外错误写入文件夹 `%LOCALAPPDATA%\Isolarium\Logs` 中的日志文件。

## 常见问题和解决方法 {#common-problems-and-solutions}

| 问题 | 原因和解决方法 |
|---|---|
| 启动时显示“没有 Hyper-V 权限”。 | 你的帐户既不是管理员，也不是“Hyper-V Administrators”组的成员——或者成员身份尚未生效。请注销 Windows 一次，然后重新登录。请参阅[首次启动和权限](#first-start-and-permissions)一章。 |
| 概述中没有显示任何虚拟机。 | Hyper-V 未启用，或者 Isolarium 在没有所需权限的情况下运行（“仍然继续”）。请检查左下角的状态栏以及[系统要求](#system-requirements)一章。 |
| 虚拟机无法启动：“内存不足”。 | 请减少虚拟机的内存，停止其他虚拟机或沙盒，或者关闭占用大量内存的程序。 |
| 虚拟机可以启动，但只显示“No operating system was loaded”或无法引导。 | 没有插入安装介质，或者安全启动与来宾操作系统不匹配。对于 Linux，请选择模板“Microsoft UEFI Certificate Authority”或关闭安全启动。 |
| 无法在虚拟机中安装 Windows 11（“这台电脑当前不满足 Windows 11 系统要求”）。 | 虚拟机需要第 2 代、安全启动、虚拟 TPM 以及至少 4 GB 内存。最简单的方法是使用 **Windows 11 默认值**创建虚拟机。 |
| 虚拟机无法访问 Internet。 | 没有为它分配交换机。请在 Hyper-V 管理器中或在创建虚拟机时在**网络**下选择“Default Switch”。 |
| 沙盒无法启动，配置文件显示错误。 | 请阅读配置文件中的检查结果：通常是缺少共享文件夹、网络驱动器已断开连接，或者内存设置过高。解决问题后单击**重新检查**。 |
| “已有一个沙盒正在运行（…），请先将其停止。” | Windows 一次只允许运行一个沙盒。请通过状态栏中的“**停止**”停止正在运行的沙盒。 |
| 沙盒窗口已关闭，但电脑仍然很慢。 | 沙盒仍在后台运行。请使用状态栏中的**停止**将其停止。 |
| 系统映像：“Disk2vhd 可用——错误”。 | 未安装 Disk2vhd。请单击**安装 Disk2vhd（winget）**，然后单击**重新检查**。 |
| 迁移：无法转换 `.vdi` 或 `.vmdk`。 | 缺少 qemu-img 工具。Isolarium 会提供安装；之后单击**重新检查**。 |
| 启动时 Windows 显示“Windows 已保护你的电脑”。 | Isolarium 没有数字签名。请参阅[安装](#installation)一章中有关 SmartScreen 警告的部分。 |

## 报告错误 {#reporting-a-problem}

如果以上方法都无济于事，请通过 GitHub 上本项目的 *Issues* 报告错误（请参阅[许可证、隐私和联系方式](#license-privacy-and-contact)一章）。以下信息很有帮助：

- **帮助** › **关于 Isolarium**中显示的版本，
- 你执行了哪些操作，以及实际发生了什么，
- 错误消息的文本（**复制**按钮）。

> **备注：**错误消息和日志中可能包含用户名、计算机名或文件夹名。请在发布前检查文本，并替换个人信息。如需截图，可以使用 `--screenshot` 启动 Isolarium；它会自动将这些信息替换为占位符。
