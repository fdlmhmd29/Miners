# Windows application architecture

The [Windows solution](../desktop/PageFortyTwo.slnx) contains a WPF desktop project, a separate [SQLite library](../desktop/PageFortyTwo.Storage/WorkspaceDatabase.cs) and xUnit tests. The [local workspace](../desktop/PageFortyTwo/LocalWorkspace.xaml.cs) opens a selected database and stores its full path in `%LOCALAPPDATA%\PageFortyTwo\workspace.local-path`. Restoring creates and opens a verified copy. The document demo loads only on request. The [workspace view model](../desktop/PageFortyTwo/Workspace.cs) holds fictional documents in memory, and the [workspace store](../desktop/PageFortyTwo/WorkspaceStore.cs) saves the active company, project, site, period, filters and selection per project to `workspace.json` under local application data. The [Python reader](../water.py) runs independently. The worker protocol and Word integration remain planned.

The sample saves settings in `%LOCALAPPDATA%\PageFortyTwo\workspace.json`. If that file is missing, it reads the previous `%LOCALAPPDATA%\Miners\workspace.json` when available. It leaves the old file unchanged.

## Decisions

The [local processing decision](ADR/0001-local-evidence.md) records the rationale for keeping evidence on the workstation. The [workspace identity decision](ADR/0002-workspace-identity.md) covers Phase 3A storage.

The [domain model](DOMAIN.md) separates decisions about workspaces, documents, evidence and report preparation within the same application. A real workspace selects a company, project and applicable period. A site can qualify evidence independently of that selection. The table below describes the target architecture.

| Part | Responsibility |
| --- | --- |
| C# and WPF on .NET 10, XAML and MVVM | One Windows interface with Fluent styling. View models manage selection, commands, progress and cancellation. |
| Desktop application | Own the active scope, file access, review decisions, consistency checks, export and all database writes. |
| Python extraction process | Read the selected source revision on demand and return structured observations and warnings. Keep parsing independent of the UI. |
| Local SQLite and FTS5 | Store [reviewed facts and their sources](DATABASE.md) and index searchable text. Filter search results by scope before display. |
| Microsoft Word | Remain the editor for the main DOCX. Open documents through Windows. Offer precise navigation through optional Word automation when available. |

Keep a single UI framework. Use individual Win32 or Windows App SDK features only for a demonstrated integration need. The desktop design requires no additional WinUI 3 or PySide6 interface, local HTTP server, cloud account, model service or vector database.

## Proposed implementation boundaries

The desktop executable uses built-in WPF controls and locally bundled [Microsoft Fluent icon paths](../desktop/PageFortyTwo/Icons.xaml) with the [MIT license](../desktop/PageFortyTwo/Fluent-Icons-LICENSE.txt). xUnit and FlaUI stay in their respective test and workflow projects. The Windows package includes Microsoft.Data.Sqlite and its [SQLite dependencies and notices](../desktop/PageFortyTwo/SQLite-NOTICES.txt).

1. The desktop app registers one or more local folders. Keep originals in place. Show unavailable files without attempting a background download. OneDrive and Google Drive enter through locally available files. A browser download can be assigned through Inbox.
2. The app identifies a revision from file contents and requests a specific page or range. A proposed first transport is UTF-8 JSON Lines over standard input and output. Include a protocol version, request ID, revision digest and selection. Keep diagnostics on standard error and exclude client content from routine logs.
3. The worker reads the requested bytes and returns the observed digest, reader version, text, locations and warnings. The desktop app rejects mismatched or incomplete responses. A cancelled or crashed worker leaves existing reviews intact. A late response cannot enter another project's active view.
4. The desktop app commits a validated extraction in one transaction. The reviewer decides what to accept. Only explicit selections from eligible reviews feed [the export](EXTRACTION.md).
5. For Word checks, use the saved DOCX revision. If precise navigation is unavailable, give the user a heading, excerpt or table location to find. Word automation failure must leave search, review and export usable.

## Responsiveness and resilience

Show the workspace before starting extraction. Load document lists incrementally, render requested pages on demand and limit cached pages. Run indexing and extraction away from the UI thread. Start with one extraction job at a time and measure before increasing concurrency.

Keep the database and disposable indexes in local application data outside synced project folders. Recheck file contents when a source changes or is relinked. Retain earlier review records. Treat copies, caches, indexes, backups and exports as sensitive local files. Never upload evidence or execute instructions found inside imported content.

Test desktop behavior with synthetic data and xUnit, reader behavior with pytest, and the process boundary with shared synthetic fixtures. Verify the packaged app offline on a clean Windows environment before release. See the [roadmap](ROADMAP.md) for acceptance checks.
