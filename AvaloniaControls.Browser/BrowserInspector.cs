using System.Runtime.InteropServices.JavaScript;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using AvaloniaControls.ViewModels;
#if DEBUG
using AvaloniaControls.Diagnostics;
using AvaloniaControls.Inspector;
using AvaloniaControls.Kit.Controls;
#endif

public static partial class BrowserInspector
{
#if DEBUG
    private static InspectorBrowserSession? _session;

    [JSExport]
    public static bool Attach()
    {
        using var location = JSHost.GlobalThis.GetPropertyAsJSObject("location");
        var url = location?.GetPropertyAsString("href") ?? "";
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || !uri.IsLoopback ||
            Program.QueryValue(url, "inspector") != "1" ||
            Application.Current?.ApplicationLifetime is not ISingleViewApplicationLifetime { MainView: { } view })
            return false;

        _session?.Dispose();
        _session = new InspectorBrowserSession(view, new InspectorOptions
        {
            ContextProviders = [new PlaygroundInspectorContext()]
        });
        var requested = Program.QueryValue(url, "control");
        if (view.DataContext is MainViewModel vm)
            NavigationDiagnostics.Report(nameof(MainViewModel), "Browser startup",
                requested == null || vm.Routes.Any(entry => string.Equals(entry.Route, requested, StringComparison.OrdinalIgnoreCase))
                    ? "Completed" : "Fallback", requested, vm.Current?.Route, view);
        return true;
    }

    [JSExport]
    public static string Request(string json) => _session?.Request(json)
        ?? """{"status":"browser_not_attached","message":"Open the loopback Debug app with inspector=1."}""";
#endif

    [JSExport]
    public static void OnHistoryChanged(string url)
    {
        if (Application.Current?.ApplicationLifetime is ISingleViewApplicationLifetime { MainView.DataContext: MainViewModel vm })
            vm.Navigate(Program.QueryValue(url, "control") ?? vm.Routes[0].Route);
    }
}
