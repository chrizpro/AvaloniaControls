using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A touch-friendly row with leading, supporting, and trailing content slots.</summary>
[PseudoClasses(":selected", ":has-leading", ":has-supporting", ":has-trailing")]
public class ListItem : ContentControl
{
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

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(ListItem);

    /// <summary>Creates a list item.</summary>
    public ListItem() => UpdatePseudoClasses();

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == LeadingContentProperty || change.Property == SupportingTextProperty || change.Property == TrailingContentProperty || change.Property == IsSelectedProperty) UpdatePseudoClasses();
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":selected", IsSelected);
        PseudoClasses.Set(":has-leading", LeadingContent is not null);
        PseudoClasses.Set(":has-supporting", !string.IsNullOrWhiteSpace(SupportingText));
        PseudoClasses.Set(":has-trailing", TrailingContent is not null);
    }
}

/// <summary>A <see cref="ListItem"/> tailored for application settings, with an optional detail value.</summary>
public class SettingsRow : ListItem
{
    /// <summary>Defines the <see cref="Value"/> property.</summary>
    public static readonly StyledProperty<string?> ValueProperty = AvaloniaProperty.Register<SettingsRow, string?>(nameof(Value));

    /// <summary>Gets or sets the value displayed at the trailing edge when no trailing content is supplied.</summary>
    public string? Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(SettingsRow);
}

