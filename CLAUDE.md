# CLAUDE.md – Isolarium

## Projekt

Isolarium ist eine Open-Source-Windows-Desktop-Anwendung (Apache 2.0), mit der man Hyper-V
leichter einrichten und bedienen kann: VMs anlegen und verwalten, Checkpoints, virtuelle
Switches, Übernahme von VirtualBox/VMware, Systemabbild mit Disk2vhd. Dazu kommt Windows
Sandbox (Profile als .wsb-Dateien, Steuerung über `wsb.exe`).

- Technik: C#, WPF, MVVM (CommunityToolkit.Mvvm), **.NET 10 (LTS)**, `net10.0-windows`,
  Solution `Isolarium.slnx`, Tests mit xUnit
- Hyper-V wird über die PowerShell-Cmdlets (`New-VM`, `Get-VM`, `Checkpoint-VM` …) im
  eingebetteten PowerShell 7 angesteuert
- Zielsystem: Windows 11 mit Hyper-V; keine Rücksicht auf ältere Windows- oder .NET-Versionen
- Datenordner: `%LOCALAPPDATA%\Isolarium`, temporäre Dateien `%TEMP%\Isolarium`
  (zentral in `Isolarium.Core.AppDataPaths`)

## Sprache

- Alle Antworten, Pläne und Abschlussmeldungen immer auf **Deutsch**; den Benutzer **duzen**.
  (Die Oberfläche der App siezt weiterhin – das gilt nur für die Unterhaltung.)
- Oberfläche, Code-Kommentare, Commit-Nachrichten, `docs\Entscheidungen.md` und diese Datei:
  **Deutsch**.
- README, CONTRIBUTING, SECURITY.md und Issue-Vorlagen: **Englisch** (mit dem Hinweis, dass
  die Oberfläche derzeit Deutsch ist).

## Ordnerstruktur

```
src\        Quellcode der Anwendung
tests\      Unit-Tests
scripts\    Hilfsskripte (z. B. Test-HyperV.ps1 – prüft, ob Hyper-V einsatzbereit ist)
docs\       Entscheidungen und Notizen, docs\images\ für Screenshots
.github\    Issue-Vorlagen
```

## Git

- Öffentliches Repository: https://github.com/Schwitalla-Alex/Isolarium (Remote `origin`),
  Haupt-Branch **`main`**.
- **Push nur nach ausdrücklicher Freigabe** des Benutzers – nie selbstständig `git push`.
- Persönliche, rechnerspezifische Hinweise stehen in `CLAUDE.local.md` (in der `.gitignore`,
  wird nie versioniert). Solche Angaben nie in versionierte Dateien schreiben.
- **Commits selbstständig** nach jedem abgeschlossenen, lauffähigen Arbeitsschritt (Projekt
  baut, Tests laufen). Lieber viele kleine Commits als einen großen. Nachrichten kurz und auf
  Deutsch, z. B. „VM-Liste mit Statusanzeige ergänzt“.
- Nicht lauffähige Zwischenstände nicht committen.
- Keine verlaufsverändernden oder zerstörerischen Befehle ohne ausdrückliche Rückfrage:
  `git reset --hard`, `git clean`, `git rebase`, `git commit --amend`, `git push --force`,
  Löschen von Branches.
- Keine Pull Requests, Releases, Issues oder Kommentare auf GitHub ohne Freigabe.
- **Dependabot-PRs nie automatisch mergen** (kein Auto-Merge, kein `gh pr merge`): erst nach grüner CI und
  ausdrücklicher Freigabe des Benutzers. Konfiguration in `.github/dependabot.yml`.
- Bei Updates von `Microsoft.PowerShell.SDK` oder anderen .NET-Paketen vor dem Merge den Smoke-Test
  `scripts\Test-Smoke.ps1` mit dem Branch-Build ausführen (echte TEST-VM, räumt selbst auf).
- Bei einem roten Test immer zuerst Name und Fehlermeldung aus dem Protokoll festhalten, bevor neu gestartet
  wird: lokal `TestResults\tests_*.trx` (jeder `dotnet test`-Lauf schreibt eines), in der CI das Artefakt
  `testergebnisse`.
