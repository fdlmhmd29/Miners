using System.IO;
using System.Runtime.ExceptionServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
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
                var app = new App();
                app.InitializeComponent();
                var window = new MainWindow(store) { ShowActivated = false, ShowInTaskbar = false, Left = -5000, Top = 0,
                    WindowStartupLocation = WindowStartupLocation.Manual };
                window.Show();
                try
                {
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
