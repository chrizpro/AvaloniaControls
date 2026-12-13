using System.Collections.ObjectModel;
using System.Collections.Specialized;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AvaloniaControls.Inspector;

/// <summary>Timeline filters, styles and forced states, copy actions, shortcuts, live tree updates and saved settings.</summary>
public sealed partial class InspectorWindow
{
    private static readonly string[] TimelineKinds =
        ["All events", "Properties", "Animations", "Input", "Network", "Navigation", "Pinned"];
    private static readonly string[] ForcibleStates =
        [":pointerover", ":pressed", ":focus", ":focus-visible", ":checked", ":selected"];

    private readonly ObservableCollection<InspectionChange> _visibleChanges = new();
    private readonly ComboBox _timelineKind = new() { ItemsSource = TimelineKinds, SelectedIndex = 0, MinWidth = 130 };
    private readonly TextBox _timelineSearch = new() { Watermark = "Filter events", MinWidth = 180 };
    private readonly ListBox _styles = new();
    private readonly List<ToggleButton> _stateToggles = new();
    private readonly TextBlock _focus = new() { HorizontalAlignment = HorizontalAlignment.Right };
    private readonly string? _settingsPath;
    private InspectorSettings _settings;
    private ColumnDefinition? _treeColumn;
    private int _treeSignature;
    private int _ticks;
    private Control? _hovered;

    // ---- Timeline filtering ---------------------------------------------------------------------------

    private void ConfigureTimelineFilter()
    {
        AutomationProperties.SetName(_timelineKind, "Event kind");
        AutomationProperties.SetName(_timelineSearch, "Filter events");
        if (_settings.TimelineKind is { } kind && Array.IndexOf(TimelineKinds, kind) is var index and >= 0)
            _timelineKind.SelectedIndex = index;
        _timelineKind.SelectionChanged += (_, _) => RebuildTimeline();
        _timelineSearch.PropertyChanged += (_, e) =>
        {
            if (e.Property == TextBox.TextProperty) RebuildTimeline();
        };
        _session.Changes.CollectionChanged += OnChangesChanged;
        RebuildTimeline();
    }

    private bool ShowInTimeline(InspectionChange entry)
    {
        var kind = _timelineKind.SelectedItem as string ?? TimelineKinds[0];
        var matchesKind = kind switch
        {
            "Network" or "Navigation" => entry.Category == kind,
            "Input" => entry.Handled.HasValue,
            "Pinned" => entry.IsPinned,
            "Animations" => entry.IsAnimation,
            "Properties" => entry.Category == null && !entry.Handled.HasValue && !entry.IsPinned && !entry.IsAnimation,
            _ => true
        };
        var query = _timelineSearch.Text?.Trim();
        return matchesKind && (string.IsNullOrEmpty(query) ||
            entry.ToString().Contains(query, StringComparison.OrdinalIgnoreCase) ||
            entry.Value.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            (entry.Category?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false));
    }

    private void RebuildTimeline()
    {
        _visibleChanges.Clear();
        foreach (var entry in _session.Changes.Where(ShowInTimeline)) _visibleChanges.Add(entry);
    }

