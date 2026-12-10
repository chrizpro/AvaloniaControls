using System.Collections.Specialized;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Media;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A named series of evenly spaced observations shared by bar, line, area, and radar charts.</summary>
public sealed partial class ChartSeries : AvaloniaObject
{
    /// <summary>Defines <see cref="Label"/>.</summary>
    public static readonly StyledProperty<string?> LabelProperty = AvaloniaProperty.Register<ChartSeries, string?>(nameof(Label));
    /// <summary>Defines <see cref="Values"/>.</summary>
    public static readonly StyledProperty<IReadOnlyList<double>> ValuesProperty = AvaloniaProperty.Register<ChartSeries, IReadOnlyList<double>>(nameof(Values), Array.Empty<double>());
    /// <summary>Defines <see cref="Brush"/>.</summary>
    public static readonly StyledProperty<IBrush?> BrushProperty = AvaloniaProperty.Register<ChartSeries, IBrush?>(nameof(Brush));
    /// <summary>Defines <see cref="Fill"/>.</summary>
    public static readonly StyledProperty<IBrush?> FillProperty = AvaloniaProperty.Register<ChartSeries, IBrush?>(nameof(Fill));
    /// <summary>Defines <see cref="IsVisible"/>.</summary>
    public static readonly StyledProperty<bool> IsVisibleProperty = AvaloniaProperty.Register<ChartSeries, bool>(nameof(IsVisible), true);

    /// <summary>Name available to an application-supplied legend or tooltip.</summary>
    public string? Label { get => GetValue(LabelProperty); set => SetValue(LabelProperty, value); }
    /// <summary>Observations at category indexes. NaN and infinity denote missing observations.</summary>
    public IReadOnlyList<double> Values { get => GetValue(ValuesProperty); set => SetValue(ValuesProperty, value); }
    /// <summary>Series stroke/bar brush. Null chooses a stable theme color by series index.</summary>
    public IBrush? Brush { get => GetValue(BrushProperty); set => SetValue(BrushProperty, value); }
    /// <summary>Area/radar fill override. Null chooses a translucent version of the series color.</summary>
    public IBrush? Fill { get => GetValue(FillProperty); set => SetValue(FillProperty, value); }
    /// <summary>Includes the series in rendering and automatic scale calculation.</summary>
    public bool IsVisible { get => GetValue(IsVisibleProperty); set => SetValue(IsVisibleProperty, value); }
}

/// <summary>Shared series, scale, and collection updates for category-based charts.</summary>
public abstract partial class CategoryChartBase : ChartBase
{
    /// <summary>Defines <see cref="Series"/>.</summary>
    public static readonly StyledProperty<IList<ChartSeries>> SeriesProperty = AvaloniaProperty.Register<CategoryChartBase, IList<ChartSeries>>(nameof(Series));
    private readonly HashSet<ChartSeries> _observedSeries = [];
    private readonly HashSet<INotifyCollectionChanged> _observedCollections = [];
    private bool _observing;

    /// <summary>Creates a chart with an independent, empty series collection.</summary>
    protected CategoryChartBase() => SetCurrentValue(SeriesProperty, new AvaloniaList<ChartSeries>());

    /// <summary>Named series. A nonempty collection replaces Values; hiding every series leaves an empty plot.</summary>
    public IList<ChartSeries> Series { get => GetValue(SeriesProperty); set => SetValue(SeriesProperty, value); }

    /// <summary>Redraws after editing a non-notifying collection in place and raises DataChanged.</summary>
    public void Refresh() { InvalidateVisual(); OnDataChanged(); }

    /// <summary>Returns the value scale shared by all visible series, including explicit Minimum/Maximum overrides.</summary>
    public (double Minimum, double Maximum) GetValueRange() => GetRange(GetRenderedSeries());

    /// <summary>Resolved data and brushes for one visible series.</summary>
    protected readonly record struct RenderedSeries(int Index, IReadOnlyList<double> Values, IBrush Brush, IBrush Fill);

