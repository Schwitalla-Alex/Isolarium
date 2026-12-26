<#
.SYNOPSIS
    Erzeugt das Benutzerhandbuch je Sprache als .pdf, .docx und .odt.

.DESCRIPTION
    Quellen je Sprache: docs\handbuch\<Sprache>\*.md (Text) und sprache.json (Titelblatt, Verzeichnis, Fußzeile,
    Datum, Bildunterschriften), Bilder in docs\handbuch\images\<Sprache> bzw. images\alle (siehe
    scripts\New-HandbuchBilder.ps1), Vorlage in docs\handbuch\vorlage\ (Formatvorlagen, Fußzeile, Lua-Filter).

    0. Prüfung: Jede Sprache hat dieselben Kapiteldateien und dieselben Bildnamen wie Deutsch, jedes Bild ist
       vorhanden und jeder Verweis auf ein Kapitel (#kennung) hat ein Ziel. Sonst bricht das Skript ab.
    1. Vorlage: Standardvorlage von pandoc mit eigenen Formatvorlagen (styles.xml, Sprache aus sprache.json), A4,
       Fußzeile mit Seitenzahl ab Seite 2.
    2. pandoc: Titelblatt (Symbol, Titel, Version, Datum), Feld für das Inhaltsverzeichnis, alle Kapitel → .docx;
       vorlage\abbildungen.lua nummeriert die Bildunterschriften („Abbildung 1:“, „Figure 1:“).
    3. LibreOffice (unsichtbar, eigenes Profil, mit seinem eigenen Python): füllt Inhaltsverzeichnis, Seitenzahlen
       und Nummern der Abbildungen und speichert .pdf, .docx und .odt.
    4. Prüfung der Ergebnisse: nur erlaubte Schriften in der PDF (keine Ersatzschrift), Code und Pfade lassen sich
       aus PDF, .docx und .odt unverändert kopieren (keine unsichtbaren Zeichen, Textauszug mit pdftotext).

    Vor dem Bau prüft das Skript, ob alle Schriften der Vorlage installiert sind (siehe $requiredFonts).

    Ergebnis in OutputDirectory (Standard: artifacts\handbuch):
      Isolarium-Manual-<Sprache>.pdf                       – je Sprache, ohne Version im Namen (feste Links auf
                                                             releases/latest/download/…; die Version steht auf dem
                                                             Titelblatt)
      Isolarium-Manual-<Version>-docx-odt.zip               – alle .docx und .odt dieses Laufs
      bearbeitbar\Isolarium-Manual-<Version>-<Sprache>.docx/.odt – dieselben Dateien einzeln (nicht fürs Release)

    Braucht pandoc (winget install JohnMacFarlane.Pandoc) und LibreOffice. Die Version stammt aus
    Directory.Build.props. Die fertigen Dateien gehören nicht ins Repository; der Release-Workflow hängt sie an.

.PARAMETER Language
    Sprachen (Ordnernamen unter docs\handbuch). Standard: alle Ordner mit sprache.json.

.PARAMETER CheckOnly
    Nur die Prüfung (Schritt 0), ohne pandoc und LibreOffice.

.EXAMPLE
    .\scripts\New-Handbuch.ps1

.EXAMPLE
    .\scripts\New-Handbuch.ps1 -Language en
#>
[CmdletBinding()]
param(
    [string[]]$Language,
    [string]$OutputDirectory,
    [string]$Version,
    # Datum auf dem Titelblatt (Vorgabe: heute)
    [datetime]$Date = (Get-Date),
    [string]$Pandoc,
    [string]$Soffice,
    [switch]$CheckOnly,
    # Arbeitsordner (%TEMP%\Isolarium-Handbuchbau-<Sprache>) zur Fehlersuche nicht löschen
    [switch]$KeepWork
)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$book = Join-Path $root 'docs\handbuch'
if (-not $OutputDirectory) { $OutputDirectory = Join-Path $root 'artifacts\handbuch' }
$utf8 = [Text.UTF8Encoding]::new($false)

# ------------------------------------------------------------------ Sprachen

$allLanguages = @(Get-ChildItem $book -Directory | Where-Object { Test-Path (Join-Path $_.FullName 'sprache.json') } |
    ForEach-Object Name | Sort-Object { if ($_ -eq 'de') { '' } else { $_ } })
if (-not $Language) { $Language = $allLanguages }
foreach ($l in $Language) { if ($l -notin $allLanguages) { throw "Sprache '$l' gibt es nicht (docs\handbuch\$l\sprache.json fehlt)." } }

function Read-LanguageSettings([string]$lang) {
    $cfg = [IO.File]::ReadAllText((Join-Path $book "$lang\sprache.json"), [Text.Encoding]::UTF8) | ConvertFrom-Json
    foreach ($key in 'language', 'direction', 'subtitle', 'title', 'versionLine', 'dateLine', 'dateFormat', 'coverImageAlt',
                     'contents', 'contentsPlaceholder', 'figure') {
        if (-not $cfg.$key) { throw "docs\handbuch\$lang\sprache.json: '$key' fehlt." }
    }
    # Text vor der Seitenzahl; leer erlaubt, wenn der Text dahinter steht (Ungarisch „5. oldal“: pageSuffix „. oldal“)
    if ($null -eq $cfg.page -or (-not $cfg.page -and -not $cfg.pageSuffix)) { throw "docs\handbuch\$lang\sprache.json: 'page' fehlt." }
    if ($cfg.direction -notin 'ltr', 'rtl') { throw "docs\handbuch\$lang\sprache.json: 'direction' muss ltr oder rtl sein." }
    if ($cfg.machineTranslated -and -not $cfg.machineNotice) { throw "docs\handbuch\$lang\sprache.json: 'machineNotice' fehlt (maschinell übersetzt)." }
    if ($cfg.monthNames -and @($cfg.monthNames).Count -ne 12) { throw "docs\handbuch\$lang\sprache.json: 'monthNames' braucht 12 Namen." }
    # Vorgaben für Angaben, die nur manche Sprachen brauchen
    foreach ($d in @(@('eastAsiaFont', 'Microsoft YaHei'), @('eastAsiaLanguage', 'zh-CN'), @('italic', $true),
            @('figureSeparator', ':'), @('pageSuffix', ''), @('pandocLanguage', $cfg.language), @('lineSpacing', 1.2),
            @('latinLanguage', $cfg.language), @('hyphenation', $true), @('images', $lang))) {
        if ($null -eq $cfg.($d[0])) { $cfg | Add-Member -NotePropertyName $d[0] -NotePropertyValue $d[1] }
    }
    if ($cfg.images -ne $lang -and -not $cfg.imagesNotice) { throw "docs\handbuch\$lang\sprache.json: 'imagesNotice' fehlt (Bilder aus '$($cfg.images)')." }
    $cfg
}

# Trennmuster der Sprache aus scripts\Install-HandbuchWoerterbuecher.ps1: hyph_<sprache>_<REGION>.dic, sonst
# hyph_<sprache>.dic, sonst irgendein hyph_<sprache>_*.dic (pt-PT nimmt nie pt_BR, weil die genaue Region zuerst kommt).
$dictionaryRoot = Join-Path $root 'artifacts\handbuch-woerterbuecher'
function Find-HyphenationPattern([string]$culture) {
    $dir = Get-ChildItem $dictionaryRoot -Directory -ErrorAction SilentlyContinue | Sort-Object Name | Select-Object -Last 1
    if (-not $dir) { return $null }
    $all = @(Get-ChildItem $dir.FullName -Recurse -Filter 'hyph_*.dic')
    $parts = $culture -split '-'
    foreach ($name in @("hyph_$($parts[0])_$($parts[1]).dic", "hyph_$($parts[0]).dic")) {
        $hit = $all | Where-Object Name -eq $name | Select-Object -First 1
        if ($hit) { return $hit.FullName }
    }
    $all | Where-Object Name -like "hyph_$($parts[0])_*.dic" | Select-Object -First 1 -ExpandProperty FullName
}

# Datum auf dem Titelblatt: Format aus sprache.json, immer gregorianisch und mit lateinischen Ziffern. Monatsnamen aus
# sprache.json (wie die Oberfläche – .NET 10 für „ar“; Windows PowerShell 5.1 kennt für „ar“ nur den Hijri-Kalender von
# ar-SA), sonst aus der Kultur der Sprache.
function Format-ManualDate([datetime]$date, $cfg) {
    if ($cfg.monthNames) {
        $dtf = [Globalization.CultureInfo]::InvariantCulture.DateTimeFormat.Clone()
        $dtf.MonthNames = @($cfg.monthNames) + ''
        $dtf.MonthGenitiveNames = @($cfg.monthNames) + ''
        return $date.ToString($cfg.dateFormat, $dtf)
    }
    $culture = [Globalization.CultureInfo]::GetCultureInfo($cfg.language)
    $date.ToString($cfg.dateFormat, $culture)
}

# Schriften der Vorlage (styles.xml, abbildungen.lua): Datei unter %WINDIR%\Fonts. Alle Handbücher brauchen alle, weil
# das Kapitel „Sprachen“ die Namen 中文 und 日本語 zeigt.
$requiredFonts = [ordered]@{
    'Arial'           = 'arial.ttf', 'arialbd.ttf', 'ariali.ttf'
    'Courier New'     = 'cour.ttf'
    'Segoe UI Symbol' = 'seguisym.ttf'
    'Microsoft YaHei' = 'msyh.ttc', 'msyhbd.ttc'
    'Yu Gothic'       = 'YuGothR.ttc', 'YuGothB.ttc'
}
# Schriften, die in der PDF stehen dürfen (Name ohne Präfix der Teilmenge „ABCDEF+“). Alles andere ist eine
# Ersatzschrift, die LibreOffice für fehlende Zeichen gewählt hat.
$allowedPdfFonts = '^(Arial(-BoldMT|-ItalicMT|-BoldItalicMT|MT)|CourierNewPS(-Bold)?MT|SymbolMT|SegoeUISymbol|MicrosoftYaHei(-Bold)?|YuGothic(-Regular|-Bold|-Medium)?)$'

function Test-RequiredFonts {
    $dir = Join-Path $env:WINDIR 'Fonts'
    $userDir = Join-Path $env:LOCALAPPDATA 'Microsoft\Windows\Fonts'
    $missing = foreach ($font in $requiredFonts.Keys) {
        foreach ($file in $requiredFonts[$font]) {
            if (-not ((Test-Path (Join-Path $dir $file)) -or (Test-Path (Join-Path $userDir $file)))) { "$font ($file)" }
        }
    }
    if ($missing) { throw "Schriften für das Handbuch fehlen: $($missing -join ', '). Ohne sie setzt LibreOffice Ersatzschriften ein." }
    Write-Host "Schriften: $($requiredFonts.Keys -join ', ') vorhanden."
}

# ------------------------------------------------------------------ 0. Prüfung

# Kennung einer Überschrift wie bei pandoc (auto_identifiers): Formatierung weg, nur Buchstaben, Ziffern, „_“, „-“
# und „.“, Leerzeichen → „-“, Kleinbuchstaben, alles vor dem ersten Buchstaben weg.
function Get-HeadingId([string]$text) {
    $t = $text -replace '\s*\{[^}]*\}\s*$', ''              # Attribute {#…}
    $t = $t -replace '!?\[([^\]]*)\]\([^)]*\)', '$1'       # Links und Bilder → Text
    $t = $t -replace '[*`]', ''
    $t = ($t.ToCharArray() | Where-Object { [char]::IsLetterOrDigit($_) -or $_ -in '_', '-', '.', ' ' }) -join ''
    $t = ($t.Trim() -replace '\s+', '-').ToLowerInvariant()
    $t -replace '^[^\p{L}]+', ''
}

# Überschriften (außerhalb von Codeblöcken), Bildpfade und Verweise auf Kapitel eines Kapitels
function Read-Chapter([string]$file) {
    $anchors = @(); $images = @(); $links = @(); $inCode = $false
    foreach ($line in [IO.File]::ReadAllLines($file, [Text.Encoding]::UTF8)) {
        if ($line -match '^\s*(```|~~~)') { $inCode = -not $inCode; continue }
        if ($inCode) { continue }
        if ($line -match '^#{1,6}\s+(.+?)\s*$') {
            $heading = $Matches[1]
            if ($heading -match '\{#([^}\s]+)') { $anchors += $Matches[1] }
            $anchors += Get-HeadingId $heading
        }
        foreach ($m in [regex]::Matches($line, '!\[[^\]]*\]\(([^)\s]+)')) { $images += $m.Groups[1].Value }
        foreach ($m in [regex]::Matches($line, '\]\(#([^)\s]+)\)')) { $links += $m.Groups[1].Value }
    }
    [pscustomobject]@{ Anchors = $anchors; Images = $images; Links = $links }
}

function Test-HandbookStructure([string[]]$languages) {
    $problems = New-Object System.Collections.Generic.List[string]
    $reference = @(Get-ChildItem (Join-Path $book 'de') -Filter '*.md' | ForEach-Object Name | Sort-Object)
    $referenceImages = $null
    foreach ($lang in @('de') + @($languages | Where-Object { $_ -ne 'de' })) {
        $dir = Join-Path $book $lang
        $names = @(Get-ChildItem $dir -Filter '*.md' | ForEach-Object Name | Sort-Object)
        foreach ($n in $reference | Where-Object { $_ -notin $names }) { $problems.Add("${lang}: Kapitel $n fehlt.") }
        foreach ($n in $names | Where-Object { $_ -notin $reference }) { $problems.Add("${lang}: Kapitel $n gibt es im deutschen Handbuch nicht.") }
        $anchors = @(); $links = @(); $images = @()
        # Bilder der Sprache bzw. der Sprache aus „images“ (englische Bilder für Sprachen ohne eigene) oder images\alle
        $imageDir = (Read-LanguageSettings $lang).images
        foreach ($n in $names) {
            $c = Read-Chapter (Join-Path $dir $n)
            $anchors += $c.Anchors; $links += $c.Links
            foreach ($img in $c.Images) {
                $images += Split-Path $img -Leaf
                if (-not (Test-Path (Join-Path $dir $img))) { $problems.Add("${lang}\${n}: Bild $img fehlt.") }
                if ($img -notmatch "^\.\./images/($([regex]::Escape($imageDir))|alle)/") { $problems.Add("${lang}\${n}: Bild $img liegt nicht in images/$imageDir.") }
            }
        }
        foreach ($l in $links | Sort-Object -Unique | Where-Object { $_ -notin $anchors }) { $problems.Add("${lang}: Verweis #$l hat kein Ziel (keine passende Überschrift).") }
        $images = @($images | Sort-Object -Unique)
        if ($null -eq $referenceImages) { $referenceImages = $images }
        else {
            foreach ($i in $referenceImages | Where-Object { $_ -notin $images }) { $problems.Add("${lang}: Bild $i fehlt (im deutschen Handbuch verwendet).") }
            foreach ($i in $images | Where-Object { $_ -notin $referenceImages }) { $problems.Add("${lang}: Bild $i gibt es im deutschen Handbuch nicht.") }
        }
    }
    if ($problems.Count) { throw "Prüfung des Handbuchs fehlgeschlagen:`n - " + ($problems -join "`n - ") }
    Write-Host "Prüfung: $($languages -join ', ') – $($reference.Count) Kapitel, $($referenceImages.Count) Bilder, Verweise in Ordnung."
}

Test-HandbookStructure $Language
if ($CheckOnly) { return }
Test-RequiredFonts

# ------------------------------------------------------------------ Werkzeuge und Version

function Find-Tool([string]$given, [string]$command, [string[]]$candidates) {
    if ($given) { if (Test-Path $given) { return (Resolve-Path $given).Path }; throw "Nicht gefunden: $given" }
    $c = Get-Command $command -ErrorAction SilentlyContinue | Select-Object -First 1
    if ($c) { return $c.Source }
    foreach ($p in $candidates) { if ($p -and (Test-Path $p)) { return $p } }
    throw "$command wurde nicht gefunden. Bitte installieren oder den Pfad angeben."
}
$pandocExe = Find-Tool $Pandoc 'pandoc' @("$env:LOCALAPPDATA\Pandoc\pandoc.exe", "$env:ProgramFiles\Pandoc\pandoc.exe")
$sofficeExe = Find-Tool $Soffice 'soffice' @("$env:ProgramFiles\LibreOffice\program\soffice.exe", "${env:ProgramFiles(x86)}\LibreOffice\program\soffice.exe")
$python = Join-Path (Split-Path $sofficeExe -Parent) 'python.exe'
if (-not (Test-Path $python)) { throw "Das Python von LibreOffice fehlt: $python" }

if (-not $Version) {
    [xml]$props = Get-Content (Join-Path $root 'Directory.Build.props')
    $Version = @($props.Project.PropertyGroup | ForEach-Object { $_.Version } | Where-Object { $_ })[0]
    if (-not $Version) { throw 'Version in Directory.Build.props nicht gefunden.' }
}

New-Item -ItemType Directory -Force $OutputDirectory | Out-Null
# LibreOffice speichert nur unter absoluten Pfaden (file:-URL); „artifacts“ aus dem Workflow ist relativ.
$OutputDirectory = (Resolve-Path -LiteralPath $OutputDirectory).ProviderPath
$editable = Join-Path $OutputDirectory 'bearbeitbar'
New-Item -ItemType Directory -Force $editable | Out-Null
Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem

# ------------------------------------------------------------------ Hilfsfunktionen für Bau und Prüfung

$translationUrl = 'https://github.com/Schwitalla-Alex/Isolarium/issues/new?template=translation.yml'

# Teil einer .docx/.odt (ZIP) als Text lesen bzw. ersetzen
function Read-ZipText([string]$file, [string]$entry) {
    $zip = [IO.Compression.ZipFile]::OpenRead($file)
    try {
        $e = $zip.GetEntry($entry)
        if (-not $e) { throw "$entry fehlt in $file" }
        $reader = [IO.StreamReader]::new($e.Open(), [Text.Encoding]::UTF8)
        try { $reader.ReadToEnd() } finally { $reader.Dispose() }
    } finally { $zip.Dispose() }
}
function Write-ZipText([string]$file, [string]$entry, [string]$text) {
    $zip = [IO.Compression.ZipFile]::Open($file, 'Update')
    try {
        $zip.GetEntry($entry).Delete()
        $writer = [IO.StreamWriter]::new($zip.CreateEntry($entry).Open(), $utf8)
        try { $writer.Write($text) } finally { $writer.Dispose() }
    } finally { $zip.Dispose() }
}

# Tabellen rechts nach links: Spalten von rechts (w:bidiVisual). Eine Tabellenvorlage überträgt das nicht zuverlässig.
# Tabellenzeilen nicht über eine Seite hinweg teilen: Sonst stand der Rest einer Zeile (oft nur ihr leerer Innenabstand)
# als leere Zeile unter der wiederholten Kopfzeile auf der nächsten Seite.
function Set-TableRowsKeepTogether([string]$docx) {
    $xml = Read-ZipText $docx 'word/document.xml'
    $xml = $xml.Replace('<w:tr><w:trPr>', '<w:tr><w:trPr><w:cantSplit />')
    $xml = [regex]::Replace($xml, '<w:tr>(?!<w:trPr>)', '<w:tr><w:trPr><w:cantSplit /></w:trPr>')
    Write-ZipText $docx 'word/document.xml' $xml
}

function Set-RightToLeftTables([string]$docx) {
    $xml = Read-ZipText $docx 'word/document.xml'
    $xml = [regex]::Replace($xml, '<w:tblPr>(?!<w:bidiVisual)', '<w:tblPr><w:bidiVisual />')
    Write-ZipText $docx 'word/document.xml' $xml
}

# Unsichtbare Zeichen, die beim Kopieren mitkämen und einen Pfad oder Befehl unbrauchbar machen
$invisible = '[\u00AD\u200B-\u200F\u202A-\u202E\u2060-\u2064\u2066-\u2069\uFEFF]'

# Code der Quellen: Codeblöcke (je Zeile) und `Code` im Text, Leerraum zusammengefasst
function Get-CodeSnippets([string]$lang, [switch]$InlineOnly) {
    $snippets = New-Object System.Collections.Generic.List[string]
    foreach ($file in Get-ChildItem (Join-Path $book $lang) -Filter '*.md') {
        $text = [IO.File]::ReadAllText($file.FullName, [Text.Encoding]::UTF8)
        foreach ($m in [regex]::Matches($text, '(?ms)^\s*```[^\n]*\n(.*?)^\s*```')) {
            if ($InlineOnly) { break }
            foreach ($line in $m.Groups[1].Value -split "`r?`n") { if ($line.Trim()) { $snippets.Add($line.Trim()) } }
        }
        $prose = [regex]::Replace($text, '(?ms)^\s*```.*?^\s*```', '')
        foreach ($m in [regex]::Matches($prose, '`([^`]+)`')) { $snippets.Add(($m.Groups[1].Value -replace '\s+', ' ').Trim()) }
    }
    $snippets | Sort-Object -Unique
}

# 4. Prüfung der fertigen Dateien
function Test-ManualOutput([string]$lang, $cfg, [string]$base) {
    $problems = New-Object System.Collections.Generic.List[string]

    # Schriften der PDF: /BaseFont-Einträge (LibreOffice schreibt sie unkomprimiert)
    $pdfBytes = [IO.File]::ReadAllBytes("$base.pdf")
    $pdfLatin = [Text.Encoding]::GetEncoding(28591).GetString($pdfBytes)
    $fonts = [regex]::Matches($pdfLatin, '/BaseFont\s*/(?:[A-Z]{6}\+)?([^\s/<>\[\]()]+)') | ForEach-Object { $_.Groups[1].Value } | Sort-Object -Unique
    if (-not $fonts) { $problems.Add('PDF: keine Schriften gefunden.') }
    foreach ($f in $fonts | Where-Object { $_ -notmatch $allowedPdfFonts }) { $problems.Add("PDF: Ersatzschrift $f (Zeichen fehlt in den Schriften der Vorlage).") }

    # .docx und .odt: keine Umbruchhilfen; im Code gar keine unsichtbaren Zeichen
    foreach ($part in @(@('docx', 'word/document.xml'), @('odt', 'content.xml'))) {
        $xml = Read-ZipText "$base.$($part[0])" $part[1]
        foreach ($m in [regex]::Matches($xml, '[\u200B\u2060]')) { $problems.Add("$($part[0]): Umbruchhilfe U+$('{0:X4}' -f [int]$m.Value[0]) im Text."); break }
    }
    $snippets = @(Get-CodeSnippets $lang)
    $docxText = (Read-ZipText "$base.docx" 'word/document.xml') -replace '<w:tab/>', ' ' -replace '<[^>]+>', '' -replace '&lt;', '<' -replace '&gt;', '>' -replace '&amp;', '&' -replace '&quot;', '"' -replace '&apos;', "'"
    $odtText = (Read-ZipText "$base.odt" 'content.xml') -replace '<text:s[^>]*/>', ' ' -replace '<[^>]+>', '' -replace '&lt;', '<' -replace '&gt;', '>' -replace '&amp;', '&' -replace '&quot;', '"' -replace '&apos;', "'"

    # PDF: Textauszug (pdftotext, Teil von Git für Windows)
    $pdftotext = Get-Command pdftotext -ErrorAction SilentlyContinue | Select-Object -First 1 -ExpandProperty Source
    if (-not $pdftotext) { $pdftotext = @("$env:ProgramFiles\Git\mingw64\bin\pdftotext.exe") | Where-Object { Test-Path $_ } | Select-Object -First 1 }
    if (-not $pdftotext) { throw 'pdftotext wurde nicht gefunden (Teil von Git für Windows: mingw64\bin).' }
    # -raw: Reihenfolge wie in der PDF gespeichert (logisch). Ohne -raw ordnet pdftotext Zeilen mit Rechts-nach-links-
    # Text selbst um und setzt dabei Satzzeichen am Ende lateinischer Abschnitte (Pfade) falsch.
    & $pdftotext -raw -enc UTF-8 -nopgbrk "$base.pdf" "$base.txt"
    if ($LASTEXITCODE) { throw "pdftotext ist fehlgeschlagen (Code $LASTEXITCODE)." }
    # pdftotext setzt um Abschnitte anderer Richtung selbst Einbettungen (U+202A–202E); die stehen nicht in der PDF.
    $pdfText = [IO.File]::ReadAllText("$base.txt", [Text.Encoding]::UTF8) -replace '[\u202A-\u202E]', ''
    foreach ($m in [regex]::Matches($pdfText, $invisible)) { $problems.Add("PDF: unsichtbares Zeichen U+$('{0:X4}' -f [int]$m.Value[0]) im Textauszug."); break }

    # Kein Wort darf ohne Trennstrich mitten im Wort umbrechen. So bricht LibreOffice ein Wort um, das über den rechten
    # Rand liefe (länger als die Zeile), und so brach es lateinische Wörter mit Japanisch als Sprache für lateinischen
    # Text um („D“ / „isk2vhd“). Gesucht: Zeilenende + Zeilenanfang, die zusammen ein Wort der Quellen ergeben – in allen
    # Schriften mit Wortabständen (Lateinisch, Kyrillisch, Griechisch, Arabisch), nicht in Chinesisch/Japanisch.
    $sourceText = (Get-ChildItem (Join-Path $book $lang) -Filter '*.md' | ForEach-Object { [IO.File]::ReadAllText($_.FullName, [Text.Encoding]::UTF8) }) -join "`n"
    $sourceText += "`n" + $cfg.machineNotice + "`n" + (Read-LanguageSettings 'en').machineNotice
    $wordChar = '[\p{L}\p{Nd}-[\p{IsCJKUnifiedIdeographs}\p{IsHiragana}\p{IsKatakana}]]'
    $words = New-Object 'System.Collections.Generic.HashSet[string]'
    foreach ($m in [regex]::Matches($sourceText, "(?=\p{L})$wordChar{4,}")) { [void]$words.Add($m.Value) }
    $allWords = New-Object 'System.Collections.Generic.HashSet[string]' ([StringComparer]::OrdinalIgnoreCase)
    foreach ($m in [regex]::Matches($sourceText, '\p{L}+')) { [void]$allWords.Add($m.Value) }
    $lines = $pdfText -split "`r?`n"
    for ($i = 0; $i -lt $lines.Count - 1; $i++) {
        $tail = [regex]::Match($lines[$i].TrimEnd(), "$wordChar+$").Value
        $head = [regex]::Match($lines[$i + 1].TrimStart(), "^(?=[\p{Ll}0-9])$wordChar+").Value
        if ($tail -and $head -and $words.Contains($tail + $head) -and -not $allWords.Contains($tail) -and -not $allWords.Contains($head)) {
            $problems.Add(('PDF: Wort „{0}{1}“ mitten im Wort umbrochen („{0}“ / „{1}“).' -f $tail, $head))
        }
    }

    # Silbentrennung: Zeile endet auf „Silbe-“, die nächste beginnt klein, und beides zusammen ohne Bindestrich ist ein
    # Wort der Quellen (echte Bindestriche wie „Hyper-V-“ zählen so nicht). Mit Trennmuster muss es mindestens eine
    # Trennung geben (sonst wirkt das Muster nicht), ohne keine.
    $hyphenated = @()
    for ($i = 0; $i -lt $lines.Count - 1; $i++) {
        $tail = [regex]::Match($lines[$i].TrimEnd(), '(\p{L}+)-$')
        $head = [regex]::Match($lines[$i + 1].TrimStart(), '^\p{Ll}\p{L}*')
        if ($tail.Success -and $head.Success -and $allWords.Contains($tail.Groups[1].Value + $head.Value) -and
            -not $sourceText.Contains($tail.Groups[1].Value + '-' + $head.Value)) {
            $hyphenated += "$($tail.Groups[1].Value)-$($head.Value)"
        }
    }
    if ($cfg.hyphenation -and -not $hyphenated) { $problems.Add('PDF: keine einzige Silbentrennung, obwohl ein Trennmuster angemeldet ist.') }
    if (-not $cfg.hyphenation -and $hyphenated) { $problems.Add("PDF: Silbentrennung trotz `"hyphenation`": false ($($hyphenated[0]))." ) }

    # Typografie aus sprache.json (vorlage\abbildungen.lua): Französisch mit schmalem geschütztem Leerzeichen vor ; : ! ?
    # und in « », nie mit normalem; einbuchstabige Wörter (cs, sk, pl) nie am Zeilenende der PDF. Code zählt nicht mit.
    $prose = $docxText
    foreach ($s in $snippets) { $prose = $prose.Replace($s, ' ') }
    if ($cfg.frenchSpacing) {
        $m = [regex]::Match($prose, '.{0,20}(?: [;:!?»]|« ).{0,10}')
        if ($m.Success) { $problems.Add("docx: normales statt schmales geschütztes Leerzeichen: [$($m.Value)]") }
        if (-not $prose.Contains([string][char]0x202F)) { $problems.Add('docx: kein schmales geschütztes Leerzeichen (U+202F) im Text.') }
        # Auch Texte, die der Filter selbst setzt (Bildunterschrift „Figure 1 :“): kein Satzzeichen direkt am Wort
        $m = [regex]::Match($pdfText, '.{0,20}[\p{L}\d\)»][;:!?](?=\s|$)')
        if ($m.Success) { $problems.Add("PDF: Satzzeichen ohne schmales Leerzeichen: [$($m.Value)]") }
    }
    if ($cfg.nbspAfter) {
        $letters = [regex]::Escape($cfg.nbspAfter)
        $m = [regex]::Matches($pdfText, "(?m)(?<=^|\s)[$letters]\s*$") | Select-Object -First 1
        if ($m) { $problems.Add(('PDF: einbuchstabiges Wort „{0}“ am Zeilenende.' -f $m.Value.Trim())) }
    }

    # Zahl und Einheit nie auf zwei Zeilen („4“ / „GB“): Zeile endet auf eine Zahl, die nächste beginnt mit einer Einheit
    # (Einheiten aller Sprachen wie in vorlage\abbildungen.lua)
    $units = 'KB|kB|MB|GB|TB|Ko|Mo|Go|To|kt|Mt|Gt|Tt|КБ|МБ|ГБ|ТБ|Кб|Мб|Гб|Тб|ميغابايت|غيغابايت|تيرابايت'
    for ($i = 0; $i -lt $lines.Count - 1; $i++) {
        $num = [regex]::Match($lines[$i].TrimEnd(), '(?<![\p{L}\d.,])\d[\d.,]*$')
        $unit = [regex]::Match($lines[$i + 1].TrimStart(), "^(?:$units)(?![\p{L}\d])")
        if ($num.Success -and $unit.Success) { $problems.Add(('PDF: Zahl und Einheit getrennt („{0}“ / „{1}“).' -f $num.Value, $unit.Value)) }
    }

    # Code im Text bricht nie mitten in der Zeichenfolge um (z. B. „Isolarium-<“ / „Version>-Setup.exe“). Erlaubt ist nur
    # der Umbruch an einem Leerzeichen, das der Code selbst enthält („C:\Program“ / „Files\…“): Ein geschütztes Leerzeichen
    # käme beim Kopieren aus der PDF mit und machte den Pfad unbrauchbar. Nicht geprüft werden Codeblöcke (ihre Zeilen
    # dürfen umbrechen) und reine Zahlen (Rückgabecodes; sonst zählt „31“ am Zeilenende + Kapitel „10“ als „11“).
    $inline = @(Get-CodeSnippets $lang -InlineOnly)
    $pattern = { param($s) (($s -split '\s+' | ForEach-Object { ($_.ToCharArray() | ForEach-Object { [regex]::Escape([string]$_) }) -join '(?<gap>\s*)' }) -join '\s+') }
    $flowText = $pdfText
    foreach ($s in $snippets | Where-Object { $_ -notin $inline } | Sort-Object Length -Descending) {
        $flowText = [regex]::Replace($flowText, (& $pattern $s), "`n")
    }
    foreach ($s in $inline | Where-Object { $_ -and $_ -notmatch '^\d+$' }) {
        foreach ($m in [regex]::Matches($flowText, "(?<!$wordChar)$(& $pattern $s)(?!$wordChar)")) {
            if (@($m.Groups['gap'].Captures | Where-Object { $_.Value.Contains("`n") }).Count) {
                $problems.Add("PDF: Code [$s] am Zeilenende umbrochen."); break
            }
        }
    }

    # Jeder Code muss als genau diese Zeichenfolge im Text stehen (Leerraum und Zeilenumbrüche zählen nicht: Zeilen in
    # Codeblöcken dürfen umbrechen)
    $squeeze = { param($s) $s -replace '\s+', '' }
    $pdfFlat = & $squeeze $pdfText; $docxFlat = & $squeeze $docxText; $odtFlat = & $squeeze $odtText
    foreach ($s in $snippets) {
        $needle = & $squeeze $s
        if (-not $needle) { continue }
        foreach ($t in @(@('PDF', $pdfFlat), @('docx', $docxFlat), @('odt', $odtFlat))) {
            if (-not $t[1].Contains($needle)) { $problems.Add("$($t[0]): Code [$s] steht nicht unverändert im Text.") }
        }
    }
    if ($problems.Count) { throw "Prüfung des Handbuchs $lang fehlgeschlagen:`n - " + ($problems -join "`n - ") }
    Write-Host "  Prüfung: Schriften $($fonts -join ', '); $($snippets.Count) Codestellen kopierbar; $($hyphenated.Count) Silbentrennungen; kein Wort über den Rand, Code und Zahl mit Einheit nie umbrochen."
}

# ------------------------------------------------------------------ 1.–3. je Sprache

function Build-Manual([string]$lang) {
    $cfg = Read-LanguageSettings $lang
    $dateText = Format-ManualDate $Date $cfg
    $title = $cfg.title.Replace('{version}', $Version)
    Write-Host "Handbuch $lang für Isolarium $Version ($dateText)"

    $work = Join-Path ([IO.Path]::GetTempPath()) "Isolarium-Handbuchbau-$lang"
    if (Test-Path $work) { Remove-Item $work -Recurse -Force }
    New-Item -ItemType Directory $work | Out-Null
    try {
        # -------------------------------------------------------------- 1. Vorlage
        $defaultRef = Join-Path $work 'standard.docx'
        & $pandocExe -o $defaultRef --print-default-data-file reference.docx
        if ($LASTEXITCODE) { throw 'pandoc: Standardvorlage nicht erzeugt.' }
        $refDir = Join-Path $work 'vorlage'
        [IO.Compression.ZipFile]::ExtractToDirectory($defaultRef, $refDir)

        $styles = [IO.File]::ReadAllText((Join-Path $book 'vorlage\styles.xml'), [Text.Encoding]::UTF8)
        $styles = $styles.Replace('{{SPRACHE}}', $cfg.latinLanguage).Replace('{{OSTASIEN_SCHRIFT}}', $cfg.eastAsiaFont).
            Replace('{{OSTASIEN_SPRACHE}}', $cfg.eastAsiaLanguage).
            Replace('{{ZEILENABSTAND}}', [string][int][Math]::Round(240 * [double]$cfg.lineSpacing)).
            Replace('{{BIDI}}', $(if ($cfg.direction -eq 'rtl') { '<w:bidi />' } else { '' })).
            Replace('{{KURSIV}}', $(if ($cfg.italic) { '<w:i />' } else { '' })).
            Replace('{{LTR_IN_RTL}}', $(if ($cfg.direction -eq 'rtl') {
                '<w:pBdr><w:left w:val="nil" /><w:right w:val="single" w:sz="24" w:space="8" w:color="8E3BA8" /></w:pBdr><w:ind w:left="-140" w:right="460" />' } else { '' }))
        [IO.File]::WriteAllText((Join-Path $refDir 'word\styles.xml'), $styles, $utf8)
        $footer = [IO.File]::ReadAllText((Join-Path $book 'vorlage\footer.xml'), [Text.Encoding]::UTF8)
        $footer = $footer.Replace('{{TITEL}}', [Security.SecurityElement]::Escape($title)).Replace('{{SEITE}}', [Security.SecurityElement]::Escape($cfg.page)).
            Replace('{{SEITE_NACH}}', [Security.SecurityElement]::Escape($cfg.pageSuffix))
        [IO.File]::WriteAllText((Join-Path $refDir 'word\footer1.xml'), $footer, $utf8)

        $rels = Join-Path $refDir 'word\_rels\document.xml.rels'
        $t = [IO.File]::ReadAllText($rels)
        $t = $t.Replace('</Relationships>', '<Relationship Id="rIdFusszeile" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/footer" Target="footer1.xml"/></Relationships>')
        [IO.File]::WriteAllText($rels, $t, $utf8)

        $types = Join-Path $refDir '[Content_Types].xml'
        $t = [IO.File]::ReadAllText($types)
        $t = $t.Replace('</Types>', '<Override PartName="/word/footer1.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.footer+xml"/></Types>')
        [IO.File]::WriteAllText($types, $t, $utf8)

        # Seite: A4, Ränder 2,5 cm, Fußzeile ab Seite 2 (titlePg: erste Seite ohne Fußzeile). pandoc übernimmt diesen
        # Abschnitt aus der Vorlage.
        $doc = Join-Path $refDir 'word\document.xml'
        $t = [IO.File]::ReadAllText($doc)
        $sect = '<w:sectPr><w:footerReference w:type="default" r:id="rIdFusszeile" /><w:pgSz w:w="11906" w:h="16838" />' +
                '<w:pgMar w:top="1418" w:right="1418" w:bottom="1418" w:left="1418" w:header="709" w:footer="709" w:gutter="0" />' +
                '<w:titlePg /></w:sectPr>'
        $t = [regex]::Replace($t, '<w:sectPr>.*?</w:sectPr>', $sect, 'Singleline')
        [IO.File]::WriteAllText($doc, $t, $utf8)

        $reference = Join-Path $work 'vorlage.docx'
        [IO.Compression.ZipFile]::CreateFromDirectory($refDir, $reference)

        # -------------------------------------------------------------- 2. Titelblatt und pandoc
        $icon = (Join-Path $root 'assets\icon\isolarium-256.png') -replace '\\', '/'
        $x = { param($s) [Security.SecurityElement]::Escape($s) }
        # Maschinell übersetzt: Hinweis in der Sprache und auf Englisch, mit Link zur Vorlage für Verbesserungen –
        # auf dem Titelblatt und (abbildungen.lua) am Anfang von Kapitel 1.
        $notice = ''
        if ($cfg.machineTranslated) {
            $english = (Read-LanguageSettings 'en').machineNotice
            $local = $cfg.machineNotice.Replace('{url}', $translationUrl)
            $english = $english.Replace('{url}', $translationUrl)
            # Der englische Hinweis ist ein eigener Absatz links nach rechts (Vorlagen „Cover Notice Ltr“, „Block Text Ltr“)
            $notice = "`n::: {custom-style=`"Cover Notice`"}`n$local`n:::`n`n::: {custom-style=`"Cover Notice Ltr`"}`n$english`n:::`n`n" +
                "---`nmachine-notice: |`n  $local`nmachine-notice-en: |`n  $english`n---`n"
        }
        $cover = @"
::: {custom-style="Cover Image"}
![$($cfg.coverImageAlt)]($icon){width=4.5cm}\
:::

::: {custom-style="Cover Title"}
Isolarium
:::

::: {custom-style="Cover Subtitle"}
$($cfg.subtitle)
:::

::: {custom-style="Cover Info"}
$($cfg.versionLine.Replace('{version}', $Version))
:::

::: {custom-style="Cover Info"}
$($cfg.dateLine.Replace('{date}', $dateText))
:::
$notice

``````{=openxml}
<w:p><w:pPr><w:pStyle w:val="TOCHeading" /></w:pPr><w:r><w:t>$(& $x $cfg.contents)</w:t></w:r></w:p>
<w:p><w:r><w:fldChar w:fldCharType="begin" w:dirty="true" /></w:r><w:r><w:instrText xml:space="preserve"> TOC \o "1-2" \h \z \u </w:instrText></w:r><w:r><w:fldChar w:fldCharType="separate" /></w:r><w:r><w:t>$(& $x $cfg.contentsPlaceholder)</w:t></w:r><w:r><w:fldChar w:fldCharType="end" /></w:r></w:p>
``````
"@
        $coverFile = Join-Path $work '00-titelblatt.md'
        [IO.File]::WriteAllText($coverFile, $cover, $utf8)

        $chapters = Get-ChildItem (Join-Path $book $lang) -Filter '*.md' | Sort-Object Name | ForEach-Object FullName
        $raw = Join-Path $work 'pandoc.docx'
        # markdown-smart: Anführungszeichen stehen schon typografisch im Text („…“, “…”) und bleiben so.
        # Schreibrichtung nicht über „dir“: pandoc setzte damit <w:rtl/> an jeden Textlauf, auch an Code und lateinische
        # Wörter. Die Richtung der Absätze kommt aus styles.xml ({{BIDI}}), Code bleibt dort links nach rechts.
        & $pandocExe $coverFile @chapters -f markdown-smart -t docx -o $raw --reference-doc $reference --number-sections `
            --resource-path (Join-Path $book $lang) --lua-filter (Join-Path $book 'vorlage\abbildungen.lua') `
            -M "lang=$($cfg.pandocLanguage)" -M "handbook-dir=$($cfg.direction)" -M "figure-label=$($cfg.figure)" -M "figure-separator=$($cfg.figureSeparator)" -M "figure-number-first=$(([bool]$cfg.figureNumberFirst).ToString().ToLowerInvariant())" `
            -M "italic=$($cfg.italic.ToString().ToLowerInvariant())" -M "french-spacing=$(([bool]$cfg.frenchSpacing).ToString().ToLowerInvariant())" `
            -M "nbsp-after=$($cfg.nbspAfter)" --fail-if-warnings
        if ($LASTEXITCODE) { throw "pandoc ist fehlgeschlagen (Code $LASTEXITCODE)." }
        Set-TableRowsKeepTogether $raw
        if ($cfg.direction -eq 'rtl') { Set-RightToLeftTables $raw }
        # pandoc schreibt „lang“ als ostasiatische Sprache der Vorlage; mit eigenem „pandocLanguage“ (nur für pandocs
        # eingebaute Begriffe, z. B. „zh-Hans“ – „zh-CN“ kennt pandoc nicht) wieder die Sprache aus sprache.json setzen
        if ($cfg.pandocLanguage -ne $cfg.language) {
            $styles = Read-ZipText $raw 'word/styles.xml'
            Write-ZipText $raw 'word/styles.xml' $styles.Replace("w:eastAsia=`"$($cfg.pandocLanguage)`"", "w:eastAsia=`"$($cfg.eastAsiaLanguage)`"")
        }
        # pandoc schreibt bei ostasiatischen Sprachen „lang“ als w:val an jeden Textlauf – damit gälte die Sprache auch
        # für lateinischen Text in diesem Lauf, und LibreOffice bräche ihn japanisch um (mitten im Wort). Lateinischer
        # Text bekommt die Sprache „latinLanguage“, ostasiatischer behält die der Sprache.
        if ($cfg.latinLanguage -ne $cfg.language) {
            $xml = Read-ZipText $raw 'word/document.xml'
            Write-ZipText $raw 'word/document.xml' ([regex]::Replace($xml, '<w:lang w:val="' + [regex]::Escape($cfg.pandocLanguage) + '"\s*/>',
                    "<w:lang w:val=`"$($cfg.latinLanguage)`" w:eastAsia=`"$($cfg.eastAsiaLanguage)`" />"))
        }

        # -------------------------------------------------------------- 3. LibreOffice: Verzeichnis, Formate
        $base = Join-Path $work 'export'
        $profile = Join-Path $work 'libreoffice-profil'
        # Silbentrennung mit dem Trennmuster der Sprache (nur im eigenen Profil angemeldet); ohne („hyphenation“: false,
        # z. B. Finnisch – LibreOffice liefert kein freies Muster) Flattersatz ohne Trennung. Python bekommt dann ein
        # leeres Argument – in Windows PowerShell 5.1 käme "" gar nicht an, deshalb „-“.
        $pattern = '-'
        if ($cfg.hyphenation) {
            $pattern = Find-HyphenationPattern $cfg.language
            if (-not $pattern) { throw "Kein Trennmuster für $($cfg.language). Zuerst scripts\Install-HandbuchWoerterbuecher.ps1 ausführen – oder in sprache.json `"hyphenation`": false." }
            Write-Host "  Silbentrennung: $(Split-Path $pattern -Leaf)"
        }
        & $python (Join-Path $PSScriptRoot 'Handbuch-Export.py') $sofficeExe $profile $raw $base $title $cfg.language $pattern
        if ($LASTEXITCODE) { throw "LibreOffice-Export ist fehlgeschlagen (Code $LASTEXITCODE)." }
        Test-ManualOutput $lang $cfg $base
        $pdf = Join-Path $OutputDirectory "Isolarium-Manual-$lang.pdf"
        Copy-Item "$base.pdf" $pdf -Force
        foreach ($ext in 'docx', 'odt') { Copy-Item "$base.$ext" (Join-Path $editable "Isolarium-Manual-$Version-$lang.$ext") -Force }
        foreach ($f in @(Get-Item $pdf) + @(Get-ChildItem $editable -Filter "Isolarium-Manual-$Version-$lang.*")) {
            Write-Host ("  {0} ({1:N0} KB)" -f $f.Name, ($f.Length / 1KB))
        }
    }
    finally {
        if (-not $KeepWork) { Remove-Item $work -Recurse -Force -ErrorAction SilentlyContinue }
    }
}

foreach ($lang in $Language) {
    Remove-Item (Join-Path $OutputDirectory "Isolarium-Manual-$lang.pdf") -ErrorAction SilentlyContinue
    Remove-Item (Join-Path $editable "Isolarium-Manual-*-$lang.*") -ErrorAction SilentlyContinue
}
foreach ($lang in $Language) { Build-Manual $lang }

# .docx und .odt aller Sprachen dieses Laufs in einer ZIP (ein Anhang am Release statt zwei je Sprache)
$zip = Join-Path $OutputDirectory "Isolarium-Manual-$Version-docx-odt.zip"
Remove-Item $zip -ErrorAction SilentlyContinue
$archive = [IO.Compression.ZipFile]::Open($zip, 'Create')
try {
    foreach ($f in Get-ChildItem $editable -Filter "Isolarium-Manual-$Version-*" | Sort-Object Name) {
        [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, $f.FullName, $f.Name, 'Optimal') | Out-Null
    }
} finally { $archive.Dispose() }
Write-Host ("  {0} ({1:N0} KB)" -f (Split-Path $zip -Leaf), ((Get-Item $zip).Length / 1KB))
