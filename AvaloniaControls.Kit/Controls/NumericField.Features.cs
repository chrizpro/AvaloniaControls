using Avalonia;
using Avalonia.Input;

namespace AvaloniaControls.Kit.Controls;

public partial class NumericField
{
    /// <summary>Defines opt-in wheel stepping.</summary>
    public static readonly StyledProperty<bool> AllowMouseWheelProperty = AvaloniaProperty.Register<NumericField, bool>(nameof(AllowMouseWheel));
    /// <summary>Allows wheel stepping while focused, enabled, editable, and spin-enabled. False leaves wheel events to scrolling.</summary>
    public bool AllowMouseWheel { get => GetValue(AllowMouseWheelProperty); set => SetValue(AllowMouseWheelProperty, value); }

    /// <inheritdoc />
    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        if (AllowMouseWheel && IsFocused && IsSpinEnabled && !IsReadOnly && IsEffectivelyEnabled && e.Delta.Y != 0)
        {
            SetNumericValue(Value + Math.Sign(e.Delta.Y) * Step);
            e.Handled = true;
            return;
        }
        base.OnPointerWheelChanged(e);
    }
}
