using System.Globalization;
using Avalonia;
using Avalonia.Controls.Metadata;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AvaloniaControls.Kit.Controls;

/// <summary>When editable text updates the numeric value.</summary>
public enum NumericUpdateTrigger
{
    /// <summary>Update as each valid edit is made.</summary>
    PropertyChanged,
    /// <summary>Commit when focus leaves the field.</summary>
    LostFocus,
    /// <summary>Commit only through Enter, Submit, or CommitText.</summary>
    Explicit,
}

/// <summary>A <see cref="TextField"/> that maintains a bounded numeric value alongside its editable text.</summary>
public partial class NumericField : TextField
{
    /// <summary>Defines the <see cref="Value"/> property.</summary>
    public static readonly StyledProperty<double> ValueProperty =
        AvaloniaProperty.Register<NumericField, double>(nameof(Value), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay, coerce: CoerceValue);
    /// <summary>Defines the <see cref="Minimum"/> property.</summary>
    public static readonly StyledProperty<double> MinimumProperty = AvaloniaProperty.Register<NumericField, double>(nameof(Minimum), validate: double.IsFinite);
    /// <summary>Defines the <see cref="Maximum"/> property.</summary>
    public static readonly StyledProperty<double> MaximumProperty = AvaloniaProperty.Register<NumericField, double>(nameof(Maximum), 100, validate: double.IsFinite);
    /// <summary>Defines the <see cref="FormatString"/> property.</summary>
    public static readonly StyledProperty<string> FormatStringProperty = AvaloniaProperty.Register<NumericField, string>(nameof(FormatString), "0.##");
    /// <summary>Defines the <see cref="Step"/> property.</summary>
    public static readonly StyledProperty<double> StepProperty = AvaloniaProperty.Register<NumericField, double>(nameof(Step), 1d, validate: v => double.IsFinite(v) && v > 0);

    /// <summary>Defines the text commit policy.</summary>
    public static readonly StyledProperty<NumericUpdateTrigger> UpdateTriggerProperty = AvaloniaProperty.Register<NumericField, NumericUpdateTrigger>(nameof(UpdateTrigger));
    /// <summary>Defines the culture override.</summary>
    public static readonly StyledProperty<CultureInfo?> CultureProperty = AvaloniaProperty.Register<NumericField, CultureInfo?>(nameof(Culture));
    /// <summary>Defines rounding precision; -1 disables rounding.</summary>
    public static readonly StyledProperty<int> DecimalPlacesProperty = AvaloniaProperty.Register<NumericField, int>(nameof(DecimalPlaces), -1, coerce: (_, v) => Math.Clamp(v, -1, 15));
    /// <summary>Defines keyboard spinning.</summary>
    public static readonly StyledProperty<bool> IsSpinEnabledProperty = AvaloniaProperty.Register<NumericField, bool>(nameof(IsSpinEnabled), true);
    /// <summary>Defines the Shift+arrow step.</summary>
    public static readonly StyledProperty<double> LargeStepProperty = AvaloniaProperty.Register<NumericField, double>(nameof(LargeStep), 10, validate: v => double.IsFinite(v) && v > 0);
    /// <summary>When text updates Value; Enter and CommitText always attempt a commit.</summary>
    public NumericUpdateTrigger UpdateTrigger { get => GetValue(UpdateTriggerProperty); set => SetValue(UpdateTriggerProperty, value); }
    /// <summary>Parsing and formatting culture; null uses CurrentCulture.</summary>
    public CultureInfo? Culture { get => GetValue(CultureProperty); set => SetValue(CultureProperty, value); }
    /// <summary>Value rounding precision, or -1 for no rounding.</summary>
    public int DecimalPlaces { get => GetValue(DecimalPlacesProperty); set => SetValue(DecimalPlacesProperty, value); }
    /// <summary>Enables Up/Down and Shift+Up/Down keyboard stepping.</summary>
    public bool IsSpinEnabled { get => GetValue(IsSpinEnabledProperty); set => SetValue(IsSpinEnabledProperty, value); }
    /// <summary>Step used with Shift+Up/Down.</summary>
    public double LargeStep { get => GetValue(LargeStepProperty); set => SetValue(LargeStepProperty, value); }
    private bool _updatingText;
    private bool _readingText;

