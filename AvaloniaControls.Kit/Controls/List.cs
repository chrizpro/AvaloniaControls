using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Templates;
using AvaloniaControls.Kit.Adaptive;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A selectable, data-driven collection of rows with the kit's list treatment.</summary>
[PseudoClasses(":has-header")]
public class List : ListBox
{
    /// <summary>Defines the <see cref="ShowDividers"/> property.</summary>
    public static readonly StyledProperty<bool> ShowDividersProperty =
        AvaloniaProperty.Register<List, bool>(nameof(ShowDividers), true);
    /// <summary>Defines the <see cref="IsDense"/> property.</summary>
    public static readonly StyledProperty<bool> IsDenseProperty = AvaloniaProperty.Register<List, bool>(nameof(IsDense), inherits: true);
    /// <summary>Defines the <see cref="DisableGutters"/> property.</summary>
    public static readonly StyledProperty<bool> DisableGuttersProperty = AvaloniaProperty.Register<List, bool>(nameof(DisableGutters), inherits: true);
    /// <summary>Defines the <see cref="DividerInset"/> property.</summary>
    public static readonly StyledProperty<Thickness> DividerInsetProperty = AvaloniaProperty.Register<List, Thickness>(nameof(DividerInset), inherits: true);
    /// <summary>Defines the <see cref="Header"/> property.</summary>
    public static readonly StyledProperty<object?> HeaderProperty = AvaloniaProperty.Register<List, object?>(nameof(Header));
    /// <summary>Defines the <see cref="HeaderTemplate"/> property.</summary>
    public static readonly StyledProperty<IDataTemplate?> HeaderTemplateProperty = AvaloniaProperty.Register<List, IDataTemplate?>(nameof(HeaderTemplate));

    /// <summary>Uses compact row spacing. Inherited by rows unless locally overridden.</summary>
    public bool IsDense { get => GetValue(IsDenseProperty); set => SetValue(IsDenseProperty, value); }
    /// <summary>Removes horizontal row padding, inherited by rows.</summary>
    public bool DisableGutters { get => GetValue(DisableGuttersProperty); set => SetValue(DisableGuttersProperty, value); }
    /// <summary>Insets the row dividers, inherited by rows.</summary>
    public Thickness DividerInset { get => GetValue(DividerInsetProperty); set => SetValue(DividerInsetProperty, value); }
    /// <summary>Optional fixed header above the scrollable rows.</summary>
    public object? Header { get => GetValue(HeaderProperty); set => SetValue(HeaderProperty, value); }
    /// <summary>Template for the fixed header.</summary>
    public IDataTemplate? HeaderTemplate { get => GetValue(HeaderTemplateProperty); set => SetValue(HeaderTemplateProperty, value); }

    /// <summary>Creates a list that updates row dividers when items change.</summary>
    public List() => Items.CollectionChanged += (_, _) => SyncDividers();

    /// <summary>Whether a rule separates rows.</summary>
    public bool ShowDividers
    {
        get => GetValue(ShowDividersProperty);
        set => SetValue(ShowDividersProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(List);

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) => new ListRow();

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey) =>
        NeedsContainer<ListRow>(item, out recycleKey);

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        if (container is ListRow row) row.HasDivider = ShowDividers && index < ItemCount - 1;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ShowDividersProperty || change.Property == ItemsSourceProperty)
            SyncDividers();
        if (change.Property == HeaderProperty) PseudoClasses.Set(":has-header", Header is not null);
    }

    /// <inheritdoc />
    protected override void ContainerIndexChangedOverride(Control container, int oldIndex, int newIndex)
    {
        base.ContainerIndexChangedOverride(container, oldIndex, newIndex);
        SyncDividers();
    }

    private void SyncDividers()
    {
        foreach (var container in GetRealizedContainers())
            if (container is ListRow row) row.HasDivider = ShowDividers && IndexFromContainer(row) < ItemCount - 1;
    }
}

/// <summary>One selectable row with optional leading, supporting, and trailing content.</summary>
[PseudoClasses(":has-leading", ":has-supporting", ":has-trailing", ":divided", ":dense", ":no-gutters", ":touch")]
public class ListRow : ListBoxItem
{
    /// <summary>Defines the <see cref="LeadingContent"/> property.</summary>
    public static readonly StyledProperty<object?> LeadingContentProperty =
        AvaloniaProperty.Register<ListRow, object?>(nameof(LeadingContent));

    /// <summary>Defines the <see cref="SupportingText"/> property.</summary>
    public static readonly StyledProperty<string?> SupportingTextProperty =
        AvaloniaProperty.Register<ListRow, string?>(nameof(SupportingText));

    /// <summary>Defines the <see cref="TrailingContent"/> property.</summary>
    public static readonly StyledProperty<object?> TrailingContentProperty =
        AvaloniaProperty.Register<ListRow, object?>(nameof(TrailingContent));

