using System.Collections;
using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Metadata;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Color of a <see cref="TimelineItem"/>'s marker.</summary>
public enum TimelineVariant
{
    /// <summary>The primary color. The default.</summary>
    Primary,

    /// <summary>A quiet outline, for routine entries.</summary>
    Neutral,

    /// <summary>Something finished or passed.</summary>
    Success,

    /// <summary>Something that needs attention.</summary>
    Warning,

    /// <summary>Something that failed.</summary>
    Danger,
}

/// <summary>
/// Events in order down a line: an order's progress, a deployment's history, an activity feed.
/// </summary>
/// <remarks>
/// Items are <see cref="TimelineItem"/>s, or data with an <c>ItemTemplate</c>. The line stops at
/// the last entry, and the time column appears only when some entry has a time.
/// </remarks>
public partial class Timeline : ItemsControl
{
    /// <summary>Defines the <see cref="ItemSpacing"/> property.</summary>
    public static readonly StyledProperty<double> ItemSpacingProperty = AvaloniaProperty.Register<Timeline, double>(nameof(ItemSpacing), 26d, inherits: true, coerce: (_, value) => double.IsFinite(value) ? Math.Max(0, value) : 0);
    /// <summary>Space below each entry except the final entry.</summary>
    public double ItemSpacing { get => GetValue(ItemSpacingProperty); set => SetValue(ItemSpacingProperty, value); }

    /// <summary>Defines the <see cref="ShowConnectors"/> property.</summary>
    public static readonly StyledProperty<bool> ShowConnectorsProperty = AvaloniaProperty.Register<Timeline, bool>(nameof(ShowConnectors), true, inherits: true);
    /// <summary>Whether lines connect timeline entries.</summary>
    public bool ShowConnectors { get => GetValue(ShowConnectorsProperty); set => SetValue(ShowConnectorsProperty, value); }

    /// <summary>Defines the <see cref="TimeWidth"/> property.</summary>
    public static readonly StyledProperty<double> TimeWidthProperty =
        AvaloniaProperty.Register<Timeline, double>(nameof(TimeWidth), 88d, coerce: (_, v) => Math.Max(0, v));

    /// <summary>Creates a <see cref="Timeline"/>.</summary>
    public Timeline() => Items.CollectionChanged += (_, _) => SyncAll();

    /// <summary>Width of the time column, so that every entry's line falls in the same place.</summary>
    public double TimeWidth
    {
        get => GetValue(TimeWidthProperty);
        set => SetValue(TimeWidthProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Timeline);

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) => new TimelineItem();

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey) =>
        NeedsContainer<TimelineItem>(item, out recycleKey);

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        SyncAll();

        // Prepared before its index is registered, so it is given the index it was prepared with.
        (container as TimelineItem)?.Sync(index == ItemCount - 1, HasTimes(), TimeWidth);
        (container as TimelineItem)?.SyncPosition(index, Alignment);
        (container as TimelineItem)?.SyncStep(index, CurrentIndex, this);
    }

    /// <inheritdoc />
    protected override void ContainerIndexChangedOverride(Control container, int oldIndex, int newIndex)
    {
        base.ContainerIndexChangedOverride(container, oldIndex, newIndex);
        SyncAll();
    }

    private bool HasTimes() =>
        GetRealizedContainers().OfType<TimelineItem>().Concat(Items.OfType<TimelineItem>())
            .Any(entry => !string.IsNullOrEmpty(entry.Time));

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        UpdateStepperProperty(change);

        if (change.Property == AlignmentProperty || change.Property == TimeWidthProperty || change.Property == ItemsSourceProperty)
        {
            SyncAll();
        }
    }

    internal void SyncAll()
    {
        var timed = HasTimes();

        foreach (var entry in GetRealizedContainers().OfType<TimelineItem>())
        {
            var index = IndexFromContainer(entry);

            if (index >= 0)
            {
                entry.Sync(index == ItemCount - 1, timed, TimeWidth);
                entry.SyncPosition(index, Alignment);
                entry.SyncStep(index, CurrentIndex, this);
            }
        }
    }
}

