# Installation

Isolarium gibt es in zwei Formen. Beide finden Sie auf der Release-Seite des Projekts:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Datei | Wofür |
|---|---|
| `Isolarium-<Version>-Setup.exe` (auch als `Isolarium-Setup.exe`) | **Installationsprogramm (empfohlen).** Eine Datei, installiert Isolarium nur für Ihr Benutzerkonto oder für alle Benutzer des Computers. |
| `Isolarium-<Version>-win-x64.zip` | **Ohne Installation (portabel).** Entpacken und starten. |

Statt `<Version>` steht im Dateinamen die Versionsnummer, zum Beispiel `0.3.0`.

## Download prüfen (empfohlen)

Neben jeder Datei liegt auf der Release-Seite eine *Prüfsumme* (SHA-256). Damit stellen Sie fest, dass die Datei vollständig und unverändert bei Ihnen angekommen ist:

1. Öffnen Sie den Ordner mit der heruntergeladenen Datei im Explorer.
2. Klicken Sie mit der rechten Maustaste auf eine freie Stelle im Ordner und wählen Sie **Im Terminal öffnen**.
3. Tippen Sie folgenden Befehl ein (mit dem Namen Ihrer Datei) und drücken Sie die Eingabetaste:

   ```
   Get-FileHash .\Isolarium-0.3.0-Setup.exe -Algorithm SHA256
   ```

4. Vergleichen Sie die angezeigte lange Zeichenfolge (*Hash*) mit dem Wert auf der Release-Seite oder in der Datei `….sha256`. Stimmen beide überein, ist alles in Ordnung.

## Installationsprogramm (Setup)

Das Setup selbst läuft ohne Administratorrechte. Es ändert keine virtuellen Maschinen, Festplatten, Checkpoints oder Switches.

![Das Setup beginnt mit der Begrüßung und der Wahl der Sprache.](../images/de/15-setup-willkommen.png){width=13cm}

1. **Willkommen:** Starten Sie `Isolarium-<Version>-Setup.exe`. Das Setup spricht die Sprache Ihres Windows. Unter **Sprache** können Sie eine andere wählen; sie gilt bei einer Neuinstallation auch für Isolarium. Klicken Sie auf **Weiter**.
2. **Systemprüfung:** Das Setup zeigt, was auf Ihrem Rechner bereitsteht: Windows-Edition, Hyper-V, Windows Sandbox und die Mitgliedschaft in der Gruppe „Hyper-V-Administratoren“. Die Prüfung ändert nichts, und die Installation ist in jedem Fall möglich.

   ![Die Systemprüfung zeigt, ob Hyper-V und die Windows Sandbox bereitstehen.](../images/de/16-setup-systempruefung.png){width=13cm}

   Ist Ihr Konto noch nicht Mitglied der Gruppe, bietet das Setup das Häkchen **Mein Konto in die Gruppe „Hyper-V-Administratoren“ aufnehmen** an. Setzen Sie es, fragt die Benutzerkontensteuerung nach der Installation einmal nach. Die Mitgliedschaft wirkt erst, wenn Sie sich bei Windows ab- und wieder angemeldet haben.
3. **Installationsart und Ordner:** Wählen Sie, für wen Isolarium installiert wird (siehe unten).

   ![Auf dieser Seite wählen Sie „Nur für mich“ oder „Für alle Benutzer“.](../images/de/20-setup-installationsart.png){width=13cm}

4. **Optionen:** Wählen Sie, ob Verknüpfungen im Startmenü und auf dem Desktop angelegt werden. Die Zusammenfassung zeigt noch einmal alles. Klicken Sie auf **Installieren**.
5. **Fertig:** Nach wenigen Sekunden ist Isolarium installiert und erscheint unter **Einstellungen** › **Apps** › **Installierte Apps**. Mit **Fertig stellen** schließen Sie das Setup.

### Nur für mich oder für alle Benutzer?

| Installationsart | Ordner | Was das bedeutet |
|-----|------------|--------|
| **Nur für mich** (vorgewählt) | `%LOCALAPPDATA%\Programs\Isolarium` (in Ihrem Benutzerprofil, änderbar) | Keine Administratorrechte nötig. Isolarium steht nur Ihrem Benutzerkonto zur Verfügung. |
| **Für alle Benutzer** | `C:\Program Files\Isolarium` (fest) | Isolarium steht allen Benutzerkonten des Computers zur Verfügung. Nur Administratoren können die Programmdateien ändern. Windows fragt beim Installieren einmal nach Administratorrechten. |

