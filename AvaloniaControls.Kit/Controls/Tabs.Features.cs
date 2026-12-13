using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace AvaloniaControls.Kit.Controls;

/// <summary>When keyboard focus activates a tab.</summary>
public enum TabActivationMode
{
    /// <summary>Moving keyboard focus also selects the tab.</summary>
    Automatic,
    /// <summary>Focus moves independently; Enter or Space selects.</summary>
    Manual,
}

public partial class Tabs
{
    /// <summary>Defines keyboard activation.</summary>
    public static readonly StyledProperty<TabActivationMode> ActivationModeProperty = AvaloniaProperty.Register<Tabs, TabActivationMode>(nameof(ActivationMode));
    /// <summary>Defines wrapping keyboard focus at either end of the strip.</summary>
    public static readonly StyledProperty<bool> LoopFocusProperty = AvaloniaProperty.Register<Tabs, bool>(nameof(LoopFocus), true);
    /// <summary>Defines equal-width versus content-width headers.</summary>
    public static readonly StyledProperty<bool> IsFittedProperty = AvaloniaProperty.Register<Tabs, bool>(nameof(IsFitted), true);
    /// <summary>Automatic activation selects on arrow navigation. Manual activation waits for Enter or Space.</summary>
    public TabActivationMode ActivationMode { get => GetValue(ActivationModeProperty); set => SetValue(ActivationModeProperty, value); }
    /// <summary>Arrow navigation wraps when true and skips disabled tabs.</summary>
    public bool LoopFocus { get => GetValue(LoopFocusProperty); set => SetValue(LoopFocusProperty, value); }
    /// <summary>Stretches headers to equal widths. False sizes each header to its content.</summary>
    public bool IsFitted { get => GetValue(IsFittedProperty); set => SetValue(IsFittedProperty, value); }

    private void OnHeaderKeyDown(object? sender, KeyEventArgs e)
    {
        var tab = (e.Source as Visual)?.GetSelfAndVisualAncestors().OfType<Tab>().FirstOrDefault();
        if (tab is null || tab.FindAncestorOfType<Tabs>() != this) return;
        var index = IndexFromContainer(tab);
        if (e.Key is Key.Enter or Key.Space)
        {
            SelectIndex(index);
            e.Handled = true;
            return;
        }
        var vertical = TabStripPlacement is Dock.Left or Dock.Right;
        var direction = e.Key == (vertical ? Key.Down : Key.Right) ? 1 : e.Key == (vertical ? Key.Up : Key.Left) ? -1 : 0;
        var next = e.Key == Key.Home ? 0 : e.Key == Key.End ? ItemCount - 1 : index + direction;
        if (direction == 0 && e.Key is not (Key.Home or Key.End)) return;
        if (direction == 0) direction = e.Key == Key.Home ? 1 : -1;
        for (var count = 0; count < ItemCount; count++, next += direction)
        {
            if (next < 0 || next >= ItemCount)
            {
                if (!LoopFocus) break;
                next = (next + ItemCount) % ItemCount;
            }
            if (ContainerFromIndex(next) is not Tab { IsEffectivelyEnabled: true } target || CanSelectIndex?.Invoke(next) == false) continue;
            target.Focus(NavigationMethod.Directional);
            if (ActivationMode == TabActivationMode.Automatic) SelectIndex(next);
            break;
        }
        e.Handled = true;
    }

    /// <inheritdoc />
    protected override void OnGotFocus(GotFocusEventArgs e)
    {
        if (ActivationMode == TabActivationMode.Manual && e.NavigationMethod == NavigationMethod.Directional && e.Source is TabItem) return;
        base.OnGotFocus(e);
    }
}
