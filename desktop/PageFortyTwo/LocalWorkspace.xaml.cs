using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Data.Sqlite;
using Microsoft.Win32;
using PageFortyTwo.Storage;

namespace PageFortyTwo;

public partial class LocalWorkspace : UserControl
{
    internal event EventHandler? SampleRequested;
    WorkspaceDatabase? database;
    string pathFile = "";
    bool refreshing;
    Button? editing;

    Company? Company => Companies.SelectedItem as Company;
    Project? Project => Projects.SelectedItem as Project;
    WorkspaceDatabase Db => database ?? throw new InvalidOperationException("No workspace is open.");
    bool CompanyArchive => ArchivedCompanies.IsChecked == true;
    bool ProjectArchive => ArchivedProjects.IsChecked == true;
    static Visibility Show(bool visible) => visible ? Visibility.Visible : Visibility.Collapsed;
    sealed record PeriodChoice(Guid Id, string Label)
    {
        // UI Automation reads the item's text even when the combo box is collapsed.
        public override string ToString() => Label;
    }

    public LocalWorkspace()
    {
        InitializeComponent();
        DataContext = null;
        Browser.Resources["RowHeight"] = 38d;
    }

    internal void Start(string settings)
    {
        pathFile = settings;
        Run(() =>
        {
            string path;
            try { path = File.ReadAllText(settings); }
            catch (FileNotFoundException) { return; }
            catch (DirectoryNotFoundException) { return; }
            SwitchFile(path, false, remember: false);
        });
    }

    internal void CloseDatabase()
    {
        database?.Dispose();
        database = null;
    }

    void ViewSample(object sender, RoutedEventArgs e) => SampleRequested?.Invoke(this, e);

    void Reflow(object sender, SizeChangedEventArgs e)
    {
        if (!e.WidthChanged) return;
        bool wide = ActualWidth >= 740;
        Body.Margin = new Thickness(wide ? 30 : 14);
        Title.FontSize = wide ? 30 : 21;
        SecondColumn.Width = wide ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
        Grid.SetColumn(ProjectCard, wide ? 1 : 0);
        Grid.SetRow(ProjectCard, wide ? 0 : 1);
        ProjectCard.Margin = wide ? new Thickness(14, 0, 0, 0) : new Thickness(0, 12, 0, 0);
    }

    void Message(string message)
    {
        Status.Text = message;
        Status.Visibility = Show(message.Length > 0);
        if (message.Length > 0) Status.BringIntoView();
    }

