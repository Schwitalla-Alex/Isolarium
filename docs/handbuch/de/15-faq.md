# Häufige Fragen

**Kostet Isolarium etwas?**
Nein. Isolarium ist freie Software unter der Apache-Lizenz 2.0 und bleibt kostenlos – ohne Werbung und ohne Abo.

**Funktioniert Isolarium unter Windows 11 Home?**
Nein. Windows 11 Home enthält weder Hyper-V noch die Windows Sandbox. Isolarium lässt sich zwar installieren, kann dort aber nichts verwalten.

**Brauche ich Administratorrechte?**
Für die Installation „Nur für mich“ nicht; die Installation „Für alle Benutzer“ fragt einmal danach. Für die Arbeit mit VMs brauchen Sie entweder Administratorrechte oder die Mitgliedschaft in der Gruppe „Hyper-V-Administratoren“ (empfohlen). Die Sandbox funktioniert ohne beides.

**Verändert Isolarium meine vorhandenen VMs?**
Nur, wenn Sie es ausdrücklich anweisen, zum Beispiel mit **Starten**, **Checkpoint anwenden** oder **Löschen**. Vor jedem Schritt, der etwas löscht oder überschreibt, fragt Isolarium nach.

**Kann ich weiterhin den Hyper-V-Manager benutzen?**
Ja. Isolarium arbeitet mit denselben VMs wie der Hyper-V-Manager. Änderungen in einem der beiden Programme sind im anderen nach dem nächsten Aktualisieren zu sehen.

**Was ist der Unterschied zwischen einer VM und der Sandbox?**
Eine VM ist ein dauerhafter Computer: Was Sie darin installieren, bleibt erhalten. Sie kann ein beliebiges Betriebssystem haben. Die Sandbox ist immer ein frisches Windows, das beim Beenden spurlos verschwindet – ideal für einmalige, riskante Dinge.

**Bleiben meine Dateien aus der Sandbox erhalten?**
Nur, wenn Sie sie in einem freigegebenen Ordner **mit Schreibzugriff** speichern. Alles andere verschwindet beim Beenden der Sandbox.

**Kann ich zwei Sandboxen gleichzeitig starten?**
Nein, Windows erlaubt nur eine Sandbox zur gleichen Zeit.

**Wo speichert Isolarium meine Einstellungen?**
Im Ordner `%LOCALAPPDATA%\Isolarium`. Siehe Kapitel [Deinstallation und Datenordner](#deinstallation-und-datenordner).

**Kann ich Isolarium auf einen USB-Stick mitnehmen?**
Die portable Fassung (ZIP) läuft ohne Installation. Die Einstellungen liegen aber immer im Benutzerprofil des jeweiligen Rechners.

**Sendet Isolarium Daten ins Internet?**
Nein. Isolarium enthält keine Telemetrie. Ins Internet geht es nur, wenn Sie selbst etwas anstoßen – zum Beispiel **Übersetzungsfehler melden** (öffnet den Browser) oder die Installation von Disk2vhd bzw. qemu-img mit winget.

**Gibt es Isolarium auch auf Englisch?**
Ja – Isolarium gibt es in 25 Sprachen, darunter Englisch (von Hand geprüft). Umschalten können Sie rechts unten in der Statusleiste (siehe Kapitel [Sprachen](#sprachen)).