/// <summary>One entry of a <see cref="Timeline"/>: a marker on the line, a title, a time and the detail under them.</summary>
[PseudoClasses(":last", ":timed", ":has-header", ":primary", ":neutral", ":success", ":warning", ":danger", ":has-marker")]
public partial class TimelineItem : ContentControl
{
    /// <summary>Defines the <see cref="ItemSpacing"/> property.</summary>
    public static readonly StyledProperty<double> ItemSpacingProperty = Timeline.ItemSpacingProperty.AddOwner<TimelineItem>();
    /// <summary>Defines the <see cref="ShowConnectors"/> property.</summary>
    public static readonly StyledProperty<bool> ShowConnectorsProperty = Timeline.ShowConnectorsProperty.AddOwner<TimelineItem>();
    /// <summary>Inherited gap after this item; ignored for the final entry.</summary>
    public double ItemSpacing { get => GetValue(ItemSpacingProperty); set => SetValue(ItemSpacingProperty, value); }
    /// <summary>Whether this item's connector is shown.</summary>
    public bool ShowConnectors { get => GetValue(ShowConnectorsProperty); set => SetValue(ShowConnectorsProperty, value); }
    /// <summary>Defines the <see cref="HeaderTemplate"/> property.</summary>
    public static readonly StyledProperty<IDataTemplate?> HeaderTemplateProperty = AvaloniaProperty.Register<TimelineItem, IDataTemplate?>(nameof(HeaderTemplate));
    /// <summary>Template for the entry title.</summary>
    public IDataTemplate? HeaderTemplate { get => GetValue(HeaderTemplateProperty); set => SetValue(HeaderTemplateProperty, value); }
    /// <summary>Defines the <see cref="MarkerTemplate"/> property.</summary>
    public static readonly StyledProperty<IDataTemplate?> MarkerTemplateProperty = AvaloniaProperty.Register<TimelineItem, IDataTemplate?>(nameof(MarkerTemplate));
    /// <summary>Template for custom marker content.</summary>
    public IDataTemplate? MarkerTemplate { get => GetValue(MarkerTemplateProperty); set => SetValue(MarkerTemplateProperty, value); }
    /// <summary>Defines the <see cref="Header"/> property.</summary>
    public static readonly StyledProperty<object?> HeaderProperty =
        AvaloniaProperty.Register<TimelineItem, object?>(nameof(Header));

    /// <summary>Defines the <see cref="Time"/> property.</summary>
    public static readonly StyledProperty<string?> TimeProperty =
        AvaloniaProperty.Register<TimelineItem, string?>(nameof(Time));

    /// <summary>Defines the <see cref="Marker"/> property.</summary>
    public static readonly StyledProperty<object?> MarkerProperty =
        AvaloniaProperty.Register<TimelineItem, object?>(nameof(Marker));

    /// <summary>Defines the <see cref="Variant"/> property.</summary>
    public static readonly StyledProperty<TimelineVariant> VariantProperty =
        AvaloniaProperty.Register<TimelineItem, TimelineVariant>(nameof(Variant));

    /// <summary>Defines the <see cref="TimeWidth"/> property.</summary>
    public static readonly StyledProperty<double> TimeWidthProperty =
        Timeline.TimeWidthProperty.AddOwner<TimelineItem>();

    /// <summary>Creates a <see cref="TimelineItem"/>.</summary>
    public TimelineItem() => SyncState();

    /// <summary>The title of the entry.</summary>
    public object? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>When it happened, as it should read: <c>09:41</c>, <c>Yesterday</c>, <c>12 Mar</c>.</summary>
    public string? Time
    {
        get => GetValue(TimeProperty);
        set => SetValue(TimeProperty, value);
    }

    /// <summary>A glyph inside a larger marker. Without one the marker is a dot.</summary>
    public object? Marker
    {
        get => GetValue(MarkerProperty);
        set => SetValue(MarkerProperty, value);
    }