    // Keep exception details, file paths and client labels out of error messages.
    void Run(Action action)
    {
        Message("");
        try { action(); }
        catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException or FormatException
                                      or SqliteException or InvalidOperationException or ArgumentException)
        {
            Message(error switch
            {
                ArgumentException => "Choose a .sqlite file in a private local folder.",
                FormatException or InvalidDataException or SqliteException { SqliteErrorCode: 11 or 26 } =>
                    "Workspace verification failed. Open a compatible file or restore a backup to a new file.",
                InvalidOperationException => "Selection unavailable. Reopen the workspace and choose an active project and semester.",
                SqliteException { SqliteErrorCode: 5 or 6 } => "Workspace busy. Close other copies and retry.",
                _ => "Could not complete the file operation. Check the location, permissions and free space. Choose a new filename for a copy."
            });
        }
    }

    internal void LoadFile(string path, bool create) => Run(() => SwitchFile(path, create, remember: true));

    static void CheckPath(string path)
    {
        if (!Path.IsPathFullyQualified(path) || path.StartsWith(@"\\", StringComparison.Ordinal) ||
            !string.Equals(Path.GetExtension(path), ".sqlite", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Choose a local SQLite file.", nameof(path));
    }

    void SwitchFile(string path, bool create, bool remember)
    {
        CheckPath(path);
        var next = create ? WorkspaceDatabase.Create(path) : WorkspaceDatabase.Open(path);
        try
        {
            var selection = next.Current;
            var rows = next.Companies();
            if (remember)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(pathFile)!);
                var temp = pathFile + "." + Guid.NewGuid().ToString("N");
                try
                {
                    File.WriteAllText(temp, Path.GetFullPath(path));
                    File.Move(temp, pathFile, overwrite: true);
                }
                finally { File.Delete(temp); }
            }
            CloseDatabase();
            database = next;
            Location.Text = Path.GetFileName(path);
            Location.Visibility = Visibility.Visible;
            Location.ToolTip = path;
            AutomationProperties.SetHelpText(Location, path);
            Welcome.Visibility = Visibility.Collapsed;
            Records.Visibility = Visibility.Visible;
            ArchivedCompanies.IsChecked = ArchivedProjects.IsChecked = false;
            Refresh(rows, selection?.CompanyId, selection?.ProjectId);
        }
        finally
        {
            if (next != database) next.Dispose();
        }
    }

    internal void SaveBackup(string path) => Run(() =>
    {
        CheckPath(path);
        Db.Backup(path);
        Message("Backup verified. The current workspace is still open.");
    });

    internal void RestoreBackup(string source, string destination) => Run(() =>
    {
        CheckPath(source);
        CheckPath(destination);
        WorkspaceDatabase.Restore(source, destination);
        SwitchFile(destination, false, remember: true);
        Message("Restored a separate copy. Check its company, project and semester before continuing.");
    });

    const string Filter = "SQLite workspace (*.sqlite)|*.sqlite";
    string? PickFile(string title)
    {
        var dialog = new OpenFileDialog { Title = title, Filter = Filter, AddToRecent = false };
        return dialog.ShowDialog(Window.GetWindow(this)) == true ? dialog.FileName : null;
    }

    string? PickDestination(string title)
    {
        var dialog = new SaveFileDialog { Title = title, Filter = Filter, DefaultExt = ".sqlite",
            AddToRecent = false, OverwritePrompt = false };
        if (dialog.ShowDialog(Window.GetWindow(this)) != true) return null;
        if (!File.Exists(dialog.FileName)) return dialog.FileName;
        Message("That file already exists. Choose a different name to keep the original.");
        return null;
    }

    void NewFile(object sender, RoutedEventArgs e)
    {
        if (PickDestination("Create a local workspace") is { } path) LoadFile(path, true);
    }

    void OpenFile(object sender, RoutedEventArgs e)
    {
        if (PickFile("Open a local workspace") is { } path) LoadFile(path, false);
    }

    void BackupFile(object sender, RoutedEventArgs e)
    {
        if (PickDestination("Save a backup in a new file") is { } path) SaveBackup(path);
    }

    void RestoreFile(object sender, RoutedEventArgs e)
    {
        if (PickFile("Choose a backup") is { } source &&
            PickDestination("Restore and open a new copy") is { } destination) RestoreBackup(source, destination);
    }

    void Refresh(IReadOnlyList<Company>? companies = null, Guid? companyId = null, Guid? projectId = null)
    {
        refreshing = true;
        try
        {
            Scope.Visibility = Visibility.Collapsed;
            Projects.ItemsSource = null;
            ProjectActions.Visibility = NoProjects.Visibility = Visibility.Collapsed;
            if (companies != null)
            {
                Companies.ItemsSource = companies;
                Companies.SelectedItem = companies.SingleOrDefault(c => c.Id == companyId);
                Companies.Visibility = Show(companies.Count > 0);
                NoCompanies.Visibility = Show(companies.Count == 0);
                NoCompanies.Text = CompanyArchive ? "No archived companies." : "Choose + New to add your first company.";
            }
            CompanyActions.Visibility = Show(Company != null);
            RenameCompany.Visibility = Show(!CompanyArchive);
            ArchiveCompany.Content = CompanyArchive ? "Restore company" : "Archive company";
            bool canBrowse = Company != null && !CompanyArchive;
            ArchivedProjects.IsEnabled = NewProject.IsEnabled = canBrowse;
            var projects = canBrowse ? Db.Projects(Company!.Id, ProjectArchive) : [];
            Projects.ItemsSource = projects;
            Projects.SelectedItem = projects.SingleOrDefault(p => p.Id == projectId);
            Projects.Visibility = Show(projects.Count > 0);
            NoProjects.Visibility = Show(projects.Count == 0);
            NoProjects.Text = !canBrowse ? "Choose an active company to see its projects." :
                ProjectArchive ? "No archived projects." : "Choose + New to add a project for this company.";
            ProjectActions.Visibility = Show(Project != null);
            RenameProject.Visibility = Show(!ProjectArchive);
            ArchiveProject.Content = ProjectArchive ? "Restore project" : "Archive project";
        }
        finally { refreshing = false; }
        ShowScope();
    }

    void Reload(Guid? companyId, Guid? projectId = null) =>
        Refresh(Db.Companies(CompanyArchive), companyId, projectId);

    void ChangeFilter(object sender, RoutedEventArgs e)
    {
        if (sender == ArchivedCompanies)
        {
            ArchivedProjects.IsChecked = false;
            Run(() =>
            {
                Refresh([]);
                Reload(null);
            });
        }
        else Run(() => Refresh());
    }

    void CompanyChanged(object sender, SelectionChangedEventArgs e)
    {
        if (refreshing) return;
        ArchivedProjects.IsChecked = false;
        Run(() => Refresh());
    }

    void ProjectChanged(object sender, SelectionChangedEventArgs e)
    {
        if (refreshing) return;
        Scope.Visibility = Visibility.Collapsed;
        Run(() =>
        {
            ProjectActions.Visibility = Show(Project != null);
            if (Company is { } c && Project is { } p && !ProjectArchive &&
                (!p.UsesSemesters || Db.Semesters(c.Id, p.Id).Count != 0))
                Db.SelectProject(c.Id, p.Id);
            ShowScope();
            if (Scope.IsVisible && ActualWidth < 740) Scope.BringIntoView();
        });
    }

    void ShowScope()
    {
        Scope.Visibility = Visibility.Collapsed;
        if (editing != null || CompanyArchive || ProjectArchive || Company is not { } c || Project is not { } p) return;
        var saved = Db.Current;
        var periods = Db.Semesters(c.Id, p.Id);
        var active = periods.SingleOrDefault(s => s.Id == saved?.SemesterId);
        if (!p.UsesSemesters && saved?.ProjectId != p.Id) return;
        ScopeCompany.Text = c.Name;
        ScopeProject.Text = p.Name;
        Periods.Visibility = Show(p.UsesSemesters);
        ReportHint.Text = p.UsesSemesters && active == null
            ? "Choose a year and semester to start this project."
            : "No documents linked. File linking is planned for a later preview.";
        refreshing = true;
        try
        {
            History.ItemsSource = periods.Select(s => new PeriodChoice(s.Id, Label(s))).ToArray();
            History.SelectedValuePath = nameof(PeriodChoice.Id);
            History.SelectedValue = active?.Id;
            History.Visibility = Show(periods.Count > 0);
            Year.Text = (active?.Year ?? DateTime.Today.Year).ToString(CultureInfo.InvariantCulture);
            Number.SelectedIndex = (active?.Number ?? 1) - 1;
        }
        finally { refreshing = false; }
        Scope.Visibility = Visibility.Visible;
    }

    static string Label(Semester period) => $"Semester {(period.Number == 1 ? "I" : "II")} {period.Year}";

    void PeriodChanged(object sender, SelectionChangedEventArgs e)
    {
        if (refreshing || History.SelectedItem is not PeriodChoice period) return;
        Scope.Visibility = Visibility.Collapsed;
        Run(() =>
        {
            Db.SelectProject(Company!.Id, Project!.Id, period.Id);
            ShowScope();
        });
    }

    void OpenSemester(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(Year.Text, NumberStyles.None, CultureInfo.InvariantCulture, out int year) || year < 1 || year > 9999)
        {
            Message("Enter a year from 1 to 9999.");
            Year.Focus();
            return;
        }
        Run(() =>
        {
            Db.OpenSemester(Company!.Id, Project!.Id, year, Number.SelectedIndex + 1);
            ShowScope();
        });
    }

    void BeginEdit(object sender, RoutedEventArgs e)
    {
        Message("");
        editing = (Button)sender;
        var company = sender == NewCompany || sender == RenameCompany;
        var rename = sender == RenameCompany || sender == RenameProject;
        EditTitle.Text = company ? (rename ? "Rename company" : "New company") : (rename ? "Rename project" : "New project");
        EditContext.Text = company ? "" : Company!.Name;
        RecordName.Text = !rename ? "" : company ? Company!.Name : Project!.Name;
        Periodic.IsChecked = false;
        Periodic.Visibility = Show(sender == NewProject);
        Editor.Visibility = Visibility.Visible;
        Browser.Visibility = FileActions.Visibility = Scope.Visibility = Visibility.Collapsed;
        SampleButton.IsEnabled = false;
        RecordName.Focus();
        RecordName.SelectAll();
    }

    void EndEdit()
    {
        var source = editing;
        editing = null;
        RecordName.Clear();
        Editor.Visibility = Visibility.Collapsed;
        Browser.Visibility = FileActions.Visibility = Visibility.Visible;
        SampleButton.IsEnabled = true;
        source?.Focus();
    }

    void CancelEdit(object sender, RoutedEventArgs e)
    {
        EndEdit();
        Run(ShowScope);
    }

    void SaveEdit(object sender, RoutedEventArgs e)
    {
        var name = RecordName.Text.Trim();
        if (name.Length == 0)
        {
            Message("Enter a name before saving.");
            RecordName.Focus();
            return;
        }
        Run(() =>
        {
            Guid? company = Company?.Id;
            Guid? project = Project?.Id;
            if (editing == NewCompany)
            {
                company = Db.CreateCompany(name);
                project = null;
                ArchivedCompanies.IsChecked = ArchivedProjects.IsChecked = false;
            }
            else if (editing == RenameCompany) Db.RenameCompany(company!.Value, name);
            else if (editing == NewProject)
            {
                project = Db.CreateProject(company!.Value, name, Periodic.IsChecked == true);
                ArchivedProjects.IsChecked = false;
            }
            else Db.RenameProject(company!.Value, project!.Value, name);
            var select = editing == NewProject && Periodic.IsChecked != true;
            EndEdit();
            Reload(company, project);
            if (select)
            {
                Db.SelectProject(company!.Value, project!.Value);
                ShowScope();
            }
        });
    }

    void ChangeArchive(object sender, RoutedEventArgs e) => Run(() =>
    {
        if (sender == ArchiveCompany)
        {
            Db.SetCompanyArchived(Company!.Id, !CompanyArchive);
            Reload(null);
        }
        else
        {
            Db.SetProjectArchived(Company!.Id, Project!.Id, !ProjectArchive);
            Reload(Company.Id);
        }
    });

    void HandleKey(object sender, KeyEventArgs e)
    {
        if (editing == null) return;
        if (e.Key == Key.Escape) CancelEdit(sender, e);
        else if (e.Key == Key.Enter && RecordName.IsKeyboardFocused) SaveEdit(sender, e);
        else return;
        e.Handled = true;
    }
}
