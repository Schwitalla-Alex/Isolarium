# 安装 {#installation}

Isolarium 有两种形式，都可以在项目的发布页面上找到：

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| 文件 | 用途 |
|---|---|
| `Isolarium-<Version>-Setup.exe`（也作为 `Isolarium-Setup.exe` 提供） | **安装程序（推荐）。**单个文件，可仅为你的用户帐户或为这台电脑的所有用户安装 Isolarium。 |
| `Isolarium-<Version>-win-x64.zip` | **免安装（便携版）。**解压缩后即可运行。 |

文件名中 `<Version>` 的位置是版本号，例如 `0.3.0`。

## 验证下载（推荐） {#verifying-the-download-recommended}

发布页面上每个文件旁边都列有一个*校验和*（SHA-256）。通过它可以确认文件完整且未经更改地下载到了你的电脑上：

1. 在文件资源管理器中打开包含已下载文件的文件夹。
2. 右键单击文件夹中的空白处，然后选择**在终端中打开**。
3. 键入以下命令（使用你的文件名），然后按 Enter：

   ```
   Get-FileHash .\Isolarium-0.3.0-Setup.exe -Algorithm SHA256
   ```

4. 将显示的长字符串（*哈希*）与发布页面上或 `….sha256` 文件中的值进行比较。如果两者一致，则一切正常。

## 安装程序（Setup） {#installer-setup}

安装程序本身无需管理员权限即可运行。它不会更改任何虚拟机、磁盘、检查点或交换机。

![安装程序以欢迎页面和语言选择开始。](../images/zh/15-setup-willkommen.png){width=13cm}

1. **欢迎：**运行 `Isolarium-<Version>-Setup.exe`。安装程序使用你的 Windows 的语言。可以在**语言**下选择其他语言；全新安装时，该语言也适用于 Isolarium。单击**下一步**。
2. **系统检查：**安装程序会显示你的电脑已具备的条件：Windows 版本、Hyper-V、Windows 沙盒以及“Hyper-V Administrators”组的成员身份。检查不会更改任何内容，无论结果如何都可以安装。

   ![系统检查显示 Hyper-V 和 Windows 沙盒是否已就绪。](../images/zh/16-setup-systempruefung.png){width=13cm}

   如果你的帐户还不是该组的成员，安装程序会提供复选框**将我的帐户添加到“Hyper-V Administrators”组**。选中后，安装完成时用户帐户控制 (UAC) 会询问一次。只有在你注销 Windows 并重新登录后，成员身份才会生效。
3. **安装类型和文件夹：**选择要为谁安装 Isolarium（见下文）。

   ![在此页面上选择“仅为我”或“为所有用户”。](../images/zh/20-setup-installationsart.png){width=13cm}

4. **选项：**选择是否在“开始”菜单和桌面上创建快捷方式。摘要会再次显示所有内容。单击**安装**。
5. **完成：**几秒钟后，Isolarium 即安装完毕，并显示在**设置** › **应用** › **已安装的应用**下。单击**完成**关闭安装程序。

### 仅为我还是为所有用户？ {#just-for-me-or-for-all-users}

| 安装类型 | 文件夹 | 含义 |
|-----|------------|--------|
| **仅为我**（默认选中） | `%LOCALAPPDATA%\Programs\Isolarium`（位于你的用户配置文件中，可以更改） | 无需管理员权限。Isolarium 仅供你的用户帐户使用。 |
| **为所有用户** | `C:\Program Files\Isolarium`（固定） | Isolarium 可供这台电脑的所有用户帐户使用。只有管理员才能更改程序文件。安装时 Windows 会请求一次管理员权限。 |

