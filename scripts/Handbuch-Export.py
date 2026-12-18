# Teil von scripts\New-Handbuch.ps1 – läuft mit dem Python, das LibreOffice mitbringt (program\python.exe), nicht mit
# einem eigenen Python. Öffnet die von pandoc erzeugte .docx unsichtbar in LibreOffice, füllt Inhaltsverzeichnis und
# Felder (Seitenzahlen, Nummern der Abbildungen) und speichert .docx, .odt und .pdf.
#
# Aufruf: python.exe Handbuch-Export.py <soffice.exe> <Profilordner> <Quelle.docx> <Ziel ohne Endung> <Titel> <Sprache>
#        <Trennmuster>
#        (Sprache als BCP-47-Kennung wie in sprache.json, z. B. de-DE oder en-US; Trennmuster hyph_*.dic oder „-“ für
#        keine Silbentrennung)

import os
import subprocess
import sys
import time

import uno
from com.sun.star.beans import PropertyValue
from com.sun.star.connection import NoConnectException


def prop(name, value):
    p = PropertyValue()
    p.Name = name
    p.Value = value
    return p


def register_hyphenation(profile, language, pattern):
    """Meldet ein Trennmuster (hyph_*.dic aus Install-HandbuchWoerterbuecher.ps1) im eigenen Profil an – wie die
    dictionaries.xcu einer Wörterbuch-Erweiterung, aber ohne Installation in LibreOffice selbst."""
    user = os.path.join(profile, "user")
    os.makedirs(user, exist_ok=True)
    url = uno.systemPathToFileUrl(os.path.abspath(pattern))
    xml = (
        '<?xml version="1.0" encoding="UTF-8"?>\n'
        '<oor:items xmlns:oor="http://openoffice.org/2001/registry" xmlns:xs="http://www.w3.org/2001/XMLSchema" '
        'xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">\n'
        '<item oor:path="/org.openoffice.Office.Linguistic/ServiceManager/Dictionaries">'
        '<node oor:name="HyphDic_Isolarium_%(lang)s" oor:op="replace">'
        '<prop oor:name="Locations" oor:op="fuse"><value>%(url)s</value></prop>'
        '<prop oor:name="Format" oor:op="fuse"><value>DICT_HYPH</value></prop>'
        '<prop oor:name="Locales" oor:op="fuse"><value>%(lang)s</value></prop>'
        '</node></item>\n'
        '</oor:items>\n') % {"lang": language, "url": url}
    with open(os.path.join(user, "registrymodifications.xcu"), "w", encoding="utf-8") as f:
        f.write(xml)


# Absatzvorlagen ohne Silbentrennung: Überschriften, Titelblatt, Verzeichnis und Code (ein getrennter Befehl oder Pfad
# ließe sich nicht mehr kopieren). Namen wie LibreOffice sie beim Import der .docx vergibt (styles.xml).
NO_HYPHENATION = ("Heading", "Title", "Subtitle", "Cover", "Contents", "TOC", "Source Code", "Index")


def set_hyphenation(doc, enabled):
    paragraphs = doc.getStyleFamilies().getByName("ParagraphStyles")
    for i in range(paragraphs.getCount()):
        style = paragraphs.getByIndex(i)
        info = style.getPropertySetInfo()
        if not info.hasPropertyByName("ParaIsHyphenation"):
            continue
        names = (style.getName(), style.getPropertyValue("DisplayName"))
        on = enabled and not any(s.startswith(n) for s in names for n in NO_HYPHENATION)
        style.setPropertyValue("ParaIsHyphenation", on)
        if on:
            # höchstens zwei Trennungen hintereinander, mindestens drei Buchstaben vor und nach der Trennstelle
            style.setPropertyValue("ParaHyphenationMaxHyphens", 2)
            style.setPropertyValue("ParaHyphenationMaxLeadingChars", 3)
            style.setPropertyValue("ParaHyphenationMaxTrailingChars", 3)
    # Code im Fließtext und Produktnamen wie „Disk2vhd“ (abbildungen.lua: „No Hyphenation“) nie trennen
    characters = doc.getStyleFamilies().getByName("CharacterStyles")
    for name in ("Verbatim Char", "VerbatimChar", "No Hyphenation", "NoHyphenation"):
        if characters.hasByName(name):
            characters.getByName(name).setPropertyValue("CharNoHyphenation", True)