    /// <summary>The marker's color.</summary>
    public TimelineVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    /// <summary>Width of the time column. Set by the timeline.</summary>
    public double TimeWidth
    {
        get => GetValue(TimeWidthProperty);
        set => SetValue(TimeWidthProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(TimelineItem);

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == OppositeContentProperty) UpdateOpposite();
        if (change.Property == ItemSpacingProperty) RefreshBodyMargin();

        if (change.Property == HeaderProperty || change.Property == VariantProperty || change.Property == MarkerProperty)
        {
            SyncState();
        }
        else if (change.Property == HasErrorProperty)
        {
            (Parent as Timeline ?? this.FindLogicalAncestorOfType<Timeline>())?.SyncAll();
        }
        else if (change.Property == TimeProperty)
        {
            (Parent as Timeline ?? this.FindLogicalAncestorOfType<Timeline>())?.SyncAll();
        }
    }

    internal void Sync(bool last, bool timed, double timeWidth)
    {
        PseudoClasses.Set(":last", last);
        PseudoClasses.Set(":timed", timed);
        TimeWidth = timeWidth;
    }

    private void SyncState()
    {
        PseudoClasses.Set(":has-header", Header is not null);
        PseudoClasses.Set(":has-marker", Marker is not null);
        PseudoClasses.Set(":primary", Variant == TimelineVariant.Primary);
        PseudoClasses.Set(":neutral", Variant == TimelineVariant.Neutral);
        PseudoClasses.Set(":success", Variant == TimelineVariant.Success);
        PseudoClasses.Set(":warning", Variant == TimelineVariant.Warning);
        PseudoClasses.Set(":danger", Variant == TimelineVariant.Danger);
    }
}

/// <summary>A hierarchy to browse and pick from: folders, an org chart, categories.</summary>
/// <remarks>
/// Derives from Avalonia's <see cref="TreeView"/>, so selection, keyboard navigation (arrows to
/// move, right and left to open and close) and <c>TreeDataTemplate</c> for data are the framework's.
/// </remarks>
public class Tree : TreeView
{
    /// <summary>Opens every node, loading children as they appear.</summary>
    public void ExpandAll()
    {
        foreach (var node in GetRealizedContainers().OfType<TreeViewItem>().ToList())
        {
            ExpandSubTree(node);
        }
    }

    /// <summary>Closes every node.</summary>
    public void CollapseAll()
    {
        foreach (var node in GetRealizedContainers().OfType<TreeViewItem>().ToList())
        {
            CollapseSubTree(node);
        }
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Tree);

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) => new TreeNode();

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey) =>
        NeedsContainer<TreeViewItem>(item, out recycleKey);
}

/// <summary>One node of a <see cref="Tree"/>.</summary>
[PseudoClasses(":has-icon")]
public partial class TreeNode : TreeViewItem
{
    /// <summary>Defines the <see cref="Icon"/> property.</summary>
    public static readonly StyledProperty<object?> IconProperty =
        AvaloniaProperty.Register<TreeNode, object?>(nameof(Icon));

    /// <summary>Defines the <see cref="Indent"/> property.</summary>
    public static readonly DirectProperty<TreeNode, Thickness> IndentProperty =
        AvaloniaProperty.RegisterDirect<TreeNode, Thickness>(nameof(Indent), o => o.Indent);

    /// <summary>How far each level is indented.</summary>
    public const double IndentPerLevel = 18;

    private Thickness _indent;

    /// <summary>A glyph before the header.</summary>
    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>The indent for this node's depth in the tree.</summary>
    public Thickness Indent
    {
        get => _indent;
        private set => SetAndRaise(IndentProperty, ref _indent, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(TreeNode);

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) => new TreeNode();

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey) =>
        NeedsContainer<TreeViewItem>(item, out recycleKey);

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        UpdateTreeDepth(change);
        if (change.Property == LevelProperty)
        {
            Indent = new Thickness(Level * IndentPerLevel, 0, 0, 0);
        }
        else if (change.Property == IconProperty)
        {
            PseudoClasses.Set(":has-icon", Icon is not null);
        }
    }
}

/// <summary>Which way items moved in a <see cref="PickList"/>.</summary>
public enum PickListDirection
{
    /// <summary>From the available list to the chosen one.</summary>
    ToTarget,

