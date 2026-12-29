using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace PageFortyTwo;

public partial class MainWindow
{
    VisualPreferences visuals = new();
    bool updatingVisuals;
    Button? visualOrigin;
    FocusOutline? outline;
    static readonly string[] Palette = ["Card", "Surface", "Backdrop", "Ink", "Subtle", "Line",
        "Hover", "Selection", "Accent", "OnAccent", "SelectedOutline"];

    void InitializeVisuals()
    {
        visuals = store.LoadVisuals();
        VisualStatus.Text = "Changes apply immediately to both workspaces on this computer.";
        foreach (var combo in new[] { Local.History, Local.Number, SiteBox, PeriodBox })
        {
            combo.Loaded += (_, _) =>
            {
                if (combo.Template.FindName("PART_Popup", combo) is Popup popup)
                    popup.SetResourceReference(Popup.PopupAnimationProperty, "DropDownMotion");
            };
        }
        ApplyVisuals();
        SystemParameters.StaticPropertyChanged += WindowsChanged;
        Closed += (_, _) => SystemParameters.StaticPropertyChanged -= WindowsChanged;
    }

    void OpenVisuals(object sender, RoutedEventArgs e)
    {
        visualOrigin = (Button)sender;
        Suggestions.IsOpen = false;
        Sample.Visibility = Local.Visibility = Visibility.Collapsed;
        VisualSettings.Visibility = Visibility.Visible;
        LayoutShell(ActualWidth);
        FollowWindows.Focus();
    }

    void CloseVisuals(object sender, RoutedEventArgs e)
    {
        VisualSettings.Visibility = Visibility.Collapsed;
        if (visualOrigin == SampleVisualButton) Sample.Visibility = Visibility.Visible;
        else Local.Visibility = Visibility.Visible;
        LayoutShell(ActualWidth);
        visualOrigin?.Focus();
    }

    void WindowsChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(SystemParameters.HighContrast) or nameof(SystemParameters.ClientAreaAnimation)
            or nameof(SystemParameters.ComboBoxAnimation) or null or "")
            ApplyVisuals();
    }

    void VisualChanged(object sender, RoutedEventArgs e)
    {
        if (updatingVisuals) return;
        if (sender == ResetVisuals) visuals = new();
        else
        {
            bool follow = FollowWindows.IsChecked == true && sender != HighContrast && sender != ReduceAnimations;
            visuals = new VisualPreferences(follow, !follow && HighContrast.IsChecked == true,
                LargerText.IsChecked == true, EnhancedFocus.IsChecked == true, !follow && ReduceAnimations.IsChecked == true);
        }
        ApplyVisuals();
        try
        {
            store.SaveVisuals(visuals);
            VisualStatus.Text = "Saved for both workspaces on this computer.";
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            VisualStatus.Text = "These changes apply for this session only. Check folder permissions and try again.";
        }
    }

    void ApplyVisuals()
    {
        var systemContrast = SystemParameters.HighContrast;
        var contrast = systemContrast || visuals.HighContrast;
        var reduce = visuals.FollowWindows
            ? !SystemParameters.ClientAreaAnimation || !SystemParameters.ComboBoxAnimation
            : visuals.ReduceAnimations;
        updatingVisuals = true;
        FollowWindows.IsChecked = visuals.FollowWindows;
        HighContrast.IsChecked = contrast;
        HighContrast.IsEnabled = !systemContrast;
        LargerText.IsChecked = visuals.LargerText;
        EnhancedFocus.IsChecked = visuals.EnhancedFocus;
        ReduceAnimations.IsChecked = reduce;
        updatingVisuals = false;
        WindowsHint.Text = systemContrast
            ? "Windows high contrast is on. Change your contrast theme in Windows to turn it off."
            : "Use Windows contrast and motion preferences. Changing either option below switches to manual control.";
        Resources["DropDownMotion"] = reduce ? PopupAnimation.None : SystemParameters.ComboBoxPopupAnimation;
        FontSize = visuals.LargerText ? 17 : 14;
        Resources["SmallText"] = visuals.LargerText ? 15d : 12d;
        Resources["DetailText"] = visuals.LargerText ? 16d : 13d;
        Resources["FileText"] = visuals.LargerText ? 18d : 15d;

        foreach (var key in Palette) Resources.Remove(key);
        if (contrast)
        {
            Resources["Card"] = Resources["Surface"] = Resources["Backdrop"] =
                systemContrast ? SystemColors.WindowBrush : Brushes.White;
            Resources["Ink"] = Resources["Subtle"] = Resources["Line"] = Resources["SelectedOutline"] =
                systemContrast ? SystemColors.WindowTextBrush : Brushes.Black;
            Resources["Accent"] = systemContrast ? SystemColors.HighlightBrush : Brushes.DarkBlue;
            Resources["OnAccent"] = systemContrast ? SystemColors.HighlightTextBrush : Brushes.White;
            Resources["Selection"] = systemContrast ? SystemColors.WindowBrush : Brushes.LightSkyBlue;
            Resources["Hover"] = systemContrast ? Brushes.Transparent : Brushes.LightGray;
        }
        LayoutShell(ActualWidth > 0 ? ActualWidth : Width);
        UpdateOutline(Keyboard.FocusedElement as UIElement);
    }

    protected override void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
    {
        base.OnGotKeyboardFocus(e);
        UpdateOutline(e.NewFocus as UIElement);
    }

    protected override void OnLostKeyboardFocus(KeyboardFocusChangedEventArgs e)
    {
        base.OnLostKeyboardFocus(e);
        UpdateOutline(null);
    }

    void UpdateOutline(UIElement? target)
    {
        if (outline != null)
        {
            (VisualTreeHelper.GetParent(outline) as AdornerLayer)?.Remove(outline);
            outline = null;
        }
        if (visuals.EnhancedFocus && target != null && Window.GetWindow(target) == this &&
            AdornerLayer.GetAdornerLayer(target) is { } layer)
        {
            outline = new FocusOutline(target) { IsHitTestVisible = false };
            layer.Add(outline);
        }
    }

    sealed class FocusOutline(UIElement target) : Adorner(target)
    {
        protected override void OnRender(DrawingContext drawingContext)
        {
            var bounds = new Rect(AdornedElement.RenderSize);
            drawingContext.DrawRoundedRectangle(null, new Pen(Brushes.White, 5), bounds, 5, 5);
            drawingContext.DrawRoundedRectangle(null, new Pen(Brushes.Black, 3), bounds, 5, 5);
        }
    }
}
