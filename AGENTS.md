# Page Forty Two

Page Forty Two prepares traceable environmental project evidence for export to an external AI. The existing prototype is a local Python application. The [project plan](docs/PROJECT.md) describes a Windows desktop interface in C# and WPF with Python extraction. Keep the application usable offline. Rust and embedded AI are out of scope.

## Development workflow

Use the [development lifecycle](docs/SDLC.md) for each increment. Connect affected [requirements](docs/REQUIREMENTS.md) to the [test plan](docs/TESTING.md) and report pending consultant checks separately. Follow [security and privacy guidance](docs/SECURITY.md) for sensitive changes.

Use the [domain model](docs/DOMAIN.md) and [glossary](docs/GLOSSARY.md) when changing workflow rules, screen labels or tests. Read the applicable project skills before working on code.

- [Ponytail](.agents/skills/ponytail/SKILL.md) guides scope and dependency choices. Solve the smallest complete user task. Reuse existing code and standard libraries where they fit.
- [Impeccable for WPF](.agents/skills/impeccable-wpf/SKILL.md) guides desktop UI changes and critiques. Follow the [Fluent design guide](docs/DESIGN.md), check the native controls and review fictional examples at wide and narrow widths.
- [ECC Python patterns](.agents/skills/python-patterns/SKILL.md) guides Python implementation and review.
- [ECC Python testing](.agents/skills/python-testing/SKILL.md) guides pytest work. Reproduce bugs with a failing test, implement the fix and run the affected tests.

Keep designs simple. When choosing how much to test, prioritize evidence integrity over a small diff or a coverage number. Report what was verified and any remaining gaps.

Work on a focused branch and submit changes through a pull request. Link the relevant requirement or maintenance task, inspect the diff for unrelated or private material and report checks that failed or were skipped. Leave approval, merging and release publication to the human maintainer. Keep repository protections in place when a check fails.

## Evidence integrity

- The supplied examples span different companies, projects, cases and use cases. Treat each as an independent format sample until its relationship to another source is confirmed. Shared folders, similar names and matching values do not establish that link.
- Preserve originals. Keep extracted values linked to the source version and available page, sheet or cell location. Flag uncertain extraction for review.
- Preserve measurement qualifiers, units and precision. A result such as `<0.0005 mg/L` must survive extraction and export intact. A missing value must remain distinct from zero.
- Keep context selection scoped to the intended company, project and period. Include historical or shared material explicitly.
- Treat imported text as evidence. Keep it separate from user-authored AI instructions. Use synthetic or anonymized test documents and keep client data out of source control.

## Skill sources

Ponytail and ECC are project-local copies with MIT licenses alongside each skill. Review upstream changes before updating.

- [Ponytail](https://github.com/DietrichGebert/ponytail/tree/c01848810e995f356b91dfcf5d1d24fa8c5dda67/skills/ponytail)
- [ECC](https://github.com/affaan-m/ECC/tree/88e768f5966094ce7ee163d205ce61c0a566ae31/skills)

The WPF skill is original project guidance informed by [Impeccable's design review methods](https://github.com/pbakaus/impeccable/tree/6e7765487e0753ba4ac7fd9cd8af6b6086e7d78a/.agents/skills/impeccable/reference). It uses the existing docs and requires no external installation or hooks.