    /// <summary>From the chosen list back to the available one.</summary>
    ToSource,

    /// <summary>Within the chosen list, to change its order.</summary>
    Reorder,
}

/// <summary>Carries what a <see cref="PickList"/> moved.</summary>
public sealed class PickListMovedEventArgs(IReadOnlyList<object> items, PickListDirection direction) : EventArgs
{
    /// <summary>The items that moved.</summary>
    public IReadOnlyList<object> Items { get; } = items;

    /// <summary>Where they went.</summary>
    public PickListDirection Direction { get; } = direction;
}

/// <summary>
/// Two lists side by side: what is available, and what has been chosen, with buttons to move items
/// between them and to order the chosen ones. Columns for a report, members for a group.
/// </summary>
/// <remarks>
/// The two lists are yours: <see cref="SourceItems"/> and <see cref="TargetItems"/> are moved
/// between in place, so give it collections that raise change notifications, such as
/// <c>ObservableCollection</c>. Double-tapping an item moves it across.
/// </remarks>
[TemplatePart("PART_Source", typeof(ListBox))]
[TemplatePart("PART_Target", typeof(ListBox))]
[TemplatePart("PART_MoveToTarget", typeof(Avalonia.Controls.Button))]
[TemplatePart("PART_MoveAllToTarget", typeof(Avalonia.Controls.Button))]
[TemplatePart("PART_MoveToSource", typeof(Avalonia.Controls.Button))]
[TemplatePart("PART_MoveAllToSource", typeof(Avalonia.Controls.Button))]
[TemplatePart("PART_MoveUp", typeof(Avalonia.Controls.Button))]
[TemplatePart("PART_MoveDown", typeof(Avalonia.Controls.Button))]
[PseudoClasses(":reorderable")]
public partial class PickList : TemplatedControl
{
    /// <summary>Defines the <see cref="SourceItems"/> property.</summary>
    public static readonly StyledProperty<IList?> SourceItemsProperty =
        AvaloniaProperty.Register<PickList, IList?>(nameof(SourceItems));

    /// <summary>Defines the <see cref="TargetItems"/> property.</summary>
    public static readonly StyledProperty<IList?> TargetItemsProperty =
        AvaloniaProperty.Register<PickList, IList?>(nameof(TargetItems));

    /// <summary>Defines the <see cref="ItemTemplate"/> property.</summary>
    public static readonly StyledProperty<IDataTemplate?> ItemTemplateProperty =
        AvaloniaProperty.Register<PickList, IDataTemplate?>(nameof(ItemTemplate));

    /// <summary>Defines the <see cref="SourceHeader"/> property.</summary>
    public static readonly StyledProperty<object?> SourceHeaderProperty =
        AvaloniaProperty.Register<PickList, object?>(nameof(SourceHeader), "Available");

    /// <summary>Defines the <see cref="TargetHeader"/> property.</summary>
    public static readonly StyledProperty<object?> TargetHeaderProperty =
        AvaloniaProperty.Register<PickList, object?>(nameof(TargetHeader), "Chosen");

    /// <summary>Defines the <see cref="CanReorder"/> property.</summary>
    public static readonly StyledProperty<bool> CanReorderProperty =
        AvaloniaProperty.Register<PickList, bool>(nameof(CanReorder), true);

    private ListBox? _source;
    private ListBox? _target;
    private readonly Dictionary<string, Avalonia.Controls.Button> _buttons = [];

    /// <summary>Raised after items move.</summary>
    public event EventHandler<PickListMovedEventArgs>? Moved;

    /// <summary>What can be chosen. Edited in place as items move.</summary>
    public IList? SourceItems
    {
        get => GetValue(SourceItemsProperty);
        set => SetValue(SourceItemsProperty, value);
    }

    /// <summary>What has been chosen, in order. Edited in place as items move.</summary>
    public IList? TargetItems
    {
        get => GetValue(TargetItemsProperty);
        set => SetValue(TargetItemsProperty, value);
    }

