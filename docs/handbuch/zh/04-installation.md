# 安装 {#installation}

Isolarium 有两种形式，都可以在项目的发布页面上找到：

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| 文件 | 用途 |
|---|---|
| `Isolarium-<Version>-Setup.exe`（也作为 `Isolarium-Setup.exe` 提供） | **安装程序（推荐）。**单个文件，为你的用户账户安装 Isolarium。 |
| `Isolarium-<Version>-win-x64.zip` | **免安装（便携版）。**解压缩后即可运行。 |

文件名中 `<Version>` 的位置是版本号，例如 `0.2.2`。

## 验证下载（推荐） {#verifying-the-download-recommended}

发布页面上每个文件旁边都列有一个*校验和*（SHA-256）。通过它可以确认文件完整且未经更改地下载到了你的电脑上：

1. 在文件资源管理器中打开包含已下载文件的文件夹。
2. 右键单击文件夹中的空白处，然后选择**在终端中打开**。
3. 键入以下命令（使用你的文件名），然后按 Enter：

   ```
   Get-FileHash .\Isolarium-0.2.2-Setup.exe -Algorithm SHA256
   ```

4. 将显示的长字符串（*哈希*）与发布页面上或 `….sha256` 文件中的值进行比较。如果两者一致，则一切正常。

## 安装程序（Setup） {#installer-setup}

安装程序**不需要管理员权限**：Isolarium 只为你的用户账户安装。它不会更改任何虚拟机、磁盘、检查点或交换机。

![安装程序以欢迎页面和语言选择开始。](../images/zh/15-setup-willkommen.png){width=13cm}

1. **欢迎：**运行 `Isolarium-<Version>-Setup.exe`。安装程序使用你的 Windows 的语言。可以在**语言**下选择其他语言；全新安装时，该语言也适用于 Isolarium。单击**下一步**。
2. **系统检查：**安装程序会显示你的电脑已具备的条件：Windows 版本、Hyper-V、Windows 沙盒以及“Hyper-V Administrators”组的成员身份。检查不会更改任何内容，无论结果如何都可以安装。

   ![系统检查显示 Hyper-V 和 Windows 沙盒是否已就绪。](../images/zh/16-setup-systempruefung.png){width=13cm}

   如果你的账户还不是该组的成员，安装程序会提供复选框**将我的账户添加到“Hyper-V Administrators”组**。选中后，安装完成时用户帐户控制 (UAC) 会询问一次。只有在你注销 Windows 并重新登录后，成员身份才会生效。
3. **安装文件夹：**默认为 `%LOCALAPPDATA%\Programs\Isolarium`（你的用户配置文件中的一个文件夹）。最好保留此设置。
4. **选项：**选择是否在“开始”菜单和桌面上创建快捷方式。摘要会再次显示所有内容。单击**安装**。
5. **完成：**几秒钟后，Isolarium 即安装完毕，并显示在**设置** › **应用** › **已安装的应用**下。单击**完成**关闭安装程序。

## 更新到新版本 {#updating-to-a-new-version}

下载新版本的安装程序并运行。它会识别现有安装并替换程序文件。**你的设置和沙盒配置文件将保留。**请先关闭 Isolarium——如果它仍在运行，安装程序会提醒你。

## 便携版（ZIP） {#portable-version-zip}

1. 下载 `Isolarium-<Version>-win-x64.zip`，并按上文所述验证校验和。
2. 右键单击该 ZIP 文件，然后选择**全部解压缩…**。选择一个文件夹，例如 `C:\Tools\Isolarium`。
3. 在解压缩后的文件夹中运行 `Isolarium.exe`。不要直接从 ZIP 文件中启动程序。

安装版和 ZIP 版使用同一个数据文件夹。因此你可以随时在两者之间切换，而不会丢失设置。

## 警告“Windows 已保护你的电脑” {#warning-windows-protected-your-pc}

Isolarium 及其安装程序没有数字签名。因此，首次启动时 Windows 可能会显示蓝色消息 **Windows 已保护你的电脑**（SmartScreen）。此时请单击**更多信息**，然后单击**仍要运行**——但前提是文件的校验和与发布页面上的一致。
