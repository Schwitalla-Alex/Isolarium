-- Teil von scripts\New-Handbuch.ps1: nummeriert die Bildunterschriften („Abbildung 1: …“, „Figure 1: …“),
-- verhindert Umbrüche in Pfaden und in „Hyper-V“, setzt Abstand nach Tabellen, hält Code in Texten mit Schreibrichtung
-- rechts nach links links nach rechts, setzt Sprachnamen und Symbole in die passende Schrift, lässt Kursivschrift weg,
-- wo die Sprache keine hat, und setzt den Hinweis „maschinell übersetzt“ an den Anfang des ersten Kapitels.
-- Angaben aus sprache.json kommen als Metadaten: „figure-label“, „dir“, „italic“, „machine-notice“.
-- Die Nummer steht als Feld SEQ in der .docx; LibreOffice aktualisiert es beim Export, die vorab gesetzte Nummer stimmt aber schon.

local label = "Figure"
-- Trenner nach der Nummer: „:“ mit Leerzeichen, im Chinesischen vollbreit „：“ ohne Leerzeichen (sprache.json)
local separator = ": "
local count = 0
-- Nummer vor dem Wort („1. ábra:“, sprache.json „figureNumberFirst“)
local number_first = false
local rtl = false
local italic = true
local notice = nil
local notice_en = nil
-- Französische Leerzeichen (read_typography, sprache.json „frenchSpacing“); auch für die Bildunterschrift
local french_spacing = false

local function escape(s)
  return (s:gsub("&", "&amp;"):gsub("<", "&lt;"):gsub(">", "&gt;"))
end

function Meta(meta)
  if meta["figure-separator"] then
    local s = pandoc.utils.stringify(meta["figure-separator"])
    separator = s:match("^%p$") and (s .. " ") or s
  end
  if meta["figure-label"] then
    label = pandoc.utils.stringify(meta["figure-label"])
  end
  number_first = meta["figure-number-first"] ~= nil and pandoc.utils.stringify(meta["figure-number-first"]) == "true"
  rtl = meta["handbook-dir"] ~= nil and pandoc.utils.stringify(meta["handbook-dir"]) == "rtl"
  italic = meta["italic"] == nil or pandoc.utils.stringify(meta["italic"]) ~= "false"
  notice = meta["machine-notice"]
  notice_en = meta["machine-notice-en"]
end

function Figure(fig)
  local blocks = fig.caption.long
  if #blocks == 0 or blocks[1].t ~= "Plain" and blocks[1].t ~= "Para" then
    return nil
  end
  count = count + 1
  -- Französisch: „Figure 1 : …“ – dieselbe Regel wie im Text (schmales geschütztes Leerzeichen vor „:“)
  local separator = separator
  if french_spacing and separator:find("^[;:!?]") then
    separator = utf8.char(0x202F) .. separator
  end
  local number = '<w:fldSimple w:instr=" SEQ Figure \\* ARABIC "><w:r><w:t>' .. count .. '</w:t></w:r></w:fldSimple>'
  local prefix
  if number_first then
    -- Ungarisch: „1. ábra: …“ (Nummer mit Punkt vor dem Wort)
    prefix = pandoc.RawInline("openxml", number ..
      '<w:r><w:t xml:space="preserve">. ' .. escape(label) .. escape(separator) .. '</w:t></w:r>')
  else
    prefix = pandoc.RawInline("openxml",
      '<w:r><w:t xml:space="preserve">' .. escape(label) .. ' </w:t></w:r>' .. number ..
      '<w:r><w:t xml:space="preserve">' .. escape(separator) .. '</w:t></w:r>')
  end
  blocks[1].content:insert(1, prefix)
  return fig
end

-- Umbrüche (nur für die PDF – Handbuch-Export.py entfernt das Zeichen vor dem Speichern von .docx und .odt, damit
-- kopierte Pfade dort sauber sind; in der PDF zeichnet LibreOffice es nicht, beim Kopieren kommt es nicht mit):
-- Code im Text bricht nie um – weder in Pfaden („C:“ / „Tools\…“) noch an Bindestrich oder „<“, nur am Leerzeichen
-- (polnisch stand „Isolarium-<“ / „Version>-Setup.exe“ auf zwei Zeilen). Dafür steht zwischen allen Zeichen ein
-- WORD JOINER. Die längste Codestelle im Text hat gut 30 Zeichen und passt in jede Zeile; das Skript prüft, dass
-- jede Codestelle in der PDF auf einer Zeile steht. Ebenso bricht „Hyper-V“ nie am Bindestrich um. Die Schriften haben
-- keinen geschützten Bindestrich (U+2011); der WORD JOINER braucht kein Zeichen in der Schrift.
local WJ = utf8.char(0x2060)

