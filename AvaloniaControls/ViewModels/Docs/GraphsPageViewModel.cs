using System.Collections.Generic;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaControls.ViewModels.Docs;

public enum GraphExample { All, Bar, Histogram, Line, Pie, Area, Scatter }

public partial class GraphsPageViewModel : ViewModelBase
{
    public GraphsPageViewModel(GraphExample example = GraphExample.All) => Example = example;

    public GraphExample Example { get; }
    public bool ShowAll => Example == GraphExample.All;
    public bool ShowBar => Example == GraphExample.Bar;
    public bool ShowHistogram => Example == GraphExample.Histogram;
    public bool ShowLine => Example == GraphExample.Line;
    public bool ShowPie => Example == GraphExample.Pie;
    public bool ShowArea => Example == GraphExample.Area;
    public bool ShowScatter => Example == GraphExample.Scatter;
    public bool SupportsGrid => Example != GraphExample.Pie;
    public string Heading => ShowAll ? "Graphs" : Example switch
    {
        GraphExample.Bar => "Bar chart", GraphExample.Histogram => "Histogram",
        GraphExample.Line => "Line chart", GraphExample.Pie => "Pie chart",
        GraphExample.Area => "Area chart", _ => "Scatter plot",
    };
    [ObservableProperty] private bool _showGridLines = true;

    public IReadOnlyList<double> Revenue { get; } = [28, 46, 39, 68, 57, 82, 74];
    public IReadOnlyList<double> Distribution { get; } = [4, 11, 24, 31, 19, 8, 3];
    public IReadOnlyList<double> Share { get; } = [42, 27, 18, 13];
    public IReadOnlyList<ChartPoint> Correlation { get; } =
        [new(1, 18), new(2, 31), new(2.7, 25), new(3.5, 47), new(4.2, 43), new(5, 68), new(6, 61), new(7, 82)];
}
