using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace AvaloniaControls.Kit.Controls;

public partial class Progress
{
    /// <summary>Defines the <see cref="BufferValue"/> property.</summary>
    public static readonly StyledProperty<double?> BufferValueProperty =
        AvaloniaProperty.Register<Progress, double?>(nameof(BufferValue), validate: value => value is null || double.IsFinite(value.Value));

    /// <summary>Defines the <see cref="BufferBrush"/> property.</summary>
    public static readonly StyledProperty<IBrush?> BufferBrushProperty =
        AvaloniaProperty.Register<Progress, IBrush?>(nameof(BufferBrush));

    private Border? _buffer;

    /// <summary>
    /// How much is prepared or downloaded ahead of <see cref="Progress.Value"/>, drawn as a fainter fill
    /// behind it on a linear bar. Null hides it.
    /// </summary>
    public double? BufferValue { get => GetValue(BufferValueProperty); set => SetValue(BufferValueProperty, value); }

    /// <summary>Brush for the buffered part. Null uses the foreground at low opacity.</summary>
    public IBrush? BufferBrush { get => GetValue(BufferBrushProperty); set => SetValue(BufferBrushProperty, value); }

    /// <summary>The buffered proportion from 0 to 1. Never less than <see cref="Progress.Fraction"/>.</summary>
    public double BufferFraction => Maximum > Minimum && BufferValue is { } value
        ? Math.Max(Fraction, Math.Clamp((value - Minimum) / (Maximum - Minimum), 0, 1))
        : Fraction;
}
