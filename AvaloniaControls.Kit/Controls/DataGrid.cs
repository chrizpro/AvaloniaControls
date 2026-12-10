using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Metadata;
using Avalonia.VisualTree;
using AvaloniaControls.Kit.Adaptive;

namespace AvaloniaControls.Kit.Controls;

/// <summary>How rows in a <see cref="DataGrid"/> respond to selection input.</summary>
public enum DataGridSelectionMode
{
    /// <summary>Rows cannot be selected.</summary>
    None,

    /// <summary>One row at a time. The default.</summary>
    Single,

    /// <summary>Several rows, extended with Ctrl and Shift.</summary>
    Multiple,

    /// <summary>Several rows, each press toggling one. The mode that works with a finger.</summary>
    Toggle,
}

/// <summary>Which separators a <see cref="DataGrid"/> draws between cells.</summary>
public enum DataGridLines
{
    /// <summary>No separators.</summary>
    None,

    /// <summary>A rule under each row. The default.</summary>
    Horizontal,

    /// <summary>A rule under each row and between each column.</summary>
    All,
}

/// <summary>Sort state of a <see cref="DataGridColumn"/>.</summary>
public enum DataGridSortDirection
{
    /// <summary>Rows keep the order of the source.</summary>
    None,

    /// <summary>Smallest first.</summary>
    Ascending,

    /// <summary>Largest first.</summary>
    Descending,
}

/// <summary>One column and direction in a <see cref="DataGrid"/> sort.</summary>
public sealed record DataGridSortDescriptor(DataGridColumn Column, DataGridSortDirection Direction);

/// <summary>Carries the row an event on a <see cref="DataGrid"/> is about.</summary>
public sealed class DataGridRowEventArgs(object item) : EventArgs
{
    /// <summary>The item behind the row.</summary>
    public object Item { get; } = item;
}

/// <summary>
/// A table of rows and columns with sorting, filtering, paging, selection and resizable columns.
/// </summary>
/// <remarks>
/// The rows are a <see cref="ListBox"/>, so selection, keyboard navigation and virtualization are
/// the framework's rather than a reimplementation. What is new is everything a list does not have:
/// the columns, the header, and the view (filter, then sort, then page) between the source and the
/// rows. The library references only the core Avalonia package, which is why this is not a wrapper
/// around <c>Avalonia.Controls.DataGrid</c>.
/// </remarks>
[TemplatePart("PART_Rows", typeof(DataGridRowsPresenter))]
[TemplatePart("PART_PreviousPage", typeof(Avalonia.Controls.Button))]
[TemplatePart("PART_NextPage", typeof(Avalonia.Controls.Button))]
[PseudoClasses(":empty", ":loading", ":paged", ":no-header")]
public partial class DataGrid : TemplatedControl
{
    /// <summary>Defines the <see cref="ItemsSource"/> property.</summary>
    public static readonly StyledProperty<IEnumerable?> ItemsSourceProperty =
        AvaloniaProperty.Register<DataGrid, IEnumerable?>(nameof(ItemsSource));