**Für alle Benutzer** ist die sicherere Wahl, wenn Isolarium gelegentlich mit Administratorrechten laufen soll: Einen Ordner in Ihrem Benutzerprofil könnten auch andere Programme ohne Administratorrechte verändern (siehe Kapitel [Erster Start und Rechte](#erster-start-und-rechte)).

Die Abfrage der Benutzerkontensteuerung nennt bei **Für alle Benutzer** (und bei der Aufnahme in die Gruppe) das Programm **Windows PowerShell** von Microsoft. Das ist Absicht: Windows PowerShell kopiert das Setup zuerst in einen Ordner, den nur Administratoren ändern können, und startet es erst dort mit Administratorrechten. So kann keine Datei aus Ihrem Download-Ordner mit Administratorrechten geladen werden. Vorher prüft es, dass die Kopie genau dem Setup entspricht, das Sie gestartet haben; wurde die Datei inzwischen verändert, bricht es ab, ohne etwas zu installieren. Die Zusammenfassung vor **Installieren** weist auf diese Abfrage hin.

Ist Isolarium bereits **nur für Sie** installiert und wählen Sie **Für alle Benutzer**, bietet das Setup an, die bisherige Installation zu entfernen. Ihre Einstellungen und Sandbox-Profile bleiben dabei erhalten. Behalten Sie beide, heißt die eigene Installation im Startmenü „Isolarium (nur für mich)“.

## Update auf eine neue Version

Laden Sie das Setup der neuen Version herunter und starten Sie es. Es erkennt die vorhandene Installation samt Installationsart und ersetzt die Programmdateien im selben Ordner. **Ihre Einstellungen und Sandbox-Profile bleiben erhalten.**

Das Setup entpackt die neue Version zuerst vollständig und tauscht erst dann die Dateien. Geht dabei etwas schief, ist die bisherige Version unverändert wieder da.

Schließen Sie Isolarium vorher. Läuft Isolarium noch – auch in einem anderen angemeldeten Benutzerkonto –, ändert das Setup nichts und sagt, woran es liegt.

## Portable Fassung (ZIP)

1. Laden Sie `Isolarium-<Version>-win-x64.zip` herunter und prüfen Sie die Prüfsumme wie oben.
2. Klicken Sie mit der rechten Maustaste auf die ZIP-Datei und wählen Sie **Alle extrahieren …**. Wählen Sie einen Ordner, zum Beispiel `C:\Tools\Isolarium`.
3. Starten Sie im entpackten Ordner `Isolarium.exe`. Starten Sie das Programm nicht direkt aus der ZIP-Datei heraus.

Setup und ZIP nutzen denselben Datenordner. Sie können also jederzeit von der einen zur anderen Fassung wechseln, ohne Einstellungen zu verlieren.

## Warnung „Der Computer wurde durch Windows geschützt“

Isolarium und das Setup sind nicht digital signiert. Beim ersten Start zeigt Windows deshalb unter Umständen die blaue Meldung **Der Computer wurde durch Windows geschützt** (SmartScreen). Klicken Sie dann auf **Weitere Informationen** und anschließend auf **Trotzdem ausführen** – aber nur, wenn die Prüfsumme der Datei mit der auf der Release-Seite übereinstimmt.

## Stille Installation (für Administratoren)

Für Softwareverteilung und Skripte installiert das Setup auch ohne Fenster. Das Ergebnis steht im Rückgabecode.

```
Isolarium-Setup.exe --silent [--all-users] [--no-start-menu-shortcut] [--no-desktop-shortcut] [--language de] [--log C:\Pfad\setup.log]
```

| Option | Wirkung |
|---|---|
| `--silent` | Ohne Fenster installieren oder aktualisieren. Ohne weitere Option: nur für das Konto, das den Befehl ausführt. |
| `--all-users` | Für alle Benutzer nach `C:\Program Files\Isolarium`. Der Befehl muss dafür schon mit Administratorrechten laufen (zum Beispiel als SYSTEM in der Softwareverteilung); ohne Fenster gibt es keine Abfrage der Benutzerkontensteuerung. |
| `--no-start-menu-shortcut` | Keine Verknüpfung im Startmenü. |
| `--no-desktop-shortcut` | Keine Verknüpfung auf dem Desktop. |
| `--language <Code>` | Sprache von Protokoll und Verknüpfungen, zum Beispiel `de` oder `en`. Hat das ausführende Konto noch keine Einstellungen, startet Isolarium dort auch in dieser Sprache. Ohne die Option gilt die Sprache von Windows. |
| `--log <Datei>` | Schreibt Ergebnis und Meldung in diese Datei. |

Deinstallieren lässt sich ebenso still, mit dem Deinstallationsprogramm im Programmordner:

```
"C:\Program Files\Isolarium\Isolarium.Setup.exe" --uninstall --silent --all-users [--log C:\Pfad\deinstallation.log]
```

Ohne `--all-users` entfernt der Befehl die Installation „nur für mich“ des ausführenden Kontos. Daten der Benutzer löscht die stille Deinstallation nie.

**Rückgabecodes:**

| Code | Bedeutung |
|---|---|
| `0` | Erfolgreich. |
| `10` | Isolarium läuft noch (im ausführenden Konto). Es wurde nichts verändert. |
| `11` | Isolarium läuft noch in einem anderen angemeldeten Benutzerkonto. Es wurde nichts verändert. |
| `12` | Keine Installation gefunden (Deinstallation). |
| `13` | Kein oder beschädigtes Installationspaket – zum Beispiel wurde das Deinstallationsprogramm statt des Setups gestartet. |
| `14` | Kein Schreibzugriff auf den Installationsordner. |
| `15` | Der Installationsordner ist nicht verwendbar (zum Beispiel ein fremder, nicht leerer Ordner). |
| `16` | Die Setup-Datei wurde während der Abfrage der Benutzerkontensteuerung verändert; aus Sicherheitsgründen wurde nichts installiert (nur mit Fenster). |
| `87` | Unbekannte oder unzulässige Optionen. |
| `740` | „Für alle Benutzer“ ohne Administratorrechte. |
| `1223` | Die Abfrage der Benutzerkontensteuerung wurde abgelehnt (nur mit Fenster). |
| `1603` | Sonstiger Fehler; Einzelheiten im Protokoll (`--log`). |
| `1618` | Ein anderes Setup von Isolarium läuft gerade. |

> **Sicherheit:** Starten Sie die stille Installation für alle Benutzer nur aus einem Ordner, den ausschließlich Administratoren ändern können – nicht aus dem Download-Ordner eines Benutzers. Sonst könnte eine dort abgelegte fremde DLL mit Administratorrechten geladen werden. Softwareverteilungen, die als SYSTEM laufen, erfüllen das in der Regel schon.
