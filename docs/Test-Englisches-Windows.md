# Test auf englischem Windows

Zwei Stufen:

1. **Automatisch in der CI** (`scripts\Test-UiSmoke.ps1`, Job „Release-Trockenlauf“): Der GitHub-Runner ist ein
   englisches Windows Server; Hyper-V läuft dort, die Windows Sandbox fehlt, das Konto ist nicht in
   „Hyper-V-Administratoren“. Geprüft werden das Rechte-Fenster, die Übersicht, ein Sandbox-Profil (Hinzufügen über den echten Dateidialog, Prüfung, Speichern), sauberes Beenden
   und dass kein Fehlerprotokoll entsteht. Bei Fehlern liegen Bilder und Texte im Artefakt `ui-smoke`.
   Den Fall „Hyper-V fehlt“ (Hinweis in der Übersicht, sauberes Beenden) prüft derselbe Test in der Windows Sandbox
   (Paket und Skript schreibgeschützt einbinden, Aufruf mit `-Language en`, siehe `docs\Entscheidungen.md`).
   Lokal: `.\scripts\Test-UiSmoke.ps1 -Language en` (mit Hyper-V entfällt das Rechte-Fenster, wenn das Konto in der
   Gruppe „Hyper-V-Administratoren“ ist).
2. **Von Hand in einer TEST-VM** mit englischem Windows 11 und verschachtelter Virtualisierung – für alles, was echtes
   Hyper-V und eine echte Sandbox braucht. Ablauf unten.

## TEST-VM anlegen

ISO: **Windows 11 Enterprise Evaluation**, *English (United States)*, 64-bit ISO, vom Microsoft Evaluation Center
(`https://www.microsoft.com/evalcenter` → Windows 11 Enterprise). Die Evaluation läuft 90 Tage.

```powershell
.\scripts\New-TestVmEnglish.ps1 -IsoPath <Pfad zur ISO>
```

Das Skript zeigt die Werte vor dem Anlegen und fragt nach. Standard: 4 Prozessoren, **8 GB fest** (verschachtelte
Virtualisierung verträgt keinen dynamischen Speicher), 80 GB VHDX dynamisch, Default Switch (nur verbunden),
MAC-Spoofing, Secure Boot, vTPM. Vorher den freien Arbeitsspeicher prüfen: 8 GB fest plus Reserve für den Rechner.

## In der VM

1. Windows installieren (Sprache und Tastatur Englisch). Bei der Einrichtung „Domain join instead“ wählen, um ein
   lokales Konto ohne Microsoft-Konto anzulegen.
2. Als Administrator: Hyper-V und Windows Sandbox einschalten (nur **in der VM**), neu starten:
   `Enable-WindowsOptionalFeature -Online -FeatureName Microsoft-Hyper-V-All, Containers-DisposableClientVM -All`
3. Isolarium-Setup (Release-Entwurf oder `scripts\Publish-Release.ps1`) in die VM kopieren, z. B. über eine
   erweiterte Sitzung oder eine ISO.

Arbeitsspeicher in der VM: Sandbox und innere TEST-VM **nacheinander**, nie gleichzeitig. Die innere TEST-VM bekommt
**höchstens 1 GB**, das Sandbox-Profil 2048 MB.

## Prüfliste

Alles auf Englisch, ohne Sprachumstellung in der App („As system (English)“):

- [ ] Setup: Texte Englisch, Systemprüfung (Hyper-V, Sandbox, Gruppe), Installation „only for me“, Startmenü-Eintrag.
- [ ] Erster Start ohne Gruppe/Adminrechte: Rechte-Fenster verständlich; „Restart as administrator“ fragt per UAC.
- [ ] Übersicht: Spalten, Einheiten („GB“, „MB“), Datum und Uhrzeit im englischen Format, keine deutschen Reste.
- [ ] **Sandbox** (innere TEST-VM aus): Profil „TEST-EN“ mit 2048 MB und einem freigegebenen Ordner anlegen, Prüfung
      ohne Fehler, „Save and start“, Ordner in der Sandbox sichtbar, Sandbox über die App stoppen.
- [ ] **Innere TEST-VM** (Sandbox gestoppt): „New › Virtual machine › Create new VM“, Name „TEST-Inner“,
      Arbeitsspeicher **1024 MB** fest, ohne Festplatte, ohne Netzwerk, ohne Installationsmedium. Starten, Checkpoint
      anlegen, ausschalten, Checkpoint anwenden, VM über die App löschen.
- [ ] Systemabbild-Bereich: Prüfungen erscheinen (kein echtes Abbild erstellen).
- [ ] Übernahme: Dialog öffnet, qemu-img-Hinweis verständlich (keine echte Übernahme nötig).
- [ ] Help › About Isolarium: Version und Texte Englisch; englisches Handbuch (PDF aus dem Release) passt zur Oberfläche.
- [ ] Deinstallation über „Settings › Apps › Installed apps“: Texte Englisch, danach keine Reste in
      `%LOCALAPPDATA%\Programs\Isolarium`.
- [ ] `%LOCALAPPDATA%\Isolarium\Logs` leer (kein Fehlerprotokoll).

Befunde mit Bildschirmfoto notieren (in der VM `--screenshot` verwenden, dann stehen keine echten Namen im Bild).

## Aufräumen

```powershell
.\scripts\New-TestVmEnglish.ps1 -Remove
```

Entfernt nur diese VM und ihre VHDX (nach Rückfrage). Die ISO bleibt liegen.
