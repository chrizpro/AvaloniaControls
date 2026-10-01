using System.Collections.Generic;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaControls.ViewModels.Docs;

public enum GraphExample { All, Bar, Box, Bubble, Heat, Histogram, Line, Pie, Area, Scatter }

public partial class GraphsPageViewModel : ViewModelBase
{
    public GraphsPageViewModel(GraphExample example = GraphExample.All) => Example = example;

    public GraphExample Example { get; }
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
    public bool SupportsGrid => Example != GraphExample.Pie && Example != GraphExample.Heat;
    public string Heading => ShowAll ? "Graphs" : Example switch
    {
        GraphExample.Bar => "Bar chart", GraphExample.Box => "Box plot",
        GraphExample.Bubble => "Bubble map", GraphExample.Heat => "Heat map",
        GraphExample.Histogram => "Histogram",
        GraphExample.Line => "Line chart", GraphExample.Pie => "Pie chart",
        GraphExample.Area => "Area chart", _ => "Scatter plot",
    };
    [ObservableProperty] private bool _showGridLines = true;
    [ObservableProperty] private int _gridLineCount = 5;
    [ObservableProperty] private ChartOrientation _barOrientation;
    [ObservableProperty] private double _barWidthRatio = .62;
    [ObservableProperty] private double _barCornerRadius = 4;
    [ObservableProperty] private double _binGap;
    [ObservableProperty] private double _lineStrokeThickness = 3;
    [ObservableProperty] private bool _showMarkers = true;
    [ObservableProperty] private double _lineMarkerSize = 8;
    [ObservableProperty] private double _innerRadiusRatio;
    [ObservableProperty] private double _startAngle = -90;
    [ObservableProperty] private double _sliceOutlineThickness;
    [ObservableProperty] private double _areaStrokeThickness = 3;
    [ObservableProperty] private double _scatterMarkerSize = 10;
    [ObservableProperty] private double _scatterOutlineThickness = 3;
    [ObservableProperty] private double _boxWidthRatio = .48;
    [ObservableProperty] private double _heatCellGap = 3;
    [ObservableProperty] private double _bubbleMaximumSize = 34;

    public ChartOrientation[] Orientations { get; } = Enum.GetValues<ChartOrientation>();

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
