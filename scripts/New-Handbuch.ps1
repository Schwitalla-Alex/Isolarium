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
    [switch]$CheckOnly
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
                     'contents', 'contentsPlaceholder', 'page', 'figure') {
        if (-not $cfg.$key) { throw "docs\handbuch\$lang\sprache.json: '$key' fehlt." }
    }
    $cfg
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
        foreach ($n in $names) {
            $c = Read-Chapter (Join-Path $dir $n)
            $anchors += $c.Anchors; $links += $c.Links
            foreach ($img in $c.Images) {
                $images += Split-Path $img -Leaf
                if (-not (Test-Path (Join-Path $dir $img))) { $problems.Add("${lang}\${n}: Bild $img fehlt.") }
            }
        }
        foreach ($l in $links | Sort-Object -Unique | Where-Object { $_ -notin $anchors }) { $problems.Add("${lang}: Verweis #$l hat kein Ziel (keine passende Überschrift).") }
        $images = @($images | Sort-Object -Unique)
        if ($null -eq $referenceImages) { $referenceImages = $images }
        else {
            foreach ($i in $referenceImages | Where-Object { $_ -notin $images }) { $problems.Add("${lang}: Bild $i fehlt (im deutschen Handbuch verwendet).") }
            foreach ($i in $images | Where-Object { $_ -notin $referenceImages }) { $problems.Add("${lang}: Bild $i gibt es im deutschen Handbuch nicht.") }
        }
        Read-LanguageSettings $lang | Out-Null
    }
    if ($problems.Count) { throw "Prüfung des Handbuchs fehlgeschlagen:`n - " + ($problems -join "`n - ") }
    Write-Host "Prüfung: $($languages -join ', ') – $($reference.Count) Kapitel, $($referenceImages.Count) Bilder, Verweise in Ordnung."
}

Test-HandbookStructure $Language
if ($CheckOnly) { return }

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

# ------------------------------------------------------------------ 1.–3. je Sprache

function Build-Manual([string]$lang) {
    $cfg = Read-LanguageSettings $lang
    $culture = [Globalization.CultureInfo]::GetCultureInfo($cfg.language)
    $dateText = $Date.ToString($cfg.dateFormat, $culture)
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
        [IO.File]::WriteAllText((Join-Path $refDir 'word\styles.xml'), $styles.Replace('{{SPRACHE}}', $cfg.language), $utf8)
        $footer = [IO.File]::ReadAllText((Join-Path $book 'vorlage\footer.xml'), [Text.Encoding]::UTF8)
        $footer = $footer.Replace('{{TITEL}}', [Security.SecurityElement]::Escape($title)).Replace('{{SEITE}}', [Security.SecurityElement]::Escape($cfg.page))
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
        & $pandocExe $coverFile @chapters -f markdown-smart -t docx -o $raw --reference-doc $reference --number-sections `
            --resource-path (Join-Path $book $lang) --lua-filter (Join-Path $book 'vorlage\abbildungen.lua') `
            -M "lang=$($cfg.language)" -M "dir=$($cfg.direction)" -M "figure-label=$($cfg.figure)" --fail-if-warnings
        if ($LASTEXITCODE) { throw "pandoc ist fehlgeschlagen (Code $LASTEXITCODE)." }

        # -------------------------------------------------------------- 3. LibreOffice: Verzeichnis, Formate
        $base = Join-Path $work 'export'
        $profile = Join-Path $work 'libreoffice-profil'
        & $python (Join-Path $PSScriptRoot 'Handbuch-Export.py') $sofficeExe $profile $raw $base $title $cfg.language
        if ($LASTEXITCODE) { throw "LibreOffice-Export ist fehlgeschlagen (Code $LASTEXITCODE)." }
        $pdf = Join-Path $OutputDirectory "Isolarium-Manual-$lang.pdf"
        Copy-Item "$base.pdf" $pdf -Force
        foreach ($ext in 'docx', 'odt') { Copy-Item "$base.$ext" (Join-Path $editable "Isolarium-Manual-$Version-$lang.$ext") -Force }
        foreach ($f in @(Get-Item $pdf) + @(Get-ChildItem $editable -Filter "Isolarium-Manual-$Version-$lang.*")) {
            Write-Host ("  {0} ({1:N0} KB)" -f $f.Name, ($f.Length / 1KB))
        }
    }
    finally {
        Remove-Item $work -Recurse -Force -ErrorAction SilentlyContinue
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
