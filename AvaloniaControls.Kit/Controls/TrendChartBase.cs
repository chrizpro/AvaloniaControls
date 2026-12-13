using Avalonia;
using Avalonia.Media;

namespace AvaloniaControls.Kit.Controls;

/// <summary>How a trend connects consecutive observations.</summary>
public enum ChartInterpolation
{
    /// <summary>A straight line between observations.</summary>
    Linear,
    /// <summary>Change to the next value at the previous observation's X position.</summary>
    StepBefore,
    /// <summary>Keep the previous value until the next observation's X position.</summary>
    StepAfter,
    /// <summary>Change value halfway between observations.</summary>
    StepCenter,
}

/// <summary>The shape of a line chart's observation markers.</summary>
public enum ChartMarkerShape
{
    /// <summary>A circular marker.</summary>
    Circle,
    /// <summary>A square marker.</summary>
    Square,
    /// <summary>A diamond marker.</summary>
    Diamond,
}

/// <summary>Shared interpolation, missing-data and stroke options for line and area charts.</summary>
public abstract class TrendChartBase : CategoryChartBase
{
    /// <summary>Defines the <see cref="Interpolation"/> property.</summary>
    public static readonly StyledProperty<ChartInterpolation> InterpolationProperty =
        AvaloniaProperty.Register<TrendChartBase, ChartInterpolation>(nameof(Interpolation));

    /// <summary>Defines the <see cref="SpanGaps"/> property.</summary>
    public static readonly StyledProperty<bool> SpanGapsProperty =
        AvaloniaProperty.Register<TrendChartBase, bool>(nameof(SpanGaps));

    /// <summary>Defines the <see cref="StrokeDashArray"/> property.</summary>
    public static readonly StyledProperty<IReadOnlyList<double>> StrokeDashArrayProperty =
        AvaloniaProperty.Register<TrendChartBase, IReadOnlyList<double>>(nameof(StrokeDashArray), Array.Empty<double>());

    static TrendChartBase() => AffectsRender<TrendChartBase>(InterpolationProperty, SpanGapsProperty, StrokeDashArrayProperty);

    /// <summary>How observations are connected. Defaults to straight lines.</summary>
    public ChartInterpolation Interpolation { get => GetValue(InterpolationProperty); set => SetValue(InterpolationProperty, value); }

    /// <summary>Connect across NaN and infinity values. Missing positions still occupy their original X slot.</summary>
    public bool SpanGaps { get => GetValue(SpanGapsProperty); set => SetValue(SpanGapsProperty, value); }

    /// <summary>Alternating dash and gap lengths in stroke-width units. Empty means solid. Replace the list to update it.</summary>
    public IReadOnlyList<double> StrokeDashArray { get => GetValue(StrokeDashArrayProperty); set => SetValue(StrokeDashArrayProperty, value); }

    /// <summary>Builds finite runs without shifting the X positions of missing observations.</summary>
    protected IReadOnlyList<IReadOnlyList<Point>> GetSegments() => GetSegments(Values, Values.Count, EffectiveMinimum, EffectiveMaximum);

    /// <summary>Builds one series against the shared category count and value scale.</summary>
    protected IReadOnlyList<IReadOnlyList<Point>> GetSegments(IReadOnlyList<double> values, int categoryCount, double minimum, double maximum)
    {
        var segments = new List<IReadOnlyList<Point>>();
        List<Point>? current = null;
        var plot = Plot;
        for (var i = 0; i < values.Count; i++)
        {
            if (!double.IsFinite(values[i]))
            {
                if (!SpanGaps) current = null;
                continue;
            }
            if (current is null)
            {
                current = [];
                segments.Add(current);
            }
            current.Add(new Point(categoryCount <= 1 ? plot.Center.X : plot.X + plot.Width * i / (categoryCount - 1),
                plot.Bottom - plot.Height * NormalizeValue(values[i], minimum, maximum)));
        }
        return segments;
    }

    /// <summary>Creates a stroke, omitting it at zero width and ignoring invalid dash lengths.</summary>
    protected Pen? CreateStroke(double thickness, IBrush? brush = null)
    {
        if (!double.IsFinite(thickness) || thickness <= 0) return null;
        var dashes = StrokeDashArray.Where(v => double.IsFinite(v) && v > 0).ToArray();
        return new Pen(brush ?? Primary, thickness, dashes.Length == 0 ? null : new DashStyle(dashes, 0),
            lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round);
    }

    /// <summary>Creates the trend edge, or a closed fill down to a supplied pixel baseline.</summary>
    protected StreamGeometry CreatePath(IReadOnlyList<Point> points, double? baseline = null)
    {
        var geometry = new StreamGeometry();
        if (points.Count == 0) return geometry;
        using var path = geometry.Open();
        if (baseline is { } startY)
        {
            path.BeginFigure(new Point(points[0].X, startY), true);
            path.LineTo(points[0]);
        }
        else path.BeginFigure(points[0], false);
        for (var i = 1; i < points.Count; i++)
        {
            var previous = points[i - 1];
            var next = points[i];
            switch (Interpolation)
            {
                case ChartInterpolation.StepBefore:
                    path.LineTo(new Point(previous.X, next.Y));
                    break;
                case ChartInterpolation.StepAfter:
                    path.LineTo(new Point(next.X, previous.Y));
                    break;
                case ChartInterpolation.StepCenter:
                    var middle = (previous.X + next.X) / 2;
                    path.LineTo(new Point(middle, previous.Y));
                    path.LineTo(new Point(middle, next.Y));
                    break;
            }
            path.LineTo(next);
        }
        if (baseline is { } endY) path.LineTo(new Point(points[^1].X, endY));
        path.EndFigure(baseline.HasValue);
        return geometry;
    }
}