    /// <summary>Builds each row of both lists.</summary>
    [InheritDataTypeFromItems(nameof(SourceItems))]
    public IDataTemplate? ItemTemplate
    {
        get => GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    /// <summary>Caption above the available list.</summary>
    public object? SourceHeader
    {
        get => GetValue(SourceHeaderProperty);
        set => SetValue(SourceHeaderProperty, value);
    }

    /// <summary>Caption above the chosen list.</summary>
    public object? TargetHeader
    {
        get => GetValue(TargetHeaderProperty);
        set => SetValue(TargetHeaderProperty, value);
    }

    /// <summary>Whether the chosen list shows buttons to move items up and down.</summary>
    public bool CanReorder
    {
        get => GetValue(CanReorderProperty);
        set => SetValue(CanReorderProperty, value);
    }

    /// <summary>Moves the selected available items to the end of the chosen list.</summary>
    public bool MoveToTarget() => Move(_source?.SelectedItems?.Cast<object>().ToList() ?? [], SourceItems, TargetItems, PickListDirection.ToTarget);

    /// <summary>Moves every visible available item to the chosen list.</summary>
    public bool MoveAllToTarget() => Move(SourceView.ToList(), SourceItems, TargetItems, PickListDirection.ToTarget);

    /// <summary>Moves the selected chosen items back to the available list.</summary>
    public bool MoveToSource() => Move(_target?.SelectedItems?.Cast<object>().ToList() ?? [], TargetItems, SourceItems, PickListDirection.ToSource);

    /// <summary>Moves every visible chosen item back to the available list.</summary>
    public bool MoveAllToSource() => Move(TargetView.ToList(), TargetItems, SourceItems, PickListDirection.ToSource);

    /// <summary>Moves specific items from one list to the other, whichever they are in.</summary>
    public bool MoveItems(IEnumerable<object> items, PickListDirection direction) => direction switch
    {
        PickListDirection.ToTarget => Move(items.ToList(), SourceItems, TargetItems, direction),
        PickListDirection.ToSource => Move(items.ToList(), TargetItems, SourceItems, direction),
        _ => false,
    };

    /// <summary>Moves the selected chosen items one place earlier.</summary>
    public bool MoveUp() => Reorder(-1);

    /// <summary>Moves the selected chosen items one place later.</summary>
    public bool MoveDown() => Reorder(1);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        foreach (var (name, button) in _buttons)
        {
            button.Click -= OnButtonClick;
        }

        _buttons.Clear();

        if (_source is not null) { _source.DoubleTapped -= OnSourceDoubleTapped; _source.SelectionChanged -= ListsSelectionChanged; }
        if (_target is not null) { _target.DoubleTapped -= OnTargetDoubleTapped; _target.SelectionChanged -= ListsSelectionChanged; }

        _source = e.NameScope.Find<ListBox>("PART_Source");
        _target = e.NameScope.Find<ListBox>("PART_Target");

        if (_source is not null)
        {
            _source.DoubleTapped += OnSourceDoubleTapped;
            _source.SelectionChanged += ListsSelectionChanged;
        }

        if (_target is not null)
        {
            _target.DoubleTapped += OnTargetDoubleTapped;
            _target.SelectionChanged += ListsSelectionChanged;
        }

        foreach (var name in new[] { "PART_MoveToTarget", "PART_MoveAllToTarget", "PART_MoveToSource", "PART_MoveAllToSource", "PART_MoveUp", "PART_MoveDown" })
        {
            if (e.NameScope.Find<Avalonia.Controls.Button>(name) is { } button)
            {
                button.Click += OnButtonClick;
                _buttons[name] = button;
            }
        }

        ApplyFilterTemplate(e); SyncButtons();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change); FilterPropertyChanged(change);

