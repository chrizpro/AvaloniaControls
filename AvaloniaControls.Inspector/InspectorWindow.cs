using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AvaloniaControls.Inspector;

/// <summary>The desktop workbench. All inspection stays inside the target process.</summary>
public sealed partial class InspectorWindow : Window
{
    private readonly Window _target;
    private readonly InspectionSession _session;
    private readonly InspectorActivityJournal _journal;
    private readonly bool _ownsJournal;
    private readonly InspectorOptions _options;
    private readonly LiveControlInspection _diagnostics;
    private bool _closed;
    private Window? _networkWindow;
    private Window? _assetsWindow;
    private readonly SourceNavigator _source;
    private readonly TreeView _tree = new();
    private readonly TextBox _search = new() { Watermark = "Find a control or #name" };
    private readonly ComboBox _treeMode = new() { ItemsSource = Enum.GetValues<InspectionTree>(), SelectedIndex = 0, MinWidth = 105 };
    private readonly ComboBox _presence = new()
    {
        ItemsSource = new[] { "All controls", "Active", "Inactive", "Not in view" }, SelectedIndex = 0
    };
    private readonly ListBox _absentComponents = new() { IsVisible = false };
    private readonly ListBox _properties = new();
    private readonly ListBox _state = new();
    private readonly TabControl _tabs = new();
    private readonly ListBox _watches = new();
    private readonly ListBox _valueSources = new();
    private readonly Expander _sources = new() { Header = "Value sources" };
    private readonly TextBox _detailFilter = new() { Watermark = "Filter properties or state" };
    private readonly TextBlock _propertyDetails = new() { TextWrapping = TextWrapping.Wrap, MaxLines = 2 };
    private readonly TextBox _value = new() { Watermark = "New value (invariant culture)" };
    private readonly TextBlock _selection = new() { Text = "Select a control", FontSize = 20, FontWeight = FontWeight.SemiBold };
    private readonly TextBlock _metadata = new() { TextWrapping = TextWrapping.Wrap, MaxLines = 4 };
    private readonly TextBlock _status = new() { Text = "Ready. Refresh the tree after navigating in the target window." };
    private readonly Button _apply = new() { Content = "Apply", IsEnabled = false };
    private readonly Button _pin = new() { Content = "Pin", IsEnabled = false, Classes = { "inspector-action" } };
    private readonly Button _unpin = new() { Content = "Unpin Selected", IsEnabled = false, Classes = { "inspector-action" } };
    private readonly Button _undo = new() { Content = "Undo", IsEnabled = false, Classes = { "inspector-action" } };
    private readonly ToggleButton _pick = new() { Content = "Pick control" };
    private readonly ToggleButton _showLayout = new()
    {
        Content = "Layout Overlay"
    };
    private readonly DispatcherTimer _refresh;
    private bool _pending;
    private bool _updating;
    private bool _viewingHistory;
    private object? _editingTarget;
    private object? _editingProperty;
    private string _displayedValue = "";
    private HashSet<Control> _pickTargets = new();
    private LayoutAdorner? _highlight;
    private AdornerLayer? _layer;

    public InspectorWindow(Window target, InspectorOptions? options = null)
        : this(target, options, new InspectorActivityJournal(target, options?.HttpMocks), ownsJournal: true) { }

