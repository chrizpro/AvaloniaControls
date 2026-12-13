using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using SkiaSharp;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

/// <summary>
/// Renders a control and answers questions about the pixels that were painted: is the primary fill
/// present, did the mark appear, did the two states come out different. Behavior tests say a
/// property was set; this says the control <i>looks</i> like it was.
/// </summary>
/// <remarks>
/// The colors asked about come from the theme's own tokens (<see cref="Token"/>), so a test fails if
/// a style stops applying a token, and still passes when the palette is retuned.
/// </remarks>
public sealed class Frame : IDisposable
{
    private readonly SKBitmap _bitmap;
    private readonly SKColor[] _pixels;

    private Frame(SKBitmap bitmap, Window window)
    {
        _bitmap = bitmap;
        _pixels = bitmap.Pixels;
        Window = window;
    }

    public int Width => _bitmap.Width;

    public int Height => _bitmap.Height;

    /// <summary>The window the frame came from, closed — kept to resolve theme tokens.</summary>
    public Window Window { get; }

    /// <summary>
    /// Shows <paramref name="content"/> in a window of the given theme and returns what was painted.
    /// Transitions are given time to finish first.
    /// </summary>
    public static Frame Render(Control content, string theme = "Light", double width = 160, double height = 60, Action<Window>? after = null)
    {
        var window = new Window
        {
            SystemDecorations = SystemDecorations.None,
            Width = width,
            Height = height,
            RequestedThemeVariant = theme == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light,
            Content = content,
        };
        window.Show();
        if (window.TryFindResource("KitBrushSurface", window.ActualThemeVariant, out var surface))
        {
            window.Background = (IBrush?)surface;
        }

        Dispatcher.UIThread.RunJobs();
        after?.Invoke(window);
        Dispatcher.UIThread.RunJobs();

        byte[]? previous = null;
        var deadline = DateTime.UtcNow.AddSeconds(2);
        byte[] png;
        while (true)
        {
            using var stream = new MemoryStream();
            window.CaptureRenderedFrame()!.Save(stream);
            png = stream.ToArray();
            if ((previous is not null && png.AsSpan().SequenceEqual(previous)) || DateTime.UtcNow > deadline)
            {
                break;
            }

            previous = png;
            Thread.Sleep(25);
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            Dispatcher.UIThread.RunJobs();
        }

        return new Frame(SKBitmap.Decode(png), window);
    }

    /// <summary>A theme token, resolved the way the control resolved it.</summary>
    public Color Token(string key)
    {
        Assert.True(Window.TryFindResource(key, Window.ActualThemeVariant, out var value), $"Token '{key}' does not resolve.");
        return value switch
        {
            ISolidColorBrush brush => brush.Color,
            Color color => color,
            _ => throw new InvalidOperationException($"Token '{key}' is a {value?.GetType().Name}, not a color."),
        };
    }

    /// <summary>Pixels within <paramref name="tolerance"/> of <paramref name="color"/>, optionally inside a region.</summary>
    public int Count(Color color, int tolerance = 10, PixelRect? region = null)
    {
        var area = region ?? new PixelRect(0, 0, Width, Height);
        var count = 0;
        for (var y = Math.Max(0, area.Y); y < Math.Min(Height, area.Bottom); y++)
        {
            for (var x = Math.Max(0, area.X); x < Math.Min(Width, area.Right); x++)
            {
                var p = _pixels[y * Width + x];
                if (Math.Abs(p.Red - color.R) <= tolerance
                    && Math.Abs(p.Green - color.G) <= tolerance
                    && Math.Abs(p.Blue - color.B) <= tolerance)
                {
                    count++;
                }
            }
        }

        return count;
    }

    public int Count(string token, int tolerance = 10, PixelRect? region = null) => Count(Token(token), tolerance, region);

    /// <summary>Fraction of pixels (0-1) that differ noticeably from the same pixel of <paramref name="other"/>.</summary>
    public double DifferenceFrom(Frame other)
    {
        if (Width != other.Width || Height != other.Height)
        {
            return 1;
        }

        var changed = 0;
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                var a = _pixels[y * Width + x];
                var b = other._pixels[y * Width + x];
                if (Math.Abs(a.Red - b.Red) > 6 || Math.Abs(a.Green - b.Green) > 6 || Math.Abs(a.Blue - b.Blue) > 6)
                {
                    changed++;
                }
            }
        }

        return changed / (double)(Width * Height);
    }

    /// <summary>The bounding box of pixels that are neither the window background nor close to it, or null for an empty frame.</summary>
    public PixelRect? InkBounds()
    {
        var background = Token("KitBrushSurface");
        int minX = int.MaxValue, minY = int.MaxValue, maxX = -1, maxY = -1;
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                var p = _pixels[y * Width + x];
                if (Math.Abs(p.Red - background.R) > 8 || Math.Abs(p.Green - background.G) > 8 || Math.Abs(p.Blue - background.B) > 8)
                {
                    minX = Math.Min(minX, x);
                    minY = Math.Min(minY, y);
                    maxX = Math.Max(maxX, x);
                    maxY = Math.Max(maxY, y);
                }
            }
        }

        return maxX < 0 ? null : new PixelRect(minX, minY, maxX - minX + 1, maxY - minY + 1);
    }

    public void Dispose()
    {
        _bitmap.Dispose();
        Window.Close();
    }
}
