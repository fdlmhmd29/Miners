# Contributing to Page Forty Two

Original contributions to Page Forty Two are licensed under [AGPL-3.0-only](../LICENSE). Submit only material you have the right to contribute and preserve third-party copyright and license notices.

You can help by testing the sample workspace at different display widths, reporting a reading error in a fictional table or adding a regression test for an unsupported layout.

## Keep client records private

Use [private vulnerability reporting](SECURITY.md) for potential data exposure or other security issues.

Use invented examples in issues, pull requests, screenshots and tests. Leave out real company names, locations, certificates, messages, file paths and workspace settings. Check the contents of your staged changes before committing. Keep originals outside the repository.

For a reading error, include the expected and observed text, column headings, one-based page and a minimal fictional example. Mention any qualifier, missing value, footnote or unit that affects the meaning. Two sources with the same value can belong to different projects. Never infer a relationship from a filename or matching value alone.

## Run the checks

Run the commands from the repository root. For the Windows shell, use Windows with the .NET 10 SDK. The window tests create their own temporary workspace.

```powershell
dotnet test desktop/PageFortyTwo.slnx -c Release
```

For the Python reader, use Python 3.12. On Windows, create a fresh environment if needed and install the test dependencies.

```powershell
py -3.12 -m venv .venv
.\.venv\Scripts\python.exe -m pip install ".[test]"
.\.venv\Scripts\python.exe -m ruff check water.py tests
.\.venv\Scripts\python.exe -m pytest -q
```

On Linux, use `python3.12 -m venv .venv` and substitute `.venv/bin/python` for the Windows interpreter path.

## Build a Windows candidate

From a clean checkout, run `pwsh -NoProfile -File scripts/package.ps1` using PowerShell 7 and the .NET 10 SDK. The script publishes into a new `dist/<commit>/` directory, checks the 15 expected files, links the source in START-HERE.txt to the commit and writes the ZIP and SHA256SUMS.txt. For another build of the same commit, use a fresh checkout. A failed build can leave partial output. Use only a successful build.

The Windows job packages the app and runs a [FlaUI workflow check](TESTING.md#packaged-workflow) on the resulting ZIP. FlaUI is a development dependency and stays out of the Windows package. Successful Windows builds on main keep the candidate for 14 days. Download the artifact from the matching [Checks run](https://github.com/fdlmhmd29/PageFortyTwo/actions/workflows/checks.yml), extract the outer artifact and compare the inner ZIP with SHA256SUMS.txt using `Get-FileHash`. A maintainer completes the [release checks](TESTING.md#release-checks) and publishes manually.

## Propose a change

Follow the [development lifecycle](SDLC.md) in proportion to the change. For a feature, link the relevant [requirement](REQUIREMENTS.md) and [acceptance scenario](TESTING.md). Update the [changelog](CHANGELOG.md) for user-visible changes.

1. Create a branch for one change. For a bug, start with a test that reproduces the failure.
2. Keep extraction and review distinct. Preserve source references, exact units, qualifiers, precision, missing fields and review status.
3. Run the affected tests. Describe what changed, how you verified it and any limitations. Use a screenshot with sample data for visual changes.
4. Open a pull request to main. The **River-water reader** job runs Ruff and pytest on Linux. **Windows desktop** runs .NET analysis with warnings treated as errors, xUnit and packaging. Both jobs must pass. Review CodeQL findings and any changes to permissions or data handling.

A human maintainer reviews the diff and decides when to merge. The solo maintainer can review their own pull request without a second account. Keep the application usable offline.