    internal InspectorWindow(Window target, InspectorOptions? options, InspectorActivityJournal journal, bool ownsJournal = false,
        LiveControlInspection? diagnostics = null)
    {
        _target = target;
        _options = options ?? new();
        _journal = journal;
        _ownsJournal = ownsJournal;
        _diagnostics = diagnostics ?? new LiveControlInspection(target, _options, journal);
        _session = new InspectionSession(target);
        PopupTracker.Start();
        _session.Popups = () => PopupTracker.OpenFor(_target);
        foreach (var entry in _journal.Entries) _session.RecordActivity(entry);
        _journal.Recorded += OnActivity;
        _source = new SourceNavigator(options);
        Title = "Avalonia Inspector";
        Width = 1180;
        Height = 780;
        MinWidth = 850;
        MinHeight = 600;
        _settingsPath = InspectorSettings.ResolvePath(_options);
        _settings = InspectorSettings.Load(_settingsPath);
        var (liveDetails, events) = BuildWorkbench();
        // A remembered size from a larger monitor must not push the timeline off this screen.
        Opened += (_, _) => FitToScreen();

        _tree.SelectionChanged += (_, _) =>
        {
            if (_updating) return;
            events.SelectedItem = null;
            _session.Select((_tree.SelectedItem as ControlNode)?.Control);
            _hovered = null;
            Highlight(_session.Selected);
            RefreshDetails();
        };
        _search.TextChanged += (_, _) => RefreshTree();
        _treeMode.SelectionChanged += (_, _) => RefreshTree();
        _presence.SelectionChanged += (_, _) => RefreshTree();
        _properties.SelectionChanged += (_, _) => UpdateEditor();
        _state.SelectionChanged += (_, _) => UpdateEditor();
        _watches.SelectionChanged += (_, _) => _unpin.IsEnabled = _watches.SelectedItem is InspectionWatch;
        _unpin.Click += (_, _) =>
        {
            if (_watches.SelectedItem is InspectionWatch watch) _session.Unpin(watch);
        };
        _pin.Click += (_, _) => PinValue();
        _showLayout.IsCheckedChanged += (_, _) =>
        {
            Highlight(_session.Selected);
            _status.Text = _showLayout.IsChecked == true
                ? "Layout overlay: blue bounds, amber margin, green padding."
                : "Layout overlay off.";
        };
        _tabs.SelectionChanged += (_, e) =>
        {
            if (ReferenceEquals(e.Source, _tabs)) UpdateEditor();
        };
        _detailFilter.TextChanged += (_, _) => RefreshDetails();
        _apply.Click += (_, _) => ApplyValue();
        _value.KeyDown += (_, e) =>
        {
            if (e.Key != Key.Enter || !_apply.IsEnabled) return;
            ApplyValue();
            e.Handled = true;
        };
        _undo.Click += (_, _) =>
        {
            if (_session.TryUndo(out var error))
            {
                _editingProperty = null;
                _status.Text = "Restored the previous value.";
            }
            else if (error != null) _status.Text = error;
            RefreshDetails();
        };
        _pick.IsCheckedChanged += (_, _) =>
        {
            _status.Text = _pick.IsChecked == true ? "Click a control in the app. Escape cancels picking." : "Picker off.";
            if (_pick.IsChecked == true)
            {
                _pickTargets = Walk(_session.GetTree(_treeMode.SelectedItem is InspectionTree mode ? mode : InspectionTree.Logical))
                    .Select(n => n.Control).ToHashSet();
                AttachPopupPickers();
                _target.Activate();
            }
            else
            {
                DetachPopupPickers();
                Highlight(_session.Selected);
            }
        };
        _target.AddHandler(InputElement.PointerMovedEvent, OnPointerMoved, RoutingStrategies.Tunnel, true);
        _target.AddHandler(InputElement.PointerPressedEvent, OnPointerPressed, RoutingStrategies.Tunnel, true);
        _target.AddHandler(InputElement.KeyDownEvent, OnTargetKey, RoutingStrategies.Tunnel, true);
        _target.AddHandler(Button.ClickEvent, OnRoutedEvent, RoutingStrategies.Bubble, true);
        _target.AddHandler(InputElement.PointerPressedEvent, OnRoutedEvent, RoutingStrategies.Bubble, true);
        _target.AddHandler(InputElement.KeyDownEvent, OnRoutedEvent, RoutingStrategies.Bubble, true);
        _target.AddHandler(InputElement.GotFocusEvent, OnRoutedEvent, RoutingStrategies.Bubble, true);
        _target.AddHandler(InputElement.LostFocusEvent, OnRoutedEvent, RoutingStrategies.Bubble, true);
        _target.AddHandler(InputElement.GotFocusEvent, OnTargetFocus, RoutingStrategies.Bubble, true);
        AddHandler(KeyDownEvent, OnInspectorKey, RoutingStrategies.Tunnel);
        _tree.AddHandler(PointerMovedEvent, OnTreePointerMoved, RoutingStrategies.Bubble, true);
        _tree.PointerExited += OnTreePointerExited;
        _session.Changed += OnSessionChanged;
        _refresh = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(150) };
        _refresh.Tick += (_, _) =>
        {
            _session.RefreshWatches();
            if (_pending && liveDetails.IsVisible) { _pending = false; RefreshDetails(); }
            RefreshTreeIfChanged();
        };
        _refresh.Start();
        Closed += (_, _) => Cleanup();
        _session.Select(target);
        ConfigureTimelineFilter();
        ApplySettings();
        if (GetTopLevel(target)?.FocusManager?.GetFocusedElement() is Control focused)
            OnTargetFocus(null, new RoutedEventArgs { Source = focused });
        RefreshTree();
        RefreshDetails();
    }

    private static Button Action(string label, System.Action action)
    {
        var button = new Button { Content = label, Classes = { "inspector-action" } };
        button.Click += (_, _) => action();
        return button;
    }
    private MenuItem SourceMenuItem(string label, SourceTarget target)
    {
        var item = new MenuItem { Header = label };
        item.Click += (_, _) =>
        {
            if (_tree.SelectedItem is not ControlNode node) { _status.Text = "Select or right-click a tree node first."; return; }
            var resolution = _source.Resolve(node.Control, target);
            if (resolution.Location is not { } location) { _status.Text = resolution.Error; return; }
            _status.Text = _source.TryOpen(location, out var error)
                ? $"Opened {location.FilePath}:{location.Line}:{location.Column}" : error;
        };
        return item;
    }
    private void OnTreePointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(_tree).Properties.IsRightButtonPressed) return;
        for (var visual = e.Source as Visual; visual != null && visual != _tree; visual = visual.GetVisualParent())
            if (visual is TreeViewItem { DataContext: ControlNode node })
            {
                _tree.SelectedItem = node;
                break;
            }
    }
    private void OnSessionChanged(object? sender, EventArgs e) => _pending = true;

    private void OnRoutedEvent(object? sender, RoutedEventArgs e)
    {
        if (e.RoutedEvent != null)
            _session.RecordRoutedEvent(e.RoutedEvent.Name, e.Source as Control, e.Handled, Describe(e));
    }

    /// <summary>The detail shown beside a routed entry: the key chord for key events, the button for presses.</summary>
    internal static string Describe(RoutedEventArgs e) => e switch
    {
        KeyEventArgs key => KeyChord(key.KeyModifiers, key.Key),
        PointerPressedEventArgs press => press.GetCurrentPoint(null).Properties.PointerUpdateKind switch
        {
            PointerUpdateKind.LeftButtonPressed => "Left",
            PointerUpdateKind.RightButtonPressed => "Right",
            PointerUpdateKind.MiddleButtonPressed => "Middle",
            PointerUpdateKind.XButton1Pressed => "Back",
            PointerUpdateKind.XButton2Pressed => "Forward",
            _ => ""
        } + (press.ClickCount > 1 ? $" ×{press.ClickCount}" : ""),
        _ => ""
    };

    internal static string KeyChord(KeyModifiers modifiers, Key key)
    {
        var parts = new List<string>(5);
        if (modifiers.HasFlag(KeyModifiers.Control)) parts.Add("Ctrl");
        if (modifiers.HasFlag(KeyModifiers.Alt)) parts.Add("Alt");
        if (modifiers.HasFlag(KeyModifiers.Shift)) parts.Add("Shift");
        if (modifiers.HasFlag(KeyModifiers.Meta)) parts.Add("Meta");
        // Pressing a modifier on its own reports the modifier as both the key and a flag.
        var name = KeyName(key);
        if (!parts.Contains(name)) parts.Add(name);
        return string.Join('+', parts);
    }

    // Several Key members share a value (Return/Enter, Next/PageDown...) and ToString picks the legacy name.
    private static string KeyName(Key key) => key switch
    {
        Key.Enter => "Enter",
        Key.Back => "Backspace",
        Key.PageUp => "PageUp",
        Key.PageDown => "PageDown",
        Key.CapsLock => "CapsLock",
        Key.PrintScreen => "PrintScreen",
        Key.Escape => "Esc",
        >= Key.D0 and <= Key.D9 => ((int)(key - Key.D0)).ToString(System.Globalization.CultureInfo.InvariantCulture),
        >= Key.NumPad0 and <= Key.NumPad9 => "Num" + (int)(key - Key.NumPad0),
        Key.OemPlus => "+",
        Key.OemMinus => "-",
        Key.OemComma => ",",
        Key.OemPeriod => ".",
        Key.OemQuestion => "/",
        Key.OemSemicolon => ";",
        Key.OemQuotes => "'",
        Key.OemOpenBrackets => "[",
        Key.OemCloseBrackets => "]",
        Key.OemPipe => "\\",
        Key.OemTilde => "`",
        Key.LeftCtrl or Key.RightCtrl => "Ctrl",
        Key.LeftAlt or Key.RightAlt => "Alt",
        Key.LeftShift or Key.RightShift => "Shift",
        Key.LWin or Key.RWin => "Meta",
        _ => key.ToString()
    };

    private void OnActivity(InspectorActivity entry) => _session.RecordActivity(entry);

    private void RefreshTree()
    {
        if (_closed) return;
        var showInventory = _presence.SelectedIndex == 3;
        _tree.IsVisible = !showInventory;
        _absentComponents.IsVisible = showInventory;
        _treeMode.IsEnabled = !showInventory;
        if (showInventory)
        {
            ShowAbsentComponents();
            return;
        }

        var expanded = ExpandedControls();
        _treeSignature = TreeSignature();
        _session.TrackAnimations(Walk(_session.GetTree(InspectionTree.Visual)).Select(node => node.Control));
        _updating = true;
        try
        {
            var root = _session.GetTree(_treeMode.SelectedItem is InspectionTree mode ? mode : InspectionTree.Logical, _search.Text,
                _presence.SelectedIndex switch { 1 => ControlPresence.Active, 2 => ControlPresence.Inactive, _ => ControlPresence.All });
            _tree.ItemsSource = new[] { root };
            _tree.SelectedItem = Walk(root).FirstOrDefault(n => n.Control == _session.Selected);
            Dispatcher.UIThread.Post(() =>
            {
                if (_closed) return;
                if (_tree.ContainerFromItem(root) is TreeViewItem item)
                {
                    item.IsExpanded = true;
                    Reexpand(item, expanded);
                    if (!string.IsNullOrWhiteSpace(_search.Text)) _tree.ExpandSubTree(item);
                    var path = FindPath(root, _session.Selected);
                    ItemsControl parent = _tree;
                    foreach (var node in path)
                    {
                        parent.UpdateLayout();
                        if (parent.ContainerFromItem(node) is not TreeViewItem child) break;
                        child.IsExpanded = true;
                        parent = child;
                    }
                }
            });
        }
        finally { _updating = false; }
        // The selection stays outlined across refreshes; a hovered tree row or the picker owns the highlight meanwhile.
        if (_pick.IsChecked != true && _hovered == null) Highlight(_session.Selected);
    }

    private void RefreshDetails()
    {
        if (_closed) return;
        var control = _session.Selected;
        _selection.Text = control == null ? "Select a control" : new ControlNode(control, Array.Empty<ControlNode>()).Label;
        if (control == null) _metadata.Text = "";
        else
        {
            var padding = LayoutAdorner.GetPadding(control);
            var classes = string.Join(' ', control.Classes.Where(name => !name.StartsWith(':')));
            var pseudo = string.Join(' ', control.Classes.Where(name => name.StartsWith(':')));
            var classDetails = string.Join(" · ", new[] { ("Classes", classes), ("Pseudoclasses", pseudo) }
                .Where(item => item.Item2.Length > 0).Select(item => $"{item.Item1} {item.Item2}"));
            _metadata.Text = $"{control.GetType().FullName}\nBounds {control.Bounds} · Margin {control.Margin}"
                + (padding is { } space ? $" · Padding {space}" : "")
                + (classDetails.Length == 0 ? "" : $"\n{classDetails}")
                + $"\nDataContext {control.DataContext?.GetType().FullName ?? "null"}";
        }
        _highlight?.InvalidateVisual();
        var selectedProperty = (_properties.SelectedItem as InspectedProperty)?.Property;
        var selectedState = _state.SelectedItem as StateValue;
        var query = _detailFilter.Text?.Trim() ?? "";
        bool Matches(string text) => text.Contains(query, StringComparison.OrdinalIgnoreCase);
        _updating = true;
        try
        {
            var properties = _session.GetProperties()
                .Where(p => Matches(p.Name) || Matches(p.Details) || Matches(InspectionSession.Format(p.Value))).ToArray();
            _properties.ItemsSource = properties;
            _properties.SelectedItem = properties.FirstOrDefault(p => p.Property == selectedProperty);
            var state = _session.GetState().Where(value => Matches(value.Name) || Matches(value.Value)).ToArray();
            _state.ItemsSource = state;
            _state.SelectedItem = state.FirstOrDefault(value => selectedState != null &&
                Equals(value.Property, selectedState.Property) && ReferenceEquals(value.Context, selectedState.Context));
        }
        finally { _updating = false; }
        _undo.IsEnabled = !_viewingHistory && _session.CanUndo;
        RefreshStatePath();
        ResetStateToggles();
        RefreshStyles();
        UpdateEditor();
    }

    private void UpdateEditor()
    {
        if (_updating) return;
        RefreshWiring();
        var property = _tabs.SelectedIndex == 0 ? _properties.SelectedItem as InspectedProperty : null;
        var state = _tabs.SelectedIndex == 1 ? _state.SelectedItem as StateValue : null;
        var target = state?.Context ?? (property == null ? null : _session.Selected);
        var field = (object?)property?.Property ?? state?.Property;
        var text = state?.Value ?? (property == null ? "" : InspectionSession.Format(property.Value));
        _apply.IsEnabled = property?.CanEdit == true || state?.CanEdit == true;
        _value.IsEnabled = _apply.IsEnabled;
        _pin.IsEnabled = property != null || state?.Property != null;
        _openState.IsVisible = _tabs.SelectedIndex == 1;
        _openState.IsEnabled = state?.CanInspect == true;
        var sources = property == null ? null : _session.ExplainProperty(property.Property);
        var winner = sources?.FirstOrDefault(source => source.Wins);
        _propertyDetails.Text = state?.Details ?? (winner == null ? property?.Details
            : $"{property!.Details}\nEffective source · {winner.Source}");
        _propertyDetails.IsVisible = state != null || property != null;
        _sources.IsVisible = property != null;
        _valueSources.ItemsSource = sources;
        if (!ReferenceEquals(_editingTarget, target) || !Equals(_editingProperty, field) ||
            _value.Text == _displayedValue || (_value.Text == null && _displayedValue.Length == 0))
        {
            _editingTarget = target;
            _editingProperty = field;
            _displayedValue = text;
            _value.Text = text;
        }
    }

    private void PinValue()
    {
        var watch = _tabs.SelectedIndex == 1 && _state.SelectedItem is StateValue state
            ? _session.PinState(state)
            : _tabs.SelectedIndex == 0 && _properties.SelectedItem is InspectedProperty property
                ? _session.PinProperty(property.Property) : null;
        if (watch == null)
        {
            _status.Text = "Select a value or unpin one of the 32 existing watches.";
            return;
        }
        _tabs.SelectedIndex = 2;
        _watches.SelectedItem = watch;
        _status.Text = $"Pinned {watch.Source}.{watch.Property}.";
    }

    private void ApplyValue()
    {
        var text = _value.Text ?? "";
        string name;
        string? error;
        bool applied;
        if (_tabs.SelectedIndex == 1 && _state.SelectedItem is StateValue state)
        {
            name = state.Name;
            applied = _session.TryEditState(state, text, out error);
        }
        else if (_tabs.SelectedIndex == 0 && _properties.SelectedItem is InspectedProperty property)
        {
            name = property.Name;
            applied = _session.TryEdit(property.Property, text, out error);
        }
        else return;

        if (applied) _editingProperty = null;
        _status.Text = applied ? $"Updated {name}. Undo restores the previous value." : error;
        RefreshDetails();
    }

    private static IEnumerable<ControlNode> Walk(ControlNode node) => new[] { node }.Concat(node.Children.SelectMany(Walk));
    private static IReadOnlyList<ControlNode> FindPath(ControlNode node, Control? target)
    {
        if (node.Control == target) return new[] { node };
        foreach (var child in node.Children)
        {
            var path = FindPath(child, target);
            if (path.Count > 0) return new[] { node }.Concat(path).ToArray();
        }
        return Array.Empty<ControlNode>();
    }
    private Control? Hit(object? sender, PointerEventArgs e)
    {
        // The sender is the window or a separate popup window the picker listens to.
        var root = sender as Visual ?? _target;
        // Skip the inspector's own highlight: it is drawn over the hovered control and would otherwise
        // be hit first, resolving every pick to the window that hosts the adorner layer.
        var hit = root.GetVisualAt(e.GetPosition(root), visual => visual.IsVisible && visual is not LayoutAdorner);
        var logical = _treeMode.SelectedItem is not InspectionTree.Visual;
        for (var visual = hit; visual != null; visual = visual.GetVisualParent())
            if (visual is Control control && _pickTargets.Contains(control) && !(logical && IsGeneratedText(control))) return control;
        return null;
    }

    /// <summary>
    /// The TextBlock or AccessText a ContentPresenter makes for string content, such as a button's label.
    /// Like a text node in a browser, clicking it should select the control that owns the text.
    /// </summary>
    private static bool IsGeneratedText(Control control) =>
        control is TextBlock && control.GetVisualParent() is Avalonia.Controls.Presenters.ContentPresenter { Content: string };
    private void OnPointerMoved(object? sender, PointerEventArgs e)
    { if (_pick.IsChecked == true) Highlight(Hit(sender, e)); }
    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (_pick.IsChecked != true) return;
        var control = Hit(sender, e);
        _pick.IsChecked = false;
        _session.Select(control);
        _search.Text = "";
        RefreshTree();
        Highlight(control);
        RefreshDetails();
        e.Handled = true;
        Activate();
    }
    private void OnTargetKey(object? sender, KeyEventArgs e)
    { if (e.Key == Key.Escape && _pick.IsChecked == true) { _pick.IsChecked = false; e.Handled = true; } }

    private void Highlight(Control? control)
    {
        RemoveHighlight();
        if (control == null || control == _target) return;
        _layer = AdornerLayer.GetAdornerLayer(control);
        if (_layer == null) return;
        _highlight = new LayoutAdorner(control, _showLayout.IsChecked == true) { IsHitTestVisible = false };
        AdornerLayer.SetAdornedElement(_highlight, control);
        AdornerLayer.SetIsClipEnabled(_highlight, false);
        _layer.Children.Add(_highlight);
    }
    private void RemoveHighlight()
    {
        if (_highlight != null) _layer?.Children.Remove(_highlight);
        _highlight = null; _layer = null;
    }
    private void Cleanup()
    {
        SaveSettings();
        _closed = true;
        _session.Changes.CollectionChanged -= OnChangesChanged;
        _target.RemoveHandler(InputElement.GotFocusEvent, OnTargetFocus);
        _journal.Recorded -= OnActivity;
        if (_ownsJournal)
        {
            _diagnostics.Dispose();
            _journal.Dispose();
        }
        _refresh.Stop();
        _target.RemoveHandler(InputElement.PointerMovedEvent, OnPointerMoved);
        _target.RemoveHandler(InputElement.PointerPressedEvent, OnPointerPressed);
        _target.RemoveHandler(InputElement.KeyDownEvent, OnTargetKey);
        _target.RemoveHandler(Button.ClickEvent, OnRoutedEvent);
        _target.RemoveHandler(InputElement.PointerPressedEvent, OnRoutedEvent);
        _target.RemoveHandler(InputElement.KeyDownEvent, OnRoutedEvent);
        _target.RemoveHandler(InputElement.GotFocusEvent, OnRoutedEvent);
        _target.RemoveHandler(InputElement.LostFocusEvent, OnRoutedEvent);
        DetachPopupPickers();
        RemoveHighlight();
        _session.Changed -= OnSessionChanged;
        _session.Dispose();
        _pickTargets.Clear();
    }
}
