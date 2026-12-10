using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.VisualTree;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A descriptive tooltip surface, optionally installed through Avalonia's native tooltip service.</summary>
[PseudoClasses(":arrow")]
public partial class Tooltip : ContentControl
{
    /// <summary>Creates a tooltip surface without an arrow.</summary>
    public Tooltip() { InitializeTooltipDepth(); PseudoClasses.Set(":arrow", ShowArrow); }
    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ShowArrowProperty) PseudoClasses.Set(":arrow", ShowArrow);
    }
    /// <summary>Defines the <see cref="ShowArrow"/> property.</summary>
    public static readonly StyledProperty<bool> ShowArrowProperty = AvaloniaProperty.Register<Tooltip, bool>(nameof(ShowArrow), false);
    /// <summary>Shows a downward-pointing arrow on the tooltip surface.</summary>
    public bool ShowArrow { get => GetValue(ShowArrowProperty); set => SetValue(ShowArrowProperty, value); }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Tooltip);

    /// <summary>Installs this surface using Avalonia's native hover service. Delay is in milliseconds.</summary>
    public void AttachTo(Control target, int showDelay = 400, PlacementMode placement = PlacementMode.Top)
    {
        ArgumentNullException.ThrowIfNull(target);
        InstallTarget(target, showDelay);
        ToolTip.SetShowDelay(target, Math.Max(0, showDelay));
        ToolTip.SetPlacement(target, placement);
    }

    /// <summary>Shows this tooltip for an attached target through Avalonia's popup service.</summary>
    public bool ShowFor(Control target)
    {
        if (!ReferenceEquals(ToolTip.GetTip(target), this) || !target.IsAttachedToVisualTree()) return false;
        ToolTip.SetIsOpen(target, true);
        return ToolTip.GetIsOpen(target);
    }

    /// <summary>Hides this tooltip without interfering with a replacement tooltip.</summary>
    public bool HideFor(Control target)
    {
        if (!ReferenceEquals(ToolTip.GetTip(target), this) || !ToolTip.GetIsOpen(target)) return false;
        ToolTip.SetIsOpen(target, false);
        return true;
    }
}



