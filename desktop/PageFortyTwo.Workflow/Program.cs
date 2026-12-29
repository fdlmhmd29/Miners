using System.Diagnostics;
using System.IO.Compression;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.Core.Tools;
using FlaUI.UIA3;

if (args is not ([_] or [_, "--manual"]))
{
    Console.Error.WriteLine("Pass the Windows candidate ZIP and optionally --manual.");
    return 2;
}

var id = Guid.NewGuid().ToString("N");
var folder = Path.Combine(Path.GetTempPath(), $"PageFortyTwo-{id}");
var timeout = TimeSpan.FromSeconds(15);
const string company = "PT Contoh";
const string project = "Pelaksanaan RKL-RPL";
const string first = "Semester I 2026";
const string second = "Semester II 2026";
Directory.CreateDirectory(folder);
try
{
    var bin = Path.Combine(folder, "app");
    ZipFile.ExtractToDirectory(args[0], bin);
    var start = new ProcessStartInfo(Path.Combine(bin, "PageFortyTwo.exe")) { UseShellExecute = false };
    start.Environment["PAGEFORTYTWO_REVIEW_ID"] = id;
    using var automation = new UIA3Automation();
    Run(Exercise);
    Run(window =>
    {
        CheckScope(window, company, second);
        if (Control(window, "Location").Name != "restored.sqlite")
            throw new InvalidOperationException("Restart did not open the recovered copy.");
        Control(window, "VisualButton").AsButton().Invoke();
        if (Control(window, "LargerText").AsCheckBox().IsChecked != true)
            throw new InvalidOperationException("Larger text did not survive restart.");
        Control(window, "ResetVisuals").AsButton().Invoke();
        Wait("Larger text did not reset", () => Control(window, "LargerText").AsCheckBox().IsChecked == false);
        Control(window, "VisualDone").AsButton().Invoke();
        CheckScope(window, company, second);
    });
    Console.WriteLine("Passed creation, company isolation, semester switching, recovery, restart and visual settings.");
    if (args.Length == 2)
    {
        Console.WriteLine("Fictional review only. Closing this window deletes the temporary workspace.");
        using var review = Process.Start(start) ?? throw new InvalidOperationException("Cannot launch review.");
        review.WaitForExit();
    }
    return 0;

    void Run(Action<Window> test)
    {
        using var app = Application.Launch(start);
        try
        {
            var window = app.GetMainWindow(automation, timeout) ?? throw new TimeoutException("No main window.");
            if (window.Name != "Temporary review")
                throw new InvalidOperationException("Expected an isolated review build. Stopping before any input.");
            test(window);
            if (app.HasExited || !app.Close()) throw new InvalidOperationException("Review window failed to close.");
        }
        finally
        {
            if (!app.HasExited) app.Kill();
        }
    }
}
finally
{
    Directory.Delete(folder, recursive: true);
}

void Wait(string step, Func<bool> ready)
{
    if (!Retry.WhileFalse(ready, timeout).Success) throw new TimeoutException(step);
}

AutomationElement Control(Window window, string key) =>
    Retry.WhileNull(() => window.FindFirstDescendant(c => c.ByAutomationId(key)), timeout).Result
    ?? throw new TimeoutException($"Missing control {key}.");

void CheckScope(Window window, string expectedCompany, string semester)
{
    Wait("Incorrect company or project", () => Control(window, "ScopeCompany").Name == expectedCompany &&
        Control(window, "ScopeProject").Name == project);
    var history = Control(window, "History").AsComboBox();
    Wait($"Missing {semester}", () => history.SelectedItem?.Name == semester);
}

void Exercise(Window window)
{
    void Press(string key) => Control(window, key).AsButton().Invoke();

    void FileAction(string name)
    {
        var button = Retry.WhileNull(() => window.FindFirstDescendant(c =>
            c.ByName(name).And(c.ByControlType(ControlType.Button))), timeout).Result
            ?? throw new TimeoutException($"Missing {name}.");
        button.AsButton().Invoke();
    }

    void Add(string kind, string name)
    {
        Press("New" + kind);
        Control(window, "RecordName").AsTextBox().Text = name;
        if (kind == "Project") Control(window, "Periodic").AsCheckBox().IsChecked = true;
        Press("SaveName");
        Wait("Editor still open", () => window.FindFirstDescendant(c => c.ByAutomationId("SaveName")) == null);
    }

    void FileDialog(string title, string file)
    {
        var dialog = Retry.WhileNull(() => window.ModalWindows.FirstOrDefault(w => w.Name == title), timeout).Result
            ?? throw new TimeoutException($"Missing dialog {title}.");
        // Windows exposes different filename controls in the Save and Open dialogs.
        var field = Retry.WhileNull(() => dialog.FindFirstDescendant(c =>
            c.ByControlType(ControlType.Edit).And(c.ByAutomationId("1001").Or(c.ByAutomationId("1148")))), timeout).Result
            ?? throw new TimeoutException("Missing filename field.");
        field.AsTextBox().Text = Path.Combine(folder, file);
        var accept = Retry.WhileNull(() => dialog.FindFirstDescendant(c => c.ByAutomationId("1")
            .And(c.ByControlType(ControlType.Button).Or(c.ByControlType(ControlType.SplitButton)))), timeout).Result
            ?? throw new TimeoutException("Missing dialog confirmation button.");
        accept.Patterns.Invoke.Pattern.Invoke();
    }

    Console.WriteLine("Creating a workspace through the Windows save dialog.");
    FileAction("Create workspace");
    FileDialog("Create a local workspace", "projects.sqlite");
    Wait("Review profile did not remember the workspace", () => File.Exists(Path.Combine(folder, "workspace.local-path")));
    Add("Company", company);
    Add("Project", project);
    Control(window, "Year").AsTextBox().Text = "2026";
    Press("OpenPeriod");
    CheckScope(window, company, first);
    Control(window, "Number").AsComboBox().Select("II");
    Press("OpenPeriod");
    CheckScope(window, company, second);
    Console.WriteLine("Switching between companies with the same project name.");
    Add("Company", "PT Kedua");
    Add("Project", project);
    if (window.FindFirstDescendant(c => c.ByAutomationId("History")) != null)
        throw new InvalidOperationException("New project inherited a semester.");
    Control(window, "Year").AsTextBox().Text = "2026";
    Press("OpenPeriod");
    CheckScope(window, "PT Kedua", first);
    Control(window, "Companies").AsListBox().Select(company);
    Control(window, "Projects").AsListBox().Select(project);
    CheckScope(window, company, second);

    Console.WriteLine("Restoring a backup to a new file through Windows dialogs.");
    FileAction("Back up");
    FileDialog("Save a backup in a new file", "backup.sqlite");
    var backup = Path.Combine(folder, "backup.sqlite");
    Wait("Backup missing", () => File.Exists(backup));
    var snapshot = File.ReadAllBytes(backup);
    Control(window, "History").AsComboBox().Select(first);
    CheckScope(window, company, first);
    FileAction("Restore backup");
    FileDialog("Choose a backup", "backup.sqlite");
    FileDialog("Restore and open a new copy", "restored.sqlite");
    Wait("Restore did not open a new file", () => Control(window, "Location").Name == "restored.sqlite");
    CheckScope(window, company, second);
    if (!snapshot.SequenceEqual(File.ReadAllBytes(backup))) throw new InvalidOperationException("Backup changed.");
    Press("VisualButton");
    Control(window, "LargerText").AsCheckBox().IsChecked = true;
    Press("VisualDone");
    CheckScope(window, company, second);
}
