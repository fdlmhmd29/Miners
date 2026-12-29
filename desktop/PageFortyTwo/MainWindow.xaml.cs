using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace PageFortyTwo;

public partial class MainWindow : Window
{
    readonly WorkspaceStore store;
    readonly IReadOnlyList<CompanyData> companies = SampleData.Companies;
    readonly Dictionary<ProjectData, Workspace> workspaces = [];
    WorkspaceState state = null!;
    CompanyData company = null!;
    ProjectData project = null!;
    Workspace workspace = null!;
    readonly Stack<RadioButton> history = new();
    RadioButton current = null!;
    bool goingBack;
    bool? expanded;
    bool narrow;
    bool wide;
    bool reading;
    bool syncing;
    RadioButton[] Pages => [Home, Companies, Overview, Documents, Collections, Settings];

    public MainWindow() : this(WorkspaceStore.ForLaunch(Environment.GetEnvironmentVariable("PAGEFORTYTWO_REVIEW_ID"))) { }

    public MainWindow(WorkspaceStore store)
    {
        this.store = store;
        InitializeComponent();
        if (store.IsReview)
        {
            Title = LocalTitle.Text = "Temporary review";
        }
        Width = Math.Min(Width, SystemParameters.WorkArea.Width);
        Height = Math.Min(Height, SystemParameters.WorkArea.Height);
        InitializeVisuals();
        ApplyDensity();
        Local.SampleRequested += EnterSample;
        Closed += (_, _) => Local.CloseDatabase();
        Local.Start(store.LocalPathFile);
    }

    void EnterSample(object? sender, EventArgs e)
    {
        Local.Visibility = Visibility.Collapsed;
        Sample.Visibility = SearchArea.Visibility = Visibility.Visible;
        LayoutShell(ActualWidth);
        if (workspace != null) return;
        state = this.store.Load();
        company = companies.FirstOrDefault(c => c.Name == state.Company) ?? companies[0];
        project = company.Projects.FirstOrDefault(p => p.Name == state.Project) ?? company.Projects[0];
        SwitchWorkspace();
        Documents.IsChecked = true;
    }

    void LeaveSample(object sender, RoutedEventArgs e)
    {
        Suggestions.IsOpen = false;
        Sample.Visibility = SearchArea.Visibility = Visibility.Collapsed;
        Local.Visibility = Visibility.Visible;
        LayoutShell(ActualWidth);
        Local.MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
    }

    ProjectState StoredState() =>
        state.Projects.TryGetValue(company.Name, out var projects) && projects.TryGetValue(project.Name, out var saved)
            ? saved : new ProjectState();

    void SwitchWorkspace()
    {
        if (workspace != null) workspace.PropertyChanged -= WorkspaceChanged;
        if (!workspaces.TryGetValue(project, out var next))
            workspaces[project] = next = new Workspace(company, project, StoredState());
        workspace = next;
        DataContext = workspace;
        workspace.PropertyChanged += WorkspaceChanged;
        SaveState();
    }

