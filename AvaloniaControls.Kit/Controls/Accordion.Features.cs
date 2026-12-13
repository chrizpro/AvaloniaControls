using Avalonia;

namespace AvaloniaControls.Kit.Controls;

public partial class Accordion
{
    /// <summary>Defines whether the last expanded panel can be collapsed.</summary>
    public static readonly StyledProperty<bool> IsCollapsibleProperty = AvaloniaProperty.Register<Accordion, bool>(nameof(IsCollapsible), true);
    /// <summary>When false, requests to collapse the last open panel are rejected. Switching panels remains allowed.</summary>
    public bool IsCollapsible { get => GetValue(IsCollapsibleProperty); set => SetValue(IsCollapsibleProperty, value); }
}
