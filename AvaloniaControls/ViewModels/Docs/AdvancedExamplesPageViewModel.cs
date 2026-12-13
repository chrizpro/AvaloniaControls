namespace AvaloniaControls.ViewModels.Docs;

public enum AdvancedExamplesExample { Inputs, Ranges, Selection, Grid, Tree, Charts, Composition }
public sealed class AdvancedExamplesPageViewModel(AdvancedExamplesExample example) : ViewModelBase
{
    public AdvancedExamplesExample Example { get; } = example;
}
