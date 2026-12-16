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

A possible later option is **“Install for all users”** into `C:\Program Files\Isolarium`, which
only administrators can modify. Until then, extract or install Isolarium only on machines where
you trust the software running under your account, and prefer membership in “Hyper-V
Administrators” over running Isolarium as administrator.