    /// <summary>Defines the <see cref="HasDivider"/> property.</summary>
    public static readonly StyledProperty<bool> HasDividerProperty =
        AvaloniaProperty.Register<ListRow, bool>(nameof(HasDivider));

    /// <summary>Defines the <see cref="IsDense"/> property.</summary>
    public static readonly StyledProperty<bool> IsDenseProperty = List.IsDenseProperty.AddOwner<ListRow>();
    /// <summary>Defines the <see cref="DisableGutters"/> property.</summary>
    public static readonly StyledProperty<bool> DisableGuttersProperty = List.DisableGuttersProperty.AddOwner<ListRow>();
    /// <summary>Defines the <see cref="DividerInset"/> property.</summary>
    public static readonly StyledProperty<Thickness> DividerInsetProperty = List.DividerInsetProperty.AddOwner<ListRow>();
    /// <summary>Defines the <see cref="LeadingContentTemplate"/> property.</summary>
    public static readonly StyledProperty<IDataTemplate?> LeadingContentTemplateProperty = AvaloniaProperty.Register<ListRow, IDataTemplate?>(nameof(LeadingContentTemplate));
    /// <summary>Defines the <see cref="TrailingContentTemplate"/> property.</summary>
    public static readonly StyledProperty<IDataTemplate?> TrailingContentTemplateProperty = AvaloniaProperty.Register<ListRow, IDataTemplate?>(nameof(TrailingContentTemplate));

    /// <summary>Compact spacing, normally inherited from List.</summary>
    public bool IsDense { get => GetValue(IsDenseProperty); set => SetValue(IsDenseProperty, value); }
    /// <summary>Removes horizontal padding, normally inherited from List.</summary>
    public bool DisableGutters { get => GetValue(DisableGuttersProperty); set => SetValue(DisableGuttersProperty, value); }
    /// <summary>Insets the bottom rule, normally inherited from List.</summary>
    public Thickness DividerInset { get => GetValue(DividerInsetProperty); set => SetValue(DividerInsetProperty, value); }
    /// <summary>Template for leading content.</summary>
    public IDataTemplate? LeadingContentTemplate { get => GetValue(LeadingContentTemplateProperty); set => SetValue(LeadingContentTemplateProperty, value); }
    /// <summary>Template for trailing content, such as a secondary action.</summary>
    public IDataTemplate? TrailingContentTemplate { get => GetValue(TrailingContentTemplateProperty); set => SetValue(TrailingContentTemplateProperty, value); }
    private readonly AdaptiveWatcher _adaptive;

    /// <summary>Creates a row with adaptive touch sizing.</summary>
    public ListRow() { _adaptive = new AdaptiveWatcher(this, UpdateDensity); UpdateDensity(); }

    private void UpdateDensity()
    {
        PseudoClasses.Set(":dense", IsDense);
        PseudoClasses.Set(":no-gutters", DisableGutters);
        PseudoClasses.Set(":touch", _adaptive.IsTouch);
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) { base.OnAttachedToVisualTree(e); _adaptive.Attach(); UpdateDensity(); }
    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) { _adaptive.Detach(); base.OnDetachedFromVisualTree(e); }

    /// <summary>Icon or other content before the main text.</summary>
    public object? LeadingContent
    {
        get => GetValue(LeadingContentProperty);
        set => SetValue(LeadingContentProperty, value);
    }

    /// <summary>Optional line under the main content.</summary>
    public string? SupportingText
    {
        get => GetValue(SupportingTextProperty);
        set => SetValue(SupportingTextProperty, value);
    }

    /// <summary>Metadata or an action after the main text.</summary>
    public object? TrailingContent
    {
        get => GetValue(TrailingContentProperty);
        set => SetValue(TrailingContentProperty, value);
    }

    /// <summary>Whether the row has a bottom rule. Usually managed by <see cref="List"/>.</summary>
    public bool HasDivider
    {
        get => GetValue(HasDividerProperty);
        set => SetValue(HasDividerProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(ListRow);

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (AdaptiveWatcher.IsAdaptiveProperty(change.Property)) _adaptive.Refresh();
        if (change.Property == IsDenseProperty || change.Property == DisableGuttersProperty) UpdateDensity();
        if (change.Property == LeadingContentProperty) PseudoClasses.Set(":has-leading", LeadingContent is not null);
        if (change.Property == SupportingTextProperty) PseudoClasses.Set(":has-supporting", !string.IsNullOrWhiteSpace(SupportingText));
        if (change.Property == TrailingContentProperty) PseudoClasses.Set(":has-trailing", TrailingContent is not null);
        if (change.Property == HasDividerProperty) PseudoClasses.Set(":divided", HasDivider);
    }
}
