# Deinstallation und Datenordner

## Isolarium deinstallieren

Haben Sie Isolarium mit dem Setup installiert, entfernen Sie es wie jedes andere Programm:

1. Öffnen Sie **Einstellungen** › **Apps** › **Installierte Apps**.
2. Klicken Sie bei **Isolarium** auf die drei Punkte und wählen Sie **Deinstallieren**.

![Die Deinstallation fragt, ob auch die Daten von Isolarium gelöscht werden sollen.](../images/de/18-deinstallation.png){width=13cm}

Ihre Daten im Datenordner bleiben erhalten, es sei denn, Sie setzen das Häkchen **Auch die Daten von Isolarium löschen** und bestätigen ein zweites Mal.

Ist Isolarium **für alle Benutzer** installiert, fragt Windows bei der Deinstallation nach Administratorrechten. Isolarium verschwindet dann für alle Benutzerkonten. Mit dem Häkchen werden nur Ihre eigenen Daten gelöscht; die Daten anderer Benutzer bleiben erhalten. Läuft Isolarium noch – auch in einem anderen angemeldeten Benutzerkonto –, ändert die Deinstallation nichts und sagt, woran es liegt.

> **Hinweis:** Auch dann löscht die Deinstallation **niemals** virtuelle Festplatten und VM-Dateien (`.vhdx`, `.vhd`, `.avhdx`, `.vmcx` …) und ändert nichts an Hyper-V. Ihre VMs, Checkpoints, Switches und Systemabbilder bleiben, wie sie sind. Auch die Mitgliedschaft in der Gruppe „Hyper-V-Administratoren“ bleibt bestehen.

Die portable Fassung (ZIP) entfernen Sie, indem Sie ihren Ordner löschen – und, falls gewünscht, den Datenordner.

## Der Datenordner

Isolarium speichert alles, was Sie einstellen, im Ordner

`%LOCALAPPDATA%\Isolarium`

Sie öffnen ihn, indem Sie diese Zeile in die Adressleiste des Explorers eingeben. Darin liegen:

| Datei oder Ordner | Inhalt |
|---|---|
| `Sandbox\Profile` | Ihre Sandbox-Profile als `.wsb`-Dateien |
| `einstellungen.json` | die gewählte Sprache |
| `systemabbilder.json` | die Liste der Systemabbilder in der Übersicht (die Abbilder selbst liegen dort, wo Sie sie erstellt haben) |
| `systemabbild.json`, `uebernahme.json` | zuletzt verwendete Einstellungen der Dialoge |
| `Logs` | Protokolle für die Fehlersuche |

Temporäre Dateien liegen unter `%TEMP%\Isolarium`. Die Programmdateien der Installation liegen getrennt davon unter `%LOCALAPPDATA%\Programs\Isolarium` (nur für mich) bzw. `C:\Program Files\Isolarium` (für alle Benutzer). Jedes Benutzerkonto hat seinen eigenen Datenordner.

> **Tipp:** Löschen Sie den Datenordner, wenn Sie Isolarium auf den Anfangszustand zurücksetzen möchten. Sichern Sie vorher den Ordner `Sandbox\Profile`, wenn Sie Ihre Profile behalten möchten.
