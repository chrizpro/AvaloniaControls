using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Provides speed dial. depth.</summary>
public partial class SpeedDial
{
    /// <summary>Identifies the OpenIcon property.</summary>
    public static readonly StyledProperty<object?> OpenIconProperty = AvaloniaProperty.Register<SpeedDial, object?>(nameof(OpenIcon));
    /// <summary>Identifies the OpenOnHover property.</summary>
    public static readonly StyledProperty<bool> OpenOnHoverProperty = AvaloniaProperty.Register<SpeedDial, bool>(nameof(OpenOnHover));
    /// <summary>Identifies the OpenOnFocus property.</summary>
    public static readonly StyledProperty<bool> OpenOnFocusProperty = AvaloniaProperty.Register<SpeedDial, bool>(nameof(OpenOnFocus));
    /// <summary>Provides open icon.</summary>
    public object? OpenIcon { get => GetValue(OpenIconProperty); set => SetValue(OpenIconProperty, value); }
    /// <summary>Provides open on hover.</summary>
    public bool OpenOnHover { get => GetValue(OpenOnHoverProperty); set => SetValue(OpenOnHoverProperty, value); }
    /// <summary>Provides open on focus.</summary>
    public bool OpenOnFocus { get => GetValue(OpenOnFocusProperty); set => SetValue(OpenOnFocusProperty, value); }
    private void InitializeDialDepth()
    {
        PointerEntered += (_, _) => { if (OpenOnHover && IsEffectivelyEnabled) Open(); };
        PointerExited += (_, _) => { if (OpenOnHover && !IsKeyboardFocusWithin) Close(); };
        GotFocus += (_, _) => { if (OpenOnFocus && IsEffectivelyEnabled) Open(); };
        LostFocus += (_, _) => Avalonia.Threading.Dispatcher.UIThread.Post(() => { if (OpenOnFocus && !IsKeyboardFocusWithin && !IsPointerOver) Close(); });
    }
    private void UpdateDialIcon()
    { if (_trigger is not null) _trigger.SetCurrentValue(Avalonia.Controls.ContentControl.ContentProperty, IsOpen && OpenIcon is not null ? OpenIcon : Icon); }
    private bool MoveActionFocus(KeyEventArgs e)
    {
        var horizontal = Direction is SpeedDialDirection.Left or SpeedDialDirection.Right;
        var forward = e.Key == (horizontal ? Key.Right : Key.Down);
        var back = e.Key == (horizontal ? Key.Left : Key.Up);
        if (!forward && !back && e.Key is not (Key.Home or Key.End)) return false;
        if (!IsOpen) Open();
        var actions = this.GetVisualDescendants().OfType<SpeedDialAction>().Where(action => action.IsEffectivelyEnabled && action.IsVisible).ToArray();
        if (actions.Length == 0) return false;
        var source = (e.Source as Visual)?.FindAncestorOfType<SpeedDialAction>(includeSelf: true);
        var current = Array.IndexOf(actions, source);
        var next = e.Key == Key.Home ? 0 : e.Key == Key.End ? actions.Length - 1 : Math.Clamp(current + (forward ? 1 : -1), 0, actions.Length - 1);
        actions[next].Focus(NavigationMethod.Directional); return true;
    }
}
