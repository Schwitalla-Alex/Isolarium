# Virtuelle Maschinen

Eine virtuelle Maschine (VM) ist ein vollständiger Computer, der als Programm auf Ihrem Rechner läuft. Sie hat eigenen Arbeitsspeicher, eigene Prozessoren und eine eigene Festplatte – eine *VHDX-Datei* auf Ihrer echten Festplatte. Was in der VM passiert, bleibt in der VM.

## Neue VM anlegen

Wählen Sie **Neu** › **Virtuelle Maschine** › **Neu erstellen …**. Es öffnet sich der Dialog **Neue virtuelle Maschine**.

![Der Dialog „Neue virtuelle Maschine“ nach Klick auf „Vorgaben für Windows 11“.](../images/de/04-neue-vm.png){width=13cm}

1. **Name** – ein Name für die VM, zum Beispiel „Windows 11 Test“. Er erscheint in der Übersicht und im Hyper-V-Manager.
2. **Vorgaben für Windows 11** – setzt mit einem Klick alle Werte, die Windows 11 als Gast braucht: Generation 2, 4 GB Arbeitsspeicher, 2 Prozessoren, 64 GB Festplatte, Secure Boot und virtuelles TPM. Das Netzwerk bleibt bewusst aus, damit die VM nicht unbeabsichtigt ins Netzwerk gelangt.
3. **VM erstellen** – legt die VM an. Der Knopf ist erst aktiv, wenn alle Angaben stimmen.

Die weiteren Abschnitte des Dialogs:

| Abschnitt | Bedeutung |
|---|---|
| **Speicherort** | Wo Hyper-V die Dateien der VM ablegt. **Standard** übernimmt den Ordner aus den Hyper-V-Einstellungen. Isolarium prüft sofort, ob Ihr Konto dort schreiben darf. |
| **Generation** | **Generation 2 (UEFI, empfohlen)** für alle aktuellen Systeme; **Generation 1** nur für sehr alte Betriebssysteme. Die Generation lässt sich später nicht mehr ändern. |
| **Arbeitsspeicher und Prozessor** | Arbeitsspeicher beim Start in MB und Anzahl der Prozessoren. Mit **Dynamischen Arbeitsspeicher verwenden** gibt die VM ungenutzten Speicher an den Rechner zurück. |
| **Festplatte** | eine neue VHDX anlegen (sie wächst erst mit dem Inhalt), eine vorhandene verwenden oder vorerst keine |
| **Checkpoints** | **Automatische Checkpoints** legt bei jedem Start einen Sicherungspunkt an (Vorgabe: aus). |
| **Netzwerk und Installation** | den virtuellen *Switch* für das Netzwerk und das **Installationsmedium**, meist eine ISO-Datei von Windows oder Linux |
| **Sicherheit** | **Sicherer Start (Secure Boot)** mit der Vorlage „Microsoft Windows“ oder – für viele Linux-Systeme – „Microsoft UEFI-Zertifizierungsstelle“, dazu das **Virtuelle TPM** (für Windows 11 erforderlich) |

Fehlerhafte Eingaben markiert Isolarium sofort und erklärt, was zu ändern ist.

> **Tipp:** Für Netzwerk in der VM wählen Sie unter **Netzwerk** den „Default Switch“. Damit kommt die VM über Ihren Rechner ins Internet, ohne im Firmennetz sichtbar zu sein.

## VM starten, verbinden und beenden

Wählen Sie die VM in der Liste aus. Die Aktionsleiste bietet dann:

| Knopf | Wirkung |
|---|---|
| **Starten** | schaltet die VM ein |
| **Herunterfahren** | fährt das Betriebssystem in der VM ordnungsgemäß herunter (wie „Start“ › „Herunterfahren“) |
| **Ausschalten** | schaltet die VM sofort aus – wie Stecker ziehen. Nicht gespeicherte Daten in der VM gehen verloren; Isolarium fragt deshalb nach. |
| **Anhalten** / **Fortsetzen** | friert die VM ein bzw. lässt sie weiterlaufen |
| **Verbinden** | öffnet das Fenster der VM (Bildschirm, Tastatur, Maus) |
| **Löschen** | entfernt die VM (siehe unten) |

Ein Doppelklick auf eine VM öffnet ebenfalls ihr Fenster.

## Checkpoints

Ein *Checkpoint* hält den Zustand einer VM fest – wie ein Sicherungspunkt. Vor einem Update oder einem Experiment legen Sie einen an; geht etwas schief, kehren Sie zu ihm zurück.

Die Checkpoints der ausgewählten VM erscheinen rechts unter **Checkpoints** als Baum (siehe Bild der Übersicht). Der Hinweis „Aktueller Stand der VM basiert hierauf“ zeigt, von welchem Checkpoint aus die VM gerade weiterläuft.

- **Erstellen** – legt einen neuen Checkpoint an; Isolarium fragt nach einem Namen.
- **Anwenden** – setzt die VM auf den ausgewählten Checkpoint zurück. Alle Änderungen seit dem letzten Checkpoint gehen dabei verloren. Legen Sie vorher einen neuen Checkpoint an, wenn Sie den aktuellen Stand behalten möchten.
- **Löschen** – entfernt den ausgewählten Checkpoint. Der aktuelle Zustand der VM bleibt erhalten, Sie können aber nicht mehr zu diesem Checkpoint zurückkehren.

> **Hinweis:** Checkpoints ersetzen keine Datensicherung. Sie liegen neben der Festplatte der VM und gehen mit ihr verloren.

## VM löschen

Wählen Sie die VM aus und klicken Sie in der Aktionsleiste auf **Löschen**.

![Vor dem Löschen fragt Isolarium nach; die Festplatten bleiben ohne Häkchen erhalten.](../images/de/05-vm-loeschen.png){width=11cm}

Isolarium entfernt die VM und ihre Checkpoints aus Hyper-V. Die **virtuellen Festplatten bleiben erhalten**, es sei denn, Sie setzen ausdrücklich das Häkchen **Virtuelle Festplatten ebenfalls endgültig löschen**. Der Dialog zeigt dann genau, welche Dateien gelöscht werden – endgültig, nicht in den Papierkorb. Läuft die VM noch, wird sie vor dem Löschen ausgeschaltet.

## Hyper-V-Export importieren

Eine VM, die mit **Exportieren** im Hyper-V-Manager gesichert wurde (zum Beispiel auf einem anderen Rechner), holen Sie mit **Neu** › **Virtuelle Maschine** › **Hyper-V-Export importieren …** zurück. Wählen Sie zuerst den Ordner des Exports.

![Import eines Hyper-V-Exports mit Kopie, neuem Namen und Netzwerkwahl.](../images/de/11-hyperv-import.png){width=13cm}

- **Kopieren mit neuer ID (empfohlen)** – die Dateien werden in die Standardordner von Hyper-V kopiert. Der Export bleibt unverändert und lässt sich noch einmal importieren.
- **An Ort und Stelle registrieren** – nichts wird kopiert; die VM läuft direkt aus dem Exportordner. Das geht schnell und spart Platz, aber der Ordner darf danach nicht verschoben oder gelöscht werden.

Gibt es den Namen schon, schlägt Isolarium einen freien vor. Fehlt ein Switch, mit dem die VM im Export verbunden war, wählen Sie unter **Netzwerkkarte** einen vorhandenen oder „Kein Netzwerk“. Hyper-V prüft vor dem Import, ob die VM auf diesem Rechner laufen kann (**Prüfung (Compare-VM)**). Mit **Importieren** geht es los; je nach Größe dauert das einige Minuten.
