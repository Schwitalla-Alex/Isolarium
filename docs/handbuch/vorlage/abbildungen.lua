-- Teil von scripts\New-Handbuch.ps1: nummeriert die Bildunterschriften („Abbildung 1: …“, „Figure 1: …“).
-- Das Wort kommt aus sprache.json (Metadaten „figure-label“). Die Nummer steht als Feld SEQ in der .docx;
-- LibreOffice aktualisiert es beim Export, die vorab gesetzte Nummer stimmt aber schon.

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

-- Zuerst die Metadaten lesen, dann die Abbildungen
return { { Meta = Meta }, { Figure = Figure } }
