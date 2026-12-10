using Avalonia.VisualTree;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using System.Collections.ObjectModel;
using System.Globalization;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Shared numeric axis formatting and explicit bounds.</summary>
public sealed class ChartAxis : AvaloniaObject
{
    /// <summary>Provides label.</summary>
    public string? Label { get; set; }
    /// <summary>Provides label formatter.</summary>
    public Func<double, string>? LabelFormatter { get; set; }
    /// <summary>Provides tick count.</summary>
    public int TickCount { get; set; } = 5;
    /// <summary>Provides ticks.</summary>
    public IReadOnlyList<double>? Ticks { get; set; }
    /// <summary>Provides is logarithmic.</summary>
    public bool IsLogarithmic { get; set; }
    /// <summary>Provides normalize.</summary>
    public double Normalize(double value, double minimum, double maximum)
    {
        if (!IsLogarithmic) return maximum <= minimum ? 0 : (value - minimum) / (maximum - minimum);
        if (minimum <= 0 || maximum <= minimum || value <= 0) return double.NaN;
        return (Math.Log(value) - Math.Log(minimum)) / (Math.Log(maximum) - Math.Log(minimum));
    }
    /// <summary>Provides format.</summary>
    public string Format(double value) => LabelFormatter?.Invoke(value) ?? value.ToString("0.##", CultureInfo.CurrentCulture);
}
/// <summary>Provides chart base. depth.</summary>
public enum ChartTooltipMode
{
    /// <summary>Item.</summary>
    Item,
    /// <summary>Axis.</summary>
    Axis,
}
/// <summary>Provides chart data item.</summary>
public sealed record ChartDataItem(string SeriesId, int Index, string Label, double Value, Point Position);
/// <summary>Provides chart item event args.</summary>
public sealed class ChartItemEventArgs(ChartDataItem? item) : EventArgs
{
    /// <summary>The data item, or null when the highlight is cleared.</summary>
    public ChartDataItem? Item { get; } = item;
}
/// <summary>Provides chart reference line.</summary>
public sealed record ChartReferenceLine(double Value, string? Label = null, IBrush? Brush = null);