    /// <summary>Defines the <see cref="SelectedItem"/> property.</summary>
    public static readonly StyledProperty<object?> SelectedItemProperty =
        AvaloniaProperty.Register<DataGrid, object?>(nameof(SelectedItem),
            defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    /// <summary>Defines the <see cref="SelectionMode"/> property.</summary>
    public static readonly StyledProperty<DataGridSelectionMode> SelectionModeProperty =
        AvaloniaProperty.Register<DataGrid, DataGridSelectionMode>(nameof(SelectionMode), DataGridSelectionMode.Single);

    /// <summary>Defines the <see cref="Size"/> property.</summary>
    public static readonly StyledProperty<ControlSize> SizeProperty =
        AvaloniaProperty.Register<DataGrid, ControlSize>(nameof(Size), ControlSize.Medium);

    /// <summary>Defines the <see cref="IsStriped"/> property.</summary>
    public static readonly StyledProperty<bool> IsStripedProperty =
        AvaloniaProperty.Register<DataGrid, bool>(nameof(IsStriped));

    /// <summary>Defines the <see cref="GridLines"/> property.</summary>
    public static readonly StyledProperty<DataGridLines> GridLinesProperty =
        AvaloniaProperty.Register<DataGrid, DataGridLines>(nameof(GridLines), DataGridLines.Horizontal);

    /// <summary>Defines the <see cref="ShowHeader"/> property.</summary>
    public static readonly StyledProperty<bool> ShowHeaderProperty =
        AvaloniaProperty.Register<DataGrid, bool>(nameof(ShowHeader), true);

    /// <summary>Defines the <see cref="CanUserSort"/> property.</summary>
    public static readonly StyledProperty<bool> CanUserSortProperty =
        AvaloniaProperty.Register<DataGrid, bool>(nameof(CanUserSort), true);

    /// <summary>Defines the <see cref="CanUserMultiSort"/> property.</summary>
    public static readonly StyledProperty<bool> CanUserMultiSortProperty =
        AvaloniaProperty.Register<DataGrid, bool>(nameof(CanUserMultiSort), true);

    /// <summary>Defines the <see cref="CanUserResizeColumns"/> property.</summary>
    public static readonly StyledProperty<bool> CanUserResizeColumnsProperty =
        AvaloniaProperty.Register<DataGrid, bool>(nameof(CanUserResizeColumns), true);

    /// <summary>Defines the <see cref="FilterText"/> property.</summary>
    public static readonly StyledProperty<string?> FilterTextProperty =
        AvaloniaProperty.Register<DataGrid, string?>(nameof(FilterText));

    /// <summary>Defines the <see cref="Filter"/> property.</summary>
    public static readonly StyledProperty<Func<object, bool>?> FilterProperty =
        AvaloniaProperty.Register<DataGrid, Func<object, bool>?>(nameof(Filter));

    /// <summary>Defines the <see cref="PageSize"/> property.</summary>
    public static readonly StyledProperty<int> PageSizeProperty =
        AvaloniaProperty.Register<DataGrid, int>(nameof(PageSize), coerce: (_, v) => Math.Max(0, v));

    /// <summary>Defines the <see cref="PageIndex"/> property.</summary>
    public static readonly StyledProperty<int> PageIndexProperty =
        AvaloniaProperty.Register<DataGrid, int>(nameof(PageIndex),
            defaultBindingMode: Avalonia.Data.BindingMode.TwoWay, coerce: (_, v) => Math.Max(0, v));

    /// <summary>Defines the <see cref="IsLoading"/> property.</summary>
    public static readonly StyledProperty<bool> IsLoadingProperty =
        AvaloniaProperty.Register<DataGrid, bool>(nameof(IsLoading));

    /// <summary>Defines the <see cref="EmptyContent"/> property.</summary>
    public static readonly StyledProperty<object?> EmptyContentProperty =
        AvaloniaProperty.Register<DataGrid, object?>(nameof(EmptyContent), "No rows to show");

    /// <summary>Defines the <see cref="PageCount"/> property.</summary>
    public static readonly DirectProperty<DataGrid, int> PageCountProperty =
        AvaloniaProperty.RegisterDirect<DataGrid, int>(nameof(PageCount), o => o.PageCount);

    /// <summary>Defines the <see cref="ItemCount"/> property.</summary>
    public static readonly DirectProperty<DataGrid, int> ItemCountProperty =
        AvaloniaProperty.RegisterDirect<DataGrid, int>(nameof(ItemCount), o => o.ItemCount);

    /// <summary>Defines the <see cref="PageSummary"/> property.</summary>
    public static readonly DirectProperty<DataGrid, string> PageSummaryProperty =
        AvaloniaProperty.RegisterDirect<DataGrid, string>(nameof(PageSummary), o => o.PageSummary);

    private readonly AdaptiveWatcher _adaptive;
    private readonly HashSet<DataGridCellsPanel> _panels = [];
    private IReadOnlyList<object> _view = [];
    private INotifyCollectionChanged? _observed;
    private DataGridRowsPresenter? _rows;
    private Avalonia.Controls.Button? _previous;
    private Avalonia.Controls.Button? _next;
    private DataGridColumn? _sortColumn;
    private readonly List<DataGridSortDescriptor> _sortDescriptions = [];
    private int _pageCount = 1;
    private int _itemCount;
    private string _pageSummary = string.Empty;
    private bool _refreshing;

    /// <summary>Creates a <see cref="DataGrid"/>.</summary>
    public DataGrid()
    {
        _adaptive = new AdaptiveWatcher(this, SyncVisuals);
        Columns.CollectionChanged += OnColumnsCollectionChanged;
        InitializeFeatures();
        InitializeDataFeatures();
        AddHandler(KeyDownEvent, HandleCellKeyDown, RoutingStrategies.Tunnel);
        SelectedRowKeys.CollectionChanged += (_, _) => { if (!_refreshing && !_synchronizingKeys) RestoreKeySelection(); };
        ExcludedRowKeys.CollectionChanged += (_, _) => { if (!_refreshing && !_synchronizingKeys) RestoreKeySelection(); };
        UpdatePseudoClasses();
    }

    /// <summary>Raised when a row is double-tapped, or Enter is pressed on the selected row.</summary>
    public event EventHandler<DataGridRowEventArgs>? RowActivated;

    /// <summary>Raised when the selected rows change.</summary>
    public event EventHandler<SelectionChangedEventArgs>? SelectionChanged;

    /// <summary>Raised after the ordered set of sort descriptors changes.</summary>
    public event EventHandler? SortChanged;

    /// <summary>The columns, in display order. This is the control's XAML content.</summary>
    [Content]
    public AvaloniaList<DataGridColumn> Columns { get; } = [];

    /// <summary>
    /// The rows. If the collection raises <see cref="INotifyCollectionChanged"/> the grid follows it.
    /// </summary>
    public IEnumerable? ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    /// <summary>The selected row's item, or the first of them when several are selected.</summary>
    public object? SelectedItem
    {
        get => GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    /// <summary>Every selected row's item. Empty until the template has been applied.</summary>
    public IList SelectedItems => _rows?.SelectedItems ?? Array.Empty<object>();

    /// <summary>How rows respond to selection input. Defaults to <see cref="DataGridSelectionMode.Single"/>.</summary>
    public DataGridSelectionMode SelectionMode
    {
        get => GetValue(SelectionModeProperty);
        set => SetValue(SelectionModeProperty, value);
    }

    /// <summary>Row density. Rows are raised to the 44px touch floor on touch whatever this says.</summary>
    public ControlSize Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Tints every other row.</summary>
    public bool IsStriped
    {
        get => GetValue(IsStripedProperty);
        set => SetValue(IsStripedProperty, value);
    }

    /// <summary>Which separators are drawn. Defaults to <see cref="DataGridLines.Horizontal"/>.</summary>
    public DataGridLines GridLines
    {
        get => GetValue(GridLinesProperty);
        set => SetValue(GridLinesProperty, value);
    }

    /// <summary>Whether the header row is shown.</summary>
    public bool ShowHeader
    {
        get => GetValue(ShowHeaderProperty);
        set => SetValue(ShowHeaderProperty, value);
    }

    /// <summary>Whether pressing a header sorts by it. A column can opt out with <see cref="DataGridColumn.IsSortable"/>.</summary>
    public bool CanUserSort
    {
        get => GetValue(CanUserSortProperty);
        set => SetValue(CanUserSortProperty, value);
    }

    /// <summary>
    /// Whether Ctrl/Command plus a header press adds that column to the current sort. Programmatic
    /// multi-sort through <see cref="Sort(DataGridColumn?, DataGridSortDirection, bool)"/> and
    /// <see cref="ApplySorts"/> remains available when this is false.
    /// </summary>
    public bool CanUserMultiSort
    {
        get => GetValue(CanUserMultiSortProperty);
        set => SetValue(CanUserMultiSortProperty, value);
    }

    /// <summary>Whether columns can be resized by dragging the edge of their header.</summary>
    public bool CanUserResizeColumns
    {
        get => GetValue(CanUserResizeColumnsProperty);
        set => SetValue(CanUserResizeColumnsProperty, value);
    }

    /// <summary>
    /// Quick search. A row is kept when every whitespace-separated term appears, ignoring case, in
    /// the text of at least one searchable column.
    /// </summary>
    public string? FilterText
    {
        get => GetValue(FilterTextProperty);
        set => SetValue(FilterTextProperty, value);
    }

    /// <summary>A predicate applied before <see cref="FilterText"/>. Call <see cref="Refresh"/> if what it closes over changes.</summary>
    public Func<object, bool>? Filter
    {
        get => GetValue(FilterProperty);
        set => SetValue(FilterProperty, value);
    }

    /// <summary>Rows per page. Zero, the default, turns paging off and shows every row.</summary>
    public int PageSize
    {
        get => GetValue(PageSizeProperty);
        set => SetValue(PageSizeProperty, value);
    }

    /// <summary>The zero-based page being shown. Clamped to the last page.</summary>
    public int PageIndex
    {
        get => GetValue(PageIndexProperty);
        set => SetValue(PageIndexProperty, value);
    }

    /// <summary>Covers the rows with a scrim and a progress ring, and stops them taking input.</summary>
    public bool IsLoading
    {
        get => GetValue(IsLoadingProperty);
        set => SetValue(IsLoadingProperty, value);
    }

    /// <summary>Shown in place of the rows when there are none, including when a filter matches nothing.</summary>
    public object? EmptyContent
    {
        get => GetValue(EmptyContentProperty);
        set => SetValue(EmptyContentProperty, value);
    }

    /// <summary>The number of pages. One when paging is off.</summary>
    public int PageCount
    {
        get => _pageCount;
        private set => SetAndRaise(PageCountProperty, ref _pageCount, value);
    }

    /// <summary>The number of rows after filtering, across every page.</summary>
    public int ItemCount
    {
        get => _itemCount;
        private set => SetAndRaise(ItemCountProperty, ref _itemCount, value);
    }

    /// <summary>The range on the current page, as the footer words it: <c>11–20 of 42</c>.</summary>
    public string PageSummary
    {
        get => _pageSummary;
        private set => SetAndRaise(PageSummaryProperty, ref _pageSummary, value);
    }

    /// <summary>The rows currently shown: filtered, sorted, and cut to the current page.</summary>
    public IReadOnlyList<object> View => _view;

    /// <summary>The column the rows are sorted by, if any.</summary>
    public DataGridColumn? SortColumn => _sortColumn;

    /// <summary>The direction of the current sort.</summary>
    public DataGridSortDirection SortDirection => _sortColumn?.SortDirection ?? DataGridSortDirection.None;

    /// <summary>The active sorts in priority order. The first descriptor is applied first.</summary>
    public IReadOnlyList<DataGridSortDescriptor> SortDescriptions => _sortDescriptions;

    internal bool IsTouch => _adaptive.IsTouch;

    /// <summary>Sorts by a column. <see cref="DataGridSortDirection.None"/> restores the source order.</summary>
    public void Sort(DataGridColumn? column, DataGridSortDirection direction = DataGridSortDirection.Ascending, bool append = false)
    {
        if (!append)
        {
            foreach (var other in Columns) other.SortDirection = DataGridSortDirection.None;
            _sortDescriptions.Clear();
        }

        if (column is not null)
        {
            _sortDescriptions.RemoveAll(sort => ReferenceEquals(sort.Column, column));
            column.SortDirection = direction;

            if (direction != DataGridSortDirection.None)
            {
                _sortDescriptions.Add(new DataGridSortDescriptor(column, direction));
            }
        }

        _sortColumn = _sortDescriptions.LastOrDefault()?.Column;
        SetCurrentValue(PageIndexProperty, 0);
        Refresh();
        SortChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Replaces the active sorts with the supplied descriptors, in priority order.</summary>
    public void ApplySorts(IEnumerable<DataGridSortDescriptor> sorts)
    {
        ArgumentNullException.ThrowIfNull(sorts);
        var requested = sorts
            .Where(sort => Columns.Contains(sort.Column) && sort.Direction != DataGridSortDirection.None)
            .GroupBy(sort => sort.Column)
            .Select(group => group.Last())
            .ToList();

        foreach (var column in Columns) column.SortDirection = DataGridSortDirection.None;
        _sortDescriptions.Clear();

        foreach (var sort in requested)
        {
            sort.Column.SortDirection = sort.Direction;
            _sortDescriptions.Add(sort);
        }

        _sortColumn = _sortDescriptions.LastOrDefault()?.Column;
        SetCurrentValue(PageIndexProperty, 0);
        Refresh();
        SortChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Restores the source order.</summary>
    public void ClearSort() => Sort(null);

    /// <summary>Goes to the next page, if there is one.</summary>
    public void NextPage() => SetCurrentValue(PageIndexProperty, Math.Min(PageIndex + 1, PageCount - 1));

    /// <summary>Goes to the previous page, if there is one.</summary>
    public void PreviousPage() => SetCurrentValue(PageIndexProperty, Math.Max(PageIndex - 1, 0));

    /// <summary>Scrolls a row on the current page into view.</summary>
    public void ScrollIntoView(object item) => _rows?.ScrollIntoView(item);

    /// <summary>
    /// Rebuilds the view from the source: filter, then sort, then page. Runs on its own whenever a
    /// property it depends on changes or the source raises a collection change.
    /// </summary>
    public void Refresh()
    {
        if (RequestRemotePage()) return;
        if (_refreshing)
        {
            return;
        }

        _refreshing = true;

        try
        {
            ObserveDataItems();
            var kept = _rows?.SelectedItems?.Cast<object>().ToList() ?? [];

            if (kept.Count == 0 && SelectedItem is { } pending)
            {
                kept.Add(pending);
            }

            var rows = DataSource is not null ? (_serverPage?.Items.ToList() ?? []) : GroupRows(BuildRows());
            _filteredRows = rows;
            ItemCount = DataSource is not null ? _serverPage?.TotalCount ?? -1 : rows.Count;

            var size = PageSize;
            PageCount = size > 0 ? Math.Max(1, (int)Math.Ceiling((DataSource is not null ? _serverPage?.TotalCount ?? ((PageIndex + (_serverPage?.HasNextPage == true ? 2 : 1)) * size) : rows.Count) / (double)size)) : 1;
            var page = Math.Clamp(PageIndex, 0, PageCount - 1);
            SetCurrentValue(PageIndexProperty, page);

            var first = size > 0 ? page * size : 0;
            _view = DataSource is not null ? rows : size > 0 ? rows.Skip(first).Take(size).ToList() : rows;
            UpdateGroupBoundaries();
            ReconcileFeatures();
            PageSummary = rows.Count == 0
                ? "0 of 0"
                : $"{first + 1}–{first + _view.Count} of {rows.Count}";

            if (_rows is not null)
            {
                _rows.ItemsSource = _view;
                RestoreSelection(kept);
                RestoreKeySelection();
            }

            if (DataSource is not null) PageSummary = $"{first + (rows.Count > 0 ? 1 : 0)}–{first + rows.Count} of {(_serverPage?.TotalCount is { } count ? count.ToString() : "many")}";
            if (_previous is not null) _previous.IsEnabled = page > 0;
            if (_next is not null) _next.IsEnabled = page < PageCount - 1;

            UpdateSummaries();
            UpdatePseudoClasses();
            NotifyFeatureState();
        }
        finally
        {
            _refreshing = false;
        }
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        ApplyFeatureTemplate(e);

        if (_rows is not null)
        {
            _rows.SelectionChanged -= OnRowsSelectionChanged;
            _rows.DoubleTapped -= OnRowsDoubleTapped;
            _rows.KeyDown -= OnRowsKeyDown;
        }

        if (_previous is not null) _previous.Click -= OnPreviousClick;
        if (_next is not null) _next.Click -= OnNextClick;

        _rows = e.NameScope.Find<DataGridRowsPresenter>("PART_Rows");
        _previous = e.NameScope.Find<Avalonia.Controls.Button>("PART_PreviousPage");
        _next = e.NameScope.Find<Avalonia.Controls.Button>("PART_NextPage");

        if (_rows is not null)
        {
            _rows.Owner = this;
            _rows.SelectionChanged += OnRowsSelectionChanged;
            _rows.DoubleTapped += OnRowsDoubleTapped;
            _rows.KeyDown += OnRowsKeyDown;
        }

        if (_previous is not null) _previous.Click += OnPreviousClick;
        if (_next is not null) _next.Click += OnNextClick;

        ApplySelectionMode();
        Refresh();
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        // Column widths are settled here, before the header and the rows are measured, so both lay
        // out against the same numbers in the same pass.
        var border = BorderThickness;

        if (LayoutColumns(availableSize.Width - border.Left - border.Right))
        {
            foreach (var panel in _panels)
            {
                panel.InvalidateMeasure();
            }
        }

        return base.MeasureOverride(availableSize);
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _adaptive.Attach();
        Observe(ItemsSource);
        ObserveHeaderGroups();
        ObserveDataDescriptors();
        Refresh();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _adaptive.Detach();
        _loadCancellation?.Cancel(); _saveCancellation?.Cancel(); ++_loadVersion; _requestedQuery = null;

        // The source usually outlives the grid. Holding its event while detached would keep the
        // grid alive for as long as the collection is.
        Observe(null);
        DetachFeatures();
        StopObservingDataDescriptors();
        StopObservingDataItems();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        UpdateDepth(change);

        if (change.Property == ShowGroupFootersProperty || change.Property == GroupHeaderTemplateProperty ||
            change.Property == GroupFooterTemplateProperty || change.Property == SummaryTemplateProperty)
            NotifyFeatureState();
        if (change.Property == RowDetailsTemplateProperty || change.Property == CanUserEditProperty)
        {
            if (change.Property == CanUserEditProperty && !CanUserEdit) CancelEdit();
            NotifyFeatureState();
        }

        if (AdaptiveWatcher.IsAdaptiveProperty(change.Property))
        {
            _adaptive.Refresh();
        }

        if (change.Property == UseExternalSortingProperty || change.Property == UseExternalFilteringProperty || change.Property == ItemsSourceProperty)
        {
            Observe(ItemsSource);
            Refresh();
        }
        else if (change.Property == FilterTextProperty || change.Property == FilterProperty ||
                 change.Property == PageSizeProperty)
        {
            SetCurrentValue(PageIndexProperty, 0);
            Refresh();
        }
        else if (change.Property == PageIndexProperty)
        {
            Refresh();
        }
        else if (change.Property == SelectedItemProperty)
        {
            if (!_refreshing && _rows is not null && !ReferenceEquals(_rows.SelectedItem, SelectedItem))
            {
                _rows.SelectedItem = SelectedItem;
            }
        }
        else if (change.Property == SelectionModeProperty)
        {
            ApplySelectionMode();
            UpdateSummaries();
            NotifyFeatureState();
        }
        else if (change.Property == RowHeightSelectorProperty || change.Property == SizeProperty || change.Property == IsStripedProperty ||
                 change.Property == GridLinesProperty || change.Property == CanUserSortProperty ||
                 change.Property == CanUserMultiSortProperty ||
                 change.Property == CanUserResizeColumnsProperty)
        {
            SyncVisuals();
        }
        else if (change.Property == IsLoadingProperty || change.Property == ShowHeaderProperty)
        {
            UpdatePseudoClasses();
        }
    }

    internal void Register(DataGridCellsPanel panel) => _panels.Add(panel);

    internal void Unregister(DataGridCellsPanel panel) => _panels.Remove(panel);

    /// <summary>Cycles a column through ascending, descending and unsorted, as a header press does.</summary>
    internal void ToggleSort(DataGridColumn column, bool append = false)
    {
        if (!CanUserSort || !column.IsSortable)
        {
            return;
        }

        Sort(column, column.SortDirection switch
        {
            DataGridSortDirection.None => DataGridSortDirection.Ascending,
            DataGridSortDirection.Ascending => DataGridSortDirection.Descending,
            _ => DataGridSortDirection.None,
        }, append && CanUserMultiSort);
    }

    /// <summary>A column was added, removed, hidden or changed what it shows.</summary>
    internal void OnColumnsChanged()
    {
        foreach (var panel in _panels.ToList())
        {
            panel.Rebuild();
        }

        InvalidateMeasure();
        Refresh();
    }

    internal void OnColumnFilterChanged()
    {
        SetCurrentValue(PageIndexProperty, 0);
        Refresh();
    }

    /// <summary>Clears global and column filters while preserving sorting and selection.</summary>
    public void ClearFilters()
    {
        SetCurrentValue(FilterTextProperty, null);
        SetCurrentValue(FilterProperty, null);
        foreach (var column in Columns) column.ClearFilter();
    }

    /// <summary>
    /// Resolves every visible column's <see cref="DataGridColumn.ActualWidth"/> for the room on
    /// offer. Fixed columns take their width; the rest share what is left by
    /// <see cref="DataGridColumn.Flex"/>, each inside its own minimum and maximum.
    /// </summary>
    /// <returns>True if any width moved.</returns>
    internal bool LayoutColumns(double available)
    {
        var columns = Columns.Where(c => c.IsVisible).ToList();
        var flexible = new List<DataGridColumn>();
        var widths = new Dictionary<DataGridColumn, double>();
        var remaining = double.IsInfinity(available) || double.IsNaN(available) ? double.NaN : Math.Max(0, available);

        foreach (var column in columns)
        {
            if (double.IsNaN(column.Width))
            {
                flexible.Add(column);
            }
            else
            {
                widths[column] = column.Clamp(column.Width);
                remaining -= widths[column];
            }
        }

        // With no width to share (the grid is being measured unbounded) a flexible column falls
        // back to a fixed guess rather than collapsing to its minimum.
        if (double.IsNaN(remaining))
        {
            foreach (var column in flexible)
            {
                widths[column] = column.Clamp(160);
            }

            flexible.Clear();
        }

        // A column pinned by its minimum or maximum leaves the pool and the rest are shared out
        // again, until a round passes with nobody pinned.
        while (flexible.Count > 0)
        {
            var total = flexible.Sum(c => c.Flex);
            var pinned = flexible.FirstOrDefault(c =>
            {
                var share = Math.Max(0, remaining) * c.Flex / total;
                return Math.Abs(c.Clamp(share) - share) > 0.01;
            });

            if (pinned is null)
            {
                foreach (var column in flexible)
                {
                    widths[column] = Math.Max(0, remaining) * column.Flex / total;
                }

                break;
            }

            widths[pinned] = pinned.Clamp(Math.Max(0, remaining) * pinned.Flex / total);
            remaining -= widths[pinned];
            flexible.Remove(pinned);
        }

        var changed = false;

        foreach (var column in columns)
        {
            var width = Math.Round(widths[column]);

            if (Math.Abs(column.ActualWidth - width) > 0.01)
            {
                column.ActualWidth = width;
                changed = true;
            }
        }

        return changed;
    }

    private List<object> BuildRows()
    {
        IEnumerable<object> query = ItemsSource?.OfType<object>() ?? [];

        if (!UseExternalFiltering && Filter is { } filter)
        {
            query = query.Where(filter);
        }

        if (!UseExternalFiltering && !string.IsNullOrWhiteSpace(FilterText))
        {
            var terms = FilterText.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            var searchable = Columns.Where(c => c.IsSearchable && c.IsVisible).ToList();

            query = query.Where(item =>
            {
                var cells = searchable.Select(c => c.GetCellText(item)).ToList();
                return terms.All(term => cells.Any(text => text.Contains(term, StringComparison.CurrentCultureIgnoreCase)));
            });
        }

        foreach (var column in Columns.Where(c => !UseExternalFiltering && (c.Filter is not null || c.FilterCriteria is not null || !string.IsNullOrWhiteSpace(c.FilterText))))
        {
            var predicate = column.Filter;
            var text = column.FilterText;
            query = query.Where(item => (column.FilterCriteria?.Matches(column.GetCellValue(item)) ?? true) && (predicate is null || predicate(column.GetCellValue(item))) &&
                (string.IsNullOrWhiteSpace(text) || column.GetCellText(item).Contains(text, StringComparison.CurrentCultureIgnoreCase)));
        }
        var rows = query.ToList();

        if (_sortDescriptions.Count > 0 && !UseExternalSorting)
        {
            IOrderedEnumerable<object>? ordered = null;

            foreach (var descriptor in _sortDescriptions.Where(sort => Columns.Contains(sort.Column)))
            {
                var column = descriptor.Column;
                var comparer = column.Comparer ?? DataGridColumn.DefaultComparer;
                var key = Comparer<object?>.Create(comparer.Compare);
                Func<object, object?> selector = column.GetCellValue;

                ordered = ordered is null
                    ? descriptor.Direction == DataGridSortDirection.Ascending
                        ? rows.OrderBy(selector, key)
                        : rows.OrderByDescending(selector, key)
                    : descriptor.Direction == DataGridSortDirection.Ascending
                        ? ordered.ThenBy(selector, key)
                        : ordered.ThenByDescending(selector, key);
            }

            if (ordered is not null) rows = ordered.ToList();
        }

        foreach (var column in Columns)
        {
            column.ReleaseProbe();
        }

        return rows;
    }

    private void RestoreSelection(List<object> kept)
    {
        if (_rows is null || SelectionMode == DataGridSelectionMode.None)
        {
            SetCurrentValue(SelectedItemProperty, null);
            return;
        }

        var present = kept.Where(_view.Contains).ToList();

        if (SelectionMode == DataGridSelectionMode.Single)
        {
            _rows.SelectedItem = present.FirstOrDefault();
        }
        else if (_rows.SelectedItems is { } selected)
        {
            foreach (var item in present)
            {
                selected.Add(item);
            }
        }

        SetCurrentValue(SelectedItemProperty, _rows.SelectedItem);
    }

    private void ApplySelectionMode()
    {
        if (_rows is null)
        {
            return;
        }

        _rows.SelectionMode = SelectionMode switch
        {
            DataGridSelectionMode.Multiple => Avalonia.Controls.SelectionMode.Multiple,
            DataGridSelectionMode.Toggle => Avalonia.Controls.SelectionMode.Multiple | Avalonia.Controls.SelectionMode.Toggle,
            _ => Avalonia.Controls.SelectionMode.Single,
        };

        if (SelectionMode == DataGridSelectionMode.None)
        {
            _rows.SelectedItem = null;
            SetCurrentValue(SelectedItemProperty, null);
        }
    }

    private void Observe(IEnumerable? source)
    {
        if (_observed is not null)
        {
            _observed.CollectionChanged -= OnSourceCollectionChanged;
        }

        _observed = this.IsAttachedToVisualTree() ? source as INotifyCollectionChanged : null;

        if (_observed is not null)
        {
            _observed.CollectionChanged += OnSourceCollectionChanged;
        }
    }

    private void OnSourceCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) => Refresh();

    private void OnColumnsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        foreach (var column in e.OldItems?.OfType<DataGridColumn>() ?? [])
        {
            column.Owner = null;
        }

        foreach (var column in Columns)
        {
            column.Owner = this;
        }

        var removedSort = _sortDescriptions.RemoveAll(sort => !Columns.Contains(sort.Column)) > 0;
        _sortColumn = _sortDescriptions.LastOrDefault()?.Column;

        if (removedSort)
        {
            SortChanged?.Invoke(this, EventArgs.Empty);
        }

        OnColumnsChanged();
    }

    private void OnRowsSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_rows is null || _refreshing)
        {
            return;
        }

        // A ListBox has no "nothing can be selected" mode, so None takes the selection back as soon
        // as it is made. Nothing renders in between.
        if (SelectionMode == DataGridSelectionMode.None)
        {
            if (_rows.SelectedItem is not null)
            {
                _rows.SelectedItem = null;
            }

            SetCurrentValue(SelectedItemProperty, null);
            return;
        }

        RememberSelection(e);
        SetCurrentValue(SelectedItemProperty, _rows.SelectedItem);
        SelectionChanged?.Invoke(this, e);
        UpdateSummaries();
        NotifyFeatureState();
    }