    private void OnChangesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Add when e.NewItems != null:
                foreach (InspectionChange entry in e.NewItems)
                    if (ShowInTimeline(entry)) _visibleChanges.Add(entry);
                break;
            case NotifyCollectionChangedAction.Remove when e.OldItems != null:
                foreach (InspectionChange entry in e.OldItems) _visibleChanges.Remove(entry);
                break;
            case NotifyCollectionChangedAction.Replace when e is { OldItems: [InspectionChange old], NewItems: [InspectionChange current] }:
                var index = _visibleChanges.IndexOf(old);
                if (index >= 0 && ShowInTimeline(current)) _visibleChanges[index] = current;
                else if (index >= 0) _visibleChanges.RemoveAt(index);
                else if (ShowInTimeline(current)) _visibleChanges.Add(current);
                break;
            default:
                RebuildTimeline();
                break;
        }
    }

    // ---- Nested DataContext ---------------------------------------------------------------------------

    private readonly Button _openState = new() { Content = "Open", IsEnabled = false, IsVisible = false, Classes = { "inspector-action" } };
    private readonly Button _stateBack = new() { Content = "Back", IsVisible = false, Classes = { "inspector-action" } };
    private readonly TextBlock _statePath = new() { VerticalAlignment = VerticalAlignment.Center, TextTrimming = Avalonia.Media.TextTrimming.CharacterEllipsis };

    private Control BuildStatePanel(Control table)
    {
        ToolTip.SetTip(_openState, "List the members of the selected object or collection (or double-click it)");
        AutomationProperties.SetName(_statePath, "DataContext path");
        StyleText(_statePath, "inspector-muted");
        BindTextToolTip(_statePath);
        _openState.Click += (_, _) => OpenSelectedState();
        _stateBack.Click += (_, _) =>
        {
            _session.StateBack();
            RefreshDetails();
        };
        _state.DoubleTapped += (_, _) => OpenSelectedState();
        var bar = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), ColumnSpacing = 8, Margin = new Thickness(0, 0, 0, 6) };
        bar.Children.Add(_stateBack);
        Place(bar, _statePath, column: 1);
        bar.Bind(IsVisibleProperty, new Avalonia.Data.Binding(nameof(IsVisible)) { Source = _stateBack });
        var panel = new DockPanel();
        DockPanel.SetDock(bar, Dock.Top);
        panel.Children.Add(bar);
        panel.Children.Add(table);
        return panel;
    }

    private void OpenSelectedState()
    {
        if (_state.SelectedItem is not StateValue { CanInspect: true } state || !_session.InspectState(state)) return;
        _status.Text = $"Showing {string.Join(" › ", _session.StatePath)}. Back returns to the containing object.";
        RefreshDetails();
    }

    private void RefreshStatePath()
    {
        var path = _session.StatePath;
        _statePath.Text = string.Join(" › ", path);
        _stateBack.IsVisible = path.Count > 1;
    }

    // ---- Styles and forced states ---------------------------------------------------------------------

    private Control BuildStyles()
    {
        AutomationProperties.SetName(_styles, "Applied styles");
        _styles.ItemTemplate = RowTemplate<AppliedStyle>(style =>
            ValueRow(style.Selector, $"{(style.Active ? "Active" : "Inactive")} · {string.Join(", ", style.Properties)}",
                $"{style.Priority} · {(style.Active ? "Its setters currently apply" : "Its selector does not match right now")}"));
        var states = new WrapPanel { ItemSpacing = 6, LineSpacing = 6 };
        foreach (var name in ForcibleStates)
        {
            var toggle = new ToggleButton { Content = name, Classes = { "inspector-action" } };
            ToolTip.SetTip(toggle, $"Force {name} on the selected control to preview its styles. Selecting another control releases it.");
            toggle.IsCheckedChanged += (_, _) =>
            {
                if (_updating) return;
                _session.SetForcedState(name, toggle.IsChecked == true);
                _status.Text = toggle.IsChecked == true ? $"Forced {name}. The control's own input can still change it." : $"Released {name}.";
                RefreshStyles();
            };
            _stateToggles.Add(toggle);
            states.Children.Add(toggle);
        }
        var heading = new StackPanel { Spacing = 6, Margin = new Thickness(0, 0, 0, 8) };
        heading.Children.Add(StyleText(new TextBlock { Text = "Force state" }, "inspector-column-label"));
        heading.Children.Add(states);
        var panel = new DockPanel();
        DockPanel.SetDock(heading, Dock.Top);
        panel.Children.Add(heading);
        var table = new Grid { RowDefinitions = new RowDefinitions("Auto,*") };
        var headings = new Grid { ColumnDefinitions = new ColumnDefinitions("2*,3*"), ColumnSpacing = 12, Margin = new Thickness(10, 5) };
        headings.Children.Add(StyleText(new TextBlock { Text = "Selector" }, "inspector-column-label"));
        Place(headings, StyleText(new TextBlock { Text = "State and setters" }, "inspector-column-label"), column: 1);
        table.Children.Add(Surface(headings, "inspector-table-header"));
        Place(table, WithEmptyState(_styles, "No styles target this control, or the runtime does not expose style details."), row: 1);
        panel.Children.Add(table);
        return panel;
    }

    private void RefreshStyles()
    {
        if (_closed) return;
        var styles = _session.GetAppliedStyles();
        if (_styles.ItemsSource is IEnumerable<AppliedStyle> shown && shown.SequenceEqual(styles, AppliedStyleComparer.Instance)) return;
        _styles.ItemsSource = styles;
    }

    private void ResetStateToggles()
    {
        var updating = _updating;
        _updating = true;
        try
        {
            foreach (var toggle in _stateToggles)
                toggle.IsChecked = _session.ForcedStates.Contains(toggle.Content as string ?? "");
        }
        finally { _updating = updating; }
    }

    private sealed class AppliedStyleComparer : IEqualityComparer<AppliedStyle>
    {
        public static readonly AppliedStyleComparer Instance = new();
        public bool Equals(AppliedStyle? x, AppliedStyle? y) => x != null && y != null &&
            x.Selector == y.Selector && x.Active == y.Active && x.Properties.SequenceEqual(y.Properties);
        public int GetHashCode(AppliedStyle style) => HashCode.Combine(style.Selector, style.Active);
    }

    // ---- Copy actions ---------------------------------------------------------------------------------

    internal static string Selector(Control control) =>
        control.GetType().Name + (string.IsNullOrEmpty(control.Name) ? "" : $"#{control.Name}");

    private MenuItem CopyItem(string header, Func<string?> text)
    {
        var item = new MenuItem { Header = header };
        item.Click += (_, _) =>
        {
            if (text() is { } value) _ = CopyText(value, _status);
            else _status.Text = "Select an item to copy first.";
        };
        return item;
    }

    private IEnumerable<object> TreeCopyItems() =>
    [
        new Separator(),
        CopyItem("Copy selector", () => (_tree.SelectedItem as ControlNode)?.Control is { } control ? Selector(control) : null),
        CopyItem("Copy type name", () => (_tree.SelectedItem as ControlNode)?.Control.GetType().FullName),
        new Separator(),
        ScreenshotItem("Copy screenshot", CopyScreenshot),
        ScreenshotItem("Save screenshot…", SaveScreenshot)
    ];

    // ---- Screenshots ----------------------------------------------------------------------------------

    private MenuItem ScreenshotItem(string header, Func<Control, Task> action)
    {
        var item = new MenuItem { Header = header };
        item.Click += (_, _) =>
        {
            if ((_tree.SelectedItem as ControlNode)?.Control is not { } control) { _status.Text = "Select a control first."; return; }
            if (control.Bounds.Width < 1 || control.Bounds.Height < 1) { _status.Text = "The control has no visible size to capture."; return; }
            _ = action(control);
        };
        return item;
    }

    /// <summary>Renders a control on its own at the screen's scale, without the inspector's highlight.</summary>
    internal static Avalonia.Media.Imaging.RenderTargetBitmap Capture(Control control)
    {
        var scale = TopLevel.GetTopLevel(control)?.RenderScaling ?? 1;
        var size = new PixelSize(Math.Max(1, (int)Math.Ceiling(control.Bounds.Width * scale)),
            Math.Max(1, (int)Math.Ceiling(control.Bounds.Height * scale)));
        var bitmap = new Avalonia.Media.Imaging.RenderTargetBitmap(size, new Vector(96 * scale, 96 * scale));
        bitmap.Render(control);
        return bitmap;
    }

    private async Task CopyScreenshot(Control control)
    {
        if (GetTopLevel(this)?.Clipboard is not { } clipboard) return;
        // The clipboard may read the image later, so it owns this bitmap and it is not disposed here.
        var bitmap = Capture(control);
        await Avalonia.Input.Platform.ClipboardExtensions.SetBitmapAsync(clipboard, bitmap);
        _status.Text = $"Copied a {bitmap.PixelSize.Width}×{bitmap.PixelSize.Height} screenshot of {Selector(control)}.";
    }

    private async Task SaveScreenshot(Control control)
    {
        if (!StorageProvider.CanSave) { _status.Text = "Saving files is unavailable on this platform. Use Copy screenshot instead."; return; }
        using var bitmap = Capture(control);
        var file = await StorageProvider.SaveFilePickerAsync(new Avalonia.Platform.Storage.FilePickerSaveOptions
        {
            Title = "Save screenshot",
            SuggestedFileName = $"{Selector(control).Replace('#', '-')}.png",
            DefaultExtension = "png",
            FileTypeChoices = [Avalonia.Platform.Storage.FilePickerFileTypes.ImagePng]
        });
        if (file == null) return;
        await using (var stream = await file.OpenWriteAsync()) bitmap.Save(stream);
        _status.Text = $"Saved {file.Name}.";
    }

    private ContextMenu PropertyMenu() => new()
    {
        ItemsSource = new object[]
        {
            CopyItem("Copy value", () => _properties.SelectedItem is InspectedProperty p ? InspectionSession.Format(p.Value) : null),
            CopyItem("Copy name", () => (_properties.SelectedItem as InspectedProperty)?.Name),
            CopyItem("Copy as XAML attribute", () => _properties.SelectedItem is InspectedProperty p
                ? $"{(p.Property.IsAttached ? $"{p.Property.OwnerType.Name}." : "")}{p.Name}=\"{InspectionSession.Format(p.Value)}\"" : null)
        }
    };

    private ContextMenu StateMenu() => new()
    {
        ItemsSource = new object[]
        {
            CopyItem("Copy value", () => (_state.SelectedItem as StateValue)?.Value),
            CopyItem("Copy name", () => (_state.SelectedItem as StateValue)?.Name)
        }
    };

    // ---- Shortcuts ------------------------------------------------------------------------------------

    /// <summary>Opens picking from a shortcut in either window.</summary>
    internal void TogglePicker()
    {
        _pick.IsChecked = _pick.IsChecked != true;
    }

    private void OnInspectorKey(object? sender, KeyEventArgs e)
    {
        var modifiers = e.KeyModifiers;
        if (e.Key == Key.C && modifiers == (KeyModifiers.Control | KeyModifiers.Shift)) TogglePicker();
        else if (e.Key == Key.F && modifiers == KeyModifiers.Control) { _search.Focus(); _search.SelectAll(); }
        else if (e.Key == Key.Z && modifiers == KeyModifiers.Control && e.Source is not TextBox && _undo.IsEnabled)
            _undo.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        else return;
        e.Handled = true;
    }

    // ---- Focus readout --------------------------------------------------------------------------------

    private void OnTargetFocus(object? sender, RoutedEventArgs e)
    {
        if (e.Source is Control control) _focus.Text = $"Focus: {new ControlNode(control, Array.Empty<ControlNode>()).Label}";
    }

    // ---- Live tree ------------------------------------------------------------------------------------

    private int TreeSignature()
    {
        var mode = _treeMode.SelectedItem is InspectionTree selected ? selected : InspectionTree.Logical;
        var hash = new HashCode();
        var stack = new Stack<Control>();
        stack.Push(_target);
        foreach (var popup in PopupTracker.OpenFor(_target))
        {
            hash.Add(popup);
            if (mode == InspectionTree.Logical) stack.Push(popup);
            else if (PopupTracker.SeparateRoot(popup, _target) is Control root) stack.Push(root);
        }
        var count = 0;
        while (stack.Count > 0 && ++count < 50_000)
        {
            var control = stack.Pop();
            hash.Add(control);
            hash.Add(control.Name);
            hash.Add(control.IsEffectivelyVisible);
            IEnumerable<Control> children = mode == InspectionTree.Visual
                ? control.GetVisualChildren().OfType<Control>().Where(child => child is not LayoutAdorner)
                : Avalonia.LogicalTree.LogicalExtensions.GetLogicalChildren(control).OfType<Control>();
            foreach (var child in children) stack.Push(child);
        }
        return hash.ToHashCode();
    }

    // ---- Popups ---------------------------------------------------------------------------------------

    private readonly HashSet<TopLevel> _pickRoots = new();

    /// <summary>Lets the picker hear pointer input in desktop popups, which are separate windows.</summary>
    private void AttachPopupPickers()
    {
        foreach (var popup in PopupTracker.OpenFor(_target))
            if (PopupTracker.SeparateRoot(popup, _target) is { } root && _pickRoots.Add(root))
            {
                root.AddHandler(PointerMovedEvent, OnPointerMoved, RoutingStrategies.Tunnel, true);
                root.AddHandler(PointerPressedEvent, OnPointerPressed, RoutingStrategies.Tunnel, true);
                root.AddHandler(KeyDownEvent, OnTargetKey, RoutingStrategies.Tunnel, true);
            }
    }

    private void DetachPopupPickers()
    {
        foreach (var root in _pickRoots)
        {
            root.RemoveHandler(PointerMovedEvent, OnPointerMoved);
            root.RemoveHandler(PointerPressedEvent, OnPointerPressed);
            root.RemoveHandler(KeyDownEvent, OnTargetKey);
        }
        _pickRoots.Clear();
    }

    /// <summary>Called from the refresh timer: rebuilds the tree when controls were added, removed or renamed,
    /// and updates the Not in view list when windows open or close.</summary>
    private void RefreshTreeIfChanged()
    {
        if (_closed || ++_ticks % 4 != 0) return;
        if (_presence.SelectedIndex == 3) { ShowAbsentComponents(); return; }
        var signature = TreeSignature();
        if (signature == _treeSignature) return;
        RefreshTree();
        if (_pick.IsChecked == true)
        {
            _pickTargets = Walk(_session.GetTree(_treeMode.SelectedItem is InspectionTree mode ? mode : InspectionTree.Logical))
                .Select(node => node.Control).ToHashSet();
            AttachPopupPickers();
        }
    }

    private HashSet<Control> ExpandedControls() => _tree.GetVisualDescendants().OfType<TreeViewItem>()
        .Where(item => item.IsExpanded && item.DataContext is ControlNode).Select(item => ((ControlNode)item.DataContext!).Control)
        .ToHashSet();

    private static void Reexpand(ItemsControl parent, HashSet<Control> expanded)
    {
        parent.UpdateLayout();
        foreach (var node in parent.Items.OfType<ControlNode>())
            if (expanded.Contains(node.Control) && parent.ContainerFromItem(node) is TreeViewItem item)
            {
                item.IsExpanded = true;
                Reexpand(item, expanded);
            }
    }

    private void OnTreePointerMoved(object? sender, PointerEventArgs e)
    {
        if (_pick.IsChecked == true) return;
        Control? control = null;
        for (var visual = e.Source as Visual; visual != null && visual != _tree; visual = visual.GetVisualParent())
            if (visual is TreeViewItem { DataContext: ControlNode node }) { control = node.Control; break; }
        if (ReferenceEquals(control, _hovered)) return;
        _hovered = control;
        Highlight(control ?? _session.Selected);
    }

    private void OnTreePointerExited(object? sender, PointerEventArgs e)
    {
        if (_hovered == null || _pick.IsChecked == true) return;
        _hovered = null;
        Highlight(_session.Selected);
    }

    // ---- Settings -------------------------------------------------------------------------------------

    private void ApplySettings()
    {
        if (_settings.Width is > 0 and var width) Width = Math.Max(MinWidth, width);
        if (_settings.Height is > 0 and var height) Height = Math.Max(MinHeight, height);
        if (_settings.TreeWidth is > 0 and var tree && _treeColumn != null) _treeColumn.Width = new GridLength(Math.Max(216, tree));
        _treeMode.SelectedItem = _settings.TreeMode;
        _showLayout.IsChecked = _settings.LayoutOverlay;
    }

    private void FitToScreen()
    {
        if ((Screens.ScreenFromWindow(this) ?? Screens.Primary) is not { } screen) return;
        var area = screen.WorkingArea;
        var scale = screen.Scaling > 0 ? screen.Scaling : 1;
        var frame = FrameSize ?? ClientSize;
        var chrome = new Size(Math.Max(0, frame.Width - ClientSize.Width), Math.Max(0, frame.Height - ClientSize.Height));
        var maxWidth = area.Width / scale - chrome.Width;
        var maxHeight = area.Height / scale - chrome.Height;
        if (maxWidth <= 0 || maxHeight <= 0) return;
        MinWidth = Math.Min(MinWidth, maxWidth);
        MinHeight = Math.Min(MinHeight, maxHeight);
        if (Width > maxWidth) Width = maxWidth;
        if (Height > maxHeight) Height = maxHeight;
        var outer = new PixelSize((int)Math.Ceiling((Width + chrome.Width) * scale), (int)Math.Ceiling((Height + chrome.Height) * scale));
        var x = Math.Clamp(Position.X, area.X, Math.Max(area.X, area.Right - outer.Width));
        var y = Math.Clamp(Position.Y, area.Y, Math.Max(area.Y, area.Bottom - outer.Height));
        if (x != Position.X || y != Position.Y) Position = new PixelPoint(x, y);
    }

    private void SaveSettings()
    {
        _settings = _settings with
        {
            Width = double.IsFinite(Width) ? Width : null,
            Height = double.IsFinite(Height) ? Height : null,
            TreeWidth = _treeColumn?.ActualWidth is > 0 and var tree ? tree : _settings.TreeWidth,
            TreeMode = _treeMode.SelectedItem is InspectionTree mode ? mode : InspectionTree.Logical,
            LayoutOverlay = _showLayout.IsChecked == true,
            TimelineKind = _timelineKind.SelectedItem as string
        };
        _settings.Save(_settingsPath);
    }
}