如果 Isolarium 偶尔需要以管理员权限运行，选择“**为所有用户**”更安全：你的用户配置文件中的文件夹也可能被其他程序在没有管理员权限的情况下更改（请参阅[首次启动和权限](#first-start-and-permissions)一章）。

选择“**为所有用户**”时（以及将你的帐户添加到该组时），用户帐户控制的提示中显示的程序是 Microsoft 的 **Windows PowerShell**。这是有意为之：Windows PowerShell 会先将安装程序复制到只有管理员才能更改的文件夹中，然后才在那里以管理员权限启动它。这样，“下载”文件夹中的任何文件都无法以管理员权限加载。在此之前，它会检查该副本是否与你启动的安装程序完全一致；如果文件在此期间被更改，它会中止，不安装任何内容。单击“**安装**”之前的摘要会提示这一询问。

如果 Isolarium 已经以“**仅为你**”方式安装，而你选择了“**为所有用户**”，安装程序会提供删除之前安装的选项。你的设置和沙盒配置文件会保留。如果两者都保留，你自己的安装在“开始”菜单中名为“Isolarium（仅为我）”。

## 更新到新版本 {#updating-to-a-new-version}

下载新版本的安装程序并运行。它会识别现有安装及其安装类型，并替换同一文件夹中的程序文件。**你的设置和沙盒配置文件将保留。**

安装程序会先完整解压新版本，然后才替换文件。如果此过程中出现问题，之前的版本会原样恢复。

请先关闭 Isolarium。如果 Isolarium 仍在运行（即使是在另一个已登录的用户帐户中），安装程序不会进行任何更改，并会说明原因。

## 便携版（ZIP） {#portable-version-zip}

1. 下载 `Isolarium-<Version>-win-x64.zip`，并按上文所述验证校验和。
2. 右键单击该 ZIP 文件，然后选择**全部解压缩…**。选择一个文件夹，例如 `C:\Tools\Isolarium`。
3. 在解压缩后的文件夹中运行 `Isolarium.exe`。不要直接从 ZIP 文件中启动程序。

安装版和 ZIP 版使用同一个数据文件夹。因此你可以随时在两者之间切换，而不会丢失设置。

## 警告“Windows 已保护你的电脑” {#warning-windows-protected-your-pc}

Isolarium 及其安装程序没有数字签名。因此，首次启动时 Windows 可能会显示蓝色消息 “Windows 已保护你的电脑”（SmartScreen）。此时请单击**更多信息**，然后单击**仍要运行**——但前提是文件的校验和与发布页面上的一致。

## 静默安装（面向管理员） {#silent-installation-for-administrators}

对于软件分发和脚本，安装程序也可以在不显示任何窗口的情况下进行安装。结果通过退出代码返回。

```
Isolarium-Setup.exe --silent [--all-users] [--no-start-menu-shortcut] [--no-desktop-shortcut] [--language zh] [--log C:\Path\setup.log]
```

| 选项 | 作用 |
|---|---|
| `--silent` | 不显示窗口进行安装或更新。不带其他选项时：仅为运行该命令的帐户安装。 |
| `--all-users` | 为所有用户安装到 `C:\Program Files\Isolarium`。为此，该命令必须已经以管理员权限运行（例如在软件分发中以 SYSTEM 身份运行）；不显示窗口时不会出现用户帐户控制提示。 |
| `--no-start-menu-shortcut` | 不在“开始”菜单中创建快捷方式。 |
| `--no-desktop-shortcut` | 不在桌面上创建快捷方式。 |
| `--language <code>` | 日志和快捷方式的语言，例如 `de` 或 `en`。如果运行该命令的帐户还没有设置，Isolarium 在该帐户中也会以此语言启动。不带此选项时，使用 Windows 的语言。 |
| `--log <file>` | 将结果和消息写入此文件。 |

同样可以使用程序文件夹中的卸载程序静默卸载：

```
"C:\Program Files\Isolarium\Isolarium.Setup.exe" --uninstall --silent --all-users [--log C:\Path\uninstall.log]
```

不带 `--all-users` 时，该命令会删除运行该命令的帐户的“仅为我”安装。静默卸载从不删除用户的数据。

**退出代码：**

| 代码 | 含义 |
|---|---|
| `0` | 成功。 |
| `10` | Isolarium 仍在运行（在运行该命令的帐户中）。未进行任何更改。 |
| `11` | Isolarium 仍在另一个已登录的用户帐户中运行。未进行任何更改。 |
| `12` | 未找到安装（卸载）。 |
| `13` | 安装包缺失或已损坏——例如启动的是卸载程序而不是安装程序。 |
| `14` | 没有对安装文件夹的写入权限。 |
| `15` | 无法使用该安装文件夹（例如是一个不属于 Isolarium 且不为空的文件夹）。 |
| `16` | 在用户帐户控制提示期间安装文件被更改；出于安全原因，未安装任何内容（仅限带窗口的安装）。 |
| `87` | 选项未知或无效。 |
| `740` | 没有管理员权限却选择了“为所有用户”。 |
| `1223` | 用户帐户控制提示被拒绝（仅限带窗口的安装）。 |
| `1603` | 其他错误；详细信息见日志（`--log`）。 |
| `1618` | 另一个 Isolarium 安装程序正在运行。 |

> **安全：**请仅从只有管理员才能更改的文件夹启动面向所有用户的静默安装，而不要从某个用户的“下载”文件夹启动。否则，放在那里的外来 DLL 可能会以管理员权限加载。以 SYSTEM 身份运行的软件分发工具通常已满足这一点。
