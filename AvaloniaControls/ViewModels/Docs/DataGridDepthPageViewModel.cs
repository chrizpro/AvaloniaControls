using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaControls.ViewModels.Docs;

public partial class GridDepthRow : ObservableObject
{
    public GridDepthRow(string id, string customer, double total, string status, bool approved)
    { Id = id; _customer = customer; _total = total; _status = status; _approved = approved; }
    public string Id { get; }
    [ObservableProperty] private string _customer;
    [ObservableProperty] private double _total;
    [ObservableProperty] private string _status;
    [ObservableProperty] private bool _approved;
    [ObservableProperty] private bool _notifyCustomer;
}

public enum DataGridDepthExample { Workbench, Pinning, Headers, Details, Editing, Selection, Grouping }

public partial class DataGridDepthPageViewModel : ViewModelBase
{
    public DataGridDepthPageViewModel(DataGridDepthExample example = DataGridDepthExample.Workbench)
    {
        Example = example;
        if (example == DataGridDepthExample.Workbench) return;
        FreezeLeft = example == DataGridDepthExample.Pinning;
        FreezeRight = example == DataGridDepthExample.Pinning;
        GroupHeaders = example == DataGridDepthExample.Headers;
        CanEdit = example == DataGridDepthExample.Editing;
        SelectionControl = example is DataGridDepthExample.Selection or DataGridDepthExample.Grouping ? DataGridSelectionControl.CheckBox : DataGridSelectionControl.None;
        GroupRows = example == DataGridDepthExample.Grouping;
        ShowSummaries = example == DataGridDepthExample.Grouping;
        Feedback = string.Empty;
    }
    public DataGridDepthExample Example { get; }
    private bool Includes(DataGridDepthExample example) => Example == example || Example == DataGridDepthExample.Workbench;
    public bool IsPinning => Includes(DataGridDepthExample.Pinning);
    public bool IsHeaders => Includes(DataGridDepthExample.Headers);
    public bool IsDetails => Includes(DataGridDepthExample.Details);
    public bool IsEditing => Includes(DataGridDepthExample.Editing);
    public bool IsSelection => Includes(DataGridDepthExample.Selection);
    public bool IsGrouping => Includes(DataGridDepthExample.Grouping);
    public bool IsWorkbench => Example == DataGridDepthExample.Workbench;
    public bool ShowOptions => IsWorkbench || IsHeaders || IsEditing || IsGrouping;
    public bool ShowActions => IsWorkbench || IsDetails || IsEditing || IsSelection;
    public bool HasFeedback => !string.IsNullOrEmpty(Feedback);
    public double GridHeight => Example == DataGridDepthExample.Details ? 410 : Example == DataGridDepthExample.Grouping ? 480 : IsWorkbench ? 430 : 330;
    public double GridMaxWidth => Example == DataGridDepthExample.Pinning ? 780 : double.PositiveInfinity;
    public string Title => Example switch
    {
        DataGridDepthExample.Pinning => "Pinning and column visibility",
        DataGridDepthExample.Headers => "Column header groups",
        DataGridDepthExample.Details => "Expandable row details",
        DataGridDepthExample.Editing => "Cell editing and validation",
        DataGridDepthExample.Selection => "Checkbox and radio selection",
        DataGridDepthExample.Grouping => "Row groups and summaries",
        _ => "A grid that works with other controls",
    };
    public string Description => Example switch
    {
        DataGridDepthExample.Pinning => "Choose a column, pin it to either edge, or hide it. Scroll sideways to see which columns stay in place.",
        DataGridDepthExample.Headers => "Toggle the spanning headers, resize a leaf column, or hide Customer to see the groups adjust.",
        DataGridDepthExample.Details => "Use the arrow beside an order to open its details. The switch inside the details updates that order.",
        DataGridDepthExample.Editing => "Double-click Customer, Total, or Status to edit. Enter saves; Escape cancels. Try an empty customer or invalid total.",
        DataGridDepthExample.Selection => "Choose checkboxes or radio buttons. Checkboxes support select-all; radio buttons keep one selected row.",
        DataGridDepthExample.Grouping => "Group orders by status and compare subtotals with the matching-order and selected-order summaries. Headers and summaries stay fixed as the body scrolls.",
        _ => "Pin columns, expand details, select rows, and edit values without losing the table structure.",
    };
    public IReadOnlyList<GridDepthRow> Orders { get; } =
    [
        new("SO-1042", "Northwind Traders", 1240, "Pending", false),
        new("SO-1049", "Cobalt Labs", 860, "Paid", true),
        new("SO-1056", "Juniper Health", 2300, "Shipped", true),
        new("SO-1063", "Harbor Print", 450, "Pending", false),
        new("SO-1070", "Ember Studio", 1740, "Paid", true),
        new("SO-1077", "Grayfield Foods", 620, "Shipped", true),
    ];
    [ObservableProperty] private bool _freezeLeft = true;
    [ObservableProperty] private bool _freezeRight = true;
    [ObservableProperty] private bool _groupHeaders = true;
    [ObservableProperty] private bool _canEdit = true;
    [ObservableProperty] private bool _commitOnBlur;
    [ObservableProperty] private bool _groupRows;
    [ObservableProperty] private bool _groupFooters = true;
    [ObservableProperty] private bool _showSummaries;
    [ObservableProperty] private bool _showCustomer = true;
    [ObservableProperty] private string? _filterText;
    [ObservableProperty] private int _pageSize;
    [ObservableProperty] private int _selectedColumnIndex = 2;
    public string[] ColumnNames => IsWorkbench ? ["Details", "Select", "Order", "Customer", "Total", "Approved", "Status"] : ["Order", "Customer", "Total", "Status"];
    [ObservableProperty] private string _selectedColumnName = "Order";
    partial void OnSelectedColumnNameChanged(string value) => SelectedColumnIndex = value switch { "Details" => 0, "Select" => 1, "Order" => 2, "Customer" => 3, "Total" => 4, "Approved" => 5, _ => 6 };
    partial void OnSelectedColumnIndexChanged(int value) => SelectedColumnName = value switch { 0 => "Details", 1 => "Select", 2 => "Order", 3 => "Customer", 4 => "Total", 5 => "Approved", _ => "Status" };
    public int[] PageSizes { get; } = [0, 3, 6];
    [ObservableProperty, NotifyPropertyChangedFor(nameof(HasFeedback))] private string _feedback = "Double-click Customer, Total, or Status to edit. Enter saves; Escape cancels.";
    [ObservableProperty, NotifyPropertyChangedFor(nameof(RowSelectionMode))] private DataGridSelectionControl _selectionControl = DataGridSelectionControl.CheckBox;
    public DataGridSelectionControl[] SelectionControls { get; } = Enum.GetValues<DataGridSelectionControl>();
    public DataGridSelectionMode RowSelectionMode => Example == DataGridDepthExample.Editing ? DataGridSelectionMode.Single : !IsSelection && !IsGrouping ? DataGridSelectionMode.None : SelectionControl == DataGridSelectionControl.RadioButton ? DataGridSelectionMode.Single : DataGridSelectionMode.Toggle;
}