    /// <summary>Resolves visible series without changing their category indexes or palette positions.</summary>
    protected IReadOnlyList<RenderedSeries> GetRenderedSeries()
    {
        if (Series is null || Series.Count == 0) return [new(0, Values ?? [], Primary, DefaultFill)];
        var result = new List<RenderedSeries>();
        for (var i = 0; i < Series.Count; i++)
        {
            var series = Series[i];
            if (series is null || !series.IsVisible) continue;
            var brush = series.Brush ?? SeriesBrush(i);
            var fill = series.Fill ?? (brush is ISolidColorBrush solid
                ? new SolidColorBrush(Color.FromArgb(48, solid.Color.R, solid.Color.G, solid.Color.B)) : DefaultFill);
            if (HighlightedItem is { } highlight && highlight.SeriesId != (series.Id ?? i.ToString(System.Globalization.CultureInfo.InvariantCulture)))
            {
                if (brush is ISolidColorBrush color) brush = new SolidColorBrush(color.Color, color.Opacity * .35);
                if (fill is ISolidColorBrush area) fill = new SolidColorBrush(area.Color, area.Opacity * .35);
            }
            result.Add(new(i, series.Values ?? [], brush, fill));
        }
        return result;
    }

    private IBrush SeriesBrush(int index) => (index % 5) switch
    {
        0 => Primary,
        1 => ResourceBrush("KitBrushSuccess", Brushes.SeaGreen),
        2 => ResourceBrush("KitBrushWarning", Brushes.Goldenrod),
        3 => ResourceBrush("KitBrushDanger", Brushes.IndianRed),
        _ => ResourceBrush("KitBrushInfo", Brushes.DeepSkyBlue),
    };

    /// <summary>Values used by the automatic scale. Stacked charts can supply cumulative bounds.</summary>
    protected virtual IEnumerable<double> GetScaleValues(IReadOnlyList<RenderedSeries> series) => series.SelectMany(s => s.Values);

    /// <summary>Computes finite scale bounds once for a rendering pass.</summary>
    protected (double Minimum, double Maximum) GetRange(IReadOnlyList<RenderedSeries> series)
    {
        var values = GetScaleValues(series).Where(double.IsFinite).ToArray();
        var minimum = double.IsFinite(Minimum) ? Minimum : ValueAxis?.IsLogarithmic == true ? values.Where(value => value > 0).DefaultIfEmpty(1).Min() : Math.Min(0, values.DefaultIfEmpty(0).Min());
        var maximum = double.IsFinite(Maximum) ? Maximum : Math.Max(0, values.DefaultIfEmpty(1).Max());
        if (maximum <= minimum)
        {
            maximum = minimum + 1;
            if (!double.IsFinite(maximum) || maximum <= minimum)
            {
                maximum = Math.BitIncrement(minimum);
                if (!double.IsFinite(maximum)) { maximum = minimum; minimum = Math.BitDecrement(minimum); }
            }
        }
        return (minimum, maximum);
    }

    /// <inheritdoc />
    protected override double EffectiveMinimum => GetValueRange().Minimum;
    /// <inheritdoc />
    protected override double EffectiveMaximum => GetValueRange().Maximum;

    /// <summary>Normalizes a finite value without overflow across large positive/negative ranges.</summary>
    protected double NormalizeValue(double value, double minimum, double maximum)
    {
        if (ValueAxis is { } axis) return Math.Clamp(axis.Normalize(value, minimum, maximum), 0, 1);
        var span = maximum - minimum;
        return Math.Clamp(double.IsFinite(span) ? (value - minimum) / span
            : (value / 2 - minimum / 2) / (maximum / 2 - minimum / 2), 0, 1);
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _observing = true;
        ObserveData();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _observing = false;
        StopObserving();
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property != SeriesProperty && change.Property != ValuesProperty) return;
        if (_observing) ObserveData();
        InvalidateVisual();
        if (change.Property == SeriesProperty) OnDataChanged();
    }

    private void ObserveData()
    {
        StopObserving();
        void Watch(object? value)
        {
            if (value is INotifyCollectionChanged collection && _observedCollections.Add(collection)) collection.CollectionChanged += CollectionChanged;
        }
        Watch(Values);
        Watch(Series);
        foreach (var series in Series ?? [])
        {
            if (series is null) continue;
            if (_observedSeries.Add(series)) series.PropertyChanged += SeriesChanged;
            Watch(series.Values);
        }
    }

    private void StopObserving()
    {
        foreach (var series in _observedSeries) series.PropertyChanged -= SeriesChanged;
        foreach (var collection in _observedCollections) collection.CollectionChanged -= CollectionChanged;
        _observedSeries.Clear();
        _observedCollections.Clear();
    }

    private void CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) { ObserveData(); Refresh(); }
    private void SeriesChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == ChartSeries.ValuesProperty) ObserveData();
        InvalidateVisual();
        if (e.Property == ChartSeries.ValuesProperty || e.Property == ChartSeries.IsVisibleProperty) OnDataChanged();
    }
}