    private void OnRowsDoubleTapped(object? sender, TappedEventArgs e)
    {
        if (IsInteractiveSource(e.Source)) return;
        if ((e.Source as Visual)?.FindAncestorOfType<DataGridRow>(includeSelf: true) is { DataContext: { } item })
        {
            RowActivated?.Invoke(this, new DataGridRowEventArgs(item));
        }
    }

    private void OnRowsKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Handled) return;
        if (IsInteractiveSource(e.Source)) return;
        if (e.Key == Key.F2 && _rows?.SelectedItem is { } selected && Columns.FirstOrDefault(c => c.IsVisible && !c.IsReadOnly && c.ValueSetter is not null) is { } column && BeginEdit(selected, column))
        {
            e.Handled = true; return;
        }
        if (e.Key == Key.Enter && _rows?.SelectedItem is { } item)
        {
            RowActivated?.Invoke(this, new DataGridRowEventArgs(item));
            e.Handled = true;
        }
    }

    private void OnPreviousClick(object? sender, RoutedEventArgs e) => PreviousPage();

    private void OnNextClick(object? sender, RoutedEventArgs e) => NextPage();

    /// <summary>Pushes the grid-wide appearance down to the rows and header cells that exist.</summary>
    private void SyncVisuals()
    {
        if (_rows is not null)
        {
            foreach (var container in _rows.GetRealizedContainers())
            {
                (container as DataGridRow)?.Sync(this, _rows.IndexFromContainer(container));
            }
        }

        foreach (var panel in _panels)
        {
            panel.Sync();
        }
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":empty", _view.Count == 0);
        PseudoClasses.Set(":loading", IsLoading);
        PseudoClasses.Set(":paged", PageSize > 0);
        PseudoClasses.Set(":no-header", !ShowHeader);
    }
}

