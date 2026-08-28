using Avalonia;
using Avalonia.Headless;

[assembly: Avalonia.Headless.AvaloniaTestApplication(typeof(AvaloniaControls.Kit.Tests.TestApp))]

namespace AvaloniaControls.Kit.Tests;

/// <summary>
/// Headless host for the tests.
/// </summary>
/// <remarks>
/// Deliberately the documentation site's own <see cref="AvaloniaControls.App"/> rather than a
/// stripped-down stand-in: a stand-in would compose the themes slightly differently from the real
/// app, and the failures worth catching here - a merged dictionary left out, a token that does not
/// resolve - are exactly the ones a different composition would hide.
/// </remarks>
public static class TestApp
{
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<AvaloniaControls.App>()
            .WithInterFont()
            .UseSkia()
            // Real Skia rendering rather than the headless no-op drawing, so tests can capture
            // frames and assert on what was actually painted.
            .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });
}
