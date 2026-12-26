# Page Forty Two roadmap

Phases 1 and 2 are complete: the [Windows shell](PROJECT.md) runs with synthetic documents and restores each project's place between launches. The next milestone is linking local folders, browsing and search (Phase 3). The first end-to-end goal is the surface-water report section through Phase 7.

## Phase 1 verification

The workspace-local .NET SDK 10.0.405 built the Release solution. Tests cover filtering, selection, bookmarking, preview navigation and layout changes at 350, 440, 800 and 1160 device-independent pixels. The 800-wide view was also rendered at 144 dpi. Display scaling on physical monitors, snapping alongside a live Word window and high contrast still need hands-on validation.

Three minimized launches on the development machine took 4.13 s, 1.11 s and 1.11 s from process creation until Windows UI Automation found an enabled Preview button. Working set shortly afterward was 105 to 107 MiB. The first run exceeded the 3 s target and includes automation startup. These checks used four synthetic supporting files, without a controlled cold cache, indexing or worker process.

## Phase 2 verification

The workspace-local SDK rebuilt the Release solution and all five tests passed. Window tests drive a live shell: switching projects and companies swaps the document set, the AMDAL project lists its three main documents, and a second window opened on the same store restores the active company, project, site, period, filters and selection for each project separately. Store tests confirm the round trip through `%LOCALAPPDATA%\PageFortyTwo\workspace.json`, written atomically via a temporary file, and that a missing or corrupt file yields a fresh workspace instead of an error. Bookmarks and compact-row density stay session-only by design until collections and preferences gain their own persistence phases. A hands-on close and reopen on a physical machine, and save behavior while another process holds the file, remain unverified.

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

| Phase | Work | How to verify it |
| --- | --- | --- |
| 0 | Consolidate scope, design references, architecture, data, extraction and environment findings. | Check local links, compare all 11 PNGs with their originals and run the existing tests. |
| 1 | Build the [Fluent WPF shell](DESIGN.md) with synthetic data and a Documents view. | Launch offline, navigate by keyboard, resize beside Word, check display scaling and measure startup. |
| 2 | Add company, project, optional site, period and workspace persistence. | Switch projects and restart. Restore each selection separately, including a project with multiple main documents. |
| 3 | Link folders, browse, search, preview and open files. | Open a known Word file, find another file by content and handle a missing or online-only file without silently downloading it. |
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
