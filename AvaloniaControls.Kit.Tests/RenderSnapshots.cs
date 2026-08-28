using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Media;
using KitButton = AvaloniaControls.Kit.Controls.Button;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.Kit.Primitives;
using Avalonia.Styling;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

/// <summary>
/// Renders the library to PNG files under <c>artifacts/snapshots</c>. These are not assertions -
/// they are a way to look at every variant in both theme variants without launching a UI, which is
/// how the control themes get reviewed.
/// </summary>
public class RenderSnapshots
{
    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Buttons(string variant)
    {
        Capture($"buttons-{variant.ToLowerInvariant()}", variant, Row(
            Line(
                new KitButton { Content = "Filled", Variant = ButtonVariant.Filled },
                new KitButton { Content = "Tonal", Variant = ButtonVariant.Tonal },
                new KitButton { Content = "Outlined", Variant = ButtonVariant.Outlined },
                new KitButton { Content = "Text", Variant = ButtonVariant.Text },
                new KitButton { Content = "Danger", Variant = ButtonVariant.Danger },
                new KitButton { Content = "Danger outlined", Variant = ButtonVariant.DangerOutlined }),
            Line(
                new KitButton { Content = "Small", Size = ControlSize.Small },
                new KitButton { Content = "Medium", Size = ControlSize.Medium },
                new KitButton { Content = "Large", Size = ControlSize.Large },
                new KitButton { Content = "Pill", Shape = ButtonShape.Pill, Variant = ButtonVariant.Tonal },
                new KitButton { Content = "Square", Shape = ButtonShape.Square, Variant = ButtonVariant.Outlined }),
            Line(
                new KitButton { Content = "Icon left", Icon = "\u2605" },
                new KitButton { Content = "Icon right", Icon = "\u2192", IconPlacement = IconPlacement.Right, Variant = ButtonVariant.Outlined },
                new KitButton { Icon = "\u2605", Variant = ButtonVariant.Tonal },
                new KitButton { Content = "Loading", IsLoading = true },
                new KitButton { Content = "Disabled", IsEnabled = false }),
            Line(
                new ProgressRing { Diameter = 16 },
                new ProgressRing { Diameter = 24, StrokeThickness = 3 },
                new Skeleton { Width = 160, Height = 14 },
                new Skeleton { Width = 90, Height = 14 })));
    }

    private static StackPanel Row(params Control[] lines)
    {
        var panel = new StackPanel { Spacing = 20, Margin = new Thickness(28) };
        foreach (var line in lines)
        {
            panel.Children.Add(line);
        }

        return panel;
    }

    private static StackPanel Line(params Control[] items)
    {
        var panel = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 12,
            VerticalAlignment = VerticalAlignment.Center,
        };

        foreach (var item in items)
        {
            panel.Children.Add(item);
        }

        return panel;
    }

    private static void Capture(string name, string themeVariant, Control content)
    {
        var window = new Window
        {
            SystemDecorations = SystemDecorations.None,
            Width = 900,
            Height = 320,
            RequestedThemeVariant = themeVariant == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light,
            Content = content,
        };

        window.Show();

        // Resolve the surface token the same way a real app would, once the window is attached and
        // the theme variant is settled.
        if (window.TryGetResource("KitBrushSurface", window.ActualThemeVariant, out var surface))
        {
            window.Background = (IBrush?)surface;
        }

        Avalonia.Threading.Dispatcher.UIThread.RunJobs();

        var frame = window.CaptureRenderedFrame();
        var dir = Path.Combine(RepoRoot(), "artifacts", "snapshots");
        Directory.CreateDirectory(dir);
        frame!.Save(Path.Combine(dir, name + ".png"));
    }

    private static string RepoRoot([CallerFilePath] string? path = null) =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(path)!, ".."));
}
