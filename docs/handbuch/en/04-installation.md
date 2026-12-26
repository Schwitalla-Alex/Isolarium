# Installation

Isolarium comes in two forms. You will find both on the project's release page:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| File | Purpose |
|---|---|
| `Isolarium-<version>-Setup.exe` (also as `Isolarium-Setup.exe`) | **Installer (recommended).** A single file; installs Isolarium just for your user account or for all users of the computer. |
| `Isolarium-<version>-win-x64.zip` | **Without installation (portable).** Extract and run. |

Instead of `<version>`, the file name contains the version number, for example `0.3.0`.

## Verifying the download (recommended)

Next to every file, the release page lists a *checksum* (SHA-256). It lets you confirm that the file arrived complete and unchanged:

1. Open the folder with the downloaded file in File Explorer.
2. Right-click an empty spot in the folder and choose **Open in Terminal**.
3. Type the following command (with the name of your file) and press Enter:

   ```
   Get-FileHash .\Isolarium-0.3.0-Setup.exe -Algorithm SHA256
   ```

4. Compare the long string of characters shown (the *hash*) with the value on the release page or in the `….sha256` file. If both match, everything is fine.

## Installer (setup)

The setup itself runs without administrator rights. It does not change any virtual machines, disks, checkpoints or switches.

![The setup starts with a welcome page and the choice of language.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Welcome:** Run `Isolarium-<version>-Setup.exe`. The setup uses the language of your Windows. Under **Language** you can choose another one; for a new installation, it also applies to Isolarium. Click **Next**.
2. **System check:** The setup shows what your computer provides: Windows edition, Hyper-V, Windows Sandbox and membership in the “Hyper-V Administrators” group. The check changes nothing, and you can install in any case.

   ![The system check shows whether Hyper-V and Windows Sandbox are ready.](../images/en/16-setup-systempruefung.png){width=13cm}

   If your account is not yet a member of the group, the setup offers the option **Add my account to the “Hyper-V Administrators” group**. If you select it, User Account Control asks once after the installation. The membership only takes effect after you sign out of Windows and sign in again.
3. **Installation type and folder:** Choose who Isolarium is installed for (see below).

   ![On this page you choose “Just for me” or “For all users”.](../images/en/20-setup-installationsart.png){width=13cm}

4. **Options:** Choose whether shortcuts are created in the Start menu and on the desktop. The summary shows everything once more. Click **Install**.
5. **Done:** After a few seconds, Isolarium is installed and appears under **Settings** › **Apps** › **Installed apps**. Click **Finish** to close the setup.

### Just for me or for all users?

| Installation type | Folder | What it means |
|-----|------------|--------|
| **Just for me** (preselected) | `%LOCALAPPDATA%\Programs\Isolarium` (in your user profile, can be changed) | No administrator rights needed. Isolarium is available to your user account only. |
| **For all users** | `C:\Program Files\Isolarium` (fixed) | Isolarium is available to all user accounts of the computer. Only administrators can change the program files. Windows asks once for administrator rights during installation. |

**For all users** is the safer choice if Isolarium is to run with administrator rights now and then: a folder in your user profile could also be changed by other programs without administrator rights (see chapter [First start and permissions](#first-start-and-permissions)).

For **For all users** (and for adding your account to the group), the User Account Control prompt names the program **Windows PowerShell** from Microsoft. This is intentional: Windows PowerShell first copies the setup into a folder that only administrators can change, and only starts it with administrator rights there. That way no file from your Downloads folder can be loaded with administrator rights. Before that, it checks that the copy is exactly the setup you started; if the file was changed in the meantime, it stops without installing anything. The summary before **Install** points out this prompt.

If Isolarium is already installed **just for you** and you choose **For all users**, the setup offers to remove the previous installation. Your settings and sandbox profiles are kept. If you keep both, your own installation is called “Isolarium (just for me)” in the Start menu.

## Updating to a new version

Download the setup of the new version and run it. It detects the existing installation, including its installation type, and replaces the program files in the same folder. **Your settings and sandbox profiles are kept.**

The setup first extracts the new version completely and only then swaps the files. If anything goes wrong, the previous version is back unchanged.

Close Isolarium first. If Isolarium is still running – even in another signed-in user account –, the setup changes nothing and tells you why.

## Portable version (ZIP)

1. Download `Isolarium-<version>-win-x64.zip` and verify the checksum as described above.
2. Right-click the ZIP file and choose **Extract All …**. Choose a folder, for example `C:\Tools\Isolarium`.
3. Run `Isolarium.exe` in the extracted folder. Do not start the program directly from inside the ZIP file.

The setup and the ZIP use the same data folder. You can switch from one to the other at any time without losing your settings.

## Warning “Windows protected your PC”

Isolarium and its setup are not digitally signed. When you start them for the first time, Windows may therefore show the blue message **Windows protected your PC** (SmartScreen). In that case, click **More info** and then **Run anyway** – but only if the checksum of the file matches the one on the release page.

## Silent installation (for administrators)

For software distribution and scripts, the setup also installs without any window. The result is reported as the exit code.

```
Isolarium-Setup.exe --silent [--all-users] [--no-start-menu-shortcut] [--no-desktop-shortcut] [--language en] [--log C:\Path\setup.log]
```

| Option | Effect |
|---|---|
| `--silent` | Install or update without a window. Without further options: just for the account that runs the command. |
| `--all-users` | For all users, into `C:\Program Files\Isolarium`. The command must already run with administrator rights for this (for example as SYSTEM in software distribution); without a window there is no User Account Control prompt. |
| `--no-start-menu-shortcut` | No shortcut in the Start menu. |
| `--no-desktop-shortcut` | No shortcut on the desktop. |
| `--language <code>` | Language of the log and the shortcuts, for example `de` or `en`. If the running account has no settings yet, Isolarium also starts in this language there. Without the option, the language of Windows applies. |
| `--log <file>` | Writes the result and message to this file. |

Uninstalling works silently as well, with the uninstaller in the program folder:

```
"C:\Program Files\Isolarium\Isolarium.Setup.exe" --uninstall --silent --all-users [--log C:\Path\uninstall.log]
```

Without `--all-users`, the command removes the “just for me” installation of the running account. A silent uninstall never deletes user data.

**Exit codes:**

| Code | Meaning |
|---|---|
| `0` | Success. |
| `10` | Isolarium is still running (in the running account). Nothing has been changed. |
| `11` | Isolarium is still running in another signed-in user account. Nothing has been changed. |
| `12` | No installation found (uninstall). |
| `13` | Missing or damaged installation package – for example, the uninstaller was started instead of the setup. |
| `14` | No write access to the installation folder. |
| `15` | The installation folder cannot be used (for example, someone else's folder that is not empty). |
| `16` | The setup file was changed during the User Account Control prompt; for security reasons, nothing was installed (only with a window). |
| `87` | Unknown or invalid options. |
| `740` | “For all users” without administrator rights. |
| `1223` | The User Account Control prompt was declined (only with a window). |
| `1603` | Other error; details in the log (`--log`). |
| `1618` | Another Isolarium setup is running. |

> **Security:** Start the silent installation for all users only from a folder that only administrators can change – not from a user's Downloads folder. Otherwise a foreign DLL placed there could be loaded with administrator rights. Software distribution tools running as SYSTEM usually meet this already.
