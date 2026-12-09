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
