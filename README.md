# Page Forty Two

[![Windows and Python checks](https://github.com/fdlmhmd29/PageFortyTwo/actions/workflows/checks.yml/badge.svg)](https://github.com/fdlmhmd29/PageFortyTwo/actions/workflows/checks.yml)
[![License AGPL-3.0-only](https://img.shields.io/badge/license-AGPL--3.0--only-blue)](LICENSE)

You updated a figure on page one. On page forty-two, the old figure remains.

Page Forty Two helps environmental consultants organize the evidence behind a report. The project grew out of preparing Indonesian RKL-RPL monitoring reports in Word, with laboratory results, spreadsheets and supporting documents open alongside the report.

![Page Forty Two showing a fictional monitoring report and its supporting documents](design/screenshots/workspace-1160.png)

## Try the Windows preview

Download the **win-x64 ZIP** from [Releases](https://github.com/fdlmhmd29/PageFortyTwo/releases). Install the [Windows x64 .NET 10 Desktop Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) if needed. Extract the whole ZIP and open `PageFortyTwo.exe`. The preview is unsigned.

Preview 2 opens the fictional document demo directly. In a [source build](#build-and-contribute), choose **View sample** to try the same steps.

1. Press **Ctrl+K**, type `peta` and select a map. Open **Preview** and press **Esc** to return.
2. Bookmark a supporting file with **Add to collection**. Bookmarks last for this session.
3. Switch to the AMDAL project in **Overview** to see three main documents. Switch back to recover the previous selection.

The desktop preview works offline with fictional documents. It stores selections and search text in `%LOCALAPPDATA%\PageFortyTwo\workspace.json`. Use sample queries only. Connecting folders, checking a live Word report and exporting reviewed evidence are [planned](docs/ROADMAP.md).

### Local workspaces in the source build

[Create a workspace](docs/PROJECT.md#try-the-windows-shell) to organize fictional companies, projects and semesters in SQLite. Back up to a new file and restore into a separate copy. Keep these unencrypted files in a private folder outside OneDrive and Google Drive. The app remembers the last file path on this computer. [See the narrow layout](design/screenshots/local-440.png).

## Try the lab reader

The separate Python tool reads one six-column digital river-water form. Download the source code, open PowerShell at the repository root and use Python 3.12. The initial install downloads dependencies. After setup the reader runs locally.

```powershell
py -3.12 -m venv .venv
.\.venv\Scripts\python.exe -m pip install .
New-Item -ItemType Directory -Force private | Out-Null
.\.venv\Scripts\python.exe water.py examples/river-water-demo.pdf 1 private/demo.md
```

Compare [the fictional PDF](examples/river-water-demo.pdf) with `private/demo.md`. The draft includes the PDF page and file hash. Choose a new output filename each time to preserve earlier drafts.

| Parameter | Printed result | What to verify |
| --- | --- | --- |
| Merkuri | `<0,0005 mg/L` | The less-than sign, decimal comma and precision are intact. |
| TSS | `0 mg/L` | Zero is a measured value. |
| Suhu | Blank | The draft shows `[kosong]` and keeps the printed unit. |

**Check every result against the original.** The [benchmark](docs/BENCHMARK.md) found three unit mismatches even on the form used to develop the reader. Scanned forms and unfamiliar layouts need manual review. The draft cannot determine regulatory compliance.

## Build and contribute

With the .NET 10 SDK on Windows, run the desktop project from the repository root.

```powershell
dotnet run --project desktop/PageFortyTwo -c Release
```

See [Contributing](docs/CONTRIBUTING.md) for both test suites and how to report extraction errors safely. Use fictional inputs in public discussions. Never upload client reports, messages or workspace files.

Start with the [documentation index](docs/README.md) or the [project walkthrough](docs/PROJECT.md). The [domain model](docs/DOMAIN.md) and [English–Indonesian glossary](docs/GLOSSARY.md) explain how projects, reports and evidence fit together. The [example Markdown export](examples/surface-water.md) illustrates a future reviewed output using a separate fictional case.

See [what changed](docs/CHANGELOG.md), [how features are developed](docs/SDLC.md) and [how to report a vulnerability privately](docs/SECURITY.md).

## License

Copyright © 2026 Page Forty Two contributors.

Page Forty Two is free software. You can redistribute it and modify it under the [GNU Affero General Public License, version 3 only](LICENSE) (`AGPL-3.0-only`). This covers the original project code, including the Windows app and Python reader. It comes without warranty, including any implied warranty of merchantability or fitness for a particular purpose.

Starting with **v0.1.0-preview.2**, each Windows release includes the license and links to the corresponding source at the same tag. See [Releases](https://github.com/fdlmhmd29/PageFortyTwo/releases) for the downloads. The project license does not grant rights to client documents.

### Third-party components

The [Fluent icons](desktop/PageFortyTwo/Fluent-Icons-LICENSE.txt), [.NET app host](desktop/PageFortyTwo/DotNet-AppHost-LICENSE.txt), [Ponytail](.agents/skills/ponytail/LICENSE), [ECC Python patterns](.agents/skills/python-patterns/LICENSE) and [ECC Python testing](.agents/skills/python-testing/LICENSE) retain their MIT notices. The desktop app includes [SQLite component notices](desktop/PageFortyTwo/SQLite-NOTICES.txt). The Python reader uses [PyMuPDF](https://pymupdf.readthedocs.io/en/latest/about.html) under its AGPLv3 option. The Windows ZIP does not bundle Python or PyMuPDF.
