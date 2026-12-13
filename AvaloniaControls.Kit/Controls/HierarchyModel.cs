using System.Collections.ObjectModel;
using Avalonia;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Provides hierarchy selection mode.</summary>
public enum HierarchySelectionMode
{
    /// <summary>One independently selected node.</summary>
    Single,
    /// <summary>Several independently selected nodes.</summary>
    Independent,
    /// <summary>Only loaded leaves are selectable.</summary>
    Leaf,
    /// <summary>Selected roots include descendants, except explicitly excluded subtrees.</summary>
    Subtree,
}
/// <summary>A stable-key hierarchy node. Children and label changes are observed by HierarchyModel.</summary>
public sealed class HierarchyNode : AvaloniaObject
{
    /// <summary>Identifies label property.</summary>
    public static readonly StyledProperty<string> LabelProperty = AvaloniaProperty.Register<HierarchyNode, string>(nameof(Label), "");
    /// <summary>Identifies is selectable property.</summary>
    public static readonly StyledProperty<bool> IsSelectableProperty = AvaloniaProperty.Register<HierarchyNode, bool>(nameof(IsSelectable), true);
    /// <summary>Identifies has unloaded children property.</summary>
    public static readonly StyledProperty<bool> HasUnloadedChildrenProperty = AvaloniaProperty.Register<HierarchyNode, bool>(nameof(HasUnloadedChildren));
    /// <summary>Provides key.</summary>
    public object Key { get; }
    /// <summary>Provides data.</summary>
    public object? Data { get; }
    /// <summary>Provides label.</summary>
    public string Label { get => GetValue(LabelProperty); set => SetValue(LabelProperty, value); }
    /// <summary>Provides is selectable.</summary>
    public bool IsSelectable { get => GetValue(IsSelectableProperty); set => SetValue(IsSelectableProperty, value); }
    /// <summary>Provides has unloaded children.</summary>
    public bool HasUnloadedChildren { get => GetValue(HasUnloadedChildrenProperty); set => SetValue(HasUnloadedChildrenProperty, value); }
    /// <summary>Provides children.</summary>
    public ObservableCollection<HierarchyNode> Children { get; } = [];
    /// <summary>Provides load children async.</summary>
    public Func<HierarchyNode, CancellationToken, Task<IReadOnlyList<HierarchyNode>>>? LoadChildrenAsync { get; set; }
    /// <summary>Provides is loading.</summary>
    public bool IsLoading { get; internal set; }
    /// <summary>Provides load error.</summary>
    public string? LoadError { get; internal set; }
    /// <summary>Provides can expand.</summary>
    public bool CanExpand => Children.Count > 0 || HasUnloadedChildren;
    /// <summary>Provides hierarchy node.</summary>
    public HierarchyNode(object key, string label, object? data = null)
    { ArgumentNullException.ThrowIfNull(key); Key = key; Label = label; Data = data; }
}
/// <summary>Provides hierarchy row.</summary>
public sealed class HierarchyRow(HierarchyNode node, int depth)
{
    /// <summary>Provides node.</summary>
    public HierarchyNode Node { get; } = node;
    /// <summary>Provides depth.</summary>
    public int Depth { get; internal set; } = depth;
}
/// <summary>Shared loaded hierarchy, filtering, expansion and key-based selection. Use on the UI thread.</summary>
public sealed class HierarchyModel : IDisposable
{
    /// <summary>Provides roots.</summary>
    public ObservableCollection<HierarchyNode> Roots { get; } = [];
    /// <summary>Provides rows.</summary>
    public ObservableCollection<HierarchyRow> Rows { get; } = [];
    /// <summary>Provides selected keys.</summary>
    public ObservableCollection<object> SelectedKeys { get; } = [];
    /// <summary>Provides excluded keys.</summary>
    public ObservableCollection<object> ExcludedKeys { get; } = [];
    /// <summary>Provides expanded keys.</summary>
    public ObservableCollection<object> ExpandedKeys { get; } = [];
    /// <summary>Provides hierarchy model.</summary>
    public event EventHandler? Changed;
    /// <summary>Provides hierarchy model.</summary>
    public event EventHandler? SelectionChanged;
    /// <summary>Provides selection mode.</summary>
    public HierarchySelectionMode SelectionMode { get => _selectionMode; set { if (_selectionMode == value) return; _selectionMode = value; SelectedKeys.Clear(); ExcludedKeys.Clear(); Refresh(); } }
    /// <summary>Provides search text.</summary>
    public string SearchText { get => _search; set { if (_search == value) return; _search = value ?? ""; Refresh(); } }
    /// <summary>Provides is read only.</summary>
    public bool IsReadOnly { get; set; }
    /// <summary>Provides search predicate.</summary>
    public Func<HierarchyNode, string, bool>? SearchPredicate { get; set; }
    /// <summary>Provides filter predicate.</summary>
    public Func<HierarchyNode, bool>? FilterPredicate { get; set; }
    /// <summary>Provides comparison.</summary>
    public Comparison<HierarchyNode>? Comparison { get; set; }
    private HierarchySelectionMode _selectionMode;
    private string _search = "";
    private readonly Dictionary<object, HierarchyNode> _nodes = [];
    private readonly Dictionary<HierarchyNode, HierarchyNode?> _parents = [];
    private readonly Dictionary<object, HierarchyRow> _rowCache = [];
    private readonly Dictionary<HierarchyNode, CancellationTokenSource> _loads = [];
    private readonly HashSet<HierarchyNode> _observed = [];
    private readonly Dictionary<HierarchyNode, bool> _matches = [];
    private bool _disposed, _refreshing, _changingSelection;
    /// <summary>Provides hierarchy model.</summary>
    public HierarchyModel()
    {
        Roots.CollectionChanged += (_, _) => Refresh(); ExpandedKeys.CollectionChanged += (_, _) => Refresh();
        SelectedKeys.CollectionChanged += (_, _) => SelectionMutated(); ExcludedKeys.CollectionChanged += (_, _) => SelectionMutated();
    }
    private void SelectionMutated() { if (_changingSelection) return; Changed?.Invoke(this, EventArgs.Empty); SelectionChanged?.Invoke(this, EventArgs.Empty); }
    /// <summary>Provides find.</summary>
    public HierarchyNode? Find(object key) => _nodes.GetValueOrDefault(key);
    /// <summary>Provides parent of.</summary>
    public HierarchyNode? ParentOf(HierarchyNode node) => _parents.GetValueOrDefault(node);
    /// <summary>Provides is expanded.</summary>
    public bool IsExpanded(HierarchyNode node) => ExpandedKeys.Contains(node.Key) || (SearchText.Length > 0 || FilterPredicate is not null) && HasMatch(node);
    private IEnumerable<HierarchyNode> Ordered(IEnumerable<HierarchyNode> nodes) => Comparison is { } comparison ? nodes.OrderBy(node => node, Comparer<HierarchyNode>.Create(comparison)) : nodes;
    private bool HasMatch(HierarchyNode node)
    {
        if (_matches.TryGetValue(node, out var matched)) return matched;
        return _matches[node] = (SearchText.Length == 0 || (SearchPredicate?.Invoke(node, SearchText) ?? node.Label.Contains(SearchText, StringComparison.CurrentCultureIgnoreCase))) && (FilterPredicate?.Invoke(node) ?? true) || node.Children.Any(HasMatch);
    }
    /// <summary>Provides refresh.</summary>
    public void Refresh()
    {
        if (_disposed || _refreshing) return;
        _refreshing = true;
        _matches.Clear();
        try
        {
            var nodes = new Dictionary<object, HierarchyNode>(); var parents = new Dictionary<HierarchyNode, HierarchyNode?>();
            void Index(HierarchyNode node, HierarchyNode? parent)
            {
                if (!nodes.TryAdd(node.Key, node) || !parents.TryAdd(node, parent)) throw new ArgumentException("Hierarchy keys must be unique; cycles and reused nodes are not allowed.");
                foreach (var child in node.Children) Index(child, node);
            }
            foreach (var node in Roots) Index(node, null);
            foreach (var old in _observed.Where(node => !parents.ContainsKey(node)).ToArray()) { old.PropertyChanged -= NodeChanged; old.Children.CollectionChanged -= ChildrenChanged; _observed.Remove(old); if (_loads.Remove(old, out var load)) { load.Cancel(); load.Dispose(); } }
            _nodes.Clear(); foreach (var pair in nodes) _nodes.Add(pair.Key, pair.Value);
            _parents.Clear(); foreach (var pair in parents) _parents.Add(pair.Key, pair.Value);
            foreach (var node in parents.Keys) if (_observed.Add(node)) { node.PropertyChanged += NodeChanged; node.Children.CollectionChanged += ChildrenChanged; }
            var rows = new List<HierarchyRow>();
            void Flatten(HierarchyNode node, int depth)
            {
                if (!HasMatch(node)) return;
                if (!_rowCache.TryGetValue(node.Key, out var row) || !ReferenceEquals(row.Node, node)) _rowCache[node.Key] = row = new(node, depth);
                row.Depth = depth; rows.Add(row);
                if (IsExpanded(node)) foreach (var child in Ordered(node.Children)) Flatten(child, depth + 1);
            }
            foreach (var node in Ordered(Roots)) Flatten(node, 0);
            for (var i = 0; i < rows.Count; i++)
            {
                if (i < Rows.Count && ReferenceEquals(Rows[i], rows[i])) continue;
                var old = Rows.IndexOf(rows[i]); if (old >= 0) Rows.Move(old, i); else Rows.Insert(i, rows[i]);
            }
            while (Rows.Count > rows.Count) Rows.RemoveAt(Rows.Count - 1);
            foreach (var key in _rowCache.Keys.Where(key => !nodes.ContainsKey(key)).ToArray()) _rowCache.Remove(key);
        }
        finally { _refreshing = false; }
        Changed?.Invoke(this, EventArgs.Empty);
    }
    private void NodeChanged(object? sender, AvaloniaPropertyChangedEventArgs e) => Refresh();
    private void ChildrenChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) => Refresh();
    /// <summary>Provides set expanded async.</summary>
    public async Task<bool> SetExpandedAsync(HierarchyNode node, bool expanded)
    {
        if (_disposed || !_parents.ContainsKey(node)) return false;
        if (!expanded) { if (_loads.TryGetValue(node, out var pending)) pending.Cancel(); ExpandedKeys.Remove(node.Key); return true; }
        if (!ExpandedKeys.Contains(node.Key)) ExpandedKeys.Add(node.Key);
        if (node.HasUnloadedChildren && node.LoadChildrenAsync is not null) return await LoadChildrenAsync(node);
        return true;
    }
    /// <summary>Provides load children async.</summary>
    public async Task<bool> LoadChildrenAsync(HierarchyNode node)
    {
        if (_disposed || node.LoadChildrenAsync is not { } loader || !_parents.ContainsKey(node) || node.IsLoading) return false;
        var cancellation = new CancellationTokenSource(); _loads[node] = cancellation; node.IsLoading = true; node.LoadError = null; Changed?.Invoke(this, EventArgs.Empty);
        try
        {
            var children = await loader(node, cancellation.Token);
            if (_disposed || cancellation.IsCancellationRequested || !_parents.ContainsKey(node)) return false;
            var keys = new HashSet<object>(_nodes.Keys); foreach (var old in Descendants(node)) keys.Remove(old.Key);
            void Validate(HierarchyNode child) { if (!keys.Add(child.Key)) throw new ArgumentException("Loaded children contain duplicate keys or a cycle."); foreach (var nested in child.Children) Validate(nested); }
            foreach (var child in children) Validate(child);
            _refreshing = true;
            try { node.Children.Clear(); foreach (var child in children) node.Children.Add(child); node.HasUnloadedChildren = false; }
            finally { _refreshing = false; }
            Refresh(); return true;
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested) { return false; }
        catch (Exception error) { if (!cancellation.IsCancellationRequested) node.LoadError = error.Message; return false; }
        finally { node.IsLoading = false; if (_loads.GetValueOrDefault(node) == cancellation) _loads.Remove(node); cancellation.Dispose(); Changed?.Invoke(this, EventArgs.Empty); }
    }
    private IEnumerable<HierarchyNode> Descendants(HierarchyNode node) => node.Children.SelectMany(child => new[] { child }.Concat(Descendants(child)));
    /// <summary>Provides is selected.</summary>
    public bool IsSelected(HierarchyNode node)
    {
        if (!node.IsSelectable) return false;
        if (SelectionMode != HierarchySelectionMode.Subtree) return SelectedKeys.Contains(node.Key);
        for (var current = node; current is not null; current = ParentOf(current))
        { if (ExcludedKeys.Contains(current.Key)) return false; if (SelectedKeys.Contains(current.Key)) return true; }
        return false;
    }
    /// <summary>Provides check state.</summary>
    public bool? CheckState(HierarchyNode node)
    {
        if (SelectionMode != HierarchySelectionMode.Subtree) return IsSelected(node);
        var states = new[] { node }.Concat(Descendants(node)).Where(item => item.IsSelectable).Select(IsSelected).Distinct().Take(2).ToArray();
        return states.Length > 1 ? null : states.Length == 1 && states[0];
    }
    /// <summary>Provides select.</summary>
    public bool Select(HierarchyNode node, bool selected = true)
    {
        if (_disposed || IsReadOnly || !node.IsSelectable || !_parents.ContainsKey(node) || SelectionMode == HierarchySelectionMode.Leaf && node.CanExpand) return false;
        _changingSelection = true;
        try
        {
            if (SelectionMode == HierarchySelectionMode.Single) { SelectedKeys.Clear(); if (selected) SelectedKeys.Add(node.Key); }
            else if (SelectionMode == HierarchySelectionMode.Subtree)
            {
                foreach (var item in new[] { node }.Concat(Descendants(node))) { SelectedKeys.Remove(item.Key); ExcludedKeys.Remove(item.Key); }
                if (selected) SelectedKeys.Add(node.Key);
                else ExcludedKeys.Add(node.Key);
            }
            else if (selected) { if (!SelectedKeys.Contains(node.Key)) SelectedKeys.Add(node.Key); } else SelectedKeys.Remove(node.Key);
        }
        finally { _changingSelection = false; }
        SelectionMutated(); return true;
    }
    /// <summary>Provides cancel loads.</summary>
    public void CancelLoads() { foreach (var cancellation in _loads.Values) cancellation.Cancel(); }
    /// <summary>Provides dispose.</summary>
    public void Dispose()
    {
        if (_disposed) return; _disposed = true; CancelLoads();
        foreach (var node in _observed) { node.PropertyChanged -= NodeChanged; node.Children.CollectionChanged -= ChildrenChanged; }
        _observed.Clear();
    }
}
