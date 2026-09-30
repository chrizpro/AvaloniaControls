using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;

namespace AvaloniaControls.Kit.Tests;

/// <summary>
/// The figures the component pages publish: one component per image, shown in the configurations
/// its page talks about, and nothing else.
/// </summary>
/// <remarks>
/// <para>
/// These are composed in code rather than taken from the playground views, because the playground
/// views carry option panels, code panels and other controls — right for trying a control, wrong
/// for a picture of one. The playground still runs when <b>Try it</b> is pressed; only the still
/// image is drawn from here.
/// </para>
/// <para>
/// Every figure is laid out once to find its height, then rendered at that height, so no figure
/// carries a band of empty page under it.
/// </para>
/// </remarks>
public partial class DocsFigures
{
    private const double Gap = 28;

    /// <summary>Renders a figure at <paramref name="width"/>, as tall as its content.</summary>
    /// <param name="build">Called twice: once to measure, once to render. It must build fresh controls each time.</param>
    /// <param name="settle">Runs once the content is in a shown window, for states only a live control reaches.</param>
    private static void Figure(string name, string theme, double width, Func<Control> build, Action<Control>? settle = null)
    {
        var height = Measure(theme, width, build, settle);
        var content = build();

        SnapshotHarness.CaptureFigure(
            $"fig-{name}-{theme.ToLowerInvariant()}", theme, width, height,
            new Panel { Children = { Pad(content) } },
            after: () =>
            {
                settle?.Invoke(content);
                Settle();
            });
    }

    private static double Measure(string theme, double width, Func<Control> build, Action<Control>? settle)
    {
        var content = build();
        var host = Pad(content);
        host.VerticalAlignment = VerticalAlignment.Top;

        var window = new Window
        {
            Width = width,
            Height = 4000,
            RequestedThemeVariant = theme == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light,
            Content = host,
        };

        window.Show();
        Dispatcher.UIThread.RunJobs();
        settle?.Invoke(content);
        Dispatcher.UIThread.RunJobs();

        var height = Math.Ceiling(host.Bounds.Height);
        window.Close();
        return height;
    }

    /// <summary>Lets transitions finish and draws the frames that show them finished.</summary>
    private static void Settle()
    {
        Dispatcher.UIThread.RunJobs();
        Thread.Sleep(320);

        for (var pass = 0; pass < 3; pass++)
        {
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            Dispatcher.UIThread.RunJobs();
        }
    }

    private static Border Pad(Control content) => new() { Padding = new Thickness(24), Child = content };

    /// <summary>One labelled example: a short caption over the control it describes.</summary>
    private static Control Example(string caption, Control control)
    {
        var label = new TextBlock
        {
            Text = caption,
            FontSize = 12,
            FontWeight = FontWeight.SemiBold,
            Margin = new Thickness(0, 0, 0, 10),
        };

        Token(label, TextBlock.ForegroundProperty, "KitBrushForegroundMuted");
        return new StackPanel { Children = { label, control } };
    }

    private static StackPanel Row(params Control[] children) => Row(Gap, children);

    private static StackPanel Row(double spacing, params Control[] children)
    {
        var panel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = spacing };
        panel.Children.AddRange(children);
        return panel;
    }

    private static StackPanel Column(params Control[] children) => Column(Gap, children);

    private static StackPanel Column(double spacing, params Control[] children)
    {
        var panel = new StackPanel { Spacing = spacing };
        panel.Children.AddRange(children);
        return panel;
    }

    /// <summary>A plain grid of equal columns, for figures that line examples up.</summary>
    private static Grid Columns(int count, params Control[] children)
    {
        var grid = new Grid { ColumnSpacing = Gap, RowSpacing = Gap };

        for (var i = 0; i < count; i++)
        {
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        }

        for (var i = 0; i < (children.Length + count - 1) / count; i++)
        {
            grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        }

        for (var i = 0; i < children.Length; i++)
        {
            Grid.SetColumn(children[i], i % count);
            Grid.SetRow(children[i], i / count);
            grid.Children.Add(children[i]);
        }

        return grid;
    }

    /// <summary>Plain text, for content inside a container: never another library control.</summary>
    private static TextBlock Text(string text, double size = 14, bool bold = false, bool muted = false)
    {
        var block = new TextBlock
        {
            Text = text,
            FontSize = size,
            FontWeight = bold ? FontWeight.SemiBold : FontWeight.Normal,
            TextWrapping = TextWrapping.Wrap,
        };

        Token(block, TextBlock.ForegroundProperty, muted ? "KitBrushForegroundMuted" : "KitBrushForeground");
        return block;
    }

    /// <summary>A phone-shaped surface, for controls that only make sense filling a screen.</summary>
    private static Border Phone(Control content, double width = 300, double height = 440)
    {
        var frame = new Border
        {
            Width = width,
            Height = height,
            CornerRadius = new CornerRadius(22),
            BorderThickness = new Thickness(1),
            ClipToBounds = true,
            HorizontalAlignment = HorizontalAlignment.Left,
            Child = content,
        };

        Token(frame, Border.BackgroundProperty, "KitBrushSurface");
        Token(frame, Border.BorderBrushProperty, "KitBrushOutline");
        return frame;
    }

    /// <summary>A few lines of placeholder page, for what sits behind a sheet, a drawer or a dialog.</summary>
    private static Control Page(string title, params string[] lines)
    {
        var panel = Column(8, Text(title, 20, bold: true));

        foreach (var line in lines)
        {
            panel.Children.Add(Text(line, muted: true));
        }

        panel.Margin = new Thickness(20);
        return panel;
    }

    private static void Token(StyledElement element, AvaloniaProperty property, string key) =>
        element.Bind(property, element.GetResourceObservable(key));
}
