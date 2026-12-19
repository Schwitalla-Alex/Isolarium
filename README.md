<p align="center">
  <img src="assets/icon/isolarium-256.png" width="128" height="128" alt="Isolarium icon">
</p>

# Isolarium

[![Build](https://github.com/Schwitalla-Alex/Isolarium/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/Schwitalla-Alex/Isolarium/actions/workflows/ci.yml)
[![Latest release](https://img.shields.io/github/v/release/Schwitalla-Alex/Isolarium)](https://github.com/Schwitalla-Alex/Isolarium/releases/latest)

A Windows desktop app (WPF, .NET 10) that makes Hyper-V and Windows Sandbox easier to set up
and use on your own PC: create and manage virtual machines, checkpoints and sandbox profiles,
import VMs from VirtualBox/VMware, and turn the running Windows into a VHDX system image.

> **Note:** The original user interface is **German**; **English** is reviewed by hand. 20 more
> European languages, Arabic, Chinese (Simplified) and Japanese are available as well (machine-translated) – see [Languages](#-languages).
> Code comments and the design notes in `docs/` are German.

![Isolarium overview with a VM, a sandbox profile and a system image](docs/images/overview-en.png)

<details>
<summary>More screenshots (dialogs in the German interface)</summary>

| | |
|---|---|
| ![Menu “+ New”](docs/images/new-menu.png) | ![Dialog “New virtual machine”](docs/images/new-vm.png) |
| Menu “+ New” | New virtual machine |
| ![Sandbox profile](docs/images/sandbox-profile.png) | ![Support Isolarium](docs/images/support.png) |
| Windows Sandbox profile | Support Isolarium |
| ![Overview in German](docs/images/overview-de.png) | ![Overview in Arabic](docs/images/overview-ar.png) |
| Overview in German (original) | Overview in Arabic (right to left) |

</details>

<!-- Screenshots: always start the app with --screenshot and use only TEST entries (see docs/Entscheidungen.md). -->

## Download & installation

**Requirements**
- Windows 11 **Pro, Enterprise or Education** (64-bit, x64). Hyper-V and Windows Sandbox are not
  available in Windows 11 Home.
- **Hyper-V** enabled for virtual machines and/or **Windows Sandbox** enabled for sandboxes
  (*Settings › System › Optional features › More Windows features*, or `scripts\Test-HyperV.ps1`).
- Administrator rights or membership in "Hyper-V Administrators" (see [Requirements](#requirements)).
- **No .NET installation needed** – both downloads contain the .NET 10 runtime.

Both downloads are on the [latest release](https://github.com/Schwitalla-Alex/Isolarium/releases/latest) page:

| Download | What it is |
|---|---|
| `Isolarium-<version>-Setup.exe` (also as `Isolarium-Setup.exe`) | **Installer (recommended).** One file, installs for your user account or for all users. |
| `Isolarium-<version>-win-x64.zip` | **Portable.** Extract and run, no installation. |
| `Isolarium-Manual-<language>.pdf` (e.g. `Isolarium-Manual-en.pdf`) | **User manual** (with screenshots) in English, German, Arabic (right to left), Chinese (Simplified), Japanese, French, Spanish, Italian, Portuguese (Portugal), Dutch, Polish, Swedish, Danish, Norwegian (Bokmål), Finnish, Czech, Slovak, Hungarian, Romanian, Greek, Bulgarian, Croatian, Slovenian, Ukrainian and Russian – all but English and German machine translated; all but the first five show the English screenshots (the red numbers help to match them): installation, VMs, checkpoints, sandbox, system image, import, languages, troubleshooting, FAQ. Editable `.docx`/`.odt` files are in `Isolarium-Manual-<version>-docx-odt.zip`. Direct links to the latest version: [English](https://github.com/Schwitalla-Alex/Isolarium/releases/latest/download/Isolarium-Manual-en.pdf), [German](https://github.com/Schwitalla-Alex/Isolarium/releases/latest/download/Isolarium-Manual-de.pdf), [Arabic](https://github.com/Schwitalla-Alex/Isolarium/releases/latest/download/Isolarium-Manual-ar.pdf), [Chinese](https://github.com/Schwitalla-Alex/Isolarium/releases/latest/download/Isolarium-Manual-zh.pdf), [Japanese](https://github.com/Schwitalla-Alex/Isolarium/releases/latest/download/Isolarium-Manual-ja.pdf), [French](https://github.com/Schwitalla-Alex/Isolarium/releases/latest/download/Isolarium-Manual-fr.pdf), [Spanish](https://github.com/Schwitalla-Alex/Isolarium/releases/latest/download/Isolarium-Manual-es.pdf), [Italian](https://github.com/Schwitalla-Alex/Isolarium/releases/latest/download/Isolarium-Manual-it.pdf), [Portuguese](https://github.com/Schwitalla-Alex/Isolarium/releases/latest/download/Isolarium-Manual-pt.pdf), [Dutch](https://github.com/Schwitalla-Alex/Isolarium/releases/latest/download/Isolarium-Manual-nl.pdf), [Polish](https://github.com/Schwitalla-Alex/Isolarium/releases/latest/download/Isolarium-Manual-pl.pdf), and likewise `-sv`, `-da`, `-nb`, `-fi`, `-cs`, `-sk`, `-hu`, `-ro`, `-el`, `-bg`, `-hr`, `-sl`, `-uk`, `-ru` (Arabic, Chinese and Japanese since 0.2.3; all other languages since 0.2.4). Since 0.2.2 (0.2.1: German only, as `Isolarium-Handbuch-0.2.1-de.pdf`). |

### Installer (recommended)

1. **Download** `Isolarium-<version>-Setup.exe` and **check the checksum** (optional, recommended) –
   the release page and `Isolarium-<version>-Setup.exe.sha256` show the SHA-256 value:

   ```powershell
   Get-FileHash .\Isolarium-0.2.0-Setup.exe -Algorithm SHA256
   ```

2. **Run** it. The setup speaks the 25 languages of the app (preset to your Windows language) and walks
   you through:
   - a **system check** – Windows edition, Hyper-V, Windows Sandbox with `wsb.exe` and membership in
     “Hyper-V Administrators”. It only reports; installing is always possible. If you are not a member of
     the group, a check box offers to add your account (one UAC prompt, only if you tick it; takes effect
     after signing out and in again);
   - the **installation type and folder** – **Just for me** (default, no administrator rights, folder
     `%LOCALAPPDATA%\Programs\Isolarium` or one of your choice) or **For all users** (fixed folder
     `C:\Program Files\Isolarium`, one UAC prompt; only administrators can change the program files,
     Start menu and *Installed apps* entries apply to every user);
   - **shortcuts** in the Start menu and on the desktop.
3. Isolarium appears under *Settings › Apps › Installed apps*. Switching from “Just for me” to “For all
   users” offers to remove your own installation (settings and sandbox profiles stay).

**Update:** run the setup of the newer version. It finds the installed version, replaces the program
files and keeps your settings and sandbox profiles. Close Isolarium first – the setup checks this, also for
other signed-in users, and changes nothing while Isolarium is running. The new version is extracted completely
before any file is replaced; if replacing fails, the previous version is restored.

**Uninstall:** *Settings › Apps › Installed apps › Isolarium › Uninstall*. Your data in
`%LOCALAPPDATA%\Isolarium` is kept unless you tick “Also delete Isolarium data” and confirm a second
time. Even then, virtual hard disks and VM files (`.vhdx`, `.vhd`, `.avhdx`, `.vmcx` …) are never
deleted, and the uninstaller never touches Hyper-V – your VMs, checkpoints, switches and system images
stay as they are. Membership in “Hyper-V Administrators” is kept. Uninstalling an installation for all users
asks for administrator rights; it deletes only your own data, never that of other users.

**Silent installation (IT departments):** no windows, result as exit code.

```powershell
Isolarium-Setup.exe --silent [--all-users] [--no-start-menu-shortcut] [--no-desktop-shortcut] [--language de] [--log C:\Logs\isolarium.log]
"C:\Program Files\Isolarium\Isolarium.Setup.exe" --uninstall --silent --all-users
```

`--all-users` needs an elevated prompt (or SYSTEM) – there is no UAC prompt in silent mode. `--language` sets
the app language for the current account only (not with `--all-users`). Silent uninstalling never deletes user
data. Exit codes: `0` success, `10` Isolarium is running, `11` running for another signed-in user, `12` not
installed, `13` package missing or damaged, `14` no write access, `15` invalid folder, `87` invalid arguments,
`740` administrator rights required, `1223` UAC prompt declined, `1603` other error, `1618` another setup is
running. The uninstall entry also provides a `QuietUninstallString`.

### Portable ZIP

1. **Download** `Isolarium-<version>-win-x64.zip` and check its checksum the same way
   (`Isolarium-<version>-win-x64.zip.sha256`).
2. **Extract** the ZIP to a folder of your choice (e.g. `C:\Tools\Isolarium`) – right-click ›
   *Extract All…*. Do not start the app from inside the ZIP.
3. **Start** `Isolarium.exe`. To remove Isolarium delete the folder (and `%LOCALAPPDATA%\Isolarium`,
   see [Data folder](#data-folder)).

Installer and ZIP use the same data folder, so you can switch between them.

> **SmartScreen:** Isolarium and its setup are not code-signed. On the first start Windows SmartScreen
> may show “Windows protected your PC”. Click **More info** › **Run anyway** – only if the checksum
> matches the one on the release page.

## Features

- **Overview** – one list with VMs, sandbox profiles and system images, sorted by type and
  name, with a filter (all / VMs / sandboxes / images). VMs show generation, processors,
  assigned memory, CPU load and uptime. The details of the selected entry (including the
  checkpoint tree of a VM) are shown on the right. The list refreshes every 3 seconds (F5 for
  a manual refresh).
- **New VM** – name, location, generation 1 or 2, static or dynamic memory, processors, disk
  (new VHDX, existing VHDX or none), network switch, ISO installation media, Secure Boot
  (Windows or Linux template), virtual TPM and automatic checkpoints. All input is validated
  immediately, including whether your account can write to the chosen folder. One button
  applies Windows 11 defaults.
- **VM actions** – start, shut down, turn off, pause, resume, connect (`vmconnect.exe`) and
  delete. Deleting asks for confirmation and removes disk files (including `*.avhdx`) only if
  you explicitly tick the box.
- **Checkpoints** – show as a tree, create, apply and delete (with confirmation).
- **Import a Hyper-V export** – either copy with a new ID into the default Hyper-V folders, or
  register in place. `Compare-VM` checks the export first; missing switches can be mapped or
  left unconnected, and name clashes get a suggested new name.
- **Import from VirtualBox/VMware** – `.vbox`, `.vmx`, `.ovf`, `.ova`, `.vdi`, `.vmdk`, `.vhd`.
  The dialog reads name, memory, processors, firmware, guest OS and disks, runs a checklist
  (snapshots, running source VM, free space, generation, guest tools) and converts the disks
  to dynamic VHDX. Source files are only read. Afterwards the "New VM" dialog opens prefilled,
  **without network**. `.vdi`/`.vmdk` need **qemu-img** (part of QEMU, not bundled); the app
  offers to install it with `winget`.
- **Windows Sandbox profiles** – stored as `.wsb` files, editable in a dialog: shared folders
  and whole drives (read-only by default, write access only per entry), network, memory,
  clipboard, printer, microphone, camera, vGPU and a logon command. Network drives are mapped
  through their UNC path. Existing `.wsb` files can be added after a checklist.
- **Pre-start check for sandboxes** – runs on every change, on device notifications and every
  10 seconds without freezing the UI. Errors (missing path, disconnected network drive,
  unreachable server, memory above the installed amount, settings locked by group policy …)
  block the start; warnings (write access to network or USB drives …) ask for confirmation.
  Only one sandbox runs at a time; the status bar shows it and offers "stop" and "open window".
- **System image** – creates a VHDX copy of the running Windows with Sysinternals Disk2vhd.
  The app checks Disk2vhd's Authenticode signature, BitLocker, target folder, file system,
  free space and administrator rights, preselects the right volumes and shows the estimated
  progress. A VM created from the image gets generation 2, TPM and **no network** (it has the
  same computer name and domain membership as the host). Disk2vhd is not bundled; the app
  offers to install it with `winget`.
- **Readable errors** – messages explain the cause; "show details" adds the technical text and
  matching Hyper-V event log entries, "copy" puts everything on the clipboard.
- **Privilege check at startup** – without administrator rights or membership in
  "Hyper-V Administrators" the app offers to restart elevated. If its program folder is
  writable without administrator rights (per-user install, portable ZIP), it recommends
  joining "Hyper-V Administrators" or installing for all users instead (see [SECURITY.md](SECURITY.md)).
- Light and dark Windows theme (WPF Fluent).
- **Language** – German, English and 23 machine-translated languages, including Arabic with a
  right-to-left layout, Chinese (Simplified) and Japanese; the language button in the status bar switches immediately, "As system" follows Windows
  (unsupported languages fall back to English).
- **Help menu** in the action bar: *About Isolarium* (version with commit hash, license,
  source, contact), *Report a translation error* (opens a prefilled GitHub issue) and
  *Support Isolarium*.

## 🌐 Languages

Isolarium is available in German (original), English, French, Spanish, Italian, Portuguese
(Portugal), Dutch, Polish, Swedish, Danish, Norwegian (Bokmål), Finnish, Czech, Slovak, Hungarian,
Romanian, Greek, Bulgarian, Croatian, Slovenian, Ukrainian, Russian, Arabic, Chinese (Simplified) and Japanese. Choose the language with the language button at the bottom right of
the status bar; the window switches immediately. "As system" (default) follows the Windows display
language; if Isolarium does not support it, the interface is English.

In Arabic the whole window is mirrored (right to left); paths, commands, file names, sizes and
numbers keep their left-to-right order and Latin digits. Paths always run left to right, even
with Arabic folder or file names (only a path inside a sentence of a message may still show an
Arabic part in reverse order).

Chinese (Simplified) and Japanese use the Windows fonts Microsoft YaHei UI and Yu Gothic UI;
access keys are shown after the text, as in Windows (e.g. "新建(C)…"). Traditional Chinese
systems use English.

> **Machine-translated:** German is the original and English is reviewed by hand. All other
> languages are translated with AI (with a glossary per language, see `docs/i18n-glossar/`, and a
> visual check of the dialogs), but have not been reviewed by native speakers. Please report
> mistakes or awkward wording via **Help › Report a translation error** (or the note at the bottom
> of the language menu) – it opens a [GitHub issue](https://github.com/Schwitalla-Alex/Isolarium/issues/new?template=translation.yml)
> with the language and version prefilled. Corrections are very welcome.

## Requirements

- Windows 11 with Hyper-V enabled (including the Hyper-V management tools)
- To build from source: [.NET 10 SDK](https://dotnet.microsoft.com/download) (`global.json` pins SDK 10)
- For sandboxes: Windows Sandbox, preferably the new version with the `wsb.exe` command line.
  Without `wsb.exe` the app starts the sandbox through a temporary `.wsb` file; it can then
  only be closed from the sandbox window.
- Administrator rights **or** membership in the local group "Hyper-V Administrators". The
  group is recommended, then the app runs without a UAC prompt:

  ```powershell
  # In an elevated PowerShell; sign out and back in afterwards
  Add-LocalGroupMember -SID 'S-1-5-32-578' -Member "$env:USERDOMAIN\$env:USERNAME"
  ```

`scripts\Test-HyperV.ps1` checks whether Hyper-V is ready.

## Build and run

```powershell
dotnet build Isolarium.slnx
dotnet test Isolarium.slnx
dotnet run --project src\Isolarium.App
```

In Visual Studio open `Isolarium.slnx`, set `Isolarium.App` as startup project and press F5.
The executable is `src\Isolarium.App\bin\Debug\net10.0-windows\Isolarium.exe`.
Every `dotnet test` run writes a trx log to `TestResults\` (ignored by git); in CI it is uploaded as the
artifact `testergebnisse`.

The unit tests replace Hyper-V with fakes. `scripts\Test-Smoke.ps1` is a short real test against Hyper-V: it
drives the app via UI Automation, creates a VM `TEST-Smoke` without disk or network adapter, starts, turns off
and deletes it, and checks that no error log was written. It touches nothing else and always cleans up. Run it
before merging updates of `Microsoft.PowerShell.SDK` or other .NET packages.

`scripts\Test-UiSmoke.ps1` runs in CI on the English Windows runner (Hyper-V running, no Windows Sandbox) against
the release package: permission window, overview, adding and checking a sandbox profile through the real file dialog, a
clean exit and no error log. In a Windows Sandbox (fresh Windows without Hyper-V) it also checks the "Hyper-V missing"
notice. For a manual test on English Windows 11 with Hyper-V and Sandbox inside a VM
with nested virtualization, `scripts\New-TestVmEnglish.ps1` creates `TEST-Win11-EN`; the checklist is in
`docs\Test-Englisches-Windows.md` (German).

`scripts\Test-SetupSandbox.ps1 -ProbeVersion 0.3.0 -PreviousVersion 0.2.5` tests the installer for real in a Windows
Sandbox (where it may write to `C:\Program Files` and `HKLM`): update from the previous release, both installation
types, switching between them, running instances (including a second local test user), silent install and uninstall
with their exit codes, and no crash reports in the event log.

The release package (self-contained, win-x64, ZIP with SHA-256 checksum in `artifacts\`) is
built by the same script the release workflow uses:

```powershell
.\scripts\Publish-Release.ps1
```

Pushing a tag `v<version>` (matching `Directory.Build.props` and a section in `CHANGELOG.md`)
starts the [release workflow](.github/workflows/release.yml).

### Screenshot mode

```powershell
Isolarium.exe --screenshot
```

Replaces personal names everywhere in the user interface – details, lists, tooltips, dialogs,
error messages, window titles and path fields – so screenshots can be published without editing:
paths in the user profile become `C:\Users\User\…` ("Benutzer" in German), the computer name
becomes "PC01", the domain "DOMAIN" and server names in network paths "SERVER". Paths you type
or pick are still used with their real location. Only "About Isolarium" and "Support Isolarium"
keep the developer's public contact details. So that pictures stay identical from version to version,
the screenshot mode also shows a fixed time, date and version (March 2, 2026, 9:30, version "x.y.z")
and a solid window background instead of Mica (which lets the desktop wallpaper shine through). Setup
and uninstaller show the fixed values with the environment variable `ISOLARIUM_SCREENSHOT=1`.

### User manual

The manual is written in Markdown in [docs/handbuch](docs/handbuch/README.md): German (`de`, the
original), English (`en`, translated by hand), Arabic (`ar`, right to left), Chinese (Simplified, `zh`), Japanese
(`ja`), French (`fr`), Spanish (`es`), Italian (`it`), Portuguese (Portugal, `pt`), Dutch (`nl`), Polish (`pl`), Swedish (`sv`), Danish (`da`), Norwegian Bokmål (`nb`), Finnish (`fi`), Czech (`cs`), Slovak (`sk`), Hungarian (`hu`), Romanian (`ro`), Greek (`el`), Bulgarian (`bg`), Croatian (`hr`), Slovenian (`sl`), Ukrainian (`uk`) and Russian (`ru`) – all
except German and English machine translated; languages without their own screenshots use the English ones –, with the same
chapters and the same picture names. The build checks that every path and command can be copied unchanged from the
PDF, `.docx` and `.odt`, that no fallback font is used, and that hyphenation works for every language with a free
LibreOffice hyphenation pattern (`scripts\Install-HandbuchWoerterbuecher.ps1`; Finnish, Arabic, Chinese and Japanese
without).
`scripts\New-HandbuchBilder.ps1 -Language <code>` creates the screenshots of one language with TEST entries
(and removes them again); it takes all names in the interface from the `.resx` files and only replaces pictures
that really changed (pixel comparison). `scripts\New-Handbuch.ps1` builds `Isolarium-Manual-<language>.pdf`
per language and a ZIP with all `.docx` and `.odt` files using pandoc and LibreOffice; the release workflow
attaches them. Tests check that every language has the same chapters and pictures as German and names
menus, buttons and fields exactly as its interface does.

## Data folder

All app data lives in `%LOCALAPPDATA%\Isolarium`: sandbox profiles (`Sandbox\Profile`),
`Sandbox\laufend.json`, the app settings `einstellungen.json` (language), the image list `systemabbilder.json`, the settings `systemabbild.json`
and `uebernahme.json`, the system image run folders and the error logs (`Logs`). Temporary
files go to `%TEMP%\Isolarium`. Delete the folder to reset the app.
The program files of the installer live separately in `%LOCALAPPDATA%\Programs\Isolarium` (“Just for me”)
or `C:\Program Files\Isolarium` (“For all users”), each with `install.json`, the list of installed files;
updates and uninstalling change only that folder. Each user keeps their own data folder in both cases.

## Project structure

```
src\Isolarium.App          WPF UI (views, view models, dialogs), MVVM with CommunityToolkit.Mvvm
src\Isolarium.Core         Models, interfaces (IHyperVService …), validation, data folder – no WPF
src\Isolarium.HyperV       Hyper-V access through the Hyper-V cmdlets in an embedded PowerShell 7
src\Isolarium.Sandbox      Windows Sandbox via wsb.exe (configuration, profiles, checks, start, status)
src\Isolarium.SystemImage  System image with Disk2vhd: checks, volume selection, signature, helper process
src\Isolarium.Migration    VM import (.vbox/.vmx/.ovf/.ova readers, disk headers, checklist, conversion)
src\Isolarium.Setup.Core   Installer logic: install, update, uninstall, system check, Hyper-V group – no WPF
src\Isolarium.Setup        Installer windows (WPF); built as one file by scripts\Publish-Release.ps1
tests\Isolarium.Tests      xUnit tests with fakes – never touch the real Hyper-V
assets\icon                App icon (ICO with 16–256 px, PNGs, GitHub social preview) and its Gemini original
scripts\IconTool           Regenerates the icon files from the original (not part of the solution)
docs\                      Design decisions and pitfalls (German)
```

Why Hyper-V is accessed through PowerShell rather than WMI is explained in
[docs/Entscheidungen.md](docs/Entscheidungen.md).

## ❤️ Support Isolarium

Isolarium is free open-source software under the [Apache License 2.0](LICENSE) and stays free –
no ads, no subscription and no features that are only unlocked after a donation. If Isolarium
helps you with Hyper-V and Windows Sandbox, I would appreciate a voluntary contribution:

**[❤ Donate via PayPal](https://www.paypal.com/ncp/payment/JS8K7QTNVQGN8)** – also by card, without a PayPal account.

**[☕ Donate via Ko-fi](https://ko-fi.com/alexforchheimgmail)** – one-time or monthly.

In the app, **Help › Support Isolarium** shows the same links plus the bank details for a
SEPA transfer (account holder Alexander Schwitalla, reference "Spende Isolarium", with copy
buttons). I cannot issue donation receipts; Isolarium is not a registered charity. Bug reports
and ideas via the [issues](https://github.com/Schwitalla-Alex/Isolarium/issues) are just as welcome.

## Contributing and security

See [CONTRIBUTING.md](CONTRIBUTING.md) and [SECURITY.md](SECURITY.md).

Dependencies are monitored by **Dependabot** (security alerts and weekly update pull requests for NuGet packages, GitHub Actions and the .NET SDK) and the code is scanned with **CodeQL**. Update pull requests are built and tested by CI and merged only after review – never automatically.

## License

Licensed under the [Apache License 2.0](LICENSE). Disk2vhd (Sysinternals) and qemu-img (QEMU)
are optional external tools under their own licenses and are not shipped with Isolarium.
Libraries used by Isolarium are listed in [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
