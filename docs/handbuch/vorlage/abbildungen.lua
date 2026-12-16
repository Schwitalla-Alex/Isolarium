-- Teil von scripts\New-Handbuch.ps1: nummeriert die Bildunterschriften („Abbildung 1: …“, „Figure 1: …“),
-- verhindert Umbrüche in Pfaden und in „Hyper-V“ und setzt Abstand nach Tabellen (unten).
-- Das Wort „Abbildung“ kommt aus sprache.json (Metadaten „figure-label“).
-- Die Nummer steht als Feld SEQ in der .docx; LibreOffice aktualisiert es beim Export, die vorab gesetzte Nummer stimmt aber schon.

local label = "Figure"
local count = 0

local function escape(s)
  return (s:gsub("&", "&amp;"):gsub("<", "&lt;"):gsub(">", "&gt;"))
end

function Meta(meta)
  if meta["figure-label"] then
    label = pandoc.utils.stringify(meta["figure-label"])
  end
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
    '<w:r><w:t xml:space="preserve">: </w:t></w:r>')
  blocks[1].content:insert(1, prefix)
  return fig
end

-- Umbrüche: Ein Pfad wie `C:\Tools\Isolarium` oder `%LOCALAPPDATA%\Isolarium` darf nur nach einem „\“ umbrechen,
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
    if ch == "\\" then
      out[#out + 1] = ZWSP
    end
  end
  return table.concat(out)
end

function Code(code)
  if code.text:find("\\", 1, true) or code.text:find("^%%") then
    code.text = keep_path(code.text)
    return code
  end
end

function Str(str)
  if str.text:find("Hyper-V", 1, true) then
    str.text = str.text:gsub("Hyper%-V", "Hyper" .. WJ .. "-" .. WJ .. "V")
    return str
  end
end

-- Nach einer Tabelle 6 pt Abstand (leerer, niedriger Absatz): Sonst klebt der folgende Absatz am unteren Tabellenrand.
function Table(tbl)
  return { tbl, pandoc.RawBlock("openxml",
    '<w:p><w:pPr><w:spacing w:before="0" w:after="0" w:line="120" w:lineRule="exact"/></w:pPr></w:p>') }
end

-- Zuerst die Metadaten lesen, dann die Abbildungen, Umbrüche und Tabellen
return { { Meta = Meta }, { Figure = Figure, Code = Code, Str = Str, Table = Table } }
