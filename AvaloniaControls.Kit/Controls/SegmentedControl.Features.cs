using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;

namespace AvaloniaControls.Kit.Controls;

/// <summary>How a <see cref="SegmentedControl"/> is drawn.</summary>
public enum SegmentedControlVariant
{
    /// <summary>One shared track, with the selected segment raised inside it.</summary>
    Track,

    /// <summary>Separate outlined segments, the selected ones tinted. Suits toolbars and multi-select.</summary>
    Outlined,
}

[PseudoClasses(":small", ":medium", ":large", ":outlined")]
public partial class SegmentedControl
{
    /// <summary>Defines the <see cref="IsReadOnly"/> property.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AvaloniaProperty.Register<SegmentedControl, bool>(nameof(IsReadOnly));

    /// <summary>Defines the <see cref="Size"/> property.</summary>
    public static readonly StyledProperty<ControlSize> SizeProperty =
        AvaloniaProperty.Register<SegmentedControl, ControlSize>(nameof(Size), ControlSize.Medium);

    /// <summary>Defines the <see cref="Variant"/> property.</summary>
    public static readonly StyledProperty<SegmentedControlVariant> VariantProperty =
        AvaloniaProperty.Register<SegmentedControl, SegmentedControlVariant>(nameof(Variant));

    /// <summary>Prevents user edits while allowing application bindings to update the displayed value.</summary>
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }

    /// <summary>Visible height and typography scale of every segment.</summary>
    public ControlSize Size { get => GetValue(SizeProperty); set => SetValue(SizeProperty, value); }

    /// <summary>
    /// Draws one shared track (the default) or separate outlined segments. Set
    /// <see cref="ListBox.SelectionMode"/> to <c>Multiple</c> or
    /// <c>Toggle</c> for a row where several segments, or none, can be on.
    /// </summary>
    public SegmentedControlVariant Variant { get => GetValue(VariantProperty); set => SetValue(VariantProperty, value); }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == SizeProperty || change.Property == VariantProperty)
        {
            UpdateAppearance();
        }
    }

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);

        if (container is SegmentedControlItem segment)
        {
            segment.ApplyAppearance(Size, Variant);
        }
    }

    private void UpdateAppearance()
    {
        PseudoClasses.Set(":small", Size == ControlSize.Small);
        PseudoClasses.Set(":medium", Size == ControlSize.Medium);
        PseudoClasses.Set(":large", Size == ControlSize.Large);
        PseudoClasses.Set(":outlined", Variant == SegmentedControlVariant.Outlined);

        for (var i = 0; i < ItemCount; i++)
        {
            if (ContainerFromIndex(i) is SegmentedControlItem segment)
            {
                segment.ApplyAppearance(Size, Variant);
            }
        }
    }
}
