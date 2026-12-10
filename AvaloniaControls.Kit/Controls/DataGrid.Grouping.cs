using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls.Templates;
using Avalonia.VisualTree;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A calculation performed on a column's raw values.</summary>
public enum DataGridAggregate
{
    /// <summary>No automatic calculation.</summary>
    None,
    /// <summary>The number of non-null values.</summary>
    Count,
    /// <summary>The sum of finite numeric values; zero for an empty set.</summary>
    Sum,
    /// <summary>The average of finite numeric values; null for an empty set.</summary>
    Average,
    /// <summary>The smallest non-null value using the column comparer.</summary>
    Minimum,
    /// <summary>The largest non-null value using the column comparer.</summary>
    Maximum,
    /// <summary>The result of AggregateCalculator.</summary>
    Custom,
}

/// <summary>The rows included in a table summary.</summary>
public enum DataGridSummaryScope
{
    /// <summary>All rows remaining after filtering, before paging.</summary>
    FilteredRows,
    /// <summary>Only the current page.</summary>
    CurrentPage,
    /// <summary>The selected data rows on the current page.</summary>
    SelectedRows,
}

/// <summary>A level of row grouping. Keys use value equality, including a null key.</summary>
public sealed class DataGridGroupDescriptor : AvaloniaObject
{
    /// <summary>Defines the grouping key callback.</summary>
    public static readonly StyledProperty<Func<object, object?>?> KeySelectorProperty = AvaloniaProperty.Register<DataGridGroupDescriptor, Func<object, object?>?>(nameof(KeySelector));
    /// <summary>Defines the group caption prefix.</summary>
    public static readonly StyledProperty<string?> HeaderProperty = AvaloniaProperty.Register<DataGridGroupDescriptor, string?>(nameof(Header));
    /// <summary>Defines group key ordering.</summary>
    public static readonly StyledProperty<IComparer?> ComparerProperty = AvaloniaProperty.Register<DataGridGroupDescriptor, IComparer?>(nameof(Comparer));
    /// <summary>Defines group ordering direction.</summary>
    public static readonly StyledProperty<DataGridSortDirection> SortDirectionProperty = AvaloniaProperty.Register<DataGridGroupDescriptor, DataGridSortDirection>(nameof(SortDirection));
    /// <summary>Returns a stable key for a row. Null disables this descriptor.</summary>
    public Func<object, object?>? KeySelector { get => GetValue(KeySelectorProperty); set => SetValue(KeySelectorProperty, value); }
    /// <summary>Prefix such as Status or Region.</summary>
    public string? Header { get => GetValue(HeaderProperty); set => SetValue(HeaderProperty, value); }
    /// <summary>Orders group keys, independently of equality; null uses the column default comparer.</summary>
    public IComparer? Comparer { get => GetValue(ComparerProperty); set => SetValue(ComparerProperty, value); }
    /// <summary>None preserves first occurrence in the sorted data; ascending/descending orders group keys.</summary>
    public DataGridSortDirection SortDirection { get => GetValue(SortDirectionProperty); set => SetValue(SortDirectionProperty, value); }
}

/// <summary>A summary row declaration. Calculations use column aggregates unless overridden.</summary>
public sealed class DataGridSummaryRow : AvaloniaObject
{
    /// <summary>Defines the summary caption.</summary>
    public static readonly StyledProperty<string?> HeaderProperty = AvaloniaProperty.Register<DataGridSummaryRow, string?>(nameof(Header), "Total");
    /// <summary>Defines the summary source.</summary>
    public static readonly StyledProperty<DataGridSummaryScope> ScopeProperty = AvaloniaProperty.Register<DataGridSummaryRow, DataGridSummaryScope>(nameof(Scope));
    /// <summary>Defines an optional per-column calculation override.</summary>
    public static readonly StyledProperty<Func<DataGridColumn, IReadOnlyList<object>, object?>?> ValueSelectorProperty = AvaloniaProperty.Register<DataGridSummaryRow, Func<DataGridColumn, IReadOnlyList<object>, object?>?>(nameof(ValueSelector));
    /// <summary>A caption displayed above the aligned aggregate cells.</summary>
    public string? Header { get => GetValue(HeaderProperty); set => SetValue(HeaderProperty, value); }
    /// <summary>FilteredRows, CurrentPage, or SelectedRows.</summary>
    public DataGridSummaryScope Scope { get => GetValue(ScopeProperty); set => SetValue(ScopeProperty, value); }
    /// <summary>Optional override for every column; null uses each column's aggregate.</summary>
    public Func<DataGridColumn, IReadOnlyList<object>, object?>? ValueSelector { get => GetValue(ValueSelectorProperty); set => SetValue(ValueSelectorProperty, value); }
}

