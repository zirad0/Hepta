"""Run with Python after scripts/build.ps1 -Test. Local fixtures only."""
import csv
import io
import os
import subprocess
import tempfile
import zipfile
from pathlib import Path

from docx import Document
from openpyxl import Workbook, load_workbook
from PIL import Image
from pypdf import PdfReader, PdfWriter
from reportlab.pdfgen import canvas
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont

ROOT = Path(__file__).resolve().parents[1]


def run(src, target, selection="", fail=False):
    result = subprocess.run([ROOT / "build/Hepta.Tests.exe", "--document", src, target, selection],
                            capture_output=True, timeout=90)
    if fail:
        assert result.returncode == 2, result
        return
    assert result.returncode == 0, result.stderr
    return Path(result.stdout.decode("utf8").strip())


def word_tests(folder):
    file = folder / "Çalışma #1.docx"
    doc = Document()
    doc.sections[0].header.paragraphs[0].text = "HeaderOnly"
    doc.add_heading("Ölçüm", level=1)
    doc.add_paragraph("İlk\tdeğer")
    doc.add_page_break()
    doc.add_paragraph("İkinci sayfa")
    doc.add_table(rows=1, cols=1).cell(0, 0).text = "Çağrı"
    doc.save(file)
    original = file.read_bytes()
    text = run(file, "txt").read_text(encoding="utf8")
    assert "HeaderOnly" not in text and "İlk\tdeğer" in text and "Ölçüm" in text
    assert "İkinci sayfa" in text and "Çağrı" in text and original == file.read_bytes()
    odt = folder / "Belge.odt"
    with zipfile.ZipFile(odt,"w") as z:
        z.writestr("mimetype","application/vnd.oasis.opendocument.text")
        z.writestr("META-INF/manifest.xml", '<manifest:manifest xmlns:manifest="urn:oasis:names:tc:opendocument:xmlns:manifest:1.0"><manifest:file-entry manifest:full-path="/" manifest:media-type="application/vnd.oasis.opendocument.text"/><manifest:file-entry manifest:full-path="content.xml" manifest:media-type="text/xml"/></manifest:manifest>')
        z.writestr("content.xml", '<o:document-content xmlns:o="urn:oasis:names:tc:opendocument:xmlns:office:1.0" xmlns:t="urn:oasis:names:tc:opendocument:xmlns:text:1.0"><o:body><o:text><t:h>Şehir</t:h><t:p>Türkçe<t:s t:c="2"/><t:span>çığ</t:span><t:line-break/>İzmir</t:p></o:text></o:body></o:document-content>')
    assert run(odt, "txt").read_text(encoding="utf8").strip() == "Şehir\nTürkçe  çığ\nİzmir"
    damaged = folder / "broken.docx"
    damaged.write_bytes(b"broken")
    run(damaged, "txt", fail=True)
    with zipfile.ZipFile(folder / "unsafe.odt", "w") as z:
        z.writestr("content.xml", '<!DOCTYPE x [<!ENTITY x "ignored">]><x>&x;</x>')
    run(folder / "unsafe.odt", "txt", fail=True)
    print("PASS DOCX, ODT body text, page break, table, whitespace, corrupt and DTD rejection")


