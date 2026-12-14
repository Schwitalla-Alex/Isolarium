# Systemvoraussetzungen

| Voraussetzung | Erläuterung |
|---|---|
| Windows 11 **Pro**, **Enterprise** oder **Education**, 64 Bit | Windows 11 **Home** enthält weder Hyper-V noch die Windows Sandbox. Isolarium lässt sich dort zwar installieren, nützt aber erst nach einem Upgrade. |
| **Hyper-V** aktiviert | für virtuelle Maschinen, Checkpoints, Übernahme und Import |
| **Windows Sandbox** aktiviert | für Sandbox-Profile; am besten die neue Fassung mit dem Befehl `wsb.exe`, die ein aktuelles Windows 11 mitbringt |
| Administratorrechte **oder** Mitgliedschaft in der Gruppe **„Hyper-V-Administratoren“** | Die Gruppe wird empfohlen: Dann startet Isolarium ohne Rückfrage der Benutzerkontensteuerung (siehe Kapitel [Erster Start und Rechte](#erster-start-und-rechte)). |
| Arbeitsspeicher und Festplattenplatz | Jede VM und jede Sandbox braucht eigenen Arbeitsspeicher (für Windows 11 als Gast mindestens 4 GB) und Platz für ihre virtuellen Festplatten. |

Eine Installation von .NET ist **nicht** nötig – alles, was Isolarium braucht, ist im Download enthalten.

## Hyper-V und Windows Sandbox einschalten

Ob Hyper-V und die Windows Sandbox schon aktiviert sind, zeigt Ihnen das Setup von Isolarium in der Systemprüfung (siehe Kapitel [Installation](#installation)). Fehlt etwas, schalten Sie es so ein:

1. Öffnen Sie das Startmenü und tippen Sie **Windows-Features aktivieren oder deaktivieren**.
2. Setzen Sie ein Häkchen bei **Hyper-V** (mit allen Unterpunkten) und/oder bei **Windows-Sandbox**.
3. Klicken Sie auf **OK** und starten Sie den Rechner neu, wenn Windows Sie dazu auffordert.

> **Hinweis:** Hyper-V braucht eine Virtualisierungsfunktion des Prozessors, die im BIOS bzw. UEFI des Rechners eingeschaltet sein muss (bei Intel „VT-x“, bei AMD „SVM“ oder „AMD-V“). Bei den meisten neueren Rechnern ist sie schon aktiv. Falls Windows Hyper-V nicht anbietet, hilft das Handbuch Ihres Rechners oder Ihre IT-Abteilung weiter.

Auf Firmenrechnern können Gruppenrichtlinien Hyper-V oder die Sandbox sperren. Isolarium zeigt dann einen Hinweis; ändern lässt sich das nur von Ihrer IT-Abteilung.
