using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using AvaloniaControls.Kit.Adaptive;
using AvaloniaControls.Kit.Controls;
using Xunit;
using KitButton = AvaloniaControls.Kit.Controls.Button;

namespace AvaloniaControls.Kit.Tests;

/// <summary>
/// Figures showing the compact, touch-driven layout at a real phone size.
/// </summary>
/// <remarks>
/// These are rendered by forcing the adaptive axis rather than by running on a phone, which is the
/// same thing the documentation site's device frame does — so a figure here and the live playground
/// there are showing the same code path, not two approximations of it.
/// </remarks>
public class MobileSnapshots
{
    private const double PhoneWidth = 390;
    private const double PhoneHeight = 720;

    private static readonly string[] Regions = ["Europe", "North America", "Asia Pacific", "South America"];

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Compact_layout(string theme)
    {
        // Cropped shorter than a real screen: the layout is what the figure is about, and the empty
        // half below it is only whitespace on the page.
        SnapshotHarness.CaptureFigure(
            $"mobile-compact-{theme.ToLowerInvariant()}", theme, PhoneWidth, 520, Screen(out _));
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Selection_sheet(string theme)
    {
        var screen = Screen(out var dropdown);

        SnapshotHarness.CaptureFigure(
            $"mobile-sheet-{theme.ToLowerInvariant()}", theme, PhoneWidth, PhoneHeight, screen,
            after: () =>
            {
                dropdown.IsDropDownOpen = true;
                Dispatcher.UIThread.RunJobs();

                // The sheet rises over 220ms. Headless transitions run on the real clock, so the
                // frame has to be captured after that time has actually passed or the panel is
                // caught still below the bottom of the window.
                Thread.Sleep(400);

                // Three passes: the first settles the transition, the rest give the list's
                // virtualizing panel a chance to realize the rows the first pass only reserved
                // space for. One pass captures a sheet with a single visible item.
                for (var i = 0; i < 3; i++)
                {
                    AvaloniaHeadlessPlatform.ForceRenderTimerTick();
                    Dispatcher.UIThread.RunJobs();
                }
            },
            scale: 1);
    }

    /// <summary>A plausible phone screen: a card, a field and a pair of actions.</summary>
    private static Control Screen(out Dropdown dropdown)
    {
        dropdown = new Dropdown
        {
            Label = "Region",
            PlaceholderText = "Choose a region",
            ItemsSource = Regions,
            SelectedIndex = 0,
        };

        var panel = new StackPanel
        {
            Spacing = 16,
            Children =
            {
                new TextBlock
                {
                    Text = "New deployment",
                    FontSize = 22,
                    FontWeight = FontWeight.SemiBold,
                },
                new Card
                {
                    Title = "Staging",
                    Subtitle = "Updated 2 minutes ago",
                    IsClickable = true,
                    Content = new TextBlock
                    {
                        Text = "Rolled out to 3 of 3 instances. No errors in the last hour.",
                        TextWrapping = TextWrapping.Wrap,
                    },
                },
                dropdown,
                new KitButton
                {
                    Content = "Deploy",
                    Size = ControlSize.Small,
                    IsFullWidth = true,
                },
                new KitButton
                {
                    Content = "Cancel",
                    Variant = ButtonVariant.Text,
                    Size = ControlSize.Small,
                    IsFullWidth = true,
                },
            },
        };

        var host = new Border
        {
            Padding = new Avalonia.Thickness(16),
            VerticalAlignment = VerticalAlignment.Top,
            Child = panel,
        };

        // Forced rather than measured: the headless window is sized to a phone, but stating both
        // values makes the figure independent of the breakpoint constants.
        KitAdaptive.SetFormFactor(host, FormFactor.Compact);
        KitAdaptive.SetInputMode(host, InputMode.Touch);

        return host;
    }
}