/// <summary>One column of a <see cref="DataGrid"/>: where a cell's value comes from and how it is shown.</summary>
/// <remarks>
/// A column is not a control. It describes cells, and the grid builds them. The value comes from
/// <see cref="Binding"/> in XAML or <see cref="ValueSelector"/> in code; sorting and quick search
/// use that same value, so a column with a <see cref="CellTemplate"/> still sorts if it has one.
/// </remarks>
public partial class DataGridColumn : AvaloniaObject
{
    /// <summary>Defines the <see cref="Header"/> property.</summary>
    public static readonly StyledProperty<object?> HeaderProperty =
        AvaloniaProperty.Register<DataGridColumn, object?>(nameof(Header));

    /// <summary>Defines the <see cref="Width"/> property.</summary>
    public static readonly StyledProperty<double> WidthProperty =
        AvaloniaProperty.Register<DataGridColumn, double>(nameof(Width), double.NaN);

    /// <summary>Defines the <see cref="Flex"/> property.</summary>
    public static readonly StyledProperty<double> FlexProperty =
        AvaloniaProperty.Register<DataGridColumn, double>(nameof(Flex), 1d, coerce: (_, v) => Math.Max(0.01, v));

    /// <summary>Defines the <see cref="MinWidth"/> property.</summary>
    public static readonly StyledProperty<double> MinWidthProperty =
        AvaloniaProperty.Register<DataGridColumn, double>(nameof(MinWidth), 64d, coerce: (_, v) => Math.Max(24, v));

