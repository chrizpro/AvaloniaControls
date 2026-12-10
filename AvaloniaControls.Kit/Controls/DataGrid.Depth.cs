using System.Collections.ObjectModel;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;
using System.Text.Json.Serialization;
using Avalonia.Input;
using Avalonia.Input.Platform;

namespace AvaloniaControls.Kit.Controls;

[JsonSerializable(typeof(DataGridQuery))]
[JsonSerializable(typeof(DataGridViewState))]
internal partial class KitGridJsonContext : JsonSerializerContext;

/// <summary>A remote grid query using stable column keys. Total count may be unknown.</summary>
public sealed record DataGridQuery(int PageIndex, int PageSize, string? Search, IReadOnlyList<DataGridQuerySort> Sorts, IReadOnlyList<DataGridQueryFilter> Filters);
/// <summary>Provides data grid query sort.</summary>
public sealed record DataGridQuerySort(string ColumnKey, DataGridSortDirection Direction);
/// <summary>Provides data grid query filter.</summary>
public sealed record DataGridQueryFilter(string ColumnKey, string? Text, ColumnFilter? Criteria = null);
/// <summary>Provides data grid page.</summary>
public sealed record DataGridPage(IReadOnlyList<object> Items, int? TotalCount, bool HasNextPage = false);
/// <summary>Provides data grid column state.</summary>
public sealed record DataGridColumnState(string Key, double? Width, bool IsVisible, DataGridFrozenPosition FrozenPosition, string? FilterText, ColumnFilter? Criteria = null);
/// <summary>Provides data grid view state.</summary>
public sealed record DataGridViewState(IReadOnlyList<DataGridColumnState> Columns, IReadOnlyList<DataGridQuerySort> Sorts, string? Search, int PageSize, int PageIndex);
/// <summary>Provides data grid cell address.</summary>
public readonly record struct DataGridCellAddress(int Row, int Column);

/// <summary>Provides data grid. depth.</summary>
public partial class DataGridColumn
{
    /// <summary>Provides key.</summary>
    public string? Key { get; set; }
    /// <summary>Provides paste parser.</summary>
    public Func<string, object?>? PasteParser { get; set; }
}

/// <summary>Provides data grid. depth.</summary>
public partial class DataGrid
{
    /// <summary>Identifies the RowHeightSelector property.</summary>
    public static readonly StyledProperty<Func<object, double>?> RowHeightSelectorProperty = AvaloniaProperty.Register<DataGrid, Func<object, double>?>(nameof(RowHeightSelector));
    /// <summary>Optional row height in device independent units; NaN retains automatic measurement.</summary>
    public Func<object, double>? RowHeightSelector { get => GetValue(RowHeightSelectorProperty); set => SetValue(RowHeightSelectorProperty, value); }

    /// <summary>Identifies the DataSource property.</summary>
    public static readonly StyledProperty<Func<DataGridQuery, CancellationToken, Task<DataGridPage>>?> DataSourceProperty = AvaloniaProperty.Register<DataGrid, Func<DataGridQuery, CancellationToken, Task<DataGridPage>>?>(nameof(DataSource));
    /// <summary>Identifies the LoadError property.</summary>
    public static readonly DirectProperty<DataGrid, string?> LoadErrorProperty = AvaloniaProperty.RegisterDirect<DataGrid, string?>(nameof(LoadError), grid => grid.LoadError);
    /// <summary>Identifies the IsSaving property.</summary>
    public static readonly DirectProperty<DataGrid, bool> IsSavingProperty = AvaloniaProperty.RegisterDirect<DataGrid, bool>(nameof(IsSaving), grid => grid.IsSaving);
    /// <summary>Provides data source.</summary>
    public Func<DataGridQuery, CancellationToken, Task<DataGridPage>>? DataSource { get => GetValue(DataSourceProperty); set => SetValue(DataSourceProperty, value); }
    /// <summary>Provides load error.</summary>
    public string? LoadError { get => _loadError; private set => SetAndRaise(LoadErrorProperty, ref _loadError, value); }
    /// <summary>Provides is saving.</summary>
    public bool IsSaving { get => _isSaving; private set => SetAndRaise(IsSavingProperty, ref _isSaving, value); }
    /// <summary>Provides row key selector.</summary>
    public Func<object, object>? RowKeySelector { get; set; }
    /// <summary>Provides can select row.</summary>
    public Func<object, bool>? CanSelectRow { get; set; }
    /// <summary>Provides selected row keys.</summary>
    public ObservableCollection<object> SelectedRowKeys { get; } = [];
    /// <summary>Provides excluded row keys.</summary>
    public ObservableCollection<object> ExcludedRowKeys { get; } = [];
    /// <summary>Provides are all matching rows selected.</summary>
    public bool AreAllMatchingRowsSelected { get; private set; }
    /// <summary>Provides cache remote pages.</summary>
    public bool CacheRemotePages { get; set; } = true;
    /// <summary>Provides save edit async.</summary>
    public Func<DataGridEditContext, CancellationToken, Task<string?>>? SaveEditAsync { get; set; }
    /// <summary>Provides persistent selection changed.</summary>
    public event EventHandler? PersistentSelectionChanged;
    /// <summary>Provides active cell.</summary>
    public DataGridCellAddress? ActiveCell { get; private set; }
    /// <summary>Provides selection anchor.</summary>
    public DataGridCellAddress? SelectionAnchor { get; private set; }
    private string? _loadError, _requestedQuery;
    private bool _isSaving, _applyingServerResult, _synchronizingKeys;
    private CancellationTokenSource? _loadCancellation, _saveCancellation;
    private long _loadVersion;
    private DataGridPage? _serverPage;
    private readonly Dictionary<string, DataGridPage> _pageCache = [];

