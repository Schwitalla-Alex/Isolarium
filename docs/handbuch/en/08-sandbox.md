# Windows Sandbox

Windows Sandbox is a fresh, empty Windows in a window. Everything you do in it disappears when it is stopped – programs, files, settings. This makes it suitable for opening a file from an unknown source or trying out a program without changing your own Windows.

In Isolarium, you create **sandbox profiles** for this. A profile defines which folders of your computer the sandbox may see, whether it may access the internet and how much memory it gets. Profiles are saved as `.wsb` files and can also be started by double-clicking them in File Explorer.

![A selected sandbox profile in the Overview with its details.](../images/en/06-sandbox-details.png)

1. **Start** – checks the profile and starts the sandbox.
2. **Edit** – opens the profile for changes (double-clicking the profile does the same).

The details on the right show the shared folders, internet access, memory, the devices that are turned on, a logon command if there is one, and the location of the profile file.

## Creating and editing a profile

Choose **New** › **Sandbox** › **New profile …**, or select an existing profile and click **Edit**.

![A sandbox profile with two shared folders.](../images/en/07-sandbox-profil.png){width=13cm}

**Profile name** – the profile appears under this name in the Overview.

**Shared folders** – folders of your computer that appear on the desktop in the sandbox:

1. **Add folder …** shares a folder.
2. **Add drive …** shares a whole drive, including a USB drive or a network drive. Network drives are mapped via their server path.
3. **Write access** – new shared folders are always **read-only**: programs in the sandbox can open the files but cannot change or delete them. Only select this option where the sandbox really has to write, for example for a folder to store results. Isolarium points out every shared folder with write access.

Use the trash can icon to remove a shared folder. The files on your computer remain unchanged.

**Settings** – **Internet access** (the sandbox may access the internet and the network; this is not needed for shared folders) and **Memory (MB)**.

**Advanced** – expands further settings:

![The advanced settings of a sandbox profile.](../images/en/08-sandbox-erweitert.png){width=13cm}

| Setting | Meaning | Default |
|---|---|---|
| **Clipboard** | copy and paste between your computer and the sandbox | on |
| **Printer** | the printers of your computer in the sandbox | off |
| **Microphone**, **Camera** | programs in the sandbox may use them | off |
| **Graphics card (vGPU)** | faster, but less isolated | off |
| **Command after sign-in** | a program that runs automatically after the start. The file must be in a shared folder and be given with its path *in the sandbox*. If left empty, the first shared folder opens in File Explorer. | empty |

At the bottom of the dialog is the **Check result** (number 2 in the picture: **Check again**). Click **Save** to save the profile, or **Save and start** to start the sandbox right away.

## The check before starting

Isolarium checks a profile on every change, when a drive is connected or removed, and every ten seconds – without the window freezing.

- Checks marked **Error** block the start, for example a shared folder that no longer exists, a disconnected network drive, a server that cannot be reached, more memory than installed or a setting that a group policy blocks. Every message tells you how to fix the problem.
- Checks marked **Warning** allow the start after a confirmation, for example for write access to a shared folder, a network drive or a USB drive.

## While the sandbox is running

Only **one** sandbox can run at a time. The status bar of Isolarium shows the running sandbox and offers **Stop** and **Open window**.

> **Note:** Closing the sandbox window does not stop the sandbox – it keeps running in the background and uses memory. To stop it, choose **Stop** in the status bar or **Turn off** in the toolbar. All programs and changes in the sandbox are lost; the shared folders on your computer are kept.

## Adding an existing profile

If you already have a `.wsb` file (from a colleague, for example), add it with **New** › **Sandbox** › **Add existing profile (.wsb) …**.

![An existing .wsb file is checked before it is added.](../images/en/09-sandbox-hinzufuegen.png){width=12cm}

Isolarium checks the file first: format, unknown entries, shared folders and logon command. Pay particular attention to shared folders with write access and to a logon command – both should come from a trustworthy source. Click **Add** to copy the file unchanged to the profile folder of Isolarium; the original stays as it is.

> **Tip:** Without the new version of Windows Sandbox (the `wsb.exe` command), Isolarium starts profiles via a `.wsb` file. The sandbox can then only be stopped from its own window. A current Windows 11 comes with the new version.
