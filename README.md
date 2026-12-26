# Page Forty Two

You updated a figure on page one. On page forty-two, the old figure remains.

Page Forty Two is an offline Windows companion for environmental consultants working in Word. The goal is to trace report figures to their sources, spot inconsistencies and prepare reviewed evidence for an external AI.

![Page Forty Two showing a fictional monitoring report and its supporting documents](design/screenshots/workspace-1160.png)

The WPF prototype uses fictional documents. You can switch projects, search files, preview excerpts and save your place. A separate Python tool previews one digital river-water lab form. Document consistency checks and reviewed exports are planned.

## Try the desktop app

On Windows with the .NET 10 SDK installed, run this command from the repository root.

```powershell
dotnet run --project desktop/PageFortyTwo -c Release
```

See the [project guide](PROJECT.md) for the keyboard shortcuts, test commands and Python preview. The [roadmap](ROADMAP.md) covers upcoming features.
