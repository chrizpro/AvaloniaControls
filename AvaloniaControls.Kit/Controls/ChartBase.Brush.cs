using Avalonia;
using Avalonia.Input;
using Avalonia.Media;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Provides chart region event args.</summary>
public sealed class ChartRegionEventArgs(double start, double end, double minimum, double maximum) : EventArgs
{
    /// <summary>Provides start fraction.</summary>
    public double StartFraction { get; } = start;
    /// <summary>Provides end fraction.</summary>
    public double EndFraction { get; } = end;
    /// <summary>Provides minimum.</summary>
    public double Minimum { get; } = minimum;
    /// <summary>Provides maximum.</summary>
    public double Maximum { get; } = maximum;
}
/// <summary>Provides chart base. brush.</summary>
public abstract partial class ChartBase
{
    /// <summary>Provides enable brush selection.</summary>
    public bool EnableBrushSelection { get; set; }
    /// <summary>Provides region selected.</summary>
    public event EventHandler<ChartRegionEventArgs>? RegionSelected;
    private Point? _brushStart, _brushEnd;
    private bool BeginBrush(PointerPressedEventArgs args)
    {
        if (!EnableBrushSelection || !Cartesian || !args.KeyModifiers.HasFlag(KeyModifiers.Shift) || !args.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return false;
        _brushStart = _brushEnd = args.GetPosition(this); args.Pointer.Capture(this); args.Handled = true; InvalidateVisual(); return true;
    }
    private bool UpdateBrush(PointerEventArgs args)
    { if (_brushStart is null) return false; _brushEnd = args.GetPosition(this); InvalidateVisual(); return true; }
    private bool EndBrush(PointerReleasedEventArgs args)
    {
        if (_brushStart is not { } start || _brushEnd is not { } end) return false;
        var plot = Plot; var rectangle = new Rect(start, end).Normalize().Intersect(ViewportPlot);
        _brushStart = _brushEnd = null; args.Pointer.Capture(null); InvalidateVisual(); args.Handled = true;
        if (rectangle.Width < 3 || rectangle.Height < 3) return true;
        var min = EffectiveMinimum; var max = EffectiveMaximum;
        var low = Math.Clamp((plot.Bottom - rectangle.Bottom) / Math.Max(1, plot.Height), 0, 1);
        var high = Math.Clamp((plot.Bottom - rectangle.Top) / Math.Max(1, plot.Height), 0, 1);
        double Domain(double fraction) => ValueAxis?.IsLogarithmic == true && min > 0 ? Math.Exp(Math.Log(min) + fraction * (Math.Log(max) - Math.Log(min))) : min + fraction * (max - min);
        RegionSelected?.Invoke(this, new(Math.Clamp((rectangle.Left - plot.Left) / Math.Max(1, plot.Width), 0, 1), Math.Clamp((rectangle.Right - plot.Left) / Math.Max(1, plot.Width), 0, 1), Domain(low), Domain(high))); return true;
    }
    /// <summary>Provides draw interaction overlay.</summary>
    protected void DrawInteractionOverlay(DrawingContext context)
    {
        if (_brushStart is { } start && _brushEnd is { } end)
        {
            var rectangle = new Rect(start, end).Normalize().Intersect(ViewportPlot);
            context.DrawRectangle(new SolidColorBrush(Color.FromArgb(35, 50, 120, 220)), new Pen(Primary, 1), rectangle);
        }
        if (HighlightedItem is { } item && ViewportPlot.Contains(item.Position)) context.DrawEllipse(null, new Pen(Primary, 2), item.Position, 7, 7);
    }
}
