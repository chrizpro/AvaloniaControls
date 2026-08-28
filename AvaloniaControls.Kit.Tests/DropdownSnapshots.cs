using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using AvaloniaControls.Kit.Controls;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

/// <summary>Visual sweep of the <see cref="Dropdown"/> variants and states.</summary>
public class DropdownSnapshots
{
    private static readonly string[] Fruit = ["Apricot", "Blackberry", "Clementine", "Damson", "Elderberry"];

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Variants(string theme)
    {
        SnapshotHarness.CaptureFigure($"dropdowns-{theme.ToLowerInvariant()}", theme, 1000, 240, Row(
            Column(
                Make(d =>
                {
                    d.Label = "Outlined";
                    d.PlaceholderText = "Pick a fruit";
                    d.HelperText = "The default field treatment.";
                }),
                Make(d =>
                {
                    d.Label = "Filled";
                    d.Variant = FieldVariant.Filled;
                    d.SelectedIndex = 1;
                    d.IsClearable = true;
                    d.HelperText = "Clearable once something is picked.";
                })),
            Column(
                Make(d =>
                {
                    d.Label = "With an error";
                    d.ErrorText = "Pick something before continuing.";
                    d.PlaceholderText = "Required";
                }),
                Make(d =>
                {
                    d.Label = "With a leading icon";
                    d.Icon = new TextBlock { Text = "◆" };
                    d.SelectedIndex = 2;
                })),
            Column(
                Make(d =>
                {
                    d.Label = "Loading";
                    d.IsLoading = true;
                    d.PlaceholderText = "Fetching…";
                }),
                Make(d =>
                {
                    d.Label = "Disabled";
                    d.IsEnabled = false;
                    d.SelectedIndex = 0;
                })),
            Column(
                Make(d =>
                {
                    d.Size = ControlSize.Small;
                    d.PlaceholderText = "Small";
                }),
                Make(d =>
                {
                    d.Size = ControlSize.Large;
                    d.PlaceholderText = "Large";
                }))));
    }

    private static Dropdown Make(Action<Dropdown> configure)
    {
        var dropdown = new Dropdown { ItemsSource = Fruit, Width = 210 };
        configure(dropdown);
        return dropdown;
    }

    private static Control Row(params Control[] items) => Stack(Orientation.Horizontal, 20, items);

    private static Control Column(params Control[] items) => Stack(Orientation.Vertical, 20, items);

    private static Control Stack(Orientation orientation, double spacing, Control[] items)
    {
        var panel = new StackPanel
        {
            Orientation = orientation,
            Spacing = spacing,
            Margin = orientation == Orientation.Horizontal ? new Thickness(24) : default,
            VerticalAlignment = VerticalAlignment.Top,
        };

        foreach (var item in items)
        {
            panel.Children.Add(item);
        }

        return panel;
    }
}