def book_tests(folder):
    book = Workbook()
    book.active.title = "İlk"
    book.create_sheet("İkinci")
    names = ["Çağrı", "Güneş"]
    for sheet, name in zip(book, names):
        sheet.append([name, 'A; "B"', 42])
    path = folder / "Örnek #1.xlsx"
    book.save(path)
    assert load_workbook(path)["İkinci"]["A1"].value == names[1]
    ods = folder / "Yazı & Veri.ods"
    with zipfile.ZipFile(ods, "w") as z:
        z.writestr("mimetype", "application/vnd.oasis.opendocument.spreadsheet")
        z.writestr("META-INF/manifest.xml", '<manifest:manifest xmlns:manifest="urn:oasis:names:tc:opendocument:xmlns:manifest:1.0"><manifest:file-entry manifest:full-path="/" manifest:media-type="application/vnd.oasis.opendocument.spreadsheet"/><manifest:file-entry manifest:full-path="content.xml" manifest:media-type="text/xml"/></manifest:manifest>')
        tables = "".join(f'<t:table t:name="{name}"><t:table-row>' +
                         "".join(f'<t:table-cell o:value-type="string"><s:p>{v}</s:p></t:table-cell>' for v in [name, 'A; "B"', 42]) +
                         '</t:table-row></t:table>' for name in names)
        z.writestr("content.xml", '<o:document-content xmlns:o="urn:oasis:names:tc:opendocument:xmlns:office:1.0" xmlns:t="urn:oasis:names:tc:opendocument:xmlns:table:1.0" xmlns:s="urn:oasis:names:tc:opendocument:xmlns:text:1.0"><o:body><o:spreadsheet>'+tables+'</o:spreadsheet></o:body></o:document-content>')
    signed = folder / "negative.xlsx"
    numbers = Workbook()
    numbers.active.append([-12.5, 23])
    numbers.save(signed)
    assert run(signed, "csv").read_text(encoding="utf-8-sig").strip() == '"-12.5";"23"'
    spaces = folder / "spaces.ods"
    with zipfile.ZipFile(ods) as source, zipfile.ZipFile(spaces, "w") as target:
        for entry in source.namelist():
            data = source.read(entry)
            if entry == "content.xml":
                data = data.replace("Çağrı</s:p>".encode(), b'one<s:s s:c="2"/>two<s:line-break/>three<s:tab/>four</s:p>')
                data = data.replace(b"<t:table-row>",b"<t:table-header-rows><t:table-row>").replace(b"</t:table-row>", b"</t:table-row></t:table-header-rows>")
            target.writestr(entry, data)
    assert "one  two\nthree\tfour" in run(spaces, "csv", "1").read_text(encoding="utf-8-sig")
    inflated = folder / "oversized.ods"
    with zipfile.ZipFile(ods) as source, zipfile.ZipFile(inflated, "w") as target:
        for entry in source.namelist():
            data = source.read(entry)
            if entry == "content.xml":
                data = data.replace(b"<t:table-row>", b'<t:table-row t:number-rows-repeated="50000">')
                data = data.replace("Çağrı</s:p>".encode(), b"A" * 700 + b"</s:p>")
            target.writestr(entry, data)
    run(inflated, "csv", "1", fail=True)
    assert not inflated.with_suffix(".csv").exists()
    print("PASS negative XLSX values, ODS header whitespace and expansion limit")
    for file in [path, ods]:
        before = file.read_bytes()
        out = run(file, "csv")
        for i, name in enumerate(names, 1):
            data = (out / f"{i:04}.csv").read_text(encoding="utf-8-sig")
            assert list(csv.reader(io.StringIO(data), delimiter=";")) == [[name, 'A; "B"', "42"]]
        assert "Güneş" in run(file, "csv", "2").read_text(encoding="utf-8-sig")
        run(file, "csv", "3", True)
        assert file.read_bytes() == before
        print("PASS", file.suffix, "all sheets, UTF-8, quoted delimiter, selection, out of bounds")


def pdf_tests(folder):
    path = folder / "Çok sayfalı & #1.pdf"
    pdfmetrics.registerFont(TTFont("ArialLocal", str(Path(os.environ["WINDIR"]) / "Fonts/arial.ttf")))
    doc = canvas.Canvas(str(path), pagesize=(300, 200))
    for line in ("İstanbul", "Yağış ölçümü", "Bursa"):
        doc.setFont("ArialLocal", 20)
        doc.drawString(10, 120, line)
        doc.showPage()
    doc.save()
    before = path.read_bytes()
    reader = PdfReader(path)
    assert len(reader.pages) == 3
    text = run(path, "txt", "2").read_text(encoding="utf8")
    assert "Yağış ölçümü" in text and "İstanbul" not in text and "Bursa" not in text, repr(text)
    for ext in ["jpg", "png"]:
        files = sorted(run(path, ext, "1,3").iterdir())
        assert [f.stem for f in files] == ["0001", "0003"]
        for f in files:
            with Image.open(f) as image:
                assert image.size == (600, 400) and image.convert("L").getextrema()[0] < 100
    writer = PdfWriter()
    writer.add_page(reader.pages[0])
    writer.encrypt("test-only")
    protected = folder / "protected.pdf"
    writer.write(protected)
    invalid = folder / "broken.pdf"
    invalid.write_bytes(b"%PDF-1.5\nbroken")
    for source in (protected, invalid):
        for op in ("txt","png","pdf-images"):
            run(source, op, fail=True)
    assert path.read_bytes() == before
    print("PASS PDF text range, Turkish, PNG/JPG pixels, encrypted and corrupt rejection")


if __name__ == "__main__":
    with tempfile.TemporaryDirectory(prefix="Hepta # ") as tmp:
        word_tests(Path(tmp))
        book_tests(Path(tmp))
        pdf_tests(Path(tmp))
        assert not list(Path(tmp).glob(".hepta-*"))

