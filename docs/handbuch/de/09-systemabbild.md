# Systemabbild

Ein Systemabbild ist eine Kopie Ihres laufenden Windows als virtuelle Festplatte (VHDX). Daraus können Sie später eine VM anlegen – zum Beispiel, um einen alten Rechner mit all seinen Programmen weiter benutzen zu können, nachdem er ausgemustert wurde.

Isolarium nutzt dafür das kostenlose Programm **Disk2vhd** von Microsoft (Sysinternals). Es gehört nicht zu Isolarium; fehlt es, bietet Isolarium die Installation an.

> **Wichtig – bitte vor dem ersten Abbild lesen:**
>
> - Das Abbild enthält **alle Daten** dieses Rechners – Dokumente, gespeicherte Kennwörter, Zertifikate – und zwar **unverschlüsselt**. Schützen Sie die VHDX-Datei entsprechend und geben Sie sie nicht weiter.
> - Auf einem Arbeitsrechner ist eine solche Kopie gegebenenfalls im Unternehmen abzustimmen (zum Beispiel mit der IT-Abteilung).
> - Eine VM aus dem Abbild hat denselben Computernamen und dieselbe Domänenmitgliedschaft wie Ihr Rechner. Sie darf deshalb **nicht ins selbe Netzwerk** – Isolarium legt sie ohne Netzwerk an.
> - Öffnen Sie die VHDX vor dem ersten Start der VM nicht per Doppelklick auf Ihrem Rechner. Das bindet sie als Laufwerk ein und kann die Startkonfiguration verändern.

## Abbild erstellen

Wählen Sie **Neu** › **Systemabbild** › **Neu erstellen …**.

![Der Dialog „Systemabbild erstellen“ mit den Prüfungen vor dem Start.](../images/de/10-systemabbild.png){width=13cm}

1. **Zielordner** – wählen Sie mit **Durchsuchen …** einen Ordner mit genügend freiem Platz, am besten auf einem anderen Laufwerk oder einer externen Festplatte. **Dateiname** ist mit Rechnername und Datum vorbelegt.
2. **Prüfungen vor dem Start** – Isolarium prüft, ob Disk2vhd vorhanden und echt signiert ist, welche Volumes ins Abbild gehören, ob BitLocker aktiv ist, ob der Zielordner taugt (Dateisystem, freier Platz) und welche Rechte nötig sind. Mit **Erneut prüfen** wiederholen Sie die Prüfung, zum Beispiel nachdem Sie Disk2vhd installiert haben.

Fehlt Disk2vhd, haben Sie drei Wege: **Disk2vhd installieren (winget)** installiert die „Sysinternals Suite“ von Microsoft; **Download-Seite öffnen** führt zur Seite von Microsoft; mit **Disk2vhd-Pfad wählen …** geben Sie eine schon vorhandene Datei an.

Unter **In Disk2vhd auswählen** zeigt Isolarium, welche Volumes Sie in Disk2vhd anhaken sollen und welche nicht. Klicken Sie anschließend auf **Starten** und bestätigen Sie den Sicherheitshinweis. Nach der Abfrage der Benutzerkontensteuerung öffnet sich Disk2vhd:

1. Haken Sie **Use Vhdx** und **Use Volume Shadow Copy** an.
2. Tragen Sie als **VHD File name** den Pfad ein, den Isolarium anzeigt (Knopf **Pfad kopieren**).
3. Haken Sie nur die Volumes an, die Isolarium nennt, und klicken Sie auf **Create**.

Isolarium zeigt währenddessen einen geschätzten Fortschritt; den genauen Stand zeigt Disk2vhd in seinem eigenen Fenster. Je nach Datenmenge dauert das von einigen Minuten bis zu Stunden. Das Abbild ist vollständig, wenn Disk2vhd zuletzt „Completed“ meldet.

## VM aus dem Abbild anlegen

Fertige Abbilder erscheinen in der Übersicht mit dem Typ **Abbild**. Wählen Sie eines aus und klicken Sie auf **VM daraus erstellen** (oder im Dialog auf **VM aus diesem Abbild anlegen**). Es öffnet sich der Dialog „Neue virtuelle Maschine“ mit passenden Vorgaben: Generation 2, die VHDX als Festplatte, Secure Boot, TPM und **kein Netzwerk**.

Ein Abbild, das Sie an anderer Stelle erstellt haben, nehmen Sie mit **Neu** › **Systemabbild** › **Vorhandenes Abbild hinzufügen …** in die Liste auf.

> **Hinweis:** Startet die VM aus einem Abbild nicht, ist Ihr Rechner womöglich noch im alten BIOS-Modus installiert. Legen Sie die VM dann mit **Generation 1** an.
