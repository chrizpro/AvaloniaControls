using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Browser;
using AvaloniaControls;

internal sealed partial class Program
{
    private static Task Main(string[] args)
    {
        // wwwroot/main.js passes globalThis.location.href through as the first argument, so the
        // route can be read straight off the URL without any JavaScript interop.
        var url = args.Length > 0 ? args[0] : null;

        App.StartupRoute = QueryValue(url, "control");
        App.StartupTheme = QueryValue(url, "theme");
        App.StartupPlatform = QueryValue(url, "platform");

        return BuildAvaloniaApp()
            .WithInterFont()
            .StartBrowserAppAsync("out");
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>();

    /// <summary>Reads one query-string value, tolerating anything malformed.</summary>
    internal static string? QueryValue(string? url, string name)
    {
        if (string.IsNullOrEmpty(url) || !Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            return null;
        }

        foreach (var pair in uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var separator = pair.IndexOf('=');

            if (separator > 0 && Uri.UnescapeDataString(pair[..separator]) == name)
            {
                return Uri.UnescapeDataString(pair[(separator + 1)..]);
            }
        }

        return null;
    }
}
