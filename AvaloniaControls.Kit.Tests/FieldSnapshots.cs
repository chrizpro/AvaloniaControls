using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using AvaloniaControls.Kit.Controls;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

/// <summary>Review-only render (the published figure is drawn by <see cref="DocsFigures"/>). Dedicated documentation posters keep each field discoverable on its own page.</summary>
public class FieldSnapshots
{
    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Individual_fields(string theme)
    {
        Capture(theme, "text-field", new TextField { Label = "Name", Text = "Ada Lovelace", HelperText = "Shown to your team", IsClearable = true });
        Capture(theme, "text-area", new TextArea { Label = "Release notes", Text = "Notify me when the deployment is complete." });
        Capture(theme, "password-field", new TextField { IsPassword = true, Label = "Password", Text = "not-a-real-password" });
        Capture(theme, "search-bar", new SearchBar { Watermark = "Search projects", Text = "Avalonia" });
        Capture(theme, "numeric-field", new NumericField { Label = "Quantity", Value = 2, Minimum = 1, Maximum = 10 });
        Capture(theme, "switch", new Switch { Content = "Notifications", IsChecked = true });
        Capture(theme, "segmented-control-field", new SegmentedControl { ItemsSource = new[] { "Grid", "List" }, SelectedIndex = 0, Width = 180 });
    }

    private static void Capture(string theme, string name, Control control) => SnapshotHarness.Capture(
        $"{name}-{theme.ToLowerInvariant()}", theme, 520, 180,
        new Border { Padding = new Thickness(24), Child = control });
}


