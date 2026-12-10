using System.ComponentModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Cancelable arguments for a requested numeric value.</summary>
public sealed class NumericValueChangingEventArgs(double oldValue, double newValue) : CancelEventArgs
{
    /// <summary>The value before the request.</summary>
    public double OldValue { get; } = oldValue;

    /// <summary>The requested value, already clamped to the range.</summary>
    public double NewValue { get; } = newValue;
}

public partial class NumericField
{
    /// <summary>Defines the <see cref="ShowStepButtons"/> property.</summary>
    public static readonly StyledProperty<bool> ShowStepButtonsProperty =
        AvaloniaProperty.Register<NumericField, bool>(nameof(ShowStepButtons));

    /// <summary>Defines the <see cref="IsTextEditable"/> property.</summary>
    public static readonly StyledProperty<bool> IsTextEditableProperty =
        AvaloniaProperty.Register<NumericField, bool>(nameof(IsTextEditable), true);

    /// <summary>Defines the <see cref="CanChangeValue"/> property.</summary>
    public static readonly StyledProperty<Func<double, bool>?> CanChangeValueProperty =
        AvaloniaProperty.Register<NumericField, Func<double, bool>?>(nameof(CanChangeValue));

    private readonly Avalonia.Controls.Button _decreaseButton = new() { Content = "−", Focusable = false };
    private readonly Avalonia.Controls.Button _increaseButton = new() { Content = "+", Focusable = false };

    /// <summary>
    /// Shows a minus button before the number and a plus button after it, each moving the value by
    /// <see cref="Step"/>. With <see cref="IsTextEditable"/> off this is the compact counter used for
    /// quantities and guest counts. The buttons use the leading and trailing slots, so they replace
    /// any <see cref="TextField.LeadingContent"/> and <see cref="TextField.TrailingContent"/>.
    /// </summary>
    public bool ShowStepButtons { get => GetValue(ShowStepButtonsProperty); set => SetValue(ShowStepButtonsProperty, value); }

    /// <summary>
    /// Whether the number can be typed. Turn it off with <see cref="ShowStepButtons"/> for a counter
    /// that changes only through its buttons and the arrow keys.
    /// </summary>
    public bool IsTextEditable { get => GetValue(IsTextEditableProperty); set => SetValue(IsTextEditableProperty, value); }

    /// <summary>Optional composable policy evaluated before an imperative change is committed.</summary>
    public Func<double, bool>? CanChangeValue { get => GetValue(CanChangeValueProperty); set => SetValue(CanChangeValueProperty, value); }

    /// <summary>Raised before an imperative value change. Set Cancel to reject it.</summary>
    public event EventHandler<NumericValueChangingEventArgs>? ValueChanging;

    /// <summary>Raises <see cref="ValueChanging"/>.</summary>
    protected virtual void OnValueChanging(NumericValueChangingEventArgs e) => ValueChanging?.Invoke(this, e);

    private void InitializeStepButtons()
    {
        _decreaseButton.Click += (_, _) => { Decrease(); UpdateText(); };
        _increaseButton.Click += (_, _) => { Increase(); UpdateText(); };
        AutomationProperties.SetName(_decreaseButton, "Decrease");
        AutomationProperties.SetName(_increaseButton, "Increase");
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        // The buttons are built in code, so they take their look from the theme's step-button style.
        if (this.TryFindResource("KitStepperButton", ActualThemeVariant, out var theme) && theme is Avalonia.Styling.ControlTheme controlTheme)
        {
            _decreaseButton.Theme = controlTheme;
            _increaseButton.Theme = controlTheme;
        }
    }

    private void UpdateStepButtons()
    {
        if (ShowStepButtons)
        {
            SetCurrentValue(LeadingContentProperty, _decreaseButton);
            SetCurrentValue(TrailingContentProperty, _increaseButton);
            SetCurrentValue(TextAlignmentProperty, TextAlignment.Center);
        }
        else
        {
            if (ReferenceEquals(LeadingContent, _decreaseButton)) SetCurrentValue(LeadingContentProperty, null);
            if (ReferenceEquals(TrailingContent, _increaseButton)) SetCurrentValue(TrailingContentProperty, null);
        }

        _decreaseButton.IsEnabled = !IsReadOnly && Value > Minimum;
        _increaseButton.IsEnabled = !IsReadOnly && Value < Maximum;
    }

    /// <inheritdoc />
    protected override void OnTextInput(TextInputEventArgs e)
    {
        if (!IsTextEditable)
        {
            e.Handled = true;
            return;
        }

        base.OnTextInput(e);
    }

    /// <summary>True for a key that would edit the text, which a non-editable field ignores.</summary>
    private bool IsBlockedEdit(KeyEventArgs e) =>
        !IsTextEditable &&
        (e.Key is Key.Back or Key.Delete ||
         (e.KeyModifiers.HasFlag(KeyModifiers.Control) && e.Key is Key.V or Key.X) ||
         (e.KeyModifiers.HasFlag(KeyModifiers.Meta) && e.Key is Key.V or Key.X));
}