    /// <summary>Two-way numeric value, constrained to <see cref="Minimum"/> through <see cref="Maximum"/>.</summary>
    public double Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    /// <summary>Smallest accepted value.</summary>
    public double Minimum { get => GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }
    /// <summary>Largest accepted value.</summary>
    public double Maximum { get => GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    /// <summary>Standard numeric format used when synchronizing <see cref="Value"/> into text.</summary>
    public string FormatString { get => GetValue(FormatStringProperty); set => SetValue(FormatStringProperty, value); }
    /// <summary>Amount added or subtracted by the intent methods.</summary>
    public double Step { get => GetValue(StepProperty); set => SetValue(StepProperty, value); }

    /// <summary>Raised when submitted text cannot be parsed in the current culture.</summary>
    public event EventHandler? ParseFailed;
    /// <summary>Raised after a numeric intent commits.</summary>
    public event EventHandler? ValueCommitted;

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(NumericField);

    /// <summary>Creates a numeric field.</summary>
    public NumericField()
    {
        InitializeStepButtons();
        UpdateText();
    }

    /// <summary>Requests a bounded value while preserving the binding.</summary>
    public bool SetNumericValue(double value)
    {
        if (!IsEffectivelyEnabled || IsReadOnly || !double.IsFinite(value)) return false;
        var coerced = CoerceValue(this, value);
        if (coerced.Equals(Value)) return false;
        if (CanChangeValue?.Invoke(coerced) == false) return false;
        var args = new NumericValueChangingEventArgs(Value, coerced);
        OnValueChanging(args);
        if (args.Cancel) return false;
        SetCurrentValue(ValueProperty, coerced);
        OnValueCommitted();
        return true;
    }

    /// <summary>Adds <see cref="Step"/>.</summary>
    public bool Increase() => SetNumericValue(Value + Step);

    /// <summary>Subtracts <see cref="Step"/>.</summary>
    public bool Decrease() => SetNumericValue(Value - Step);

    /// <summary>Parses and commits the current text.</summary>
    public bool CommitText()
    {
        if (!IsEffectivelyEnabled || IsReadOnly) return false;
        if (!TryParse(out var value))
        {
            OnParseFailed();
            return false;
        }

        SetNumericValue(value);
        UpdateText();
        return true;
    }

    /// <summary>Raises <see cref="ParseFailed"/>.</summary>
    protected virtual void OnParseFailed() => ParseFailed?.Invoke(this, EventArgs.Empty);
    /// <summary>Raises <see cref="ValueCommitted"/>.</summary>
    protected virtual void OnValueCommitted() => ValueCommitted?.Invoke(this, EventArgs.Empty);
    /// <inheritdoc />
    protected override void OnSubmitted()
    {
        if (CommitText()) base.OnSubmitted();
    }

    /// <inheritdoc />
    protected override void OnLostFocus(RoutedEventArgs e)
    {
        if (UpdateTrigger == NumericUpdateTrigger.LostFocus) CommitText();
        base.OnLostFocus(e);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (IsBlockedEdit(e))
        {
            e.Handled = true;
            return;
        }

        if (!e.Handled && IsEffectivelyEnabled && !IsReadOnly)
        {
            if (IsSpinEnabled && (e.Key == Key.Up || e.Key == Key.Down))
            {
                var step = e.KeyModifiers.HasFlag(KeyModifiers.Shift) ? LargeStep : Step;
                SetNumericValue(Value + (e.Key == Key.Up ? step : -step));
                UpdateText(); e.Handled = true; return;
            }
            if (e.Key == Key.Escape) { UpdateText(); e.Handled = true; return; }
            if (e.Key == Key.Enter && !SubmitOnEnter) { CommitText(); e.Handled = true; return; }
        }
        base.OnKeyDown(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == ShowStepButtonsProperty || change.Property == ValueProperty || change.Property == MinimumProperty ||
            change.Property == MaximumProperty || change.Property == IsReadOnlyProperty)
        {
            UpdateStepButtons();
        }

        if (change.Property == TextProperty && !_updatingText && UpdateTrigger == NumericUpdateTrigger.PropertyChanged && TryParse(out var value))
        {
            _readingText = true;
            try { SetCurrentValue(ValueProperty, value); }
            finally { _readingText = false; }
        }
        else if (change.Property == MinimumProperty || change.Property == MaximumProperty || change.Property == DecimalPlacesProperty)
        {
            CoerceValue(ValueProperty);
            UpdateText();
        }
        else if ((change.Property == ValueProperty && !_readingText) || change.Property == FormatStringProperty || change.Property == CultureProperty) UpdateText();
    }

    private static double CoerceValue(AvaloniaObject owner, double value)
    {
        var field = (NumericField)owner;
        if (!double.IsFinite(value)) value = 0;
        if (field.DecimalPlaces >= 0) value = Math.Round(value, field.DecimalPlaces, MidpointRounding.AwayFromZero);
        return Math.Clamp(value, Math.Min(field.Minimum, field.Maximum), Math.Max(field.Minimum, field.Maximum));
    }

    private bool TryParse(out double value) => double.TryParse(Text, NumberStyles.Float | NumberStyles.AllowThousands, Culture ?? CultureInfo.CurrentCulture, out value) && double.IsFinite(value);

    private void UpdateText()
    {
        _updatingText = true;
        try { SetCurrentValue(TextProperty, Value.ToString(FormatString, Culture ?? CultureInfo.CurrentCulture)); }
        finally { _updatingText = false; }
    }
}
