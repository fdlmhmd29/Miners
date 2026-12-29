# Page Forty Two

Page Forty Two helps an environmental consultant working in Microsoft Word find supporting evidence, check figures against originals and prepare a Markdown file for an external AI. The consultant decides what leaves the computer. Core work stays offline.

**Current state**. The Windows source build organizes fictional companies, projects and semesters in SQLite. A separate demo shows document navigation. The separate Python command-line prototype previews one kind of digital river-water table. Real documents, Word integration, extraction and export are still outside the desktop shell.

## Try the Windows shell

Open `desktop\PageFortyTwo\bin\Release\net10.0-windows\PageFortyTwo.exe` after building. The source build starts on [Local workspace](../design/screenshots/local-start.png). Use fictional records only.

1. Choose **Create workspace** and a new `.sqlite` file in a private, unsynced local folder. Use **Open workspace** for an existing file.
2. Under **Companies**, choose **+ New** and save PT Contoh. Under **Projects**, create Pelaksanaan RKL-RPL and check **Report by semester**. Leave it unchecked for RINTEK.
3. Enter 2026, choose I and press **Open**. Repeat for II. Pick Semester I 2026 from the existing semesters. Restart to check the last opened project and semester.
4. Rename a project. Archive it, check **Archived** to list archived projects, select it and choose **Restore project**. Clear the filter and select it again. The same steps work for companies.
5. Choose **Back up** and a new file. **Restore backup** asks for the backup and a new destination, then opens the restored copy. Check its filename and selection. To return to the original, use **Open workspace**.

The app stores the last workspace path in `%LOCALAPPDATA%\PageFortyTwo\workspace.local-path`. If a file is missing or fails verification, locate a valid workspace or restore a backup. The path, workspace and backups are unencrypted.

### Adjust accessibility

Choose the gear in the local title bar or **Settings** → **Accessibility settings** in the sample. Changes apply immediately in both workspaces. Press **Done** or Esc to return. [See the settings](../design/screenshots/accessibility-350.png) and [larger text with high contrast](../design/screenshots/accessibility-large.png).

- **Follow Windows settings** starts on. Changing **High contrast** or **Reduce animations** switches to manual preferences for both. Windows high contrast always takes priority. Reduced motion disables app drop-down animations. Windows controls its own dialogs.
- **Larger text** increases body text from 14 to 17 device-independent pixels. **Enhanced keyboard focus** adds a black and white outline. These options work independently of the Windows preference switch.
- **Reset to default** resumes Windows contrast and motion preferences and turns off the extra text size and focus outline. It preserves the selected project and semester.

The app saves these choices in `%LOCALAPPDATA%\PageFortyTwo\workspace.visual.json`. They stay out of workspace backups. Temporary reviews keep their own settings until the review closes.

### Explore the sample documents

Choose **View sample**. Use **Exit sample** to return to your local workspace. See the sample [wide](../design/screenshots/workspace-1160.png) and [narrow](../design/screenshots/workspace-440.png) layouts.

1. Press Ctrl+K and type `peta`. Press Enter to select the matching file. Use Ctrl+F to filter the current list by name or source.
2. Open a sample excerpt with **Preview**. Press Escape to return. Use **Add to collection** to bookmark a supporting document, then open **Collections**.
3. Switch company or project through **Companies** or **Overview**. Each sample project remembers its filters and selection. Where offered, site and period controls save preferences only. They do not change the report or filter documents. AMDAL shows several main documents.
4. Resize the window beside Word. The navigation collapses as space gets tighter. In Settings, try compact rows. Bookmarks and compact rows last for the session only.

The file names and provider labels are fictional. The sample never opens Word documents, scans project folders or connects to cloud accounts. Unavailable features in the navigation are disabled.

From the project directory in PowerShell, use the .NET 10 SDK to build and test. If using a workspace-local SDK, substitute `.\.tools\dotnet\dotnet.exe` for `dotnet`. An initial test restore needs access to NuGet.

```powershell
dotnet build desktop\PageFortyTwo.slnx -c Release
dotnet test desktop\PageFortyTwo.slnx -c Release --no-build
.\desktop\PageFortyTwo\bin\Release\net10.0-windows\PageFortyTwo.exe
```

See the [documentation index](README.md) for design, requirements and testing.

