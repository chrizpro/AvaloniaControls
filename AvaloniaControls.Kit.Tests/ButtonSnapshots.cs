using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Media;
using AvaloniaControls.Kit.Controls;
using Xunit;
using KitButton = AvaloniaControls.Kit.Controls.Button;

namespace AvaloniaControls.Kit.Tests;

/// <summary>
/// One figure per section of the Button documentation page.
/// </summary>
/// <remarks>
/// Each of these is both the reference image for its section and the poster the interactive example
/// sits behind until someone runs it. That pairing is the point: what you look at before pressing
/// "Try it" and what you get after are painted by the same controls, so the still frame cannot
/// promise something the live one does not do.
/// </remarks>
public class ButtonSnapshots
{
    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Emphasis(string theme)
    {
        SnapshotHarness.CaptureFigure($"button-emphasis-{theme.ToLowerInvariant()}", theme, 575, 170, Stack(
            Labelled("Highest emphasis",
                new KitButton { Content = "Save changes", Variant = ButtonVariant.Filled },
                new KitButton { Content = "Save changes", Variant = ButtonVariant.Tonal },
                new KitButton { Content = "Save changes", Variant = ButtonVariant.Outlined },
                new KitButton { Content = "Save changes", Variant = ButtonVariant.Text }),
            Labelled("Destructive",
                new KitButton { Content = "Delete", Variant = ButtonVariant.Danger },
                new KitButton { Content = "Delete", Variant = ButtonVariant.DangerOutlined })));
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Sizing(string theme)
    {
        SnapshotHarness.CaptureFigure($"button-sizing-{theme.ToLowerInvariant()}", theme, 470, 270, Stack(
            Labelled("Size — 30, 38 and 46px",
                new KitButton { Content = "Small", Size = ControlSize.Small },
                new KitButton { Content = "Medium", Size = ControlSize.Medium },
                new KitButton { Content = "Large", Size = ControlSize.Large }),
            Labelled("Shape",
                new KitButton { Content = "Rounded", Variant = ButtonVariant.Tonal },
                new KitButton { Content = "Pill", Variant = ButtonVariant.Tonal, Shape = ButtonShape.Pill },
                new KitButton { Content = "Square", Variant = ButtonVariant.Tonal, Shape = ButtonShape.Square }),
            Labelled("IsFullWidth — stretches to whatever it is placed in",
                new Border
                {
                    Width = 320,
                    Child = new KitButton { Content = "Continue", IsFullWidth = true },
                })));
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Icons(string theme)
    {
        SnapshotHarness.CaptureFigure($"button-icons-{theme.ToLowerInvariant()}", theme, 430, 170, Stack(
            Labelled("Placement",
                new KitButton { Content = "Confirm", Icon = "✓" },
                new KitButton
                {
                    Content = "Continue",
                    Icon = "→",
                    IconPlacement = IconPlacement.Right,
                    Variant = ButtonVariant.Outlined,
                }),
            Labelled("Icon only — no Content",
                new KitButton { Icon = "✓", Variant = ButtonVariant.Filled },
                new KitButton { Icon = "★", Variant = ButtonVariant.Tonal },
                new KitButton { Icon = "↗", Variant = ButtonVariant.Outlined, Shape = ButtonShape.Pill })));
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void States(string theme)
    {
        SnapshotHarness.CaptureFigure($"button-states-{theme.ToLowerInvariant()}", theme, 415, 170, Stack(
            Labelled("Loading — the ring replaces the icon, and activation is swallowed",
                new KitButton { Content = "Submit", IsLoading = true },
                new KitButton { Content = "Submit", IsLoading = true, Variant = ButtonVariant.Outlined },
                new KitButton { Content = "Submit", IsLoading = true, Variant = ButtonVariant.Text }),
            Labelled("Disabled — one appearance for every variant",
                new KitButton { Content = "Filled", IsEnabled = false },
                new KitButton { Content = "Outlined", IsEnabled = false, Variant = ButtonVariant.Outlined },
                new KitButton { Content = "Danger", IsEnabled = false, Variant = ButtonVariant.Danger })));
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Feedback(string theme)
    {
        SnapshotHarness.CaptureFigure($"button-feedback-{theme.ToLowerInvariant()}", theme, 520, 220, Stack(
            Labelled("Elevation — flat through raised",
                new KitButton { Content = "Flat" },
                new KitButton { Content = "Low", Elevation = 1 },
                new KitButton { Content = "Raised", Elevation = 2 },
                new KitButton { Content = "High", Elevation = 4 }),
            Labelled("Feedback and a custom loading slot",
                new KitButton { Content = "Click me", IsRippleEnabled = true, Elevation = 2 },
                new KitButton { Content = "Save", IsLoading = true, LoadingContent = "…" },
                new KitButton { Content = "No motion", IsAnimationEnabled = false })));
    }

    private static StackPanel Stack(params Control[] groups)
    {
        var panel = new StackPanel { Spacing = 18, Margin = new Thickness(24) };

        foreach (var group in groups)
        {
            panel.Children.Add(group);
        }

        return panel;
    }

    /// <summary>A caption over a row, so a figure can carry more than one idea without ambiguity.</summary>
    private static StackPanel Labelled(string caption, params Control[] items)
    {
        var row = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 12,
            VerticalAlignment = VerticalAlignment.Center,
        };

        foreach (var item in items)
        {
            row.Children.Add(item);
        }

        return new StackPanel
        {
            Spacing = 8,
            Children =
            {
                new TextBlock
                {
                    Text = caption,
                    FontSize = 11,
                    FontWeight = FontWeight.SemiBold,
                    Opacity = 0.55,
                },
                row,
            },
        };
    }
}
