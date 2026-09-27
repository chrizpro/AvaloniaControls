using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Media;
using AvaloniaControls.Kit.Adaptive;
using AvaloniaControls.Kit.Controls;
using Xunit;
using KitSlider = AvaloniaControls.Kit.Controls.Slider;

namespace AvaloniaControls.Kit.Tests;

/// <summary>One figure per section of the Slider documentation page.</summary>
public class SliderSnapshots
{
    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Anatomy(string theme)
    {
        SnapshotHarness.CaptureFigure($"slider-anatomy-{theme.ToLowerInvariant()}", theme, 460, 240, Column(
            Slider(s =>
            {
                s.Label = "Volume";
                s.Value = 65;
                s.ShowValue = true;
                s.ValueSuffix = "%";
                s.HelperText = "Applies to notifications only.";
            }),
            Slider(s =>
            {
                s.Label = "Budget";
                s.Value = 30;
                s.ShowValue = true;
                s.ValueFormat = "C0";
                s.Maximum = 100;
                s.ErrorText = "Below the minimum for this plan.";
            })));
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Sizes(string theme)
    {
        SnapshotHarness.CaptureFigure($"slider-sizes-{theme.ToLowerInvariant()}", theme, 420, 210, Column(
            Slider(s =>
            {
                s.Label = "Small";
                s.Size = ControlSize.Small;
                s.Value = 30;
            }),
            Slider(s =>
            {
                s.Label = "Medium";
                s.Value = 55;
            }),
            Slider(s =>
            {
                s.Label = "Large";
                s.Size = ControlSize.Large;
                s.Value = 80;
            })));
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Ticks(string theme)
    {
        SnapshotHarness.CaptureFigure($"slider-ticks-{theme.ToLowerInvariant()}", theme, 420, 210, Column(
            Slider(s =>
            {
                s.Label = "Ticks every 10";
                s.ShowTicks = true;
                s.TickFrequency = 10;
                s.Value = 40;
            }),
            Slider(s =>
            {
                s.Label = "Snapped to the ticks";
                s.ShowTicks = true;
                s.TickFrequency = 25;
                s.IsSnapToTickEnabled = true;
                s.Value = 75;
                s.ShowValue = true;
            })));
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Orientation(string theme)
    {
        var vertical = Vertical(s => s.Value = 60);

        var verticalLarge = Vertical(s =>
        {
            s.Size = ControlSize.Large;
            s.Value = 35;
            s.ShowTicks = true;
            s.TickFrequency = 25;
        });

        var row = new StackPanel
        {
            Orientation = Avalonia.Layout.Orientation.Horizontal,
            Spacing = 40,
            Margin = new Thickness(24),
            HorizontalAlignment = HorizontalAlignment.Center,
            Children = { vertical, verticalLarge },
        };

        SnapshotHarness.CaptureFigure($"slider-orientation-{theme.ToLowerInvariant()}", theme, 260, 210, row);
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Touch(string theme)
    {
        var host = Column(
            Slider(s =>
            {
                s.Label = "Pointer — an 18px knob";
                s.Value = 45;
                s.ShowValue = true;
            }));

        var touchHost = Column(
            Slider(s =>
            {
                s.Label = "Touch — the same slider";
                s.Value = 45;
                s.ShowValue = true;
            }));

        KitAdaptive.SetInputMode(touchHost, InputMode.Touch);

        var stack = new StackPanel
        {
            Spacing = 4,
            Children = { host, touchHost },
        };

        SnapshotHarness.CaptureFigure($"slider-touch-{theme.ToLowerInvariant()}", theme, 420, 190, stack);
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void States(string theme)
    {
        SnapshotHarness.CaptureFigure($"slider-states-{theme.ToLowerInvariant()}", theme, 440, 220, Column(
            Slider(s =>
            {
                s.Label = "Budget";
                s.Value = 22;
                s.ShowValue = true;
                s.ValueFormat = "C0";
                s.ErrorText = "Below the minimum for this plan.";
            }),
            Slider(s =>
            {
                s.Label = "Disabled";
                s.Value = 60;
                s.ShowValue = true;
                s.IsEnabled = false;
                s.HelperText = "Unavailable on the current plan.";
            })));
    }

    /// <summary>A horizontal slider at a fixed width, which is how one is normally laid out.</summary>
    private static KitSlider Slider(Action<KitSlider> configure)
    {
        var slider = new KitSlider { Width = 320, Minimum = 0, Maximum = 100 };
        configure(slider);
        return slider;
    }

    /// <summary>A vertical slider. Height is the axis that matters; width is left to the control.</summary>
    private static KitSlider Vertical(Action<KitSlider> configure)
    {
        var slider = new KitSlider
        {
            Orientation = Avalonia.Layout.Orientation.Vertical,
            Height = 150,
            Minimum = 0,
            Maximum = 100,
        };

        configure(slider);
        return slider;
    }

    private static Border Column(params Control[] items)
    {
        var panel = new StackPanel { Spacing = 20 };

        foreach (var item in items)
        {
            panel.Children.Add(item);
        }

        return new Border
        {
            Padding = new Thickness(24, 16),
            HorizontalAlignment = HorizontalAlignment.Center,
            Child = panel,
        };
    }
}
