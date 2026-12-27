# Page Forty Two roadmap

Phases 1 and 2 delivered a [Windows preview](PROJECT.md) with synthetic documents and saved preferences. Consultant acceptance remains pending. The next milestone is Phase 3A, creating workspaces that can survive renames and restarts. The first end-to-end goal is the surface-water report section through Phase 7.

Follow the [development lifecycle](SDLC.md) for each milestone. The [requirements register](REQUIREMENTS.md) maps outcomes to [tests and acceptance scenarios](TESTING.md). See the [changelog](CHANGELOG.md) for shipped features.

## Phase 1 verification

The workspace-local .NET SDK 10.0.405 built the Release solution. Tests cover filtering, selection, bookmarking, preview navigation and layout changes at 350, 440, 800 and 1160 device-independent pixels. The 800-wide view was also rendered at 144 dpi. Display scaling on physical monitors, snapping alongside a live Word window and high contrast still need hands-on validation.

Three minimized launches on the development machine took 4.13 s, 1.11 s and 1.11 s from process creation until Windows UI Automation found an enabled Preview button. Working set shortly afterward was 105 to 107 MiB. The first run exceeded the 3 s target and includes automation startup. These checks used four synthetic supporting files, without a controlled cold cache, indexing or worker process.

## Phase 2 verification

Window tests switch between sample companies and projects, verify three AMDAL main documents and reopen a second window against a temporary settings file. Store tests cover saved preferences, reading the older workspace path and fallback when the file is missing or corrupt. The app writes settings through a temporary file. Bookmarks and compact rows last for one session.

The preview saves site and period choices without filtering evidence by them. A hands-on restart, locked-file behavior and real record isolation remain unverified. See the [Preview 2 checks](https://github.com/fdlmhmd29/PageFortyTwo/actions/runs/52005928203).

## Phase 0 environment before installing the local SDK

Checked on 26 December 2026 in the project workspace. This snapshot records what the checks could establish on this machine.

| Area | Observed | Implication |
| --- | --- | --- |
| Windows | Windows 11 Home Single Language, 64-bit, build 26300 | Test the layout on this system with Word beside Page Forty Two. |
| .NET | Core and Windows Desktop runtimes 10.0.16. `dotnet --list-sdks` returned no entries. | The first WPF build needs the .NET 10 SDK. The desktop runtime alone cannot compile it. |
| Build tools | MSBuild was absent from PATH. The Visual Studio discovery tool was absent from its standard location. | Visual Studio workload availability is unconfirmed. Start by verifying the SDK and WPF build from the command line. |
| Word | Registered application and executable found | Opening a document and navigating through automation remain untested. |
| Python | Project environment has Python 3.12.16, PyMuPDF 1.28.2 and pytest 9.2.0 | All seven existing synthetic tests passed. Use the project environment for the prototype. |
| SQLite | Python's SQLite 3.55.0 created an in-memory FTS5 table | Verify FTS5 separately in the chosen .NET provider. |
| Git | Git 2.56.1.vfs.0.1 available. This directory is outside a Git work tree. | No repository was initialized. Keep client materials excluded if version control is set up. |

## Milestones and exit checks

Phase 2.5 adds [pull request checks and Windows packaging](CONTRIBUTING.md), [maintenance](SDLC.md#maintenance) and [diagnostics requirements](SECURITY.md#local-diagnostics-requirements). Check that main requires both jobs, security scans are active and a clean Windows candidate matches its checksum. Publication remains manual. The next application milestone is Phase 3A.

The first part of 3A is [SQLite storage review](DATABASE.md#phase-3a-storage-review). The WPF preview still uses the sample workspace. Desktop integration, backup controls and consultant acceptance follow storage review.

| Phase | Work | How to verify it |
| --- | --- | --- |
| 0 | Consolidate scope, design references, architecture, data, extraction and environment findings. | Check local links, compare all 11 PNGs with their originals and run the existing tests. |
| 1 | Build the [Fluent WPF shell](DESIGN.md) with synthetic data and a Documents view. | Launch offline, navigate by keyboard, resize beside Word, check display scaling and measure startup. |
| 2 | Switch sample workspaces and persist preferences. | Switch projects and restart. Restore each selection separately, including a project with multiple main documents. |
| 3A | Create, rename, archive and restore companies and company-wide projects in local SQLite. Keep reporting periods within their project. | Verify semester selection, separation from samples, repeated names, restart, failed saves and recovery using UAT-03 and UAT-04. |
| 3B | Link existing local and synced folders. | Keep originals in place and identify missing or online-only files without silent downloads. |
| 3C | Assign document roles and explicit project links. Link each Pelaksanaan RKL-RPL report and its revisions to its semester. | Check empty semesters, corrections and multiple AMDAL documents with UAT-09. Verify deliberate reuse while keeping companies and periods separate. |
| 3D | Preview files and open originals. | Open a known report in Word and check that previewing a file leaves it unchanged. |
| 3E | Add scoped filename and content search. | Find a synthetic passage in scope and exclude the same passage in an unrelated project. |
| 4 | Connect the Python reader on demand. | Verify version and page identity, cancel a job and recover from a worker crash or stale response without partial data. |
| 5 | Review extraction against the source. | Reconcile an independently transcribed synthetic table, record corrections and block ambiguous mappings. |
| 6 | Add master facts, usage history and explicit project links. | Reuse a verified fact within a company. A revision triggers recheck. Unrelated matching values stay separate. |
| 7 | Build collections and Context Builder. | Export the selected reviewed rows, trace every value and compare the saved Markdown with the preview. Repeat with a supporting passage. |
| 8 | Check saved Word documents. | Detect a changed figure in one of two locations. Distinguish intentional differences and periods. Recheck a revised document. |
| 9 | Add reusable blank DOCX templates, Inbox and references. | Generate a fresh file without modifying the template or carrying over another company's data. Keep unassigned messages out of exports. |
| 10 | Validate performance, recovery, backup, upgrade and installation. | Install on a clean Windows system, run offline, restore a backup and recover from a failed import or migration. |

## Performance targets to validate

These are provisional targets. For benchmarks, record hardware, display scaling, sample corpus, cache state and repeated timings. Measure memory across the desktop and any active worker. Separate local search from extraction and external application startup.

| Action | Target |
| --- | --- |
| Cold / warm launch to usable workspace | Under 3 s / 1.5 s |
| Switch an open view or add a collection item | Under 100 ms |
| Switch projects or return indexed search results | Under 300 ms |
| First preview of an indexed local document | Under 500 ms |
| Scrolling on a 60 Hz display | Aim for 60 fps |
| Idle after background work finishes | Under 300 MB and 1% CPU |

Measure the first shell before expanding the feature set. Repeat with a representative synthetic project after adding search, extraction and review. Track time to a correctly reviewed table alongside interface speed.
