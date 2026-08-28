using Avalonia;
using Avalonia.Headless;
using Avalonia.Themes.Fluent;
using AvaloniaControls.Kit.Themes;

[assembly: AvaloniaTestApplication(typeof(AvaloniaControls.Kit.Tests.TestApp))]

namespace AvaloniaControls.Kit.Tests;

/// <summary>
/// Minimal host application for the headless tests. It mirrors what a consumer does - a base theme
/// for the built-in controls, then <see cref="KitTheme"/> - so a missing merged dictionary or an
/// unresolved token shows up here rather than in someone's app.
/// </summary>
public class TestApp : Application
{
    public override void Initialize()
    {
        Styles.Add(new FluentTheme());
        Styles.Add(new KitTheme());
    }

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<TestApp>()
            .UseSkia()
            // Real Skia rendering rather than the headless no-op drawing, so tests can capture
            // frames and assert on what was actually painted.
            .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });
}
