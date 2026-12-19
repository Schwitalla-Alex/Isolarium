# Prüfliste: „Für alle Benutzer“ mit echter UAC-Abfrage (Standardbenutzer)

Die Windows Sandbox hat keine echte UAC-Abfrage (ihr Konto ist Administrator). Diese Prüfung von Hand in einer
TEST-VM mit Windows 11 ergänzt `scripts\Test-SetupSandbox.ps1`. Dauer etwa 20 Minuten.

## Vorbereitung

- In der VM zwei lokale Konten: **TEST-Admin** (Administrator) und **TEST-Standard** (Standardbenutzer).
  Angemeldet wird als **TEST-Standard**; bei der UAC-Abfrage gibt man Name und Kennwort von TEST-Admin ein.
- Checkpoint der VM anlegen („vor Setup-Test“), damit sich jeder Schritt wiederholen lässt.
- `Isolarium-0.2.5-Setup.exe` und das neue Setup (Probe oder Release-Entwurf) nach `C:\Users\Public\Downloads`
  kopieren, Prüfsummen vergleichen.

## 1. Installation für alle Benutzer

1. Als TEST-Standard das neue Setup starten. Seite „Installationsart und Ordner“: „Nur für mich“ ist vorgewählt.
2. „Für alle Benutzer“ wählen: Der Ordner zeigt `C:\Program Files\Isolarium` und lässt sich nicht ändern.
3. Weiter bis „Optionen“: Unter der Zusammenfassung steht der Hinweis „Windows fragt gleich nach Administratorrechten
   für „Windows PowerShell“ …“ (auch nur mit dem Häkchen für die Gruppe, nicht bei „Nur für mich“ ohne Häkchen).
   „Installieren“: **Die UAC-Abfrage verlangt Anmeldedaten** (Dialog „Windows PowerShell“, Herausgeber
   „Microsoft Windows“ – seit der DLL-Absicherung startet PowerShell aus System32 die geschützte Kopie des Setups;
   unter „Weitere Details“ steht `-EncodedCommand …`). Mit TEST-Admin bestätigen. Danach darf unter
   `C:\Program Files` kein Ordner `Isolarium-Setup-…` übrig sein.
4. Erwartet: „Isolarium … ist für alle Benutzer installiert in C:\Program Files\Isolarium.“
5. Prüfen:
   - Startmenü (alle Programme) und Desktop: „Isolarium“.
   - *Einstellungen › Apps › Installierte Apps*: ein Eintrag „Isolarium“.
   - Isolarium starten: Es läuft **ohne** Administratorrechte; erscheint das Rechte-Fenster (TEST-Standard ist nicht
     in „Hyper-V-Administratoren“), fehlt dort der Hinweis auf einen beschreibbaren Programmordner.
   - Sprache der App = Sprache, die im Setup gewählt war (Einstellungen von TEST-Standard).
   - Ordner `C:\Program Files\Isolarium` als TEST-Standard: eine Datei darin umbenennen → **verweigert**.

## 2. UAC abgelehnt

1. Isolarium beenden. Setup erneut starten, „Für alle Benutzer“ (ist jetzt vorgewählt), Installieren.
2. In der UAC-Abfrage **Nein** wählen.
3. Erwartet: verständliche Meldung („Die Zustimmung für Administratorrechte wurde nicht erteilt. Es wurde nichts verändert.“), „Erneut versuchen“ möglich,
   installierte Version unverändert.
4. **Austausch während der Abfrage:** Setup (in *Downloads*) erneut starten, „Für alle Benutzer“, Installieren. Solange
   die UAC-Abfrage offen ist, im Explorer die Setup-Datei umbenennen (geht trotz laufendem Setup) und eine andere
   Exe unter dem alten Namen ablegen (z. B. eine Kopie von `notepad.exe`). Dann UAC bestätigen.
   Erwartet: Meldung „Die Setup-Datei wurde verändert … Aus Sicherheitsgründen wurde nichts installiert …“
   (Rückgabecode 16), kein Notepad startet, unter `C:\Program Files` kein Ordner `Isolarium-Setup-…`.

## 3. Wechsel von „Nur für mich“

1. Checkpoint zurücksetzen. Als TEST-Standard **0.2.5** installieren (nur für mich), Isolarium einmal starten,
   Sprache ändern, ein Sandbox-Profil anlegen (falls Sandbox vorhanden), beenden.
2. Neues Setup: Vorschlag „Nur für mich“ (Update). Auf „Für alle Benutzer“ wechseln: Häkchen „Meine bisherige
   Installation in … entfernen“ ist gesetzt. Installieren, UAC mit TEST-Admin bestätigen.
3. Erwartet: Installation für alle vorhanden; `%LOCALAPPDATA%\Programs\Isolarium` und der eigene Eintrag unter „Apps“
   sind weg; Sprache und Sandbox-Profil sind noch da.
4. Gegenprobe: 0.2.5 wieder installieren, Isolarium **laufen lassen**, neues Setup, „Für alle Benutzer“ →
   Meldung „Isolarium läuft noch“ **ohne** UAC-Abfrage.

## 4. Zweiter Benutzer angemeldet

1. Mit „Benutzer wechseln“ zusätzlich als TEST-Admin anmelden und dort Isolarium (für alle) starten. Zurück zu
   TEST-Standard (TEST-Admin bleibt angemeldet).
2. Neues Setup (Update für alle) starten, UAC bestätigen.
3. Erwartet: Meldung, dass Isolarium **bei einem anderen angemeldeten Benutzer** läuft; nichts verändert.
4. Ebenso *Einstellungen › Apps › Isolarium › Deinstallieren* → dieselbe Meldung, nichts gelöscht.
5. Bei TEST-Admin Isolarium schließen.

## 5. Deinstallation

1. Als TEST-Standard *Einstellungen › Apps › Isolarium › Deinstallieren*. Text nennt „für alle Benutzer“ und dass
   Windows nach Administratorrechten fragt. Häkchen „Auch die Daten … löschen“ setzen.
2. UAC mit TEST-Admin bestätigen.
3. Erwartet: „Isolarium wurde deinstalliert“; nach spätestens einer Minute ist `C:\Program Files\Isolarium` leer
   bzw. weg; Startmenü, Desktop und Eintrag unter „Apps“ sind weg; die Daten von **TEST-Standard** sind gelöscht,
   die von **TEST-Admin** (`C:\Users\TEST-Admin\AppData\Local\Isolarium`) sind noch da.
4. Ereignisanzeige › Windows-Protokolle › Anwendung: keine Fehler von `Isolarium.Setup.exe`.

## 6. Stille Installation (Eingabeaufforderung als Administrator)

```powershell
Start-Process .\Isolarium-Setup.exe -ArgumentList '--silent','--all-users','--log','C:\Users\Public\isolarium.log' -Wait -PassThru | Select-Object ExitCode
```

- Erwartet `0`, Protokollzeile mit Code 0. Dasselbe in einer **nicht** erhöhten PowerShell als TEST-Standard →
  `740`, nichts installiert.
- Entfernen: `"C:\Program Files\Isolarium\Isolarium.Setup.exe" --uninstall --silent --all-users` (erhöht) → `0`.

Zum Schluss: VM auf den Checkpoint zurücksetzen oder die TEST-Konten löschen.