/// <summary>A calculated summary exposed to footer templates.</summary>
public sealed class DataGridSummaryContext
{
    internal DataGridSummaryContext(string? header, IReadOnlyList<object> items, IReadOnlyDictionary<DataGridColumn, object?> values)
    { Header = header; Items = items; Values = values; }
    /// <summary>The summary caption.</summary>
    public string? Header { get; }
    /// <summary>The data rows included in this calculation.</summary>
    public IReadOnlyList<object> Items { get; }
    /// <summary>Results keyed by actual column instances, including hidden columns.</summary>
    public IReadOnlyDictionary<DataGridColumn, object?> Values { get; }
    /// <summary>The result for a column, or null when it has no result.</summary>
    public object? GetValue(DataGridColumn column) => Values.GetValueOrDefault(column);
}

/// <summary>A filtered-data row group. Groups span pages; headers repeat on each page.</summary>
public sealed class DataGridRowGroup
{
    internal DataGridRowGroup(object? key, string header, int level, IReadOnlyList<object> items, IReadOnlyList<DataGridRowGroup> groups, DataGridSummaryContext summary)
    { Key = key; Header = header; Level = level; Items = items; Groups = groups; Summary = summary; }
    /// <summary>The grouping key, possibly null.</summary>
    public object? Key { get; }
    /// <summary>The formatted descriptor/key caption.</summary>
    public string Header { get; }
    /// <summary>Zero-based nesting level.</summary>
    public int Level { get; }
    /// <summary>All matching group rows before paging, in display order.</summary>
    public IReadOnlyList<object> Items { get; }
    /// <summary>Nested groups.</summary>
    public IReadOnlyList<DataGridRowGroup> Groups { get; }
    /// <summary>Column aggregates across all matching group rows before paging.</summary>
    public DataGridSummaryContext Summary { get; }
}

