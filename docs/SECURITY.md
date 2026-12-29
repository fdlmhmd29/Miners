# Security and privacy

## Report a vulnerability privately

Use [Report a vulnerability](https://github.com/fdlmhmd29/PageFortyTwo/security/advisories/new) while signed in to GitHub. You can also start from the [Security tab](https://github.com/fdlmhmd29/PageFortyTwo/security). If the form is unavailable, request a private contact through a public issue without disclosing any details of the problem.

Include the affected version or commit, operating system, expected behavior, impact and a minimal reproduction using invented data. Keep client documents, credentials, full paths, screenshots of real projects, settings files and raw logs out of reports, including private ones. Report unexpected cross-company access, unintended disclosure or destructive changes privately.

The maintainer should acknowledge the report privately, identify affected versions, reproduce with synthetic inputs, coordinate a fix and regression check, and provide safe upgrade or recovery instructions. Public notes should describe affected versions and mitigations without exposing private material. For ordinary usability issues, use the [issue templates](https://github.com/fdlmhmd29/PageFortyTwo/issues/new/choose).

## Current preview

Use the [most recent preview](https://github.com/fdlmhmd29/PageFortyTwo/releases) for reproduction when safe. Include the original affected version. The project has no long-term support schedule.

- Accessibility preferences contain five switches in `%LOCALAPPDATA%\PageFortyTwo\workspace.visual.json`. The temporary review stores its own copy. A failed save leaves the switches usable for that session and shows a warning.
- The sample workspace uses fictional documents. It stores search text, filters, names and selections in plain JSON at `%LOCALAPPDATA%\PageFortyTwo\workspace.json`. It can read the older `%LOCALAPPDATA%\Miners\workspace.json` on first launch. Keep real details out of sample searches.
- Missing or unreadable sample settings can result in a fresh state. The demo may retry failed saves without warning. Keep sample settings disposable.
- The source build stores local names, reporting periods and selections in an unencrypted SQLite file. The full path is plain text in `%LOCALAPPDATA%\PageFortyTwo\workspace.local-path`. Closing the app and removing that pointer stops automatic reopening. Keep databases and backups in private, unsynced folders. Use fictional names only. The app cannot detect every synced folder.
- **Back up** and **Restore backup** require new destinations. Restore opens a separate copy. If the last workspace fails verification, preserve it and open a known-good file or restore a backup. No automatic upgrade runs.
- The [standalone reader](../water.py) opens a PDF and writes an unverified Markdown file to the requested path. A draft can contain sample identifiers, results and a source digest. Keep inputs and outputs in a private local folder. Cloud sync software may copy files even when the app works offline.
- The Windows ZIP is unsigned. Check its hash against the published checksum to detect a mismatch. A checksum alone does not establish publisher identity.

## Temporary workflow review

The [FlaUI runner](TESTING.md#packaged-workflow) executes a Windows ZIP from the current build. It launches the app with a per-run `PAGEFORTYTWO_REVIEW_ID` and keeps the workspace, sample settings and last path in a temporary folder. The ID must be a GUID in 32-digit format. Review settings skip normal and legacy profile files. The runner verifies the temporary title before interacting with the window. The runner removes its own folder after the app exits. An interruption can leave files in the temporary directory.

This profile separates settings. It cannot restrict Windows file access or prevent a reviewer from opening a real file. Run trusted builds with fictional inputs only. Keep Accessibility Insights reports and screenshots private.

## Risks to check before real use

These are design requirements for upcoming work. Each check uses fictional data.

| Risk | Control to implement and verify | Check |
| --- | --- | --- |
| Two companies have similarly named records | Validate company, project and applicable period when restoring, searching, collecting and exporting. Check location and activity restrictions on individual evidence. Reject unresolved links. | WS-03, UAT-03 and UAT-06 |
| A write or upgrade fails | Keep the last good data, show the failure, protect backups and restore to a separate location before switching. | REL-01 and UAT-04 |
| A source changes or is unavailable | Preserve originals, check the revision before reuse and require deliberate retrieval of cloud-only files. | SRC-01, UAT-05 and UAT-06 |
| A table is ambiguous or a document contains instructions | Preserve uncertainty and the original reading. Treat imported text as data. Do not execute document content or promote it into writing instructions. | REV-01, OUT-01 and UAT-06 |
| Client information leaves the workspace | Exclude private content from diagnostics and public artifacts. Show exactly what will be copied or saved. Keep external sharing a user action. | PRIV-01 and UAT-06 |

## Privacy checks

When a change introduces a file reader, database, external call, diagnostic event or workflow permission, identify what it can read, where the information could go and how a failed operation is contained. Include a failed or unauthorized input in the test plan. Review client material separately from GitHub's credential checks.

Before a commit or release, inspect staged paths, diffs and archive contents. Check screenshots, sample metadata and test output for identifying details. Keep client files, real database copies, caches, drafts and backups outside the repository. Ignore rules are a second line of defense.

If exposure or corruption is suspected, pause affected exports and sharing. Identify the affected revision and recipients privately. Preserve the original and last known-good copy, restrict access, and coordinate recovery with the data owner. Confirm the corrected behavior using the [test plan](TESTING.md) before resuming the affected workflow.

For real workspaces, plan retention and deletion with the data owner. Distinguish removing a link, archiving a project, clearing local records and deleting an original file. Document backup locations and how long copies are retained. No retention period is assumed.

## Local diagnostics requirements

Diagnostics are planned under PRIV-01. Keep them local with no automatic uploads. Allow only fixed operation names, coarse error codes, elapsed time, aggregate counts and build version. Exclude paths, searches, document text, identifiers, values, raw exceptions and credentials. Bound local retention and provide a clear action to erase records. Any export requires a visible preview and an explicit local save.

Before enabling diagnostics, use a synthetic company name, path and measurement as markers. Force a failed save and a failed extraction, then inspect stored records and the exported file. Verify the markers are absent, the failure category is useful, clearing works and no network request is made. Track this in [UAT-10](TESTING.md#consultant-acceptance).
