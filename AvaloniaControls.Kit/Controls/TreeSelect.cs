using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A virtualized, searchable presentation of a shared HierarchyModel.</summary>
public class HierarchicalTree : UserControl
{
    /// <summary>Identifies model property.</summary>
    public static readonly StyledProperty<HierarchyModel?> ModelProperty = AvaloniaProperty.Register<HierarchicalTree, HierarchyModel?>(nameof(Model));
    /// <summary>Provides model.</summary>
    public HierarchyModel Model { get => GetValue(ModelProperty) ?? _defaultModel; set => SetValue(ModelProperty, value); }
    /// <summary>Provides tree select.</summary>
    public event EventHandler<HierarchyNodeEventArgs>? NodeInvoked;
    /// <summary>Focus the search field after its popup has opened.</summary>
    public void FocusSearch() => Avalonia.Threading.Dispatcher.UIThread.Post(() => _search.Focus(), Avalonia.Threading.DispatcherPriority.Loaded);
    private readonly HierarchyModel _defaultModel = new();
    private readonly TextField _search = new() { Watermark = "Search loaded nodes", IsClearable = true };
    private readonly List _list = new() { MinHeight = 120, ShowDividers = false, IsDense = true, DisableGutters = true };
    private readonly TextBlock _status = new();
    private HierarchyModel? _observed;
    /// <summary>Provides hierarchical tree.</summary>
    public HierarchicalTree()
    {
        var body = new Grid { RowDefinitions = new RowDefinitions("Auto,*,Auto"), RowSpacing = 6 };
        body.Children.Add(_search); Grid.SetRow(_list, 1); body.Children.Add(_list); Grid.SetRow(_status, 2); body.Children.Add(_status); Content = body;
        _search.PropertyChanged += (_, e) => { if (e.Property == TextField.TextProperty && Model.SearchText != (_search.Text ?? "")) Model.SearchText = _search.Text ?? ""; };
        _list.ItemTemplate = new FuncDataTemplate<HierarchyRow>((row, _) => row is null ? null : new HierarchyRowPresenter(Model, row, Invoke));
        _list.AddHandler(KeyDownEvent, OnTreeKeyDown, RoutingStrategies.Tunnel);
        Avalonia.Automation.AutomationProperties.SetName(_search, "Search loaded hierarchy");
        Observe(Model);
    }
    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    { base.OnPropertyChanged(change); if (change.Property == ModelProperty) Observe(Model); }
    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) { base.OnAttachedToVisualTree(e); Observe(Model); }
    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) { Observe(null); base.OnDetachedFromVisualTree(e); }
    private void Observe(HierarchyModel? model)
    {
        if (_observed is not null) _observed.Changed -= Changed;
        _observed = model; if (model is null) return; model.Changed += Changed; model.Refresh(); Changed(this, EventArgs.Empty);
    }
    private void Changed(object? sender, EventArgs e)
    {
        _list.ItemsSource = Model.Rows; if (_search.Text != Model.SearchText) _search.Text = Model.SearchText;
        _status.Text = Model.Rows.Count == 0 ? "No loaded nodes match." : $"{Model.Rows.Count} visible nodes";
    }
    private void Invoke(HierarchyNode node)
    {
        if (!IsEffectivelyEnabled || !Model.Select(node, Model.SelectionMode == HierarchySelectionMode.Single || Model.CheckState(node) != true)) return;
        NodeInvoked?.Invoke(this, new(node));
    }
    private async void OnTreeKeyDown(object? sender, KeyEventArgs e)
    {
        if (!IsEffectivelyEnabled || _list.SelectedItem is not HierarchyRow row) return;
        if (e.Key is Key.Space or Key.Enter) { Invoke(row.Node); e.Handled = true; }
        else if (e.Key == Key.Right)
        {
            e.Handled = true;
            if (!Model.IsExpanded(row.Node) || row.Node.HasUnloadedChildren) await Model.SetExpandedAsync(row.Node, true);
            else if (row.Node.Children.FirstOrDefault() is { } child) FocusNode(child);
        }
        else if (e.Key == Key.Left)
        {
            e.Handled = true;
            if (Model.IsExpanded(row.Node) && Model.SearchText.Length == 0 && Model.FilterPredicate is null) await Model.SetExpandedAsync(row.Node, false);
            else if (Model.ParentOf(row.Node) is { } parent) FocusNode(parent);
        }
    }
    private void FocusNode(HierarchyNode node)
    { var row = Model.Rows.FirstOrDefault(row => ReferenceEquals(row.Node, node)); if (row is null) return; _list.SelectedItem = row; _list.ScrollIntoView(row); _list.Focus(); }
}
/// <summary>Provides hierarchy node event args.</summary>
public sealed class HierarchyNodeEventArgs(HierarchyNode node) : EventArgs
{
    /// <summary>Provides node.</summary>
    public HierarchyNode Node { get; } = node;
}
/// <summary>A field popup for choosing stable keys from a loaded or lazy hierarchy.</summary>
public class TreeSelect : UserControl
{
    /// <summary>Identifies model property.</summary>
    public static readonly StyledProperty<HierarchyModel?> ModelProperty = AvaloniaProperty.Register<TreeSelect, HierarchyModel?>(nameof(Model));
    /// <summary>Identifies selected key property.</summary>
    public static readonly StyledProperty<object?> SelectedKeyProperty = AvaloniaProperty.Register<TreeSelect, object?>(nameof(SelectedKey), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    /// <summary>Identifies selection mode property.</summary>
    public static readonly StyledProperty<HierarchySelectionMode> SelectionModeProperty = AvaloniaProperty.Register<TreeSelect, HierarchySelectionMode>(nameof(SelectionMode));
    /// <summary>Identifies is read only property.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty = AvaloniaProperty.Register<TreeSelect, bool>(nameof(IsReadOnly));
    /// <summary>Identifies error text property.</summary>
    public static readonly StyledProperty<string?> ErrorTextProperty = AvaloniaProperty.Register<TreeSelect, string?>(nameof(ErrorText));
    /// <summary>Identifies placeholder property.</summary>
    public static readonly StyledProperty<string> PlaceholderProperty = AvaloniaProperty.Register<TreeSelect, string>(nameof(Placeholder), "Choose a node");
    /// <summary>Provides model.</summary>
    public HierarchyModel Model { get => GetValue(ModelProperty) ?? _defaultModel; set => SetValue(ModelProperty, value); }
    /// <summary>Provides selected key.</summary>
    public object? SelectedKey { get => GetValue(SelectedKeyProperty); set => SetValue(SelectedKeyProperty, value); }
    /// <summary>Provides selection mode.</summary>
    public HierarchySelectionMode SelectionMode { get => GetValue(SelectionModeProperty); set => SetValue(SelectionModeProperty, value); }
    /// <summary>Provides is read only.</summary>
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }
    /// <summary>Provides error text.</summary>
    public string? ErrorText { get => GetValue(ErrorTextProperty); set => SetValue(ErrorTextProperty, value); }
    /// <summary>Provides placeholder.</summary>
    public string Placeholder { get => GetValue(PlaceholderProperty); set => SetValue(PlaceholderProperty, value); }
    /// <summary>Provides tree select.</summary>
    public event EventHandler? SelectionChanged;
    private readonly HierarchyModel _defaultModel = new();
    private readonly Button _open = new() { HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left, Variant = ButtonVariant.Outlined };
    private readonly Button _clear = new() { Content = "Clear", Variant = ButtonVariant.Text };
    private readonly HierarchicalTree _tree = new() { Width = 360, Height = 360 };
    private readonly TextBlock _error = new() { TextWrapping = Avalonia.Media.TextWrapping.Wrap };
    private readonly Popup _popup;
    private HierarchyModel? _observed;
    private bool _syncing;
    /// <summary>Provides tree select.</summary>
    public TreeSelect()
    {
        var line = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), ColumnSpacing = 6 }; line.Children.Add(_open); Grid.SetColumn(_clear, 1); line.Children.Add(_clear);
        var panel = new Border { Child = _tree, Padding = new Thickness(10), CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(1) };
        panel.Bind(Border.BackgroundProperty, this.GetResourceObservable("KitBrushSurfaceRaised")); panel.Bind(Border.BorderBrushProperty, this.GetResourceObservable("KitBrushOutline"));
        _popup = new Popup { PlacementTarget = _open, Placement = PlacementMode.Bottom, IsLightDismissEnabled = true, Child = panel };
        var body = new StackPanel { Spacing = 4 }; body.Children.Add(line); body.Children.Add(_error); body.Children.Add(_popup); Content = body;
        _open.Click += (_, _) => { if (!IsReadOnly) { _popup.IsOpen = !_popup.IsOpen; if (_popup.IsOpen) _tree.FocusSearch(); } };
        _clear.Click += (_, _) => { if (IsReadOnly) return; Model.SelectedKeys.Clear(); Model.ExcludedKeys.Clear(); SetCurrentValue(SelectedKeyProperty, null); };
        _tree.NodeInvoked += (_, _) => { if (SelectionMode == HierarchySelectionMode.Single) { _popup.IsOpen = false; _open.Focus(); } };
        AddHandler(KeyDownEvent, (_, e) => { if (e.Key == Key.Escape && _popup.IsOpen) { _popup.IsOpen = false; _open.Focus(); e.Handled = true; } }, RoutingStrategies.Tunnel);
        Observe(Model); Update();
        Avalonia.Automation.AutomationProperties.SetName(_clear, "Clear hierarchy selection");
    }
    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ModelProperty) { if (!IsSet(SelectionModeProperty)) SetCurrentValue(SelectionModeProperty, Model.SelectionMode); Observe(Model);
            if (SelectionMode == HierarchySelectionMode.Single && IsSet(SelectedKeyProperty))
            {
                var key = SelectedKey; _syncing = true;
                try { Model.SelectedKeys.Clear(); if (key is not null) Model.SelectedKeys.Add(key); }
                finally { _syncing = false; }
                Update();
            }
            else ModelSelected(this, EventArgs.Empty);
        }
        if (change.Property == SelectionModeProperty) Model.SelectionMode = SelectionMode;
        if (change.Property == SelectedKeyProperty && !_syncing && SelectionMode == HierarchySelectionMode.Single)
        { _syncing = true; try { Model.SelectedKeys.Clear(); if (SelectedKey is { } key) Model.SelectedKeys.Add(key); } finally { _syncing = false; } }
        if (change.Property == IsReadOnlyProperty) { Model.IsReadOnly = IsReadOnly; if (IsReadOnly) _popup.IsOpen = false; }
        if (change.Property == ErrorTextProperty || change.Property == PlaceholderProperty || change.Property == SelectedKeyProperty || change.Property == IsReadOnlyProperty) Update();
    }
    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) { base.OnAttachedToVisualTree(e); Observe(Model); }
    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) { _popup.IsOpen = false; Observe(null); base.OnDetachedFromVisualTree(e); }
    private void Observe(HierarchyModel? model)
    {
        if (_observed is not null) { _observed.Changed -= ModelChanged; _observed.SelectionChanged -= ModelSelected; }
        _observed = model; if (model is null) return;
        model.SelectionMode = SelectionMode; model.IsReadOnly = IsReadOnly; _tree.Model = model;
        model.Changed += ModelChanged; model.SelectionChanged += ModelSelected; Update();
    }
    private void ModelChanged(object? sender, EventArgs e) => Update();
    private void ModelSelected(object? sender, EventArgs e)
    {
        if (!_syncing) { _syncing = true; try { SetCurrentValue(SelectedKeyProperty, SelectionMode == HierarchySelectionMode.Single ? Model.SelectedKeys.FirstOrDefault() : null); } finally { _syncing = false; } }
        Update(); SelectionChanged?.Invoke(this, EventArgs.Empty);
    }
    private void Update()
    {
        _open.Content = Model.SelectedKeys.Count == 0 ? Placeholder : string.Join(", ", Model.SelectedKeys.Take(3).Select(key => Model.Find(key)?.Label ?? key.ToString())) + (Model.SelectedKeys.Count > 3 ? $" +{Model.SelectedKeys.Count - 3}" : "");
        _clear.IsEnabled = !IsReadOnly && Model.SelectedKeys.Count > 0; _error.Text = ErrorText;
        Avalonia.Automation.AutomationProperties.SetName(_open, _open.Content?.ToString());
    }
}
internal sealed class HierarchyRowPresenter : UserControl
{
    private readonly HierarchyModel _model;
    private readonly HierarchyRow _row;
    private readonly Button _expand = new() { MinWidth = 28, Padding = new Thickness(3), Variant = ButtonVariant.Text, Size = ControlSize.Small };
    private readonly CheckBox _check = new();
    private readonly Button _label = new() { HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left, Padding = new Thickness(4), Variant = ButtonVariant.Text, Size = ControlSize.Small };
    private readonly Button _retry = new() { Content = "Retry", IsVisible = false, Variant = ButtonVariant.Outlined, Size = ControlSize.Small };
    private readonly TextBlock _error = new() { TextWrapping = Avalonia.Media.TextWrapping.Wrap };
    private bool _syncing;
    internal HierarchyRowPresenter(HierarchyModel model, HierarchyRow row, Action<HierarchyNode>? invoke = null)
    {
        _model = model; _row = row;
        var line = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,Auto,*,Auto"), ColumnSpacing = 4, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center };
        foreach (var part in new Control[] { _expand, _check, _label, _retry }) part.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center;
        line.Children.Add(_expand); Grid.SetColumn(_check, 1); line.Children.Add(_check); Grid.SetColumn(_label, 2); line.Children.Add(_label); Grid.SetColumn(_retry, 3); line.Children.Add(_retry);
        var body = new StackPanel(); body.Children.Add(line); body.Children.Add(_error); Content = body;
        _expand.Click += async (_, _) => await model.SetExpandedAsync(row.Node, row.Node.HasUnloadedChildren || !model.IsExpanded(row.Node));
        _retry.Click += async (_, _) => await model.LoadChildrenAsync(row.Node);
        _label.Click += (_, _) => { if (invoke is not null) invoke(row.Node); else model.Select(row.Node, model.SelectionMode == HierarchySelectionMode.Single || model.CheckState(row.Node) != true); };
        _check.IsCheckedChanged += (_, _) => { if (!_syncing) model.Select(row.Node, _check.IsChecked == true); };
        Update();
    }
    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) { base.OnAttachedToVisualTree(e); _model.Changed += Changed; Update(); }
    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) { _model.Changed -= Changed; base.OnDetachedFromVisualTree(e); }
    private void Changed(object? sender, EventArgs e) => Update();
    private void Update()
    {
        _syncing = true;
        try
        {
            Margin = new Thickness(_row.Depth * 18, 0, 0, 0); _label.Content = _row.Node.Label;
            _expand.Content = _row.Node.IsLoading ? "…" : _model.IsExpanded(_row.Node) ? "⌄" : "›";
            _expand.IsVisible = _row.Node.CanExpand; _expand.IsEnabled = !_row.Node.IsLoading;
            _check.IsVisible = _model.SelectionMode != HierarchySelectionMode.Single; _check.IsThreeState = true; _check.IsChecked = _model.CheckState(_row.Node);
            _check.IsEnabled = !_model.IsReadOnly && _row.Node.IsSelectable && (_model.SelectionMode != HierarchySelectionMode.Leaf || !_row.Node.CanExpand);
            _label.IsEnabled = !_model.IsReadOnly && _row.Node.IsSelectable;
            _error.Text = _row.Node.LoadError; _error.IsVisible = !string.IsNullOrEmpty(_row.Node.LoadError); _retry.IsVisible = _row.Node.LoadError is not null;
            Avalonia.Automation.AutomationProperties.SetName(_expand, (_model.IsExpanded(_row.Node) ? "Collapse " : "Expand ") + _row.Node.Label);
            Avalonia.Automation.AutomationProperties.SetName(_check, "Select " + _row.Node.Label);
            Avalonia.Automation.AutomationProperties.SetHelpText(this, $"Level {_row.Depth + 1}. " + (_row.Node.HasUnloadedChildren ? "Children not loaded." : ""));
        }
        finally { _syncing = false; }
    }
}
