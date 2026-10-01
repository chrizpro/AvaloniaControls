using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;

namespace AvaloniaControls.Kit.Primitives;

/// <summary>
/// A determinate or indeterminate circular progress indicator. Used inside <see cref="Controls.Button"/>,
/// <see cref="Controls.Dropdown"/> and <see cref="Controls.Card"/> busy states, and usable on its own.
/// </summary>
[PseudoClasses(":spinning")]
public class ProgressRing : TemplatedControl
{
    /// <summary>Defines the <see cref="SweepAngle"/> property.</summary>
    public static readonly DirectProperty<ProgressRing, double> SweepAngleProperty = AvaloniaProperty.RegisterDirect<ProgressRing, double>(nameof(SweepAngle), o => o.SweepAngle);
    private double _sweepAngle = 110;
    /// <summary>Angle occupied by the current arc.</summary>
    public double SweepAngle => _sweepAngle;
    /// <summary>Creates an indeterminate progress ring.</summary>
    public ProgressRing() => UpdateState();
    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ValueProperty || change.Property == IsIndeterminateProperty || change.Property == IsAnimationEnabledProperty) UpdateState();
    }
    private void UpdateState()
    {
        SetAndRaise(SweepAngleProperty, ref _sweepAngle, IsIndeterminate ? 110 : Value * 3.6);
        PseudoClasses.Set(":spinning", IsIndeterminate && IsAnimationEnabled);
    }
    /// <summary>Defines the <see cref="IsIndeterminate"/> property.</summary>
    public static readonly StyledProperty<bool> IsIndeterminateProperty = AvaloniaProperty.Register<ProgressRing, bool>(nameof(IsIndeterminate), true);
    /// <summary>Whether the arc spins rather than displays Value.</summary>
    public bool IsIndeterminate { get => GetValue(IsIndeterminateProperty); set => SetValue(IsIndeterminateProperty, value); }

    /// <summary>Defines the <see cref="Value"/> property.</summary>
    public static readonly StyledProperty<double> ValueProperty = AvaloniaProperty.Register<ProgressRing, double>(nameof(Value), 0d, coerce: (_, value) => double.IsFinite(value) ? Math.Clamp(value, 0, 100) : 0);
    /// <summary>Determinate percentage, clamped to zero through one hundred.</summary>
    public double Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }

    /// <summary>Defines the <see cref="IsAnimationEnabled"/> property.</summary>
    public static readonly StyledProperty<bool> IsAnimationEnabledProperty = AvaloniaProperty.Register<ProgressRing, bool>(nameof(IsAnimationEnabled), true);
    /// <summary>Allows rotation of an indeterminate arc.</summary>
    public bool IsAnimationEnabled { get => GetValue(IsAnimationEnabledProperty); set => SetValue(IsAnimationEnabledProperty, value); }

    /// <summary>Defines the <see cref="TrackBrush"/> property.</summary>
    public static readonly StyledProperty<Avalonia.Media.IBrush?> TrackBrushProperty = AvaloniaProperty.Register<ProgressRing, Avalonia.Media.IBrush?>(nameof(TrackBrush), null);
    /// <summary>Brush for the background track.</summary>
    public Avalonia.Media.IBrush? TrackBrush { get => GetValue(TrackBrushProperty); set => SetValue(TrackBrushProperty, value); }

    /// <summary>Defines the <see cref="Diameter"/> property.</summary>
    public static readonly StyledProperty<double> DiameterProperty =
        AvaloniaProperty.Register<ProgressRing, double>(nameof(Diameter), 16d);

    /// <summary>Defines the <see cref="StrokeThickness"/> property.</summary>
    public static readonly StyledProperty<double> StrokeThicknessProperty =
        AvaloniaProperty.Register<ProgressRing, double>(nameof(StrokeThickness), 2d);

    /// <summary>Defines the <see cref="ShowTrack"/> property.</summary>
    public static readonly StyledProperty<bool> ShowTrackProperty =
        AvaloniaProperty.Register<ProgressRing, bool>(nameof(ShowTrack), true);

    /// <summary>The outer diameter of the progress ring, in device-independent pixels.</summary>
    public double Diameter
    {
        get => GetValue(DiameterProperty);
        set => SetValue(DiameterProperty, value);
    }

    /// <summary>The width of the spinning arc.</summary>
    public double StrokeThickness
    {
        get => GetValue(StrokeThicknessProperty);
        set => SetValue(StrokeThicknessProperty, value);
    }

    /// <summary>
    /// Whether the faint full circle behind the arc is drawn. Turn it off when the progress ring sits on
    /// a busy background where the track adds noise rather than context.
    /// </summary>
    public bool ShowTrack
    {
        get => GetValue(ShowTrackProperty);
        set => SetValue(ShowTrackProperty, value);
    }
}