def main():
    soffice, profile, source, target, title, language = sys.argv[1:7]
    pattern = sys.argv[7] if len(sys.argv) > 7 and sys.argv[7] != "-" else ""
    if pattern:
        register_hyphenation(profile, language, pattern)
    pipe = "isolarium_handbuch_%d" % os.getpid()
    # Eigenes Profil: berührt die LibreOffice-Einstellungen des Benutzers nicht und stört kein offenes LibreOffice.
    office = subprocess.Popen([
        soffice, "-env:UserInstallation=" + uno.systemPathToFileUrl(profile),
        "--headless", "--invisible", "--nologo", "--norestore", "--nodefault", "--nolockcheck",
        "--accept=pipe,name=%s;urp;StarOffice.ComponentContext" % pipe,
    ])
    try:
        local = uno.getComponentContext()
        resolver = local.ServiceManager.createInstanceWithContext("com.sun.star.bridge.UnoUrlResolver", local)
        ctx = None
        for _ in range(240):  # der erste Start mit neuem Profil dauert
            try:
                ctx = resolver.resolve("uno:pipe,name=%s;urp;StarOffice.ComponentContext" % pipe)
                break
            except NoConnectException:
                if office.poll() is not None:
                    raise RuntimeError("LibreOffice wurde unerwartet beendet (Code %s)." % office.returncode)
                time.sleep(0.5)
        if ctx is None:
            raise RuntimeError("Keine Verbindung zu LibreOffice.")

        desktop = ctx.ServiceManager.createInstanceWithContext("com.sun.star.frame.Desktop", ctx)
        doc = desktop.loadComponentFromURL(uno.systemPathToFileUrl(source), "_blank", 0, (prop("Hidden", True),))
        if doc is None:
            raise RuntimeError("LibreOffice konnte %s nicht öffnen." % source)

        # Kein automatischer Abstand zwischen ostasiatischem und lateinischem Text (Absatzvorlagen; das w:autoSpaceDE der
        # .docx übernimmt LibreOffice nicht): Die Texte setzen das halbbreite Leerzeichen selbst (Microsoft-Regel), sonst
        # stünde es doppelt da und das Datum hieße „2026 年 12 月 18 日“.
        styles = doc.getStyleFamilies().getByName("ParagraphStyles")
        for i in range(styles.getCount()):
            style = styles.getByIndex(i)
            if style.getPropertySetInfo().hasPropertyByName("ParaIsCharacterDistance"):
                style.setPropertyValue("ParaIsCharacterDistance", False)

        # Silbentrennung nur, wenn ein Trennmuster angemeldet ist (sprache.json „hyphenation“); sonst ausdrücklich aus
        # (Flattersatz ohne Trennung, z. B. Finnisch).
        set_hyphenation(doc, bool(pattern))

        # Verzeichnis und Seitenzahlen: zweimal, weil das gefüllte Verzeichnis die Seiten danach verschieben kann.
        indexes = doc.getDocumentIndexes()
        if indexes.getCount() == 0:
            raise RuntimeError("Kein Inhaltsverzeichnis im Dokument gefunden.")

        def update():
            for _ in range(2):
                for i in range(indexes.getCount()):
                    indexes.getByIndex(i).update()
                doc.getTextFields().refresh()

        update()

        props = doc.getDocumentProperties()
        props.Title = title
        parts = language.split("-")
        props.Language = uno.createUnoStruct("com.sun.star.lang.Locale", parts[0], parts[1] if len(parts) > 1 else "", "")

        # Alternativtext der Bilder ohne Umbruchhilfen (Bildschirmleser, .docx, .odt) – abbildungen.lua setzt sie in
        # „Hyper-V“ auch dort ein.
        graphics = doc.getGraphicObjects()
        for i in range(graphics.getCount()):
            g = graphics.getByIndex(i)
            for name in ("Description", "Title"):
                value = g.getPropertyValue(name)
                if value and ("\u2060" in value or "\u200b" in value):
                    g.setPropertyValue(name, value.replace("\u2060", "").replace("\u200b", ""))

        pdf_options = (
            prop("UseTaggedPDF", True),        # barrierearm: Struktur für Bildschirmleser
            prop("ExportBookmarks", True),     # Kapitel als Lesezeichen
            prop("ExportNotes", False),
            prop("UseLosslessCompression", True),
            prop("ReduceImageResolution", False),
            prop("PDFUACompliance", False),
        )
        doc.storeToURL(uno.systemPathToFileUrl(target + ".pdf"),
                       (prop("FilterName", "writer_pdf_Export"), prop("FilterData", pdf_options)))

        # Umbruchhilfen nur für die PDF: WORD JOINER und ZERO WIDTH SPACE aus abbildungen.lua zeichnet LibreOffice nicht,
        # in der PDF kommen sie beim Kopieren nicht mit. In .docx und .odt wären sie echte Zeichen – ein kopierter Pfad
        # mit einem unsichtbaren Zeichen nach „C:\“ funktioniert dann nicht. Deshalb vor dem Speichern der bearbeitbaren Fassungen entfernen.
        for invisible in ("\u2060", "\u200b"):
            search = doc.createReplaceDescriptor()
            search.SearchString = invisible
            search.ReplaceString = ""
            # Zwei gleiche Zeichen direkt hintereinander findet ein Durchgang nur einmal – wiederholen, bis keins mehr da ist
            for _ in range(10):
                if doc.replaceAll(search) == 0:
                    break
        update()

        doc.storeToURL(uno.systemPathToFileUrl(target + ".odt"), (prop("FilterName", "writer8"),))
        doc.storeToURL(uno.systemPathToFileUrl(target + ".docx"), (prop("FilterName", "MS Word 2007 XML"),))
        doc.close(True)
        try:
            desktop.terminate()
        except Exception:
            pass  # die Verbindung bricht beim Beenden ab
    finally:
        try:
            office.wait(60)
        except subprocess.TimeoutExpired:
            office.kill()


if __name__ == "__main__":
    try:
        main()
    except Exception as error:
        print("FEHLER: %s" % error, file=sys.stderr)
        sys.exit(1)