    void WorkspaceChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Workspace.Visible)) UpdateEmpty();
        SaveState();
    }

    void SaveState()
    {
        if (!state.Projects.TryGetValue(company.Name, out var projects))
            state.Projects[company.Name] = projects = [];
        projects[project.Name] = workspace.ToState();
        state.Company = company.Name;
        state.Project = project.Name;
        // A failed save keeps the prototype usable; the next change retries.
        try { store.Save(state); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
    }

    static Visibility Show(bool visible) => visible ? Visibility.Visible : Visibility.Collapsed;

    void Navigate(object sender, RoutedEventArgs e)
    {
        // A collapsed sidebar can receive navigation before WPF groups the radio buttons.
        if (current != null && current != sender) current.IsChecked = false;
        if (current != null && !goingBack) history.Push(current);
        current = (RadioButton)sender;
        if (narrow) { expanded = false; LayoutShell(ActualWidth); }
        ShowPage();
    }

    void ShowPage()
    {
        reading = false;
        Reader.Visibility = Visibility.Collapsed;
        Back.IsEnabled = history.Count != 0;
        var documents = current == Documents;
        var files = documents || current == Collections;
        workspace.InCollection = current == Collections;
        Crumb.Text = current.Content.ToString();
        TitleText.Text = current == Overview ? company.Name : documents ? workspace.Project : Crumb.Text;
        Landing.Visibility = Show(current == Home);
        CompaniesPanel.Visibility = Show(current == Companies);
        OverviewPanel.Visibility = Show(current == Overview);
        Preferences.Visibility = Show(current == Settings);
        Library.Visibility = Show(files);
        Resources["ShowBookmark"] = Show(wide && files);
        MainDocument.Visibility = Show(documents);
        ListTitle.Text = documents ? "Supporting documents" : "Bookmarked documents";
        if (current == Companies) ShowCompanies();
        if (current == Overview) ShowOverview();
        UpdateEmpty();
        Body.BringIntoView(new Rect(0, 0, 1, 1));
    }

    void ShowCompanies()
    {
        syncing = true;
        CompanyList.ItemsSource = companies;
        CompanyList.SelectedItem = company;
        syncing = false;
    }

    void ShowOverview()
    {
        syncing = true;
        ProjectList.ItemsSource = company.Projects;
        ProjectList.SelectedItem = project;
        SiteRow.Visibility = Show(company.Sites.Count > 1);
        SiteBox.ItemsSource = company.Sites;
        SiteBox.SelectedItem = workspace.Site;
        PeriodRow.Visibility = Show(project.Periods.Count > 0);
        PeriodBox.ItemsSource = project.Periods;
        PeriodBox.SelectedItem = workspace.Period;
        syncing = false;
    }

    void CompanyChanged(object sender, SelectionChangedEventArgs e)
    {
        if (syncing || CompanyList.SelectedItem is not CompanyData next || next == company) return;
        company = next;
        project = company.Projects[0];
        SwitchWorkspace();
        Overview.IsChecked = true;
    }

    void ProjectChanged(object sender, SelectionChangedEventArgs e)
    {
        if (syncing || ProjectList.SelectedItem is not ProjectData next || next == project) return;
        project = next;
        SwitchWorkspace();
        Documents.IsChecked = true;
    }

    void SiteChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!syncing) workspace.Site = SiteBox.SelectedItem as string;
    }

    void PeriodChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!syncing) workspace.Period = PeriodBox.SelectedItem as string;
    }

    void UpdateEmpty()
    {
        var hasFiles = workspace.Visible.Count > 0;
        FileList.Visibility = Show(hasFiles);
        Empty.Visibility = Show(!hasFiles);
        Empty.Text = workspace.InCollection && workspace.Count == 0
            ? "Choose a supporting document and select Add to collection to bookmark it here."
            : "No documents match these filters.";
    }

    void ShowDocument(Document file)
    {
        reading = true;
        Resources["ShowBookmark"] = Visibility.Collapsed;
        Back.IsEnabled = true;
        Library.Visibility = Landing.Visibility = Preferences.Visibility = Visibility.Collapsed;
        Reader.DataContext = file;
        Reader.Visibility = Visibility.Visible;
        Crumb.Text = "Preview";
        TitleText.Text = workspace.Project;
        CloseReader.Focus();
        Body.BringIntoView(new Rect(0, 0, 1, 1));
    }

    void GoBack()
    {
        if (reading)
        {
            ShowPage();
            FileList.Focus();
        }
        else if (history.TryPop(out var previous))
        {
            goingBack = true;
            previous.IsChecked = true;
            goingBack = false;
        }
    }

    void OpenWorkspace(object sender, RoutedEventArgs e) => Documents.IsChecked = true;
    void CompaniesClick(object sender, RoutedEventArgs e) => Companies.IsChecked = true;
    void OverviewClick(object sender, RoutedEventArgs e) => Overview.IsChecked = true;
    void BackClick(object sender, RoutedEventArgs e) => GoBack();
    void BookmarkClick(object sender, RoutedEventArgs e) => workspace.ToggleBookmark();
    void MainPreview(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: Document file }) ShowDocument(file);
    }

    void PreviewClick(object sender, RoutedEventArgs e)
    {
        if (workspace.Selected is { } file) ShowDocument(file);
    }

    void OpenRow(object sender, MouseButtonEventArgs e)
    {
        if (ItemsControl.ContainerFromElement(FileList, (DependencyObject)e.OriginalSource) is ListBoxItem)
            PreviewClick(sender, e);
    }

    void FindClick(object sender, RoutedEventArgs e)
    {
        Filters.Visibility = Visibility.Visible;
        Find.Focus();
        Find.SelectAll();
    }

    void FilterClick(object sender, RoutedEventArgs e)
    {
        Filter.ContextMenu.PlacementTarget = Filter;
        Filter.ContextMenu.IsOpen = true;
    }

    void FormatClick(object sender, RoutedEventArgs e)
    {
        if (e.OriginalSource is not MenuItem item) return;
        workspace.Format = (string)item.Header;
        Filters.Visibility = Show(workspace.Format != "All" || workspace.Query.Length != 0);
    }

    void ClearClick(object sender, RoutedEventArgs e)
    {
        workspace.ResetFilters();
        Filters.Visibility = Visibility.Collapsed;
        FileList.Focus();
    }

    void SearchFocused(object sender, KeyboardFocusChangedEventArgs e) => Suggest();
    void SearchLostFocus(object sender, KeyboardFocusChangedEventArgs e) => Suggestions.IsOpen = false;
    void SearchChanged(object sender, TextChangedEventArgs e)
    {
        Hint.Visibility = Show(Search.Text.Length == 0);
        if (Search.IsKeyboardFocused) Suggest();
    }

    void Suggest()
    {
        var choices = Pages.Select(p => (string)p.Content)
            .Concat([workspace.Company, workspace.Project])
            .Concat(workspace.MainDocuments.Select(d => d.Name))
            .Concat(workspace.Files.Select(f => f.Name))
            .Where(s => s.Contains(Search.Text.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
        Results.ItemsSource = choices;
        Results.SelectedIndex = choices.Count == 0 ? -1 : 0;
        NoMatches.Visibility = Show(choices.Count == 0);
        Suggestions.IsOpen = true;
    }

    void PickResult(object sender, MouseButtonEventArgs e)
    {
        if (ItemsControl.ContainerFromElement(Results, (DependencyObject)e.OriginalSource) is ListBoxItem result)
        {
            e.Handled = true;
            Choose((string)result.Content);
        }
    }

    void Choose(string name)
    {
        Search.Clear();
        Suggestions.IsOpen = false;
        var page = Pages.FirstOrDefault(p => (string)p.Content == name) ?? Documents;
        page.IsChecked = true;
        ShowPage();
        TitleText.Focusable = true;
        TitleText.Focus();
        if (workspace.MainDocuments.FirstOrDefault(d => d.Name == name) is { } main) ShowDocument(main);
        if (workspace.Files.FirstOrDefault(f => f.Name == name) is { } file)
        {
            ClearClick(this, new RoutedEventArgs());
            workspace.Selected = file;
            FileList.ScrollIntoView(file);
        }
    }

    void HandleKey(object sender, KeyEventArgs e)
    {
        if (VisualSettings.IsVisible)
        {
            if (e.Key == Key.Escape)
            {
                CloseVisuals(this, e);
                e.Handled = true;
            }
            return;
        }
        if (Sample.Visibility != Visibility.Visible) return;
        if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.K)
        {
            Search.Focus();
            Search.SelectAll();
            Suggest();
        }
        else if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.F && Library.IsVisible)
            FindClick(this, e);
        else if (e.SystemKey == Key.Left && Keyboard.Modifiers == ModifierKeys.Alt) GoBack();
        else if (e.Key == Key.Escape && Suggestions.IsOpen)
        {
            Suggestions.IsOpen = false;
            Search.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
        }
        else if (e.Key == Key.Escape && Scrim.IsVisible) CloseMenu(this, e);
        else if (e.Key == Key.Escape && reading) GoBack();
        else if (e.Key == Key.Escape && Filters.IsVisible) ClearClick(this, e);
        else if (Suggestions.IsOpen && e.Key is Key.Down or Key.Up && Results.Items.Count > 0)
        {
            Results.SelectedIndex = Math.Clamp(Results.SelectedIndex + (e.Key == Key.Up ? -1 : 1), 0, Results.Items.Count - 1);
            Results.ScrollIntoView(Results.SelectedItem);
        }
        else if (Suggestions.IsOpen && e.Key == Key.Enter && Results.SelectedItem is string result) Choose(result);
        else if (e.Key == Key.Enter && (FileList.IsKeyboardFocusWithin || Find.IsKeyboardFocused)) PreviewClick(this, e);
        else return;
        e.Handled = true;
    }

    void MenuClick(object sender, RoutedEventArgs e)
    {
        expanded = !(expanded ?? ActualWidth >= 960);
        LayoutShell(ActualWidth);
        if (narrow && Sidebar.IsVisible) current.Focus();
    }

    void CloseMenu(object sender, RoutedEventArgs e)
    {
        expanded = false;
        LayoutShell(ActualWidth);
    }

    void NavClicked(object sender, RoutedEventArgs e)
    {
        if (e.OriginalSource is not RadioButton) return;
        if (reading) ShowPage();
        if (narrow) CloseMenu(sender, e);
    }

    void ResizeLayout(object sender, SizeChangedEventArgs e)
    {
        if (e.WidthChanged) LayoutShell(e.NewSize.Width);
    }

    void LayoutShell(double width)
    {
        if (narrow != (width < 740)) expanded = null;
        narrow = width < 740;
        var labels = expanded ?? width >= 960;
        wide = !narrow && (!labels || width >= 900);
        var sample = Sample.Visibility == Visibility.Visible;
        VisualButton.Visibility = Show(!sample && VisualSettings.Visibility != Visibility.Visible);
        LocalTitle.Visibility = Show(!sample && !wide);
        SearchArea.Visibility = Show(sample);
        SampleMenu.Visibility = Show(sample && !wide);
        Scrim.Visibility = Show(narrow && labels);
        ContentPanel.IsEnabled = !(narrow && labels);
        Sidebar.Visibility = Show(!narrow || labels);
        Sidebar.Background = narrow ? (Brush)FindResource("Backdrop") : Brushes.Transparent;
        Sidebar.Width = labels ? 207 : 48;
        Sidebar.HorizontalAlignment = HorizontalAlignment.Left;
        Grid.SetColumnSpan(Sidebar, narrow ? 2 : 1);
        Rail.Width = new GridLength(narrow ? 0 : labels ? 220 : 62);
        Resources["Labels"] = Show(labels);
        Resources["Wide"] = Show(wide);
        Resources["ShowBookmark"] = Show(wide && Library.Visibility == Visibility.Visible);
        Resources["Narrow"] = Show(!wide);
        Resources["SourceSize"] = new GridLength(wide ? 165 : 0);
        Resources["DateSize"] = new GridLength(wide ? 110 : 0);
        SearchArea.Margin = new Thickness(wide ? 220 : 49, 0, 143, 0);
        Hint.Text = width < 425 ? "Search" : AutomationProperties.GetName(Search);
        Shortcut.Visibility = Show(width > 600);
        Body.Margin = wide ? new Thickness(32, 20, 32, 24) : new Thickness(14, 12, 14, 18);
        TitleText.FontSize = wide ? 32 : 23;
        ListTitle.FontSize = wide ? 20 : 17;
    }

    void ApplyDensity()
    {
        Resources["NavHeight"] = Compact.IsChecked == true ? 32d : 39d;
        Resources["RowHeight"] = Compact.IsChecked == true ? 44d : 54d;
    }

    void DensityChanged(object sender, RoutedEventArgs e) => ApplyDensity();

    void WindowChanged(object? sender, EventArgs e)
    {
        bool full = WindowState == WindowState.Maximized;
        Root.Margin = full ? new Thickness(8) : new Thickness(0);
        Caption1.Content = full ? "\uE923" : "\uE922";
        Caption1.ToolTip = full ? "Restore" : "Maximize";
        AutomationProperties.SetName(Caption1, (string)Caption1.ToolTip);
    }

    void CaptionClick(object sender, RoutedEventArgs e)
    {
        if (sender == Caption0) SystemCommands.MinimizeWindow(this);
        else if (sender == Caption2) Close();
        else if (WindowState == WindowState.Maximized) SystemCommands.RestoreWindow(this);
        else SystemCommands.MaximizeWindow(this);
    }
}
