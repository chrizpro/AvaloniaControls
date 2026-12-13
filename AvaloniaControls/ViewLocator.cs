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
        DialogPageViewModel => new DialogPageView(),
        ComponentOptionsViewModel => new ComponentOptionsView(),
        AdvancedExamplesPageViewModel => new AdvancedExamplesPageView(),
        DataWorkflowExamplesPageViewModel => new DataWorkflowExamplesPageView(),
        CheckBoxPageViewModel => new CheckBoxPageView(),
        RadioButtonPageViewModel => new RadioButtonPageView(),
        RatingPageViewModel => new RatingPageView(),
        AvatarPageViewModel => new AvatarPageView(),
        AlertPageViewModel => new AlertPageView(),
        FeedbackPageViewModel => new FeedbackPageView(),
        MobilePageViewModel => new MobilePageView(),
        MobileKitPageViewModel => new MobileKitPageView(),
        PickersPageViewModel => new PickersPageView(),
        MorePageViewModel => new MorePageView(),
        ValidationPageViewModel => new ValidationPageView(),
        GraphsPageViewModel => new GraphsPageView(),
        DataGridPageViewModel => new DataGridPageView(),
        DataGridDepthPageViewModel => new DataGridDepthPageView(),
        FormsPageViewModel => new FormsPageView(),
        CardPageViewModel => new CardPageView(),
        DropdownPageViewModel => new DropdownPageView(),
        SliderPageViewModel => new SliderPageView(),
        ComparePageViewModel => new ComparePageView(),
        MeterGroupPageViewModel => new MeterGroupPageView(),
        SplitterPageViewModel => new SplitterPageView(),
        CalendarPageViewModel => new CalendarPageView(),
        SheetPageViewModel => new SheetPageView(),
        RichTextEditorPageViewModel => new RichTextEditorPageView(),
        null => null,
        _ => new TextBlock { Text = "No view registered for " + param.GetType().Name },
    };

    public bool Match(object? data) => data is ViewModelBase;
}