local function keep_together(text)
  local out = {}
  for _, c in utf8.codes(text) do
    if #out > 0 then
      out[#out + 1] = WJ
    end
    out[#out + 1] = utf8.char(c)
  end
  return table.concat(out)
end

-- Schreibrichtung: In einem Absatz rechts nach links stünde ein Pfad wie `%LOCALAPPDATA%\Isolarium` als
-- „Isolarium\%LOCALAPPDATA%“, weil „%“ am Anfang ein neutrales Zeichen ist. Eine LEFT-TO-RIGHT MARK (U+200E) direkt
-- vor bzw. hinter dem Code reichte nicht immer (siehe Code); jetzt isoliert. LRM braucht weiter mark_latin_edges.
local LRM = utf8.char(0x200E)
local RLM = utf8.char(0x200F)

function Code(code)
  code.text = keep_together(code.text)
  if not rtl then
    return code
  end
  -- Jeden Code einfassen: LEFT-TO-RIGHT MARK davor und dahinter bindet „.vdi“ oder „%TEMP%\…“ an den Code
  -- (vorher stand „.vdi“ als „vdi.“ da). Die RIGHT-TO-LEFT MARK danach gibt Komma und Leerzeichen bis zum nächsten
  -- Code dem arabischen Satz zurück – sonst verschmolz eine Liste „`.vhdx`، `.vhd`، …“ zu einer Folge links nach
  -- rechts und stand verkehrt herum. Echte Isolate (LRI/PDI) landen im Textauszug der PDF (Kopieren); die Marken
  -- lässt LibreOffice dort weg. Alles außerhalb der Codeformatierung.
  return { pandoc.Str(LRM), code, pandoc.Str(LRM .. RLM) }
end

-- Sprachnamen in fremder Schrift ([日本語]{lang=ja}) und Symbole wie ❤, die Arial nicht hat: eigene
-- Zeichenvorlage mit passender Schrift (styles.xml), sonst sucht LibreOffice eine Ersatzschrift.
function Span(span)
  local lang = span.attributes["lang"]
  if lang == "ja" then
    span.attributes["custom-style"] = "Lang ja"
    return span
  elseif lang == "zh" then
    span.attributes["custom-style"] = "Lang zh"
    return span
  end
end

local SYMBOLS = { [utf8.char(0x2764)] = true }

local function symbols(str)
  local parts = {}
  local buffer = {}
  local found = false
  for _, c in utf8.codes(str.text) do
    local ch = utf8.char(c)
    if SYMBOLS[ch] then
      found = true
      if #buffer > 0 then
        parts[#parts + 1] = pandoc.Str(table.concat(buffer))
        buffer = {}
      end
      parts[#parts + 1] = pandoc.Span({ pandoc.Str(ch) }, { ["custom-style"] = "Symbol Char" })
    else
      buffer[#buffer + 1] = ch
    end
  end
  if not found then
    return nil
  end
  if #buffer > 0 then
    parts[#parts + 1] = pandoc.Str(table.concat(buffer))
  end
  return parts
end

-- Chinesisch und Japanisch: keine Kursivschrift (die Schriften haben keine echten Kursivschnitte, LibreOffice würde
-- die Zeichen nur schräg stellen). Die Hervorhebung bleibt als normaler Text.
function Emph(emph)
  if not italic then
    return emph.content
  end
end

-- Hinweis „maschinell übersetzt“ direkt nach der Überschrift des ersten Kapitels
local function add_notice(doc)
  if notice == nil then
    return nil
  end
  for i, block in ipairs(doc.blocks) do
    if block.t == "Header" and block.level == 1 then
      local function blocks(value)
        if pandoc.utils.type(value) == "Inlines" then
          return { pandoc.Para(value) }
        end
        return value
      end
      -- Ein Kasten wie „> **Hinweis:**“; der englische Absatz links nach rechts (auch in Handbüchern rechts nach links)
      -- Typografie der Sprache auch hier (der Hinweis kommt aus sprache.json, nicht aus den Kapiteln)
      doc.blocks:insert(i + 1, pandoc.Div(blocks(notice), { ["custom-style"] = "Block Text" }):walk({ Inlines = Inlines }))
      if notice_en ~= nil then
        doc.blocks:insert(i + 2, pandoc.Div(blocks(notice_en), { ["custom-style"] = "Block Text Ltr" }))
      end
      return doc
    end
  end
  return nil
end

-- Lateinische Wörter mit Satzzeichen am Rand in Text rechts nach links (wie RtlLatinRuns der App): „TEST-“ stünde
-- sonst als „-TEST“ da, „.NET“ als „NET.“, „Hyper-V»“ im Inhaltsverzeichnis mit der Klammer auf der falschen Seite. Eine LEFT-TO-RIGHT
-- MARK hinter einem Zeichen, das zum lateinischen Wort gehört (- / \ + #), eine RIGHT-TO-LEFT MARK hinter einer
-- schließenden Klammer oder einem Anführungszeichen des arabischen Satzes. Nur Fließtext, nie Code.
local function mark_latin_edges(text)
  if not text:find("[A-Za-z]") then
    return text
  end
  text = text:gsub("^([%.%%%-/\\#]+[A-Za-z])", LRM .. "%1")
  text = text:gsub("([A-Za-z0-9][%-/\\+#]+)$", "%1" .. LRM)
  text = text:gsub("([A-Za-z0-9])(" .. utf8.char(0x00BB) .. ")", "%1%2" .. RLM)
  text = text:gsub("([A-Za-z0-9])(%))", "%1%2" .. RLM)
  return text
end

-- Produktnamen mit Ziffer oder Großbuchstaben im Wort (Disk2vhd, VirtualBox, PowerShell) nicht trennen: Die
-- Silbentrennung machte aus „Disk2vhd“ „Dis-k2vhd“. Zeichenvorlage „No Hyphenation“ (Handbuch-Export.py schaltet dort
-- die Trennung ab).
-- Nur ASCII-Klassen: %a/%l/%u hängen unter Windows von der Codepage ab und hielten Bytes von „ż“ für Buchstaben
-- bzw. Großbuchstaben („zależności“ galt als Produktname).
local function no_hyphenation(text)
  return text:find("[A-Za-z][0-9]") or text:find("[0-9][A-Za-z]") or text:find("[a-z][A-Z]")
end

function Str(str)
  if rtl then
    str.text = mark_latin_edges(str.text)
  end
  if str.text:find("Hyper-V", 1, true) then
    str.text = str.text:gsub("Hyper%-V", "Hyper" .. WJ .. "-" .. WJ .. "V")
  end
  local result = symbols(str)
  if result then
    return result
  end
  if no_hyphenation(str.text) then
    return pandoc.Span({ str }, { ["custom-style"] = "No Hyphenation" })
  end
  return str
end

-- Typografie der Sprache (sprache.json): „french-spacing“ – schmales geschütztes Leerzeichen (U+202F) vor ; : ! ? %
-- und » sowie nach « (Französisch); „nbsp-after“ – Buchstaben, die als Wort allein nicht am Zeilenende stehen dürfen
-- (Tschechisch, Slowakisch, Polnisch: v, z, a, i, w …), geschütztes Leerzeichen (U+00A0) dahinter. Die Quellen
-- schreiben normale Leerzeichen; so bleiben sie frei von unsichtbaren Zeichen und lesbar.
local NNBSP = utf8.char(0x202F)
local NBSP = utf8.char(0x00A0)
local nbsp_after = {}

local function is_space(el)
  return el ~= nil and (el.t == "Space" or el.t == "SoftBreak")
end

local function first_text(el)
  if el == nil then
    return nil
  end
  if el.t == "Str" then
    return el.text
  end
  if el.content ~= nil and pandoc.utils.type(el.content) == "Inlines" and #el.content > 0 then
    return first_text(el.content[1])
  end
  return nil
end

local function last_text(el)
  if el == nil then
    return nil
  end
  if el.t == "Str" then
    return el.text
  end
  if el.content ~= nil and pandoc.utils.type(el.content) == "Inlines" and #el.content > 0 then
    return last_text(el.content[#el.content])
  end
  return nil
end

local GUILLEMET_OPEN = utf8.char(0x00AB)
local GUILLEMET_CLOSE = utf8.char(0x00BB)

local function single_letter(text)
  if text == nil then
    return false
  end
  -- ein Buchstabe, davor höchstens Satzzeichen wie „(“ oder „„“
  local letter = text:match("^[^%w]*(%a)$")
  return letter ~= nil and nbsp_after[letter] == true
end

-- Buchstabe? Nur nach Codepunkten (ASCII, Lateinisch mit Akzenten, Griechisch, Kyrillisch, Arabisch) – %a hängt unter
-- Windows von der Codepage ab.
local function is_letter(cp)
  return (cp >= 0x41 and cp <= 0x5A) or (cp >= 0x61 and cp <= 0x7A) or (cp >= 0xC0 and cp <= 0x24F and cp ~= 0xD7 and cp ~= 0xF7)
    or (cp >= 0x370 and cp <= 0x52F) or (cp >= 0x620 and cp <= 0x64A) or (cp >= 0x66E and cp <= 0x6D3)
end

local function has_letter(text)
  for _, c in utf8.codes(text) do
    if is_letter(c) then
      return true
    end
  end
  return false
end

-- Zahl und Einheit nie getrennt („4 GB“, „64 Go“, „512 МБ“): geschütztes Leerzeichen dazwischen, in allen Sprachen.
-- Die Einheiten aller Sprachen (wie Windows sie schreibt, siehe ByteUnits in Isolarium.Core); vorne Satzzeichen wie „(“
-- erlaubt, hinten Satzzeichen wie „,“ oder „)“.
local UNITS = { "KB", "kB", "MB", "GB", "TB", "Ko", "Mo", "Go", "To", "kt", "Mt", "Gt", "Tt",
  "КБ", "МБ", "ГБ", "ТБ", "Кб", "Мб", "Гб", "Тб", "ميغابايت", "غيغابايت", "تيرابايت" }

local function is_number(text)
  if text == nil then
    return false
  end
  local prefix = text:match("^(.-)%d[%d.,]*$")
  return prefix ~= nil and not has_letter(prefix) and not prefix:find("%d")
end

local function is_unit(text)
  if text == nil then
    return false
  end
  for _, u in ipairs(UNITS) do
    if text:sub(1, #u) == u then
      local rest = text:sub(#u + 1)
      if rest == "" then
        return true
      end
      local first = utf8.codepoint(rest, 1)
      if not is_letter(first) and not (first >= 0x30 and first <= 0x39) then
        return true
      end
    end
  end
  return false
end

function Inlines(inlines)
  for i = 2, #inlines - 1 do
    if is_space(inlines[i]) then
      local before = last_text(inlines[i - 1])
      local after = first_text(inlines[i + 1])
      local replace = nil
      if french_spacing and ((after and (after:find("^[;:!?%%]") or after:sub(1, #GUILLEMET_CLOSE) == GUILLEMET_CLOSE))
          or (before and before:sub(-#GUILLEMET_OPEN) == GUILLEMET_OPEN)) then
        replace = NNBSP
      elseif single_letter(before) or (is_number(before) and is_unit(after)) then
        replace = NBSP
      end
      if replace then
        inlines[i] = pandoc.Str(replace)
      end
    end
  end
  return inlines
end

local function read_typography(meta)
  french_spacing = meta["french-spacing"] ~= nil and pandoc.utils.stringify(meta["french-spacing"]) == "true"
  if meta["nbsp-after"] then
    for _, c in utf8.codes(pandoc.utils.stringify(meta["nbsp-after"])) do
      nbsp_after[utf8.char(c)] = true
    end
  end
end

-- Nach einer Tabelle 6 pt Abstand (leerer, niedriger Absatz): Sonst klebt der folgende Absatz am unteren Tabellenrand.
function Table(tbl)
  return { tbl, pandoc.RawBlock("openxml",
    '<w:p><w:pPr><w:spacing w:before="0" w:after="0" w:line="120" w:lineRule="exact"/></w:pPr></w:p>') }
end

-- Zuerst die Metadaten lesen, dann Typografie (vor Str, das Wörter in Spans legt), Abbildungen, Umbrüche, Tabellen
-- und Hinweise
return { { Meta = function(meta) Meta(meta); read_typography(meta) end }, { Inlines = Inlines },
  { Figure = Figure, Code = Code, Str = Str, Span = Span, Emph = Emph, Table = Table },
  { Pandoc = add_notice } }
