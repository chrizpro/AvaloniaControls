using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.Kit.Validation;
using AvaloniaControls.ViewModels.Docs;

namespace AvaloniaControls.Views.Docs;

public partial class ValidationPageView : UserControl
{
    public ValidationPageView()
    {
        AvaloniaXamlLoader.Load(this);

        // The asynchronous rule is a function, so it is added from code; the rest are in the XAML.
        Validation.AddRules(
            this.FindControl<TextField>("Username")!,
            new CustomAsyncRule(ValidationPageViewModel.IsUsernameFreeAsync, "{0} is taken."));
    }
}
