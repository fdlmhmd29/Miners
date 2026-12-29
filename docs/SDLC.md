# How Page Forty Two is developed

The [roadmap](ROADMAP.md) sets the order of features. Each feature goes through a short systems development life cycle (SDLC). Start with a task an environmental consultant can try, decide how to check it before coding, and use the result to plan the next change.

A single issue or pull request can hold the working notes. A small fix can use a commit message and a regression test. Documentation changes need a check of the affected claims and links.

## One iteration

| Step | Work | Evidence to keep |
| --- | --- | --- |
| 1. Define the problem | Describe the user, task and consequence of getting it wrong. Check feasibility with the smallest useful experiment. | A concrete example, intended outcome and exclusions. The [reader benchmark](BENCHMARK.md) is one example. |
| 2. Define acceptance | Pick or add a [requirement](REQUIREMENTS.md). Pair each outcome with a check, including a failure case. | Requirement IDs, expected results and a synthetic example. |
| 3. Review risks and design | Identify data read, written, shared or lost. Consider offline use and recovery. Sketch the interaction or update the data model when needed. | Risks, controls and any important [architecture decision](ADR/0001-local-evidence.md). |
| 4. Build and verify | Implement one small change. Reproduce defects with a failing test first. Run affected tests and inspect the diff for client material. | Test names, results and any untested behavior. |
| 5. Check the workflow | The maintainer checks the integrated feature. A consultant tries the relevant [acceptance scenario](TESTING.md) with fictional inputs. | Record the build, result, gaps and decision. A failed check returns to the relevant earlier step. |
| 6. Deliver and learn | Publish the tested scope, explain limitations and collect feedback. Triage defects and turn recurring failures into tests. | A [changelog entry](CHANGELOG.md), source tag, release files and follow-up issues where needed. |

## What counts as done

The maintainer owns the technical checks and release. The consultant judges whether the workflow fits reporting practice. One person can perform both roles. Record the two results separately.

- **Implemented** means the change works within its stated scope, affected automated checks pass, and relevant requirements and documentation are current.
- **Accepted** means the consultant has tried the workflow and recorded a pass. Automation alone cannot establish acceptance. Mark untried scenarios as pending.
- **Ready for real data** also requires evidence that wrong-scope records stay out, source integrity is preserved and failed writes or upgrades can be recovered. Block the affected use if a failure could disclose data, silently change a measurement or lose work. Keep previews restricted to fictional inputs until the relevant checks pass.

## Phase 3A worked example

A consultant has two companies with projects named Pelaksanaan RKL-RPL. Renaming one project must preserve both semester periods and the active selection without changing the other company's project. See the [semester walkthrough](DOMAIN.md#walk-through-a-semester-change).

1. Use **WS-02**, **WS-03**, **WS-04** and **REL-01** from the [requirements](REQUIREMENTS.md). Try the same display names, an interrupted save and a restart.
2. Review how records are identified before coding. The sample uses names as keys. Local workspaces use stable IDs. See the [identity decision](ADR/0002-workspace-identity.md).
3. Exercise **UAT-03** and **UAT-04** in the [test plan](TESTING.md). Record anything that remains unverified. Folder access belongs to Phase 3B.

## Releases, support and retirement

- Use a version tag such as `v0.2.0-preview.1` for a preview and `v0.2.0` once the advertised scope is accepted. Increment the patch for fixes, the minor for features and the major for incompatible changes after 1.0. Describe any data migration and recovery implications explicitly, including before 1.0.
- Run the [release checks](TESTING.md#release-checks) on the commit to publish. Preserve earlier tags and identify replacements in the changelog. If a release is unsafe, warn users on the release page, identify the affected versions and publish a tested correction. Verify storage compatibility before recommending a downgrade.
- Triage [ordinary reports](https://github.com/fdlmhmd29/PageFortyTwo/issues) by impact. Address data disclosure, loss and wrong evidence first. Follow the [private reporting process](SECURITY.md) for vulnerabilities.
- When retiring a version or feature, document the last supported version and how to preserve or migrate data. Verify a restore before removing any app-managed records. Leave source documents untouched. Describe any data that cannot be migrated and obtain an explicit decision before destructive cleanup.

## Maintenance

- Weekly, review Dependabot, secret scanning and CodeQL alerts. Handle suspected disclosures immediately through the [private response process](SECURITY.md). Verify proposed dependency fixes in a pull request before merging.
- Monthly, review Python and .NET support, pinned dependencies, GitHub Actions versions, runner changes and repeated build failures. Give priority to issues that threaten evidence or recovery.
- After a defect, record the affected version, impact, cause, workaround and owner. Use a private record for sensitive details. Reproduce with fictional inputs, add a regression test and link the passing result to the fix. Add a recovery step to the [test plan](TESTING.md) if the failure can recur during an upgrade or release.

## Recording decisions

Use a numbered file under `docs/ADR/` when a choice materially affects evidence, compatibility, privacy or recovery. Include the status, context, alternatives, decision, consequences and checks. Link the relevant requirements. If the decision changes, link its successor and keep the original rationale.
