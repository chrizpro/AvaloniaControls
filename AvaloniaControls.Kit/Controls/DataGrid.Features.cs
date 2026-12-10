using System.Collections.Specialized;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.VisualTree;

namespace AvaloniaControls.Kit.Controls;

public partial class DataGrid
{
    /// <summary>Defines lazy row-details content.</summary>
    public static readonly StyledProperty<IDataTemplate?> RowDetailsTemplateProperty = AvaloniaProperty.Register<DataGrid, IDataTemplate?>(nameof(RowDetailsTemplate));
    /// <summary>Defines global editing permission.</summary>
    public static readonly StyledProperty<bool> CanUserEditProperty = AvaloniaProperty.Register<DataGrid, bool>(nameof(CanUserEdit), true);
    /// <summary>Defines optional commit on leaving an editor.</summary>
    public static readonly StyledProperty<bool> CommitEditOnLostFocusProperty = AvaloniaProperty.Register<DataGrid, bool>(nameof(CommitEditOnLostFocus));
    /// <summary>Defines the active draft.</summary>
    public static readonly DirectProperty<DataGrid, DataGridEditContext?> EditContextProperty = AvaloniaProperty.RegisterDirect<DataGrid, DataGridEditContext?>(nameof(EditContext), grid => grid.EditContext);
    /// <summary>Template with the row item as DataContext; built only for expanded rows.</summary>
    public IDataTemplate? RowDetailsTemplate { get => GetValue(RowDetailsTemplateProperty); set => SetValue(RowDetailsTemplateProperty, value); }
    /// <summary>Enables editing for writable columns.</summary>
    public bool CanUserEdit { get => GetValue(CanUserEditProperty); set => SetValue(CanUserEditProperty, value); }
    /// <summary>Commit when focus leaves an editor. False requires Enter, CommitEdit, or beginning another edit.</summary>
    public bool CommitEditOnLostFocus { get => GetValue(CommitEditOnLostFocusProperty); set => SetValue(CommitEditOnLostFocusProperty, value); }
    /// <summary>Spanning headers. Ungrouped columns span remaining header levels.</summary>
    public AvaloniaList<DataGridColumnGroup> HeaderGroups { get; } = [];
    /// <summary>Expanded items retained across sorting/filtering/paging. Removed source items are pruned.</summary>
    public AvaloniaList<object> ExpandedItems { get; } = [];
    /// <summary>The active cell draft, or null.</summary>
    public DataGridEditContext? EditContext { get => _editContext; private set => SetAndRaise(EditContextProperty, ref _editContext, value); }
    /// <summary>Raised when a row expands.</summary>
    public event EventHandler<DataGridRowEventArgs>? RowExpanded;
    /// <summary>Raised when a row collapses.</summary>
    public event EventHandler<DataGridRowEventArgs>? RowCollapsed;
    /// <summary>Raised before starting an edit; cancelable.</summary>
    public event EventHandler<DataGridCellEditEventArgs>? CellEditStarting;
    /// <summary>Raised before validation and writing; cancelable.</summary>
    public event EventHandler<DataGridCellEditEventArgs>? CellEditCommitting;
    /// <summary>Raised after successfully writing a draft.</summary>
    public event EventHandler<DataGridCellEditEventArgs>? CellEditCommitted;
    /// <summary>Raised after discarding a draft.</summary>
    public event EventHandler<DataGridCellEditEventArgs>? CellEditCanceled;
    private DataGridEditContext? _editContext;
    private bool _committingEdit;
    private ScrollViewer? _horizontalScroll;
    private readonly HashSet<INotifyCollectionChanged> _groupCollections = [];
    private readonly HashSet<DataGridColumnGroup> _groupNodes = [];
    private HashSet<object> _expandedSnapshot = new(ReferenceEqualityComparer.Instance);
    internal event EventHandler? FeatureStateChanged;
    internal double HorizontalOffset => _horizontalScroll?.Offset.X ?? 0;
    internal double HorizontalViewport => _horizontalScroll is { Viewport.Width: > 0 } scroll ? scroll.Viewport.Width : Bounds.Width;

