using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Templates;
using AvaloniaControls.Kit.Adaptive;

namespace AvaloniaControls.Kit.Controls;

/// <summary>
/// One row, with optional leading, supporting and trailing content and an optional value at the trailing edge.
/// It is the row a <see cref="List"/> is made of, and it works equally well on its own.
/// </summary>
/// <remarks>
/// In a <see cref="List"/> the row is selectable, takes its density and divider from the list, and is created for each
/// item. On its own it is a presentation row: set <see cref="ListBoxItem.IsSelected"/> yourself, or call
/// <see cref="Select"/>, and it adds no selection or click behavior of its own. A settings screen is a column of these
/// with a <see cref="Value"/> on each.
/// </remarks>
[PseudoClasses(":has-leading", ":has-supporting", ":has-trailing", ":custom-value", ":divided", ":dense", ":no-gutters", ":touch")]
public class ListItem : ListBoxItem
{
    /// <summary>Defines the <see cref="LeadingContent"/> property.</summary>
    public static readonly StyledProperty<object?> LeadingContentProperty =
        AvaloniaProperty.Register<ListItem, object?>(nameof(LeadingContent));

    /// <summary>Defines the <see cref="SupportingText"/> property.</summary>
    public static readonly StyledProperty<string?> SupportingTextProperty =
        AvaloniaProperty.Register<ListItem, string?>(nameof(SupportingText));

    /// <summary>Defines the <see cref="TrailingContent"/> property.</summary>
    public static readonly StyledProperty<object?> TrailingContentProperty =
        AvaloniaProperty.Register<ListItem, object?>(nameof(TrailingContent));

    /// <summary>Defines the <see cref="Value"/> property.</summary>
    public static readonly StyledProperty<string?> ValueProperty =
        AvaloniaProperty.Register<ListItem, string?>(nameof(Value));

    /// <summary>Defines the <see cref="ValueContent"/> property.</summary>
    public static readonly StyledProperty<object?> ValueContentProperty =
        AvaloniaProperty.Register<ListItem, object?>(nameof(ValueContent));

    /// <summary>Defines the <see cref="HasDivider"/> property.</summary>
    public static readonly StyledProperty<bool> HasDividerProperty =
        AvaloniaProperty.Register<ListItem, bool>(nameof(HasDivider));

    /// <summary>Defines the <see cref="IsDense"/> property.</summary>
    public static readonly StyledProperty<bool> IsDenseProperty = List.IsDenseProperty.AddOwner<ListItem>();

    /// <summary>Defines the <see cref="DisableGutters"/> property.</summary>
    public static readonly StyledProperty<bool> DisableGuttersProperty = List.DisableGuttersProperty.AddOwner<ListItem>();

    /// <summary>Defines the <see cref="DividerInset"/> property.</summary>
    public static readonly StyledProperty<Thickness> DividerInsetProperty = List.DividerInsetProperty.AddOwner<ListItem>();

    /// <summary>Defines the <see cref="LeadingContentTemplate"/> property.</summary>
    public static readonly StyledProperty<IDataTemplate?> LeadingContentTemplateProperty =
        AvaloniaProperty.Register<ListItem, IDataTemplate?>(nameof(LeadingContentTemplate));

    /// <summary>Defines the <see cref="TrailingContentTemplate"/> property.</summary>
    public static readonly StyledProperty<IDataTemplate?> TrailingContentTemplateProperty =
        AvaloniaProperty.Register<ListItem, IDataTemplate?>(nameof(TrailingContentTemplate));

    /// <summary>Defines the <see cref="ValueContentTemplate"/> property.</summary>
    public static readonly StyledProperty<IDataTemplate?> ValueContentTemplateProperty =
        AvaloniaProperty.Register<ListItem, IDataTemplate?>(nameof(ValueContentTemplate));

    private readonly AdaptiveWatcher _adaptive;

    /// <summary>Creates a row with adaptive touch sizing.</summary>
    public ListItem()
    {
        _adaptive = new AdaptiveWatcher(this, UpdateDensity);
        UpdateDensity();
    }

    /// <summary>Compact spacing, normally inherited from <see cref="List"/>.</summary>
    public bool IsDense { get => GetValue(IsDenseProperty); set => SetValue(IsDenseProperty, value); }

