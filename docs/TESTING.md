# Test and acceptance plan

Use the [setup and test commands](CONTRIBUTING.md#run-the-checks) from the repository root. [GitHub Actions](../.github/workflows/checks.yml) runs pytest on Linux and xUnit plus a publish check on Windows. Use fictional records, disposable local folders and copies of test workspaces. Never point a recovery experiment at a working client folder.

## Automated checks

These groups map [requirements](REQUIREMENTS.md) to actual test names. Run the affected suite for each change. For a defect, show a failing case before fixing it.

| Group | Tests | What they check |
| --- | --- | --- |
| D1 | [WindowTests](../desktop/PageFortyTwo.Tests/WindowTests.cs) · `StartupUriCanConstructTheWindow`, `WorkspaceResizesAndKeepsSelection` | Local startup, same-name projects across companies, semester switching, renaming, archive and restore, restart, backup destination checks, recovery, failed company switch, missing and damaged files. Sample isolation, four widths, native action names, preference toggles via Windows UI Automation, focus outline, failed settings save, reset, bookmarks, long names, search and AMDAL previews. File operations use temporary paths directly. Windows dialogs need a hands-on check. |
| D2 | [WorkspaceTests](../desktop/PageFortyTwo.Tests/WorkspaceTests.cs) · `FilteringKeepsOnlyAVisibleSelection`, `BookmarksAreSessionOnlyAndRemovingTheLastClearsSelection`, `RestoresSelectionFiltersSiteAndPeriod` | Sample selection, filters, bookmark lifetime and saved context. A restored period label alone cannot establish file eligibility. |
| D3 | [WorkspaceStoreTests](../desktop/PageFortyTwo.Tests/WorkspaceStoreTests.cs) · `VisualPreferencesAreSeparateAndTolerateInvalidSettings`, `ReviewProfileCannotRedirectOrFallBackToUserSettings`, `FirstLaunchReadsOldWorkspaceAndSavesOnlyToNewFile`, `StoreRoundTripsAndToleratesAMissingOrCorruptFile` | Isolated review settings, JSON settings, previous app path and invalid input fallback. Database restoration is a separate test. |
| D4 | [WorkspaceDatabaseTests](../desktop/PageFortyTwo.Tests/WorkspaceDatabaseTests.cs) · `CompaniesAndSemestersSurviveRenamesAndRestart`, `InvalidSelectionsNeverChangeTheActiveProject`, `RestoringACompanyPreservesProjectArchiveDecisions` | Stable IDs, same names across companies, period ownership, archive, explicit reselection and isolation from sample settings. |
| D5 | [WorkspaceDatabaseTests](../desktop/PageFortyTwo.Tests/WorkspaceDatabaseTests.cs) · `BackupRestoresAnIndependentSnapshotAndNeverOverwrites`, `MissingForeignAndNewerDatabasesAreNeverReset`, `FailedSelectionAndInterruptedSchemaChangeRollBack`, `ARemovedSemesterRequiresReselectionAndBlocksBackup`, `IncompleteSchemaCannotBeRestored` | New-file recovery, missing destinations, write failure, rollback on disconnect, deleted semester and incomplete schema. The interrupted change is simulated. No production migration exists yet. |
| D6 | [FlaUI workflow](../desktop/PageFortyTwo.Workflow/Program.cs) | The packaged app creates a database via the Windows dialog, switches between identically named projects at two companies, checks accessible semester names, backs up, changes the selection, restores a separate copy and resumes it after process restart. Checks that the backup bytes remain unchanged and that larger text survives restart and resets without losing the semester. |
| P1 | [Reader tests](../tests/test_water.py) · `test_public_demo_matches_the_printed_sample`, `test_missing_is_not_zero` | Page, digest, sample, date, qualifier, printed unit, blank and zero. |
| P2 | [Reader tests](../tests/test_water.py) · `test_separate_limits_from_measurements`, `test_raised_text_stays_in_reading_order`, `test_unsupported_layout_or_ambiguous_row` | Limits, notes, text order, unexpected sample type, grid and numbering. |
| P3 | [Reader tests](../tests/test_water.py) · `test_wrong_header_or_scanned_page`, `test_invalid_page_number`, `test_cli_keeps_existing_review` | Header, missing text, page range and protection of an existing draft. |

### Preview 2 baseline

On 2026-12-27 in Jakarta, the Windows checkout of [Preview 2](https://github.com/fdlmhmd29/PageFortyTwo/tree/v0.1.0-preview.2) passed 7 xUnit and 8 pytest checks. A separate run of the reader on the fictional PDF preserved the less-than result, zero, blank and temperature unit. The digest in the draft matched the unchanged input. The [hosted run](https://github.com/fdlmhmd29/PageFortyTwo/actions/runs/52005928203) covered the Windows desktop and Linux reader. These results cover the sample workflows only.

## Consultant acceptance

A consultant performs user acceptance testing (UAT) using the same build that will be evaluated. Use a fresh test profile or a disposable copy. Each scenario below is pending until someone records the result. Mark unimplemented steps as blocked. A successful automated run does not count as a consultant pass.

| Scenario | Exercise | Expected result |
| --- | --- | --- |
| UAT-01 · Preview | After setup, disconnect from the network. Put the app beside a blank Word file. In the source build, choose **View sample**. Use Ctrl+K to find `peta`, preview it, press Esc, resize and switch to AMDAL. Switch back and restart. Try the [visual preferences](PROJECT.md#adjust-accessibility) in both views. Repeat at 100% and 150% scaling and in high contrast. | Selection and filters return to their own project. AMDAL has three main documents. Keyboard focus stays visible and actions remain reachable. |
| UAT-02 · Reader | Open the [fictional PDF](../examples/river-water-demo.pdf). Independently write down its three rows. Run the [reader walkthrough](../README.md#try-the-lab-reader) offline after setup. Repeat with the same output path. | Draft is unverified and identifies DEMO-01 on page 1. Compare the digest with `Get-FileHash examples/river-water-demo.pdf`. Verify `<0,0005 mg/L`, TSS `0 mg/L`, blank temperature and `°C`. The second attempt leaves the first draft intact. |
| UAT-03 · Phase 3A | Choose **Create workspace** in an unsynced folder. Create two fictional companies with identically named Pelaksanaan RKL-RPL projects and check **Report by semester** for each. Open both 2026 semesters in one project. Reopen Semester I, rename the project, archive and restore it, switch companies, return and restart. Try restoring a missing period. Also create a RINTEK project without a period. | No site or activity assignment. One continuing project retains two periods without duplicates. After explicit reselection, the project and Semester I return on restart. Missing saved periods require reselection. Archived records leave active results and return on restoration. Company and demo data remain separate. |
| UAT-04 · Phase 3A | Record counts and IDs for a disposable workspace. Use **Back up**, try an existing file and an unwritable location, then **Restore backup** to a new file. Move the restored file while closed and restart. The interrupted upgrade step stays blocked until a real migration exists. | A failed save is visible. A missing file stays missing. No partial upgrade is used. Compare restored IDs, counts, company, project and period links, and archived status with the baseline. Originals and the known-good backup remain untouched. |
| UAT-05 · Phases 3B–3E | Link a test folder. Find a local file by content, preview and open it. Repeat with a missing file, a cloud-only placeholder and a same-name file outside scope. | Open the right revision without changing it. Report unavailable files without downloading them. Exclude the wrong scope. |
| UAT-06 · Phases 4–7 | Use a synthetic table with two sampling points, a split limit, an ambiguous row and instruction-like source text. Correct one reading, exclude another and replace the source. Try a previous semester's reading and a shared permit for facility A when describing facility B at the same company. | Block ambiguous mappings and stale reviews. Retain raw readings and correction history. Historical and shared items require explicit selection. The permit cannot establish a fact about B. Check every value and location against the original. Imported instructions stay in evidence. Saved Markdown matches the preview. |
| UAT-07 · Phase 8 | Change the same site's facility area on the first page and leave an older figure in a later table. Include a different site's area. Correct the mismatch in Word and recheck. | Show both matching-context locations, leave unrelated values alone and clear the finding after the correction. No automatic edits. |
| UAT-08 · Phase 9 | Create a document from a blank template, with an unrelated message unassigned in Inbox. | The new file contains neither the other company's data nor the unassigned message. The template is unchanged. |
| UAT-09 · Phase 3C | Link a Semester I report, then a correction to that report. Switch to Semester II before it has a file. Link a different report with the same filename in another folder. Switch back and restart. Check AMDAL separately. | Semester II starts empty. Each period opens only its own main report and the heading matches. Both revisions stay in Semester I. AMDAL retains its distinct KA, ANDAL and RKL-RPL documents without creating a monitoring project. |
| UAT-10 · Before enabling diagnostics | Follow the [local diagnostics checks](SECURITY.md#local-diagnostics-requirements) with fictional markers and simulated failures. Preview, save and clear the records. | Only permitted fields appear. No marker reaches diagnostics or the export. Verify local deletion, bounded retention and no automatic transmission. |

### Record one result per scenario

Copy this table into an issue or release note. Keep private findings in the [security channel](SECURITY.md). Include only synthetic observations in public records.

| Build and environment | Scenario and requirement | Reviewer and date | Observed result | Pass, fail or blocked | Follow-up and retest |
| --- | --- | --- | --- | --- | --- |
| | | | | | |

## Packaged workflow

D6 runs separately from xUnit. Use a Windows desktop with the .NET 10 SDK and an unlocked session. Close sensitive applications before a screen review. Run only a trusted ZIP built from the same checkout. Older versions may open your normal workspace. Do not interact with the automated windows.

From the repository root, follow the [Windows candidate instructions](CONTRIBUTING.md#build-a-windows-candidate), then run the following in PowerShell.

```powershell
$zip = Get-ChildItem "dist/$(git rev-parse HEAD)" -Filter *.zip -File
if ($zip.Count -ne 1) { throw 'Expected one Windows candidate.' }
dotnet run --project desktop/PageFortyTwo.Workflow -c Release -- $zip.FullName
```

Add `--manual` after the ZIP path for a consultant session. After the automated check finishes, the app opens the restored copy again with **Temporary review** in the title bar. The runner removes the temporary files when the review window closes. Use fictional records only. The native file picker can still access other folders. Never open a working database during this exercise.

| Hands-on check | Expected result |
| --- | --- |
| **UAT-03** · Switch from PT Contoh to PT Kedua and back. Choose Pelaksanaan RKL-RPL each time. | PT Kedua has only Semester I 2026. PT Contoh resumes Semester II 2026 and also offers Semester I. The project name stays the same. |
| **UAT-03** · Rename, archive and restore a project. Try a long company name beside Word. | Other companies keep their own records. After selecting the restored project, the periods remain available. |
| **UAT-04** · Use **Back up** with a new name, rename a company, then **Restore backup** to another new file. Retry a backup with the same destination. | The recovered copy shows the earlier name. The app refuses to overwrite the existing backup. |
| **UAT-01** · Follow the [native interface review](#native-interface-review) in both local and sample views. | Keyboard navigation and focus are clear. The semester control announces the year and semester without an internal identifier. |

These exercises cover parts of the [acceptance scenarios](#consultant-acceptance). Record observations in the results table. Leave untested steps pending and real upgrades blocked until a migration exists.

## Native interface review

Run the WPF tests on Windows from the repository root. For fresh local captures use a new output directory and the fictional workspace. Review the images before updating the references in `design/screenshots`.

```powershell
$env:PAGEFORTYTWO_SCREENSHOTS = (New-Item -ItemType Directory -Path ".tools/review-$([guid]::NewGuid())").FullName
try {
    dotnet test desktop/PageFortyTwo.slnx -c Release --filter FullyQualifiedName~WindowTests
} finally {
    Remove-Item Env:PAGEFORTYTWO_SCREENSHOTS
}
```

Compare the 350, 440, 800 and 1160 unit layouts. The 800 unit capture uses 144 dpi. Inspect company and period visibility, file icons, action labels, keyboard focus and clipping. For a narrow window, check that the main preview's tooltip and accessible name identify the file.

For **UAT-01**, use [Accessibility Insights for Windows FastPass](https://accessibilityinsights.io/docs/windows/getstarted/fastpass/) on the running fictional workspace. Scan the local workspace, Accessibility, new project editor, sample Documents and Overview separately. Toggle each setting with Space. Confirm larger labels fit beside Word and the enhanced outline follows Tab without lingering. Press Esc to return to the originating button. Check reduced motion on a semester drop-down. With Windows high contrast active, verify the app preserves it through reset. In the keyboard pass, tab to the list, change selection with the arrow keys, add and remove a bookmark, then open a preview and return with Esc. Check that the active control remains visible and reachable. Repeat at the specified display scales and in high contrast. Record the screen, width, failing control and observed behavior. Keep scan files private. A passing automation peer test or static capture cannot establish keyboard usability.

## Performance

Use the [provisional targets](ROADMAP.md#performance-targets-to-validate). Record hardware, OS, display scale, dataset size, power mode and cache state. Time launch until the first usable action, then repeat launches and report individual cold and warm results separately. For searches and project switches, time until usable results appear. Measure idle CPU and memory after background tasks settle. Include any worker. Report conditions and misses alongside the numbers.

## Release checks

1. Match the release commit to a successful [Checks run](https://github.com/fdlmhmd29/PageFortyTwo/actions/workflows/checks.yml). Verify the build version, changelog, license, third-party notices and source link.
2. Follow the [candidate instructions](CONTRIBUTING.md#build-a-windows-candidate). Verify the checksum and inspect the packaged files for client material. Extract into a clean folder, launch the executable, create and reopen a fictional local workspace, then choose **View sample**, check Settings and preview a fictional document. Record the runtime and whether a clean machine was tested.
3. Link the applicable UAT results and flag anything unverified. Apply the [completion criteria](SDLC.md#what-counts-as-done). A sample-only preview must describe its limits.
4. Publish the ZIP, SHA-256 checksum and corresponding source at the same tag. Download again, compare the hash and check the source archive. Record failures and verify any correction.
