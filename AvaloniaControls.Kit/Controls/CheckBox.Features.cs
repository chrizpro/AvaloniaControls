using Avalonia;

namespace AvaloniaControls.Kit.Controls;

public partial class CheckBox
{
    /// <summary>Defines the <see cref="IsReadOnly"/> property.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AvaloniaProperty.Register<CheckBox, bool>(nameof(IsReadOnly));

    /// <summary>Prevents user edits while allowing application bindings to update the displayed value.</summary>
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }

    /// <inheritdoc />
    protected override void OnClick()
    {
        if (!IsReadOnly) base.OnClick();
    }

    /// <inheritdoc />
    protected override void Toggle()
    {
        if (!IsReadOnly) base.Toggle();
    }
}
