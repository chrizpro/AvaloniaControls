using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Provides tree node. depth.</summary>
public partial class TreeNode
{
    /// <summary>Identifies the ShowCheckBox property.</summary>
    public static readonly StyledProperty<bool> ShowCheckBoxProperty = AvaloniaProperty.Register<TreeNode, bool>(nameof(ShowCheckBox), inherits: true);
    /// <summary>Identifies the IsChecked property.</summary>
    public static readonly StyledProperty<bool?> IsCheckedProperty = AvaloniaProperty.Register<TreeNode, bool?>(nameof(IsChecked), false, defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    /// <summary>Identifies the PropagateChecks property.</summary>
    public static readonly StyledProperty<bool> PropagateChecksProperty = AvaloniaProperty.Register<TreeNode, bool>(nameof(PropagateChecks), true, inherits: true);
    /// <summary>Identifies the CanRename property.</summary>
    public static readonly StyledProperty<bool> CanRenameProperty = AvaloniaProperty.Register<TreeNode, bool>(nameof(CanRename));
    /// <summary>Identifies the IsLoading property.</summary>
    public static readonly DirectProperty<TreeNode, bool> IsLoadingProperty = AvaloniaProperty.RegisterDirect<TreeNode, bool>(nameof(IsLoading), node => node.IsLoading);
    /// <summary>Identifies the LoadError property.</summary>
    public static readonly DirectProperty<TreeNode, string?> LoadErrorProperty = AvaloniaProperty.RegisterDirect<TreeNode, string?>(nameof(LoadError), node => node.LoadError);
    /// <summary>Provides show check box.</summary>
    public bool ShowCheckBox { get => GetValue(ShowCheckBoxProperty); set => SetValue(ShowCheckBoxProperty, value); }
    /// <summary>Provides is checked.</summary>
    public bool? IsChecked { get => GetValue(IsCheckedProperty); set => SetValue(IsCheckedProperty, value); }
    /// <summary>Provides propagate checks.</summary>
    public bool PropagateChecks { get => GetValue(PropagateChecksProperty); set => SetValue(PropagateChecksProperty, value); }
    /// <summary>Provides can rename.</summary>
    public bool CanRename { get => GetValue(CanRenameProperty); set => SetValue(CanRenameProperty, value); }
    /// <summary>Provides key.</summary>
    public object? Key { get; set; }
    /// <summary>Provides load children async.</summary>
    private Func<TreeNode, CancellationToken, Task<IReadOnlyList<object>>>? _childrenLoader;
    /// <summary>Loads children on expansion; a placeholder preserves the native expand affordance.</summary>
    public Func<TreeNode, CancellationToken, Task<IReadOnlyList<object>>>? LoadChildrenAsync
    {
        get => _childrenLoader;
        set { _childrenLoader = value; _childrenLoaded = false; if (value is not null && Items.Count == 0 && ItemsSource is null) Items.Add(new TreeNode { Header = "Loading…", IsEnabled = false }); }
    }
    /// <summary>Provides rename validator.</summary>
    public Func<string, string?>? RenameValidator { get; set; }
    /// <summary>Provides save label async.</summary>
    public Func<string, CancellationToken, Task<string?>>? SaveLabelAsync { get; set; }
    /// <summary>Provides can receive node.</summary>
    public Func<TreeNode, int, bool>? CanReceiveNode { get; set; }
    /// <summary>Provides is loading.</summary>
    public bool IsLoading { get => _isLoading; private set => SetAndRaise(IsLoadingProperty, ref _isLoading, value); }
    /// <summary>Provides load error.</summary>
    public string? LoadError { get => _loadError; private set => SetAndRaise(LoadErrorProperty, ref _loadError, value); }
    /// <summary>Provides is renaming.</summary>
    public bool IsRenaming { get; private set; }
    /// <summary>Provides check changed.</summary>
    public event EventHandler? CheckChanged;
    /// <summary>Provides label changed.</summary>
    public event EventHandler? LabelChanged;
    /// <summary>Provides children loaded.</summary>
    public event EventHandler? ChildrenLoaded;
    private bool _isLoading, _childrenLoaded, _syncingChecks;
    private string? _loadError;
    private CancellationTokenSource? _childrenCancellation, _renameCancellation;
    private TextField? _renameEntry;
    private bool _parentCheck;
    private IEnumerable<TreeNode> ChildNodes => Items.OfType<TreeNode>().Concat(GetRealizedContainers().OfType<TreeNode>()).Distinct();
    /// <summary>Provides load children.</summary>
    public async Task LoadChildren(bool reload = false)
    {
        if (IsLoading || _childrenLoaded && !reload || LoadChildrenAsync is not { } loader) return;
        _childrenCancellation?.Cancel(); _childrenCancellation?.Dispose();
        var token = (_childrenCancellation = new CancellationTokenSource()).Token;
        IsLoading = true; LoadError = null;
        try
        {
            var items = await loader(this, token);
            if (token.IsCancellationRequested) return;
            if (ItemsSource is null) Items.Clear();
            SetCurrentValue(ItemsSourceProperty, items); _childrenLoaded = true;
            if (PropagateChecks && IsChecked is { } value) foreach (var child in ChildNodes) child.SetCurrentValue(IsCheckedProperty, value);
            ChildrenLoaded?.Invoke(this, EventArgs.Empty);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception error) { LoadError = error.Message; }
        finally { IsLoading = false; }
    }
    private void UpdateTreeDepth(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == IsExpandedProperty && IsExpanded) _ = LoadChildren();
        if (change.Property == ShowCheckBoxProperty) PseudoClasses.Set(":checkable", ShowCheckBox);
        if (change.Property != IsCheckedProperty || _syncingChecks) return;
        _syncingChecks = true;
        try
        {
            if (PropagateChecks && !_parentCheck && IsChecked is { } value)
                foreach (var child in ChildNodes) child.SetCurrentValue(IsCheckedProperty, value);
            var parent = this.FindAncestorOfType<TreeNode>();
            if (PropagateChecks && parent is not null && !parent._syncingChecks) parent.UpdateCheckFromChildren();
        }
        finally { _syncingChecks = false; }
        CheckChanged?.Invoke(this, EventArgs.Empty);
    }
    private void UpdateCheckFromChildren()
    {
        var children = ChildNodes.ToArray(); if (children.Length == 0) return;
        _parentCheck = true;
        try { SetCurrentValue(IsCheckedProperty, children.All(child => child.IsChecked == true) ? true : children.All(child => child.IsChecked == false) ? false : null); }
        finally { _parentCheck = false; }
    }
    /// <summary>Provides on apply template.</summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        if (_renameEntry is not null) _renameEntry.KeyDown -= OnRenameKeyDown;
        _renameEntry = e.NameScope.Find<TextField>("PART_Rename");
        if (_renameEntry is not null) _renameEntry.KeyDown += OnRenameKeyDown;
        PseudoClasses.Set(":checkable", ShowCheckBox);
    }
    /// <summary>Provides begin rename.</summary>
    public bool BeginRename()
    {
        if (!CanRename || !IsEffectivelyEnabled || _renameEntry is null) return false;
        IsRenaming = true; PseudoClasses.Set(":renaming", true);
        _renameEntry.Text = Header?.ToString(); _renameEntry.ErrorText = null; _renameEntry.Focus(); _renameEntry.SelectAll(); return true;
    }
    /// <summary>Provides commit rename.</summary>
    public async Task<bool> CommitRename(CancellationToken cancellationToken = default)
    {
        if (!IsRenaming || !CanRename || !IsEffectivelyEnabled || _renameEntry is null) return false;
        var label = _renameEntry.Text ?? ""; var error = RenameValidator?.Invoke(label);
        if (!string.IsNullOrEmpty(error)) { _renameEntry.ErrorText = error; return false; }
        _renameCancellation?.Cancel(); _renameCancellation?.Dispose();
        var token = (_renameCancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken)).Token;
        try
        {
            if (SaveLabelAsync is { } save) error = await save(label, token);
            if (token.IsCancellationRequested || !IsRenaming || _renameEntry.Text != label) return false;
            if (!string.IsNullOrEmpty(error)) { _renameEntry.ErrorText = error; return false; }
            SetCurrentValue(HeaderProperty, label); CancelRename(); LabelChanged?.Invoke(this, EventArgs.Empty); return true;
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { return false; }
        catch (Exception exception) { _renameEntry.ErrorText = exception.Message; return false; }
    }
    /// <summary>Provides cancel rename.</summary>
    public void CancelRename() { _renameCancellation?.Cancel(); IsRenaming = false; PseudoClasses.Set(":renaming", false); Focus(); }
    private async void OnRenameKeyDown(object? sender, KeyEventArgs e)
    { if (e.Key == Avalonia.Input.Key.Escape) { CancelRename(); e.Handled = true; } else if (e.Key == Avalonia.Input.Key.Enter) { e.Handled = true; await CommitRename(); } }
    /// <summary>Provides on key down.</summary>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key == Avalonia.Input.Key.F2 && !IsRenaming) { e.Handled = BeginRename(); return; }
        if (e.Key == Avalonia.Input.Key.Space && ShowCheckBox && !IsRenaming) { SetCurrentValue(IsCheckedProperty, IsChecked != true); e.Handled = true; return; }
        base.OnKeyDown(e);
    }
    /// <summary>Provides on detached from visual tree.</summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    { _childrenCancellation?.Cancel(); _renameCancellation?.Cancel(); base.OnDetachedFromVisualTree(e); }
    /// <summary>Provides move to.</summary>
    public bool MoveTo(TreeNode newParent, int index)
    {
        ArgumentNullException.ThrowIfNull(newParent);
        if (!IsEffectivelyEnabled || !newParent.IsEffectivelyEnabled || ContainsNode(this, newParent) || newParent.GetVisualAncestors().Contains(this) || newParent.CanReceiveNode?.Invoke(this, index) == false || newParent.ItemsSource is not null) return false;
        // Data-bound hierarchies must move through their model; mutable node collections can be moved directly.
        var oldParent = this.FindAncestorOfType<TreeNode>(); var tree = this.FindAncestorOfType<Tree>();
        if (oldParent?.ItemsSource is not null || oldParent is null && tree?.ItemsSource is not null) return false;
        var oldItems = oldParent?.Items ?? tree?.Items;
        if (oldItems is null || !oldItems.Contains(this) || index < 0 || index > newParent.Items.Count) return false;
        oldItems.Remove(this); newParent.Items.Insert(Math.Min(index, newParent.Items.Count), this);
        oldParent?.UpdateCheckFromChildren(); newParent.UpdateCheckFromChildren(); return true;
    }
    private static bool ContainsNode(TreeNode root, TreeNode candidate)
    {
        var pending = new Stack<TreeNode>(); var seen = new HashSet<TreeNode>(); pending.Push(root);
        while (pending.TryPop(out var node))
        {
            if (!seen.Add(node)) continue;
            if (ReferenceEquals(node, candidate)) return true;
            foreach (var child in node.Items.OfType<TreeNode>()) pending.Push(child);
        }
        return false;
    }
}

