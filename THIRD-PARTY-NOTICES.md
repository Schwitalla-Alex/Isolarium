# Third-party notices

Isolarium itself is licensed under the [Apache License 2.0](LICENSE). It uses the following
libraries, which are distributed with the application under their own licenses. The full license
texts are available at the linked project pages and in the respective NuGet packages.

| Library | Version | License | Project |
|---|---|---|---|
| CommunityToolkit.Mvvm | 8.4.2 | MIT | https://github.com/CommunityToolkit/dotnet |
| MessageFormat (Jeffijoe.MessageFormat) | 8.0.0 | MIT | https://github.com/jeffijoe/messageformat.net |
| Microsoft.Extensions.Hosting (and dependencies) | 10.0.15 | MIT | https://github.com/dotnet/runtime |
| Microsoft.PowerShell.SDK (and dependencies) | 7.6.10 | MIT | https://github.com/PowerShell/PowerShell |
| System.Management | 10.0.15 | MIT | https://github.com/dotnet/runtime |

Build only (not shipped): `build/i18n/FillTranslationGaps.cs` was taken from StudyScope by the
same author (Apache License 2.0).

## Optional external tools (not shipped)

Sysinternals Disk2vhd and qemu-img (QEMU) are optional programs that the user installs
separately under their own licenses. Isolarium only starts them as separate processes.
