using Avalonia;

namespace AvaloniaControls.Kit.Controls;

public partial class Dropdown
{
    /// <summary>Defines the <see cref="IsReadOnly"/> property.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AvaloniaProperty.Register<Dropdown, bool>(nameof(IsReadOnly));

    /// <summary>Prevents user edits while allowing application bindings to update the displayed value.</summary>
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }
}
