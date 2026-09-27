using Avalonia;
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
using KitSlider = AvaloniaControls.Kit.Controls.Slider;

namespace AvaloniaControls.Kit.Tests;

/// <summary>Figures for the Sheet documentation page.</summary>
/// <remarks>
/// Unlike the dropdown's sheet, these render in place rather than in the window's overlay layer, so
/// they can be captured at the usual 2x — the overlay sits outside the layout transform the scale
/// comes from, and these do not.
/// </remarks>
public class SheetSnapshots
{
    private const double PhoneWidth = 390;
    private const double PhoneHeight = 620;

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Anatomy(string theme)
    {
        var sheet = new Sheet
        {
            Title = "Filters",
            Content = Filters(),
        };

        SnapshotHarness.CaptureFigure(
            $"sheet-anatomy-{theme.ToLowerInvariant()}", theme, PhoneWidth, PhoneHeight,
            Screen(sheet),
            after: () => Open(sheet));
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Detents(string theme)
    {
        var content = MakeSheet(SheetDetent.Content, "Content");
        var half = MakeSheet(SheetDetent.Half, "Half");
        var large = MakeSheet(SheetDetent.Large, "Large");

        var row = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 20,
            Children = { Phone(content), Phone(half), Phone(large) },
        };

        SnapshotHarness.CaptureFigure(
            $"sheet-detents-{theme.ToLowerInvariant()}", theme, 3 * PhoneWidth / 2 + 60, 440, row,
            after: () =>
            {
                Open(content);
                Open(half);
                Open(large);
            },
            scale: 1);
    }

    private static Sheet MakeSheet(SheetDetent detent, string title) => new()
    {
        Detent = detent,
        Title = title,
        Content = new TextBlock
        {
            Text = "The panel takes its height from the detent, measured against the space it has.",
            TextWrapping = TextWrapping.Wrap,
        },
    };

    /// <summary>A page with a sheet over it, at phone width and forced to the touch code path.</summary>
    private static Control Screen(Sheet sheet)
    {
        var page = new StackPanel
        {
            Spacing = 14,
            Margin = new Thickness(16),
            Children =
            {
                new TextBlock { Text = "Results", FontSize = 22, FontWeight = FontWeight.SemiBold },
                new Card
                {
                    Title = "Staging",
                    Subtitle = "3 deployments",
                    Content = new TextBlock { Text = "Filtered by region and status.", TextWrapping = TextWrapping.Wrap },
                },
            },
        };

        var host = new Panel { Children = { page, sheet } };

        KitAdaptive.SetFormFactor(host, FormFactor.Compact);
        KitAdaptive.SetInputMode(host, InputMode.Touch);

        return host;
    }

    private static Control Phone(Sheet sheet)
    {
        var host = new Panel
        {
            Width = PhoneWidth / 2,
            Height = 400,
            Children =
            {
                new Border { Background = null },
                sheet,
            },
        };

        KitAdaptive.SetFormFactor(host, FormFactor.Compact);
        KitAdaptive.SetInputMode(host, InputMode.Touch);

        return new Border
        {
            BorderBrush = new SolidColorBrush(Color.Parse("#40808080")),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12),
            ClipToBounds = true,
            Child = host,
        };
    }

    private static StackPanel Filters() => new()
    {
        Spacing = 10,
        Children =
        {
            new Dropdown { Label = "Region", ItemsSource = new[] { "Europe", "Asia Pacific" }, SelectedIndex = 0 },
            new KitSlider { Label = "Minimum score", Value = 40, ShowValue = true, ValueSuffix = "%" },
            new KitButton { Content = "Apply", IsFullWidth = true },
        },
    };

    /// <summary>
    /// Opens a sheet and lets the rise finish. Headless transitions run on the real clock, so the
    /// frame has to be captured after that time has actually passed or the panel is caught still
    /// below the bottom edge.
    /// </summary>
    private static void Open(Sheet sheet)
    {
        sheet.IsOpen = true;
        Dispatcher.UIThread.RunJobs();

        Thread.Sleep(320);

        for (var pass = 0; pass < 3; pass++)
        {
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            Dispatcher.UIThread.RunJobs();
        }
    }
}
