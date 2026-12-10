namespace AvaloniaControls.ViewModels.Docs;

public enum ComponentOptionsKind
{
    Avatar, Badge, Alert, Divider, Progress, Skeleton, Rating,
    Tooltip, ListItem, EmptyState, Timeline, Breadcrumb, Steps,
}

public sealed class ComponentOptionsViewModel(ComponentOptionsKind kind) : ViewModelBase
{
    public ComponentOptionsKind Kind { get; } = kind;
}