/// <summary>Provides chart base. depth.</summary>
public abstract partial class ChartBase
{
    /// <summary>Identifies the ValueAxis property.</summary>
    public static readonly StyledProperty<ChartAxis?> ValueAxisProperty = AvaloniaProperty.Register<ChartBase, ChartAxis?>(nameof(ValueAxis));
    /// <summary>Identifies the ShowAxisLabels property.</summary>
    public static readonly StyledProperty<bool> ShowAxisLabelsProperty = AvaloniaProperty.Register<ChartBase, bool>(nameof(ShowAxisLabels));
    /// <summary>Identifies the IsInteractive property.</summary>
    public static readonly StyledProperty<bool> IsInteractiveProperty = AvaloniaProperty.Register<ChartBase, bool>(nameof(IsInteractive), true);
    /// <summary>Identifies the EnableZoom property.</summary>
    public static readonly StyledProperty<bool> EnableZoomProperty = AvaloniaProperty.Register<ChartBase, bool>(nameof(EnableZoom));
    /// <summary>Provides value axis.</summary>
    public ChartAxis? ValueAxis { get => GetValue(ValueAxisProperty); set => SetValue(ValueAxisProperty, value); }
    /// <summary>Provides show axis labels.</summary>
    public bool ShowAxisLabels { get => GetValue(ShowAxisLabelsProperty); set => SetValue(ShowAxisLabelsProperty, value); }
    /// <summary>Provides is interactive.</summary>
    public bool IsInteractive { get => GetValue(IsInteractiveProperty); set => SetValue(IsInteractiveProperty, value); }
    /// <summary>Provides enable zoom.</summary>
    public bool EnableZoom { get => GetValue(EnableZoomProperty); set => SetValue(EnableZoomProperty, value); }
    /// <summary>Provides category labels.</summary>
    public IReadOnlyList<string> CategoryLabels { get; set; } = [];
    /// <summary>Provides reference lines.</summary>
    public ObservableCollection<ChartReferenceLine> ReferenceLines { get; } = [];
    /// <summary>Provides tooltip mode.</summary>
    public ChartTooltipMode TooltipMode { get; set; }
    /// <summary>Provides tooltip formatter.</summary>
    public Func<ChartDataItem, string>? TooltipFormatter { get; set; }
    /// <summary>Provides data items provider.</summary>
    public Func<IReadOnlyList<ChartDataItem>>? DataItemsProvider { get; set; }
    /// <summary>Provides highlighted item.</summary>
    public ChartDataItem? HighlightedItem { get; private set; }
    /// <summary>Provides highlight changed.</summary>
    public event EventHandler<ChartItemEventArgs>? HighlightChanged;
    /// <summary>Provides item activated.</summary>
    public event EventHandler<ChartItemEventArgs>? ItemActivated;
    /// <summary>Provides view changed.</summary>
    public event EventHandler? ViewChanged;
    private double _viewStart, _viewEnd = 1;
    private Point? _panStart;
    private double _panViewStart, _panViewEnd;
    private bool Cartesian => this is CategoryChartBase or ScatterPlot or Histogram;
    /// <summary>Provides viewport plot.</summary>
    protected Rect ViewportPlot => new(PlotPadding.Left, PlotPadding.Top, Math.Max(0, Bounds.Width - PlotPadding.Left - PlotPadding.Right), Math.Max(0, Bounds.Height - PlotPadding.Top - PlotPadding.Bottom));
    private Rect InteractivePlot
    {
        get
        {
            var plot = ViewportPlot; if (!Cartesian || !EnableZoom) return plot;
            var span = Math.Max(.01, _viewEnd - _viewStart);
            return new(plot.X - plot.Width * _viewStart / span, plot.Y, plot.Width / span, plot.Height);
        }
    }
    private void InitializeChartDepth()
    {
        Focusable = true;
        ReferenceLines.CollectionChanged += (_, _) => InvalidateVisual();
        DataChanged += (_, _) => { SetHighlight(null); UpdateAccessibleData(); };
    }
    /// <summary>Provides get data items.</summary>
    protected virtual IReadOnlyList<ChartDataItem> GetDataItems()
    {
        if (DataItemsProvider is { } provider) return provider();
        if (this is ScatterPlot scatter)
        {
            var points = scatter.Points.Where(point => double.IsFinite(point.X) && double.IsFinite(point.Y)).ToArray();
            var minX = double.IsFinite(scatter.MinimumX) ? scatter.MinimumX : Math.Min(0, points.Select(point => point.X).DefaultIfEmpty(0).Min());
            var maxX = double.IsFinite(scatter.MaximumX) ? scatter.MaximumX : Math.Max(1, points.Select(point => point.X).DefaultIfEmpty(1).Max());
            var minY = double.IsFinite(Minimum) ? Minimum : Math.Min(0, points.Select(point => point.Y).DefaultIfEmpty(0).Min());
            var maxY = double.IsFinite(Maximum) ? Maximum : Math.Max(1, points.Select(point => point.Y).DefaultIfEmpty(1).Max());
            return scatter.Points.Select((point, index) => new ChartDataItem("points", index, $"{point.X:0.##}, {point.Y:0.##}", point.Y,
                new(Plot.X + Plot.Width * Math.Clamp((point.X - minX) / Math.Max(double.Epsilon, maxX - minX), 0, 1), Plot.Bottom - Plot.Height * Math.Clamp((point.Y - minY) / Math.Max(double.Epsilon, maxY - minY), 0, 1)))).Where(item => double.IsFinite(item.Value)).ToArray();
        }
        if (this is PieChart pie)
        {
            var total = Values.Where(double.IsFinite).Sum(value => Math.Max(0, value)); var angle = pie.StartAngle;
            var items = new List<ChartDataItem>();
            for (var i = 0; i < Values.Count; i++)
            {
                if (!double.IsFinite(Values[i]) || Values[i] <= 0 || total <= 0) continue;
                var sweep = Values[i] / total * 360; var middle = (angle + sweep / 2) * Math.PI / 180;
                var radius = Math.Min(Plot.Width, Plot.Height) * (1 + pie.InnerRadiusRatio) / 4;
                items.Add(new("values", i, CategoryLabel(i), Values[i], Plot.Center + new Vector(Math.Cos(middle) * radius, Math.Sin(middle) * radius))); angle += sweep;
            }
            return items;
        }
        return Values.Select((value, index) => new ChartDataItem("values", index, CategoryLabel(index), value, PointAt(index, value))).Where(item => double.IsFinite(item.Value)).ToArray();
    }
    /// <summary>Provides category label.</summary>
    protected string CategoryLabel(int index) => index < CategoryLabels.Count ? CategoryLabels[index] : (index + 1).ToString(CultureInfo.CurrentCulture);
    /// <summary>Provides get accessible data.</summary>
    public IReadOnlyList<ChartDataItem> GetAccessibleData() => GetDataItems();
    private string Describe(ChartDataItem item) => TooltipFormatter?.Invoke(item) ?? $"{item.Label}: {ValueAxis?.Format(item.Value) ?? item.Value.ToString("0.##", CultureInfo.CurrentCulture)}";
    private void UpdateAccessibleData() => Avalonia.Automation.AutomationProperties.SetHelpText(this, string.Join("; ", GetDataItems().Take(100).Select(Describe)));
    /// <summary>Provides highlight.</summary>
    public void Highlight(string? seriesId, int index = -1) => SetHighlight(GetDataItems().FirstOrDefault(item => item.SeriesId == seriesId && item.Index == index));
    private void SetHighlight(ChartDataItem? item)
    {
        if (HighlightedItem == item) return;
        HighlightedItem = item;
        var content = item is null ? null : TooltipMode == ChartTooltipMode.Axis ? string.Join(Environment.NewLine, GetDataItems().Where(point => point.Index == item.Index).Select(Describe)) : Describe(item);
        ToolTip.SetTip(this, content);
        ToolTip.SetIsOpen(this, content is not null && this.IsAttachedToVisualTree());
        Avalonia.Automation.AutomationProperties.SetHelpText(this, content ?? "Use arrow keys to explore values; Enter activates a value.");
        HighlightChanged?.Invoke(this, new(item)); InvalidateVisual();
    }
    /// <summary>Provides try hit test.</summary>
    private static double Distance(Point a, Point b) => Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2));
    /// <summary>Provides try hit test.</summary>
    public bool TryHitTest(Point position, out ChartDataItem? item)
    {
        item = null;
        if (!ViewportPlot.Contains(position)) return false;
        var points = GetDataItems();
        if (this is BarChart bar)
        {
            foreach (var point in points)
            {
                var index = bar.Series.ToList().FindIndex(series => (series.Id ?? bar.Series.IndexOf(series).ToString(CultureInfo.InvariantCulture)) == point.SeriesId);
                if (bar.TryGetBarBounds(Math.Max(0, index), point.Index, out var bounds) && bounds.Contains(position)) { item = point; return true; }
            }
        }
        else if (this is PieChart pie)
        {
            var delta = position - Plot.Center; var radius = Math.Min(Plot.Width, Plot.Height) / 2;
            if (Math.Sqrt(delta.X * delta.X + delta.Y * delta.Y) > radius || Math.Sqrt(delta.X * delta.X + delta.Y * delta.Y) < radius * pie.InnerRadiusRatio) return false;
            var angle = ((Math.Atan2(delta.Y, delta.X) * 180 / Math.PI - pie.StartAngle) % 360 + 360) % 360;
            var total = points.Sum(point => point.Value); double sum = 0;
            foreach (var point in points) { sum += point.Value / total * 360; if (angle < sum) { item = point; return true; } }
        }
        var nearest = points.Where(point => ViewportPlot.Contains(point.Position)).MinBy(point => TooltipMode == ChartTooltipMode.Axis ? Math.Abs(point.Position.X - position.X) : Distance(point.Position, position));
        if (nearest is not null && (TooltipMode == ChartTooltipMode.Axis || Distance(nearest.Position, position) <= 16)) item = nearest;
        return item is not null;
    }
    /// <summary>Provides on pointer moved.</summary>
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (UpdateBrush(e)) return;
        if (_panStart is { } start) { var shift = (e.GetPosition(this).X - start.X) / Math.Max(1, ViewportPlot.Width) * (_panViewEnd - _panViewStart); SetView(_panViewStart - shift, _panViewEnd - shift); return; }
        if (IsInteractive) { TryHitTest(e.GetPosition(this), out var point); SetHighlight(point); }
    }
    /// <summary>Provides on pointer exited.</summary>
    protected override void OnPointerExited(PointerEventArgs e) { base.OnPointerExited(e); if (_panStart is null) SetHighlight(null); }
    /// <summary>Provides on pointer pressed.</summary>
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e); if (!IsInteractive || !IsEffectivelyEnabled) return;
        Focus();
        if (BeginBrush(e)) return;
        if (EnableZoom && Cartesian && e.KeyModifiers.HasFlag(KeyModifiers.Control)) { _panStart = e.GetPosition(this); _panViewStart = _viewStart; _panViewEnd = _viewEnd; e.Pointer.Capture(this); e.Handled = true; }
        else if (TryHitTest(e.GetPosition(this), out var point)) { SetHighlight(point); ItemActivated?.Invoke(this, new(point)); }
    }
    /// <summary>Provides on pointer released.</summary>
    protected override void OnPointerReleased(PointerReleasedEventArgs e) { base.OnPointerReleased(e); if (EndBrush(e)) return; if (_panStart is not null) { _panStart = null; e.Pointer.Capture(null); e.Handled = true; } }
    /// <summary>Provides on pointer capture lost.</summary>
    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e) { _panStart = null; _brushStart = _brushEnd = null; InvalidateVisual(); base.OnPointerCaptureLost(e); }
    /// <summary>Provides on pointer wheel changed.</summary>
    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e); if (!EnableZoom || !Cartesian || !IsEffectivelyEnabled) return;
        var fraction = Math.Clamp((e.GetPosition(this).X - ViewportPlot.X) / Math.Max(1, ViewportPlot.Width), 0, 1);
        Zoom(e.Delta.Y > 0 ? .8 : 1.25, fraction); e.Handled = true;
    }
    /// <summary>Provides zoom.</summary>
    public void Zoom(double factor, double anchor = .5)
    {
        if (!EnableZoom || !Cartesian || !double.IsFinite(factor) || factor <= 0) return;
        var span = _viewEnd - _viewStart; var next = Math.Clamp(span * factor, .01, 1);
        var center = _viewStart + Math.Clamp(anchor, 0, 1) * span;
        SetView(center - anchor * next, center + (1 - anchor) * next);
    }
    /// <summary>Provides set view.</summary>
    public void SetView(double start, double end)
    {
        if (!double.IsFinite(start) || !double.IsFinite(end) || end <= start) return;
        var span = Math.Clamp(end - start, .01, 1); _viewStart = Math.Clamp(start, 0, 1 - span); _viewEnd = _viewStart + span;
        SetHighlight(null); InvalidateVisual(); ViewChanged?.Invoke(this, EventArgs.Empty);
    }
    /// <summary>Provides reset view.</summary>
    public void ResetView() => SetView(0, 1);
    /// <summary>Provides on key down.</summary>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e); if (!IsInteractive || !IsEffectivelyEnabled) return;
        var points = GetDataItems(); var index = HighlightedItem is null ? -1 : points.ToList().FindIndex(point => point.SeriesId == HighlightedItem.SeriesId && point.Index == HighlightedItem.Index);
        if (e.Key is Key.Left or Key.Right or Key.Up or Key.Down or Key.Home or Key.End)
        {
            var next = e.Key == Key.Home ? 0 : e.Key == Key.End ? points.Count - 1 : Math.Clamp(index + (e.Key is Key.Left or Key.Up ? -1 : 1), 0, Math.Max(0, points.Count - 1));
            if (points.Count > 0) SetHighlight(points[next]); e.Handled = true;
        }
        else if (e.Key == Key.Enter && HighlightedItem is not null) { ItemActivated?.Invoke(this, new(HighlightedItem)); e.Handled = true; }
        else if (e.Key is Key.Add or Key.OemPlus) { Zoom(.8); e.Handled = true; }
        else if (e.Key is Key.Subtract or Key.OemMinus) { Zoom(1.25); e.Handled = true; }
        else if (e.Key == Key.Escape) { ResetView(); SetHighlight(null); e.Handled = true; }
    }
    /// <summary>Provides render.</summary>
    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var plot = ViewportPlot;
        if (ShowAxisLabels)
        {
            var (min, max) = this is CategoryChartBase category ? category.GetValueRange() : (EffectiveMinimum, EffectiveMaximum);
            var axis = ValueAxis ?? new ChartAxis();
            var ticks = axis.Ticks ?? Enumerable.Range(0, Math.Clamp(axis.TickCount, 2, 20)).Select(i => axis.IsLogarithmic && min > 0 ? Math.Exp(Math.Log(min) + i / (double)(Math.Clamp(axis.TickCount, 2, 20) - 1) * (Math.Log(max) - Math.Log(min))) : min + i / (double)(Math.Clamp(axis.TickCount, 2, 20) - 1) * (max - min)).ToArray();
            foreach (var tick in ticks)
            {
                var ratio = axis.Normalize(tick, min, max); if (!double.IsFinite(ratio) || ratio < 0 || ratio > 1) continue;
                var text = new FormattedText(axis.Format(tick), CultureInfo.CurrentCulture, FlowDirection.LeftToRight, Typeface.Default, 11, ResourceBrush("KitBrushForegroundMuted", Brushes.Gray));
                context.DrawText(text, new(Math.Max(0, plot.X - text.Width - 6), plot.Bottom - ratio * plot.Height - text.Height / 2));
            }
            if (!string.IsNullOrEmpty(axis.Label))
            {
                var caption = new FormattedText(axis.Label, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, Typeface.Default, 11, ResourceBrush("KitBrushForegroundMuted", Brushes.Gray));
                context.DrawText(caption, new(plot.X, Math.Max(0, plot.Y - caption.Height - 2)));
            }
            for (var i = 0; i < CategoryLabels.Count; i++)
            {
                var x = Plot.X + Plot.Width * (this is BarChart or ComposedChart or Histogram ? (i + .5) / CategoryLabels.Count : CategoryLabels.Count <= 1 ? .5 : i / (double)(CategoryLabels.Count - 1)); if (x < plot.X || x > plot.Right) continue;
                var text = new FormattedText(CategoryLabels[i], CultureInfo.CurrentCulture, FlowDirection.LeftToRight, Typeface.Default, 11, ResourceBrush("KitBrushForegroundMuted", Brushes.Gray));
                context.DrawText(text, new(x - text.Width / 2, plot.Bottom + 4));
            }
        }
        var (minimum, maximum) = this is CategoryChartBase cat ? cat.GetValueRange() : (EffectiveMinimum, EffectiveMaximum);
        foreach (var reference in ReferenceLines)
        {
            var ratio = ValueAxis?.Normalize(reference.Value, minimum, maximum) ?? (reference.Value - minimum) / (maximum - minimum);
            if (!double.IsFinite(ratio) || ratio < 0 || ratio > 1) continue;
            var y = plot.Bottom - plot.Height * ratio;
            context.DrawLine(new Pen(reference.Brush ?? Primary, 1, new DashStyle([4, 3], 0)), new(plot.X, y), new(plot.Right, y));
            if (!string.IsNullOrEmpty(reference.Label))
            {
                var label = new FormattedText(reference.Label, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, Typeface.Default, 11, reference.Brush ?? Primary);
                context.DrawText(label, new(Math.Max(plot.X, plot.Right - label.Width - 4), Math.Max(plot.Y, y - label.Height - 2)));
            }
        }
    }
}

