using System.Collections.Generic;
using System.Linq;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaControls.ViewModels.Docs;

public enum DataGridExample { All, Basics, Columns, Selection, Paging }

public sealed record OrderRow(string Id, string Customer, string Region, DateTime Placed, decimal Total, string Status);

public partial class DataGridPageViewModel : ViewModelBase
{
    private static readonly string[] Customers =
    [
        "Northwind Traders", "Alder & Finch", "Brightwater Co.", "Cobalt Labs", "Dunmore Freight", "Ember Studio",
        "Fjord Outfitters", "Greyfield Foods", "Harbour Print", "Ionic Works", "Juniper Health", "Kestrel Air",
    ];

    private static readonly string[] Regions = ["Nordics", "Iberia", "Benelux", "Alpine"];
    private static readonly string[] Statuses = ["Paid", "Pending", "Shipped", "Refunded"];

    public DataGridPageViewModel(DataGridExample example = DataGridExample.All)
    {
        Example = example;
        _pageSize = example is DataGridExample.Paging or DataGridExample.All ? 8 : 0;
        _selectionMode = example == DataGridExample.Selection ? DataGridSelectionMode.Toggle : DataGridSelectionMode.Single;

        // Arithmetic rather than a random generator, so every figure renders the same rows.
        Orders = Enumerable.Range(0, 36).Select(i => new OrderRow(
            $"SO-{1042 + i * 7}",
            Customers[i * 5 % Customers.Length],
            Regions[i * 3 % Regions.Length],
            new DateTime(2026, 1, 4).AddDays(i * 11 % 170),
            120m + i * 337 % 4200,
            Statuses[i * 7 % Statuses.Length])).ToList();
    }

    public DataGridExample Example { get; }
    public bool ShowAll => Example == DataGridExample.All;
    public bool ShowBasics => ShowAll || Example == DataGridExample.Basics;
    public bool ShowColumns => ShowAll || Example == DataGridExample.Columns;
    public bool ShowSelection => ShowAll || Example == DataGridExample.Selection;
    public bool ShowPaging => ShowAll || Example == DataGridExample.Paging;
    public string Heading => Example switch
    {
        DataGridExample.Basics => "Sorting and search", DataGridExample.Columns => "Columns",
        DataGridExample.Selection => "Selection", DataGridExample.Paging => "Paging and states",
        _ => "Data grid",
    };

    public IReadOnlyList<OrderRow> Orders { get; }
    public ControlSize[] Sizes { get; } = Enum.GetValues<ControlSize>();
    public DataGridLines[] LineOptions { get; } = Enum.GetValues<DataGridLines>();
    public DataGridSelectionMode[] SelectionModes { get; } = Enum.GetValues<DataGridSelectionMode>();

    [ObservableProperty] private string? _filterText;
    [ObservableProperty] private ControlSize _size = ControlSize.Medium;
    [ObservableProperty] private bool _isStriped;
    [ObservableProperty] private DataGridLines _gridLines = DataGridLines.Horizontal;
    [ObservableProperty] private bool _canUserSort = true;
    [ObservableProperty] private bool _canUserResizeColumns = true;
    [ObservableProperty] private bool _showRegion = true;
    [ObservableProperty] private bool _showHeader = true;
    [ObservableProperty] private DataGridSelectionMode _selectionMode;
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(SelectedText))] private object? _selected;
    [ObservableProperty] private string _activatedText = "Double-click a row, or press Enter on it.";
    [ObservableProperty] private int _pageSize;
    [ObservableProperty] private bool _isLoading;

    public string SelectedText => Selected is OrderRow order ? $"{order.Id} · {order.Customer}" : "Nothing selected";

    public void Activate(object item)
    {
        if (item is OrderRow order) ActivatedText = $"Opened {order.Id} for {order.Customer}.";
    }
}
