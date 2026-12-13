using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using AvaloniaControls.Kit.Adaptive;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A themed check box with the built-in nullable <see cref="Avalonia.Controls.Primitives.ToggleButton.IsChecked"/> state.</summary>
/// <remarks>
/// This preserves Avalonia's standard <c>IsThreeState</c>, command, keyboard and automation behavior.
/// </remarks>
[PseudoClasses(":subtle", ":outline", ":small", ":medium", ":large", ":width-compact", ":width-medium", ":width-expanded", ":touch", ":pointer")]
public partial class CheckBox : Avalonia.Controls.CheckBox
{
    /// <summary>Defines the <see cref="Size"/> property.</summary>
    public static readonly StyledProperty<ControlSize> SizeProperty =
        AvaloniaProperty.Register<CheckBox, ControlSize>(nameof(Size), ControlSize.Medium);

    /// <summary>Defines the <see cref="Appearance"/> property.</summary>
    public static readonly StyledProperty<Appearance> AppearanceProperty =
        AvaloniaProperty.Register<CheckBox, Appearance>(nameof(Appearance), Appearance.Solid);

    /// <summary>
    /// How the checked state is drawn: <see cref="Appearance.Solid"/> fills the box, <see cref="Appearance.Subtle"/> tints it,
    /// and <see cref="Appearance.Outline"/> colors only the border and the mark.
    /// </summary>
    public Appearance Appearance
    {
        get => GetValue(AppearanceProperty);
        set => SetValue(AppearanceProperty, value);
    }

    /// <summary>Size of the indicator and label. Defaults to <see cref="ControlSize.Medium"/>.</summary>
    public ControlSize Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    private readonly AdaptiveWatcher _adaptive;

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(CheckBox);

    /// <summary>Creates a <see cref="CheckBox"/>.</summary>
    public CheckBox()
    {
        _adaptive = new AdaptiveWatcher(this, UpdatePseudoClasses);
        UpdatePseudoClasses();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _adaptive.Attach();
        UpdatePseudoClasses();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _adaptive.Detach();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (AdaptiveWatcher.IsAdaptiveProperty(change.Property))
        {
            _adaptive.Refresh();
        }

        if (change.Property == SizeProperty || change.Property == AppearanceProperty)
        {
            UpdatePseudoClasses();
        }
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":width-compact", _adaptive.FormFactor == FormFactor.Compact);
        PseudoClasses.Set(":width-medium", _adaptive.FormFactor == FormFactor.Medium);
        PseudoClasses.Set(":width-expanded", _adaptive.FormFactor == FormFactor.Expanded);
        PseudoClasses.Set(":touch", _adaptive.IsTouch);
        PseudoClasses.Set(":pointer", !_adaptive.IsTouch);
        PseudoClasses.Set(":subtle", Appearance == Appearance.Subtle);
        PseudoClasses.Set(":outline", Appearance == Appearance.Outline);
        PseudoClasses.Set(":small", Size == ControlSize.Small);
        PseudoClasses.Set(":medium", Size == ControlSize.Medium);
        PseudoClasses.Set(":large", Size == ControlSize.Large);
    }
}



