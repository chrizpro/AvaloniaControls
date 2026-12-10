using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Controls.Templates;
using System.ComponentModel;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A disclosure panel with an independent header and body: one item of an <see cref="Accordion"/>, or a standalone panel.</summary>
[TemplatePart("PART_HeaderButton", typeof(Avalonia.Controls.Button))]
[PseudoClasses(":expanded", ":has-subtitle", ":no-indicator", ":no-divider", ":plain", ":filled")]
public class AccordionItem : HeaderedContentControl
{
    /// <summary>Defines the <see cref="IsExpanded"/> property.</summary>
    public static readonly StyledProperty<bool> IsExpandedProperty =
        AvaloniaProperty.Register<AccordionItem, bool>(nameof(IsExpanded), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    /// <summary>Defines the <see cref="Subtitle"/> property.</summary>
    public static readonly StyledProperty<string?> SubtitleProperty =
        AvaloniaProperty.Register<AccordionItem, string?>(nameof(Subtitle));

    /// <summary>Defines the <see cref="HeaderPadding"/> property.</summary>
    public static readonly StyledProperty<Thickness> HeaderPaddingProperty = AvaloniaProperty.Register<AccordionItem, Thickness>(nameof(HeaderPadding), new Thickness(16, 12));
    /// <summary>Defines the <see cref="ContentPadding"/> property.</summary>
    public static readonly StyledProperty<Thickness> ContentPaddingProperty = AvaloniaProperty.Register<AccordionItem, Thickness>(nameof(ContentPadding), new Thickness(16, 4, 16, 16));
    /// <summary>Defines the <see cref="IsHeaderEnabled"/> property.</summary>
    public static readonly StyledProperty<bool> IsHeaderEnabledProperty = AvaloniaProperty.Register<AccordionItem, bool>(nameof(IsHeaderEnabled), true);
    /// <summary>Defines the <see cref="ShowExpandIcon"/> property.</summary>
    public static readonly StyledProperty<bool> ShowExpandIconProperty = AvaloniaProperty.Register<AccordionItem, bool>(nameof(ShowExpandIcon), true);
    /// <summary>Defines the <see cref="Variant"/> property. A panel takes the one of the <see cref="Accordion"/> that holds it.</summary>
    public static readonly StyledProperty<AccordionVariant> VariantProperty = Accordion.VariantProperty.AddOwner<AccordionItem>();

    /// <summary>The look of the panel. Inherited from the accordion, unless set here.</summary>
    public AccordionVariant Variant { get => GetValue(VariantProperty); set => SetValue(VariantProperty, value); }

    /// <summary>Defines the <see cref="ShowDivider"/> property.</summary>
    public static readonly StyledProperty<bool> ShowDividerProperty = AvaloniaProperty.Register<AccordionItem, bool>(nameof(ShowDivider), true);
    /// <summary>Defines the <see cref="ExpandIcon"/> property.</summary>
    public static readonly StyledProperty<object?> ExpandIconProperty = AvaloniaProperty.Register<AccordionItem, object?>(nameof(ExpandIcon), "⌄");
    /// <summary>Defines the <see cref="CollapseIcon"/> property.</summary>
    public static readonly StyledProperty<object?> CollapseIconProperty = AvaloniaProperty.Register<AccordionItem, object?>(nameof(CollapseIcon), "⌃");
    /// <summary>Defines the <see cref="IndicatorTemplate"/> property.</summary>
    public static readonly StyledProperty<IDataTemplate?> IndicatorTemplateProperty = AvaloniaProperty.Register<AccordionItem, IDataTemplate?>(nameof(IndicatorTemplate));

    /// <summary>Padding around the header.</summary>
    public Thickness HeaderPadding { get => GetValue(HeaderPaddingProperty); set => SetValue(HeaderPaddingProperty, value); }
    /// <summary>Padding around the disclosed content.</summary>
    public Thickness ContentPadding { get => GetValue(ContentPaddingProperty); set => SetValue(ContentPaddingProperty, value); }
    /// <summary>Allows header activation. The body and programmatic methods remain available.</summary>
    public bool IsHeaderEnabled { get => GetValue(IsHeaderEnabledProperty); set => SetValue(IsHeaderEnabledProperty, value); }
    /// <summary>Shows the expansion indicator.</summary>
    public bool ShowExpandIcon { get => GetValue(ShowExpandIconProperty); set => SetValue(ShowExpandIconProperty, value); }
    /// <summary>Shows the rule between the header and body.</summary>
    public bool ShowDivider { get => GetValue(ShowDividerProperty); set => SetValue(ShowDividerProperty, value); }
    /// <summary>Indicator content when collapsed.</summary>
    public object? ExpandIcon { get => GetValue(ExpandIconProperty); set => SetValue(ExpandIconProperty, value); }
    /// <summary>Indicator content when expanded.</summary>
    public object? CollapseIcon { get => GetValue(CollapseIconProperty); set => SetValue(CollapseIconProperty, value); }
    /// <summary>Template for the expansion indicator.</summary>
    public IDataTemplate? IndicatorTemplate { get => GetValue(IndicatorTemplateProperty); set => SetValue(IndicatorTemplateProperty, value); }

    private Avalonia.Controls.Button? _headerButton;
    private bool _knownExpanded;
    private bool _changingExpanded;

    /// <summary>Raised before opening. Set Cancel to keep the panel closed.</summary>
    public event EventHandler<CancelEventArgs>? Expanding;
    /// <summary>Raised before closing. Set Cancel to keep the panel open.</summary>
    public event EventHandler<CancelEventArgs>? Collapsing;
    /// <summary>Raises the cancelable opening event.</summary>
    protected virtual void OnExpanding(CancelEventArgs e) => Expanding?.Invoke(this, e);
    /// <summary>Raises the cancelable closing event.</summary>
    protected virtual void OnCollapsing(CancelEventArgs e) => Collapsing?.Invoke(this, e);

    /// <summary>Whether the body is visible. Binds two-way.</summary>
    public bool IsExpanded
    {
        get => GetValue(IsExpandedProperty);
        set => SetValue(IsExpandedProperty, value);
    }

    /// <summary>Optional supporting text beside the header.</summary>
    public string? Subtitle
    {
        get => GetValue(SubtitleProperty);
        set => SetValue(SubtitleProperty, value);
    }

    /// <summary>Raised after the body opens.</summary>
    public event EventHandler? Expanded;

    /// <summary>Raised after the body closes.</summary>
    public event EventHandler? Collapsed;

    /// <summary>Opens the body while preserving an existing binding.</summary>
    public void Expand() => SetCurrentValue(IsExpandedProperty, true);

    /// <summary>Closes the body while preserving an existing binding.</summary>
    public void Collapse() => SetCurrentValue(IsExpandedProperty, false);

    /// <summary>Changes the disclosure state.</summary>
    public void Toggle() => SetCurrentValue(IsExpandedProperty, !IsExpanded);

    /// <summary>Raises <see cref="Expanded"/>. Override for a reusable panel family.</summary>
    protected virtual void OnExpanded() => Expanded?.Invoke(this, EventArgs.Empty);

    /// <summary>Raises <see cref="Collapsed"/>. Override for a reusable panel family.</summary>
    protected virtual void OnCollapsed() => Collapsed?.Invoke(this, EventArgs.Empty);

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(AccordionItem);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_headerButton is not null) _headerButton.Click -= OnHeaderClick;
        base.OnApplyTemplate(e);
        _headerButton = e.NameScope.Find<Avalonia.Controls.Button>("PART_HeaderButton");
        if (_headerButton is not null) _headerButton.Click += OnHeaderClick;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsExpandedProperty)
        {
            if (_changingExpanded || IsExpanded == _knownExpanded) return;
            var args = new CancelEventArgs();
            if (IsExpanded) OnExpanding(args); else OnCollapsing(args);
            if (args.Cancel)
            {
                _changingExpanded = true;
                SetCurrentValue(IsExpandedProperty, _knownExpanded);
                _changingExpanded = false;
                return;
            }
            _knownExpanded = IsExpanded;
            PseudoClasses.Set(":expanded", IsExpanded);
            if (IsExpanded) OnExpanded(); else OnCollapsed();
        }
        if (change.Property == VariantProperty)
        {
            PseudoClasses.Set(":plain", Variant == AccordionVariant.Plain);
            PseudoClasses.Set(":filled", Variant == AccordionVariant.Filled);
        }
        if (change.Property == ShowExpandIconProperty) PseudoClasses.Set(":no-indicator", !ShowExpandIcon);
        if (change.Property == ShowDividerProperty) PseudoClasses.Set(":no-divider", !ShowDivider);
        else if (change.Property == SubtitleProperty)
        {
            PseudoClasses.Set(":has-subtitle", !string.IsNullOrWhiteSpace(Subtitle));
        }
    }

    private void OnHeaderClick(object? sender, RoutedEventArgs e) { if (IsHeaderEnabled) { Toggle(); e.Handled = true; } }
}

