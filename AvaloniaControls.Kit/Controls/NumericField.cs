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

    private bool _updatingText;

    /// <summary>Two-way numeric value, constrained to <see cref="Minimum"/> through <see cref="Maximum"/>.</summary>
    public double Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    /// <summary>Smallest accepted value.</summary>
    public double Minimum { get => GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }
    /// <summary>Largest accepted value.</summary>
    public double Maximum { get => GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    /// <summary>Standard numeric format used when synchronizing <see cref="Value"/> into text.</summary>
    public string FormatString { get => GetValue(FormatStringProperty); set => SetValue(FormatStringProperty, value); }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(NumericField);

    /// <summary>Creates a numeric field.</summary>
    public NumericField() => UpdateText();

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