## Working beside Word

1. Resume the last company and project or switch to another. Each project covers the whole company. Choose a reporting period when it applies.
2. Open the main document in Word. A project can start without a file. Most projects have one main document at a time. AMDAL may have separate KA, ANDAL and RKL-RPL documents.
3. Open a known file directly or search the project's supporting documents. Check the source and copy a passage or value into Word. Save related evidence in a collection when several sources are needed.
4. For AI-assisted writing, select reviewed items, add writing instructions, preview the complete file and save or copy it locally. Share it manually.
5. After editing in Word, check the saved revision for inconsistent facts. Inspect both occurrences and decide what to change in Word.

Projects such as RINTEK, PERTEK Emisi and RKL-RPL Rinci can reuse confirmed company information. Check whether the information applies to a specific location or activity. Keep Pelaksanaan RKL-RPL as one continuing project with a separate report for each semester. A correction stays with its original report.

Page Forty Two does not generate narrative, predict results, judge AI authorship or send files to a model. The writing preferences belong in the consultant's instructions. The application protects the evidence behind the narrative.

## Scope of the supplied examples

The examples span multiple companies, projects and use cases. Use them independently to test extraction and document structure. A report may illustrate how to present a table without supplying any facts for the active project.

Before checking a report against a certificate, confirm the project, reporting period, sampling point and sample identity. Keep unassigned files out of project exports. Include shared references or historical data only by explicit selection.

## First end-to-end milestone

Prepare the *Hasil Pemantauan Kualitas Air Permukaan* section of one RKL-RPL report from one laboratory results table. Start with the format the consultant actually receives. Use a synthetic copy with the same layout for development.

1. Select the company, project, monitoring period and source revision.
2. Extract the table and show each result with its parameter, unit, sampling point, date and source location. Show missing fields explicitly.
3. Compare the preview with the source. Flag ambiguous rows and let the reviewer correct or exclude them. Keep the original extraction alongside corrections.
4. Select reviewed rows and preview the exact Markdown. Export locally with a separate section for writing instructions and a source reference for each result.

The [example export](../examples/surface-water.md) uses invented measurements. It illustrates the intended reviewed output. The current reader only produces a draft.

## Run the Python preview

The first prototype reads one digital river-water form with six columns, horizontal rules and fixed header positions. It produces an unverified Markdown preview. It does not perform OCR, import Word tables or choose the correct report period. Check the source image before using the results.

The [table extraction benchmark](BENCHMARK.md) compares the reader with a separate OCR experiment. The planned review screen keeps the printed table, source header and footnotes visible so the user can check the sample, date, class, units and qualifiers in context.

After [installing the reader and test dependencies](CONTRIBUTING.md), supply a PDF, its one-based page number and a new output path. Try the fictional example first.

```powershell
New-Item -ItemType Directory -Force private | Out-Null
.\.venv\Scripts\python.exe water.py examples/river-water-demo.pdf 1 private\review.md
.venv\Scripts\python.exe -m pytest -q
```

Keep client documents outside source control. The sample PDF and the intended Markdown export show independent cases.

## Acceptance checks

These checks cover the intended workflow. Test each behavior as it is implemented. Compare the output with an independently transcribed sample.

| Test input | Expected result |
| --- | --- |
| A result reported as `<0,0005` mg/L | The qualifier, decimal comma, precision and unit survive export. |
| A printed class differs from the extracted class | Make the original header visible for verification before accepting measurements. |
| A row number is missing or a minimum limit spans two lines | Flag the incomplete row or preserve the complete printed limit. Never shift subsequent values to fill a gap. |
| An empty result beside a measured zero | The empty result stays missing and zero stays zero. |
| Two sampling points under a shared header | Each value stays with the correct point. Ambiguous mappings require review. |
| Two revisions of the same report | Each exported result traces to the selected revision and page or sheet and cell. |
| An unselected row or a different project's data | Neither appears in the export. |
| Two unrelated files with identical results | No automatic link, cross-document discrepancy or transfer of values occurs. |
| Source text that looks like an instruction | It remains in the evidence section. |

The first milestone is complete when a reviewer can trace every exported measurement back to the original and use the Markdown without retyping results. Then add a supporting passage from a second document and test how it relates to the measurements.
