using Avalonia.Controls;
using Avalonia.Controls.Templates;
using AvaloniaControls.ViewModels;
using AvaloniaControls.ViewModels.Docs;
using AvaloniaControls.Views.Docs;

namespace AvaloniaControls;

/// <summary>
/// Maps page view models to their views.
/// </summary>
/// <remarks>
/// An explicit switch rather than the template's reflection-based lookup. The docs site publishes
/// to WebAssembly trimmed, and resolving a view by building its type name at runtime is precisely
/// what trimming removes - the pages would render as "Not Found" only on the deployed site. Five
/// lines of switch is a small price for a failure that cannot happen.
/// </remarks>
public class ViewLocator : IDataTemplate
{
    public Control? Build(object? param) => param switch
    {
        OverviewPageViewModel => new OverviewPageView(),
        ButtonPageViewModel => new ButtonPageView(),
        CardPageViewModel => new CardPageView(),
        DropdownPageViewModel => new DropdownPageView(),
        ThemingPageViewModel => new ThemingPageView(),
        null => null,
        _ => new TextBlock { Text = "No view registered for " + param.GetType().Name },
    };

    public bool Match(object? data) => data is ViewModelBase;
}
