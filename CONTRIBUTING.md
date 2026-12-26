# Contributing to Page Forty Two

Original contributions to Page Forty Two are licensed under [AGPL-3.0-only](LICENSE). Submit only material you have the right to contribute and preserve third-party copyright and license notices.

You can help by testing the sample workspace at different display widths, reporting a reading error in a fictional table or adding a regression test for an unsupported layout.

## Keep client records private

Use [private vulnerability reporting](SECURITY.md) for potential data exposure or other security issues.

Use invented examples in issues, pull requests, screenshots and tests. Leave out real company names, locations, certificates, messages, file paths and workspace settings. Check the contents of your staged changes before committing. Keep originals outside the repository.

For a reading error, include the expected and observed text, column headings, one-based page and a minimal fictional example. Mention any qualifier, missing value, footnote or unit that affects the meaning. Two sources with the same value can belong to different projects. Never infer a relationship from a filename or matching value alone.

## Run the checks

Run the commands from the repository root. For the Windows shell, use Windows with the .NET 10 SDK. The window tests create their own temporary workspace.

```powershell
dotnet test desktop/PageFortyTwo.slnx -c Release
dotnet publish desktop/PageFortyTwo -c Release -r win-x64 --self-contained false -p:DebugType=None
```

For the Python reader, use Python 3.12. On Windows, create a fresh environment if needed and install the test dependencies.

```powershell
py -3.12 -m venv .venv
.\.venv\Scripts\python.exe -m pip install ".[test]"
.\.venv\Scripts\python.exe -m pytest -q
```

On Linux, use `python3.12 -m venv .venv` and substitute `.venv/bin/python` for the Windows interpreter path.

## Propose a change

Follow the [development lifecycle](SDLC.md) in proportion to the change. For a feature, link the relevant [requirement](REQUIREMENTS.md) and [acceptance scenario](TESTING.md). Update the [changelog](CHANGELOG.md) for user-visible changes.

1. Create a branch for one change. For a bug, start with a test that reproduces the failure.
2. Keep extraction and review distinct. Preserve source references, exact units, qualifiers, precision, missing fields and review status.
3. Run the affected tests. Describe what changed, how you verified it and any limitations. Use a screenshot with sample data for visual changes.

GitHub Actions runs the reader tests on Linux and the desktop tests and publish step on Windows. Please keep the application usable offline.