    /// <summary>Defines the <see cref="MaxWidth"/> property.</summary>
    public static readonly StyledProperty<double> MaxWidthProperty =
        AvaloniaProperty.Register<DataGridColumn, double>(nameof(MaxWidth), double.PositiveInfinity);

    /// <summary>Defines the <see cref="Alignment"/> property.</summary>
    public static readonly StyledProperty<HorizontalAlignment> AlignmentProperty =
        AvaloniaProperty.Register<DataGridColumn, HorizontalAlignment>(nameof(Alignment), HorizontalAlignment.Left);

    /// <summary>Defines the <see cref="Format"/> property.</summary>
    public static readonly StyledProperty<string?> FormatProperty =
        AvaloniaProperty.Register<DataGridColumn, string?>(nameof(Format));

    /// <summary>Defines the <see cref="CellTemplate"/> property.</summary>
    public static readonly StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> CellTemplateProperty =
        AvaloniaProperty.Register<DataGridColumn, Avalonia.Controls.Templates.IDataTemplate?>(nameof(CellTemplate));

    /// <summary>Defines the <see cref="IsSortable"/> property.</summary>
    public static readonly StyledProperty<bool> IsSortableProperty =
        AvaloniaProperty.Register<DataGridColumn, bool>(nameof(IsSortable), true);

    /// <summary>Defines the <see cref="IsResizable"/> property.</summary>
    public static readonly StyledProperty<bool> IsResizableProperty =
        AvaloniaProperty.Register<DataGridColumn, bool>(nameof(IsResizable), true);

    /// <summary>Defines the <see cref="IsSearchable"/> property.</summary>
    public static readonly StyledProperty<bool> IsSearchableProperty =
        AvaloniaProperty.Register<DataGridColumn, bool>(nameof(IsSearchable), true);

    /// <summary>Defines the <see cref="IsVisible"/> property.</summary>
    public static readonly StyledProperty<bool> IsVisibleProperty =
        AvaloniaProperty.Register<DataGridColumn, bool>(nameof(IsVisible), true);

    /// <summary>Defines the <see cref="ActualWidth"/> property.</summary>
    public static readonly DirectProperty<DataGridColumn, double> ActualWidthProperty =
        AvaloniaProperty.RegisterDirect<DataGridColumn, double>(nameof(ActualWidth), o => o.ActualWidth);

    /// <summary>Defines the <see cref="SortDirection"/> property.</summary>
    public static readonly DirectProperty<DataGridColumn, DataGridSortDirection> SortDirectionProperty =
        AvaloniaProperty.RegisterDirect<DataGridColumn, DataGridSortDirection>(nameof(SortDirection), o => o.SortDirection);

