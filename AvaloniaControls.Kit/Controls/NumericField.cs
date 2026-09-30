using System.Globalization;
using Avalonia;
using Avalonia.Controls.Metadata;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A <see cref="TextField"/> that maintains a bounded numeric value alongside its editable text.</summary>
public class NumericField : TextField
{
    /// <summary>Defines the <see cref="Value"/> property.</summary>
    public static readonly StyledProperty<double> ValueProperty =
        AvaloniaProperty.Register<NumericField, double>(nameof(Value), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay, coerce: CoerceValue);
    /// <summary>Defines the <see cref="Minimum"/> property.</summary>
    public static readonly StyledProperty<double> MinimumProperty = AvaloniaProperty.Register<NumericField, double>(nameof(Minimum));
    /// <summary>Defines the <see cref="Maximum"/> property.</summary>
    public static readonly StyledProperty<double> MaximumProperty = AvaloniaProperty.Register<NumericField, double>(nameof(Maximum), 100);
    /// <summary>Defines the <see cref="FormatString"/> property.</summary>
    public static readonly StyledProperty<string> FormatStringProperty = AvaloniaProperty.Register<NumericField, string>(nameof(FormatString), "0.##");
    /// <summary>Defines the <see cref="Step"/> property.</summary>
    public static readonly StyledProperty<double> StepProperty = AvaloniaProperty.Register<NumericField, double>(nameof(Step), 1d);

    private bool _updatingText;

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
    public NumericField() => UpdateText();

    /// <summary>Requests a bounded value while preserving the binding.</summary>
    public bool SetNumericValue(double value)
    {
        var coerced = Math.Clamp(value, Math.Min(Minimum, Maximum), Math.Max(Minimum, Maximum));
        if (coerced.Equals(Value)) return false;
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
        if (!double.TryParse(Text, NumberStyles.Float, CultureInfo.CurrentCulture, out var value))
        {
            OnParseFailed();
            return false;
        }

        var changed = SetNumericValue(value);
        if (!changed) UpdateText();
        return true;
    }

    /// <summary>Raises <see cref="ParseFailed"/>.</summary>
    protected virtual void OnParseFailed() => ParseFailed?.Invoke(this, EventArgs.Empty);
    /// <summary>Raises <see cref="ValueCommitted"/>.</summary>
    protected virtual void OnValueCommitted() => ValueCommitted?.Invoke(this, EventArgs.Empty);
    /// <inheritdoc />
    protected override void OnSubmitted()
    {
        CommitText();
        base.OnSubmitted();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == TextProperty && !_updatingText && double.TryParse(Text, NumberStyles.Float, CultureInfo.CurrentCulture, out var value))
        {
            SetCurrentValue(ValueProperty, value);
        }
        else if (change.Property == ValueProperty || change.Property == MinimumProperty || change.Property == MaximumProperty || change.Property == FormatStringProperty)
        {
            UpdateText();
        }
    }

    private static double CoerceValue(AvaloniaObject owner, double value)
    {
        var field = (NumericField)owner;
        return Math.Clamp(value, Math.Min(field.Minimum, field.Maximum), Math.Max(field.Minimum, field.Maximum));
    }

    private void UpdateText()
    {
        _updatingText = true;
        SetCurrentValue(TextProperty, Value.ToString(FormatString, CultureInfo.CurrentCulture));
        _updatingText = false;
    }
}
