# Benutzerhandbuch

Das Benutzerhandbuch von Isolarium entsteht aus Markdown und wird an das GitHub-Release angehängt: je Sprache
`Isolarium-Manual-<Sprache>.pdf` (ohne Version im Namen, damit `releases/latest/download/…` immer auf die neueste
Fassung zeigt) und `Isolarium-Manual-<Version>-docx-odt.zip` mit allen `.docx`- und `.odt`-Dateien. Die fertigen
Dokumente liegen nicht im Repository.

| Ordner | Inhalt |
|---|---|
| `de\` | deutsche Ausgangsfassung: ein Kapitel je Datei, in der Reihenfolge der Dateinamen. Anrede „Sie“, ohne PowerShell-Kenntnisse verständlich. |
| `en\` | englische Fassung (von Hand übersetzt), dieselben Dateinamen wie `de\` |
| `ar\` | arabische Fassung (maschinell übersetzt, rechts nach links), Kapitel mit englischen Kennungen (`{#installation}`) |
| `zh\`, `ja\` | chinesische (vereinfacht) und japanische Fassung (maschinell übersetzt), Schrift Microsoft YaHei bzw. Yu Gothic, ohne Kursivschrift, Kennungen wie `ar\` |
| `fr\`, `es\`, `it\`, `pt\`, `nl\`, `pl\` … | übrige Sprachen der App (maschinell übersetzt) mit den englischen Bildern (`../images/en/…`, `"images": "en"`), Kennungen wie `ar\`. Beim ersten Oberflächenbegriff in Listen zu den roten Nummern eines Bilds steht der englische Text in Klammern: **Nouveau** (New) |
| `<Sprache>\sprache.json` | Texte und Formate der Sprache für Titelblatt, Inhaltsverzeichnis, Fußzeile („Seite“) und Bildunterschriften („Abbildung“), Sprachkennung (`de-DE`, `en-US`) und Schreibrichtung |
| `images\<Sprache>\` | Bildschirmfotos der Sprache, erzeugt mit `scripts\New-HandbuchBilder.ps1 -Language <Sprache>` – nicht von Hand bearbeiten |
| `images\alle\` | Bilder für alle Sprachen gleich (die arabische Übersicht) |
| `vorlage\` | Formatvorlagen (`styles.xml`), Fußzeile (`footer.xml`) und `abbildungen.lua` (nummerierte Bildunterschriften) |

Eine neue Sprache ist ein neuer Ordner mit denselben Kapiteldateien und einer `sprache.json`; `New-Handbuch.ps1` und
die Tests (`HandbookTests`) finden sie von selbst.

## Bilder neu aufnehmen

Bei jeder Version, deren Oberfläche sich geändert hat, je Sprache mit eigenen Bildern:

```powershell
.\scripts\New-HandbuchBilder.ps1 -Language de
.\scripts\New-HandbuchBilder.ps1 -Language en
```

Das Skript (Windows PowerShell, Mitglied der „Hyper-V-Administratoren“ oder Administrator)

1. baut App und Setup,
2. legt nur Testeinträge an: VM `TEST-Windows11` ohne Festplatte (mit Checkpoint und Export), Sandbox-Profile,
   ein kleines Systemabbild und eine VMware-Test-VM – alles unter `%TEMP%\Isolarium-Handbuch`. Ordner und Dateinamen
   der Testeinträge passen zur Sprache. Ein vorhandener Datenordner `%LOCALAPPDATA%\Isolarium` wird vorher zur Seite
   gelegt und danach zurückgeholt,
3. startet die App in der Sprache (`ISOLARIUM_UI_CULTURE`) im Screenshot-Modus (`--screenshot`: Platzhalter für
   Namen, feste Uhrzeit, festes Datum, Version „x.y.z“, fester Hintergrund statt Mica) im hellen Design
   (`ISOLARIUM_THEME=Light`), bringt das Hauptfenster auf 1440 × 900 DIP, nimmt die Fenster auf und setzt rote
   Markierungen (Rahmen mit Nummer). Menüs, Knöpfe und Fenstertitel findet es über die Texte aus den `.resx`,
4. nimmt Setup, Rechte-Hinweis und Deinstallation in der Windows Sandbox auf (Setup mit `ISOLARIUM_SCREENSHOT=1`),
5. prüft jedes Bild: Benutzer-, Rechner-, Domänen- und Servernamen dürfen in keinem angezeigten Text vorkommen –
   sonst wird das Bild verworfen und das Skript endet mit Fehler,
6. entfernt alle Testeinträge und verkleinert die PNGs verlustfrei (`scripts\PngTool`),
7. vergleicht jedes neue Bild Pixel für Pixel mit dem vorhandenen und ersetzt nur geänderte (Ausgabe „neu“,
   „unverändert“ oder „geändert“ mit dem geänderten Bereich). So bleiben unveränderte Bilder auch im Git-Verlauf gleich.

Andere VMs, Switches, Platten und Laufwerke werden nie verändert. Danach die geänderten Bilder trotzdem ansehen (Namen,
Pfade, Markierungen). Mit `-SkipSandbox` bzw. `-SkipApp` lässt sich ein Teil überspringen, mit `-SetupExe` ein
fertiges Setup verwenden.

## Dokumente erzeugen

Braucht [pandoc](https://pandoc.org) (`winget install JohnMacFarlane.Pandoc`) und LibreOffice.

```powershell
.\scripts\New-Handbuch.ps1                 # alle Sprachen
.\scripts\New-Handbuch.ps1 -Language en    # nur Englisch
.\scripts\New-Handbuch.ps1 -CheckOnly      # nur Struktur prüfen, nichts bauen
```

Ergebnis in `artifacts\handbuch\`: `Isolarium-Manual-<Sprache>.pdf`, `Isolarium-Manual-<Version>-docx-odt.zip` und
die bearbeitbaren Dateien einzeln unter `bearbeitbar\`. Die Version stammt aus `Directory.Build.props`, das Datum auf
dem Titelblatt ist der Tag der Erzeugung (`-Date` ändert es), geschrieben im Format der Sprache.

Vor dem Bauen prüft das Skript jede Sprache: dieselben Kapiteldateien und Bildnamen wie Deutsch, alle Bilder
vorhanden, jeder Verweis auf ein Kapitel hat ein Ziel.

Ablauf: pandoc setzt Titelblatt, Feld für das Inhaltsverzeichnis und alle Kapitel mit der Vorlage zu einer `.docx`
zusammen (Dokumentsprache für Silbentrennung und Rechtschreibprüfung aus `sprache.json`, Bildunterschriften als
„Abbildung n:“ bzw. „Figure n:“ mit Feld `SEQ Figure`); LibreOffice füllt unsichtbar (eigenes Profil, mit seinem
eigenen Python über `scripts\Handbuch-Export.py`) Inhaltsverzeichnis, Abbildungsnummern und Seitenzahlen und
speichert die drei Formate. Schriften: Arial und Courier New (sehen in Word und LibreOffice gleich aus), dazu
Segoe UI Symbol (❤), Microsoft YaHei (Chinesisch) und Yu Gothic (Japanisch). Fehlt eine davon, bricht das Skript ab.

**Silbentrennung:** Die Trennmuster (`hyph_*.dic`) holt `scripts\Install-HandbuchWoerterbuecher.ps1` aus dem
offiziellen Quellarchiv der Wörterbücher von The Document Foundation (feste Version passend zu LibreOffice, mit
SHA-256-Prüfung) nach `artifacts\handbuch-woerterbuecher\` – einmal lokal ausführen; auf dem Runner ruft
`Install-HandbuchWerkzeuge.ps1` es auf. Angemeldet werden sie nur im eigenen LibreOffice-Profil des Baus. Text ist
linksbündig (Flattersatz); Überschriften, Verzeichnis, Code und Produktnamen mit Ziffer oder Binnenmajuskel
(Disk2vhd, VirtualBox) werden nie getrennt. Sprachen ohne freies Muster (`"hyphenation": false`: Finnisch, Arabisch,
Chinesisch, Japanisch) bleiben ohne Trennung.

Nach dem Export prüft das Skript jedes Handbuch: Silbentrennung wirkt (mindestens eine Trennung bzw. keine bei
`"hyphenation": false`), kein Wort ist ohne Trennstrich mitten im Wort umbrochen (so bricht LibreOffice ein Wort, das
über den Rand liefe), keine Codestelle im Text bricht um (der Filter setzt WORD JOINER zwischen alle Zeichen) und
keine Zahl steht ohne ihre Einheit am Zeilenende (der Filter setzt U+00A0 zwischen Zahl und Einheit – Einheiten aller
Sprachen wie im Windows der Sprache, `ByteUnits` in Isolarium.Core: „Go“, „Gt“, „ГБ“, arabisch ausgeschrieben), die
Typografie aus `sprache.json` steht im Ergebnis (Französisch auch in der Bildunterschrift „Figure 1 :“), nur erlaubte Schriften in der PDF (keine Ersatzschrift), jede
Codestelle der Quellen (Pfade, Befehle, Code-Blöcke) steht unverändert im Text von PDF, `.docx` und `.odt` – so lässt
sie sich kopieren und direkt verwenden –, und nirgends stecken unsichtbare Zeichen. `-KeepWork` behält den
Arbeitsordner (`%TEMP%\Isolarium-Handbuchbau-<Sprache>`) zur Fehlersuche.

Weitere Felder in `sprache.json`: `machineTranslated` und `machineNotice` (Hinweis mit Link `]({url})` auf
Titelblatt und am Anfang von Kapitel 1, dazu der englische Hinweis aus `en\sprache.json`), `italic` (für Arabisch,
Chinesisch, Japanisch `false`), `monthNames` (Arabisch: wie die App, gregorianisch), `eastAsiaFont` und
`eastAsiaLanguage` (Chinesisch/Japanisch), `figureSeparator` (Trenner nach der Bildnummer, Standard „:“; Chinesisch
vollbreit „：“) und `pageSuffix` (Text nach der Seitenzahl in der Fußzeile, Chinesisch „第 3 页“: `page` = „第 “,
`pageSuffix` = „ 页“; Ungarisch „5. oldal“: `page` leer, `pageSuffix` = „. oldal“), `figureNumberFirst` (Nummer vor dem
Wort, Ungarisch „1. ábra:“)), `pandocLanguage` (nur für die eingebauten Begriffe von pandoc, wenn es die Sprachkennung nicht
kennt: Chinesisch `zh-Hans` statt `zh-CN`; die Datei behält `zh-CN`)), `lineSpacing` (Zeilenabstand des Fließtexts als Vielfaches, Standard 1.2; Japanisch 1.0, weil Yu Gothic
schon sehr hohe Zeilen hat – mit 1.2 lägen sie bei etwa 2 em) und `hyphenation` (Silbentrennung, Standard `true`), `images` (Ordner der Bilder, Standard die Sprache selbst; Sprachen
ohne eigene Bilder `"en"`) mit `imagesNotice` (Satz in „Über dieses Handbuch“: englische Oberfläche, rote Nummern helfen
beim Zuordnen – ein Test verlangt ihn), `quotes` und `nestedQuotes` (erlaubte Anführungszeichen, wie im Glossar der
Sprache – ein Test prüft die Quellen), `frenchSpacing` (Französisch: der Filter setzt U+202F vor ; : ! ? und innen in
« », die Quellen schreiben normale Leerzeichen), `nbspAfter` (Buchstaben, die als Wort nicht am Zeilenende stehen
dürfen, z. B. Polnisch „aiouwzAIOUWZ“ – der Filter setzt U+00A0 dahinter), `latinLanguage` (Sprache für lateinischen Text, Standard
`language`; Japanisch `en-US`: Mit `ja-JP` bricht LibreOffice lateinische Wörter mitten im Wort um, etwa
„D“/„isk2vhd“).

## Schreibregeln

- Knöpfe, Menüs und Felder **fett** und genau wie in der Oberfläche der Sprache (Text aus der `.resx`, ohne
  Zugriffstaste), Menüwege mit „›“. Der Test `Sprache_NenntMenueKnopfUndFeldGenauWieDieOberflaeche` vergleicht jeden
  fetten deutschen Begriff, der ein Text der Oberfläche ist, mit der Übersetzung desselben Schlüssels.
- Fett nur für Namen der Oberfläche und wenige Hervorhebungen; eine Hervorhebung, die zufällig wie ein Text der
  Oberfläche lautet (z. B. **keine**), steht in der Ausnahmeliste des Tests.
- Bilder mit Beschriftung: `![Beschriftung.](../images/<Sprache>/NN-name.png){width=13cm}` bzw.
  `../images/alle/…`; Dialoge 11–13 cm, Hauptfenster ohne Breitenangabe (volle Breite). Die Nummer („Abbildung 3:“)
  setzt die Vorlage, nicht der Text.
- Querverweise auf Kapitel: `[Kapitelname](#kennung)`; die Kennung ist die Überschrift der jeweiligen Sprache in
  Kleinbuchstaben mit Bindestrichen (`#first-start-and-permissions`).
- Hinweise als Zitat: `> **Hinweis:** …` bzw. `> **Note:** …`, `> **Tipp:** …` bzw. `> **Tip:** …`.
- Code, Pfade und Befehle in Backticks; keine unsichtbaren Zeichen in den Quellen (Umbruchhilfen setzt der Filter nur
  für die PDF). Rechts nach links: keine Richtungszeichen von Hand – der Filter setzt sie.
- Keine persönlichen Daten: keine Namen, Adressen oder Spendenangaben – Kontakt nur über die GitHub-Issues.
