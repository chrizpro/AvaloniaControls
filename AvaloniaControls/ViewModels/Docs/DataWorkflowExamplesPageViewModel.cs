namespace AvaloniaControls.ViewModels.Docs;

public enum DataWorkflowExamplesExample { Filters, Hierarchy, DataView, Commands, Editing }
public sealed class DataWorkflowExamplesPageViewModel(DataWorkflowExamplesExample example) : ViewModelBase
{
    public DataWorkflowExamplesExample Example { get; } = example;
}
