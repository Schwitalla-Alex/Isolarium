<#
.SYNOPSIS
    Erzeugt das Benutzerhandbuch als .docx, .odt und .pdf.

.DESCRIPTION
    Quellen: docs\handbuch\de\*.md (Text), docs\handbuch\images\*.png (Bilder, siehe scripts\New-HandbuchBilder.ps1)
    und docs\handbuch\vorlage\ (Formatvorlagen und Fußzeile).

    1. Vorlage: Standardvorlage von pandoc mit eigenen Formatvorlagen (styles.xml), A4, Fußzeile mit Seitenzahl ab
       Seite 2.
    2. pandoc: Titelblatt (Symbol, Titel, Version, Datum), Feld für das Inhaltsverzeichnis, alle Kapitel → .docx.
    3. LibreOffice (unsichtbar, eigenes Profil, mit seinem eigenen Python): füllt Inhaltsverzeichnis und Seitenzahlen
       und speichert Isolarium-Handbuch-<Version>-de.docx, .odt und .pdf.

    Braucht pandoc (winget install JohnMacFarlane.Pandoc) und LibreOffice. Die Version stammt aus
    Directory.Build.props. Ausgabe nach artifacts\handbuch (nicht im Repository; die Dateien hängt der
    Release-Workflow an das Release).

.EXAMPLE
    .\scripts\New-Handbuch.ps1
#>
[CmdletBinding()]
param(
    [string]$OutputDirectory,
    [string]$Version,
    # Datum auf dem Titelblatt (Vorgabe: heute)
    [datetime]$Date = (Get-Date),
    [string]$Pandoc,
    [string]$Soffice
)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$book = Join-Path $root 'docs\handbuch'
if (-not $OutputDirectory) { $OutputDirectory = Join-Path $root 'artifacts\handbuch' }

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
$german = [Globalization.CultureInfo]::GetCultureInfo('de-DE')
$dateText = $Date.ToString('d. MMMM yyyy', $german)
$title = "Isolarium $Version – Benutzerhandbuch"
Write-Host "Handbuch für Isolarium $Version ($dateText)"

$work = Join-Path ([IO.Path]::GetTempPath()) 'Isolarium-Handbuchbau'
if (Test-Path $work) { Remove-Item $work -Recurse -Force }
New-Item -ItemType Directory $work | Out-Null
New-Item -ItemType Directory -Force $OutputDirectory | Out-Null
# LibreOffice speichert nur unter absoluten Pfaden (file:-URL); „artifacts“ aus dem Workflow ist relativ.
$OutputDirectory = (Resolve-Path -LiteralPath $OutputDirectory).ProviderPath
$utf8 = [Text.UTF8Encoding]::new($false)

try {
    # ------------------------------------------------------------------ 1. Vorlage
    Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem
    $defaultRef = Join-Path $work 'standard.docx'
    & $pandocExe -o $defaultRef --print-default-data-file reference.docx
    if ($LASTEXITCODE) { throw 'pandoc: Standardvorlage nicht erzeugt.' }
    $refDir = Join-Path $work 'vorlage'
    [IO.Compression.ZipFile]::ExtractToDirectory($defaultRef, $refDir)

    Copy-Item (Join-Path $book 'vorlage\styles.xml') (Join-Path $refDir 'word\styles.xml') -Force
    $footer = [IO.File]::ReadAllText((Join-Path $book 'vorlage\footer.xml'), [Text.Encoding]::UTF8)
    $footer = $footer.Replace('{{TITEL}}', [Security.SecurityElement]::Escape($title))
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

    # ------------------------------------------------------------------ 2. Titelblatt und pandoc
    $icon = (Join-Path $root 'assets\icon\isolarium-256.png') -replace '\\', '/'
    $cover = @"
::: {custom-style="Cover Image"}
![Symbol von Isolarium]($icon){width=4.5cm}\
:::

::: {custom-style="Cover Title"}
Isolarium
:::

::: {custom-style="Cover Subtitle"}
Benutzerhandbuch
:::

::: {custom-style="Cover Info"}
Version $Version
:::

::: {custom-style="Cover Info"}
Stand: $dateText
:::

``````{=openxml}
<w:p><w:pPr><w:pStyle w:val="TOCHeading" /></w:pPr><w:r><w:t>Inhalt</w:t></w:r></w:p>
<w:p><w:r><w:fldChar w:fldCharType="begin" w:dirty="true" /></w:r><w:r><w:instrText xml:space="preserve"> TOC \o "1-2" \h \z \u </w:instrText></w:r><w:r><w:fldChar w:fldCharType="separate" /></w:r><w:r><w:t>Das Inhaltsverzeichnis wird beim Erzeugen gefüllt.</w:t></w:r><w:r><w:fldChar w:fldCharType="end" /></w:r></w:p>
``````
"@
    $coverFile = Join-Path $work '00-titelblatt.md'
    [IO.File]::WriteAllText($coverFile, $cover, $utf8)

    $chapters = Get-ChildItem (Join-Path $book 'de') -Filter '*.md' | Sort-Object Name | ForEach-Object FullName
    if (-not $chapters) { throw 'Keine Kapitel in docs\handbuch\de gefunden.' }
    $raw = Join-Path $work 'pandoc.docx'
    # markdown-smart: Anführungszeichen stehen schon typografisch im Text („…“) und bleiben so.
    & $pandocExe $coverFile @chapters -f markdown-smart -t docx -o $raw --reference-doc $reference --number-sections `
        --resource-path (Join-Path $book 'de') -M lang=de-DE --fail-if-warnings
    if ($LASTEXITCODE) { throw "pandoc ist fehlgeschlagen (Code $LASTEXITCODE)." }

    # ------------------------------------------------------------------ 3. LibreOffice: Verzeichnis, Formate
    $base = Join-Path $OutputDirectory "Isolarium-Handbuch-$Version-de"
    foreach ($ext in 'docx', 'odt', 'pdf') { Remove-Item "$base.$ext" -ErrorAction SilentlyContinue }
    $profile = Join-Path $work 'libreoffice-profil'
    & $python (Join-Path $PSScriptRoot 'Handbuch-Export.py') $sofficeExe $profile $raw $base $title
    if ($LASTEXITCODE) { throw "LibreOffice-Export ist fehlgeschlagen (Code $LASTEXITCODE)." }
    foreach ($ext in 'docx', 'odt', 'pdf') {
        if (-not (Test-Path "$base.$ext")) { throw "Nicht erzeugt: $base.$ext" }
        $f = Get-Item "$base.$ext"
        Write-Host ("  {0} ({1:N0} KB)" -f $f.Name, ($f.Length / 1KB))
    }
}
finally {
    Remove-Item $work -Recurse -Force -ErrorAction SilentlyContinue
}
