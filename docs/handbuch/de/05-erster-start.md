# Erster Start und Rechte

Starten Sie Isolarium über das Startmenü oder die Verknüpfung auf dem Desktop.

Hyper-V lässt sich in Windows nur von zwei Gruppen von Benutzern steuern:

- von **Administratoren** – dann muss Isolarium „als Administrator“ laufen, und die Benutzerkontensteuerung fragt bei jedem Start nach, oder
- von Mitgliedern der Gruppe **„Hyper-V-Administratoren“** – dann startet Isolarium ganz normal, ohne Rückfrage.

Die Gruppe ist der empfohlene Weg. Am einfachsten nehmen Sie Ihr Konto im Setup auf (Häkchen in der Systemprüfung, siehe Kapitel [Installation](#installation)) und melden sich danach einmal bei Windows ab und wieder an.

## Hinweis „Keine Berechtigung für Hyper-V“

Fehlen beim Start die Rechte, zeigt Isolarium diesen Hinweis:

![Ohne Rechte für Hyper-V erklärt Isolarium beim Start, was zu tun ist.](../images/de/17-rechte-fenster.png){width=12cm}

Sie haben drei Möglichkeiten:

- **Als Administrator neu starten** – Isolarium startet erneut mit Administratorrechten; Windows fragt nach Ihrer Zustimmung.
- **Trotzdem fortfahren** – Isolarium öffnet sich ohne Zugriff auf Hyper-V. Sandbox-Profile und Systemabbilder können Sie trotzdem nutzen; VMs werden nicht angezeigt.
- **Beenden** – Isolarium wird geschlossen.

> **Empfehlung:** Ist Isolarium nur für Ihr Benutzerkonto installiert (Setup „Nur für mich“ oder ZIP in einem eigenen Ordner), empfiehlt der Hinweis die Gruppe statt Administratorrechten. Der Grund: Den Programmordner könnten auch andere Programme ohne Administratorrechte verändern – mit Administratorrechten gestartet, liefe eine solche Änderung mit vollen Rechten. Führen Sie in diesem Fall das Setup erneut aus und setzen Sie dort das Häkchen für die Gruppe. Oder installieren Sie Isolarium mit dem Setup **Für alle Benutzer**: Dann können nur Administratoren die Programmdateien ändern (siehe Kapitel [Installation](#installation)).

> **Tipp:** Sind Sie gerade erst in die Gruppe aufgenommen worden und erscheint der Hinweis trotzdem, melden Sie sich einmal bei Windows ab und wieder an. Erst dann gilt die Mitgliedschaft.

Auf Firmenrechnern entscheidet in der Regel die IT-Abteilung, wer Mitglied der Gruppe wird.
