using Avalonia;
using Avalonia.Controls.Primitives;

namespace AvaloniaControls.Kit.Primitives;

/// <summary>
/// An indeterminate circular progress indicator. Used inside <see cref="Controls.Button"/>,
/// <see cref="Controls.Dropdown"/> and <see cref="Controls.Card"/> busy states, and usable on its own.
/// </summary>
public class ProgressRing : TemplatedControl
{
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
