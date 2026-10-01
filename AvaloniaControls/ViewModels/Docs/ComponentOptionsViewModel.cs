namespace AvaloniaControls.ViewModels.Docs;

public enum ComponentOptionsKind
{
    Avatar, Badge, Alert, Divider, LinearProgress, ProgressRing, Skeleton, Rating,
    Tooltip, ListItem, SettingsRow, EmptyState, Timeline, Breadcrumb, Steps,
}

public sealed class ComponentOptionsViewModel(ComponentOptionsKind kind) : ViewModelBase
{
    public ComponentOptionsKind Kind { get; } = kind;
}
