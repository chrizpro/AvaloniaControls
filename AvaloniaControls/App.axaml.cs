using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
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
            desktop.MainWindow = new MainWindow { DataContext = viewModel };
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleView)
        {
            singleView.MainView = new MainView { DataContext = viewModel };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
