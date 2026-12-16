# Troubleshooting

## Reading error messages

If something goes wrong, Isolarium shows a message that explains the cause in plain words and tells you what you can do. **Show details** additionally shows the technical text and matching entries from the Hyper-V event log. **Copy** puts everything on the clipboard – handy when you look for help or report a problem.

Isolarium also writes unexpected errors to a log file in the folder `%LOCALAPPDATA%\Isolarium\Logs`.

## Common problems and solutions

| Problem | Cause and solution |
|---|---|
| At startup, “No permission for Hyper-V” appears. | Your account is neither an administrator nor a member of the “Hyper-V Administrators” group – or the membership has not taken effect yet. Sign out of Windows once and sign in again. See chapter [First start and permissions](#first-start-and-permissions). |
| No VMs appear in the Overview. | Hyper-V is not enabled, or Isolarium is running without the necessary rights (“Continue anyway”). Check the status bar at the bottom left and chapter [System requirements](#system-requirements). |
| A VM does not start: “not enough memory”. | Reduce the memory of the VM, stop other VMs or the sandbox, or close programs that use a lot of memory. |
| A VM starts but only shows “No operating system was loaded” or does not boot. | No installation media is inserted, or Secure Boot does not match the guest operating system. For Linux, choose the template “Microsoft UEFI Certificate Authority” or turn off Secure Boot. |
| Windows 11 cannot be installed in the VM (“This PC doesn't currently meet Windows 11 system requirements”). | The VM needs generation 2, Secure Boot, a virtual TPM and at least 4 GB of memory. The easiest way is to create it with **Windows 11 defaults**. |
| The VM has no internet access. | No switch is assigned to it. Choose the “Default Switch” in Hyper-V Manager or under **Network** when creating the VM. |
| The sandbox does not start; the profile shows an error. | Read the check result in the profile: usually a shared folder is missing, a network drive is disconnected or the memory is set too high. Fix the problem and click **Check again**. |
| “A sandbox is already running … – stop it first.” | Windows allows only one sandbox at a time. Stop the running one with **Stop** in the status bar. |
| The sandbox window is closed, but the computer stays slow. | The sandbox keeps running in the background. Stop it with **Stop** in the status bar. |
| System image: “Disk2vhd available – Error”. | Disk2vhd is not installed. Click **Install Disk2vhd (winget)** and then **Check again**. |
| Migrating: a `.vdi` or `.vmdk` file cannot be converted. | The qemu-img tool is missing. Isolarium offers to install it; then click **Check again**. |
| At startup, Windows shows “Windows protected your PC”. | Isolarium is not digitally signed. See chapter [Installation](#installation), section on the SmartScreen warning. |

## Reporting a problem

If none of this helps, please report the problem via the project's *Issues* on GitHub (see chapter [License, privacy and contact](#license-privacy-and-contact)). Helpful information:

- the version from **Help** › **About Isolarium**,
- what you did and what happened instead,
- the text of the error message (**Copy** button).

> **Note:** Error messages and logs can contain user, computer or folder names. Check the text before publishing it and replace personal details. For screenshots, you can start Isolarium with `--screenshot`; it then replaces these details with placeholders itself.
