import subprocess
import sys
from hashlib import sha256
from pathlib import Path

import pymupdf
import pytest

from water import preview


def test_public_demo_matches_the_printed_sample():
    pdf = Path(__file__).parents[1] / "examples" / "river-water-demo.pdf"
    data = pdf.read_bytes()
    draft = preview(data, 1)
    assert "DEMO-01" in draft and "12/05/2025" in draft
    assert "PDF halaman 1" in draft and sha256(data).hexdigest() in draft
    assert "Merkuri | 0,002 | <0,0005 | mg/L" in draft
    assert "TSS | 50 | 0 | mg/L" in draft
    assert "Suhu | [kosong] | [kosong] | °C" in draft


def certificate(result="< 0,0005", header="Hasil", sample_type="Air Sungai", number="2"):
    with pymupdf.open() as pdf:
        page = pdf.new_page(width=595, height=842)
        for y, label, value in [
            (141, "Nomor Sampel", "TEST-1"),
            (161, "Deskripsi Sampel", sample_type),
            (181, "Waktu Sampling", "08/11/2025"),
        ]:
            page.insert_text((114, y), label, fontsize=6)
            page.insert_text((243, y), ": " + value, fontsize=6)
        for y in [264, 290, 298, 307, 323]:
            page.draw_rect((113, y, 499, y + 0.5), fill=(0, 0, 0))
        for y, cells in [
            (274, ("No.", "Parameter Uji", "Baku Mutu", header, "Satuan", "Metode")),
            (288, ("", "", "Kelas II", "", "", "")),
            (296, ("A. Fisika",)),
            (305, ("1", "Example | A", "0,01", result, "mg/L", "Example")),
            (314, (number, "Example B", "4", "0", "mg/L", "Method B")),
            (321, ("", "", "(Minimum)", "", "", "")),
        ]:
            for x, text in zip((114, 137, 253, 308, 346, 383), cells):
                page.insert_text((x, y), text, fontsize=6)
        page.insert_text((245, 340), "< = Example note", fontsize=6)
        return pdf.tobytes()


def test_separate_limits_from_measurements():
    data = certificate()
    md = preview(data, 1)
    assert r"Example \| A | 0,01 | < 0,0005 | mg/L" in md
    assert "Example B | 4 (Minimum) | 0 | mg/L" in md
    assert "TEST-1" in md and "08/11/2025" in md and "Kelas II" in md
    assert "halaman 1" in md and "SHA-256" in md
    assert "> < = Example note" in md
    assert md != preview(certificate("0"), 1)


def test_missing_is_not_zero():
    assert "0,01 | [kosong] | mg/L" in preview(certificate(""), 1)


def test_wrong_header_or_scanned_page():
    with pytest.raises(ValueError):
        preview(certificate(header="Limit"), 1)
    with pymupdf.open() as pdf:
        pdf.new_page()
        with pytest.raises(ValueError):
            preview(pdf.tobytes(), 1)


def test_raised_text_stays_in_reading_order():
    with pymupdf.open(stream=certificate(), filetype="pdf") as pdf:
        pdf[0].insert_text((420, 303.5), "24th", fontsize=5)
        assert "Example 24th" in preview(pdf.tobytes(), 1)


def test_cli_keeps_existing_review(tmp_path):
    pdf = tmp_path / "sample.pdf"
    pdf.write_bytes(certificate())
    output = tmp_path / "review.md"
    command = [sys.executable, Path(__file__).parents[1] / "water.py", pdf, "1", output]
    subprocess.run(command, check=True)
    assert output.read_text(encoding="utf-8") == preview(pdf.read_bytes(), 1)
    output.write_text("reviewed", encoding="utf-8")
    assert subprocess.run(command, check=False, capture_output=True).returncode != 0
    assert output.read_text(encoding="utf-8") == "reviewed"


def test_invalid_page_number():
    with pytest.raises(ValueError, match="outside"):
        preview(certificate(), 0)


def test_unsupported_layout_or_ambiguous_row():
    with pytest.raises(ValueError, match="sample type"):
        preview(certificate(sample_type="Udara Ambien"), 1)
    with pytest.raises(ValueError, match="Ambiguous row"):
        preview(certificate(number="3"), 1)
    with pymupdf.open() as pdf:
        pdf.new_page().insert_text((100, 100), "No table")
        with pytest.raises(ValueError, match="grid"):
            preview(pdf.tobytes(), 1)
