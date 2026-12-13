using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using AvaloniaControls.Kit.Controls;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

/// <summary>Review-only render (the published figure is drawn by <see cref="DocsFigures"/>). Published light and dark visual coverage for the Phase 1 form-control family.</summary>
public class FormSnapshots
{
    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Fields(string theme)
    {
        SnapshotHarness.Capture($"form-controls-{theme.ToLowerInvariant()}", theme, 560, 500,
            new StackPanel
            {
                Margin = new Thickness(24), Spacing = 14,
                Children =
                {
                    new TextField { Width = 280, Label = "Name", Text = "Ada Lovelace", HelperText = "Shown to your team." },
                    new TextField { Width = 280, Label = "Email", Text = "not-an-email", ErrorText = "Enter a valid email address." },
                    new TextArea { Width = 280, Label = "Notes", Text = "Deployment notes." },
                    new TextField { IsPassword = true, Width = 280, Label = "Password", Text = "secret" },
                    new SearchBar { Width = 280, Text = "Query" },
                    new NumericField { Width = 180, Label = "Quantity", Value = 2, Minimum = 1, Maximum = 10 },
                    new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 10, Children = { new Switch { IsChecked = true }, new SegmentedControl { ItemsSource = new[] { "Grid", "List" }, SelectedIndex = 0, Width = 180 } } },
                },
            });
    }
}
