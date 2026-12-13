using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;

namespace AvaloniaControls.Kit.Tests;

/// <summary>
/// Renders a control tree to a PNG. Two destinations, deliberately separate:
/// <see cref="Capture"/> writes review-only images to <c>artifacts/snapshots</c>, and
/// <see cref="CaptureFigure"/> writes images the documentation site publishes to
/// <c>docs/public/snapshots</c>.
/// </summary>
/// <remarks>
/// Published figures are frames painted by the real controls, so a figure on the site cannot show
/// something the library no longer does - regenerating them is a side effect of running the tests.
/// </remarks>
public static class SnapshotHarness
{
    /// <summary>Figures are rendered at 2x so they stay sharp on a high-density display.</summary>
    private const double FigureScale = 2;

    /// <summary>A review image, for looking at a control theme without launching a UI.</summary>
    public static void Capture(string name, string themeVariant, double width, double height, Control content, Action? after = null) =>
        Render(Path.Combine(RepoRoot(), "artifacts", "snapshots"), name, themeVariant, width, height, content, 1, after, verifyGolden: true);

    /// <summary>A figure the documentation site embeds.</summary>
    /// <param name="after">
    /// Runs once the content is in a shown window, for figures that need a state only a live window
    /// can produce — an open overlay, a settled transition.
    /// </param>
    /// <param name="scale">
    /// Overrides the 2x default. Anything drawn in the window's overlay layer needs 1x: the overlay
    /// sits outside the layout transform that produces the scale, so at 2x the page would be twice
    /// the size of the sheet on top of it.
    /// </param>
    public static void CaptureFigure(
        string name,
        string themeVariant,
        double width,
        double height,
        Control content,
        Action? after = null,
        double? scale = null) =>
        Render(Path.Combine(RepoRoot(), "docs", "public", "snapshots"), name, themeVariant, width, height,
            content, scale ?? FigureScale, after);

    private static void Render(
        string directory,
        string name,
        string themeVariant,
        double width,
        double height,
        Control content,
        double scale,
        Action? after = null,
        bool verifyGolden = false)
    {
        // Scaling through a layout transform rather than the platform's DPI: it works the same on
        // every backend, and the content is measured at its logical size before being drawn larger.
        var root = scale > 1
            ? new LayoutTransformControl { LayoutTransform = new ScaleTransform(scale, scale), Child = content }
            : (Control)content;

        var window = new Window
        {
            SystemDecorations = SystemDecorations.None,
            Width = width * scale,
            Height = height * scale,
            RequestedThemeVariant = themeVariant == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light,
            Content = root,
        };

        window.Show();

        // Resolve the surface token the way a real app would, once the window is attached and the
        // theme variant has settled.
        if (window.TryFindResource("KitBrushSurface", window.ActualThemeVariant, out var surface))
        {
            window.Background = (IBrush?)surface;
        }

        Dispatcher.UIThread.RunJobs();

        after?.Invoke();
        Dispatcher.UIThread.RunJobs();

        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, name + ".png");
        var png = verifyGolden ? SettledFrame(window) : EncodeFrame(window);
        File.WriteAllBytes(path, png);

        if (verifyGolden)
        {
            window.Close();
            GoldenImage.Verify(name, png);
        }
    }

    private static byte[] EncodeFrame(Window window)
    {
        using var stream = new MemoryStream();
        window.CaptureRenderedFrame()!.Save(stream);
        return stream.ToArray();
    }

    /// <summary>
    /// Renders until two consecutive frames are identical, so a transition (a drawer sliding in, a
    /// fade) is captured at rest instead of wherever the wall clock happened to be. Bounded, so a
    /// control that animates forever still yields a frame rather than hanging the test.
    /// </summary>
    private static byte[] SettledFrame(Window window)
    {
        var previous = EncodeFrame(window);
        var deadline = DateTime.UtcNow.AddSeconds(2);
        while (DateTime.UtcNow < deadline)
        {
            Thread.Sleep(25);
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            Dispatcher.UIThread.RunJobs();
            var current = EncodeFrame(window);
            if (current.AsSpan().SequenceEqual(previous))
            {
                return current;
            }

            previous = current;
        }

        return previous;
    }

    private static string RepoRoot([CallerFilePath] string? path = null) =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(path)!, ".."));
}
