"""Only run on an offline test machine with LibreOffice. Never invokes an installer."""
import argparse
import shutil
import subprocess
import tempfile
from pathlib import Path
from PIL import Image
from pypdf import PdfReader
from pptx import Presentation
from docx import Document
from openpyxl import load_workbook
from office_preflight import fixtures, check_package

EXE = Path(__file__).resolve().parents[1] / "build/Hepta.OfficeProbe.exe"


def convert(target, *files):
    before = [p.read_bytes() for p in files]
    process = subprocess.run([EXE, target, *files], capture_output=True, timeout=380)
    assert before == [p.read_bytes() for p in files]
    if process.returncode:
        raise RuntimeError(process.stderr.decode("utf8", "replace"))
    output = Path(process.stdout.decode("utf8").strip())
    assert output.exists() and output not in files
    return output


def read_pdf(path, marker, pages=None):
    pdf = PdfReader(path)
    if pages is not None:
        assert len(pdf.pages) == pages
    assert marker in pdf.pages[0].extract_text()
    return len(pdf.pages)


def exercise(folder, legacy):
    fixtures(folder)
    doc, deck, book = folder / "kitap.docx", folder / "sunum.pptx", folder / "veri.xlsx"
    read_pdf(convert("pdf", doc), "Belge 1", 12)
    read_pdf(convert("pdf", deck), "Slayt 1", 100)
    read_pdf(convert("pdf", book), "Bursa")
    for ext in ("jpg", "png"):
        images = sorted(convert(ext, deck).glob("*." + ext))
        assert len(images) == 100
        for image in images:
            with Image.open(image) as bitmap:
                assert bitmap.convert("L").getextrema()[0] < 180
    odt = convert("odt", doc)
    check_package(odt)
    read_pdf(convert("pdf", odt), "Belge 1", 12)
    assert "Belge 1" in Document(convert("docx", odt)).paragraphs[0].text
    ods = convert("ods", book)
    check_package(ods)
    read_pdf(convert("pdf", ods), "Bursa")
    workbook = load_workbook(convert("xlsx", ods))
    assert workbook.worksheets[1]["A1"].value == "İstanbul"
    merged = PdfReader(convert("pdf-merge", doc, deck, book))
    assert "Belge 1" in merged.pages[0].extract_text()
    assert "Slayt 1" in merged.pages[12].extract_text()
    assert "Bursa" in merged.pages[112].extract_text()
    print("PASS modern Office formats and mixed merge")
    if not legacy:
        raise SystemExit("INCOMPLETE legacy DOC, PPT, XLS and ODP fixtures missing")
    for ext in ("doc", "ppt", "xls", "odp"):
        path = folder / ("fixture." + ext)
        shutil.copyfile(legacy / path.name, path)
        n = read_pdf(convert("pdf", path), "Hepta")
        if ext == "doc":
            assert "Hepta" in convert("txt", path).read_text(encoding="utf-8-sig")
            assert "Hepta" in Document(convert("docx", convert("odt", path))).paragraphs[0].text
        if ext == "ppt":
            for target in ("jpg", "png"):
                images = list(convert(target, path).glob("*." + target))
                assert len(images) == n
                for image in images:
                    with Image.open(image) as pic:
                        assert pic.convert("L").getextrema()[0] < 180
        if ext == "odp":
            slides = Presentation(convert("pptx", path)).slides
            assert len(slides) == n and any("Hepta" in getattr(shape,"text","") for shape in slides[0].shapes)
        if ext == "xls":
            assert load_workbook(convert("xlsx", convert("ods", path))).active["A1"].value == "Hepta"
        print("PASS", ext)


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--legacy", type=Path)
    args = parser.parse_args()
    availability = subprocess.run([EXE])
    if availability.returncode:
        raise SystemExit(availability.returncode)
    with tempfile.TemporaryDirectory(prefix="Hepta Ş # ") as tmp:
        exercise(Path(tmp), args.legacy)

