using System.Collections.Generic;
using System.ComponentModel;
using AvaloniaControls.Docs;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaControls.ViewModels.Docs;

public enum GraphExample { All, Bar, Box, Bubble, Heat, Histogram, Line, Pie, Area, Scatter, Radar, Sparkline }

public partial class GraphsPageViewModel : ViewModelBase
{
    public GraphsPageViewModel(GraphExample example = GraphExample.All) => Example = example;

    public GraphExample Example { get; }
    /// <inheritdoc />
    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        // Every option feeds the snippet, so any change to one of them refreshes it.
        if (e.PropertyName != nameof(Xaml))
        {
            OnPropertyChanged(nameof(Xaml));
        }
    }

    /// <summary>
    /// The markup for the chart on show, with only the properties that differ from the control's own
    /// defaults. The defaults are read off a fresh control so the snippet never drifts from the kit.
    /// </summary>
    public string Xaml => Example switch
    {
        GraphExample.Bar => BarXaml(),
        GraphExample.Histogram => Histogram(),
        GraphExample.Line => LineXaml(),
        GraphExample.Pie => PieXaml(),
        GraphExample.Area => AreaXaml(),
        GraphExample.Scatter => ScatterXaml(),
        GraphExample.Box => BoxXaml(),
        GraphExample.Heat => HeatXaml(),
        GraphExample.Bubble => BubbleXaml(),
        GraphExample.Radar => RadarXaml(),
        GraphExample.Sparkline => SparklineXaml(),
        _ => string.Empty,
    };

    private XamlSnippet Grid(XamlSnippet snippet, ChartBase defaults) => snippet
        .Attr("ShowGridLines", ShowGridLines, defaults.ShowGridLines)
        .Attr("GridLineCount", GridLineCount, defaults.GridLineCount);

    private XamlSnippet Series(XamlSnippet snippet) =>
        ShowMultipleSeries ? snippet.Attr("Series", "{Binding Series}") : snippet;

    private string BarXaml()
    {
        var d = new BarChart();
        return Series(Grid(new XamlSnippet("kit:BarChart").Attr("Values", "{Binding Revenue}"), d))
            .Attr("Layout", BarLayout, d.Layout)
            .Attr("Orientation", BarOrientation, d.Orientation)
            .Attr("BarWidthRatio", BarWidthRatio, d.BarWidthRatio)
            .Attr("BarCornerRadius", BarCornerRadius, d.BarCornerRadius)
            .ToString();
    }

    private string Histogram()
    {
        var d = new Histogram();
        return Grid(new XamlSnippet("kit:Histogram").Attr("Values", "{Binding Distribution}"), d)
            .Attr("BinGap", BinGap, d.BinGap)
            .ToString();
    }

    private string LineXaml()
    {
        var d = new LineChart();
        return Series(Grid(new XamlSnippet("kit:LineChart").Attr("Values", "{Binding Revenue}"), d))
            .Attr("StrokeThickness", LineStrokeThickness, d.StrokeThickness)
            .Attr("ShowMarkers", ShowMarkers, d.ShowMarkers)
            .Attr("MarkerSize", LineMarkerSize, d.MarkerSize)
            .Attr("MarkerShape", LineMarkerShape, d.MarkerShape)
            .Attr("Interpolation", TrendInterpolation, d.Interpolation)
            .Attr("SpanGaps", SpanGaps, d.SpanGaps)
            .ToString();
    }

    private string PieXaml()
    {
        var d = new PieChart();
        return new XamlSnippet("kit:PieChart")
            .Attr("Values", "{Binding Share}")
            .Attr("InnerRadiusRatio", InnerRadiusRatio, d.InnerRadiusRatio)
            .Attr("StartAngle", StartAngle, d.StartAngle)
            .Attr("SliceOutlineThickness", SliceOutlineThickness, d.SliceOutlineThickness)
            .ToString();
    }

    private string AreaXaml()
    {
        var d = new AreaChart();
        return Series(Grid(new XamlSnippet("kit:AreaChart").Attr("Values", "{Binding Revenue}"), d))
            .Attr("StrokeThickness", AreaStrokeThickness, d.StrokeThickness)
            .Attr("Interpolation", TrendInterpolation, d.Interpolation)
            .Attr("SpanGaps", SpanGaps, d.SpanGaps)
            .Attr("Baseline", UseReferenceBaseline ? "50" : null)
            .ToString();
    }

    private string ScatterXaml()
    {
        var d = new ScatterPlot();
        return Grid(new XamlSnippet("kit:ScatterPlot").Attr("Points", "{Binding Correlation}"), d)
            .Attr("MarkerSize", ScatterMarkerSize, d.MarkerSize)
            .Attr("MarkerOutlineThickness", ScatterOutlineThickness, d.MarkerOutlineThickness)
            .ToString();
    }

    private string BoxXaml()
    {
        var d = new BoxPlot();
        return Grid(new XamlSnippet("kit:BoxPlot").Attr("Boxes", "{Binding Quartiles}"), d)
            .Attr("BoxWidthRatio", BoxWidthRatio, d.BoxWidthRatio)
            .ToString();
    }

    private string HeatXaml()
    {
        var d = new HeatMap();
        return new XamlSnippet("kit:HeatMap")
            .Attr("Cells", "{Binding Activity}")
            .Attr("CellGap", HeatCellGap, d.CellGap)
            .ToString();
    }

    private string BubbleXaml()
    {
        var d = new BubbleMap();
        return Grid(new XamlSnippet("kit:BubbleMap").Attr("Points", "{Binding BubbleValues}"), d)
            .Attr("MaximumBubbleSize", BubbleMaximumSize, d.MaximumBubbleSize)
            .ToString();
    }

    private string RadarXaml()
    {
        var d = new RadarChart();
        return Series(Grid(new XamlSnippet("kit:RadarChart")
                .Attr("Labels", "{Binding Labels}")
                .Attr("Values", "{Binding Values}"), d))
            .Attr("GridShape", RadarGridShape, d.GridShape)
            .Attr("ShowFill", RadarShowFill, d.ShowFill)
            .Attr("ShowLabels", RadarShowLabels, d.ShowLabels)
            .Attr("ShowMarkers", RadarShowMarkers, d.ShowMarkers)
            .ToString();
    }

    private string SparklineXaml()
    {
        var d = new Sparkline();
        return new XamlSnippet("kit:Sparkline")
            .Attr("Values", "{Binding Orders}")
            .Attr("Kind", SparklineKind, d.Kind)
            .Attr("ShowLastPoint", SparklineShowLastPoint, d.ShowLastPoint)
            .Attr("StrokeThickness", SparklineStrokeThickness, d.StrokeThickness)
            .ToString();
    }

    public bool ShowAll => Example == GraphExample.All;
    public bool ShowBar => Example == GraphExample.Bar;
    public bool ShowBox => Example == GraphExample.Box;
    public bool ShowBubble => Example == GraphExample.Bubble;
    public bool ShowHeat => Example == GraphExample.Heat;
    public bool ShowHistogram => Example == GraphExample.Histogram;
    public bool ShowLine => Example == GraphExample.Line;
    public bool ShowPie => Example == GraphExample.Pie;
    public bool ShowArea => Example == GraphExample.Area;
    public bool ShowScatter => Example == GraphExample.Scatter;
    public bool ShowRadar => Example == GraphExample.Radar;
    public bool ShowSparkline => Example == GraphExample.Sparkline;
    public bool SupportsGrid => Example != GraphExample.Pie && Example != GraphExample.Heat && Example != GraphExample.Sparkline;
    public string Heading => ShowAll ? "Graphs" : Example switch
    {
        GraphExample.Bar => "Bar chart", GraphExample.Box => "Box plot",
        GraphExample.Bubble => "Bubble map", GraphExample.Heat => "Heat map",
        GraphExample.Histogram => "Histogram",
        GraphExample.Line => "Line chart", GraphExample.Pie => "Pie chart",
        GraphExample.Area => "Area chart", GraphExample.Radar => "Radar chart", GraphExample.Sparkline => "Sparkline", _ => "Scatter plot",
    };
    [ObservableProperty] private bool _showGridLines = true;
    [ObservableProperty] private int _gridLineCount = 5;
    [ObservableProperty] private ChartOrientation _barOrientation;
    [ObservableProperty] private double _barWidthRatio = .62;
    [ObservableProperty] private double _barCornerRadius = 4;
    [ObservableProperty] private BarChartLayout _barLayout;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(DisplaySeries))] private bool _showMultipleSeries;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(DisplaySeries))] private bool _showComparison = true;
    [ObservableProperty] private double _binGap;
    [ObservableProperty] private double _lineStrokeThickness = 3;
    [ObservableProperty] private bool _showMarkers = true;
    [ObservableProperty] private double _lineMarkerSize = 8;
    [ObservableProperty] private ChartInterpolation _trendInterpolation;
    [ObservableProperty] private ChartMarkerShape _lineMarkerShape;
    [ObservableProperty] private bool _spanGaps;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(TrendValues)), NotifyPropertyChangedFor(nameof(DisplaySeries))] private bool _showMissingValues;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(AreaBaseline))] private bool _useReferenceBaseline;
    [ObservableProperty] private double _innerRadiusRatio;
    [ObservableProperty] private double _startAngle = -90;
    [ObservableProperty] private double _sliceOutlineThickness;
    [ObservableProperty] private double _areaStrokeThickness = 3;
    [ObservableProperty] private double _scatterMarkerSize = 10;
    [ObservableProperty] private double _scatterOutlineThickness = 3;
    [ObservableProperty] private double _boxWidthRatio = .48;
    [ObservableProperty] private double _heatCellGap = 3;
    [ObservableProperty] private double _bubbleMaximumSize = 34;
    [ObservableProperty] private RadarGridShape _radarGridShape;
    [ObservableProperty] private bool _radarShowFill = true;
    [ObservableProperty] private bool _radarShowLabels = true;
    [ObservableProperty] private bool _radarShowMarkers = true;
    [ObservableProperty] private SparklineKind _sparklineKind;
    [ObservableProperty] private bool _sparklineShowLastPoint = true;
    [ObservableProperty] private double _sparklineStrokeThickness = 2.5;
    public RadarGridShape[] RadarGridShapes { get; } = Enum.GetValues<RadarGridShape>();
    public SparklineKind[] SparklineKinds { get; } = Enum.GetValues<SparklineKind>();
    public IReadOnlyList<string> RadarLabels { get; } = ["Quality", "Speed", "Support", "Value", "Reliability", "Reach"];
    public IReadOnlyList<double> RadarValues { get; } = [85, 65, 90, 75, 55, 80];
    public IReadOnlyList<double> RadarComparison { get; } = [70, 85, 65, 80, 90, 60];
    public double[] WeeklyOrders { get; } = [12, 18, 16, 25, 21, 29, 35, 31, 39, 44];
    public double[] WeeklyRevenue { get; } = [8, 12, 10, 16, 15, 19, 24, 21, 29, 34];

    public ChartOrientation[] Orientations { get; } = Enum.GetValues<ChartOrientation>();
    public BarChartLayout[] BarLayouts { get; } = Enum.GetValues<BarChartLayout>();
    public bool SupportsSeries => ShowBar || ShowLine || ShowArea || ShowRadar;
    public IList<ChartSeries> DisplaySeries => ShowMultipleSeries
        ? new List<ChartSeries> { new() { Label = "Current", Values = ShowRadar ? RadarValues : TrendValues }, new() { Label = "Comparison", Values = ShowRadar ? RadarComparison : Comparison, IsVisible = ShowComparison } }
        : new List<ChartSeries>();
    public IReadOnlyList<double> Comparison { get; } = [18, 34, 52, 42, -12, 61, 48];
    public ChartInterpolation[] Interpolations { get; } = Enum.GetValues<ChartInterpolation>();
    public ChartMarkerShape[] MarkerShapes { get; } = Enum.GetValues<ChartMarkerShape>();
    public bool SupportsTrend => ShowLine || ShowArea;
    public IReadOnlyList<double> TrendValues => ShowMissingValues ? MissingTrend : Revenue;
    private static readonly double[] MissingTrend = [28, 46, double.NaN, 68, 57, double.NaN, 74];
    public double AreaBaseline => UseReferenceBaseline ? 50 : double.NaN;

    public IReadOnlyList<double> Revenue { get; } = [28, 46, 39, 68, 57, 82, 74];
    public IReadOnlyList<double> Distribution { get; } = [4, 11, 24, 31, 19, 8, 3];
    public IReadOnlyList<double> Share { get; } = [42, 27, 18, 13];
    public IReadOnlyList<ChartPoint> Correlation { get; } =
        [new(1, 18), new(2, 31), new(2.7, 25), new(3.5, 47), new(4.2, 43), new(5, 68), new(6, 61), new(7, 82)];
    public IReadOnlyList<BoxPlotItem> Quartiles { get; } =
        [new(8, 16, 23, 31, 42), new(13, 21, 29, 37, 52), new(6, 18, 27, 35, 46), new(18, 29, 36, 44, 58)];
    public IReadOnlyList<HeatMapCell> Activity { get; } =
        [.. Enumerable.Range(0, 7).SelectMany(row => Enumerable.Range(0, 12).Select(column => new HeatMapCell(row, column, (row * 17 + column * 11 + row * column * 3) % 37)))];
    public IReadOnlyList<BubbleMapPoint> BubbleValues { get; } =
        [new(1, 18, 38), new(2, 31, 27), new(2.7, 25, 51), new(3.5, 47, 22), new(4.2, 43, 32), new(5, 68, 17), new(6, 61, 43), new(7, 82, 29)];
}