/// <summary>Provides chart series.</summary>
public sealed partial class ChartSeries
{
    /// <summary>Stable identity used for linked chart highlights and legends.</summary>
    public string? Id { get; set; }
}
/// <summary>Provides chart base. depth.</summary>
public abstract partial class CategoryChartBase
{
    /// <summary>Provides get data items.</summary>
    protected override IReadOnlyList<ChartDataItem> GetDataItems()
    {
        if (DataItemsProvider is { } provider) return provider();
        var series = GetRenderedSeries(); var (min, max) = GetRange(series); var count = series.Select(series => series.Values.Count).DefaultIfEmpty(0).Max();
        var items = new List<ChartDataItem>();
        foreach (var data in series)
            for (var i = 0; i < data.Values.Count; i++)
            {
                if (!double.IsFinite(data.Values[i]) || !double.IsFinite(NormalizeValue(data.Values[i], min, max))) continue;
                var position = new Point(count <= 1 ? Plot.Center.X : Plot.X + Plot.Width * i / (count - 1), Plot.Bottom - Plot.Height * NormalizeValue(data.Values[i], min, max));
                if (this is ComposedChart) position = new Point(Plot.X + Plot.Width * (i + .5) / count, position.Y);
                if (this is BarChart bar && bar.TryGetBarBounds(data.Index, i, out var bounds)) position = bounds.Center;
                items.Add(new(Series.Count > data.Index ? Series[data.Index].Id ?? data.Index.ToString(CultureInfo.InvariantCulture) : "0", i, (Series.Count > data.Index ? Series[data.Index].Label + " · " : "") + CategoryLabel(i), data.Values[i], position));
            }
        return items;
    }
}