    private DataGridQuery CreateQuery() => new(PageIndex, PageSize, FilterText,
        SortDescriptions.Select(sort => new DataGridQuerySort(ColumnKey(sort.Column), sort.Direction)).ToArray(),
        Columns.Where(column => !string.IsNullOrEmpty(column.FilterText) || column.FilterCriteria is not null).Select(column => new DataGridQueryFilter(ColumnKey(column), column.FilterText, column.FilterCriteria)).ToArray());
    private string ColumnKey(DataGridColumn column) => column.Key ?? Columns.IndexOf(column).ToString(System.Globalization.CultureInfo.InvariantCulture);
    private bool RequestRemotePage()
    {
        if (DataSource is null || _applyingServerResult) return false;
        var key = System.Text.Json.JsonSerializer.Serialize(CreateQuery(), KitGridJsonContext.Default.DataGridQuery);
        if (key == _requestedQuery) return false;
        _ = ReloadAsync(); return true;
    }
    /// <summary>Provides reload async.</summary>
    public async Task ReloadAsync(bool invalidateCache = false)
    {
        if (DataSource is not { } loader) return;
        var query = CreateQuery(); var key = System.Text.Json.JsonSerializer.Serialize(query, KitGridJsonContext.Default.DataGridQuery);
        _requestedQuery = key; _loadCancellation?.Cancel(); _loadCancellation?.Dispose();
        var token = (_loadCancellation = new CancellationTokenSource()).Token; var version = ++_loadVersion;
        if (invalidateCache) _pageCache.Clear();
        SetCurrentValue(IsLoadingProperty, true); LoadError = null;
        try
        {
            var result = CacheRemotePages && _pageCache.TryGetValue(key, out var cached) ? cached : await loader(query, token);
            if (version != _loadVersion || token.IsCancellationRequested) return;
            if (result.TotalCount < 0) throw new InvalidOperationException("TotalCount must be null or nonnegative.");
            _serverPage = result; if (CacheRemotePages) _pageCache[key] = result;
            _applyingServerResult = true;
            try { Refresh(); } finally { _applyingServerResult = false; }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception error) { if (version == _loadVersion) LoadError = error.Message; }
        finally { if (version == _loadVersion) SetCurrentValue(IsLoadingProperty, false); }
    }
    /// <summary>Provides invalidate remote cache.</summary>
    public void InvalidateRemoteCache() { _pageCache.Clear(); _requestedQuery = null; }
    private void UpdateDepth(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == DataSourceProperty)
        {
            _loadCancellation?.Cancel(); ++_loadVersion; _serverPage = null; InvalidateRemoteCache(); Refresh();
        }
    }
    private bool KeySelected(object row) => RowKeySelector is { } key && (AreAllMatchingRowsSelected ? !ExcludedRowKeys.Contains(key(row)) : SelectedRowKeys.Contains(key(row)));
    private void RememberSelection(SelectionChangedEventArgs change)
    {
        if (CanSelectRow is { } policy && !_synchronizingKeys)
        {
            _synchronizingKeys = true;
            try { foreach (var row in change.AddedItems.OfType<object>().Where(row => !policy(row)).ToArray()) _rows?.SelectedItems?.Remove(row); }
            finally { _synchronizingKeys = false; }
        }
        if (RowKeySelector is not { } key || _synchronizingKeys) return;
        foreach (var row in change.RemovedItems.OfType<object>())
        {
            if (AreAllMatchingRowsSelected) { if (!ExcludedRowKeys.Contains(key(row))) ExcludedRowKeys.Add(key(row)); }
            else SelectedRowKeys.Remove(key(row));
        }
        foreach (var row in change.AddedItems.OfType<object>())
        {
            if (CanSelectRow?.Invoke(row) == false) { _rows?.SelectedItems?.Remove(row); continue; }
            if (SelectionMode == DataGridSelectionMode.Single) SelectedRowKeys.Clear();
            if (AreAllMatchingRowsSelected) ExcludedRowKeys.Remove(key(row));
            else if (!SelectedRowKeys.Contains(key(row))) SelectedRowKeys.Add(key(row));
        }
        PersistentSelectionChanged?.Invoke(this, EventArgs.Empty);
    }
    private void RestoreKeySelection()
    {
        if (RowKeySelector is null || _rows is null || SelectionMode == DataGridSelectionMode.None) return;
        _synchronizingKeys = true;
        try { _rows.SelectedItems?.Clear(); foreach (var row in _view.Where(row => KeySelected(row) && CanSelectRow?.Invoke(row) != false)) _rows.SelectedItems?.Add(row); }
        finally { _synchronizingKeys = false; }
    }
    /// <summary>Provides select all matching rows.</summary>
    public bool SelectAllMatchingRows()
    {
        if (RowKeySelector is null || !IsEffectivelyEnabled || SelectionMode is not (DataGridSelectionMode.Multiple or DataGridSelectionMode.Toggle)) return false;
        AreAllMatchingRowsSelected = true; SelectedRowKeys.Clear(); ExcludedRowKeys.Clear(); RestoreKeySelection(); NotifyFeatureState(); PersistentSelectionChanged?.Invoke(this, EventArgs.Empty); return true;
    }
    private void ClearPersistentSelection() { AreAllMatchingRowsSelected = false; SelectedRowKeys.Clear(); ExcludedRowKeys.Clear(); PersistentSelectionChanged?.Invoke(this, EventArgs.Empty); }
    /// <summary>Provides commit edit async.</summary>
    public async Task<bool> CommitEditAsync(CancellationToken cancellationToken = default)
    {
        if (SaveEditAsync is not { } save) return CommitEdit();
        if (IsSaving || EditContext is not { } context || !CanUserEdit || !IsEffectivelyEnabled || context.Column.IsReadOnly) return false;
        foreach (var cell in this.GetVisualDescendants().OfType<DataGridCell>()) if (!cell.FlushEditor(context)) return false;
        var args = new DataGridCellEditEventArgs(context); CellEditCommitting?.Invoke(this, args);
        if (args.Cancel || !ReferenceEquals(EditContext, context)) return false;
        context.ErrorText = context.Column.EditValidator?.Invoke(context.Item, context.Value);
        if (!string.IsNullOrEmpty(context.ErrorText)) return false;
        _saveCancellation?.Dispose(); _saveCancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        IsSaving = true;
        var draft = context.Value;
        try
        {
            var error = await save(context, _saveCancellation.Token);
            if (!ReferenceEquals(EditContext, context) || _saveCancellation.IsCancellationRequested || !Equals(context.Value, draft)) return false;
            if (!string.IsNullOrEmpty(error)) { context.ErrorText = error; return false; }
            // The callback owns persistence, including updating the row after a successful save.
            EditContext = null; InvalidateRemoteCache(); Refresh(); NotifyFeatureState(); CellEditCommitted?.Invoke(this, args); return true;
        }
        catch (OperationCanceledException) when (_saveCancellation.IsCancellationRequested) { return false; }
        catch (Exception error) { if (ReferenceEquals(EditContext, context)) context.ErrorText = error.Message; return false; }
        finally { IsSaving = false; }
    }
    /// <summary>Provides save view state.</summary>
    public DataGridViewState SaveViewState() => new(Columns.Select(column => new DataGridColumnState(ColumnKey(column), double.IsFinite(column.Width) ? column.Width : null, column.IsVisible, column.FrozenPosition, column.FilterText, column.FilterCriteria)).ToArray(), CreateQuery().Sorts, FilterText, PageSize, PageIndex);
    /// <summary>Serializes view state with trim-safe metadata; null width represents a flexible column.</summary>
    public string ExportViewStateJson() => System.Text.Json.JsonSerializer.Serialize(SaveViewState(), KitGridJsonContext.Default.DataGridViewState);
    /// <summary>Restores a serialized layout, ignoring columns which no longer exist.</summary>
    public void ImportViewStateJson(string json) => RestoreViewState(System.Text.Json.JsonSerializer.Deserialize(json, KitGridJsonContext.Default.DataGridViewState) ?? throw new ArgumentException("Expected grid view state.", nameof(json)));
    /// <summary>Provides restore view state.</summary>
    public void RestoreViewState(DataGridViewState state)
    {
        var lookup = Columns.ToDictionary(ColumnKey);
        var order = state.Columns.Where(saved => lookup.ContainsKey(saved.Key)).Select(saved => lookup[saved.Key]).ToList();
        order.AddRange(Columns.Where(column => !order.Contains(column)));
        Columns.Clear(); foreach (var column in order) Columns.Add(column);
        foreach (var saved in state.Columns)
        {
            if (!lookup.TryGetValue(saved.Key, out var column)) continue;
            column.Width = saved.Width ?? double.NaN; column.IsVisible = saved.IsVisible; column.FrozenPosition = saved.FrozenPosition; column.FilterText = saved.FilterText; column.FilterCriteria = saved.Criteria;
        }
        ApplySorts(state.Sorts.Where(sort => lookup.ContainsKey(sort.ColumnKey)).Select(sort => new DataGridSortDescriptor(lookup[sort.ColumnKey], sort.Direction)));
        SetCurrentValue(FilterTextProperty, state.Search); SetCurrentValue(PageSizeProperty, state.PageSize); SetCurrentValue(PageIndexProperty, state.PageIndex);
    }
    /// <summary>Provides move column.</summary>
    public bool MoveColumn(DataGridColumn column, int index)
    { if (!IsEffectivelyEnabled || !Columns.Contains(column) || index < 0 || index >= Columns.Count) return false; Columns.Move(Columns.IndexOf(column), index); return true; }
    /// <summary>Builds an end-user column chooser with visibility and keyboard-operable reorder actions.</summary>
    public Control CreateColumnChooser()
    {
        var panel = new StackPanel { Spacing = 6 };
        void Rebuild()
        {
            panel.Children.Clear();
            foreach (var column in Columns.ToArray())
            {
                var row = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 6 };
                var visible = new Avalonia.Controls.CheckBox { Content = column.Header, IsChecked = column.IsVisible };
                visible.IsCheckedChanged += (_, _) => column.IsVisible = visible.IsChecked == true;
                var before = new Button { Content = "↑", IsEnabled = Columns.IndexOf(column) > 0 };
                var after = new Button { Content = "↓", IsEnabled = Columns.IndexOf(column) < Columns.Count - 1 };
                Avalonia.Automation.AutomationProperties.SetName(before, $"Move {column.Header} earlier");
                Avalonia.Automation.AutomationProperties.SetName(after, $"Move {column.Header} later");
                before.Click += (_, _) => MoveColumn(column, Columns.IndexOf(column) - 1); after.Click += (_, _) => MoveColumn(column, Columns.IndexOf(column) + 1);
                row.Children.Add(visible); row.Children.Add(before); row.Children.Add(after); panel.Children.Add(row);
            }
        }
        void Changed(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) => Rebuild();
        panel.AttachedToVisualTree += (_, _) => { Columns.CollectionChanged += Changed; Rebuild(); };
        panel.DetachedFromVisualTree += (_, _) => Columns.CollectionChanged -= Changed;
        Rebuild(); return panel;
    }
    /// <summary>Provides export csv.</summary>
    public string ExportCsv(bool selectedOnly = false, bool includeHeaders = true, bool protectFormulas = true)
    {
        var columns = Columns.Where(column => column.IsVisible).ToArray(); var output = new StringBuilder();
        string Escape(string text)
        {
            if (protectFormulas && text.Length > 0 && "=+-@\t\r".Contains(text[0])) text = "'" + text;
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }
        if (includeHeaders) output.AppendLine(string.Join(",", columns.Select(column => Escape(column.Header?.ToString() ?? ""))));
        foreach (var row in _filteredRows.Where(row => !selectedOnly || (RowKeySelector is not null ? KeySelected(row) : IsRowSelected(row))))
            output.AppendLine(string.Join(",", columns.Select(column => Escape(column.GetCellText(row)))));
        return output.ToString();
    }
    /// <summary>Provides set active cell.</summary>
    public bool SetActiveCell(int row, int column, bool extendSelection = false)
    {
        if (!IsEffectivelyEnabled || row < 0 || row >= _view.Count || column < 0 || column >= Columns.Count(column => column.IsVisible)) return false;
        ActiveCell = new(row, column); if (!extendSelection || SelectionAnchor is null) SelectionAnchor = ActiveCell;
        ScrollIntoView(_view[row]); NotifyFeatureState();
        var targetColumn = DisplayColumns()[column];
        var cell = this.GetVisualDescendants().OfType<DataGridCell>().FirstOrDefault(cell => ReferenceEquals(cell.DataContext, _view[row]) && ReferenceEquals(cell.Column, targetColumn));
        cell?.Focus(); return true;
    }
    private DataGridColumn[] DisplayColumns() => Columns.Where(column => column.IsVisible).OrderBy(column => column.FrozenPosition == DataGridFrozenPosition.Left ? 0 : column.FrozenPosition == DataGridFrozenPosition.Right ? 2 : 1).ToArray();
    internal DataGridCellAddress? CellAddress(object item, DataGridColumn column)
    { var row = _view.ToList().FindIndex(row => ReferenceEquals(row, item)); var col = Array.IndexOf(DisplayColumns(), column); return row < 0 || col < 0 ? null : new(row, col); }
    internal bool IsCellSelected(DataGridCellAddress address) => ActiveCell is { } active && SelectionAnchor is { } anchor && address.Row >= Math.Min(active.Row, anchor.Row) && address.Row <= Math.Max(active.Row, anchor.Row) && address.Column >= Math.Min(active.Column, anchor.Column) && address.Column <= Math.Max(active.Column, anchor.Column);
    /// <summary>Feedback from clipboard reads or rejected pasted cells.</summary>
    public string? LastClipboardError { get => _lastClipboardError; private set => SetAndRaise(LastClipboardErrorProperty, ref _lastClipboardError, value); }
    /// <summary>Identifies the LastClipboardError property.</summary>
    public static readonly DirectProperty<DataGrid, string?> LastClipboardErrorProperty = AvaloniaProperty.RegisterDirect<DataGrid, string?>(nameof(LastClipboardError), grid => grid.LastClipboardError);
    private string? _lastClipboardError;
    private async void HandleCellKeyDown(object? sender, KeyEventArgs e)
    {
        try { await HandleCellKeyDownAsync(e); }
        catch (Exception error) { LastClipboardError = error.Message; }
    }
    private async Task HandleCellKeyDownAsync(KeyEventArgs e)
    {
        if (e.Handled || IsInteractiveSource(e.Source) || EditContext is not null || ActiveCell is not { } active) return;
        var extend = e.KeyModifiers.HasFlag(KeyModifiers.Shift);
        var primary = (e.KeyModifiers & (KeyModifiers.Control | KeyModifiers.Meta)) != 0;
        if (primary && e.Key == Key.C)
        { e.Handled = true; if (TopLevel.GetTopLevel(this)?.Clipboard is { } clipboard) await clipboard.SetTextAsync(CopySelectedCells()); }
        else if (primary && e.Key == Key.V)
        { e.Handled = true; if (TopLevel.GetTopLevel(this)?.Clipboard is { } clipboard && await clipboard.TryGetTextAsync() is { } text && ActiveCell == active) LastClipboardError = await PasteCellsAsync(text); }
        else if (e.Key is Key.Left or Key.Right or Key.Up or Key.Down or Key.Home or Key.End)
        {
            var row = active.Row + (e.Key == Key.Up ? -1 : e.Key == Key.Down ? 1 : 0);
            var column = e.Key == Key.Home ? 0 : e.Key == Key.End ? DisplayColumns().Length - 1 : active.Column + (e.Key == Key.Left ? -1 : e.Key == Key.Right ? 1 : 0);
            SetActiveCell(Math.Clamp(row, 0, Math.Max(0, _view.Count - 1)), Math.Clamp(column, 0, Math.Max(0, DisplayColumns().Length - 1)), extend); e.Handled = true;
        }
        else if (e.Key == Key.Tab)
        {
            var count = DisplayColumns().Length; if (count == 0) return;
            var index = active.Row * count + active.Column + (extend ? -1 : 1);
            if (index >= 0 && index < _view.Count * count) { SetActiveCell(index / count, index % count); e.Handled = true; }
        }
    }
    /// <summary>Provides copy selected cells.</summary>
    public string CopySelectedCells()
    {
        if (ActiveCell is not { } active || SelectionAnchor is not { } anchor) return "";
        var columns = Columns.Where(column => column.IsVisible).OrderBy(column => column.FrozenPosition == DataGridFrozenPosition.Left ? 0 : column.FrozenPosition == DataGridFrozenPosition.Right ? 2 : 1).ToArray(); var rows = new List<string>();
        for (var row = Math.Min(active.Row, anchor.Row); row <= Math.Max(active.Row, anchor.Row) && row < _view.Count; row++)
            rows.Add(string.Join("\t", Enumerable.Range(Math.Min(active.Column, anchor.Column), Math.Abs(active.Column - anchor.Column) + 1).Where(column => column < columns.Length).Select(column => columns[column].GetCellText(_view[row]).Replace("\t", " ").Replace("\r", " ").Replace("\n", " "))));
        return string.Join(Environment.NewLine, rows);
    }
    /// <summary>Provides paste cells.</summary>
    public string? PasteCells(string text) => SaveEditAsync is not null ? "Use PasteCellsAsync with an asynchronous persistence callback." : PreparePaste(text, true, out _);
    private string? PreparePaste(string text, bool persist, out List<(object Row, DataGridColumn Column, object? Value)> writes)
    {
        writes = [];
        if (!CanUserEdit || !IsEffectivelyEnabled || ActiveCell is not { } active) return "Choose a writable cell.";
        var columns = DisplayColumns();
        var lines = text.Replace("\r\n", "\n").TrimEnd('\n').Split('\n');
        try
        {
            for (var r = 0; r < lines.Length; r++)
            {
                if (active.Row + r >= _view.Count) return "Paste exceeds the loaded rows.";
                var cells = lines[r].Split('\t');
                for (var c = 0; c < cells.Length; c++)
                {
                    if (active.Column + c >= columns.Length) return "Paste exceeds the visible columns.";
                    var column = columns[active.Column + c]; var row = _view[active.Row + r];
                    if (column.IsReadOnly || column.ValueSetter is null) return "Paste contains a read-only cell.";
                    var value = column.PasteParser?.Invoke(cells[c]) ?? cells[c];
                    if (column.EditValidator?.Invoke(row, value) is { Length: > 0 } error) return error;
                    writes.Add((row, column, value));
                }
            }
            if (persist) { foreach (var write in writes) write.Column.ValueSetter!(write.Row, write.Value); Refresh(); }
            return null;
        }
        catch (Exception error) { Refresh(); return error.Message; }
    }
    /// <summary>Validates the entire block before saving cells. Saves are sequential and are not a server transaction.</summary>
    public async Task<string?> PasteCellsAsync(string text, CancellationToken cancellationToken = default)
    {
        if (SaveEditAsync is not { } save) return PasteCells(text);
        if (IsSaving) return "A save is already in progress.";
        var error = PreparePaste(text, false, out var writes); if (error is not null) return error;
        _saveCancellation?.Dispose(); _saveCancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        var token = _saveCancellation.Token; var version = _loadVersion; IsSaving = true;
        try
        {
            foreach (var write in writes)
            {
                token.ThrowIfCancellationRequested();
                if (version != _loadVersion) return "The loaded page changed during paste.";
                var context = new DataGridEditContext(this, write.Row, write.Column, write.Column.GetCellValue(write.Row)) { Value = write.Value };
                error = await save(context, token);
                if (error is not null) return error;
                CellEditCommitted?.Invoke(this, new(context));
            }
            InvalidateRemoteCache(); Refresh(); return null;
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { return "Paste was canceled."; }
        catch (Exception exception) { return exception.Message; }
        finally { IsSaving = false; InvalidateRemoteCache(); Refresh(); NotifyFeatureState(); }
    }

}


