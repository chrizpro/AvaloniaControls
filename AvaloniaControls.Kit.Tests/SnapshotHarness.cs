using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;

namespace AvaloniaControls.Kit.Tests;

/// <summary>
/// Renders a control tree to a PNG under <c>artifacts/snapshots</c>. Not an assertion - a way to
/// review every variant in both theme variants without launching a UI.
/// </summary>
public static class SnapshotHarness
{
    public static void Capture(string name, string themeVariant, double width, double height, Control content)
    {
        var window = new Window
        {
            SystemDecorations = SystemDecorations.None,
            Width = width,
            Height = height,
            RequestedThemeVariant = themeVariant == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light,
            Content = content,
        };

        window.Show();

        // Resolve the surface token the way a real app would, once the window is attached and the
        // theme variant has settled.
        if (window.TryGetResource("KitBrushSurface", window.ActualThemeVariant, out var surface))
        {
            window.Background = (IBrush?)surface;
        }

        Dispatcher.UIThread.RunJobs();

        var frame = window.CaptureRenderedFrame();
        var dir = Path.Combine(RepoRoot(), "artifacts", "snapshots");
        Directory.CreateDirectory(dir);
        frame!.Save(Path.Combine(dir, name + ".png"));
    }

    private static string RepoRoot([CallerFilePath] string? path = null) =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(path)!, ".."));
}
