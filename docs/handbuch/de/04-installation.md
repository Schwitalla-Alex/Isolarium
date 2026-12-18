# Installation

Isolarium gibt es in zwei Formen. Beide finden Sie auf der Release-Seite des Projekts:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Datei | Wofür |
|---|---|
| `Isolarium-<Version>-Setup.exe` (auch als `Isolarium-Setup.exe`) | **Installationsprogramm (empfohlen).** Eine Datei, installiert Isolarium für Ihr Benutzerkonto. |
| `Isolarium-<Version>-win-x64.zip` | **Ohne Installation (portabel).** Entpacken und starten. |

Statt `<Version>` steht im Dateinamen die Versionsnummer, zum Beispiel `0.2.5`.

## Download prüfen (empfohlen)

Neben jeder Datei liegt auf der Release-Seite eine *Prüfsumme* (SHA-256). Damit stellen Sie fest, dass die Datei vollständig und unverändert bei Ihnen angekommen ist:

1. Öffnen Sie den Ordner mit der heruntergeladenen Datei im Explorer.
2. Klicken Sie mit der rechten Maustaste auf eine freie Stelle im Ordner und wählen Sie **Im Terminal öffnen**.
3. Tippen Sie folgenden Befehl ein (mit dem Namen Ihrer Datei) und drücken Sie die Eingabetaste:

   ```
   Get-FileHash .\Isolarium-0.2.5-Setup.exe -Algorithm SHA256
   ```

4. Vergleichen Sie die angezeigte lange Zeichenfolge (*Hash*) mit dem Wert auf der Release-Seite oder in der Datei `….sha256`. Stimmen beide überein, ist alles in Ordnung.

## Installationsprogramm (Setup)

Das Setup braucht **keine Administratorrechte**: Isolarium wird nur für Ihr Benutzerkonto installiert. Es ändert keine virtuellen Maschinen, Festplatten, Checkpoints oder Switches.

![Das Setup beginnt mit der Begrüßung und der Wahl der Sprache.](../images/de/15-setup-willkommen.png){width=13cm}

1. **Willkommen:** Starten Sie `Isolarium-<Version>-Setup.exe`. Das Setup spricht die Sprache Ihres Windows. Unter **Sprache** können Sie eine andere wählen; sie gilt bei einer Neuinstallation auch für Isolarium. Klicken Sie auf **Weiter**.
2. **Systemprüfung:** Das Setup zeigt, was auf Ihrem Rechner bereitsteht: Windows-Edition, Hyper-V, Windows Sandbox und die Mitgliedschaft in der Gruppe „Hyper-V-Administratoren“. Die Prüfung ändert nichts, und die Installation ist in jedem Fall möglich.

   ![Die Systemprüfung zeigt, ob Hyper-V und die Windows Sandbox bereitstehen.](../images/de/16-setup-systempruefung.png){width=13cm}

   Ist Ihr Konto noch nicht Mitglied der Gruppe, bietet das Setup das Häkchen **Mein Konto in die Gruppe „Hyper-V-Administratoren“ aufnehmen** an. Setzen Sie es, fragt die Benutzerkontensteuerung nach der Installation einmal nach. Die Mitgliedschaft wirkt erst, wenn Sie sich bei Windows ab- und wieder angemeldet haben.
3. **Installationsordner:** Vorgegeben ist `%LOCALAPPDATA%\Programs\Isolarium` (ein Ordner in Ihrem Benutzerprofil). Übernehmen Sie ihn am besten.
4. **Optionen:** Wählen Sie, ob Verknüpfungen im Startmenü und auf dem Desktop angelegt werden. Die Zusammenfassung zeigt noch einmal alles. Klicken Sie auf **Installieren**.
5. **Fertig:** Nach wenigen Sekunden ist Isolarium installiert und erscheint unter **Einstellungen** › **Apps** › **Installierte Apps**. Mit **Fertig stellen** schließen Sie das Setup.

## Update auf eine neue Version

Laden Sie das Setup der neuen Version herunter und starten Sie es. Es erkennt die vorhandene Installation und ersetzt die Programmdateien. **Ihre Einstellungen und Sandbox-Profile bleiben erhalten.** Schließen Sie Isolarium vorher – das Setup weist Sie darauf hin, falls es noch läuft.

## Portable Fassung (ZIP)

1. Laden Sie `Isolarium-<Version>-win-x64.zip` herunter und prüfen Sie die Prüfsumme wie oben.
2. Klicken Sie mit der rechten Maustaste auf die ZIP-Datei und wählen Sie **Alle extrahieren …**. Wählen Sie einen Ordner, zum Beispiel `C:\Tools\Isolarium`.
3. Starten Sie im entpackten Ordner `Isolarium.exe`. Starten Sie das Programm nicht direkt aus der ZIP-Datei heraus.

Setup und ZIP nutzen denselben Datenordner. Sie können also jederzeit von der einen zur anderen Fassung wechseln, ohne Einstellungen zu verlieren.

## Warnung „Der Computer wurde durch Windows geschützt“

Isolarium und das Setup sind nicht digital signiert. Beim ersten Start zeigt Windows deshalb unter Umständen die blaue Meldung **Der Computer wurde durch Windows geschützt** (SmartScreen). Klicken Sie dann auf **Weitere Informationen** und anschließend auf **Trotzdem ausführen** – aber nur, wenn die Prüfsumme der Datei mit der auf der Release-Seite übereinstimmt.