    private Avalonia.Data.IBinding? _binding;
    /// <summary>Defines a column-specific substring filter.</summary>
    public static readonly StyledProperty<string?> FilterTextProperty = AvaloniaProperty.Register<DataGridColumn, string?>(nameof(FilterText));
    /// <summary>Defines a predicate receiving the cell value.</summary>
    public static readonly StyledProperty<Func<object?, bool>?> FilterProperty = AvaloniaProperty.Register<DataGridColumn, Func<object?, bool>?>(nameof(Filter));
    /// <summary>Case-insensitive substring filter on formatted cells, including hidden columns.</summary>
    public string? FilterText { get => GetValue(FilterTextProperty); set => SetValue(FilterTextProperty, value); }
    /// <summary>Cell-value predicate combined with all other filters. Call grid.Refresh when captured state changes.</summary>
    public Func<object?, bool>? Filter { get => GetValue(FilterProperty); set => SetValue(FilterProperty, value); }
    /// <summary>Clears this column's filters while preserving bindings.</summary>
    public void ClearFilter() { SetCurrentValue(FilterTextProperty, null); SetCurrentValue(FilterProperty, null); SetCurrentValue(FilterCriteriaProperty, null); }
    private Func<object, object?>? _valueSelector;
    private ValueProbe? _probe;
    private double _actualWidth;
    private DataGridSortDirection _sortDirection;

    /// <summary>What the header shows. Usually a string.</summary>
    public object? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>
    /// The binding, against a row's item, that produces the cell's value. Inside a
    /// <see cref="DataGrid"/> it is compiled against the item type of <c>ItemsSource</c>.
    /// </summary>
    [Avalonia.Data.AssignBinding]
    [InheritDataTypeFromItems(nameof(DataGrid.ItemsSource), AncestorType = typeof(DataGrid))]
    public Avalonia.Data.IBinding? Binding
    {
        get => _binding;
        set
        {
            _binding = value;
            _probe = null;
            Owner?.OnColumnsChanged();
        }
    }

    /// <summary>The code-side alternative to <see cref="Binding"/>. Takes precedence when both are set.</summary>
    public Func<object, object?>? ValueSelector
    {
        get => _valueSelector;
        set
        {
            _valueSelector = value;
            Owner?.OnColumnsChanged();
        }
    }

    /// <summary>Orders this column's values. Null uses natural ordering, with text compared ignoring case.</summary>
    public IComparer? Comparer { get; set; }

    /// <summary>A fixed width in pixels. <see cref="double.NaN"/>, the default, shares leftover room by <see cref="Flex"/>.</summary>
    public double Width
    {
        get => GetValue(WidthProperty);
        set => SetValue(WidthProperty, value);
    }

    /// <summary>This column's share of the leftover width, relative to the other flexible columns.</summary>
    public double Flex
    {
        get => GetValue(FlexProperty);
        set => SetValue(FlexProperty, value);
    }

    /// <summary>The narrowest the column gets, by layout or by dragging.</summary>
    public double MinWidth
    {
        get => GetValue(MinWidthProperty);
        set => SetValue(MinWidthProperty, value);
    }

    /// <summary>The widest the column gets.</summary>
    public double MaxWidth
    {
        get => GetValue(MaxWidthProperty);
        set => SetValue(MaxWidthProperty, value);
    }

    /// <summary>Alignment of the header and the cells. Numbers read best on the right.</summary>
    public HorizontalAlignment Alignment
    {
        get => GetValue(AlignmentProperty);
        set => SetValue(AlignmentProperty, value);
    }

    /// <summary>
    /// How the value becomes text: a format specifier such as <c>C2</c> or <c>d MMM yyyy</c>, or a
    /// composite string such as <c>{0:N0} units</c>.
    /// </summary>
    public string? Format
    {
        get => GetValue(FormatProperty);
        set => SetValue(FormatProperty, value);
    }

    /// <summary>Builds the cell from the row's item, in place of text.</summary>
    [InheritDataTypeFromItems(nameof(DataGrid.ItemsSource), AncestorType = typeof(DataGrid))]
    public Avalonia.Controls.Templates.IDataTemplate? CellTemplate
    {
        get => GetValue(CellTemplateProperty);
        set => SetValue(CellTemplateProperty, value);
    }

    /// <summary>Whether pressing the header sorts by this column.</summary>
    public bool IsSortable
    {
        get => GetValue(IsSortableProperty);
        set => SetValue(IsSortableProperty, value);
    }

    /// <summary>Whether the column can be resized by dragging its header's edge.</summary>
    public bool IsResizable
    {
        get => GetValue(IsResizableProperty);
        set => SetValue(IsResizableProperty, value);
    }

    /// <summary>Whether <see cref="DataGrid.FilterText"/> looks in this column.</summary>
    public bool IsSearchable
    {
        get => GetValue(IsSearchableProperty);
        set => SetValue(IsSearchableProperty, value);
    }

    /// <summary>Whether the column is shown.</summary>
    public bool IsVisible
    {
        get => GetValue(IsVisibleProperty);
        set => SetValue(IsVisibleProperty, value);
    }

    /// <summary>The width the grid settled on.</summary>
    public double ActualWidth
    {
        get => _actualWidth;
        internal set => SetAndRaise(ActualWidthProperty, ref _actualWidth, value);
    }

    /// <summary>How the grid is sorted by this column. Set through <see cref="DataGrid.Sort"/>.</summary>
    public DataGridSortDirection SortDirection
    {
        get => _sortDirection;
        internal set => SetAndRaise(SortDirectionProperty, ref _sortDirection, value);
    }

    internal static IComparer DefaultComparer { get; } = Comparer<object?>.Create(CompareValues);

    internal DataGrid? Owner { get; set; }

    /// <summary>The value this column shows for an item: what sorting compares.</summary>
    public object? GetCellValue(object item)
    {
        if (_valueSelector is not null)
        {
            return _valueSelector(item);
        }

        if (_binding is null)
        {
            return null;
        }

        // The binding is evaluated by pointing one off-tree element at each item in turn. That
        // keeps compiled bindings compiled: nothing here reflects over the item.
        if (_probe is null)
        {
            _probe = new ValueProbe();
            _probe.Bind(ValueProbe.ValueProperty, _binding);
        }

        _probe.DataContext = item;
        return _probe.Value;
    }

    /// <summary>The text this column shows for an item: what quick search looks in.</summary>
    public string GetCellText(object item) => FormatValue(GetCellValue(item));

    /// <summary>Turns a value into the cell's text, through <see cref="Format"/>.</summary>
    public string FormatValue(object? value)
    {
        if (value is null)
        {
            return string.Empty;
        }

        var format = Format;

        if (string.IsNullOrEmpty(format))
        {
            return Convert.ToString(value, CultureInfo.CurrentCulture) ?? string.Empty;
        }

        return string.Format(CultureInfo.CurrentCulture, format.Contains('{') ? format : "{0:" + format + "}", value);
    }

    internal double Clamp(double width) => Math.Min(Math.Max(width, MinWidth), Math.Max(MinWidth, MaxWidth));

    /// <summary>Lets go of the last item evaluated, so a removed row is not kept alive by its column.</summary>
    internal void ReleaseProbe()
    {
        if (_probe is not null)
        {
            _probe.DataContext = null;
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == FilterProperty || change.Property == FilterTextProperty || change.Property == FilterCriteriaProperty)
        {
            Owner?.OnColumnFilterChanged();
        }
        else if (change.Property == WidthProperty || change.Property == FlexProperty ||
            change.Property == MinWidthProperty || change.Property == MaxWidthProperty)
        {
            Owner?.InvalidateMeasure();
        }
        else if (change.Property != ActualWidthProperty && change.Property != SortDirectionProperty)
        {
            Owner?.OnColumnsChanged();
            if (change.Property == FrozenPositionProperty || change.Property == IsVisibleProperty)
                Owner?.NotifyColumnStateChanged();
        }
    }

