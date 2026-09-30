using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Media;
using AvaloniaControls.Kit.Controls;
using Xunit;
using KitCheckBox = AvaloniaControls.Kit.Controls.CheckBox;
using KitRadioButton = AvaloniaControls.Kit.Controls.RadioButton;

namespace AvaloniaControls.Kit.Tests;

/// <summary>Review-only render (the published figure is drawn by <see cref="DocsFigures"/>). Published visual coverage for the check box and radio button themes.</summary>
public class ToggleSnapshots
{
    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void States(string theme)
    {
        SnapshotHarness.Capture($"toggles-states-{theme.ToLowerInvariant()}", theme, 560, 210,
            new StackPanel
            {
                Spacing = 18,
                Margin = new Thickness(24),
                Children =
                {
                    Group("Checkboxes",
                        new KitCheckBox { Content = "Unchecked" },
                        new KitCheckBox { Content = "Checked", IsChecked = true },
                        new KitCheckBox { Content = "Mixed", IsThreeState = true, IsChecked = null },
                        new KitCheckBox { Content = "Disabled", IsChecked = true, IsEnabled = false }),
                    Group("Radio buttons",
                        new KitRadioButton { Content = "Standard", GroupName = "snapshot" },
                        new KitRadioButton { Content = "Selected", GroupName = "snapshot", IsChecked = true },
                        new KitRadioButton { Content = "Disabled", GroupName = "snapshot", IsEnabled = false }),
                },
            });
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Sizing(string theme)
    {
        SnapshotHarness.Capture($"toggles-sizing-{theme.ToLowerInvariant()}", theme, 560, 170,
            new StackPanel
            {
                Spacing = 18,
                Margin = new Thickness(24),
                Children =
                {
                    Group("Checkbox size", Sizes(size => new KitCheckBox { Content = size.ToString(), Size = size, IsChecked = true })),
                    Group("Radio size", Sizes(size => new KitRadioButton { Content = size.ToString(), Size = size, IsChecked = true })),
                },
            });
    }

    private static Control[] Sizes(Func<ControlSize, Control> create) =>
        Enum.GetValues<ControlSize>().Select(create).ToArray();

    private static StackPanel Group(string caption, params Control[] controls)
    {
        var row = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 16,
            VerticalAlignment = VerticalAlignment.Center,
        };

        foreach (var control in controls)
        {
            row.Children.Add(control);
        }

        return new StackPanel
        {
            Spacing = 8,
            Children =
            {
                new TextBlock { Text = caption, FontSize = 11, FontWeight = FontWeight.SemiBold, Opacity = 0.55 },
                row,
            },
        };
    }
}

