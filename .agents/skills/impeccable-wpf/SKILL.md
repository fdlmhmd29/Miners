---
name: impeccable-wpf
description: Review or refine Page Forty Two's Fluent WPF interface, XAML, UI copy and native accessibility. Use for a design critique, a screenshot review, or a change to a desktop interaction.
---

# Page Forty Two design review

Read [the design guide](../../../docs/DESIGN.md) and the relevant [workflow](../../../docs/DOMAIN.md). Use the current WPF screen and its controls as the evidence for findings. For a critique, report findings without editing. When asked to implement, keep the fix focused and follow the repository's development workflow.

## Review a task

1. Name one action the consultant needs to complete beside Word. Trace how they recognize the company, project, reporting period, document and available action. Check the actual data binding behind each indicator.
2. Inspect both a wide workspace and the same state in a narrow window. Compare hierarchy, spacing and readable text with the Fluent resources in `desktop/PageFortyTwo/Styles.xaml`. Preserve the file icons and use a consistent accent. Reduce clutter before adding controls.
3. Check text with a long Indonesian name, repeated project names, an empty result and the relevant failure state. Explain the next safe action in plain language. Keep measured values and qualifiers intact. Make the full label available to a keyboard user when space is limited.
4. Distinguish selection, collection membership and evidence review. Verify keyboard access, focus after closing a preview, and the names and roles exposed by Windows UI Automation. Use the native [test plan](../../../docs/TESTING.md) and synthetic data only.
5. Prioritize risks to evidence and blocked tasks first. For each finding, give the screen and state, observed behavior, consequence, smallest useful change and a way to verify it. Label untested scenarios explicitly.

## Verify changes

Reproduce the problem with a focused test when possible. Run the affected Windows tests, compare before and after captures at the same widths and recheck the action that motivated the change. Treat automatic scans and hands-on keyboard checks as separate results. Never submit client screenshots, logs or evidence to a design service.

This is project-specific guidance informed by [Impeccable](https://impeccable.style/docs/). It uses the existing project documents and native WPF tools. No web hooks, browser injection or generated context files are needed.
