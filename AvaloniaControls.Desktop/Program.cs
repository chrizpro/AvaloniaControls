using System;
using Avalonia;

namespace AvaloniaControls.Desktop;

sealed class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
    {
        var builder = AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();

#if DEBUG
        // The developer tools live on the desktop head: they need a windowing platform, and the
        // package cannot be referenced from the shared project without breaking the WebAssembly
        // build.
        builder = builder.AfterSetup(b => (b.Instance as Application)?.AttachDeveloperTools());
#endif

        return builder;
    }
}