        if (change.Property == SourceItemsProperty || change.Property == TargetItemsProperty)
        {
            if (change.OldValue is INotifyCollectionChanged old) old.CollectionChanged -= OnListChanged;
            if (change.NewValue is INotifyCollectionChanged now) now.CollectionChanged += OnListChanged;
            RefreshFilters(); SyncButtons();
        }
        else if (change.Property == CanReorderProperty)
        {
            PseudoClasses.Set(":reorderable", CanReorder);
        }
    }

    /// <summary>Creates a <see cref="PickList"/>.</summary>
    public PickList() => PseudoClasses.Set(":reorderable", true);

    private void OnListChanged(object? sender, NotifyCollectionChangedEventArgs e) { RefreshFilters(); SyncButtons(); }
    private void ListsSelectionChanged(object? sender, SelectionChangedEventArgs e) { SyncButtons(); UpdateFilterCounts(); }

    private void OnButtonClick(object? sender, RoutedEventArgs e)
    {
        var name = _buttons.FirstOrDefault(pair => ReferenceEquals(pair.Value, sender)).Key;

        _ = name switch
        {
            "PART_MoveToTarget" => MoveToTarget(),
            "PART_MoveAllToTarget" => MoveAllToTarget(),
            "PART_MoveToSource" => MoveToSource(),
            "PART_MoveAllToSource" => MoveAllToSource(),
            "PART_MoveUp" => MoveUp(),
            "PART_MoveDown" => MoveDown(),
            _ => false,
        };
    }

    private void OnSourceDoubleTapped(object? sender, TappedEventArgs e) => MoveToTarget();

    private void OnTargetDoubleTapped(object? sender, TappedEventArgs e) => MoveToSource();

    private bool Move(List<object> items, IList? from, IList? to, PickListDirection direction)
    {
        if (from is null || to is null || items.Count == 0 || from.IsReadOnly || to.IsReadOnly)
        {
            return false;
        }

        foreach (var item in items)
        {
            if (!from.Contains(item)) continue;
            from.Remove(item);
            to.Add(item);
        }

        // The moved items stay selected where they landed, so a mistaken move is one press to undo.
        RefreshFilters();
        var landed = direction == PickListDirection.ToTarget ? _target : _source;
        landed?.SelectedItems?.Clear();

        foreach (var item in items)
        {
            landed?.SelectedItems?.Add(item);
        }

        Moved?.Invoke(this, new PickListMovedEventArgs(items, direction));
        SyncButtons();
        return true;
    }

    private bool Reorder(int step)
    {
        var list = TargetItems;
        var selected = _target?.SelectedItems?.Cast<object>().ToList() ?? [];

        if (list is null || selected.Count == 0 || list.IsReadOnly)
        {
            return false;
        }

        var indexes = selected.Select(list.IndexOf).Where(i => i >= 0).OrderBy(i => step < 0 ? i : -i).ToList();

        if (indexes.Count == 0 || indexes.Any(i => i + step < 0 || i + step >= list.Count))
        {
            return false;
        }

        foreach (var index in indexes)
        {
            var item = list[index];
            list.RemoveAt(index);
            list.Insert(index + step, item);
        }

        RefreshFilters();

        _target?.SelectedItems?.Clear();

        foreach (var item in selected)
        {
            _target?.SelectedItems?.Add(item);
        }

        Moved?.Invoke(this, new PickListMovedEventArgs(selected, PickListDirection.Reorder));
        SyncButtons();
        return true;
    }

    private void SyncButtons()
    {
        void Enable(string name, bool enabled)
        {
            if (_buttons.TryGetValue(name, out var button))
            {
                button.IsEnabled = enabled;
            }
        }

        var sourceSelected = _source?.SelectedItems?.Count ?? 0;
        var targetSelected = _target?.SelectedItems?.Count ?? 0;
        var targetCount = TargetItems?.Count ?? 0;
        var first = targetSelected > 0 && TargetItems is { } t && _target!.SelectedItems!.Cast<object>().Any(i => t.IndexOf(i) == 0);
        var last = targetSelected > 0 && TargetItems is { } u && _target!.SelectedItems!.Cast<object>().Any(i => u.IndexOf(i) == targetCount - 1);

        Enable("PART_MoveToTarget", sourceSelected > 0);
        Enable("PART_MoveAllToTarget", SourceView.Length > 0);
        Enable("PART_MoveToSource", targetSelected > 0);
        Enable("PART_MoveAllToSource", TargetView.Length > 0);
        Enable("PART_MoveUp", targetSelected > 0 && !first);
        Enable("PART_MoveDown", targetSelected > 0 && !last);
    }
}

