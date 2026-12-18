# Installation

Isolarium comes in two forms. You will find both on the project's release page:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| File | Purpose |
|---|---|
| `Isolarium-<version>-Setup.exe` (also as `Isolarium-Setup.exe`) | **Installer (recommended).** A single file; installs Isolarium for your user account. |
| `Isolarium-<version>-win-x64.zip` | **Without installation (portable).** Extract and run. |

Instead of `<version>`, the file name contains the version number, for example `0.2.3`.

## Verifying the download (recommended)

Next to every file, the release page lists a *checksum* (SHA-256). It lets you confirm that the file arrived complete and unchanged:

1. Open the folder with the downloaded file in File Explorer.
2. Right-click an empty spot in the folder and choose **Open in Terminal**.
3. Type the following command (with the name of your file) and press Enter:

   ```
   Get-FileHash .\Isolarium-0.2.3-Setup.exe -Algorithm SHA256
   ```

4. Compare the long string of characters shown (the *hash*) with the value on the release page or in the `….sha256` file. If both match, everything is fine.

## Installer (setup)

The setup needs **no administrator rights**: Isolarium is installed for your user account only. It does not change any virtual machines, disks, checkpoints or switches.

![The setup starts with a welcome page and the choice of language.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Welcome:** Run `Isolarium-<version>-Setup.exe`. The setup uses the language of your Windows. Under **Language** you can choose another one; for a new installation, it also applies to Isolarium. Click **Next**.
2. **System check:** The setup shows what your computer provides: Windows edition, Hyper-V, Windows Sandbox and membership in the “Hyper-V Administrators” group. The check changes nothing, and you can install in any case.

   ![The system check shows whether Hyper-V and Windows Sandbox are ready.](../images/en/16-setup-systempruefung.png){width=13cm}

   If your account is not yet a member of the group, the setup offers the option **Add my account to the “Hyper-V Administrators” group**. If you select it, User Account Control asks once after the installation. The membership only takes effect after you sign out of Windows and sign in again.
3. **Installation folder:** The default is `%LOCALAPPDATA%\Programs\Isolarium` (a folder in your user profile). It is best to keep it.
4. **Options:** Choose whether shortcuts are created in the Start menu and on the desktop. The summary shows everything once more. Click **Install**.
5. **Done:** After a few seconds, Isolarium is installed and appears under **Settings** › **Apps** › **Installed apps**. Click **Finish** to close the setup.

## Updating to a new version

Download the setup of the new version and run it. It detects the existing installation and replaces the program files. **Your settings and sandbox profiles are kept.** Close Isolarium first – the setup tells you if it is still running.

## Portable version (ZIP)

1. Download `Isolarium-<version>-win-x64.zip` and verify the checksum as described above.
2. Right-click the ZIP file and choose **Extract All …**. Choose a folder, for example `C:\Tools\Isolarium`.
3. Run `Isolarium.exe` in the extracted folder. Do not start the program directly from inside the ZIP file.

The setup and the ZIP use the same data folder. You can switch from one to the other at any time without losing your settings.

## Warning “Windows protected your PC”

Isolarium and its setup are not digitally signed. When you start them for the first time, Windows may therefore show the blue message **Windows protected your PC** (SmartScreen). In that case, click **More info** and then **Run anyway** – but only if the checksum of the file matches the one on the release page.
