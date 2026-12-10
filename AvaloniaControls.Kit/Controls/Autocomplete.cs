using System.Collections;
using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A field you type into that suggests matches, for one value or several, with independent query, highlight and value state.</summary>
public class Autocomplete : UserControl
{
    /// <summary>Identifies the validation message shown below the editor.</summary>
    public static readonly StyledProperty<string?> ErrorTextProperty = AvaloniaProperty.Register<Autocomplete, string?>(nameof(ErrorText));
    /// <summary>Validation message forwarded to the query field.</summary>
    public string? ErrorText { get => GetValue(ErrorTextProperty); set => SetValue(ErrorTextProperty, value); }
    /// <summary>Identifies the QueryText property.</summary>
    public static readonly StyledProperty<string?> QueryTextProperty = AvaloniaProperty.Register<Autocomplete, string?>(nameof(QueryText), "", defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    /// <summary>Identifies the SelectedItem property.</summary>
    public static readonly StyledProperty<object?> SelectedItemProperty = AvaloniaProperty.Register<Autocomplete, object?>(nameof(SelectedItem), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    /// <summary>Identifies the ItemsSource property.</summary>
    public static readonly StyledProperty<IEnumerable?> ItemsSourceProperty = AvaloniaProperty.Register<Autocomplete, IEnumerable?>(nameof(ItemsSource));
    /// <summary>Identifies the IsReadOnly property.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty = AvaloniaProperty.Register<Autocomplete, bool>(nameof(IsReadOnly));
    /// <summary>Identifies the IsMultiple property.</summary>
    public static readonly StyledProperty<bool> IsMultipleProperty = AvaloniaProperty.Register<Autocomplete, bool>(nameof(IsMultiple));
    /// <summary>Identifies the AllowCustomText property.</summary>
    public static readonly StyledProperty<bool> AllowCustomTextProperty = AvaloniaProperty.Register<Autocomplete, bool>(nameof(AllowCustomText));
    /// <summary>Identifies the Placeholder property.</summary>
    public static readonly StyledProperty<string?> PlaceholderProperty = AvaloniaProperty.Register<Autocomplete, string?>(nameof(Placeholder));
    /// <summary>Identifies the TokenLimit property.</summary>
    public static readonly StyledProperty<int> TokenLimitProperty = AvaloniaProperty.Register<Autocomplete, int>(nameof(TokenLimit), coerce: (_, value) => Math.Max(0, value));
    /// <summary>Defines the maximum accepted number of selections; zero means unlimited.</summary>
    public static readonly StyledProperty<int> MaximumSelectionsProperty = AvaloniaProperty.Register<Autocomplete, int>(nameof(MaximumSelections), coerce: (_, value) => Math.Max(0, value));
    /// <summary>Defines a custom visual for options.</summary>
    public static readonly StyledProperty<IDataTemplate?> OptionTemplateProperty = AvaloniaProperty.Register<Autocomplete, IDataTemplate?>(nameof(OptionTemplate));
    /// <summary>Identifies the IsLoading property.</summary>
    public static readonly DirectProperty<Autocomplete, bool> IsLoadingProperty = AvaloniaProperty.RegisterDirect<Autocomplete, bool>(nameof(IsLoading), select => select.IsLoading);
    /// <summary>Identifies the LoadError property.</summary>
    public static readonly DirectProperty<Autocomplete, string?> LoadErrorProperty = AvaloniaProperty.RegisterDirect<Autocomplete, string?>(nameof(LoadError), select => select.LoadError);
    /// <summary>Identifies the HighlightedItem property.</summary>
    public static readonly DirectProperty<Autocomplete, object?> HighlightedItemProperty = AvaloniaProperty.RegisterDirect<Autocomplete, object?>(nameof(HighlightedItem), select => select.HighlightedItem);
    /// <summary>Provides query text.</summary>
    public string? QueryText { get => GetValue(QueryTextProperty); set => SetValue(QueryTextProperty, value); }
    /// <summary>Provides selected item.</summary>
    public object? SelectedItem { get => GetValue(SelectedItemProperty); set => SetValue(SelectedItemProperty, value); }
    /// <summary>Provides items source.</summary>
    public IEnumerable? ItemsSource { get => GetValue(ItemsSourceProperty); set => SetValue(ItemsSourceProperty, value); }
    /// <summary>Provides is read only.</summary>
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }
    /// <summary>Provides is multiple.</summary>
    public bool IsMultiple { get => GetValue(IsMultipleProperty); set => SetValue(IsMultipleProperty, value); }
    /// <summary>Provides allow custom text.</summary>
    public bool AllowCustomText { get => GetValue(AllowCustomTextProperty); set => SetValue(AllowCustomTextProperty, value); }
    /// <summary>Provides placeholder.</summary>
    public string? Placeholder { get => GetValue(PlaceholderProperty); set => SetValue(PlaceholderProperty, value); }
    /// <summary>Provides token limit.</summary>
    public int TokenLimit { get => GetValue(TokenLimitProperty); set => SetValue(TokenLimitProperty, value); }
    /// <summary>Maximum accepted selections; zero means unlimited. TokenLimit only limits collapsed token presentation.</summary>
    public int MaximumSelections { get => GetValue(MaximumSelectionsProperty); set => SetValue(MaximumSelectionsProperty, value); }
    /// <summary>Custom option presentation, independently of labels used for filtering.</summary>
    public IDataTemplate? OptionTemplate { get => GetValue(OptionTemplateProperty); set => SetValue(OptionTemplateProperty, value); }
    /// <summary>Provides selected items.</summary>
    public ObservableCollection<object> SelectedItems { get; } = [];
    /// <summary>Provides item key selector.</summary>
    public Func<object, object>? ItemKeySelector { get; set; }
    /// <summary>Provides item label selector.</summary>
    public Func<object, string>? ItemLabelSelector { get; set; }
    /// <summary>Provides item group selector.</summary>
    public Func<object, string?>? ItemGroupSelector { get; set; }
    /// <summary>Provides item filter.</summary>
    public Func<object, string, bool>? ItemFilter { get; set; }
    /// <summary>Provides can select item.</summary>
    public Func<object, bool>? CanSelectItem { get; set; }
    /// <summary>Provides custom item factory.</summary>
    public Func<string, object>? CustomItemFactory { get; set; }
    /// <summary>Provides load items async.</summary>
    public Func<string, CancellationToken, Task<IReadOnlyList<object>>>? LoadItemsAsync { get; set; }
    /// <summary>Provides debounce delay.</summary>
    public TimeSpan DebounceDelay { get; set; } = TimeSpan.FromMilliseconds(200);
    /// <summary>Provides select on tab.</summary>
    public bool SelectOnTab { get; set; }
    /// <summary>Opens results when the editor gains focus.</summary>
    public bool OpenOnFocus { get; set; } = true;
    /// <summary>Clears query text when Escape is pressed.</summary>
    public bool ClearOnEscape { get; set; }
    /// <summary>Selects all query text on focus.</summary>
    public bool SelectOnFocus { get; set; }
    /// <summary>Keeps single selection results open after choosing an option.</summary>
    public bool KeepOpenOnSelection { get; set; }
    /// <summary>Automatically highlights the first available result.</summary>
    public bool AutoHighlight { get; set; }
    /// <summary>Provides clear query on selection.</summary>
    public bool ClearQueryOnSelection { get; set; } = true;
    /// <summary>Provides hide selected items.</summary>
    public bool HideSelectedItems { get; set; } = true;
    /// <summary>Provides empty text.</summary>
    public string EmptyText { get; set; } = "No results";
    /// <summary>Provides loading text.</summary>
    public string LoadingText { get; set; } = "Loading…";
    /// <summary>Provides is loading.</summary>
    public bool IsLoading { get => _isLoading; private set => SetAndRaise(IsLoadingProperty, ref _isLoading, value); }
    /// <summary>Provides load error.</summary>
    public string? LoadError { get => _loadError; private set => SetAndRaise(LoadErrorProperty, ref _loadError, value); }
    /// <summary>Provides highlighted item.</summary>
    public object? HighlightedItem { get => _highlightedItem; private set => SetAndRaise(HighlightedItemProperty, ref _highlightedItem, value); }
    /// <summary>Provides selection committed.</summary>
    public event EventHandler<AutocompleteSelectionEventArgs>? SelectionCommitted;
    /// <summary>Provides custom text rejected.</summary>
    public event EventHandler? CustomTextRejected;
    private bool _isLoading, _syncing, _detached;
    private string? _loadError;
    private object? _highlightedItem;
    private CancellationTokenSource? _queryCancellation;
    private long _queryVersion;
    private IReadOnlyList<object>? _loadedItems;
    private bool _expandedTokens;
    private IDataTemplate? _defaultOptionTemplate;
    private readonly TextField _input = new();
    private readonly Avalonia.Controls.ListBox _results = new() { MaxHeight = 280, MinWidth = 220 };
    private readonly WrapPanel _tokens = new() { Orientation = Avalonia.Layout.Orientation.Horizontal };
    private readonly TextBlock _status = new() { Margin = new Thickness(12, 8), TextWrapping = Avalonia.Media.TextWrapping.Wrap };
    private readonly Button _retry = new() { Content = "Retry", IsVisible = false };
    private readonly Popup _popup;

    /// <summary>Defines the <see cref="Variant"/> property.</summary>
    public static readonly StyledProperty<FieldVariant> VariantProperty =
        AvaloniaProperty.Register<Autocomplete, FieldVariant>(nameof(Variant));

    private static readonly IDisposable VariantHook =
        VariantProperty.Changed.AddClassHandler<Autocomplete>((field, change) => field._input.Variant = change.GetNewValue<FieldVariant>());

    /// <summary>Outlined, filled or flushed, the same treatments as <see cref="TextField"/>.</summary>
    public FieldVariant Variant { get => GetValue(VariantProperty); set => SetValue(VariantProperty, value); }

    /// <summary>Creates an autocomplete.</summary>
    public Autocomplete()
    {
        var options = new StackPanel();
        options.Children.Add(_results); options.Children.Add(_status); options.Children.Add(_retry);
        _popup = new Popup { PlacementTarget = _input, Placement = PlacementMode.Bottom, IsLightDismissEnabled = true,
            Child = new Border { Padding = new Thickness(4), Background = Avalonia.Media.Brushes.White, BorderBrush = Avalonia.Media.Brushes.Gray, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(6), Child = options } };
        if (_popup.Child is Border surface)
        {
            surface.Bind(Border.BackgroundProperty, surface.GetResourceObservable("KitBrushSurfaceRaised"));
            surface.Bind(Border.BorderBrushProperty, surface.GetResourceObservable("KitBrushOutline"));
        }
        var body = new StackPanel { Spacing = 4 };
        body.Children.Add(_tokens); body.Children.Add(_input); body.Children.Add(_popup); Content = body;
        _results.ItemTemplate = _defaultOptionTemplate = new FuncDataTemplate<object>((item, _) => new TextBlock { Text = ItemGroupSelector?.Invoke(item) is { Length: > 0 } group ? $"{group} · {Label(item)}" : Label(item), Margin = new Thickness(8, 6) });
        _input.PropertyChanged += (_, change) => { if (!_syncing && change.Property == Avalonia.Controls.TextBox.TextProperty) SetCurrentValue(QueryTextProperty, _input.Text); };
        _input.GotFocus += (_, _) => { if (!IsReadOnly && OpenOnFocus) { if (LoadItemsAsync is null) RefreshResults(); else _ = RefreshAsync(); _popup.IsOpen = true; if (SelectOnFocus) _input.SelectAll(); } };
        _input.AddHandler(KeyDownEvent, OnInputKeyDown, Avalonia.Interactivity.RoutingStrategies.Tunnel);
        _results.SelectionChanged += (_, _) => HighlightedItem = _results.SelectedItem;
        _results.ContainerPrepared += (_, args) => { if (args.Index >= 0 && args.Index < _results.ItemCount && _results.Items[args.Index] is { } item) args.Container.IsEnabled = CanSelectItem?.Invoke(item) != false; };
        _results.PointerReleased += (_, e) => { if ((e.Source as Visual)?.GetSelfAndVisualAncestors().OfType<Avalonia.Controls.ListBoxItem>().Any() == true && _results.SelectedItem is { } item) Select(item); };
        _results.KeyDown += (_, e) => { if (e.Key == Key.Enter && HighlightedItem is { } item) { Select(item); e.Handled = true; } else if (e.Key == Key.Escape) { _popup.IsOpen = false; _input.Focus(); e.Handled = true; } };
        _retry.Click += async (_, _) => await RefreshAsync();
        SelectedItems.CollectionChanged += (_, _) => { RebuildTokens(); RefreshResults(); };
        DetachedFromVisualTree += (_, _) => { _detached = true; _queryCancellation?.Cancel(); ++_queryVersion; _popup.IsOpen = false; };
        AttachedToVisualTree += (_, _) => { _detached = false; RefreshResults(); };
        Avalonia.Automation.AutomationProperties.SetName(_results, "Search results");
        Avalonia.Automation.AutomationProperties.SetLiveSetting(_status, Avalonia.Automation.AutomationLiveSetting.Polite);
        GotFocus += (_, _) => RebuildTokens();
        LostFocus += (_, _) => Dispatcher.UIThread.Post(() => { if (!IsKeyboardFocusWithin) { _expandedTokens = false; RebuildTokens(); } });
    }
    /// <summary>Provides on property changed.</summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ErrorTextProperty) _input.ErrorText = ErrorText;
        if (change.Property == QueryTextProperty)
        {
            _syncing = true; try { _input.Text = QueryText; } finally { _syncing = false; }
            if (LoadItemsAsync is null) RefreshResults(); else _ = RefreshAsync();
        }
        if (change.Property == ItemsSourceProperty || change.Property == IsMultipleProperty || change.Property == SelectedItemProperty) { RefreshResults(); RebuildTokens(); }

        // A value assigned from code or a binding should be visible in the field, as one picked from the list is.
        if (change.Property == SelectedItemProperty && !IsMultiple && ClearQueryOnSelection && !_syncing)
        {
            var shown = SelectedItem is { } chosen ? Label(chosen) : "";
            if (QueryText != shown) SetCurrentValue(QueryTextProperty, shown);
        }
        if (change.Property == OptionTemplateProperty) _results.ItemTemplate = OptionTemplate ?? _defaultOptionTemplate;
        if (change.Property == TokenLimitProperty) RebuildTokens();
        if (change.Property == KitPreferences.StringsProperty) UpdateStatus();
        if (change.Property == PlaceholderProperty) _input.Watermark = Placeholder;
        if (change.Property == IsReadOnlyProperty) { _input.IsReadOnly = IsReadOnly; if (IsReadOnly) _popup.IsOpen = false; RebuildTokens(); }
    }
    private string Label(object item) => ItemLabelSelector?.Invoke(item) ?? item.ToString() ?? "";
    private bool Same(object? left, object? right) => left is null || right is null ? Equals(left, right) : Equals(ItemKeySelector?.Invoke(left) ?? left, ItemKeySelector?.Invoke(right) ?? right);
    private bool Chosen(object item) => IsMultiple ? SelectedItems.Any(selected => Same(selected, item)) : Same(SelectedItem, item);
    /// <summary>Provides refresh results.</summary>
    public void RefreshResults()
    {
        var query = QueryText ?? "";
        var values = (_loadedItems ?? ItemsSource?.Cast<object>().ToArray() ?? [])
            .Where(item => !(HideSelectedItems && IsMultiple && Chosen(item)) && (ItemFilter?.Invoke(item, query) ?? Label(item).Contains(query, StringComparison.CurrentCultureIgnoreCase)));
        if (ItemGroupSelector is not null) values = values.OrderBy(ItemGroupSelector);
        _results.ItemsSource = values.ToArray();
        HighlightedItem = null;
        if (AutoHighlight)
            for (var i = 0; i < _results.ItemCount; i++)
                if (CanSelectItem?.Invoke(_results.Items[i]!) != false) { _results.SelectedIndex = i; break; }
        UpdateStatus();
    }
    /// <summary>Provides refresh async.</summary>
    public async Task RefreshAsync()
    {
        if (LoadItemsAsync is not { } loader || _detached) { RefreshResults(); return; }
        _queryCancellation?.Cancel(); _queryCancellation?.Dispose();
        var cancellation = _queryCancellation = new CancellationTokenSource(); var token = cancellation.Token;
        var version = ++_queryVersion; var query = QueryText ?? "";
        IsLoading = true; LoadError = null; UpdateStatus();
        try
        {
            if (DebounceDelay > TimeSpan.Zero) await Task.Delay(DebounceDelay, token);
            var items = await loader(query, token);
            if (version != _queryVersion || token.IsCancellationRequested || _detached) return;
            _loadedItems = items; RefreshResults();
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception error) { if (version == _queryVersion) LoadError = error.Message; }
        finally { if (version == _queryVersion) { IsLoading = false; UpdateStatus(); } }
    }
    private void UpdateStatus()
    {
        var strings = KitPreferences.GetStrings(this);
        _status.Text = IsLoading ? LoadingText == "Loading…" ? strings.Loading : LoadingText : LoadError ?? (_results.ItemCount == 0 ? EmptyText == "No results" ? strings.NoResults : EmptyText : $"{_results.ItemCount} results");
        _retry.Content = strings.Retry; _results.IsEnabled = !IsLoading && !IsReadOnly && LoadError is null;
        _status.IsVisible = _status.Text is not null; _retry.IsVisible = LoadError is not null;
    }
    /// <summary>Provides select.</summary>
    public bool Select(object item)
    {
        if (IsReadOnly || !IsEffectivelyEnabled || CanSelectItem?.Invoke(item) == false || Chosen(item)) return false;
        if (IsMultiple && MaximumSelections > 0 && SelectedItems.Count >= MaximumSelections) return false;
        var previous = SelectedItem;
        if (IsMultiple) SelectedItems.Add(item); else SetCurrentValue(SelectedItemProperty, item);
        SelectionCommitted?.Invoke(this, new(previous, item));
        if (ClearQueryOnSelection) SetCurrentValue(QueryTextProperty, IsMultiple ? "" : Label(item));
        _input.Focus(); _popup.IsOpen = IsMultiple || KeepOpenOnSelection; return true;
    }
    /// <summary>Provides remove.</summary>
    public bool Remove(object item)
    {
        if (IsReadOnly || !IsEffectivelyEnabled) return false;
        var actual = SelectedItems.FirstOrDefault(selected => Same(selected, item));
        if (actual is null) return false;
        SelectedItems.Remove(actual); SelectionCommitted?.Invoke(this, new(actual, null)); return true;
    }
    private void RebuildTokens()
    {
        _tokens.Children.Clear(); _tokens.IsVisible = IsMultiple;
        var visible = IsKeyboardFocusWithin || _expandedTokens || TokenLimit == 0 ? SelectedItems.Count : Math.Min(TokenLimit, SelectedItems.Count);
        foreach (var item in SelectedItems.Take(visible))
        {
            var button = new Button { Content = Label(item) + " ×", Margin = new Thickness(0, 0, 4, 4), IsEnabled = !IsReadOnly };
            Avalonia.Automation.AutomationProperties.SetName(button, "Remove " + Label(item));
            button.Click += (_, _) => Remove(item); _tokens.Children.Add(button);
        }
        if (visible < SelectedItems.Count)
        {
            var surplus = new Button { Content = $"+{SelectedItems.Count - visible}" };
            surplus.Click += (_, _) => { _expandedTokens = true; RebuildTokens(); }; _tokens.Children.Add(surplus);
        }
    }
    private void OnInputKeyDown(object? sender, KeyEventArgs e)
    {
        if (IsReadOnly) return;
        if (e.Key is Key.Down or Key.Up)
        {
            _popup.IsOpen = true;
            var step = e.Key == Key.Down ? 1 : -1;
            for (var index = _results.SelectedIndex + step; index >= 0 && index < _results.ItemCount; index += step)
                if (_results.Items[index] is { } option && CanSelectItem?.Invoke(option) != false) { _results.SelectedIndex = index; _results.ScrollIntoView(option); break; }
            e.Handled = true;
        }
        else if (e.Key == Key.Escape) { _popup.IsOpen = false; if (ClearOnEscape) SetCurrentValue(QueryTextProperty, ""); e.Handled = true; }
        else if (e.Key == Key.Enter || e.Key == Key.Tab && SelectOnTab)
        {
            if (HighlightedItem is { } item) Select(item);
            else if (AllowCustomText && !string.IsNullOrWhiteSpace(QueryText))
            {
                if (!Select(CustomItemFactory?.Invoke(QueryText) ?? QueryText)) CustomTextRejected?.Invoke(this, EventArgs.Empty);
            }
            if (e.Key == Key.Enter) e.Handled = true;
        }
        else if (e.Key == Key.Back && string.IsNullOrEmpty(QueryText) && IsMultiple && SelectedItems.Count > 0)
        { Remove(SelectedItems[^1]); e.Handled = true; }
    }
}

/// <summary>Value changes caused by selecting or removing a search option.</summary>
public sealed class AutocompleteSelectionEventArgs(object? previousValue, object? value) : EventArgs
{
    /// <summary>Provides previous value.</summary>
    public object? PreviousValue { get; } = previousValue;
    /// <summary>Provides value.</summary>
    public object? Value { get; } = value;
}

/// <summary>Editable tokens with free text enabled by default.</summary>
public class TagsInput : Autocomplete
{
    /// <summary>Provides tags input.</summary>
    public TagsInput() { IsMultiple = true; AllowCustomText = true; }
}
