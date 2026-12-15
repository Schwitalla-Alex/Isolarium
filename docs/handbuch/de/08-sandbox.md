# Windows Sandbox

Die Windows Sandbox ist ein frisches, leeres Windows in einem Fenster. Alles, was Sie darin tun, verschwindet beim Beenden – Programme, Dateien, Einstellungen. Damit eignet sie sich, um eine Datei aus einer unbekannten Quelle zu öffnen oder ein Programm auszuprobieren, ohne Ihr eigenes Windows zu verändern.

In Isolarium legen Sie dafür **Sandbox-Profile** an. Ein Profil legt fest, welche Ordner Ihres Rechners die Sandbox sehen darf, ob sie ins Internet darf und wie viel Arbeitsspeicher sie bekommt. Profile werden als `.wsb`-Datei gespeichert und lassen sich auch per Doppelklick im Explorer starten.

![Ein ausgewähltes Sandbox-Profil in der Übersicht mit seinen Details.](../images/de/06-sandbox-details.png)

1. **Starten** – prüft das Profil und startet die Sandbox.
2. **Bearbeiten** – öffnet das Profil zum Ändern (ebenso ein Doppelklick auf das Profil).

Die Details rechts zeigen die Freigaben, den Internetzugang, den Arbeitsspeicher, die eingeschalteten Geräte, einen eventuellen Startbefehl und den Speicherort der Profildatei.

## Neues Profil anlegen und bearbeiten

Wählen Sie **Neu** › **Sandbox** › **Neues Profil …** oder wählen Sie ein vorhandenes Profil und klicken Sie auf **Bearbeiten**.

![Ein Sandbox-Profil mit zwei freigegebenen Ordnern.](../images/de/07-sandbox-profil.png){width=13cm}

**Profilname** – unter diesem Namen erscheint das Profil in der Übersicht.

**Freigaben** – Ordner Ihres Rechners, die in der Sandbox auf dem Desktop erscheinen:

1. **Ordner hinzufügen …** gibt einen Ordner frei.
2. **Laufwerk hinzufügen …** gibt ein ganzes Laufwerk frei, auch ein USB-Laufwerk oder ein Netzlaufwerk. Netzlaufwerke werden über ihren Serverpfad eingebunden.
3. **Schreibzugriff** – neue Freigaben sind immer **nur lesbar**: Programme in der Sandbox können die Dateien öffnen, aber nicht ändern oder löschen. Setzen Sie das Häkchen nur dort, wo die Sandbox wirklich schreiben muss, zum Beispiel für einen Ablageordner. Isolarium weist auf jede Freigabe mit Schreibzugriff hin.

Mit dem Papierkorb-Symbol entfernen Sie eine Freigabe. Die Dateien auf Ihrem Rechner bleiben dabei unverändert.

**Einstellungen** – **Internetzugang** (die Sandbox darf ins Internet und ins Netzwerk; für Freigaben ist das nicht nötig) und **Arbeitsspeicher (MB)**.

**Erweitert** – klappt weitere Einstellungen auf:

![Die erweiterten Einstellungen eines Sandbox-Profils.](../images/de/08-sandbox-erweitert.png){width=13cm}

| Einstellung | Bedeutung | Vorgabe |
|---|---|---|
| **Zwischenablage** | Kopieren und Einfügen zwischen Ihrem Rechner und der Sandbox | an |
| **Drucker** | die Drucker Ihres Rechners in der Sandbox | aus |
| **Mikrofon**, **Kamera** | Programme in der Sandbox dürfen sie benutzen | aus |
| **Grafikkarte (vGPU)** | schneller, aber weniger abgeschottet | aus |
| **Startbefehl nach der Anmeldung** | ein Programm, das nach dem Start automatisch läuft. Die Datei muss in einer Freigabe liegen und mit ihrem Pfad *in der Sandbox* angegeben werden. Leer gelassen öffnet sich die erste Freigabe im Explorer. | leer |

Unten im Dialog steht das **Prüfergebnis** (Nummer 2 im Bild: **Erneut prüfen**). Mit **Speichern** sichern Sie das Profil, mit **Speichern und starten** starten Sie die Sandbox gleich.

## Die Prüfung vor dem Start

Isolarium prüft ein Profil bei jeder Änderung, beim Anschließen oder Entfernen eines Laufwerks und alle zehn Sekunden – ohne dass das Fenster dabei hängt.

- **Fehler** sperren den Start, zum Beispiel ein freigegebener Ordner, den es nicht mehr gibt, ein getrenntes Netzlaufwerk, ein nicht erreichbarer Server, mehr Arbeitsspeicher als eingebaut oder eine Einstellung, die eine Gruppenrichtlinie sperrt. Jede Meldung sagt, wie Sie den Fehler beheben.
- **Warnungen** erlauben den Start nach einer Rückfrage, zum Beispiel bei Schreibzugriff auf eine Freigabe, auf ein Netzlaufwerk oder auf ein USB-Laufwerk.

## Während die Sandbox läuft

Es kann immer nur **eine** Sandbox gleichzeitig laufen. Die Statusleiste von Isolarium zeigt die laufende Sandbox an und bietet **Beenden** und **Fenster öffnen**.

> **Hinweis:** Das Schließen des Sandbox-Fensters beendet die Sandbox nicht – sie läuft im Hintergrund weiter und belegt Arbeitsspeicher. Zum Beenden wählen Sie **Beenden** in der Statusleiste oder **Ausschalten** in der Aktionsleiste. Alle Programme und Änderungen in der Sandbox gehen dabei verloren; die freigegebenen Ordner auf Ihrem Rechner bleiben erhalten.

## Vorhandenes Profil hinzufügen

Haben Sie schon eine `.wsb`-Datei (zum Beispiel von einem Kollegen), übernehmen Sie sie mit **Neu** › **Sandbox** › **Vorhandenes Profil hinzufügen (.wsb) …**.

![Eine vorhandene .wsb-Datei wird vor der Übernahme geprüft.](../images/de/09-sandbox-hinzufuegen.png){width=12cm}

Isolarium prüft die Datei vorher: Format, unbekannte Einträge, Freigaben und Startbefehl. Achten Sie besonders auf Freigaben mit Schreibzugriff und auf einen Startbefehl – beides sollte aus einer vertrauenswürdigen Quelle stammen. Mit **Hinzufügen** wird die Datei unverändert in den Profilordner von Isolarium kopiert; das Original bleibt, wie es ist.

> **Tipp:** Ohne die neue Fassung der Windows Sandbox (Befehl `wsb.exe`) startet Isolarium Profile über eine `.wsb`-Datei. Die Sandbox lässt sich dann nur über ihr eigenes Fenster beenden. Ein aktuelles Windows 11 bringt die neue Fassung mit.
