using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A horizontal determinate or indeterminate progress indicator.</summary>
[PseudoClasses(":indeterminate")]
public class LinearProgress : TemplatedControl
{
    /// <summary>Defines the <see cref="Minimum"/> property.</summary>
    public static readonly StyledProperty<double> MinimumProperty = AvaloniaProperty.Register<LinearProgress, double>(nameof(Minimum));
    /// <summary>Defines the <see cref="Maximum"/> property.</summary>
    public static readonly StyledProperty<double> MaximumProperty = AvaloniaProperty.Register<LinearProgress, double>(nameof(Maximum), 100d);
    /// <summary>Defines the <see cref="Value"/> property.</summary>
    public static readonly StyledProperty<double> ValueProperty = AvaloniaProperty.Register<LinearProgress, double>(nameof(Value));
    /// <summary>Defines the <see cref="IsIndeterminate"/> property.</summary>
    public static readonly StyledProperty<bool> IsIndeterminateProperty = AvaloniaProperty.Register<LinearProgress, bool>(nameof(IsIndeterminate));

    /// <summary>Gets or sets the lower bound.</summary>
    public double Minimum { get => GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }
    /// <summary>Gets or sets the upper bound.</summary>
    public double Maximum { get => GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    /// <summary>Gets or sets the current value.</summary>
    public double Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    /// <summary>Gets or sets whether the indicator shows ongoing activity rather than a value.</summary>
    public bool IsIndeterminate { get => GetValue(IsIndeterminateProperty); set => SetValue(IsIndeterminateProperty, value); }

    /// <summary>Raised when a determinate value reaches the maximum.</summary>
    public event EventHandler? Completed;

    /// <summary>Sets determinate progress, clamps it to the range, and preserves bindings.</summary>
    public bool SetProgress(double value)
    {
        var requested = Math.Clamp(value, Math.Min(Minimum, Maximum), Math.Max(Minimum, Maximum));
        if (requested.Equals(Value)) return false;
        SetCurrentValue(IsIndeterminateProperty, false);
        SetCurrentValue(ValueProperty, requested);
        return true;
    }

    /// <summary>Adds an amount to determinate progress.</summary>
    public bool Increment(double amount = 1) => SetProgress(Value + amount);

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(LinearProgress);

    /// <summary>Creates a determinate progress indicator.</summary>
public LinearProgress() => UpdatePseudoClasses();

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsIndeterminateProperty) UpdatePseudoClasses();
        if (change.Property == ValueProperty && !IsIndeterminate && Value >= Maximum) OnCompleted();
    }

    /// <summary>Raises <see cref="Completed"/>.</summary>
    protected virtual void OnCompleted() => Completed?.Invoke(this, EventArgs.Empty);

    private void UpdatePseudoClasses() => PseudoClasses.Set(":indeterminate", IsIndeterminate);
}


