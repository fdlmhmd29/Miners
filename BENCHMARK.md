# River-water table extraction

Three independent tables were tested on Windows using local CPU inference. The labels A, B and C identify layouts only. Each table was checked against its own printed page. No project or reporting relationship is implied.

## How to read the scores

A complete match requires the result, printed limit and unit in the right columns on the same row. Whitespace is ignored. Punctuation, comparison signs, case, trailing zeros and unit glyphs are retained. A missing row counts as a miss. When rows cannot be aligned reliably, the table is rejected without scoring. Scores measure transcription fidelity. They cannot establish that the laboratory chose the correct unit or regulatory class.

| Example | Reader | Results | Limits | Units | All three |
| --- | --- | ---: | ---: | ---: | ---: |
| A, digital | Page Forty Two | 38/38 | 38/38 | 35/38 | 35/38 |
| A, digital | Paddle cell detection | 38/38 | 35/38 | 35/38 | 32/38 |
| A, digital | Paddle SLANet_plus | 38/38 | 36/38 | 34/38 | 32/38 |
| B, scan with noisy text layer | Paddle cell detection | Unscorable | Unscorable | Unscorable | Rejected |
| B, scan with noisy text layer | Paddle SLANet_plus | 26/38 | 19/38 | 26/38 | 13/38 |
| C, scan without text layer | Paddle cell detection | 32/37 | 33/37 | 32/37 | 31/37 |
| C, scan without text layer | Paddle SLANet_plus | 30/37 | 29/37 | 31/37 | 26/37 |

The native reader declined B and C. Its coordinates were developed using A, so A is a regression check only. In A, the text layer returned `oC` twice and `m3/detik` once where the rendered form used raised characters. Compare against the page before interpreting or normalizing these units.

## Findings outside the score

- **A**. Both OCR modes read the class as II instead of III. Cell detection separated the minimum qualifier from its limit. SLANet_plus kept that qualifier but split the last unit away from the numbered row.
- **B**. With cell detection, some cells contained whole rows. The last recognizable entry was ammonia. A count of HTML rows would have hidden the truncation. SLANet_plus recovered later rows but mixed four adjacent chemistry rows (5 through 8). All four count as misses. One result acquired an extra digit. Preserving a less-than sign also proved insufficient when the decimal separator changed.
- **C**. The result column came before the limit. Cell detection missed numbered rows 8, 15, 22 and 29. SLANet_plus recovered these but mixed rows 17 through 20, counted as four misses, and shifted subsequent limits. The form itself pairs pH with an unexpected unit. Preserve the printed text and request review.

## Trial conditions

The experiment used PaddleOCR 3.8.0, PaddlePaddle 3.3.1 and TableRecognitionPipelineV2 with local PP-OCRv5 mobile detection and recognition, PP-LCNet table classification, and RT-DETR-L wired and wireless cell detection. A second pass used SLANet_plus for end-to-end table structure. These are two specific CPU configurations. The native baseline used PyMuPDF 1.28.2. Models and packages were isolated from the app.

Table areas were located manually and rendered at 288 dpi. Automatic page layout, orientation and unwarping were disabled. OCR used a 1,600-pixel side limit. Printed row numbers and section order were used to align recognized cells. The trials exclude page discovery, automatic assignment of sample identity, parameter-name accuracy, footnotes, method text and reporting context. Rows and scores were checked manually against a single transcription, without independent second review.

Cell detection took about 73, 121 and 74 seconds respectively after initialization. SLANet_plus took 71, 86 and 64 seconds. Another process competed for CPU during part of the run. Peak working set for the trial process reached about 1.5 GiB. These figures describe one local run. Review time was not measured.

## Decision

Keep native extraction for the supported form. Prioritize a review screen that keeps the original page visible, shows the header, preserves each original reading and records corrections separately. Give the reviewer a way to exclude a row. Reject an uncertain column mapping or incomplete table before generating AI context.

Keep OCR experimental. Before selecting a scan reader, test independent unseen forms and measure how long it takes a reviewer to produce a correct table versus manual transcription. Compare against the printed page even when OCR confidence is high.