public partial class DataGridColumn
{
    /// <summary>Defines the column calculation.</summary>
    public static readonly StyledProperty<DataGridAggregate> AggregateProperty = AvaloniaProperty.Register<DataGridColumn, DataGridAggregate>(nameof(Aggregate));
    /// <summary>Defines a custom aggregate callback.</summary>
    public static readonly StyledProperty<Func<IReadOnlyList<object>, object?>?> AggregateCalculatorProperty = AvaloniaProperty.Register<DataGridColumn, Func<IReadOnlyList<object>, object?>?>(nameof(AggregateCalculator));
    /// <summary>Defines aggregate text formatting.</summary>
    public static readonly StyledProperty<string?> AggregateFormatProperty = AvaloniaProperty.Register<DataGridColumn, string?>(nameof(AggregateFormat));
    /// <summary>Automatic calculation for group footers and table summary rows.</summary>
    public DataGridAggregate Aggregate { get => GetValue(AggregateProperty); set => SetValue(AggregateProperty, value); }
    /// <summary>Receives data rows when Aggregate is Custom; use GetCellValue to read this column.</summary>
    public Func<IReadOnlyList<object>, object?>? AggregateCalculator { get => GetValue(AggregateCalculatorProperty); set => SetValue(AggregateCalculatorProperty, value); }
    /// <summary>Format specifier or composite string. Null uses the ordinary column Format.</summary>
    public string? AggregateFormat { get => GetValue(AggregateFormatProperty); set => SetValue(AggregateFormatProperty, value); }
    /// <summary>Calculates this column over the supplied data rows. Numeric aggregates ignore null, nonnumeric, and nonfinite values.</summary>
    public object? CalculateAggregate(IReadOnlyList<object> items)
    {
        if (Aggregate == DataGridAggregate.None) return null;
        if (Aggregate == DataGridAggregate.Custom) return AggregateCalculator?.Invoke(items);
        var values = items.Select(GetCellValue).Where(value => value is not null).ToArray();
        if (Aggregate == DataGridAggregate.Count) return values.Length;
        if (Aggregate is DataGridAggregate.Minimum or DataGridAggregate.Maximum)
        {
            if (values.Length == 0) return null;
            var comparer = Comparer ?? DefaultComparer;
            var result = values[0];
            foreach (var value in values.Skip(1))
            {
                var comparison = comparer.Compare(value, result);
                if (Aggregate == DataGridAggregate.Minimum ? comparison < 0 : comparison > 0) result = value;
            }
            return result;
        }
        var numericValues = values.Where(value => value is byte or sbyte or short or ushort or int or uint or long or ulong or decimal || value is float f && float.IsFinite(f) || value is double d && double.IsFinite(d)).ToArray();
        if (!numericValues.Any(value => value is float or double))
        {
            var exact = numericValues.Select(value => Convert.ToDecimal(value, CultureInfo.InvariantCulture)).ToArray();
            return Aggregate == DataGridAggregate.Sum ? exact.Sum() : exact.Length == 0 ? null : exact.Average();
        }
        var numbers = numericValues.Select(value => value switch
        {
            byte or sbyte or short or ushort or int or uint or long or ulong or decimal => (double?)Convert.ToDouble(value, CultureInfo.InvariantCulture),
            float n when float.IsFinite(n) => n,
            double n when double.IsFinite(n) => n,
            _ => null,
        }).Where(value => value.HasValue).Select(value => value!.Value).ToArray();
        return Aggregate == DataGridAggregate.Sum ? numbers.Sum() : numbers.Length == 0 ? null : numbers.Average();
    }
    /// <summary>Formats an aggregate without altering the regular cell format.</summary>
    public string FormatAggregate(object? value)
    {
        if (AggregateFormat is not { } format) return FormatValue(value);
        if (value is null) return string.Empty;
        return format.Contains("{0", StringComparison.Ordinal)
            ? string.Format(CultureInfo.CurrentCulture, format, value)
            : value is IFormattable formattable ? formattable.ToString(format, CultureInfo.CurrentCulture) : Convert.ToString(value, CultureInfo.CurrentCulture) ?? string.Empty;
    }
}

public partial class DataGrid
{
    /// <summary>Defines optional group subtotal rows.</summary>
    public static readonly StyledProperty<bool> ShowGroupFootersProperty = AvaloniaProperty.Register<DataGrid, bool>(nameof(ShowGroupFooters));
    /// <summary>Defines custom row group headers.</summary>
    public static readonly StyledProperty<IDataTemplate?> GroupHeaderTemplateProperty = AvaloniaProperty.Register<DataGrid, IDataTemplate?>(nameof(GroupHeaderTemplate));
    /// <summary>Defines custom group footers.</summary>
    public static readonly StyledProperty<IDataTemplate?> GroupFooterTemplateProperty = AvaloniaProperty.Register<DataGrid, IDataTemplate?>(nameof(GroupFooterTemplate));
    /// <summary>Defines custom table summary content.</summary>
    public static readonly StyledProperty<IDataTemplate?> SummaryTemplateProperty = AvaloniaProperty.Register<DataGrid, IDataTemplate?>(nameof(SummaryTemplate));
    /// <summary>Defines the current filtered row-group tree.</summary>
    public static readonly DirectProperty<DataGrid, IReadOnlyList<DataGridRowGroup>> RowGroupsProperty = AvaloniaProperty.RegisterDirect<DataGrid, IReadOnlyList<DataGridRowGroup>>(nameof(RowGroups), grid => grid.RowGroups);
    /// <summary>Defines calculated table summary contexts.</summary>
    public static readonly DirectProperty<DataGrid, IReadOnlyList<DataGridSummaryContext>> SummariesProperty = AvaloniaProperty.RegisterDirect<DataGrid, IReadOnlyList<DataGridSummaryContext>>(nameof(Summaries), grid => grid.Summaries);
    /// <summary>Ordered grouping levels; independent of column header groups.</summary>
    public AvaloniaList<DataGridGroupDescriptor> GroupDescriptions { get; } = [];
    /// <summary>Summary declarations rendered below the scrolling body and above the pager.</summary>
    public AvaloniaList<DataGridSummaryRow> SummaryRows { get; } = [];
    /// <summary>The current group tree across all filtered data.</summary>
    public IReadOnlyList<DataGridRowGroup> RowGroups => _rowGroups;
    /// <summary>Current calculated table summaries, in SummaryRows order.</summary>
    public IReadOnlyList<DataGridSummaryContext> Summaries => _summaries;
    /// <summary>Shows subtotals at the end of each group segment on the current page.</summary>
    public bool ShowGroupFooters { get => GetValue(ShowGroupFootersProperty); set => SetValue(ShowGroupFootersProperty, value); }
    /// <summary>Receives DataGridRowGroup; null uses a caption and matching row count.</summary>
    public IDataTemplate? GroupHeaderTemplate { get => GetValue(GroupHeaderTemplateProperty); set => SetValue(GroupHeaderTemplateProperty, value); }
    /// <summary>Receives DataGridRowGroup; null uses its aligned Summary values.</summary>
    public IDataTemplate? GroupFooterTemplate { get => GetValue(GroupFooterTemplateProperty); set => SetValue(GroupFooterTemplateProperty, value); }
    /// <summary>Receives DataGridSummaryContext; null uses a caption and aligned column values.</summary>
    public IDataTemplate? SummaryTemplate { get => GetValue(SummaryTemplateProperty); set => SetValue(SummaryTemplateProperty, value); }
    /// <summary>Raised after grouping and table summaries are recalculated.</summary>
    public event EventHandler? SummariesChanged;
    /// <summary>Raised after a column's visibility or pinning changes.</summary>
    public event EventHandler? ColumnStateChanged;
    private IReadOnlyList<object> _filteredRows = [];
    private IReadOnlyList<DataGridRowGroup> _rowGroups = [];
    private IReadOnlyList<DataGridSummaryContext> _summaries = [];
    private readonly Dictionary<object, List<DataGridRowGroup>> _groupStarts = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<object, List<DataGridRowGroup>> _groupEnds = new(ReferenceEqualityComparer.Instance);
    private readonly HashSet<AvaloniaObject> _observedDataDescriptors = [];
    private readonly HashSet<INotifyPropertyChanged> _observedDataItems = new(ReferenceEqualityComparer.Instance);

