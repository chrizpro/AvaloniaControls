using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Provides data view layout.</summary>
public enum DataViewLayout
{
    /// <summary>A native virtualized vertical list.</summary>
    List,
    /// <summary>A wrapping tile layout; this mode is not virtualized.</summary>
    Tiles,
}
/// <summary>Searchable selectable cards/lists with shared local/remote queries and explicit load states.</summary>
public class DataView : UserControl
{
    /// <summary>Identifies model property.</summary>
    public static readonly StyledProperty<DataCollectionModel?> ModelProperty = AvaloniaProperty.Register<DataView, DataCollectionModel?>(nameof(Model));
    /// <summary>Identifies item template property.</summary>
    public static readonly StyledProperty<IDataTemplate?> ItemTemplateProperty = AvaloniaProperty.Register<DataView, IDataTemplate?>(nameof(ItemTemplate));
    /// <summary>Identifies layout property.</summary>
    public static readonly StyledProperty<DataViewLayout> LayoutProperty = AvaloniaProperty.Register<DataView, DataViewLayout>(nameof(Layout));
    /// <summary>Identifies incremental loading property.</summary>
    public static readonly StyledProperty<bool> IncrementalLoadingProperty = AvaloniaProperty.Register<DataView, bool>(nameof(IncrementalLoading));
    /// <summary>Identifies is read only property.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty = AvaloniaProperty.Register<DataView, bool>(nameof(IsReadOnly));
    /// <summary>Identifies is multiple property.</summary>
    public static readonly StyledProperty<bool> IsMultipleProperty = AvaloniaProperty.Register<DataView, bool>(nameof(IsMultiple));
    /// <summary>Provides model.</summary>
    public DataCollectionModel Model { get => GetValue(ModelProperty) ?? _defaultModel; set => SetValue(ModelProperty, value); }
    /// <summary>Provides item template.</summary>
    public IDataTemplate? ItemTemplate { get => GetValue(ItemTemplateProperty); set => SetValue(ItemTemplateProperty, value); }
    /// <summary>Provides layout.</summary>
    public DataViewLayout Layout { get => GetValue(LayoutProperty); set => SetValue(LayoutProperty, value); }
    /// <summary>Provides incremental loading.</summary>
    public bool IncrementalLoading { get => GetValue(IncrementalLoadingProperty); set => SetValue(IncrementalLoadingProperty, value); }
    /// <summary>Provides is read only.</summary>
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }
    /// <summary>Provides is multiple.</summary>
    public bool IsMultiple { get => GetValue(IsMultipleProperty); set => SetValue(IsMultipleProperty, value); }
    /// <summary>Pixel threshold for automatic forward incremental loading; null selects manual loading.</summary>
    public double? AutoLoadThreshold { get; set; }
    private readonly DataCollectionModel _defaultModel = new();
    private readonly TextField _search = new() { Watermark = "Search", IsClearable = true };
    private readonly List _list = new() { MinHeight = 120 };
    private readonly DataPaginator _pager = new();
    private readonly TextBlock _status = new() { TextWrapping = Avalonia.Media.TextWrapping.Wrap };
    private readonly Button _retry = new() { Content = "Retry" }, _more = new() { Content = "Load more" }, _previous = new() { Content = "Load previous" }, _cancel = new() { Content = "Cancel loading" };
    private DataCollectionModel? _observed;
    private ScrollViewer? _scroll;
    private bool _syncing;
    /// <summary>Provides data view.</summary>
    public DataView()
    {
        var body = new Grid { RowDefinitions = new RowDefinitions("Auto,*,Auto,Auto"), RowSpacing = 8, ClipToBounds = true }; body.Children.Add(_search); Grid.SetRow(_list, 1); body.Children.Add(_list);
        var status = new StackPanel { Spacing = 6 }; status.Children.Add(_status); var actions = new WrapPanel(); foreach (var action in new[] { _previous, _more, _retry, _cancel }) { action.Margin = new Thickness(0, 0, 6, 0); actions.Children.Add(action); } status.Children.Add(actions); Grid.SetRow(status, 2); body.Children.Add(status); Grid.SetRow(_pager, 3); body.Children.Add(_pager); Content = body;
        _search.PropertyChanged += (_, e) => { if (!_syncing && e.Property == TextField.TextProperty) Model.SearchText = _search.Text; };
        _list.SelectionChanged += Selected; _list.TemplateApplied += (_, _) => ObserveScroll();
        _pager.PageRequested += (_, _) => { if (_syncing) return; Model.PageSize = _pager.PageSize; Model.PageIndex = _pager.PageIndex; };
        _more.Click += async (_, _) => await Model.LoadNextAsync(); _previous.Click += async (_, _) => await LoadPreviousAsync();
        _retry.Click += async (_, _) => await Model.RetryAsync(); _cancel.Click += (_, _) => Model.CancelLoad();
        Avalonia.Automation.AutomationProperties.SetLiveSetting(_status, Avalonia.Automation.AutomationLiveSetting.Polite);
        UpdateItemsPanel(); Observe(Model);
    }
    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change); if (change.Property == ModelProperty) Observe(Model);
        if (change.Property == ItemTemplateProperty) _list.ItemTemplate = ItemTemplate;
        if (change.Property == LayoutProperty) UpdateItemsPanel();
        if (change.Property == IncrementalLoadingProperty || change.Property == IsMultipleProperty || change.Property == IsReadOnlyProperty) Update();
    }
    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) { base.OnAttachedToVisualTree(e); Observe(Model); ObserveScroll(); }
    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) { Observe(null); if (_scroll is not null) _scroll.ScrollChanged -= Scrolled; _scroll = null; base.OnDetachedFromVisualTree(e); }
    private void Observe(DataCollectionModel? model)
    { if (_observed is not null) _observed.Changed -= Changed; _observed = model; if (model is null) return; model.Changed += Changed; Update(); }
    private void Changed(object? sender, EventArgs e) => Update();
    private void UpdateItemsPanel() => _list.ItemsPanel = Layout == DataViewLayout.Tiles ? new FuncTemplate<Panel?>(() => new WrapPanel()) : new FuncTemplate<Panel?>(() => new VirtualizingStackPanel());
    private void Update()
    {
        if (_syncing) return; _syncing = true;
        try
        {
            _search.Text = Model.SearchText; _list.ItemsSource = Model.Items; _list.ItemTemplate = ItemTemplate;
            _list.SelectionMode = IsMultiple ? SelectionMode.Multiple | SelectionMode.Toggle : SelectionMode.Single;
            _list.SelectedItems?.Clear(); foreach (var item in Model.Items.Where(item => Model.SelectedKeys.Contains(Model.ItemKeySelector(item)))) _list.SelectedItems?.Add(item);
            _pager.PageSize = Model.PageSize; _pager.TotalCount = Model.TotalCount; _pager.PageIndex = Model.PageIndex; _pager.HasNextPage = Model.HasNextPage; _pager.IsVisible = !IncrementalLoading;
            _status.Text = Model.IsLoading ? "Loading…" : Model.LoadError ?? (Model.Items.Count == 0 ? "No results." : IncrementalLoading && Model.IsExhausted ? $"{Model.Items.Count} items · no more results" : $"{Model.Items.Count} items");
            _more.IsVisible = _previous.IsVisible = IncrementalLoading; _more.IsEnabled = !Model.IsLoading && Model.HasNextPage; _previous.IsEnabled = !Model.IsLoading && Model.HasPreviousPage;
            _retry.IsVisible = Model.LoadError is not null; _cancel.IsVisible = Model.IsLoading;
        }
        finally { _syncing = false; }
    }
    private void Selected(object? sender, SelectionChangedEventArgs e)
    {
        if (_syncing) return;
        if (IsReadOnly) { Update(); return; }
        _syncing = true;
        try {
        foreach (var item in e.RemovedItems.OfType<object>()) Model.SelectedKeys.Remove(Model.ItemKeySelector(item));
        foreach (var item in e.AddedItems.OfType<object>()) { var key = Model.ItemKeySelector(item); if (!IsMultiple) Model.SelectedKeys.Clear(); if (!Model.SelectedKeys.Contains(key)) Model.SelectedKeys.Add(key); }
        } finally { _syncing = false; }
        Update();
    }
    /// <summary>Provides load previous async.</summary>
    public async Task LoadPreviousAsync()
    {
        var oldItems = Model.Items; var anchor = oldItems.FirstOrDefault(); var oldOffset = _scroll?.Offset ?? default;
        await Model.LoadPreviousAsync();
        if (anchor is null || ReferenceEquals(oldItems, Model.Items)) return;
        await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
        {
            if (_scroll is null) return;
            _list.ScrollIntoView(anchor);
            if (Layout == DataViewLayout.List) _scroll.Offset = new Vector(_scroll.Offset.X, _scroll.Offset.Y + oldOffset.Y);
        }, Avalonia.Threading.DispatcherPriority.Loaded);
    }
    private void ObserveScroll()
    {
        if (_scroll is not null) _scroll.ScrollChanged -= Scrolled;
        _scroll = _list.GetVisualDescendants().OfType<ScrollViewer>().FirstOrDefault(); if (_scroll is not null) _scroll.ScrollChanged += Scrolled;
    }
    private void Scrolled(object? sender, ScrollChangedEventArgs e)
    { if (IncrementalLoading && AutoLoadThreshold is { } threshold && _scroll is not null && _scroll.Extent.Height - _scroll.Viewport.Height - _scroll.Offset.Y <= Math.Max(0, threshold) && Model.LoadError is null) _ = Model.LoadNextAsync(); }
}