/// <summary>Legend buttons toggle series visibility and expose their labels to keyboard users.</summary>
public class ChartLegend : UserControl
{
    /// <summary>Identifies the Chart property.</summary>
    public static readonly StyledProperty<CategoryChartBase?> ChartProperty = AvaloniaProperty.Register<ChartLegend, CategoryChartBase?>(nameof(Chart));
    /// <summary>Provides chart.</summary>
    public CategoryChartBase? Chart { get => GetValue(ChartProperty); set => SetValue(ChartProperty, value); }
    private readonly WrapPanel _items = new();
    private CategoryChartBase? _observedChart;
    /// <summary>Provides chart legend.</summary>
    public ChartLegend() => Content = _items;
    /// <summary>Provides on property changed.</summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ChartProperty) { ObserveChart(this.IsAttachedToVisualTree() ? Chart : null); Rebuild(); }
    }
    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) { base.OnAttachedToVisualTree(e); ObserveChart(Chart); Rebuild(); }
    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) { ObserveChart(null); base.OnDetachedFromVisualTree(e); }
    private void ObserveChart(CategoryChartBase? chart)
    {
        if (_observedChart is not null) _observedChart.DataChanged -= OnDataChanged;
        _observedChart = chart;
        if (_observedChart is not null) _observedChart.DataChanged += OnDataChanged;
    }
    private void OnDataChanged(object? sender, EventArgs e) => Rebuild();
    private void Rebuild()
    {
        _items.Children.Clear(); if (Chart is not { } chart) return;
        foreach (var series in chart.Series)
        {
            var button = new Button { Content = series.Label, Opacity = series.IsVisible ? 1 : .5, Margin = new Thickness(0, 0, 6, 6) };
            button.Click += (_, _) => { series.IsVisible = !series.IsVisible; chart.Refresh(); }; _items.Children.Add(button);
        }
    }
}

