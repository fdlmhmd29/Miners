# 0002. Identify workspaces independently of their display names

**Proposed for Phase 3A.** No schema or migration has been implemented.

## Context

[WorkspaceStore](../desktop/PageFortyTwo/WorkspaceStore.cs) keeps preview settings in a dictionary keyed by company and project names. [Workspace](../desktop/PageFortyTwo/Workspace.cs) restores a matching filename or selects the first visible item. This is convenient for a fixed demonstration. A rename, repeated name or missing record can make that fallback unsafe for real evidence.

## Proposal

Give each company, project and reporting period a stable local identifier in the planned [SQLite model](../DATABASE.md). A project belongs to one company and applies company-wide. For Pelaksanaan RKL-RPL, enforce uniqueness of year and semester within each project. See the [domain model](../DOMAIN.md).

Validate parent relationships before saving or restoring a selection. Keep demonstration settings, including site choices, separate from real records. If a saved identity cannot be resolved, ask for a valid selection before using evidence. Archive and restore records with their identities intact.

## Alternatives and consequences

Continuing with name keys would couple identity to edits. Folder paths also change and a folder can contain unrelated files. Stable identifiers require explicit relationships, migration checks and a way to handle unavailable records. They do not establish whether evidence is applicable.

## Decision test

Before deciding, use **UAT-03** and **UAT-04** in the [test plan](../TESTING.md) to evaluate the design against repeated names, archive and restore, stale selections and an interrupted upgrade. Record the outcome here. The preview's search history must never create real companies or links automatically.
