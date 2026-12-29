# Changelog

Dates use the GitHub publication time in UTC. Both published builds are Windows previews with fictional workspaces. The Python reader runs separately.

## Unreleased

- Added [accessibility settings](PROJECT.md#adjust-accessibility) for contrast, larger text, focus outlines and drop-down motion. Fixed navigation back to Documents after opening Settings in a narrow window.

- Fixed the accessible semester name so Windows reads the label without an internal record ID. Added a [packaged workflow check](TESTING.md#packaged-workflow) and a temporary review workspace.

- Added local Windows workspaces with company and project creation, renaming, archiving and restoration. One Pelaksanaan RKL-RPL project remembers its semesters. Backups restore to a new file. Use fictional records only. Choose **View sample** for the existing document demo.

- Improved the visibility of the active company and distinguished selected files from bookmarks. Added accessible names for document and collection actions, plus a [native design review workflow](DESIGN.md#reviewing-the-workspace).

- Added an isolated SQLite library and recovery tests for companies, projects and semester selections. The Windows package includes the SQLite runtime and notices.
- Added Ruff and .NET analyzer checks, automated Windows candidate packaging and SHA-256 generation. Documented maintainer review, maintenance and privacy checks for future local diagnostics.

- Added a [domain model](DOMAIN.md) and [English–Indonesian glossary](GLOSSARY.md) for company-wide projects, semester reports and evidence reuse. Updated the planned acceptance checks.
- Documented the [development lifecycle](SDLC.md), linked [requirements](REQUIREMENTS.md) to automated and consultant checks, and defined the scope of Phase 3A.
- Added [private vulnerability reporting instructions](SECURITY.md) and a process for recording architecture decisions.

## [0.1.0-preview.2](https://github.com/fdlmhmd29/PageFortyTwo/releases/tag/v0.1.0-preview.2) · 2026-12-26

- Released the original project code under [AGPL-3.0-only](../LICENSE). Added the license notice in Settings, package metadata and source and license information in the Windows download.
- Included separate MIT notices for Fluent icons and the .NET app host. [Changes since Preview 1](https://github.com/fdlmhmd29/PageFortyTwo/compare/v0.1.0-preview.1...v0.1.0-preview.2).

## [0.1.0-preview.1](https://github.com/fdlmhmd29/PageFortyTwo/releases/tag/v0.1.0-preview.1) · 2026-12-26

- Published the first Windows preview with sample company and project switching, multiple main documents, filtering, previews and session bookmarks.
- Saved workspace preferences locally and supported reading earlier Miners preferences.
- Provided a separate digital river-water reader, [fictional example](../examples/river-water-demo.pdf), [benchmark](BENCHMARK.md) and automated Windows and Linux checks.
- This release preceded the project-wide license. Use Preview 2 or later for the licensed source.
