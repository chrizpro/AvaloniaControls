using System.Runtime.CompilerServices;
using SkiaSharp;
using Xunit.Sdk;

namespace AvaloniaControls.Kit.Tests;

/// <summary>
/// Compares a rendered frame with the baseline committed under <c>Golden/</c>.
/// </summary>
/// <remarks>
/// A baseline records that the appearance has not <i>changed</i>, not that it is right: review the
/// image the first time it is recorded. On a mismatch the frame, the baseline and a highlighted diff
/// are written to <c>artifacts/golden-failures</c> so the change can be looked at before deciding
/// whether it is a bug or an intended redesign. To accept intended changes, run the tests with the
/// environment variable <c>UPDATE_GOLDEN=1</c> and commit the changed images.
/// </remarks>
public static class GoldenImage
{
    /// <summary>A channel may differ by this much before a pixel counts as changed — absorbs anti-aliasing noise.</summary>
    private const int ChannelTolerance = 6;

    /// <summary>Fraction of pixels allowed to differ; a one-pixel shift of a border still fails.</summary>
    private const double AllowedChangedFraction = 0.0002;

    public static bool UpdateRequested =>
        Environment.GetEnvironmentVariable("UPDATE_GOLDEN") is "1" or "true";

    public static void Verify(string name, byte[] actualPng)
    {
        var baselinePath = Path.Combine(GoldenDirectory(), name + ".png");
        var failures = Path.Combine(RepoRoot(), "artifacts", "golden-failures");

        if (UpdateRequested)
        {
            Directory.CreateDirectory(GoldenDirectory());
            if (!File.Exists(baselinePath) || !File.ReadAllBytes(baselinePath).AsSpan().SequenceEqual(actualPng))
            {
                File.WriteAllBytes(baselinePath, actualPng);
            }

            return;
        }

        if (!File.Exists(baselinePath))
        {
            Directory.CreateDirectory(failures);
            File.WriteAllBytes(Path.Combine(failures, name + ".actual.png"), actualPng);
            throw new XunitException(
                $"No golden image for '{name}'. Review artifacts/golden-failures/{name}.actual.png, then run with UPDATE_GOLDEN=1 to record it.");
        }

        using var expected = SKBitmap.Decode(baselinePath);
        using var actual = SKBitmap.Decode(actualPng);

        if (expected.Width != actual.Width || expected.Height != actual.Height)
        {
            Fail(failures, name, actualPng, expected, null,
                $"size changed from {expected.Width}x{expected.Height} to {actual.Width}x{actual.Height}");
        }

        var changed = 0;
        var actualPixels = actual.Pixels;
        var expectedPixels = expected.Pixels;
        var diffPixels = new SKColor[actualPixels.Length];
        using var diff = new SKBitmap(actual.Width, actual.Height);
        for (var y = 0; y < actual.Height; y++)
        {
            for (var x = 0; x < actual.Width; x++)
            {
                var a = actualPixels[y * actual.Width + x];
                var e = expectedPixels[y * actual.Width + x];
                var differs = Math.Abs(a.Red - e.Red) > ChannelTolerance
                              || Math.Abs(a.Green - e.Green) > ChannelTolerance
                              || Math.Abs(a.Blue - e.Blue) > ChannelTolerance
                              || Math.Abs(a.Alpha - e.Alpha) > ChannelTolerance;
                if (differs)
                {
                    changed++;
                    diffPixels[y * actual.Width + x] = new SKColor(255, 0, 255);
                }
                else
                {
                    // Washed-out copy of the frame so the magenta changes stand out against context.
                    diffPixels[y * actual.Width + x] = new SKColor((byte)(a.Red / 3 + 170), (byte)(a.Green / 3 + 170), (byte)(a.Blue / 3 + 170));
                }
            }
        }

        diff.Pixels = diffPixels;
        var fraction = changed / (double)(actual.Width * actual.Height);
        if (fraction > AllowedChangedFraction)
        {
            Fail(failures, name, actualPng, expected, diff,
                $"{changed} pixels ({fraction:P2}) differ from the baseline");
        }
    }

    private static void Fail(string failures, string name, byte[] actualPng, SKBitmap expected, SKBitmap? diff, string reason)
    {
        Directory.CreateDirectory(failures);
        File.WriteAllBytes(Path.Combine(failures, name + ".actual.png"), actualPng);
        using (var data = expected.Encode(SKEncodedImageFormat.Png, 100))
        using (var stream = File.Create(Path.Combine(failures, name + ".expected.png")))
        {
            data.SaveTo(stream);
        }

        if (diff is not null)
        {
            using var data = diff.Encode(SKEncodedImageFormat.Png, 100);
            using var stream = File.Create(Path.Combine(failures, name + ".diff.png"));
            data.SaveTo(stream);
        }

        throw new XunitException(
            $"Golden image '{name}': {reason}. See artifacts/golden-failures/{name}.*.png. " +
            "If the change is intended, run with UPDATE_GOLDEN=1 and commit the new baseline.");
    }

    private static string GoldenDirectory() => Path.Combine(RepoRoot(), "AvaloniaControls.Kit.Tests", "Golden");

    private static string RepoRoot([CallerFilePath] string? path = null) =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(path)!, ".."));
}
