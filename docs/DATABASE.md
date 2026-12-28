# Evidence and project records

The [domain model](DOMAIN.md) defines the business rules and the [glossary](GLOSSARY.md) defines the terms. The table below describes the intended scope across phases.

## Phase 3A storage review

[WorkspaceDatabase](../desktop/PageFortyTwo.Storage/WorkspaceDatabase.cs) implements schema version 1 for companies, projects, semesters and their selection. The [desktop workspace](../desktop/PageFortyTwo/LocalWorkspace.xaml) asks for a private local file in an existing directory. Files and backups are unencrypted. Use invented records and keep them outside source control and sync folders. No sample JSON is read or imported.

- Create reserves a new path. Open requires a recognized existing file. Unsupported versions, incomplete tables and broken foreign keys stop opening. No automatic upgrades run.
- A project explicitly uses semesters or has no period. Opening a semester selects it in the same transaction. Selecting a periodic project again resumes its last valid semester. With no previous choice, explicitly open a semester. Each project preserves its own choice.
- Archiving removes the affected active selection. Restoring the company preserves each project's archive state. Selecting a restored project requires an explicit action.
- Backup creates and checks a temporary copy before moving it to a new destination. Restore reads a backup in read-only mode and creates another checked copy at a separate path. The desktop opens that copy and asks the user to check its selection. Failures appear in the workspace.

Run the storage checks with `dotnet test desktop/PageFortyTwo.slnx -c Release --filter FullyQualifiedName~WorkspaceDatabaseTests`. See [D4 and D5](TESTING.md#automated-checks). The [package script](../scripts/package.ps1) checks the runtime files and license notices.

## Ownership and reuse

| Record | Meaning and relationship |
| --- | --- |
| Company | Owns its projects and company-specific facts. Site and activity details can qualify individual records. |
| Project | Belongs to one company and covers the whole company. No site or activity assignment. Can exist before files are attached and link to several folders. |
| Reporting period | Belongs to one project when reporting is periodic. In a continuing Pelaksanaan RKL-RPL project, each year and semester pair identifies one period within that project. |
| Report | A deliverable in a project and, where applicable, a period. Pelaksanaan RKL-RPL has a separate report for each semester. A period can be empty before its report is created. |
| Source | A file, message, pasted excerpt or manual entry with its origin and availability. Inbox items start unassigned. |
| Project link | Assigns a source to a project and its role there, such as main, supporting, historical or reference. Records any relevant report, period and explicit sharing decision. A main document's report and period must match the selected project and each other. AMDAL may have multiple main documents. |
| Revision | Identifies a particular source version by content digest and records the available path, capture time and revision label. Multiple revisions can belong to one reporting period. |
| Evidence item | A passage, table row, cell or observation tied to a revision, its location and extraction run. Preserve raw text, qualifiers, units and missing fields. |
| Review | Records a decision, correction, reason and time against a specific item. Earlier readings and decisions remain available. |
| Master fact | A named value in a user-defined category with company, optional site or project, effective dates, supporting reviews and usage history. |
| Collection | An ordered selection of items for a project and optional period. A bookmark can point to a document awaiting review. |
| Export | A local snapshot of the chosen review versions, ordering, instructions, disclosure settings and exact exported text. |
| Check finding | Connects two document locations or a document location and a reviewed fact. Stores the comparison context, revisions and disposition. |

**Example.** A company keeps a permit in its RKL-RPL folder. To use it for RINTEK, the consultant confirms the applicable site and validity, then adds a project link to that permit. The file stays where it is. The RINTEK collection still requires an explicit selection. Another company's identically named permit remains separate.

## Integrity rules

1. A matching filename, directory, hash or value never establishes a business relationship. File identity and permission to use the evidence are separate decisions. Only explicitly designated general references can be considered outside a company.
2. Confirm company, project and applicable period. For comparisons and exports, also check the evidence's location, activity and sampling identity where relevant. Historical evidence retains its original period.
3. Store values as printed text. Optional parsed numbers support comparison only. Missing, unreadable, qualified and measured values remain distinguishable. Preserve the original and corrected versions of a value.
4. A changed source creates a new revision. Flag dependent reviews, facts and findings for recheck. Keep selected historical revisions identifiable. A missing original must be visible to the user. A digest alone cannot recover a replaced file.
5. Keep an intentional difference tied to the two reviewed occurrences. When either changes, check the new pair again. Keep existing exports reproducible without substituting a later fact or source.
6. Derive full-text search entries from scoped records. Rebuilding the index must leave decisions, links and export history intact. Revalidate scope and review state at export even after a successful search.

## Recovery checks

Use foreign keys and transactions for related changes. Back up the database before migrations and test restoring it. An interrupted import must leave no partial set of approved rows. A relinked file with different contents must start a new revision. Confirm that a restored collection still points to the same reviewed evidence and reports any unavailable originals.
