# Benutzerhandbuch

Das deutsche Benutzerhandbuch von Isolarium entsteht aus Markdown und wird als `.docx`, `.odt` und `.pdf` an das
GitHub-Release angehängt (`Isolarium-Handbuch-<Version>-de.*`). Die fertigen Dokumente liegen nicht im Repository.

| Ordner | Inhalt |
|---|---|
| `de\` | Text, ein Kapitel je Datei, in der Reihenfolge der Dateinamen. Anrede „Sie“, ohne PowerShell-Kenntnisse verständlich. |
| `images\` | Bildschirmfotos, erzeugt mit `scripts\New-HandbuchBilder.ps1` – nicht von Hand bearbeiten |
| `vorlage\` | Formatvorlagen (`styles.xml`) und Fußzeile (`footer.xml`) für Word und LibreOffice |

## Bilder neu aufnehmen

Bei jeder Version, deren Oberfläche sich geändert hat:

```powershell
.\scripts\New-HandbuchBilder.ps1
```

Das Skript (Windows PowerShell, Mitglied der „Hyper-V-Administratoren“ oder Administrator)

1. baut App und Setup,
2. legt nur Testeinträge an: VM `TEST-Windows11` ohne Festplatte (mit Checkpoint und Export), Sandbox-Profile,
   ein 1-GB-Systemabbild und eine VMware-Test-VM – alles unter `%TEMP%\Isolarium-Handbuch`. Ein vorhandener Datenordner
   `%LOCALAPPDATA%\Isolarium` wird vorher zur Seite gelegt und danach zurückgeholt,
3. startet die App im Screenshot-Modus (`--screenshot`) im hellen Design (`ISOLARIUM_THEME=Light`), nimmt die Fenster
   auf und setzt rote Markierungen (Rahmen mit Nummer),
4. nimmt Setup, Rechte-Hinweis und Deinstallation in der Windows Sandbox auf,
5. prüft jedes Bild: Benutzer-, Rechner-, Domänen- und Servernamen dürfen in keinem angezeigten Text vorkommen –
   sonst wird das Bild verworfen und das Skript endet mit Fehler,
6. entfernt alle Testeinträge und verkleinert die PNGs verlustfrei (`scripts\PngTool`).

Andere VMs, Switches, Platten und Laufwerke werden nie verändert. Danach die Bilder trotzdem ansehen (Namen, Pfade,
Markierungen). Mit `-SkipSandbox` bzw. `-SkipApp` lässt sich ein Teil überspringen, mit `-SetupExe` ein fertiges Setup
verwenden.

## Dokumente erzeugen

Braucht [pandoc](https://pandoc.org) (`winget install JohnMacFarlane.Pandoc`) und LibreOffice.

```powershell
.\scripts\New-Handbuch.ps1
```

Ergebnis in `artifacts\handbuch\`: `Isolarium-Handbuch-<Version>-de.docx`, `.odt` und `.pdf`. Die Version stammt aus
`Directory.Build.props`, das Datum auf dem Titelblatt ist der Tag der Erzeugung (`-Date` ändert es).

Ablauf: pandoc setzt Titelblatt, Feld für das Inhaltsverzeichnis und alle Kapitel mit der Vorlage zu einer `.docx`
zusammen; LibreOffice füllt unsichtbar (eigenes Profil, mit seinem eigenen Python über `scripts\Handbuch-Export.py`)
Inhaltsverzeichnis und Seitenzahlen und speichert die drei Formate. Schriften: nur Arial und Courier New – sie sehen in
Word und LibreOffice gleich aus.

## Schreibregeln

- Knöpfe, Menüs und Felder **fett** und genau wie in der Oberfläche, Menüwege mit „›“.
- Bilder mit Beschriftung: `![Beschriftung.](../images/NN-name.png){width=13cm}`; Dialoge 11–13 cm, Hauptfenster
  ohne Breitenangabe (volle Breite).
- Querverweise auf Kapitel: `[Kapitelname](#kennung)`; die Kennung ist die Überschrift in Kleinbuchstaben mit
  Bindestrichen.
- Hinweise als Zitat: `> **Hinweis:** …` bzw. `> **Tipp:** …`.
- Keine persönlichen Daten: keine Namen, Adressen oder Spendenangaben – Kontakt nur über die GitHub-Issues.
