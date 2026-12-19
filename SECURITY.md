# Security policy

Isolarium manages virtual machines, sandboxes and full disk images of the host, so security
issues matter.

## Reporting a vulnerability

Please **do not** open a public issue for security problems. Use GitHub's
[private vulnerability reporting](../../security/advisories/new) ("Report a vulnerability" on
the *Security* tab) instead. Include steps to reproduce, the affected version or commit and
the impact you expect.

You will get an answer as soon as possible; this is a spare-time project, so please allow a
few days.

## Supported versions

Only the latest version on the default branch receives fixes.

## Automated checks

- **Dependabot** is enabled: security alerts and security updates, plus weekly version updates
  for NuGet packages, GitHub Actions and the .NET SDK (`.github/dependabot.yml`). Every update
  arrives as a pull request that CI builds and tests; it is merged only after review, never
  automatically.
- **CodeQL** code scanning (default setup) analyzes the code on pushes and pull requests.

## Scope notes

- Isolarium runs locally and does not open network ports or send telemetry.
- System images created with Disk2vhd contain **all data of the host unencrypted**. Protecting
  these files is the user's responsibility.
- Disk2vhd and qemu-img are external tools; the app verifies Disk2vhd's Microsoft Authenticode
  signature before starting it.

## Installer: per-user install and elevation

The setup installs Isolarium **for the current user only** into `%LOCALAPPDATA%\Programs\Isolarium`
without administrator rights. That folder is **writable by the user's own, non-elevated
processes**. The same applies to the portable ZIP extracted to a user-writable folder. Two
features need administrator rights after a UAC prompt:

- **System image:** Isolarium does **not** run any of its own files elevated. It starts Windows
  PowerShell from `System32` (which only administrators can modify) with a fixed script passed
  on the command line (`-NoProfile -EncodedCommand …`); the script is never written to a file. It
  restricts PowerShell's module path to `System32`, opens Disk2vhd read-only so it cannot be
  swapped, verifies its embedded Microsoft Authenticode signature, starts it, reports progress
  and handles cancellation. Paths are inserted only as quoted string literals.
- **“Restart as administrator”** when the account lacks Hyper-V rights restarts the whole app
  elevated. If the program folder is writable without administrator rights, the startup dialog
  now recommends joining the local group **“Hyper-V Administrators”** first (with the reason) and
  no longer offers the restart as the default button. Group members never need administrator
  rights for Isolarium.

**Honest limit:** whoever can change Isolarium's files can also change the `Isolarium.exe` that
builds and passes the script – a modified app could start a different script elevated, and the
UAC prompt would still show “Windows PowerShell” by Microsoft. What the change prevents is code
from the program folder (replaced DLLs, files swapped after the app started) running elevated.
Full protection needs an installation that only administrators can modify, such as
`C:\Program Files`.

Further mitigations: the UAC prompt appears only when you start one of these actions yourself (an
unexpected prompt is a warning sign – the program is not code-signed, so the prompt cannot show a
verified publisher). The only setup step that requests elevation – adding your account to
“Hyper-V Administrators” – runs only when you tick it, and accepts nothing but a user account SID.

Since 0.3.0 the setup offers **“For all users”**: Isolarium goes to `C:\Program Files\Isolarium`, which
only administrators can modify – this closes the gap described above. Details:

- The setup itself still runs without administrator rights. Only the all-users work runs in a second,
  elevated instance of the same setup file. Its command line accepts **fixed actions only**
  (`--alle-benutzer installieren|entfernen` plus two shortcut flags) – no paths; the folder is fixed and the
  package is extracted from the elevated process's **own** file, never copied from a user-writable folder.
  User-specific steps (app language, “Hyper-V Administrators” membership, removing the per-user installation,
  the data folder) stay in the non-elevated process.
- Uninstalling for all users runs elevated from `C:\Program Files\Isolarium`. Files that are still in use are
  removed by Windows PowerShell from `System32` with a script passed on the command line
  (`-EncodedCommand`, never a file in `%TEMP%`); the list of files lies in the program folder itself.
- **Uncontrolled DLL search path in elevated setup steps (fixed in 0.3.0; affects 0.2.0–0.2.5).**
  *Type:* CWE-427 (uncontrolled search path element). *Affected:* the elevated step of the setup that adds your
  account to “Hyper-V Administrators” in versions 0.2.0 to 0.2.5. The app itself, the portable ZIP and
  per-user uninstall do not run elevated and are not affected. *Preconditions:* an attacker must already be
  able to write files as your user account (for example malware running under your account), and you must
  then run the setup and approve the UAC prompt for the group membership. Then a library placed in a folder
  your account can write to could be loaded by the elevated step and run with administrator rights.
  *Fix:* since 0.3.0 no elevated step runs from a user-writable folder. The UAC prompt starts **Windows
  PowerShell from `System32`** with a fixed script on the command line (`-EncodedCommand`, no file). It copies
  the setup into a new folder under `C:\Program Files` that only Administrators and SYSTEM can access (no
  inherited permissions), verifies the copy against the SHA-256 hash the non-elevated setup computed of its own
  file before the prompt (exit code 16 and nothing installed if they differ – this detects a file swapped
  between the UAC prompt and the copy), keeps everything the copy unpacks inside that folder, runs it with the
  fixed arguments and deletes the folder afterwards. This applies to both elevated helpers (all-users
  install/uninstall and “Hyper-V Administrators”); we verified it in a Windows Sandbox before and after the
  change. The elevated uninstall runs from `C:\Program Files\Isolarium` and was not affected. As a consequence
  the UAC prompt names **Windows PowerShell** (Microsoft Windows) as the program.
  *Workaround for older versions:* do not use the setup's group option; add the account to the group yourself
  in an administrator PowerShell (`Add-LocalGroupMember -SID S-1-5-32-578 -Member <account>`).
- **Remaining risks:**
  - Malware already running under your account could replace the downloaded setup before you start it (a swap
    after the start is detected by the hash check). That requires code running as you – it can then also wait for any
    other elevation. The setup is not code-signed (“Unknown publisher”). Check the SHA-256 checksum.
  - **Silent installation for all users** (`--silent --all-users`) is started elevated by an administrator or a
    deployment tool and runs from wherever it is started. Start it only from a folder that only administrators
    can write to (deployment tools running as SYSTEM normally do; `%TEMP%` of SYSTEM is protected as well), not
    from *Downloads* of a user account.
  - If Windows PowerShell is blocked or limited to Constrained Language Mode (e.g. by WDAC/AppLocker), the
    elevated helpers fail instead of falling back to the unsafe direct start.

Users who keep the per-user installation or the portable ZIP should extract or install Isolarium only on
machines where they trust the software running under their account, and prefer membership in “Hyper-V
Administrators” over running Isolarium as administrator.
