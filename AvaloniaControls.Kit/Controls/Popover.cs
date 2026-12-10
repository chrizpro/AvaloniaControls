using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace AvaloniaControls.Kit.Controls;

/// <summary>An anchored surface built on Avalonia's native light-dismiss and placement handling.</summary>
public class Popover : Flyout
{
    /// <summary>Provides opened for target.</summary>
    public event EventHandler? OpenedForTarget;
    /// <summary>Provides close requested.</summary>
    public event EventHandler<CancelEventArgs>? CloseRequested;
    /// <summary>Provides popover.</summary>
    public Popover()
    {
        Opened += (_, _) => OpenedForTarget?.Invoke(this, EventArgs.Empty);
        Closing += (_, args) => CloseRequested?.Invoke(this, args);
        Placement = PlacementMode.Bottom;
    }
    /// <summary>Provides open for.</summary>
    public void OpenFor(Control target)
    { ArgumentNullException.ThrowIfNull(target); ShowAt(target); }
}
