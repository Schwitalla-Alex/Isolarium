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
local rtl = false
local italic = true
local notice = nil
local notice_en = nil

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
  local prefix = pandoc.RawInline("openxml",
    '<w:r><w:t xml:space="preserve">' .. escape(label) .. ' </w:t></w:r>' ..
    '<w:fldSimple w:instr=" SEQ Figure \\* ARABIC "><w:r><w:t>' .. count .. '</w:t></w:r></w:fldSimple>' ..
    '<w:r><w:t xml:space="preserve">' .. escape(separator) .. '</w:t></w:r>')
  blocks[1].content:insert(1, prefix)
  return fig
end

-- Umbrüche (nur für die PDF – Handbuch-Export.py entfernt beide Zeichen vor dem Speichern von .docx und .odt, damit
-- kopierte Pfade dort sauber sind; in der PDF zeichnet LibreOffice sie nicht, beim Kopieren kommen sie nicht mit):
-- Ein Pfad wie `C:\Tools\Isolarium` oder `%LOCALAPPDATA%\Isolarium` darf nur nach einem „\“ umbrechen,
-- nicht nach „C:“ oder „%LOCALAPPDATA%“. Dafür steht zwischen allen Zeichen ein WORD JOINER (kein Umbruch) und nach
-- jedem „\“ ein ZERO WIDTH SPACE (Umbruchstelle). Ebenso bricht „Hyper-V“ nie am Bindestrich um. Die Schriften haben
-- keinen geschützten Bindestrich (U+2011); der WORD JOINER braucht kein Zeichen in der Schrift.
local WJ = utf8.char(0x2060)
local ZWSP = utf8.char(0x200B)

local function keep_path(text)
  local out = {}
  for _, c in utf8.codes(text) do
    local ch = utf8.char(c)
    if #out > 0 and out[#out] ~= ZWSP then
      out[#out + 1] = WJ
    end
    out[#out + 1] = ch
    -- In Handbüchern rechts nach links nie umbrechen: ein auf zwei Zeilen verteilter Pfad steht dort in
    -- vertauschter Reihenfolge da (erst „Isolarium“, dann „C:\Tools\“). Die Pfade sind kurz genug für eine Zeile.
    if ch == "\\" and not rtl then
      out[#out + 1] = ZWSP
    end
  end
  return table.concat(out)
end

-- Schreibrichtung: In einem Absatz rechts nach links stünde ein Pfad wie `%LOCALAPPDATA%\Isolarium` als
-- „Isolarium\%LOCALAPPDATA%“, weil „%“ am Anfang ein neutrales Zeichen ist. Eine LEFT-TO-RIGHT MARK (U+200E) direkt
-- vor bzw. hinter dem Code – außerhalb der Codeformatierung, nicht im Code selbst – bindet solche Zeichen an den Code.
-- Nur wo nötig: wenn der Code mit einem Zeichen ohne eigene Richtung beginnt bzw. endet (kein lateinischer Buchstabe).
local LRM = utf8.char(0x200E)

local function strong_ltr(ch)
  -- nur ASCII-Buchstaben: %a hängt von der Locale ab und hielt das erste Byte von „…“ (0xE2) für einen Buchstaben
  return ch:match("^[A-Za-z]$") ~= nil
end

function Code(code)
  local text = code.text
  if text:find("\\", 1, true) or text:find("^%%") then
    code.text = keep_path(text)
  elseif text:find("-", 1, true) then
    -- „THIRD-PARTY-NOTICES.md“, „Get-FileHash“: nicht am Bindestrich umbrechen – manche Programme lassen beim
    -- Kopieren über das Zeilenende den Bindestrich weg (Silbentrennung).
    code.text = text:gsub("%-", WJ .. "-" .. WJ):gsub(WJ .. WJ, WJ)
  end
  if not rtl then
    return code
  end
  local result = { code }
  local first = text:sub(1, 1)
  local last = text:sub(-1)
  if not strong_ltr(first) then
    table.insert(result, 1, pandoc.Str(LRM))
  end
  if not strong_ltr(last) then
    table.insert(result, pandoc.Str(LRM))
  end
  return result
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
      doc.blocks:insert(i + 1, pandoc.Div(blocks(notice), { ["custom-style"] = "Block Text" }))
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
local RLM = utf8.char(0x200F)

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

function Str(str)
  if rtl then
    str.text = mark_latin_edges(str.text)
  end
  if str.text:find("Hyper-V", 1, true) then
    str.text = str.text:gsub("Hyper%-V", "Hyper" .. WJ .. "-" .. WJ .. "V")
  end
  return symbols(str) or str
end

-- Nach einer Tabelle 6 pt Abstand (leerer, niedriger Absatz): Sonst klebt der folgende Absatz am unteren Tabellenrand.
function Table(tbl)
  return { tbl, pandoc.RawBlock("openxml",
    '<w:p><w:pPr><w:spacing w:before="0" w:after="0" w:line="120" w:lineRule="exact"/></w:pPr></w:p>') }
end

-- Zuerst die Metadaten lesen, dann die Abbildungen, Umbrüche, Tabellen und Hinweise
return { { Meta = Meta }, { Figure = Figure, Code = Code, Str = Str, Span = Span, Emph = Emph, Table = Table },
  { Pandoc = add_notice } }
