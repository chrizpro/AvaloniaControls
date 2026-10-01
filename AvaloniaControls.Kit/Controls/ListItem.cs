using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A touch-friendly row with leading, supporting, and trailing content slots.</summary>
[PseudoClasses(":selected", ":dense", ":has-leading", ":has-supporting", ":has-trailing")]
public class ListItem : ContentControl
{
    /// <summary>Defines the <see cref="LeadingContentTemplate"/> property.</summary>
    public static readonly StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> LeadingContentTemplateProperty = AvaloniaProperty.Register<ListItem, Avalonia.Controls.Templates.IDataTemplate?>(nameof(LeadingContentTemplate), null);
    /// <summary>Template for leading content.</summary>
    public Avalonia.Controls.Templates.IDataTemplate? LeadingContentTemplate { get => GetValue(LeadingContentTemplateProperty); set => SetValue(LeadingContentTemplateProperty, value); }

    /// <summary>Defines the <see cref="TrailingContentTemplate"/> property.</summary>
    public static readonly StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> TrailingContentTemplateProperty = AvaloniaProperty.Register<ListItem, Avalonia.Controls.Templates.IDataTemplate?>(nameof(TrailingContentTemplate), null);
    /// <summary>Template for trailing content.</summary>
    public Avalonia.Controls.Templates.IDataTemplate? TrailingContentTemplate { get => GetValue(TrailingContentTemplateProperty); set => SetValue(TrailingContentTemplateProperty, value); }

    /// <summary>Defines the <see cref="IsDense"/> property.</summary>
    public static readonly StyledProperty<bool> IsDenseProperty = AvaloniaProperty.Register<ListItem, bool>(nameof(IsDense), false);
    /// <summary>Uses compact row spacing.</summary>
    public bool IsDense { get => GetValue(IsDenseProperty); set => SetValue(IsDenseProperty, value); }

    /// <summary>Defines the <see cref="LeadingContent"/> property.</summary>
    public static readonly StyledProperty<object?> LeadingContentProperty = AvaloniaProperty.Register<ListItem, object?>(nameof(LeadingContent));
    /// <summary>Defines the <see cref="SupportingText"/> property.</summary>
    public static readonly StyledProperty<string?> SupportingTextProperty = AvaloniaProperty.Register<ListItem, string?>(nameof(SupportingText));
    /// <summary>Defines the <see cref="TrailingContent"/> property.</summary>
    public static readonly StyledProperty<object?> TrailingContentProperty = AvaloniaProperty.Register<ListItem, object?>(nameof(TrailingContent));
    /// <summary>Defines the <see cref="IsSelected"/> property.</summary>
    public static readonly StyledProperty<bool> IsSelectedProperty = AvaloniaProperty.Register<ListItem, bool>(nameof(IsSelected), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    /// <summary>Gets or sets content shown before the primary content.</summary>
    public object? LeadingContent { get => GetValue(LeadingContentProperty); set => SetValue(LeadingContentProperty, value); }
    /// <summary>Gets or sets secondary text shown below the primary content.</summary>
    public string? SupportingText { get => GetValue(SupportingTextProperty); set => SetValue(SupportingTextProperty, value); }
    /// <summary>Gets or sets content shown after the primary content.</summary>
    public object? TrailingContent { get => GetValue(TrailingContentProperty); set => SetValue(TrailingContentProperty, value); }
    /// <summary>Gets or sets whether the item is selected.</summary>
    public bool IsSelected { get => GetValue(IsSelectedProperty); set => SetValue(IsSelectedProperty, value); }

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

    /// <summary>Creates a list item.</summary>
    public ListItem() => UpdatePseudoClasses();

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == LeadingContentProperty || change.Property == SupportingTextProperty || change.Property == TrailingContentProperty || change.Property == IsSelectedProperty || change.Property == IsDenseProperty) UpdatePseudoClasses();
        if (change.Property == IsSelectedProperty) OnSelectionChanged();
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":selected", IsSelected);
        PseudoClasses.Set(":dense", IsDense);
        PseudoClasses.Set(":has-leading", LeadingContent is not null);
        PseudoClasses.Set(":has-supporting", !string.IsNullOrWhiteSpace(SupportingText));
        PseudoClasses.Set(":has-trailing", TrailingContent is not null);
    }
}

/// <summary>A <see cref="ListItem"/> tailored for application settings, with an optional detail value.</summary>
[PseudoClasses(":custom-value")]
public class SettingsRow : ListItem
{
    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ValueContentProperty) PseudoClasses.Set(":custom-value", ValueContent is not null);
    }
    /// <summary>Defines the <see cref="ValueContent"/> property.</summary>
    public static readonly StyledProperty<object?> ValueContentProperty = AvaloniaProperty.Register<SettingsRow, object?>(nameof(ValueContent), null);
    /// <summary>Custom value content replacing the text Value.</summary>
    public object? ValueContent { get => GetValue(ValueContentProperty); set => SetValue(ValueContentProperty, value); }

    /// <summary>Defines the <see cref="ValueContentTemplate"/> property.</summary>
    public static readonly StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> ValueContentTemplateProperty = AvaloniaProperty.Register<SettingsRow, Avalonia.Controls.Templates.IDataTemplate?>(nameof(ValueContentTemplate), null);
    /// <summary>Template for custom value content.</summary>
    public Avalonia.Controls.Templates.IDataTemplate? ValueContentTemplate { get => GetValue(ValueContentTemplateProperty); set => SetValue(ValueContentTemplateProperty, value); }

    /// <summary>Defines the <see cref="Value"/> property.</summary>
    public static readonly StyledProperty<string?> ValueProperty = AvaloniaProperty.Register<SettingsRow, string?>(nameof(Value));

    /// <summary>Gets or sets the value displayed at the trailing edge when no trailing content is supplied.</summary>
    public string? Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(SettingsRow);
}