    private static int CompareValues(object? left, object? right)
    {
        if (left is null || right is null)
        {
            return left is null ? (right is null ? 0 : -1) : 1;
        }

        if (left is string a && right is string b)
        {
            return string.Compare(a, b, StringComparison.CurrentCultureIgnoreCase);
        }

        if (left is IComparable comparable && left.GetType() == right.GetType())
        {
            return comparable.CompareTo(right);
        }

        return string.Compare(
            Convert.ToString(left, CultureInfo.CurrentCulture),
            Convert.ToString(right, CultureInfo.CurrentCulture),
            StringComparison.CurrentCultureIgnoreCase);
    }

    private sealed class ValueProbe : StyledElement
    {
        public static readonly StyledProperty<object?> ValueProperty =
            AvaloniaProperty.Register<ValueProbe, object?>(nameof(Value));

        public object? Value => GetValue(ValueProperty);
    }
}

/// <summary>The list that holds a <see cref="DataGrid"/>'s rows.</summary>
public class DataGridRowsPresenter : ListBox
{
    internal DataGrid? Owner { get; set; }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(DataGridRowsPresenter);

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) =>
        new DataGridRow();

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey) =>
        NeedsContainer<DataGridRow>(item, out recycleKey);

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        (container as DataGridRow)?.Sync(Owner, index);
    }

    /// <inheritdoc />
    protected override void ContainerIndexChangedOverride(Control container, int oldIndex, int newIndex)
    {
        base.ContainerIndexChangedOverride(container, oldIndex, newIndex);
        (container as DataGridRow)?.Sync(Owner, newIndex);
    }
}

/// <summary>One row of a <see cref="DataGrid"/>.</summary>
[PseudoClasses(":alt", ":lines", ":small", ":large", ":touch")]
public class DataGridRow : ListBoxItem
{
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(DataGridRow);

    internal void Sync(DataGrid? grid, int index)
    {
        var height = DataContext is { } item ? grid?.RowHeightSelector?.Invoke(item) ?? double.NaN : double.NaN;
        SetCurrentValue(HeightProperty, double.IsFinite(height) && height > 0 ? height : double.NaN);
        PseudoClasses.Set(":alt", grid is { IsStriped: true } && index % 2 == 1);
        PseudoClasses.Set(":lines", grid is { GridLines: not DataGridLines.None });
        PseudoClasses.Set(":small", grid?.Size == ControlSize.Small);
        PseudoClasses.Set(":large", grid?.Size == ControlSize.Large);
        PseudoClasses.Set(":touch", grid?.IsTouch == true);
    }
}

/// <summary>
/// Lays one child out per visible column, at the widths the owning <see cref="DataGrid"/> settled
/// on. The header and every row share it, which is what keeps them aligned.
/// </summary>
public abstract class DataGridCellsPanel : Panel
{
    private readonly List<DataGridColumn> _columns = [];

    /// <summary>The grid this panel belongs to, while it is in one.</summary>
    protected DataGrid? Owner { get; private set; }

    /// <summary>Builds the child for a column.</summary>
    protected abstract Control CreateCell(DataGridColumn column);

    /// <summary>Pushes grid-wide appearance to one child.</summary>
    protected abstract void SyncCell(Control cell, DataGrid grid, bool divided);

    internal virtual void Rebuild()
    {
        Children.Clear();
        _columns.Clear();

        if (Owner is null)
        {
            return;
        }

        foreach (var column in Owner.Columns.Where(c => c.IsVisible).OrderBy(c => c.FrozenPosition switch { DataGridFrozenPosition.Left => 0, DataGridFrozenPosition.Right => 2, _ => 1 }))
        {
            _columns.Add(column);
            Children.Add(CreateCell(column));
        }

        Sync();
        InvalidateMeasure();
    }

    internal virtual void Sync()
    {
        if (Owner is null)
        {
            return;
        }

        for (var i = 0; i < Children.Count; i++)
        {
            SyncCell(Children[i], Owner, Owner.GridLines == DataGridLines.All && i < Children.Count - 1);
        }
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        Owner = this.FindAncestorOfType<DataGrid>();
        Owner?.Register(this);
        Rebuild();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        Owner?.Unregister(this);
        Owner = null;
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        double width = 0, height = 0;

        for (var i = 0; i < Children.Count; i++)
        {
            Children[i].Measure(new Size(_columns[i].ActualWidth, availableSize.Height));
            width += _columns[i].ActualWidth;
            height = Math.Max(height, Children[i].DesiredSize.Height);
        }

        return new Size(width, height);
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var slots = GetColumnSlots(finalSize.Width, finalSize.Height);
        for (var i = 0; i < Children.Count; i++)
        {
            ArrangeCell(Children[i], _columns[i], slots[_columns[i]]);
        }
        return finalSize;
    }

    /// <summary>The visible columns in left, scrolling, right display order.</summary>
    protected IReadOnlyList<DataGridColumn> VisibleColumns => _columns;

    /// <summary>Column rectangles in content coordinates, compensating frozen positions for scrolling.</summary>
    protected IReadOnlyDictionary<DataGridColumn, Rect> GetColumnSlots(double width, double height)
    {
        var result = new Dictionary<DataGridColumn, Rect>();
        double normal = 0, left = Owner?.HorizontalOffset ?? 0;
        var right = left + (Owner?.HorizontalViewport ?? width) - _columns.Where(c => c.FrozenPosition == DataGridFrozenPosition.Right).Sum(c => c.ActualWidth);
        foreach (var column in _columns)
        {
            var x = column.FrozenPosition switch { DataGridFrozenPosition.Left => left, DataGridFrozenPosition.Right => right, _ => normal };
            result[column] = new Rect(x, 0, column.ActualWidth, height);
            if (column.FrozenPosition == DataGridFrozenPosition.Left) left += column.ActualWidth;
            if (column.FrozenPosition == DataGridFrozenPosition.Right) right += column.ActualWidth;
            normal += column.ActualWidth;
        }
        return result;
    }

    /// <summary>Arranges and clips a cell to its frozen or scrolling region.</summary>
    protected void ArrangeCell(Control child, DataGridColumn column, Rect rect)
    {
        var offset = Owner?.HorizontalOffset ?? 0;
        var viewport = Owner?.HorizontalViewport ?? Bounds.Width;
        var left = Math.Min(viewport, _columns.Where(c => c.FrozenPosition == DataGridFrozenPosition.Left).Sum(c => c.ActualWidth));
        var right = Math.Min(Math.Max(0, viewport - left), _columns.Where(c => c.FrozenPosition == DataGridFrozenPosition.Right).Sum(c => c.ActualWidth));
        var start = offset + (column.FrozenPosition == DataGridFrozenPosition.Left ? 0 : left);
        var end = offset + viewport - (column.FrozenPosition == DataGridFrozenPosition.None ? right : 0);
        if (column.FrozenPosition == DataGridFrozenPosition.Left) end = offset + left;
        if (column.FrozenPosition == DataGridFrozenPosition.Right) start = offset + viewport - right;
        var clipStart = Math.Clamp(start - rect.X, 0, rect.Width);
        var clipEnd = Math.Clamp(end - rect.X, clipStart, rect.Width);
        child.Clip = new Avalonia.Media.RectangleGeometry(new Rect(clipStart, 0, clipEnd - clipStart, rect.Height));
        child.ZIndex = column.FrozenPosition == DataGridFrozenPosition.None ? 0 : 1;
        child.Arrange(rect);
    }
}

/// <summary>The cells of one <see cref="DataGridRow"/>.</summary>
public sealed class DataGridCellsPresenter : DataGridCellsPanel
{
    /// <inheritdoc />
    protected override Control CreateCell(DataGridColumn column) => new DataGridCell(column);

    /// <inheritdoc />
    protected override void SyncCell(Control cell, DataGrid grid, bool divided) => (cell as DataGridCell)?.Sync(divided);
}

