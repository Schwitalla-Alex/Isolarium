# Änderungen

Hier steht, was sich in den einzelnen Versionen von Isolarium geändert hat. Fertige Versionen gibt es später unter [Releases](https://github.com/Schwitalla-Alex/Isolarium/releases).

<!-- Der Abschnitt einer Version beginnt mit „## [x.y.z] – JJJJ-MM-TT“ und reicht bis zum nächsten „## [“.
     Neue Änderungen sammeln sich unter „## [Unveröffentlicht]“; beim Release wird daraus der Abschnitt der Version.
     Gliederung: „### Neu“, „### Geändert“, „### Behoben“, darüber ein Satz und eine kurze englische Zusammenfassung. -->

## [Unveröffentlicht]

### Neu
- **Chinesisch (vereinfacht) und Japanisch:** maschinell übersetzt mit Glossar, mit den Windows-Schriften Microsoft YaHei UI bzw. Yu Gothic UI (auch in Menüs und Tooltips) und Tastenkürzeln hinter dem Text wie in Windows („新建(C)…“). Systeme mit traditionellem Chinesisch erhalten Englisch.
- **Sprache der Oberfläche:** Knopf in der Statusleiste mit „Wie System“, Deutsch und Englisch; der Wechsel wirkt sofort, die Einstellung steht in `einstellungen.json`. Alle Bereiche (Übersicht, neue VM, Checkpoints, Sandbox, Übernahme, Systemabbild, Fehlermeldungen) gibt es jetzt auch auf Englisch; Zahlen, Größen, Datum und Uhrzeit folgen der gewählten Sprache, ebenso die Vorschläge für Namen neuer VMs und Checkpoints sowie die Ordnernamen auf dem Desktop der Sandbox („Laufwerk D“ / „Drive D“).
- **Arabisch** mit Schreibrichtung von rechts nach links: Fenster, Menüs, Tabellen und Dialoge sind gespiegelt, Richtungssymbole zeigen in die passende Richtung. Pfade, Befehle, Dateinamen, Laufwerksbuchstaben, Größen und Zahlen behalten ihre Reihenfolge von links nach rechts und lateinische Ziffern. Ebenfalls maschinell übersetzt mit Glossar.
- **Vierzehn weitere Sprachen:** Schwedisch, Dänisch, Norwegisch (Bokmål), Finnisch, Tschechisch, Slowakisch, Ungarisch, Rumänisch, Griechisch, Bulgarisch, Kroatisch, Slowenisch, Ukrainisch und Russisch – ebenfalls maschinell übersetzt mit einem Glossar je Sprache.
- **Sechs weitere Sprachen:** Französisch, Spanisch, Italienisch, Portugiesisch (Portugal), Niederländisch und Polnisch – wählbar über den Sprachknopf in der Statusleiste. Sie sind maschinell (mit KI und einem verbindlichen Glossar je Sprache, `docs/i18n-glossar/`) übersetzt und noch nicht von Muttersprachlern durchgesehen; ein Hinweis unten im Sprachmenü öffnet „Übersetzungsfehler melden“. Deutsch und Englisch bleiben unverändert.
- **Menü „Hilfe“** in der Aktionsleiste: „Über Isolarium“ (Version mit Commit-Kennung, Lizenz, Quellcode, Kontakt), „Übersetzungsfehler melden“ (öffnet ein vorausgefülltes GitHub-Issue) und „Isolarium unterstützen ❤“ (PayPal, Ko-fi, Überweisung, Karte / Google Pay / Apple Pay).

### Geändert
- **Pfade von links nach rechts:** In der arabischen Oberfläche stehen Pfade (Vorschau der neuen Festplatte, Ziel beim Import, Freigaben der Sandbox) immer links nach rechts, auch mit arabischen Ordnernamen.
- **Übersicht ohne waagrechten Bildlauf:** Bei schmalem Fenster blendet die Liste weniger wichtige Zahlenspalten (Generation, CPU-Last, CPUs, Laufzeit, Arbeitsspeicher) nacheinander aus; die Werte stehen weiter in den Details. Name und Status kürzen mit „…“ und zeigen den vollen Text im Tooltip.
- **Aktionsleiste:** „Hilfe ▾“ steht als allgemeiner Knopf in Blau direkt neben „+ Neu ▾“; nach einem Trennstrich folgen die Aktionen für den ausgewählten Eintrag.
- Hinweise zu Snapshots bei der Übernahme nennen Einzahl und Mehrzahl richtig („eine Differenzplatte“ statt „1 Differenzplatte(n)“).
### Behoben
- **„Neue VM“ der Generation 1 mit ISO-Datei** brach mit einem Fehler ab, und die Einträge der Hyper-V-Ereignisprotokolle fehlten in den Fehlerdetails: Das eingebettete PowerShell fand seine eigenen Module (z. B. für `Select-Object` und `Get-WinEvent`) nicht. Sie liegen jetzt dort, wo PowerShell sie erwartet.
- **Arabisch:** Namen wie „TEST VM (2)“ stehen in Eingabefeldern richtig herum (die Schreibrichtung folgt dem Inhalt), und Namen wie „Compare‑VM“ brechen nicht mehr am Bindestrich um.
- **Screenshot-Modus (`--screenshot`):** Pfade im Benutzerprofil (z. B. „Speicherort“ in den Details) zeigen jetzt `C:\Users\Benutzer\…` statt des echten Profilordners; Benutzer-, Domänen-, Rechner- und Servernamen werden an jeder Stelle der Oberfläche ersetzt – auch in Tooltips, Dialogen, Fehlermeldungen, Fenstertiteln und Pfadfeldern.
- **Details einer VM:** Bei einer ausgeschalteten VM steht unter „Prozessoren“ nur noch die Anzahl („2“ statt „2 (Auslastung –)“), ohne bekannte Konfigurationsversion nur „–“ statt „Version –“.
- **Aktionsleiste:** bricht nicht mehr in zwei Zeilen um. Bei wenig Platz zeigen die hinteren Aktionen nur ihr Symbol (Name im Tooltip), reicht auch das nicht, stehen sie im Menü „…“; „+ Neu“ und „Hilfe“ bleiben immer voll sichtbar.
- Tritt ein Fehler auf, während eine Fehlermeldung angezeigt wird, stürzt die App nicht mehr mit einem Stapelüberlauf ab; der weitere Fehler steht nur im Protokoll.
- **Filter der Übersicht:** Die Auswahlknöpfe „Alle / VMs / Sandboxen / Abbilder“ richten sich nach ihrer Beschriftung und haben gleichmäßige Abstände; lange Übersetzungen berühren den nächsten Knopf nicht mehr.
- Nach einem Sprachwechsel blieb die Angabe „Aktualisiert um …“ der Übersicht (ebenso Meldungen der Sandbox-Anzeige und des Systemabbild-Fortschritts) nach wenigen Sekunden wieder in der vorherigen Sprache.
- Screenreader lesen in der Import-Vorschau die Netzwerkkarten und im Systemabbild-Dialog die Volumes mit ihrem Namen vor statt mit dem Klassennamen bzw. allen technischen Angaben.
- Fehler von Hyper-V werden auch auf einem englischen oder anderssprachigen Windows erkannt (über Fehlerkennungen und -codes statt über deutsche Meldungstexte), ebenso eine schon vorhandene VM-Kennung beim Import und der Ordnername „Neuer Ordner“ im Ordnerdialog.
- Eigene Meldungen der PowerShell-Skripte (VM nicht gefunden, Datei gibt es schon, Import nicht möglich …) erscheinen in der gewählten Sprache statt immer auf Deutsch.
- Nach einem Sprachwechsel steht „Aktualisiert um …“ sofort in der neuen Sprache; Bereich, Filter und Auswahl bleiben.
- Eine .wsb-Datei ohne Angaben der App, deren Startbefehl nur den ersten freigegebenen Ordner öffnet, wird nicht mehr als „eigener Befehl“ angezeigt – auch nicht bei USB- oder Netzlaufwerken mit Bezeichnung.
- Übersicht: Spalten wie „Gen.“, „CPUs“ und „Arbeitsspeicher“ werden bei schmalem Fenster nicht mehr bis zur Unkenntlichkeit zusammengedrückt (die Liste scrollt dann waagerecht), „Sandbox“ in der Spalte „Typ“ ist nicht mehr abgeschnitten, und die Zahlen stehen auf einer Höhe mit dem Namen.
- „Isolarium unterstützen“: Screenreader lesen die Namen der Zahlungswege statt eines internen Klassennamens vor.
- Systemabbild: Der Hinweis zu den Volumes sagt jetzt „3 Volumes anhaken, die 3 übrigen nicht“ (englisch „but not the other 3“) und lässt den Zusatz weg, wenn es keine übrigen gibt.
- Englische Oberfläche: durchgehend typografische Anführungszeichen (“…”).
## [0.1.0] – 2026-12-10

Erste öffentliche Fassung: Hyper-V-VMs, Windows Sandbox, Systemabbilder und die Übernahme aus VirtualBox/VMware in einer Oberfläche.

*English summary:* **First public version:** One overview list for Hyper-V VMs, Windows Sandbox profiles and system images; creating, controlling and deleting VMs; checkpoints; importing Hyper-V exports and VMs from VirtualBox/VMware; sandbox profiles as `.wsb` files with a pre-start check; VHDX system images of the running Windows with Disk2vhd; readable error messages and a privilege check at startup. The user interface is German.

### Neu
- **Übersicht:** eine Liste mit VMs, Sandbox-Profilen und Systemabbildern, Filter nach Typ, Details und Checkpoint-Baum des gewählten Eintrags, Aktualisierung alle 3 Sekunden (F5 von Hand).
- **Neue VM:** Name, Speicherort, Generation, Arbeitsspeicher, Prozessoren, Festplatte, Netzwerk, ISO, Secure Boot, TPM und automatische Checkpoints – mit sofortiger Prüfung aller Eingaben und Windows-11-Vorgaben auf Knopfdruck.
- **VM-Aktionen:** Starten, Herunterfahren, Ausschalten, Anhalten, Fortsetzen, Verbinden und Löschen (Festplatten nur nach ausdrücklichem Häkchen).
- **Checkpoints:** anzeigen, erstellen, anwenden und löschen.
- **Import:** Hyper-V-Exporte (Kopie mit neuer ID oder Registrieren an Ort und Stelle) sowie VMs aus VirtualBox und VMware mit Prüfliste und Umwandlung der Platten in VHDX (qemu-img optional).
- **Windows Sandbox:** Profile als `.wsb`-Dateien mit Ordnern, Laufwerken, Netzwerk, Speicher und weiteren Einstellungen; Prüfung vor dem Start; Anzeige und Beenden der laufenden Sandbox in der Statusleiste.
- **Systemabbild:** VHDX-Kopie des laufenden Windows mit Sysinternals Disk2vhd (Signaturprüfung, Vorprüfungen, Fortschritt); VM daraus ohne Netzwerk.
- **Verständliche Fehlermeldungen** mit Details zum Kopieren und **Rechteprüfung beim Start**.
- Helles und dunkles Windows-Design.
