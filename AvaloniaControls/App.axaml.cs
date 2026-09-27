using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using AvaloniaControls.Docs;
using AvaloniaControls.ViewModels;
using AvaloniaControls.Views;

namespace AvaloniaControls;

public partial class App : Application
{
    /// <summary>
    /// Which control the playground opens on, set by a head before the app starts. The browser head
    /// reads it from <c>?control=</c> so a documentation page can embed a specific playground.
    /// </summary>
    public static string? StartupRoute { get; set; }

    /// <summary>Theme requested by the host page, so an embedded frame matches the site around it.</summary>
    public static string? StartupTheme { get; set; }

    /// <summary>
    /// Device the host page is pretending to be: <c>mobile</c>, <c>tablet</c>, or nothing for a
    /// real desktop window. Read from <c>?platform=</c> so a device frame on the site renders the
    /// compact, touch-driven layout rather than a narrow desktop one.
    /// </summary>
    public static string? StartupPlatform { get; set; }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var viewModel = new MainViewModel();
        viewModel.Navigate(StartupRoute);
        viewModel.ApplyTheme(string.Equals(StartupTheme, "dark", StringComparison.OrdinalIgnoreCase));

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var window = new MainWindow { DataContext = viewModel };
            PreviewPlatform.Apply(window, StartupPlatform);
            desktop.MainWindow = window;
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleView)
        {
            var view = new MainView { DataContext = viewModel };
            PreviewPlatform.Apply(view, StartupPlatform);
            singleView.MainView = view;
        }

        base.OnFrameworkInitializationCompleted();
    }
}