- Nichts committen, was persönliche Daten enthält (Rechner-, Benutzer-, Server- oder
  Firmennamen, private Pfade, E-Mail-Adressen). Screenshots mit `--screenshot` aufnehmen; Design
  erzwingt die Umgebungsvariable `ISOLARIUM_THEME=Light` bzw. `Dark` (App und Setup, ohne Eintrag in der Oberfläche).
- **Einzige Ausnahme:** Name, IBAN, Verwendungszweck, Ko-fi-Name, Ort und Kontakt-E-Mail des
  Entwicklers (wie in StudyScope) nur in `src\Isolarium.Core\Support\donation.json`,
  `.github\FUNDING.yml`, dem Abschnitt „Support Isolarium“ der README und
  `AboutWindow.xaml`. Überall sonst gilt das Verbot weiter (auch nicht in `.resx`, Tests,
  Kommentaren oder Doku).

## Version und CHANGELOG

- Semantic Versioning; die Version steht **nur** in `Directory.Build.props` (`Version`,
  `AssemblyVersion`, `FileVersion` zusammen ändern), alles andere liest `AppInfo.Version`.
- Patch (0.1.**x**) für Fehlerbehebungen, Minor (0.**x**.0) für neue Funktionen, Major erst ab
  1.0 bei Änderungen, die gespeicherte Daten oder Bedienung grundlegend ändern.
- Jede Änderung für Benutzer sofort in `CHANGELOG.md` unter `## [Unveröffentlicht]` eintragen.
  Die Versionsnummer wird erst beim Release angehoben; Tags und Releases nur gemeinsam mit dem
  Benutzer.
- Release: Tag `v<Version>` startet `.github/workflows/release.yml` (Einstellung `RELEASE_DRAFT`);
  lokal dasselbe Paket mit `scripts\Publish-Release.ps1`. Neue Sprache der Oberfläche auch in
  `SatelliteResourceLanguages` (`Directory.Build.props`) eintragen.

### Ablauf einer Veröffentlichung

Jeder Schritt nach außen (Push, Tag, Release, Sicherheitshinweis) nur mit Freigabe des Benutzers.

1. `dotnet sdk check`, Release-Build mit `-warnaserror`, alle Tests; Datum des Abschnitts in `CHANGELOG.md` prüfen.
2. Wurde das Setup geändert: `scripts\Test-SetupSandbox.ps1` ausführen. Betrifft es die Schritte mit
   Administratorrechten, prüft der Benutzer zusätzlich nach `docs\Test-Fuer-alle-Benutzer.md` in einer TEST-VM
   (die Sandbox hat keine echte UAC-Abfrage). Vor dem Push nachfragen, ob das erledigt ist.
3. Nur `main` pushen (nie `--all`) und die CI abwarten. Erst wenn sie grün ist, den Tag `v<Version>` setzen und pushen.
4. Entwurf prüfen (Text, Setup, ZIP, Prüfsummen, Handbücher in allen Sprachen), dann
   `gh release edit v<Version> --draft=false --latest`.
5. Schließt die Version eine Sicherheitslücke: Push, Release und GitHub Security Advisory am selben Tag, das Advisory
   erst nach dem Release. Vorher nichts dazu öffentlich machen.
6. Homepage nachziehen (siehe unten).

Rotes Release: Tag nur nach Rückfrage löschen oder neu setzen.

### Homepage des Entwicklers

- Sie beschreibt Isolarium und verlinkt auf `releases/latest/download/`. **Diese Dateinamen nicht ändern**, sonst brechen
  die Links: `Isolarium-Setup.exe`, `Isolarium-Setup.exe.sha256`, `Isolarium-Manual-<Sprache>.pdf` und
  `Isolarium-<Version>-win-x64.zip`.
- Die Versionsnummer holt sie selbst von GitHub. Nach einem Release prüfen, ob Funktionen, Voraussetzungen, Installation
  und Bilder dort noch stimmen, und den Ersatzwert `Ersatzversionen` in ihrer `appsettings.json` anheben.
- Sie ist ein eigenes Projekt: von hier aus nur lesen und nötige Änderungen dem Benutzer nennen.

## Dokumentation pflegen

