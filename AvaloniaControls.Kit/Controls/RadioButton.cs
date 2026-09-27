using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using AvaloniaControls.Kit.Adaptive;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A themed radio button that retains Avalonia's standard group selection behavior.</summary>
[PseudoClasses(":small", ":medium", ":large", ":width-compact", ":width-medium", ":width-expanded", ":touch", ":pointer")]
public class RadioButton : Avalonia.Controls.RadioButton
{
    /// <summary>Defines the <see cref="Size"/> property.</summary>
    public static readonly StyledProperty<ControlSize> SizeProperty =
        AvaloniaProperty.Register<RadioButton, ControlSize>(nameof(Size), ControlSize.Medium);

    /// <summary>Size of the indicator and label. Defaults to <see cref="ControlSize.Medium"/>.</summary>
    public ControlSize Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    private readonly AdaptiveWatcher _adaptive;

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(RadioButton);

    /// <summary>Creates a <see cref="RadioButton"/>.</summary>
    public RadioButton()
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

        if (change.Property == SizeProperty)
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
        PseudoClasses.Set(":small", Size == ControlSize.Small);
        PseudoClasses.Set(":medium", Size == ControlSize.Medium);
        PseudoClasses.Set(":large", Size == ControlSize.Large);
    }
}



