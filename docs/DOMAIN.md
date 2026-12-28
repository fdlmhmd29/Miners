# How environmental reporting work fits together

Page Forty Two uses domain-driven design (DDD) to express the consultant's workflow in shared language and testable rules. Use this model when naming screens, writing acceptance tests or changing the [storage design](DATABASE.md). The [glossary](GLOSSARY.md) gives the English and Indonesian terms.

## Confirmed workflow

- A project belongs to one company and covers the whole company. Even when the company has several sites or activities, creating a project requires no site or activity assignment.
- Pelaksanaan RKL-RPL continues across semesters. Each semester has its own report within the same project.
- Most projects have one main document at a time. AMDAL can have several, such as KA, ANDAL and RKL-RPL. A project can start before any file exists.
- A source kept in one project's folder may support another project at the same company. The consultant confirms where it applies.

### One fictional company

```text
PT Contoh
├── Pelaksanaan RKL-RPL                 one continuing project
│   ├── Semester I 2026
│   │   └── Report I
│   │       ├── Revision 1
│   │       └── Revision 2              correction to Report I
│   └── Semester II 2026
│       └── Report II
├── AMDAL
│   ├── KA
│   ├── ANDAL
│   └── RKL-RPL                         one AMDAL document
└── RINTEK
    └── Technical report
```

The RKL-RPL document inside AMDAL and the ongoing Pelaksanaan RKL-RPL project have different purposes. A matching phrase in their titles cannot link them. A permit covering only one facility still needs a location and validity check before reuse, even in a company-wide project.

## Responsibility boundaries

These four proposed bounded contexts describe which part of the application owns each decision. They can share the same desktop application and local database.

| Context | Owns | What another context may rely on |
| --- | --- | --- |
| Workspace management | Companies, projects, their reporting periods and archive status | A validated company and project, plus a period when applicable. A remembered selection is a preference. |
| Document management | Reports, source identity, revisions, links and main or supporting roles | The specific revision and its explicit relationship to a project and, where applicable, reporting period. |
| Evidence review | Observations, original readings, locations, corrections, decisions and reusable facts | A reviewed value with its source and limits of applicability. Approval does not grant unrestricted reuse. |
| Report preparation | Collections, report comparisons, writing instructions and export snapshots | What was selected for a particular report and what was actually exported. |

For example, workspace management identifies the active project and semester. Document management finds the report for that pair. Evidence review identifies a specific revision and location for each reading. Report preparation uses those references to assemble the selected evidence. Replacing a file must never rewrite previous reviews or exports.

## Proposed rules for implementation

The [identity decision](ADR/0002-workspace-identity.md) covers the first storage implementation. In the table, the owner is the record that must keep its rules consistent in one operation.

| Owner | Consultant action | Required outcome or refusal |
| --- | --- | --- |
| Company | Rename or archive a company | Retain its identity and project relationships. Hide archived companies and their projects from active work. On restore, preserve any project's own archived state. |
| Project | Rename a project or start a new semester | Keep the same company and project identity. For Pelaksanaan RKL-RPL identify the period by year and semester within the project. Opening an existing semester must not create a duplicate. |
| Workspace selection | Switch, resume or restore after restart | Check that the project belongs to the chosen active company and the period belongs to the project. Clear unrelated selections. An unavailable saved choice requires reselection. Never select a replacement by matching names. |
| Report | Start a report or revise it | For Pelaksanaan RKL-RPL, show the current semester's report or an empty state. Keep earlier revisions accessible. Never substitute the previous semester's report as the current one. |
| Source | Reuse a permit from another project | Confirm the company, destination, document role, validity and applicable facility. Add a link without moving the file. A missing or changed revision requires review. |
| Review | Correct a result | Preserve the extraction and record the correction against that revision and location. Keep the printed limit separate from the result. |
| Export | Include historical or shared material | Recheck the target scope, reviewed revision and explicit selection. Preserve the original period. Block export until uncertain selections are resolved or explicitly removed. |

**Identity and values.** A renamed company, project or report keeps its identity. A reporting period has meaning within its project. A display label, file path or matching digest cannot confer permission to use evidence. A measurement includes its exact printed value and unit. Changing either changes what the reviewer is being asked to verify.

## Walk through a semester change

1. Open PT Contoh, Pelaksanaan RKL-RPL, Semester I 2026. Correct Report I. The consultant can still trace Revision 1 and Revision 2 to the first semester.
2. Start Semester II 2026. The project stays the same. The title shows the new semester. Before Report II exists, offer to create or link it. Do not fill the slot with Report I.
3. Explicitly select a reviewed first-semester result for comparison. Keep its original date, sampling point, period and source. It must never appear as a new second-semester observation.
4. Switch to another company with the same project name. None of PT Contoh's report selections or evidence follows.

## Where the preview falls short

[SampleData.cs](../desktop/PageFortyTwo/SampleData.cs) puts a semester in a project name and offers that project two periods. [Workspace.cs](../desktop/PageFortyTwo/Workspace.cs) returns the same project documents regardless of period. This separate document demo also remembers a site and can fall back to the first available selection. Those behaviors are unsuitable for real reports.

The **Phase 3A** local workspace supports company and project identity, archive and restore, and active reporting periods. No site picker is needed for project creation. **Phase 3C** assigns actual documents to their roles and periods. Evidence review and cross-period export come later. See [requirements](REQUIREMENTS.md) and [consultant checks](TESTING.md).