- Vor größeren Änderungen `docs\Entscheidungen.md` lesen (Entscheidungen und Stolperfallen).
- Nach jeder abgeschlossenen Aufgabe, vor dem letzten Commit:
  - neue Entscheidungen, Fehlerursachen und Stolperfallen in `docs\Entscheidungen.md`,
  - neue Funktionen in der `README.md` (Englisch),
  - nur Regeln, die in **jeder** Sitzung gelten müssen, in diese Datei.
- In der Abschlussmeldung kurz nennen, was in welcher Datei ergänzt wurde.
- Diese Datei kurz halten; Details gehören nach `docs\Entscheidungen.md`.
- Build-Ausgaben (`bin\`, `obj\`, `.vs\`) gehören nicht ins Repository – siehe `.gitignore`.

## Sicherheitsregeln beim Entwickeln (Hyper-V)

Entwickelt wird auf echten Rechnern mit aktivem Hyper-V.

- Beim Testen **keine vorhandenen VMs, Festplatten (VHDX), Checkpoints oder Switches**
  ändern oder löschen, ohne vorher nachzufragen.
- Test-VMs immer mit eindeutigem Präfix benennen (z. B. `TEST-`) und danach wieder entfernen.
- Den `Default Switch` nie verändern oder löschen.
- Keine Windows-Features aktivieren oder deaktivieren und keine Boot-Einstellungen (`bcdedit`)
  ändern.
- Unit-Tests dürfen nicht auf das echte Hyper-V, die echte Sandbox oder echte Laufwerke
  zugreifen; der Zugriff liegt hinter Interfaces und wird in Tests durch Attrappen ersetzt.

## Testen von Sandbox und Systemabbild

- **Kein echtes Systemabbild** des Entwicklungsrechners erstellen (zu groß, private Daten).
  Prüfungen, Oberfläche und Start/Abbruch nur mit Attrappen bzw. Unit-Tests testen; den echten
  Lauf macht der Benutzer selbst.
- Auf echten Laufwerken und Netzlaufwerken **nur lesend** testen, nie Dateien darauf ändern.
  Für Schreibtests eigene Testordner (Scratchpad oder `%TEMP%`) verwenden und danach löschen.
- Testdaten der App (`%LOCALAPPDATA%\Isolarium`, z. B. Testprofile) danach wieder entfernen.
- Prüfungen in einer laufenden Sandbox mit `wsb exec --id <ID> -r System -c "…"`
  (`ExistingLogin` geht nur mit offenem Fenster). Laufende Sandbox danach mit
  `wsb stop --id <ID>` beenden.
- Für Übernahme-Tests nur winzige TEST-Platten erzeugen (`qemu-img create -f vdi … 64M`),
  keine großen VMs herunterladen.
- Bei Änderungen an der Plattenumwandlung (`DiskConversionRunner`) oder der Pfadbrücke (`AsciiPathBridge`) vor dem
  Push den echten Test mit qemu-img ausführen, einschließlich Gegenprobe:
  `$env:ISOLARIUM_QEMU_TEST=1; dotnet test --filter "FullyQualifiedName~QemuNonAscii"` (ohne die Variable endet er still).

## Stolperfallen der Werkzeuge

- In Windows PowerShell 5.1 müssen innere Anführungszeichen an native Programme als `\"`
  geschrieben werden, und ein leeres Argument (`""`) wird gar nicht übergeben.
- In PowerShell bei .NET-Aufrufen (`[IO.File]`, `[IO.Directory]`, `[IO.Compression.ZipFile]` usw.) immer absolute
  Pfade übergeben (`Resolve-Path`, `Join-Path $PWD …` bzw. `Join-Path $root …`): .NET hat einen eigenen aktuellen
  Ordner, der nicht mit `Set-Location` mitwandert.
- In Git Bash kommt `\\` in `sed`/`perl`-Mustern nicht als Backslash an – Windows-Pfade
  dort mit `\x5C` schreiben oder das Edit-Werkzeug nehmen.
- Symbole der Schrift Segoe Fluent Icons im Quelltext immer als Escape schreiben
  (`""`), nie als Zeichen – die Zeichen sind unsichtbar. Werkzeuge können ein
  Escape beim Schreiben in das Zeichen umwandeln; danach prüfen.
- Hyper-V-Befehle brauchen Administratorrechte oder die Mitgliedschaft in der Gruppe
  „Hyper-V-Administratoren“.