    /// <summary>Removes horizontal padding, normally inherited from <see cref="List"/>.</summary>
    public bool DisableGutters { get => GetValue(DisableGuttersProperty); set => SetValue(DisableGuttersProperty, value); }

    /// <summary>Insets the bottom rule, normally inherited from <see cref="List"/>.</summary>
    public Thickness DividerInset { get => GetValue(DividerInsetProperty); set => SetValue(DividerInsetProperty, value); }

    /// <summary>Template for leading content.</summary>
    public IDataTemplate? LeadingContentTemplate { get => GetValue(LeadingContentTemplateProperty); set => SetValue(LeadingContentTemplateProperty, value); }

    /// <summary>Template for trailing content, such as a secondary action.</summary>
    public IDataTemplate? TrailingContentTemplate { get => GetValue(TrailingContentTemplateProperty); set => SetValue(TrailingContentTemplateProperty, value); }

    /// <summary>Template for <see cref="ValueContent"/>.</summary>
    public IDataTemplate? ValueContentTemplate { get => GetValue(ValueContentTemplateProperty); set => SetValue(ValueContentTemplateProperty, value); }

    /// <summary>Icon or other content before the main text.</summary>
    public object? LeadingContent { get => GetValue(LeadingContentProperty); set => SetValue(LeadingContentProperty, value); }

    /// <summary>Optional line under the main content.</summary>
    public string? SupportingText { get => GetValue(SupportingTextProperty); set => SetValue(SupportingTextProperty, value); }

    /// <summary>Metadata or an action after the main text.</summary>
    public object? TrailingContent { get => GetValue(TrailingContentProperty); set => SetValue(TrailingContentProperty, value); }

    /// <summary>
    /// A short value at the trailing edge, such as the current setting. <see cref="TrailingContent"/> and
    /// <see cref="ValueContent"/> take its place when they are set.
    /// </summary>
    public string? Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }

    /// <summary>Custom content in place of the text <see cref="Value"/>, such as a switch.</summary>
    public object? ValueContent { get => GetValue(ValueContentProperty); set => SetValue(ValueContentProperty, value); }

    /// <summary>Whether the row has a bottom rule. Usually managed by <see cref="List"/>.</summary>
    public bool HasDivider { get => GetValue(HasDividerProperty); set => SetValue(HasDividerProperty, value); }

    /// <summary>Raised after the selection state changes.</summary>
    public event EventHandler? SelectionChanged;

    /// <summary>Selects the item while preserving its binding.</summary>
    public bool Select() { if (IsSelected) return false; SetCurrentValue(IsSelectedProperty, true); return true; }

    /// <summary>Clears selection while preserving its binding.</summary>
    public bool Deselect() { if (!IsSelected) return false; SetCurrentValue(IsSelectedProperty, false); return true; }

    /// <summary>Toggles selection.</summary>
    public bool ToggleSelection() => IsSelected ? Deselect() : Select();

    /// <summary>Raises <see cref="SelectionChanged"/>.</summary>
    protected virtual void OnSelectionChanged() => SelectionChanged?.Invoke(this, EventArgs.Empty);

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(ListItem);

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _adaptive.Attach();
        UpdateDensity();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _adaptive.Detach();
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (AdaptiveWatcher.IsAdaptiveProperty(change.Property)) _adaptive.Refresh();
        if (change.Property == IsDenseProperty || change.Property == DisableGuttersProperty) UpdateDensity();
        if (change.Property == LeadingContentProperty) PseudoClasses.Set(":has-leading", LeadingContent is not null);
        if (change.Property == SupportingTextProperty) PseudoClasses.Set(":has-supporting", !string.IsNullOrWhiteSpace(SupportingText));
        if (change.Property == TrailingContentProperty) PseudoClasses.Set(":has-trailing", TrailingContent is not null);
        if (change.Property == ValueContentProperty) PseudoClasses.Set(":custom-value", ValueContent is not null);
        if (change.Property == HasDividerProperty) PseudoClasses.Set(":divided", HasDivider);
        if (change.Property == IsSelectedProperty) OnSelectionChanged();
    }

    private void UpdateDensity()
    {
        PseudoClasses.Set(":dense", IsDense);
        PseudoClasses.Set(":no-gutters", DisableGutters);
        PseudoClasses.Set(":touch", _adaptive.IsTouch);
    }
}
