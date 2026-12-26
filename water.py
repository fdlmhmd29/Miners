# SPDX-License-Identifier: AGPL-3.0-only
# Copyright (C) 2026 Page Forty Two contributors
"""Local review preview for the six-column digital river-water lab form."""

import argparse
from hashlib import sha256
from itertools import pairwise
from pathlib import Path

import pymupdf


def preview(data: bytes, page_number: int) -> str:
    with pymupdf.open(stream=data, filetype="pdf") as pdf:
        if not 1 <= page_number <= len(pdf):
            raise ValueError("Page outside PDF")
        page = pdf[page_number - 1]
        words = page.get_text("words")
        notes = [line for line in page.get_text().splitlines()
                 if line.strip().startswith(("*) =", "< ="))]
        if not words:
            raise ValueError("No text layer. Review the scan manually.")
        # This form uses horizontal rules and no internal vertical lines.
        rules = sorted(
            r.y0 for drawing in page.get_drawings()
            if 110 < (r := drawing["rect"]).x0 < 116
            and 496 < r.x1 < 502 and r.height <= 2 and r.y0 > 255
        )

    def cell(left, right, top, bottom):
        parts = sorted(
            ((y + y1) / 2, x, text) for x, y, x1, y1, text, *_ in words
            if left <= (x + x1) / 2 < right and top <= (y + y1) / 2 < bottom
            and y1 - y <= 14
        )
        # Keep superscripts on the same line without merging stacked limits.
        rows = []
        for y, x, text in parts:
            if not rows or y - rows[-1][0] > 3:
                rows.append((y, []))
            rows[-1][1].append((x, text))
        return " ".join(s for _, row in rows for _, s in sorted(row)).replace("|", r"\|")

    if len(rules) < 3 or not 262 <= rules[0] <= 266:
        raise ValueError("Unsupported table grid")
    columns = (112, 133, 241, 296, 339, 381, 501)
    header = [cell(a, b, rules[0], rules[1]) for a, b in pairwise(columns)]
    labels = ("No.", "Parameter", "Baku Mutu", "Hasil", "Satuan", "Metode")
    if any(label not in title for label, title in zip(labels, header)):
        raise ValueError("Column order or labels do not match the river-water form")

    sample = cell(240, 500, 134, 152).lstrip(": ")
    date = cell(240, 500, 173, 193).lstrip(": ")
    if "Air Sungai" not in cell(240, 500, 152, 173) or not sample or not date:
        raise ValueError("Check sample type, number and date")
    draft = "DRAFT" if any(w[4] == "DRAFT" for w in words) else "Status belum diperiksa"
    lines = [
        "# Pratinjau pemeriksaan air sungai",
        "",
        f"{draft}. Belum diverifikasi. Cocokkan dengan halaman asli sebelum digunakan.",
        "",
        f"Sampel {sample}, waktu pengambilan {date}  ",
        f"Acuan tercetak pada kolom baku mutu: {header[2]}  ",
        f"PDF halaman {page_number}, SHA-256 `{sha256(data).hexdigest()}`",
        "",
        "| Kelompok | No. | Parameter | Baku mutu tercetak | Hasil | Satuan | Metode |",
        "|---|---|---|---|---|---|---|",
    ]
    group = ""
    expected = 1
    for top, bottom in pairwise(rules[1:]):
        row = [cell(a, b, top, bottom) for a, b in pairwise(columns)]
        if row[0].startswith(("A.", "B.", "C.")):
            group = cell(112, 501, top, bottom)
            expected = 1
            continue
        if not group or row[0] != str(expected) or not row[1]:
            raise ValueError(f"Ambiguous row at PDF y={top:.1f}. Check original.")
        expected += 1
        lines.append("| " + " | ".join([group] + [v or "[kosong]" for v in row]) + " |")
    if expected == 1:
        raise ValueError("Missing measurements")
    for note in notes:
        lines.extend(["", f"> {note.strip()}"])
    return "\n".join(lines) + "\n"


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("source", type=Path)
    parser.add_argument("page", type=int, help="PDF page starting at 1")
    parser.add_argument("output", type=Path)
    args = parser.parse_args()
    try:
        result = preview(args.source.read_bytes(), args.page)
        with args.output.open("x", encoding="utf-8") as out:
            out.write(result)
    except (ValueError, OSError, pymupdf.FileDataError) as error:
        parser.error(str(error))
