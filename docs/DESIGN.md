# Working alongside Microsoft Word

The [start screen](../design/screenshots/local-start.png) offers creation, opening and backup recovery. The [wide workspace](../design/screenshots/local-1160.png) shows companies and projects side by side. In the [narrow layout](../design/screenshots/local-440.png) they stack above the selected company, project and semester. **View sample** and **Exit sample** switch between local records and the fictional document demo.

The [sample workspace](../design/screenshots/workspace-1160.png) shows the Page Forty Two identity. The [original Fluent mockup](../design/mockups/fluent/project-workspace.png) and earlier concepts retain the original Miners name as design history. Screen text, counts, dates and sample companies in the images are illustrative. The interface uses English. Document content, measurements and writing instructions retain their original language.

![Page Forty Two in Windows with Documents selected, a main Word file and a list of supporting files](../design/screenshots/workspace-1160.png)

## Planned workflow

**Resume work.** Home opens with the last active project, pinned companies, recent projects and documents. A project restores its own selected document, search, position and unfinished review. Switching companies clears the visible selection before showing the next workspace.

**Choose a semester.** Projects cover the whole company. Omit site and activity selectors from project setup. For Pelaksanaan RKL-RPL, display the project name separately from the selected year and semester. Change the heading and main report together. If the semester has no report, offer to create or link one. Keep previous reports available through their own periods.

**Find a source.** Keep the company, project and applicable period visible. Put the main document and **Open in Word** above the supporting file list. For multiple main documents, give each one its own action. Show file type, location or provider, availability and modified time. Keep preview, collection and review actions near the selection.

**Search.** Use Ctrl+K to find a project, file or command. Ctrl+F searches the current view. Show the search scope and the company and project of each result. Broaden a search deliberately. Opening a result from another project must leave the current collection intact.

**Check and copy.** A user who knows the file can open it and copy text with Ctrl+C. Offer **Copy with source** beside it. Collecting or exporting is optional. A file added to a collection can be a bookmark while its contents await review.

## Review and reporting

| Step | Interaction | Guard against mistakes |
| --- | --- | --- |
| Review extraction | Select a row to highlight the source cells. Keep the sample header, printed class and notes within reach. | Display the original reading beside any correction. Mark rows as reviewed, unresolved or excluded in words. |
| Maintain master data | Group fields by company, site or project. Show source, validity, revision history and where a value is used. | Show conflicting values together. Ask which fact applies to the intended scope. |
| Organize evidence | Reorder rows, passages, notes and references in a collection. | Show the origin and review state. Identify historical and shared items explicitly. |
| Prepare context | Open Context Builder from the collection. Edit the instructions, choose source details and review the exact Markdown. | Explain blocked items individually. Let the user resolve them or remove them from the selection. |
| Check a report | Show both excerpts, units, context and locations. Offer **Open in Word**, **Mark intentional** and **Check again**. | Show which saved revision was checked. Recheck after saving. Never edit Word automatically. |

For example, a facility area appears as 12 ha in the introduction and 10 ha in a later table. Show a possible conflict only when both describe the same site, property and period. A permitted area and a planted area may legitimately differ. Display page numbers only when verified for that Word layout. Otherwise use the heading, paragraph or table cell.

## Windows layout and accessibility

- Use the blue folded page with a white 42, Segoe UI Variable with a system font fallback, Fluent controls, a restrained blue accent and a soft window background with a solid fallback. Use Microsoft Fluent UI System Icons for commands and recognizable Office and Fluent file and folder icons.
- Follow the reference's navigation groups. Keep Home, Inbox and Companies global, project tools together, Library below them and Settings at the bottom. Indicate selection with a short accent bar, background and label.
- On a single monitor, let Word and Page Forty Two share the screen. At roughly one third of the display, collapse navigation, keep the scope and primary action visible, and switch between source and extracted rows without losing the selection. On wider windows show both together.
- Support compact and comfortable spacing, keyboard focus, accessible names, high contrast and display scaling. Keep status understandable without color. Preserve tab order when panes collapse.
- Keep background progress quiet. For unavailable files, offer a way to locate the file or make it available locally. For interrupted jobs, preserve completed reviews and offer retry. For an empty project, offer to link a folder or add a file.

### Accessibility settings

The [local gear](../design/screenshots/local-440.png) and the sample Settings page open the same [visual preferences](PROJECT.md#adjust-accessibility). Compare the [narrow default](../design/screenshots/accessibility-350.png) with [high contrast and larger text](../design/screenshots/accessibility-1160.png). Keep basic focus feedback, keyboard navigation and accessible names active with every combination of preferences.

## Reviewing the workspace

Use the [WPF review skill](../.agents/skills/impeccable-wpf/SKILL.md) for an [Impeccable](https://impeccable.style/docs/)-informed critique. Keep this guide and the [project workflow](PROJECT.md) as the design context. In Codex, for example, ask `$impeccable-wpf review the supporting document list beside Word`.

| Task | What the consultant should see or hear |
| --- | --- |
| Confirm the company before choosing a file | Keep the company legible when navigation collapses. Wrap long names and expose the full name to Windows UI Automation. |
| Select a supporting file | Show a vertical accent, heavier filename and selection background. Selection leaves the collection count unchanged. |
| Save a bookmark | Show **Add to collection** or **Remove bookmark** for the selected file. The visible action and accessible name should agree at every width. |
| Choose among several main documents | Give each preview button a name containing the filename. Keep the complete name available when narrow layouts show only an icon or a shortened label. |
| Recover from an interruption | State which action failed, what was preserved and the next safe step. Only offer actions the current build can perform. |

Compare the [narrow](../design/screenshots/workspace-350.png) and [wide](../design/screenshots/workspace-1160.png) layouts. Use the [native checks](TESTING.md#native-interface-review) to verify interactions the screenshots cannot demonstrate.

## Earlier screen concepts

These references preserve layout and interaction ideas. Use the Fluent reference above for styling and icons. There is no separate Settings mockup.

| Concept | What to keep |
| --- | --- |
| [Home](../design/mockups/concepts/01-home.png) | Resume work and switch companies quickly. |
| [Project workspace](../design/mockups/concepts/02-project-workspace.png) | Separate main and supporting documents. |
| [Document Review](../design/mockups/concepts/03-document-review.png) | Compare extracted data with the original. |
| [Document Check](../design/mockups/concepts/04-document-check.png) | Investigate differences in context. |
| [Company Overview](../design/mockups/concepts/05-company-overview.png) | Find projects and reusable company information. |
| [Master Data](../design/mockups/concepts/06-master-data.png) | Verify recurring facts and track their sources. |
| [Collections](../design/mockups/concepts/07-collections.png) | Gather related evidence for a section. |
| [Context Builder](../design/mockups/concepts/08-context-builder.png) | Control the content handed to an external AI. |
| [Inbox](../design/mockups/concepts/09-inbox.png) | Assign downloads, email, WhatsApp excerpts and screenshots. |
| [Template Library](../design/mockups/concepts/10-template-library.png) | Start a blank report, section or table from a reusable template. |