/// <summary>The header cells of a <see cref="DataGrid"/>.</summary>
public sealed partial class DataGridHeadersPresenter : DataGridCellsPanel
{
    /// <inheritdoc />
    protected override Control CreateCell(DataGridColumn column) => new DataGridColumnHeader(column);

    /// <inheritdoc />
    protected override void SyncCell(Control cell, DataGrid grid, bool divided) =>
        (cell as DataGridColumnHeader)?.Sync(grid, divided);
}

/// <summary>One cell of a <see cref="DataGrid"/>.</summary>
[PseudoClasses(":divided")]
public partial class DataGridCell : ContentControl
{
    /// <summary>Defines the <see cref="Value"/> property.</summary>
    public static readonly StyledProperty<object?> ValueProperty =
        AvaloniaProperty.Register<DataGridCell, object?>(nameof(Value));

    private readonly TextBlock? _text;

    /// <summary>Creates a cell that belongs to no column. Exists for the XAML previewer.</summary>
    public DataGridCell()
    {
    }

    internal DataGridCell(DataGridColumn column)
    {
        Column = column;
        HorizontalContentAlignment = column.Alignment;

        Focusable = true;
        if (column.IsRowExpander || column.SelectionControl != DataGridSelectionControl.None)
        {
            Content = new DataGridRowControl(column);
        }
        else if (column.CellTemplate is { } template)
        {
            ContentTemplate = template;
        }
        else
        {
            Content = _text = new TextBlock { TextTrimming = Avalonia.Media.TextTrimming.CharacterEllipsis };
        }

        if (column is { ValueSelector: null, Binding: { } binding })
        {
            this.Bind(ValueProperty, binding);
        }
    }

    /// <summary>The column this cell belongs to.</summary>
    public DataGridColumn? Column { get; }

    /// <summary>The value the column produced for this cell's row.</summary>
    public object? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(DataGridCell);

    internal void Sync(bool divided) => PseudoClasses.Set(":divided", divided);

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == DataContextProperty && Column is { } column)
        {
            if (column.ValueSelector is { } selector)
            {
                Value = DataContext is { } item ? selector(item) : null;
            }

            if (_text is null && Content is not DataGridRowControl && _displayedEdit is null)
            {
                Content = DataContext;
            }
        }
        else if (change.Property == ValueProperty && _text is not null)
        {
            _text.Text = Column?.FormatValue(Value);
        }
        if (change.Property == DataContextProperty) UpdateEditor();
    }
}

/// <summary>The header of one <see cref="DataGridColumn"/>: its caption, sort state and resize grip.</summary>
[TemplatePart("PART_Resize", typeof(Thumb))]
[PseudoClasses(":sortable", ":resizable", ":asc", ":desc", ":divided", ":touch")]
public class DataGridColumnHeader : ContentControl
{
    private Thumb? _grip;
    private bool _pressed;
    private DataGrid? _selectionGrid;
    private CheckBox? _selectAll;
    private bool _updatingSelectAll;

    /// <summary>Creates a header that belongs to no column. Exists for the XAML previewer.</summary>
    public DataGridColumnHeader()
    {
    }

    internal DataGridColumnHeader(DataGridColumn column)
    {
        Column = column;
        Content = column.Header;
        ContentTemplate = column.HeaderTemplate;
        HorizontalContentAlignment = column.Alignment;
    }

    /// <summary>The column this header belongs to.</summary>
    public DataGridColumn? Column { get; }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(DataGridColumnHeader);

    internal void Sync(DataGrid grid, bool divided)
    {
        var sortable = grid.CanUserSort && Column is { IsSortable: true, IsRowExpander: false, SelectionControl: DataGridSelectionControl.None };
        PseudoClasses.Set(":sortable", sortable);
        PseudoClasses.Set(":resizable", grid.CanUserResizeColumns && Column is { IsResizable: true });
        PseudoClasses.Set(":divided", divided);
        PseudoClasses.Set(":touch", grid.IsTouch);
        Focusable = sortable;
        UpdateSortState();
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        if (_grip is not null)
        {
            _grip.DragDelta -= OnGripDragDelta;
        }

        _grip = e.NameScope.Find<Thumb>("PART_Resize");

        if (_grip is not null)
        {
            _grip.DragDelta += OnGripDragDelta;
        }
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        if (Column is not null)
        {
            Column.PropertyChanged += OnColumnPropertyChanged;
        }

        if (Column?.SelectionControl == DataGridSelectionControl.CheckBox)
        {
            _selectionGrid = this.FindAncestorOfType<DataGrid>();
            _selectAll = new CheckBox { IsThreeState = true };
            Avalonia.Automation.AutomationProperties.SetName(_selectAll, "Select all rows on this page");
            _selectAll.PropertyChanged += (_, change) =>
            {
                if (_updatingSelectAll || change.Property != ToggleButton.IsCheckedProperty || _selectionGrid is null) return;
                if (_selectAll.IsChecked == true) _selectionGrid.SelectAllRows(); else _selectionGrid.ClearRowSelection();
            };
            Content = _selectAll;
            ContentTemplate = null;
            if (_selectionGrid is not null) _selectionGrid.FeatureStateChanged += SelectionStateChanged;
            UpdateSelectAll();
        }

        UpdateSortState();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);

        if (Column is not null)
        {
            Column.PropertyChanged -= OnColumnPropertyChanged;
        }
        if (_selectionGrid is not null) _selectionGrid.FeatureStateChanged -= SelectionStateChanged;
        _selectionGrid = null;
    }

    /// <inheritdoc />
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        _pressed = e.GetCurrentPoint(this).Properties.IsLeftButtonPressed;
    }

    /// <inheritdoc />
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (Column is { SelectionControl: not DataGridSelectionControl.None } or { IsRowExpander: true }) { _pressed = false; return; }

        // A press that started on the resize grip never reaches here: the thumb handles it.
        if (_pressed && e.InitialPressMouseButton == MouseButton.Left &&
            new Rect(Bounds.Size).Contains(e.GetPosition(this)))
        {
            ToggleSort((e.KeyModifiers & (KeyModifiers.Control | KeyModifiers.Meta)) != 0);
        }

        _pressed = false;
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e.Key is Key.Enter or Key.Space)
        {
            ToggleSort((e.KeyModifiers & (KeyModifiers.Control | KeyModifiers.Meta)) != 0);
            e.Handled = true;
        }
    }

    private void ToggleSort(bool append)
    {
        if (Column is not null)
        {
            this.FindAncestorOfType<DataGrid>()?.ToggleSort(Column, append);
        }
    }

    private void SelectionStateChanged(object? sender, EventArgs e) => UpdateSelectAll();
    private void UpdateSelectAll()
    {
        if (_selectAll is null || _selectionGrid is null) return;
        _updatingSelectAll = true;
        try
        {
            var count = _selectionGrid.View.Count(_selectionGrid.IsRowSelected);
            _selectAll.IsEnabled = _selectionGrid.View.Count > 0 && _selectionGrid.SelectionMode is DataGridSelectionMode.Multiple or DataGridSelectionMode.Toggle;
            _selectAll.IsChecked = count == 0 ? false : count == _selectionGrid.View.Count ? true : null;
        }
        finally { _updatingSelectAll = false; }
    }

    private void OnGripDragDelta(object? sender, VectorEventArgs e)
    {
        // The grip rides the edge it is moving, so each delta is already relative to the last.
        if (Column is not null)
        {
            Column.Width = Column.Clamp(Column.ActualWidth + e.Vector.X);
        }
    }

    private void OnColumnPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == DataGridColumn.SortDirectionProperty)
        {
            UpdateSortState();
        }
    }

    private void UpdateSortState()
    {
        PseudoClasses.Set(":asc", Column?.SortDirection == DataGridSortDirection.Ascending);
        PseudoClasses.Set(":desc", Column?.SortDirection == DataGridSortDirection.Descending);
    }
}
