using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Templates;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A selectable, data-driven collection of <see cref="ListItem"/> rows with the kit's list treatment.</summary>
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
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) => new ListItem();

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey) =>
        NeedsContainer<ListItem>(item, out recycleKey);

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        if (container is ListItem row) row.HasDivider = ShowDividers && index < ItemCount - 1;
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
            if (container is ListItem row) row.HasDivider = ShowDividers && IndexFromContainer(row) < ItemCount - 1;
    }
}
