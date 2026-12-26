# Evidence and project records

This is a logical design for local SQLite storage. It describes the relationships the application needs to preserve. Table definitions and migrations belong to implementation.

## Ownership and reuse

| Record | Meaning and relationship |
| --- | --- |
| Company | Owns its projects and reusable facts. An optional site or activity distinguishes business operations. |
| Project | Belongs to one company. Can be linked to several folders and have one or more main documents. |
| Reporting period | Optional project context with a label and applicable dates. A semester is typical for Pelaksanaan RKL-RPL. |
| Source | A file, message, pasted excerpt or manual entry with its origin and availability. Inbox items start unassigned. |
| Project link | Assigns a source to a project and its role there, such as main, supporting, historical or reference. Records the applicable period and any explicit sharing decision. |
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
2. Confirm project membership, site when relevant, period and sampling identity before comparing records or exporting. A historical item keeps its original period even when selected for a current comparison.
3. Store values as printed text. Optional parsed numbers support comparison only. Missing, unreadable, qualified and measured values remain distinguishable. Preserve the original and corrected versions of a value.
4. A changed source creates a new revision. Flag dependent reviews, facts and findings for recheck. Keep selected historical revisions identifiable. A missing original must be visible to the user. A digest alone cannot recover a replaced file.
5. Keep an intentional difference tied to the two reviewed occurrences. When either changes, check the new pair again. Keep existing exports reproducible without substituting a later fact or source.
6. Derive full-text search entries from scoped records. Rebuilding the index must leave decisions, links and export history intact. Revalidate scope and review state at export even after a successful search.

## Recovery checks

Use foreign keys and transactions for related changes. Back up the database before migrations and test restoring it. An interrupted import must leave no partial set of approved rows. A relinked file with different contents must start a new revision. Confirm that a restored collection still points to the same reviewed evidence and reports any unavailable originals.
