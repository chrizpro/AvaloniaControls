using Avalonia;
using Avalonia.Browser;
using AvaloniaControls.Verification;

internal static class Program
{
    private static Task Main(string[] args) => AppBuilder.Configure<App>().WithInterFont().StartBrowserAppAsync("out");
}