    /// <summary>Pins or unpins an owned column while preserving its declaration order.</summary>
    public bool PinColumn(DataGridColumn column, DataGridFrozenPosition position)
    {
        if (!Columns.Contains(column) || !Enum.IsDefined(position)) return false;
        column.SetCurrentValue(DataGridColumn.FrozenPositionProperty, position); return true;
    }
    /// <summary>Shows/hides an owned column without removing filters, group membership, or aggregate calculations.</summary>
    public bool SetColumnVisibility(DataGridColumn column, bool visible)
    {
        if (!Columns.Contains(column)) return false;
        column.SetCurrentValue(DataGridColumn.IsVisibleProperty, visible); return true;
    }
    internal void NotifyColumnStateChanged() => ColumnStateChanged?.Invoke(this, EventArgs.Empty);
    private void InitializeDataFeatures()
    {
        GroupDescriptions.CollectionChanged += DataDescriptorsChanged;
        SummaryRows.CollectionChanged += DataDescriptorsChanged;
    }
    private void DataDescriptorsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        ObserveDataDescriptors(); SetCurrentValue(PageIndexProperty, 0); Refresh();
    }
    private void DataDescriptorChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (sender is DataGridGroupDescriptor) SetCurrentValue(PageIndexProperty, 0);
        Refresh();
    }
    private void ObserveDataDescriptors()
    {
        StopObservingDataDescriptors();
        if (!this.IsAttachedToVisualTree()) return;
        foreach (var descriptor in GroupDescriptions.Cast<AvaloniaObject>().Concat(SummaryRows))
            if (_observedDataDescriptors.Add(descriptor)) descriptor.PropertyChanged += DataDescriptorChanged;
    }
    private void StopObservingDataDescriptors()
    {
        foreach (var descriptor in _observedDataDescriptors) descriptor.PropertyChanged -= DataDescriptorChanged;
        _observedDataDescriptors.Clear();
    }
    private void ObserveDataItems()
    {
        var desired = this.IsAttachedToVisualTree() && (GroupDescriptions.Count > 0 || SummaryRows.Count > 0)
            ? new HashSet<INotifyPropertyChanged>(ItemsSource?.OfType<INotifyPropertyChanged>() ?? [], ReferenceEqualityComparer.Instance) : [];
        foreach (var item in _observedDataItems.Where(item => !desired.Contains(item)).ToArray())
        { item.PropertyChanged -= DataItemChanged; _observedDataItems.Remove(item); }
        foreach (var item in desired)
            if (_observedDataItems.Add(item)) item.PropertyChanged += DataItemChanged;
    }
    private void StopObservingDataItems()
    {
        foreach (var item in _observedDataItems) item.PropertyChanged -= DataItemChanged;
        _observedDataItems.Clear();
    }
    private void DataItemChanged(object? sender, PropertyChangedEventArgs e) => Refresh();
    private List<object> GroupRows(List<object> rows)
    {
        var descriptors = GroupDescriptions.Where(descriptor => descriptor.KeySelector is not null).ToArray();
        SetAndRaise(RowGroupsProperty, ref _rowGroups, BuildGroups(rows, descriptors, 0));
        return descriptors.Length == 0 ? rows : _rowGroups.SelectMany(group => group.Items).ToList();
    }
    private IReadOnlyList<DataGridRowGroup> BuildGroups(IReadOnlyList<object> rows, DataGridGroupDescriptor[] descriptors, int level)
    {
        if (level >= descriptors.Length) return [];
        var descriptor = descriptors[level];
        var partitions = rows.GroupBy(descriptor.KeySelector!).ToList();
        if (descriptor.SortDirection != DataGridSortDirection.None)
        {
            var comparer = Comparer<object?>.Create((descriptor.Comparer ?? DataGridColumn.DefaultComparer).Compare);
            partitions = (descriptor.SortDirection == DataGridSortDirection.Ascending ? partitions.OrderBy(group => group.Key, comparer) : partitions.OrderByDescending(group => group.Key, comparer)).ToList();
        }
        return partitions.Select(partition =>
        {
            var items = partition.ToList();
            var children = BuildGroups(items, descriptors, level + 1);
            if (children.Count > 0) items = children.SelectMany(group => group.Items).ToList();
            var key = partition.Key is null ? "(empty)" : Convert.ToString(partition.Key, CultureInfo.CurrentCulture) ?? string.Empty;
            var header = string.IsNullOrEmpty(descriptor.Header) ? key : $"{descriptor.Header}: {key}";
            return new DataGridRowGroup(partition.Key, header, level, items.AsReadOnly(), children, CalculateSummary($"Subtotal · {header}", items));
        }).ToArray();
    }
    private DataGridSummaryContext CalculateSummary(string? header, IReadOnlyList<object> rows, Func<DataGridColumn, IReadOnlyList<object>, object?>? selector = null)
        => new(header, rows, Columns.ToDictionary(column => column, column => selector is null ? column.CalculateAggregate(rows) : selector(column, rows)));
    private void UpdateGroupBoundaries()
    {
        _groupStarts.Clear(); _groupEnds.Clear();
        var current = new HashSet<object>(_view, ReferenceEqualityComparer.Instance);
        void Visit(DataGridRowGroup group)
        {
            var present = group.Items.Where(current.Contains).ToList();
            if (present.Count == 0) return;
            if (!_groupStarts.TryGetValue(present[0], out var starts)) _groupStarts[present[0]] = starts = [];
            starts.Add(group);
            foreach (var child in group.Groups) Visit(child);
            if (!_groupEnds.TryGetValue(present[^1], out var ends)) _groupEnds[present[^1]] = ends = [];
            ends.Add(group);
        }
        foreach (var group in _rowGroups) Visit(group);
    }
    internal IReadOnlyList<DataGridRowGroup> GroupBoundaries(object item, bool footer)
        => (footer ? _groupEnds : _groupStarts).TryGetValue(item, out var groups) ? groups : [];
    private void UpdateSummaries()
    {
        IReadOnlyList<DataGridSummaryContext> calculated = SummaryRows.Select(summary => CalculateSummary(summary.Header, summary.Scope switch
        {
            DataGridSummaryScope.CurrentPage => _view,
            DataGridSummaryScope.SelectedRows => SelectedItems.Cast<object>().Where(_view.Contains).ToArray(),
            _ => _filteredRows,
        }, summary.ValueSelector)).ToArray();
        SetAndRaise(SummariesProperty, ref _summaries, calculated);
        SummariesChanged?.Invoke(this, EventArgs.Empty);
    }
}
