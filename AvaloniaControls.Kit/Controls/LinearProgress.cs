using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using System.Globalization;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A horizontal determinate or indeterminate progress indicator.</summary>
[TemplatePart("PART_Track", typeof(Border))]
[TemplatePart("PART_Value", typeof(Border))]
[PseudoClasses(":indeterminate", ":animated", ":has-header")]
public class LinearProgress : TemplatedControl
{
    /// <summary>Defines the <see cref="IsAnimationEnabled"/> property.</summary>
    public static readonly StyledProperty<bool> IsAnimationEnabledProperty = AvaloniaProperty.Register<LinearProgress, bool>(nameof(IsAnimationEnabled), true);
    /// <summary>Allows indeterminate sweep animation.</summary>
    public bool IsAnimationEnabled { get => GetValue(IsAnimationEnabledProperty); set => SetValue(IsAnimationEnabledProperty, value); }

    /// <summary>Defines the <see cref="TrackBrush"/> property.</summary>
    public static readonly StyledProperty<Avalonia.Media.IBrush?> TrackBrushProperty = AvaloniaProperty.Register<LinearProgress, Avalonia.Media.IBrush?>(nameof(TrackBrush), null);
    /// <summary>Brush for the unfilled track.</summary>
    public Avalonia.Media.IBrush? TrackBrush { get => GetValue(TrackBrushProperty); set => SetValue(TrackBrushProperty, value); }

    /// <summary>Defines the <see cref="ValueFormat"/> property.</summary>
    public static readonly StyledProperty<string> ValueFormatProperty = AvaloniaProperty.Register<LinearProgress, string>(nameof(ValueFormat), "{0:0}%");
    /// <summary>Composite format for the normalized percentage.</summary>
    public string ValueFormat { get => GetValue(ValueFormatProperty); set => SetValue(ValueFormatProperty, value); }

    /// <summary>Defines the <see cref="Minimum"/> property.</summary>
    public static readonly StyledProperty<double> MinimumProperty = AvaloniaProperty.Register<LinearProgress, double>(nameof(Minimum));
    /// <summary>Defines the <see cref="Maximum"/> property.</summary>
    public static readonly StyledProperty<double> MaximumProperty = AvaloniaProperty.Register<LinearProgress, double>(nameof(Maximum), 100d);
    /// <summary>Defines the <see cref="Value"/> property.</summary>
    public static readonly StyledProperty<double> ValueProperty = AvaloniaProperty.Register<LinearProgress, double>(nameof(Value));
    /// <summary>Defines the <see cref="IsIndeterminate"/> property.</summary>
    public static readonly StyledProperty<bool> IsIndeterminateProperty = AvaloniaProperty.Register<LinearProgress, bool>(nameof(IsIndeterminate));

    /// <summary>Defines the <see cref="Label"/> property.</summary>
    public static readonly StyledProperty<string?> LabelProperty = AvaloniaProperty.Register<LinearProgress, string?>(nameof(Label));
    /// <summary>Defines the <see cref="ShowValue"/> property.</summary>
    public static readonly StyledProperty<bool> ShowValueProperty = AvaloniaProperty.Register<LinearProgress, bool>(nameof(ShowValue));
    /// <summary>Defines the <see cref="ValueText"/> property.</summary>
    public static readonly DirectProperty<LinearProgress, string> ValueTextProperty =
        AvaloniaProperty.RegisterDirect<LinearProgress, string>(nameof(ValueText), o => o.ValueText);

    private Border? _track;
    private Border? _fill;
    private string _valueText = "0%";

    /// <summary>Gets or sets a caption above the bar.</summary>
    public string? Label { get => GetValue(LabelProperty); set => SetValue(LabelProperty, value); }
    /// <summary>Gets or sets whether the percentage is shown above the bar, opposite the label.</summary>
    public bool ShowValue { get => GetValue(ShowValueProperty); set => SetValue(ShowValueProperty, value); }
    /// <summary>Gets the progress as a whole percentage of the range.</summary>
    public string ValueText { get => _valueText; private set => SetAndRaise(ValueTextProperty, ref _valueText, value); }

    /// <summary>Gets the progress as a proportion of the range, from 0 to 1.</summary>
    public double Fraction => Maximum > Minimum ? Math.Clamp((Value - Minimum) / (Maximum - Minimum), 0, 1) : 0;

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
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_track is not null) _track.SizeChanged -= OnTrackSizeChanged;
        base.OnApplyTemplate(e);
        _track = e.NameScope.Find<Border>("PART_Track");
        _fill = e.NameScope.Find<Border>("PART_Value");
        if (_track is not null) _track.SizeChanged += OnTrackSizeChanged;
        UpdateFill();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsIndeterminateProperty || change.Property == LabelProperty || change.Property == ShowValueProperty || change.Property == IsAnimationEnabledProperty) UpdatePseudoClasses();
        if (change.Property == ValueProperty || change.Property == MinimumProperty || change.Property == MaximumProperty || change.Property == IsIndeterminateProperty || change.Property == ValueFormatProperty) UpdateFill();
        if (change.Property == ValueProperty && !IsIndeterminate && Value >= Maximum) OnCompleted();
    }

    /// <summary>Raises <see cref="Completed"/>.</summary>
    protected virtual void OnCompleted() => Completed?.Invoke(this, EventArgs.Empty);

    private void OnTrackSizeChanged(object? sender, SizeChangedEventArgs e) => UpdateFill();

    // The fill is a proportion of the track, which a template binding cannot express: it needs the
    // width of the track, and binding Width to Value made 50 mean fifty pixels rather than half.
    private void UpdateFill()
    {
        try { ValueText = string.Format(CultureInfo.CurrentCulture, ValueFormat, Fraction * 100); }
        catch (FormatException) { ValueText = Math.Round(Fraction * 100).ToString(CultureInfo.CurrentCulture) + "%"; }

        if (_fill is null)
        {
            return;
        }

        if (IsIndeterminate)
        {
            _fill.ClearValue(WidthProperty);
        }
        else
        {
            _fill.Width = (_track?.Bounds.Width ?? 0) * Fraction;
        }
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":indeterminate", IsIndeterminate);
        PseudoClasses.Set(":animated", IsAnimationEnabled);
        PseudoClasses.Set(":has-header", !string.IsNullOrWhiteSpace(Label) || ShowValue);
    }
}