    private void InitializeFeatures()
    {
        HeaderGroups.CollectionChanged += HeaderGroupsChanged;
        ExpandedItems.CollectionChanged += ExpandedItemsChanged;
    }
    /// <summary>Whether the specific row item is expanded.</summary>
    public bool IsRowExpanded(object item) => ExpandedItems.Any(expanded => ReferenceEquals(expanded, item));
    /// <summary>Expands a source row when a details template exists.</summary>
    public bool ExpandRow(object item)
    {
        if (RowDetailsTemplate is null || IsRowExpanded(item) || !(ItemsSource?.Cast<object>().Any(row => ReferenceEquals(row, item)) ?? false)) return false;
        ExpandedItems.Add(item); return true;
    }
    /// <summary>Collapses a row by identity.</summary>
    public bool CollapseRow(object item)
    {
        var removed = false;
        for (var i = ExpandedItems.Count - 1; i >= 0; i--)
            if (ReferenceEquals(ExpandedItems[i], item)) { ExpandedItems.RemoveAt(i); removed = true; }
        return removed;
    }
    /// <summary>Toggles a row's details.</summary>
    public bool ToggleRowExpansion(object item) => IsRowExpanded(item) ? CollapseRow(item) : ExpandRow(item);
    /// <summary>Collapses all details.</summary>
    public void CollapseAllRows() => ExpandedItems.Clear();
    /// <summary>Begins a current-page cell draft; an existing draft must commit first.</summary>
    public bool BeginEdit(object item, DataGridColumn column)
    {
        if (IsSaving || !IsEffectivelyEnabled || !CanUserEdit || !Columns.Contains(column) || !column.IsVisible || column.IsReadOnly || column.ValueSetter is null || column.IsRowExpander || column.SelectionControl != DataGridSelectionControl.None || !_view.Any(row => ReferenceEquals(row, item))) return false;
        if (EditContext is { } current)
        {
            if (ReferenceEquals(current.Item, item) && ReferenceEquals(current.Column, column)) return true;
            if (!CommitEdit() || !_view.Any(row => ReferenceEquals(row, item))) return false;
        }
        var context = new DataGridEditContext(this, item, column, column.GetCellValue(item));
        var args = new DataGridCellEditEventArgs(context);
        CellEditStarting?.Invoke(this, args);
        if (args.Cancel) return false;
        EditContext = context; NotifyFeatureState(); return true;
    }
    /// <summary>Validates and writes the active draft. Rejection leaves it open with feedback.</summary>
    public bool CommitEdit()
    {
        if (SaveEditAsync is not null) { _ = CommitEditAsync(); return false; }
        if (IsSaving || _committingEdit || EditContext is not { } context || !IsEffectivelyEnabled || !CanUserEdit || context.Column.IsReadOnly || context.Column.ValueSetter is not { } setter) return false;
        context.ErrorText = null;
        foreach (var cell in this.GetVisualDescendants().OfType<DataGridCell>())
            if (!cell.FlushEditor(context)) return false;
        if (!ReferenceEquals(EditContext, context)) return false;
        var args = new DataGridCellEditEventArgs(context);
        CellEditCommitting?.Invoke(this, args);
        if (args.Cancel || !ReferenceEquals(EditContext, context)) return false;
        try
        {
            context.ErrorText = context.Column.EditValidator?.Invoke(context.Item, context.Value);
            if (!string.IsNullOrEmpty(context.ErrorText)) return false;
            if (!ReferenceEquals(EditContext, context)) return false;
            _committingEdit = true;
            try { setter(context.Item, context.Value); }
            finally { _committingEdit = false; }
        }
        catch (Exception error) when (error is ArgumentException or FormatException or InvalidOperationException or OverflowException)
        { context.ErrorText = error.Message; return false; }
        EditContext = null; NotifyFeatureState(); Refresh();
        CellEditCommitted?.Invoke(this, args); return true;
    }
    /// <summary>Discards the draft without invoking the setter.</summary>
    public bool CancelEdit()
    {
        _saveCancellation?.Cancel();
        if (_committingEdit || EditContext is not { } context) return false;
        EditContext = null; NotifyFeatureState();
        CellEditCanceled?.Invoke(this, new(context)); return true;
    }
    /// <summary>Selects/deselects a current-page row respecting SelectionMode.</summary>
    public bool SetRowSelected(object item, bool selected = true)
    {
        if (selected && CanSelectRow?.Invoke(item) == false) return false;
        if (!IsEffectivelyEnabled || SelectionMode == DataGridSelectionMode.None || _rows is null || !_view.Any(row => ReferenceEquals(row, item))) return false;
        if (SelectionMode == DataGridSelectionMode.Single)
        {
            if (selected) _rows.SelectedItem = item;
            else if (ReferenceEquals(_rows.SelectedItem, item)) _rows.SelectedItem = null;
        }
        else if (_rows.SelectedItems is { } items)
        {
            if (selected && !items.Contains(item)) items.Add(item);
            else if (!selected) items.Remove(item);
        }
        NotifyFeatureState(); return true;
    }
    /// <summary>Selects the current page in Multiple/Toggle mode; false otherwise.</summary>
    public bool SelectAllRows()
    {
        if (!IsEffectivelyEnabled || _rows is null || SelectionMode is not (DataGridSelectionMode.Multiple or DataGridSelectionMode.Toggle)) return false;
        foreach (var row in _view) SetRowSelected(row);
        return true;
    }
    /// <summary>Clears current-page selection.</summary>
    public void ClearRowSelection() { if (!IsEffectivelyEnabled) return; ClearPersistentSelection(); _rows?.SelectedItems?.Clear(); NotifyFeatureState(); }
    internal bool IsRowSelected(object item) => RowKeySelector is not null ? KeySelected(item) : _rows?.SelectedItems?.Cast<object>().Any(row => ReferenceEquals(row, item)) == true;
    internal void NotifyFeatureState() => FeatureStateChanged?.Invoke(this, EventArgs.Empty);
    private void ReconcileFeatures()
    {
        if (!_committingEdit && EditContext is { } edit && (!_view.Any(row => ReferenceEquals(row, edit.Item)) || !Columns.Contains(edit.Column) || !edit.Column.IsVisible || edit.Column.IsReadOnly || !CanUserEdit)) CancelEdit();
        var source = new HashSet<object>(ItemsSource?.Cast<object>() ?? [], ReferenceEqualityComparer.Instance);
        foreach (var item in ExpandedItems.Where(item => !source.Contains(item)).ToArray()) CollapseRow(item);
    }
    private void ExpandedItemsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        var next = new HashSet<object>(ExpandedItems, ReferenceEqualityComparer.Instance);
        var removed = _expandedSnapshot.Where(item => !next.Contains(item)).ToArray();
        var added = next.Where(item => !_expandedSnapshot.Contains(item)).ToArray();
        _expandedSnapshot = next; NotifyFeatureState();
        foreach (var item in removed) RowCollapsed?.Invoke(this, new(item));
        foreach (var item in added) RowExpanded?.Invoke(this, new(item));
    }
    private void ApplyFeatureTemplate(TemplateAppliedEventArgs e)
    {
        if (_horizontalScroll is not null) _horizontalScroll.ScrollChanged -= HorizontalScrollChanged;
        _horizontalScroll = e.NameScope.Find<ScrollViewer>("PART_HorizontalScroll");
        if (_horizontalScroll is not null) _horizontalScroll.ScrollChanged += HorizontalScrollChanged;
    }
    private void HorizontalScrollChanged(object? sender, ScrollChangedEventArgs e)
    { foreach (var panel in _panels) panel.InvalidateArrange(); NotifyFeatureState(); }
    private void HeaderGroupsChanged(object? sender, NotifyCollectionChangedEventArgs e) { ObserveHeaderGroups(); OnColumnsChanged(); }
    private void GroupPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e) => OnColumnsChanged();
    internal void ObserveHeaderGroups()
    {
        StopObservingGroups();
        if (!this.IsAttachedToVisualTree()) return;
        void Watch(DataGridColumnGroup node)
        {
            if (!_groupNodes.Add(node)) return;
            node.PropertyChanged += GroupPropertyChanged;
            foreach (var collection in new INotifyCollectionChanged[] { node.Columns, node.Groups })
                if (_groupCollections.Add(collection)) collection.CollectionChanged += HeaderGroupsChanged;
            foreach (var child in node.Groups) Watch(child);
        }
        foreach (var group in HeaderGroups) Watch(group);
    }
    private void StopObservingGroups()
    {
        foreach (var node in _groupNodes) node.PropertyChanged -= GroupPropertyChanged;
        foreach (var collection in _groupCollections) collection.CollectionChanged -= HeaderGroupsChanged;
        _groupNodes.Clear(); _groupCollections.Clear();
    }
    private void DetachFeatures() { StopObservingGroups(); CancelEdit(); }
    internal IReadOnlyDictionary<DataGridColumn, IReadOnlyList<DataGridColumnGroup>> GetHeaderPaths()
    {
        var paths = new Dictionary<DataGridColumn, IReadOnlyList<DataGridColumnGroup>>();
        var visited = new HashSet<DataGridColumnGroup>();
        void Visit(DataGridColumnGroup group, IReadOnlyList<DataGridColumnGroup> ancestors)
        {
            if (!visited.Add(group)) return;
            var path = ancestors.Append(group).ToArray();
            foreach (var column in group.Columns) paths.TryAdd(column, path);
            foreach (var child in group.Groups) Visit(child, path);
        }
        foreach (var group in HeaderGroups) Visit(group, []);
        return paths;
    }
    private static bool IsInteractiveSource(object? source)
    {
        for (var visual = source as Visual; visual is not null && visual is not DataGridRow; visual = visual.GetVisualParent())
        {
            if (visual is DataGridGroupBoundaryPresenter) return true;
            if (visual is Control { Focusable: true } && visual is not DataGridCell) return true;
        }
        return false;
    }
}
