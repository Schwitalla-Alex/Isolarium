# Uninstalling and the data folder

## Uninstalling Isolarium

If you installed Isolarium with the setup, remove it like any other program:

1. Open **Settings** › **Apps** › **Installed apps**.
2. Click the three dots next to **Isolarium** and choose **Uninstall**.

![The uninstaller asks whether the Isolarium data should be deleted as well.](../images/en/18-deinstallation.png){width=13cm}

Your data in the data folder is kept unless you select **Also delete Isolarium data** and confirm a second time.

If Isolarium is installed **for all users**, Windows asks for administrator rights when you uninstall. Isolarium is then removed for all user accounts. With the option selected, only your own data is deleted; other users' data is kept. If Isolarium is still running – even in another signed-in user account –, the uninstall changes nothing and tells you why.

> **Note:** Even then, uninstalling **never** deletes virtual hard disks and VM files (`.vhdx`, `.vhd`, `.avhdx`, `.vmcx` …) and changes nothing in Hyper-V. Your VMs, checkpoints, switches and system images stay as they are. Membership in the “Hyper-V Administrators” group is kept as well.

To remove the portable version (ZIP), delete its folder – and, if you wish, the data folder.

## The data folder

Isolarium stores everything you set up in the folder

`%LOCALAPPDATA%\Isolarium`

To open it, type this line into the address bar of File Explorer. It contains:

| File or folder | Contents |
|---|---|
| `Sandbox\Profile` | your sandbox profiles as `.wsb` files |
| `einstellungen.json` | the selected language |
| `systemabbilder.json` | the list of system images in the Overview (the images themselves are where you created them) |
| `systemabbild.json`, `uebernahme.json` | the most recently used settings of the dialogs |
| `Logs` | logs for troubleshooting |

Temporary files are stored under `%TEMP%\Isolarium`. The program files of the installation are kept separately under `%LOCALAPPDATA%\Programs\Isolarium` (just for me) or `C:\Program Files\Isolarium` (for all users). Every user account has its own data folder.

> **Tip:** Delete the data folder if you want to reset Isolarium to its initial state. Back up the `Sandbox\Profile` folder first if you want to keep your profiles.
