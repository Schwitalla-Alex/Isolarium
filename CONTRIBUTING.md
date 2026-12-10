# Contributing to Isolarium

Thank you for your interest! Bug reports, ideas and pull requests are welcome.

> The user interface is currently **German**. Code comments, commit messages and the design
> notes in `docs/Entscheidungen.md` are German too. Issues and pull requests may be written in
> English or German.

## Before you start

- Read [docs/Entscheidungen.md](docs/Entscheidungen.md) – it records design decisions and known
  pitfalls (Hyper-V, Windows Sandbox, Disk2vhd).
- For larger changes please open an issue first so we can agree on the approach.

## Build and test

```powershell
dotnet build Isolarium.slnx
dotnet test Isolarium.slnx
```

Requirements: Windows 11, .NET 10 SDK, Hyper-V enabled (only for running the app, not for the
tests).

## Rules

- **Unit tests must never touch the real Hyper-V, Windows Sandbox or real drives.** All system
  access sits behind interfaces (`IHyperVService`, `ISandboxService`, `ISystemInfo` …); tests use
  the fakes in `tests/Isolarium.Tests/Fakes`.
- When testing manually, name test VMs with a clear prefix (e.g. `TEST-`) and remove them
  afterwards. Never modify the `Default Switch`, existing VMs, disks, checkpoints or switches.
- Write tests to temporary folders only and clean up afterwards.
- MVVM: no logic in code-behind beyond pure view concerns.
- Segoe Fluent Icons glyphs are written as escapes in source (`"\uE7BA"`), never as the
  (invisible) character.
- Keep commits small; every commit must build and pass all tests.
- All user-visible texts live in `.resx` files (German neutral, English complete, ICU MessageFormat
  with named placeholders). A test flags hard-coded texts. To spot untranslated or truncated texts,
  build with the pseudo language (Debug only) and pick "Pseudo (qps-ploc)" in the language menu:

  ```powershell
  dotnet build Isolarium.slnx -p:IsolariumPseudo=true
  ```
- Translations: German is the original, English is reviewed by hand, all other languages are
  machine-translated with a glossary per language (`docs/i18n-glossar/`). Corrections are welcome as
  an issue ("Report a translation error") or a pull request that edits `<Set>.<language>.resx`; keep
  placeholders, plural categories and the `_` access key, and use the terms from the glossary.

## Pull requests

1. Fork the repository and create a branch.
2. Make your change including tests.
3. Make sure `dotnet build` shows no warnings and `dotnet test` passes.
4. Describe what changed and why.

By submitting a contribution you agree that it is licensed under the
[Apache License 2.0](LICENSE).
