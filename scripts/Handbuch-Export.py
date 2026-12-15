# Teil von scripts\New-Handbuch.ps1 – läuft mit dem Python, das LibreOffice mitbringt (program\python.exe), nicht mit
# einem eigenen Python. Öffnet die von pandoc erzeugte .docx unsichtbar in LibreOffice, füllt Inhaltsverzeichnis und
# Felder (Seitenzahlen, Nummern der Abbildungen) und speichert .docx, .odt und .pdf.
#
# Aufruf: python.exe Handbuch-Export.py <soffice.exe> <Profilordner> <Quelle.docx> <Ziel ohne Endung> <Titel> <Sprache>
#        (Sprache als BCP-47-Kennung wie in sprache.json, z. B. de-DE oder en-US)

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


def main():
    soffice, profile, source, target, title, language = sys.argv[1:7]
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

        # Verzeichnis und Seitenzahlen: zweimal, weil das gefüllte Verzeichnis die Seiten danach verschieben kann.
        indexes = doc.getDocumentIndexes()
        if indexes.getCount() == 0:
            raise RuntimeError("Kein Inhaltsverzeichnis im Dokument gefunden.")
        for _ in range(2):
            for i in range(indexes.getCount()):
                indexes.getByIndex(i).update()
            doc.getTextFields().refresh()

        props = doc.getDocumentProperties()
        props.Title = title
        parts = language.split("-")
        props.Language = uno.createUnoStruct("com.sun.star.lang.Locale", parts[0], parts[1] if len(parts) > 1 else "", "")

        doc.storeToURL(uno.systemPathToFileUrl(target + ".odt"), (prop("FilterName", "writer8"),))
        doc.storeToURL(uno.systemPathToFileUrl(target + ".docx"), (prop("FilterName", "MS Word 2007 XML"),))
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