/// <summary>A group of disclosure panels, optionally restricting the group to one open item.</summary>
public partial class Accordion : ItemsControl
{
    /// <summary>Defines the <see cref="AllowMultiple"/> property.</summary>
    public static readonly StyledProperty<bool> AllowMultipleProperty =
        AvaloniaProperty.Register<Accordion, bool>(nameof(AllowMultiple));
    /// <summary>Defines the <see cref="Variant"/> property.</summary>
    public static readonly StyledProperty<AccordionVariant> VariantProperty =
        AvaloniaProperty.Register<Accordion, AccordionVariant>(nameof(Variant), inherits: true);

    /// <summary>The look of the panels: bordered cards, plain rules, or tinted cards. Handed to each panel.</summary>
    public AccordionVariant Variant { get => GetValue(VariantProperty); set => SetValue(VariantProperty, value); }

    /// <summary>Defines the <see cref="ItemSpacing"/> property.</summary>
    public static readonly StyledProperty<double> ItemSpacingProperty = AvaloniaProperty.Register<Accordion, double>(nameof(ItemSpacing), 8, coerce: (_, value) => double.IsFinite(value) ? Math.Max(0, value) : 8);
    /// <summary>Defines the <see cref="ExpandedIndex"/> property.</summary>
    public static readonly StyledProperty<int> ExpandedIndexProperty = AvaloniaProperty.Register<Accordion, int>(nameof(ExpandedIndex), -1, defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    /// <summary>Spacing between panels. Zero joins their edges.</summary>
    public double ItemSpacing { get => GetValue(ItemSpacingProperty); set => SetValue(ItemSpacingProperty, value); }
    /// <summary>The first open index, or -1. Setting an index opens that panel; -1 requests CollapseAll.</summary>
    public int ExpandedIndex { get => GetValue(ExpandedIndexProperty); set => SetValue(ExpandedIndexProperty, value); }
    private bool _syncingIndex;

    /// <summary>Creates an accordion.</summary>
    public Accordion() => Items.CollectionChanged += (_, _) => SyncExpandedIndex();

    private readonly HashSet<AccordionItem> _subscribed = [];
    private bool _synchronizing;

    /// <summary>Whether more than one item may remain open.</summary>
    public bool AllowMultiple
    {
        get => GetValue(AllowMultipleProperty);
        set => SetValue(AllowMultipleProperty, value);
    }

    /// <summary>Opens an item by index. Returns false for an invalid index.</summary>
    public bool Expand(int index)
    {
        if (GetPanel(index) is not { } panel) return false;
        panel.Expand();
        return panel.IsExpanded;
    }

    /// <summary>Closes an item by index. Returns false for an invalid index.</summary>
    public bool Collapse(int index)
    {
        if (GetPanel(index) is not { } panel) return false;
        panel.Collapse();
        return !panel.IsExpanded;
    }

    /// <summary>Closes all realized panels.</summary>
    public void CollapseAll()
    {
        foreach (var panel in Panels()) panel.Collapse();
    }

    /// <summary>Opens all panels when <see cref="AllowMultiple"/> is enabled.</summary>
    public void ExpandAll()
    {
        if (!AllowMultiple) return;
        foreach (var panel in Panels()) panel.Expand();
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Accordion);

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) => new AccordionItem();

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey) =>
        NeedsContainer<AccordionItem>(item, out recycleKey);

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        if (container is AccordionItem panel && _subscribed.Add(panel))
        {
            panel.Expanding += OnPanelExpanding;
            panel.Collapsing += OnPanelCollapsing;
            panel.Expanded += OnPanelExpanded;
            panel.Collapsed += OnPanelCollapsed;
            if (panel.IsExpanded && !AllowMultiple) CloseOthers(panel);
            SyncExpandedIndex();
        }
    }

    /// <inheritdoc />
    protected override void ClearContainerForItemOverride(Control container)
    {
        if (container is AccordionItem panel && _subscribed.Remove(panel))
        {
            panel.Expanding -= OnPanelExpanding;
            panel.Collapsing -= OnPanelCollapsing;
            panel.Expanded -= OnPanelExpanded;
            panel.Collapsed -= OnPanelCollapsed;
        }
        base.ClearContainerForItemOverride(container);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == AllowMultipleProperty && !AllowMultiple)
        {
            var first = Panels().FirstOrDefault(p => p.IsExpanded);
            if (first is not null && !CloseOthers(first)) SetCurrentValue(AllowMultipleProperty, true);
            SyncExpandedIndex();
        }
        if (change.Property == ExpandedIndexProperty && !_syncingIndex)
        {
            if (ExpandedIndex < 0) CollapseAll(); else Expand(ExpandedIndex);
            SyncExpandedIndex();
        }
    }

    private AccordionItem? GetPanel(int index) => index >= 0 && index < ItemCount
        ? ContainerFromIndex(index) as AccordionItem ?? Items[index] as AccordionItem
        : null;

    private IEnumerable<AccordionItem> Panels() =>
        Enumerable.Range(0, ItemCount).Select(GetPanel).OfType<AccordionItem>();

    private void OnPanelExpanded(object? sender, EventArgs e)
    {
        if (!_synchronizing && !AllowMultiple && sender is AccordionItem panel) CloseOthers(panel);
        SyncExpandedIndex();
    }

    private void OnPanelExpanding(object? sender, CancelEventArgs e)
    {
        if (!_synchronizing && !AllowMultiple && sender is AccordionItem panel && !CloseOthers(panel)) e.Cancel = true;
    }

    private void OnPanelCollapsing(object? sender, CancelEventArgs e)
    {
        if (!_synchronizing && !IsCollapsible && !Panels().Any(panel => !ReferenceEquals(panel, sender) && panel.IsExpanded)) e.Cancel = true;
    }

    private void OnPanelCollapsed(object? sender, EventArgs e) => SyncExpandedIndex();

    private void SyncExpandedIndex()
    {
        if (_synchronizing || _syncingIndex) return;
        _syncingIndex = true;
        try { SetCurrentValue(ExpandedIndexProperty, Enumerable.Range(0, ItemCount).FirstOrDefault(i => GetPanel(i)?.IsExpanded == true, -1)); }
        finally { _syncingIndex = false; }
    }

    private bool CloseOthers(AccordionItem expanded)
    {
        _synchronizing = true;
        try
        {
            foreach (var panel in Panels())
                if (!ReferenceEquals(panel, expanded)) panel.Collapse();
        }
        finally { _synchronizing = false; }
        return Panels().All(panel => ReferenceEquals(panel, expanded) || !panel.IsExpanded);
    }
}
