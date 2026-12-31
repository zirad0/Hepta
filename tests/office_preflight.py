"""Local validation of Office input screening. Does not run LibreOffice."""
import sys
import tempfile
import zipfile
from pathlib import Path
from docx import Document
from pptx import Presentation
from openpyxl import Workbook

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "src"))
from office_worker import check_package


def fixtures(root):
    document = Document()
    for index in range(12):
        if index:
            document.add_page_break()
        document.add_paragraph(f"Belge {index + 1} İstanbul")
    document.save(root / "kitap.docx")
    presentation = Presentation()
    for index in range(100):
        slide = presentation.slides.add_slide(presentation.slide_layouts[0])
        slide.shapes.title.text = f"Slayt {index + 1} İğne"
    presentation.save(root / "sunum.pptx")
    workbook = Workbook()
    workbook.active.append(["Bursa", 16])
    workbook.create_sheet("İkinci").append(["İstanbul", 34])
    workbook.save(root / "veri.xlsx")
    assert len(Presentation(root / "sunum.pptx").slides) == 100
    for path in root.iterdir():
        check_package(path)


def reject(root):
    for name, data in [
        ("word/vbaProject.bin", b"x"),
        ("Basic/script.xml", b"<x/>"),
        ("word/_rels/document.xml.rels", b'<Relationship TargetMode="External"/>'),
        ("content.xml", b'<x xmlns:l="urn:example" l:href="https://example.invalid/"/>'),
        ("content.xml", b'<!DOCTYPE x><x/>'),
        ("xl/externalLinks/link.xml", b"<x/>"),
    ]:
        file = root / "test.odt"
        with zipfile.ZipFile(file, "w") as z:
            z.writestr(name, data)
        try:
            check_package(file)
        except ValueError:
            continue
        raise AssertionError(name)


if __name__ == "__main__":
    with tempfile.TemporaryDirectory(prefix="Hepta Ş # ") as tmp:
        fixtures(Path(tmp))
        reject(Path(tmp))
        print("PASS input checks only: 100 slides, 12 Word pages, two sheets, 6 blocked samples")

