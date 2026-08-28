using Avalonia.Controls;
using Avalonia.Controls.Templates;
using AvaloniaControls.ViewModels;
using AvaloniaControls.ViewModels.Docs;
using AvaloniaControls.Views.Docs;

namespace AvaloniaControls;

/// <summary>
/// Maps playground view models to their views.
/// </summary>
/// <remarks>
/// An explicit switch rather than the template's reflection-based lookup. This app publishes to
/// WebAssembly trimmed, and resolving a view by building its type name at runtime is precisely what
/// trimming removes — the failure would only appear on the deployed site.
/// </remarks>
public class ViewLocator : IDataTemplate
{
    public Control? Build(object? param) => param switch
    {
        ButtonPageViewModel => new ButtonPageView(),
        CardPageViewModel => new CardPageView(),
        DropdownPageViewModel => new DropdownPageView(),
        null => null,
        _ => new TextBlock { Text = "No view registered for " + param.GetType().Name },
    };

    public bool Match(object? data) => data is ViewModelBase;
}
