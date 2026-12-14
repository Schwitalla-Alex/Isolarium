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

## Scope notes

- Isolarium runs locally and does not open network ports or send telemetry.
- System images created with Disk2vhd contain **all data of the host unencrypted**. Protecting
  these files is the user's responsibility.
- Disk2vhd and qemu-img are external tools; the app verifies Disk2vhd's Microsoft Authenticode
  signature before starting it.

## Installer: per-user install and elevation

The setup installs Isolarium **for the current user only** into `%LOCALAPPDATA%\Programs\Isolarium`
without administrator rights. That folder is **writable by the user's own, non-elevated
processes**. Isolarium can start parts of itself with administrator rights after a UAC prompt:
the system image helper (`Isolarium.exe --systemabbild-helfer`, which starts Disk2vhd) and
“Restart as administrator” when the account lacks Hyper-V rights. Malware already running under
the same account could replace files in the program folder and get its code run elevated the next
time you confirm such a UAC prompt. The same applies to the portable ZIP extracted to a
user-writable folder.

Mitigations today: the UAC prompt appears only when you start one of these actions yourself (an
unexpected prompt is a warning sign – the program is not code-signed, so the prompt cannot show a
verified publisher); membership in “Hyper-V Administrators” avoids
the restart as administrator altogether; the helper verifies Disk2vhd's Microsoft signature before
starting it. The only setup step that requests elevation – adding your account to “Hyper-V
Administrators” – runs only when you tick it, and accepts nothing but a user account SID.

A possible later option is **“Install for all users”** into `C:\Program Files\Isolarium`, which
only administrators can modify. Until then, extract or install Isolarium only on machines where
you trust the software running under your account.
