# 首次启动和权限 {#first-start-and-permissions}

从“开始”菜单或桌面上的快捷方式启动 Isolarium。

在 Windows 中，只有两类用户可以控制 Hyper-V：

- **管理员**——此时 Isolarium 必须“以管理员身份”运行，并且每次启动时用户帐户控制 (UAC) 都会请求确认，或者
- **“Hyper-V Administrators”**组的成员——此时 Isolarium 正常启动，不会出现提示。

推荐使用该组。最简单的方法是在安装过程中添加你的帐户（系统检查中的复选框，请参阅[安装](#installation)一章），然后注销 Windows 一次并重新登录。

## 提示“没有 Hyper-V 权限” {#the-no-permission-for-hyper-v-message}

如果启动时缺少权限，Isolarium 会显示以下提示：

![如果没有 Hyper-V 权限，Isolarium 会在启动时说明该怎么做。](../images/zh/17-rechte-fenster.png){width=12cm}

你有三种选择：

- **以管理员身份重新启动**——Isolarium 以管理员权限重新启动；Windows 会请求你的同意。
- **仍然继续**——Isolarium 打开，但无法访问 Hyper-V。你仍然可以使用沙盒配置文件和系统映像；不会显示虚拟机。
- **退出**——关闭 Isolarium。

> **建议：**如果 Isolarium 仅为你的用户帐户安装（安装程序选择“仅为我”，或解压到单独文件夹中的 ZIP），提示会建议使用该组而不是管理员权限。原因是：其他程序无需管理员权限也可以更改该程序文件夹——如果以管理员权限启动，这样的更改就会以完全权限运行。在这种情况下，请重新运行安装程序，并在其中选中该组的复选框。或者使用安装程序以“**为所有用户**”方式安装 Isolarium：这样只有管理员才能更改程序文件（请参阅[安装](#installation)一章）。

> **提示：**如果你刚刚被添加到该组，但仍然出现此提示，请注销 Windows 一次并重新登录。只有这样成员身份才会生效。

在公司电脑上，通常由 IT 部门决定谁可以成为该组的成员。
