# Requirements and verification

This register links the [product scope](PROJECT.md) to checks. Keep IDs stable when renaming a feature. Add an ID when a new behavior needs an independent acceptance decision. The status describes the current build, not the importance of a requirement.

**Preview** means implemented for the stated demonstration. **Partial** means some behavior exists and the gap is named. **Planned** means the behavior has yet to be demonstrated. Acceptance results belong in [TESTING.md](TESTING.md).

## Functional requirements

| ID | Observable behavior | Current scope and gap | Verification |
| --- | --- | --- | --- |
| WS-01 | Switch companies and projects, handle multiple main documents and restore the last selection and filters per project. | Preview. Fixed examples and local JSON settings. | Desktop tests D1–D3 and UAT-01 |
| WS-02 | Create, rename, archive and restore companies and company-wide projects. Preserve their links and periods through a restart. Keep sample data separate. | Preview. The desktop saves local records in SQLite and keeps the document demo separate. | D1, D4, D5, D6, UAT-03 and UAT-04 |
| WS-03 | Limit selections and searches to the chosen company, project and applicable period. Check location and activity on relevant evidence. Require an explicit choice for shared or historical items. | Partial. The desktop clears project details before changing companies. SQLite checks ownership. Search and evidence are still sample-only. | D1 and D2 cover the preview. D4–D6, UAT-03 and UAT-06 cover isolation. |
| WS-04 | Keep one continuing Pelaksanaan RKL-RPL project per assignment. Open a semester by project, year and semester number. Show the chosen period separately from the project name and restore it after restart. | Preview. The local workspace lists saved semesters and restores the last opened period. Report files come in 3C. | D1, D4, D5, D6, UAT-03 and UAT-04 |
| DOC-01 | Link folders in place. Assign main and supporting files, search by name or content, preview a match and open the original. Show missing and online-only files without silent downloads. | Partial. Sample file and provider search and fictional excerpts only. Real files belong to 3B–3E. | D1 and D2, then UAT-05 |
| DOC-02 | Show the main report for the selected semester or an empty state. Correcting a report keeps it in the same period. Support several main documents for AMDAL. | Partial. Multiple sample AMDAL documents work. Period-specific report links are planned for 3C. | D1 covers AMDAL. UAT-09 covers report identity. |
| SRC-01 | Preserve originals and identify the selected source revision and location. Mark affected reviews stale if contents change. | Partial. The standalone reader includes the PDF digest and one-based page. Linked revisions and sheet or cell locations are planned. | P1, P3, UAT-02 and UAT-06 |
| VAL-01 | Preserve every qualifier, decimal separator, trailing zero and printed unit. Keep missing, unreadable and zero distinct. Keep limits separate from measurements. | Partial. The supported form has synthetic tests. [Unit mismatches](BENCHMARK.md) remain a known risk. No reviewed export yet. | P1, P2, UAT-02 and UAT-06 |
| REV-01 | Stop uncertain row or column mappings from becoming approved evidence. Show the source, record corrections separately and support exclusion. | Partial. The reader rejects some invalid inputs and produces unverified drafts. Human review and approval are planned. | P2, P3 and UAT-06 |
| OUT-01 | Export only selected, reviewed, in-scope items. Keep imported text separate from instructions. Match the exact preview and preserve the source mapping. | Planned for Phase 7. The [example export](../examples/surface-water.md) is illustrative only. | UAT-06 |
| CHK-01 | Compare like-for-like facts in a saved report. Show both locations, allow an intentional difference and recheck after edits. Never rewrite Word automatically. | Planned for Phase 8. | UAT-07 |
| LIB-01 | Start clean reports from templates. Keep unassigned messages, downloads and references out of project exports until explicitly selected and reviewed. | Planned for Phase 9. | UAT-08 |

## Non-functional requirements

| ID | Quality and acceptance condition | Current scope and gap | Verification |
| --- | --- | --- | --- |
| OFF-01 | After dependency installation, run core desktop and reader workflows offline with local inputs and no AI account. | Partial. Tools run independently. A disconnected run of the complete workflow is pending. | UAT-01, UAT-02 and UAT-05 |
| PRIV-01 | Keep evidence and sensitive metadata out of public artifacts, diagnostics and automatic uploads. Make local storage and any user-directed export clear. | Partial. SQLite files, backups, the remembered path and sample JSON are unencrypted. Diagnostics are planned. No approval for real client workspaces. | D3, D6, [privacy checks](SECURITY.md), UAT-03, UAT-06 and UAT-10 |
| REL-01 | Preserve the last good data after an interrupted operation. Make failed saves visible. Restore a verified backup without changing originals. | Partial. Local workspace failures are visible. Restore opens a verified copy. Actual upgrades and consultant recovery checks remain pending. | D1, D3, D5, D6 and UAT-04 |
| UX-01 | Make core actions reachable with a keyboard and visible focus, high contrast and a narrow window beside Word. Keep selection when resizing. Let users change and reset visual preferences in both workspaces. | Partial. The desktop saves contrast, drop-down motion, larger text and focus options per Windows user. WPF tests cover four widths and accessible actions. Hands-on keyboard, contrast and display checks are pending. | D1, D3, D6 and UAT-01 |
| PERF-01 | Measure launch, search, project switching, preview and idle resource use against the [roadmap targets](ROADMAP.md#performance-targets-to-validate). | Partial. Preliminary launch timings only. | [Performance procedure](TESTING.md#performance) |

## Phase 3A boundaries

Phase 3A addresses **WS-02**, workspace identity in **WS-03**, **WS-04**, **REL-01** and **PRIV-01**. Use invented records for acceptance. A company may have several projects. Each project covers the company without assigning sites or activities. Projects without periodic reporting can omit a period. Different companies may use the same project name. Changing a label must preserve identity. Archiving must be reversible.

Folder scanning, imported evidence, full-text indexing and Word automation are outside 3A. Those capabilities need their own checks before the consultant uses real material. See the [identity decision](ADR/0002-workspace-identity.md) and [risk controls](SECURITY.md).
