# Was ist Isolarium?

Isolarium ist ein kostenloses Programm für Windows 11, mit dem Sie zwei eingebaute Funktionen von Windows bequem bedienen können:

- **Hyper-V** – damit laufen vollständige *virtuelle Maschinen* (kurz VMs) auf Ihrem Rechner, also ein zweiter (dritter, vierter …) Computer in einem Fenster. Eine VM eignet sich zum Ausprobieren eines anderen Betriebssystems, zum Testen von Programmen oder für eine abgeschottete Arbeitsumgebung, die erhalten bleibt.
- **Windows Sandbox** – eine frische, leere Windows-Umgebung, die nach dem Schließen spurlos verschwindet. Ideal, um eine unbekannte Datei oder ein Programm gefahrlos zu öffnen.

Beide Funktionen gehören zu Windows, sind aber ohne Hilfsmittel nur über die etwas unübersichtliche Hyper-V-Verwaltung oder über Befehle in PowerShell zu bedienen. Isolarium fasst alles in **einem Fenster** zusammen und erklärt bei jedem Schritt, was passiert. Sie brauchen dafür **keine Kenntnisse in PowerShell**.

Was Isolarium kann:

- virtuelle Maschinen anlegen, starten, herunterfahren, verbinden und löschen,
- *Checkpoints* (Sicherungspunkte) einer VM anlegen, zurückspielen und löschen,
- Profile für die Windows Sandbox anlegen – mit freigegebenen Ordnern, Internetzugang und weiteren Einstellungen,
- VMs aus **VirtualBox** oder **VMware** übernehmen und vorhandene **Hyper-V-Exporte** importieren,
- ein **Systemabbild** des laufenden Windows erstellen, das später als VM weiterläuft.

> **Hinweis:** Isolarium ändert nichts an Ihren VMs, Festplatten oder Einstellungen, ohne dass Sie es ausdrücklich bestätigen. Vor jedem Schritt, der etwas löscht oder überschreibt, fragt das Programm nach.

## Über dieses Handbuch

Das Handbuch beschreibt Isolarium in der Version, die auf dem Titelblatt steht. Die Bilder zeigen die deutsche Oberfläche im hellen Design. Namen, die mit **TEST-** beginnen, sind Beispiele; Ihre eigenen Einträge heißen anders. Persönliche Angaben sind in den Bildern durch Platzhalter ersetzt: „Benutzer“ für den Benutzernamen und „PC01“ für den Rechnernamen.

Schreibweisen in diesem Handbuch:

- **Fett** gesetzt sind Knöpfe, Menüeinträge und Felder, wie sie in Isolarium heißen, zum Beispiel **Neu** › **Sandbox**.
- Das Zeichen › trennt die Schritte eines Menüs.
- `Schreibmaschinenschrift` kennzeichnet Datei- und Ordnernamen sowie Eingaben.
- Kästen mit **Hinweis** oder **Tipp** enthalten wichtige Ergänzungen.

Begriffe wie *VHDX*, *Checkpoint* oder *Switch* erklärt das [Glossar](#glossar) am Ende.
