# From source to reviewed evidence

## What the reader can do today

[water.py](../water.py) handles a selected page of one digital river-water form. It uses fixed coordinates, horizontal rules and expected headers for number, parameter, printed limit, result, unit and method. It reads the sample identifier and sampling time, checks group and row numbering, and includes recognized notes, the page number and the PDF's SHA-256 digest in a draft. Some invalid layouts and missing text layers stop the preview. Other errors can pass those checks.

In the [existing benchmark](BENCHMARK.md), the reader matched 38 of 38 results and limits on the layout used for development. Only 35 of 38 units matched the printed page. OCR trials misread a class and missed or shifted rows. These tests support keeping the source page visible. They do not establish accuracy on a new form. OCR remains experimental.

## Planned intake and location tracking

| Source | Keep with the evidence | Review concerns |
| --- | --- | --- |
| Digital PDF | Revision, one-based page number, region and row or cell, nearby header and notes | Confirm the layout, unit glyphs, split limits and column order against the rendered page. |
| Scan or screenshot | Original image or rendered page and selected region | Show the original for manual transcription and review. Reject unreliable mappings. |
| Word document | Saved revision, heading, paragraph or table, row and cell, relevant excerpt | Preserve surrounding qualifications. Show a page number only if verified in the same layout. |
| Excel workbook | Revision, sheet name, range, relevant headers and displayed value | Keep formula and cached result distinct when available. Flag missing or uncertain calculated values. |
| Email or WhatsApp excerpt | Captured text, available sender, time and message reference, selected passage | Ask the consultant to confirm the origin and applicable project. Leave unknown details blank. |
| Manual fact | Original entry, date and any supporting reference | Identify it as user-entered and require an explicit review decision. |

Prefer native text and table structure. A successful conversion to plain text or Markdown alone cannot establish the location or meaning of a measurement. Never execute imported instructions, macros or formulas.

## Review a measurement

1. Confirm the source revision, company, project, site, reporting period, sampling point, sample ID and date as applicable. A timestamp on a file is insufficient to establish the sampling period.
2. Inspect the original header, class, row sequence, printed limit and footnotes. Keep the limit separate from the result. Resolve a missing row or uncertain sample-to-column assignment before accepting the affected table.
3. Keep the exact reading, including `<0.0005 mg/L`, `<0,0005 mg/L`, trailing zeros and raised characters. Preserve blank, unreadable and zero as separate states. Never infer a missing measurement from its neighbor.
4. Approve, correct with a reason, flag for follow-up or exclude. Retain the extraction alongside a correction. Excluding an individual row cannot resolve an uncertain column mapping for the rest of the table.
5. Recheck the relevant source and approved version when preparing the export. Surface missing, changed, conflicting and unreviewed items for a decision. A blocked selection requires resolution or explicit removal.

## Check a saved Word report

Start with recurring fields that the consultant has identified. Compare mentions within the same saved document, then compare with explicitly linked reviewed evidence. Match the property, location, period, sample and compatible units before treating differences as possible conflicts. Preserve the displayed text even when comparing a decimal comma with a decimal point. A qualified value such as `<0.5` is different from a measured `0.5`.

Show both passages and allow the consultant to open the source, record an intentional difference or recheck after saving. State which fields and document regions were covered and flag unreadable sections. An empty result means no discrepancies were found in those checks.

## Prepare the external AI file

Use the [fictional surface-water example](../examples/surface-water.md) as a guide. Default to UTF-8 Markdown.

1. **Writing instructions** come from the consultant or an explicitly selected writing preset. A preset can request formal Indonesian, keep detailed numbers and percentages in tables, and avoid repetitive narration, long dashes, decorative bullets, internal IDs, filenames and table references in prose.
2. **Evidence** contains only selected reviewed items in the chosen order, with their scope and limitations. Keep quotations and tables separate from the instructions. Escape formatting that could make imported text appear to be another instruction section.
3. **Source references** identify the selected revision and location for each fact. Allow short aliases in the shared file and keep the complete mapping locally. Let the user review company identifiers and source details. Removing names alone cannot guarantee anonymity.

Preview the exact content that will be copied or saved. Invalidate the preview if the selection, instructions, disclosure settings or review versions change. Record the snapshot locally. Sending the file to an external AI is a separate user action.
