using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Templates;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Expanded hierarchy with native grid columns, sibling sorting and ancestor-preserving filters.</summary>
public class TreeGrid : UserControl
{
    /// <summary>Identifies model property.</summary>
    public static readonly StyledProperty<HierarchyModel?> ModelProperty = AvaloniaProperty.Register<TreeGrid, HierarchyModel?>(nameof(Model));
    /// <summary>Provides model.</summary>
    public HierarchyModel Model { get => GetValue(ModelProperty) ?? _defaultModel; set => SetValue(ModelProperty, value); }
    /// <summary>The first column presents the hierarchy; other column selectors receive HierarchyNode.</summary>
    public AvaloniaList<DataGridColumn> Columns => Grid.Columns;
    /// <summary>Provides grid.</summary>
    public DataGrid Grid { get; } = new() { UseExternalSorting = true, UseExternalFiltering = true, RowKeySelector = item => ((HierarchyNode)item).Key };
    private readonly HierarchyModel _defaultModel = new();
    private readonly TextField _search = new() { Watermark = "Search loaded rows", IsClearable = true };
    private readonly HashSet<DataGridColumn> _observedColumns = [];
    private HierarchyModel? _observedModel;
    private bool _watching, _updating;
    /// <summary>Provides tree grid.</summary>
    public TreeGrid()
    {
        var body = new Avalonia.Controls.Grid { RowDefinitions = new RowDefinitions("Auto,*"), RowSpacing = 8 }; body.Children.Add(_search); Avalonia.Controls.Grid.SetRow(Grid, 1); body.Children.Add(Grid); Content = body;
        Columns.Add(new DataGridColumn
        {
            Key = "hierarchy", Header = "Name", Width = 280, ValueSelector = item => ((HierarchyNode)item).Label,
            CellTemplate = new FuncDataTemplate<object>((item, _) => item is HierarchyNode node && Model.Rows.FirstOrDefault(row => ReferenceEquals(row.Node, node)) is { } row ? new HierarchyRowPresenter(Model, row) : null),
        });
        _search.PropertyChanged += (_, e) => { if (!_updating && e.Property == TextField.TextProperty) Grid.SetCurrentValue(DataGrid.FilterTextProperty, _search.Text); };
        Watch(true); ObserveModel(Model);
    }
    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change) { base.OnPropertyChanged(change); if (change.Property == ModelProperty) ObserveModel(Model); }
    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) { base.OnAttachedToVisualTree(e); Watch(true); ObserveModel(Model); }
    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) { Watch(false); ObserveModel(null); base.OnDetachedFromVisualTree(e); }
    private void Watch(bool watch)
    {
        if (_watching == watch) return; _watching = watch;
        if (watch) { Grid.SortChanged += SortingChanged; Columns.CollectionChanged += ColumnsChanged; Grid.PropertyChanged += GridChanged; WatchColumns(); }
        else { Grid.SortChanged -= SortingChanged; Columns.CollectionChanged -= ColumnsChanged; Grid.PropertyChanged -= GridChanged; foreach (var column in _observedColumns) column.PropertyChanged -= ColumnChanged; _observedColumns.Clear(); }
    }
    private void ObserveModel(HierarchyModel? model)
    {
        if (_observedModel is not null) _observedModel.Changed -= ModelChanged;
        _observedModel = model; if (model is null) return; model.Changed += ModelChanged; ApplyQuery();
    }
    private void WatchColumns()
    {
        foreach (var old in _observedColumns.Where(column => !Columns.Contains(column)).ToArray()) { old.PropertyChanged -= ColumnChanged; _observedColumns.Remove(old); }
        foreach (var column in Columns) if (_observedColumns.Add(column)) column.PropertyChanged += ColumnChanged;
    }
    private void ColumnsChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) { WatchColumns(); ApplyQuery(); }
    private void SortingChanged(object? sender, EventArgs e) => ApplyQuery();
    private void ColumnChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    { if (e.Property == DataGridColumn.FilterCriteriaProperty || e.Property == DataGridColumn.FilterTextProperty || e.Property == DataGridColumn.FilterProperty) ApplyQuery(); }
    private void GridChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == DataGrid.FilterTextProperty || e.Property == DataGrid.FilterProperty) ApplyQuery();
        if (!_updating && e.Property == DataGrid.SelectedItemProperty && Model.SelectionMode == HierarchySelectionMode.Single && Grid.SelectedItem is HierarchyNode node && !Model.IsSelected(node)) Model.Select(node);
    }
    private void ApplyQuery()
    {
        if (_updating) return; _updating = true;
        try
        {
            Model.Comparison = Grid.SortDescriptions.Count == 0 ? null : (first, second) =>
            {
                foreach (var sort in Grid.SortDescriptions)
                {
                    var comparison = (sort.Column.Comparer ?? DataGridColumn.DefaultComparer).Compare(sort.Column.GetCellValue(first), sort.Column.GetCellValue(second));
                    if (comparison != 0) return sort.Direction == DataGridSortDirection.Descending ? -Math.Sign(comparison) : Math.Sign(comparison);
                }
                return 0;
            };
            Model.SearchPredicate = (node, query) => node.Label.Contains(query, StringComparison.CurrentCultureIgnoreCase) || Columns.Where(column => column.IsSearchable).Any(column => column.GetCellText(node).Contains(query, StringComparison.CurrentCultureIgnoreCase));
            Model.FilterPredicate = Grid.Filter is null && !Columns.Any(column => column.FilterCriteria is not null || column.Filter is not null || !string.IsNullOrWhiteSpace(column.FilterText)) ? null : node =>
                (Grid.Filter?.Invoke(node) ?? true) && Columns.All(column => (column.FilterCriteria?.Matches(column.GetCellValue(node)) ?? true) && (column.Filter?.Invoke(column.GetCellValue(node)) ?? true) && (string.IsNullOrWhiteSpace(column.FilterText) || column.GetCellText(node).Contains(column.FilterText, StringComparison.CurrentCultureIgnoreCase)));
            Model.SearchText = Grid.FilterText ?? ""; Model.Refresh(); Grid.ItemsSource = Model.Rows.Select(row => row.Node).ToArray();
        }
        finally { _updating = false; }
    }
    private void ModelChanged(object? sender, EventArgs e)
    {
        if (_updating) return;
        var nodes = Model.Rows.Select(row => row.Node).ToArray();
        _updating = true;
        try
        {
            _search.Text = Model.SearchText; Grid.SetCurrentValue(DataGrid.FilterTextProperty, Model.SearchText);
            if (Grid.ItemsSource?.OfType<HierarchyNode>().SequenceEqual(nodes) != true) Grid.ItemsSource = nodes;
        }
        finally { _updating = false; }
    }
}
