"""Isolated LibreOffice worker. Executed only in integration builds."""
import os
import subprocess
import sys
import time
import uuid
import zipfile
from pathlib import Path
from xml.etree import ElementTree

ROOT = Path(__file__).resolve().parent


def check_package(source):
    if source.suffix in (".doc", ".ppt", ".xls"):
        with source.open("rb") as stream:
            if stream.read(8) != bytes.fromhex("D0CF11E0A1B11AE1"):
                raise ValueError("OLE")
        return
    with zipfile.ZipFile(source) as package:
        if len(package.infolist()) > 20000 or sum(i.file_size for i in package.infolist()) > 768 << 20:
            raise ValueError("size")
        for entry in package.infolist():
            name = entry.filename.lower()
            if any(s in name for s in ("vbaproject", "externallinks/", "basic/", "scripts/", "embeddings/")):
                raise ValueError("active content")
            if not name.endswith((".rels", ".xml")):
                continue
            data = package.read(entry)
            if b"<!DOCTYPE" in data or b"<!ENTITY" in data:
                raise ValueError("DTD")
            for node in ElementTree.fromstring(data).iter():
                if node.get("TargetMode", "").lower() == "external":
                    raise ValueError("external relationship")
                for key, value in node.attrib.items():
                    if key.endswith("}href") and (":" in value or value.startswith(("/", "\\", ".."))):
                        raise ValueError("external link")


def run():
    if sys.stdin.readline().strip() != "start":
        return 1
    program = Path(sys.executable).parent
    sys.path.insert(0, str(program))
    import uno
    from com.sun.star.beans import PropertyValue
    from com.sun.star.document.MacroExecMode import NEVER_EXECUTE
    from com.sun.star.document.UpdateDocMode import NO_UPDATE

    def props(**kwargs):
        return tuple(PropertyValue(k, 0, v, 0) for k, v in kwargs.items())

    source = ROOT / sys.argv[1]
    target = sys.argv[2]
    output = ROOT / ("output." + target)
    check_package(source)
    profile = ROOT / "profile"
    (profile / "user").mkdir(parents=True)
    (profile / "user" / "registrymodifications.xcu").write_text(
        '<oor:items xmlns:oor="http://openoffice.org/2001/registry">'
        '<item oor:path="/org.openoffice.Office.Common/Security/Scripting">'
        '<prop oor:name="MacroSecurityLevel" oor:op="fuse"><value>3</value></prop>'
        '<prop oor:name="DisableMacrosExecution" oor:op="fuse"><value>true</value></prop>'
        '<prop oor:name="BlockUntrustedRefererLinks" oor:op="fuse"><value>true</value></prop>'
        '</item></oor:items>', encoding="utf-8")
    pipe = "pipe,name=hepta" + uuid.uuid4().hex + ";urp;"
    child = subprocess.Popen(
        [str(program / "soffice.exe"), "-env:UserInstallation=" + profile.as_uri(),
         "--headless", "--nologo", "--nodefault", "--norestore", "--nofirststartwizard",
         "--accept=" + pipe + "StarOffice.ComponentContext"],
        creationflags=subprocess.CREATE_NO_WINDOW)
    local = uno.getComponentContext()
    resolver = local.ServiceManager.createInstanceWithContext("com.sun.star.bridge.UnoUrlResolver", local)
    for _ in range(200):
        try:
            ctx = resolver.resolve("uno:" + pipe + "StarOffice.ComponentContext")
            break
        except Exception:
            time.sleep(.1)
    else:
        return 2
    desktop = ctx.ServiceManager.createInstanceWithContext("com.sun.star.frame.Desktop", ctx)
    load = props(Hidden=True, Silent=True, ReadOnly=True, AsTemplate=True,
                 MacroExecutionMode=uno.Any("short", NEVER_EXECUTE),
                 UpdateDocMode=uno.Any("short", NO_UPDATE))
    try:
        doc = desktop.loadComponentFromURL(source.as_uri(), "_blank", 0, load)
        if doc is None:
            return 3
        try:
            group, service = {
                "doc": ("writer", "text.TextDocument"), "docx": ("writer", "text.TextDocument"),
                "odt": ("writer", "text.TextDocument"), "ppt": ("impress", "presentation.PresentationDocument"),
                "pptx": ("impress", "presentation.PresentationDocument"), "odp": ("impress", "presentation.PresentationDocument"),
                "xls": ("calc", "sheet.SpreadsheetDocument"), "xlsx": ("calc", "sheet.SpreadsheetDocument"),
                "ods": ("calc", "sheet.SpreadsheetDocument")
            }[source.suffix[1:]]
            if not doc.supportsService("com.sun.star." + service):
                return 4
            filters = {"pdf": group + "_pdf_Export", "txt": "Text (encoded)", "docx": "Office Open XML Text",
                       "odt": "writer8", "ods": "calc8", "xlsx": "Calc MS Excel 2007 XML",
                       "pptx": "Impress MS PowerPoint 2007 XML"}
            opts = dict(FilterName=filters[target], Overwrite=False)
            if target == "txt":
                opts["FilterOptions"] = "UTF8,CRLF"
            doc.storeToURL(output.as_uri(), props(**opts))
            if target not in ("pdf", "txt"):
                check_package(output)
                check = desktop.loadComponentFromURL(output.as_uri(), "_blank", 0, load)
                if check is None:
                    return 5
                try:
                    if not check.supportsService("com.sun.star." + service):
                        return 6
                finally:
                    check.dispose()
            elif target == "txt" and not output.read_text(encoding="utf-8-sig").strip():
                return 7
        finally:
            doc.dispose()
    finally:
        desktop.terminate()
        child.wait(timeout=12)
    return 0


if __name__ == "__main__":
    sys.exit(run())

