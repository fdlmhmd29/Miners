using System.IO;
using System.Runtime.ExceptionServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Xunit;

namespace PageFortyTwo.Tests;

public class WindowTests
{
    static readonly int[] TestWidths = [1160, 800, 440, 350];

    [Fact]
    public void StartupUriCanConstructTheWindow() =>
        Assert.NotNull(typeof(MainWindow).GetConstructor(Type.EmptyTypes));

    [Fact]
    public void WorkspaceResizesAndKeepsSelection()
    {
        Exception? error = null;
        var thread = new Thread(() =>
        {
            var file = Path.Combine(Path.GetTempPath(), $"pagefortytwo-test-{Guid.NewGuid():N}.json");
            var store = new WorkspaceStore(file);
            try
            {
                var app = new App { ShutdownMode = ShutdownMode.OnExplicitShutdown };
                app.InitializeComponent();
                CheckLocalWorkspaces();
                var window = new MainWindow(store) { ShowActivated = false, ShowInTaskbar = false, Left = -5000, Top = 0,
                    WindowStartupLocation = WindowStartupLocation.Manual };
                window.Show();
                try
                {
                    window.Local.SampleButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    window.UpdateLayout();
                    Assert.Equal("Page Forty Two", window.Title);
                    Assert.Equal("Search Page Forty Two", AutomationProperties.GetName((TextBox)window.FindName("Search")));
                    var files = (ListBox)window.FindName("FileList");
                    var vm = (Workspace)window.DataContext;
                    Assert.Equal(4, files.Items.Count);
                    Assert.Same(vm.Files[0], files.SelectedItem);
                    var add = (Button)window.FindName("Add");
                    Assert.True(add.IsVisible);
                    PreviewButton(window, 0).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.False(add.IsVisible);
                    Assert.Same(vm.MainDocuments[0], ((StackPanel)window.FindName("Reader")).DataContext);
                    ((Button)window.FindName("CloseReader")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.True(add.IsVisible);
                    foreach (int width in TestWidths)
                    {
                        window.Width = width;
                        window.UpdateLayout();
                        Assert.Equal(width >= 740, ((FrameworkElement)window.FindName("Sidebar")).IsVisible);
                        Assert.True(files.ActualWidth < width && files.ActualWidth > 290);
                        Assert.Same(vm.Files[0], files.SelectedItem);
                        CheckDocumentActions(window, vm, files);
                        Capture(window, width);
                    }
                    CheckLongNames(window, vm);
                    var search = (TextBox)window.FindName("Search");
                    var source = PresentationSource.FromVisual(window)!;
                    void KeyPress(Key key) => window.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice, source, 0, key)
                        { RoutedEvent = Keyboard.PreviewKeyDownEvent });
                    search.Text = "peta";
                    search.RaiseEvent(new KeyboardFocusChangedEventArgs(Keyboard.PrimaryDevice, 0, null, search)
                        { RoutedEvent = Keyboard.GotKeyboardFocusEvent });
                    KeyPress(Key.Enter);
                    Assert.Same(vm.Files[3], files.SelectedItem);
                    ((TextBox)window.FindName("Find")).Text = "xlsx";
                    Assert.Same(vm.Files[1], files.SelectedItem);
                    ((Button)window.FindName("PreviewButton")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.True(((FrameworkElement)window.FindName("Reader")).IsVisible);
                    Assert.False(((Button)window.FindName("Add")).IsVisible);
                    KeyPress(Key.Escape);
                    Assert.True(files.IsVisible);
                    Assert.Same(vm.Files[1], files.SelectedItem);
                    ((RadioButton)window.FindName("Collections")).IsChecked = true;
                    Assert.Empty(files.Items);
                    Assert.Null(vm.Selected);
                    Assert.False(files.IsVisible);
                    Assert.True(((TextBlock)window.FindName("Empty")).IsVisible);
                    ((RadioButton)window.FindName("Home")).IsChecked = true;
                    Assert.Equal($"Open documents for {vm.Company}, {vm.Project}",
                        AccessibleName((Button)window.FindName("Resume")));

                    // Phase 2: each project keeps its own selection across switching and restart.
                    ((RadioButton)window.FindName("Documents")).IsChecked = true;
                    Assert.True(files.IsVisible);
                    vm.Query = "pdf";
                    vm.Selected = vm.Files[2];
                    ((RadioButton)window.FindName("Overview")).IsChecked = true;
                    Capture(window, "overview");
                    var projects = (ListBox)window.FindName("ProjectList");
                    Assert.Equal(4, projects.Items.Count);
                    Assert.Equal("RKL-RPL · Semester II 2026", ((ProjectData)projects.SelectedItem).Name);
                    Assert.Equal("Kalimantan Timur", ((ComboBox)window.FindName("SiteBox")).SelectedItem);
                    Assert.Equal("Semester II 2026", ((ComboBox)window.FindName("PeriodBox")).SelectedItem);
                    projects.SelectedItem = SampleData.Companies[0].Projects[1];
                    var amdal = (Workspace)window.DataContext;
                    Assert.NotSame(vm, amdal);
                    Assert.Equal("AMDAL", amdal.Project);
                    Assert.Equal(3, amdal.MainDocuments.Count);
                    Assert.Equal(3, ((ItemsControl)window.FindName("MainList")).Items.Count);
                    for (int i = 0; i < amdal.MainDocuments.Count; i++)
                        Assert.Equal($"Preview {amdal.MainDocuments[i].Name}", AccessibleName(PreviewButton(window, i)));
                    PreviewButton(window, 2).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.Same(amdal.MainDocuments[2], ((StackPanel)window.FindName("Reader")).DataContext);
                    ((Button)window.FindName("CloseReader")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    amdal.Selected = amdal.Files[1];
                    amdal.Query = "peta";
                    Assert.Single(amdal.Visible);
                    ((RadioButton)window.FindName("Overview")).IsChecked = true;
                    ((ComboBox)window.FindName("SiteBox")).SelectedItem = "Kalimantan Selatan";
                    Assert.Equal("Kalimantan Selatan", amdal.Site);
                }
                finally
                {
                    window.Close();
                }

                var restored = new MainWindow(store) { ShowActivated = false, ShowInTaskbar = false, Left = -5000, Top = 0,
                    WindowStartupLocation = WindowStartupLocation.Manual };
                restored.Show();
                try
                {
                    restored.Local.SampleButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    restored.UpdateLayout();
                    var amdal = (Workspace)restored.DataContext;
                    Assert.Equal("AMDAL", amdal.Project);
                    Assert.Equal("Kalimantan Selatan", amdal.Site);
                    Assert.Null(amdal.Period);
                    Assert.Equal("peta", amdal.Query);
                    Assert.Equal("Peta Lokasi.pdf", amdal.Selected?.Name);
                    ((RadioButton)restored.FindName("Overview")).IsChecked = true;
                    ((ListBox)restored.FindName("ProjectList")).SelectedItem = SampleData.Companies[0].Projects[0];
                    var aruna = (Workspace)restored.DataContext;
                    Assert.Equal("pdf", aruna.Query);
                    Assert.Equal("Persetujuan Lingkungan.pdf", aruna.Selected?.Name);
                    Assert.Equal("Semester II 2026", aruna.Period);
                    Assert.Equal("Kalimantan Timur", aruna.Site);
                    ((RadioButton)restored.FindName("Companies")).IsChecked = true;
                    Capture(restored, "companies");
                    var companies = (ListBox)restored.FindName("CompanyList");
                    Assert.Equal(2, companies.Items.Count);
                    companies.SelectedItem = SampleData.Companies[1];
                    var bumi = (Workspace)restored.DataContext;
                    Assert.Equal("PT Bumi Lestari Mandiri", bumi.Company);
                    Assert.Equal("RKL-RPL · Semester I 2026", bumi.Project);
                    Assert.Equal(2, bumi.Files.Count);
                }
                finally
                {
                    restored.Close();
                }
            }
            catch (Exception ex) { error = ex; }
            finally { File.Delete(file); File.Delete(file + ".tmp"); }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(30)));
        if (error != null) ExceptionDispatchInfo.Capture(error).Throw();
    }

    static void CheckLocalWorkspaces()
    {
        var folder = Directory.CreateTempSubdirectory();
        string PathIn(string name) => Path.Combine(folder.FullName, name);
        var file = PathIn("projects.sqlite");
        var backup = PathIn("backup.sqlite");
        var copy = PathIn("restored.sqlite");
        var json = PathIn("sample.json");
        var store = new WorkspaceStore(json);
        MainWindow Open()
        {
            var w = new MainWindow(store) { ShowActivated = false, ShowInTaskbar = false, Left = -5000,
                Top = 0, WindowStartupLocation = WindowStartupLocation.Manual };
            w.Show();
            return w;
        }
        var window = Open();
        try
        {
            var local = window.Local;
            void Click(Button button)
            {
                window.UpdateLayout();
                Assert.True(button.IsEnabled && button.IsVisible, button.Name);
                button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                window.UpdateLayout();
            }
            void Save(Button button, string name, bool periodic = false)
            {
                Click(button);
                local.RecordName.Text = name;
                local.Periodic.IsChecked = periodic;
                Click(local.SaveName);
                Assert.False(local.Editor.IsVisible);
            }
            void Filter(CheckBox check)
            {
                check.IsChecked = !check.IsChecked;
                check.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                window.UpdateLayout();
            }
            Assert.True(local.Welcome.IsVisible);
            Assert.False(window.Sample.IsVisible);
            Capture(window, "local-start");
            local.LoadFile(file, true);
            Assert.Empty(local.Companies.Items);
            Save(local.NewCompany, "PT Contoh");
            Save(local.NewProject, "RINTEK");
            Assert.False(local.Periods.IsVisible);
            Save(local.NewProject, "Pelaksanaan RKL-RPL", true);
            Assert.Empty(local.History.Items);
            local.Year.Text = "bad";
            Click(local.OpenPeriod);
            Assert.True(local.Status.IsVisible);
            local.Year.Text = "2026";
            Click(local.OpenPeriod);
            local.Number.SelectedIndex = 1;
            Click(local.OpenPeriod);
            Assert.Equal("Semester II 2026", local.History.Text);
            local.History.SelectedIndex = 0;
            Click(local.OpenPeriod);
            Assert.Equal(2, local.History.Items.Count);
            Assert.Equal("Semester I 2026", local.History.Text);
            foreach (int width in TestWidths)
            {
                window.Width = width;
                window.UpdateLayout();
                Assert.Equal(width >= 740 ? 1 : 0, Grid.GetColumn(local.ProjectCard));
                Assert.True(local.Body.ActualWidth < width);
                Assert.True(local.OpenPeriod.IsVisible);
                Capture(window, $"local-{width}");
            }
            Assert.Equal("Accessibility settings", AccessibleName(window.VisualButton));
            Click(window.VisualButton);
            Assert.True(window.VisualSettings.IsVisible);
            Assert.False(local.IsVisible);
            Assert.True(window.FollowWindows.IsChecked);
            Capture(window, "accessibility-350");
            var toggle = UIElementAutomationPeer.CreatePeerForElement(window.LargerText).GetPattern(PatternInterface.Toggle);
            Assert.IsAssignableFrom<IToggleProvider>(toggle).Toggle();
            Assert.Equal(17, window.FontSize);
            Filter(window.EnhancedFocus);
            var layer = AdornerLayer.GetAdornerLayer(window.EnhancedFocus);
            var before = layer.GetAdorners(window.EnhancedFocus)?.Length ?? 0;
            var focus = new KeyboardFocusChangedEventArgs(Keyboard.PrimaryDevice, 0, null, window.EnhancedFocus)
                { RoutedEvent = Keyboard.GotKeyboardFocusEvent };
            window.EnhancedFocus.RaiseEvent(focus);
            Assert.True(layer.GetAdorners(window.EnhancedFocus)?.Length > 0);
            window.EnhancedFocus.RaiseEvent(new KeyboardFocusChangedEventArgs(Keyboard.PrimaryDevice, 0, window.EnhancedFocus, null)
                { RoutedEvent = Keyboard.LostKeyboardFocusEvent });
            Assert.True((layer.GetAdorners(window.EnhancedFocus)?.Length ?? 0) <= before);
            if (window.HighContrast.IsEnabled) Filter(window.HighContrast);
            if (window.ReduceAnimations.IsChecked != true) Filter(window.ReduceAnimations);
            Assert.True(window.HighContrast.IsChecked);
            Assert.True(window.FontSize > 14);
            Assert.True(store.LoadVisuals().EnhancedFocus);
            Capture(window, "accessibility-large");
            window.Width = 1160;
            Capture(window, "accessibility-1160");
            Click(window.VisualDone);
            Assert.Equal("Semester I 2026", local.History.Text);
            Assert.True(local.IsVisible);
            var popup = Assert.IsType<Popup>(local.Number.Template.FindName("PART_Popup", local.Number));
            Assert.Equal(PopupAnimation.None, popup.PopupAnimation);
            Capture(window, "large-local-1160");
            window.Width = 350;
            Capture(window, "large-local-350");
            Click(window.VisualButton);
            Click(window.ResetVisuals);
            Assert.Equal(new VisualPreferences(), store.LoadVisuals());
            Assert.Equal(14, window.FontSize);
            if (!SystemParameters.HighContrast)
                Assert.NotSame(Brushes.Black, window.FindResource("Ink"));
            Click(window.VisualDone);
            Click(local.ArchiveProject);
            Assert.False(local.Scope.IsVisible);
            Filter(local.ArchivedProjects);
            Assert.Single(local.Projects.Items);
            local.Projects.SelectedIndex = 0;
            Click(local.ArchiveProject);
            Filter(local.ArchivedProjects);
            local.Projects.SelectedIndex = 0;
            Save(local.RenameProject, "Monitoring");
            Save(local.RenameCompany, "PT Example");
            Save(local.NewCompany, "PT Other");
            Assert.Empty(local.Projects.Items);
            Save(local.NewProject, "Monitoring", true);
            Assert.Empty(local.History.Items);
            Click(local.ArchiveCompany);
            Filter(local.ArchivedCompanies);
            local.Companies.SelectedIndex = 0;
            Assert.Empty(local.Projects.Items);
            Click(local.ArchiveCompany);
            Filter(local.ArchivedCompanies);
            local.Companies.SelectedIndex = 0;
            local.Projects.SelectedIndex = 0;
            Assert.Equal("Semester I 2026", local.History.Text);
            Assert.False(File.Exists(json));
            local.SaveBackup(json);
            Assert.False(File.Exists(json));
            Assert.True(local.Status.IsVisible);
            local.SaveBackup(backup);
            var bytes = File.ReadAllBytes(backup);
            local.SaveBackup(backup);
            Assert.True(local.Status.IsVisible);
            Assert.Equal(bytes, File.ReadAllBytes(backup));
            Save(local.RenameCompany, "Changed");
            local.RestoreBackup(backup, copy);
            Assert.Equal("PT Example", local.ScopeCompany.Text);
            Assert.Equal(bytes, File.ReadAllBytes(backup));
            Click(local.SampleButton);
            Assert.DoesNotContain("PT Example", File.ReadAllText(json));
            Assert.False(local.IsVisible);
            window.Settings.IsChecked = true;
            Click(window.SampleVisualButton);
            Filter(window.LargerText);
            Click(window.VisualDone);
            Assert.True(window.Preferences.IsVisible);
            window.Documents.IsChecked = true;
            window.UpdateLayout();
            Assert.True(window.Library.IsVisible, "Returning to documents after settings");
            Capture(window, "large-sample-350");
            Click(window.ExitSample);
            Assert.False(window.Sample.IsVisible);
            Assert.False(window.SearchArea.IsVisible);
            window.Close();
            window = Open();
            local = window.Local;
            Assert.True(window.LargerText.IsChecked);
            Assert.Equal(17, window.FontSize);
            Assert.Equal(copy, local.Location.ToolTip);
            Assert.True(local.Scope.IsVisible);
            Assert.Equal("Monitoring", local.ScopeProject.Text);
            Assert.Equal("Semester I 2026", local.History.Text);
            var damaged = PathIn("damaged.sqlite");
            File.WriteAllText(damaged, "invalid");
            local.LoadFile(damaged, false);
            Assert.True(local.Status.IsVisible);
            Assert.Equal(copy, local.Location.ToolTip);
            Assert.Equal("invalid", File.ReadAllText(damaged));
            Assert.Equal("PT Example", local.ScopeCompany.Text);
            // Simulate losing the database while switching to a different company.
            local.CloseDatabase();
            local.Companies.SelectedIndex = 1;
            Assert.True(local.Status.IsVisible);
            Assert.False(local.Scope.IsVisible);
            Assert.Empty(local.Projects.Items);
            window.Close();
            File.Move(copy, PathIn("moved.sqlite"));
            window = Open();
            Assert.True(window.Local.Status.IsVisible);
            Assert.True(window.Local.Welcome.IsVisible);
            Assert.False(File.Exists(copy));
            File.Delete(store.VisualFile);
            Directory.CreateDirectory(store.VisualFile);
            Click(window.VisualButton);
            Filter(window.LargerText);
            Assert.Contains("session only", window.VisualStatus.Text, StringComparison.Ordinal);
        }
        finally
        {
            window.Close();
            folder.Delete(recursive: true);
        }
    }

    static string AccessibleName(Button button)
    {
        var peer = UIElementAutomationPeer.CreatePeerForElement(button);
        Assert.NotNull(peer);
        Assert.Equal(AutomationControlType.Button, peer.GetAutomationControlType());
        Assert.NotNull(peer.GetPattern(PatternInterface.Invoke));
        return peer.GetName();
    }

    static void CheckDocumentActions(Window window, Workspace vm, ListBox files)
    {
        var provider = UIElementAutomationPeer.CreatePeerForElement(files).GetPattern(PatternInterface.Selection);
        Assert.False(Assert.IsAssignableFrom<ISelectionProvider>(provider).CanSelectMultiple);
        var mainList = (ItemsControl)window.FindName("MainList");
        Assert.Equal("Main documents", UIElementAutomationPeer.CreatePeerForElement(mainList).GetName());
        Assert.Equal($"Preview {vm.MainDocuments[0].Name}", AccessibleName(PreviewButton(window, 0)));
        Assert.Equal("Preview", AccessibleName((Button)window.FindName("PreviewButton")));
        var actions = new[] { (Button)window.FindName("Add"), (Button)window.FindName("AddNarrow") };
        var action = Assert.Single(actions, b => b.IsVisible);
        Assert.Equal("Add to collection", AccessibleName(action));
        action.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.Equal("Remove bookmark", AccessibleName(action));
        Assert.Equal(1, vm.Count);
        files.SelectedIndex = 1;
        Assert.Equal("Add to collection", AccessibleName(action));
        Assert.Equal(1, vm.Count);
        files.SelectedIndex = 0;
        action.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.Equal(0, vm.Count);
        Assert.Equal("Add to collection", AccessibleName(action));
    }

    static void CheckLongNames(Window window, Workspace original)
    {
        const string company = "PT Contoh Pengelolaan Lingkungan dan Pemantauan Kualitas Air Nusantara";
        const string report = "Laporan Pelaksanaan Pengelolaan dan Pemantauan Lingkungan Semester II 2026.docx";
        var sample = SampleData.Companies[0];
        var project = sample.Projects[0] with { MainDocuments = [original.MainDocuments[0] with { Name = report }] };
        window.DataContext = new Workspace(sample with { Name = company, Projects = [project] }, project, new ProjectState());
        window.UpdateLayout();
        var link = (Button)window.FindName("CompanyLink");
        Assert.Equal(company, AccessibleName(link));
        var label = Assert.IsType<TextBlock>(link.Content);
        Assert.True(label.ActualHeight > label.FontSize * 2);
        Assert.True(link.ActualWidth < window.ActualWidth);
        Assert.Equal($"Preview {report}", AccessibleName(PreviewButton(window, 0)));
        window.DataContext = original;
        window.UpdateLayout();
    }

    static Button PreviewButton(Window window, int index)
    {
        window.UpdateLayout();
        var list = (ItemsControl)window.FindName("MainList");
        return FindPreview(list.ItemContainerGenerator.ContainerFromIndex(index))!;
    }

    static Button? FindPreview(DependencyObject root)
    {
        if (root is Button button) return button;
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
            if (FindPreview(VisualTreeHelper.GetChild(root, i)) is { } found) return found;
        return null;
    }

    static void Capture(Window window, int width) => Capture(window, $"workspace-{width}", width == 800 ? 144 : 96);

    static void Capture(Window window, string name, int dpi = 96)
    {
        if (Environment.GetEnvironmentVariable("PAGEFORTYTWO_SCREENSHOTS") is not { } folder) return;
        window.UpdateLayout();
        var root = (FrameworkElement)window.Content;
        var width = root.ActualWidth > 0 ? root.ActualWidth : window.Width;
        var height = root.ActualHeight > 0 ? root.ActualHeight : window.Height;
        if (root.ActualWidth == 0)
        {
            root.Measure(new Size(width, height));
            root.Arrange(new Rect(0, 0, width, height));
            root.UpdateLayout();
        }
        var image = new RenderTargetBitmap((int)(width * dpi / 96), (int)(height * dpi / 96), dpi, dpi, PixelFormats.Pbgra32);
        image.Render(root);
        var png = new PngBitmapEncoder();
        png.Frames.Add(BitmapFrame.Create(image));
        using var output = File.Create(Path.Combine(folder, $"{name}.png"));
        png.Save(output);
    }
}
