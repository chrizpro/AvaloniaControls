namespace AvaloniaControls.Kit.Adaptive;

/// <summary>
/// How much horizontal room a control has to work with, from the width of the window it is in.
/// </summary>
/// <remarks>
/// This is deliberately a measure of the <em>window</em>, not of the operating system. A phone, a
/// snapped desktop window and a small browser frame all present the same problem to a control, and
/// a control that switches on the OS gets all three of them wrong.
/// </remarks>
public enum FormFactor
{
    /// <summary>A single-column layout. Phones, snapped windows, narrow frames.</summary>
    Compact,

    /// <summary>Room for two columns. Tablets in portrait, half-screen windows.</summary>
    Medium,

    /// <summary>A full desktop window. The default when there is nothing to measure.</summary>
    Expanded,
}

/// <summary>What the person is most recently driving the application with.</summary>
/// <remarks>
/// Tracked per window from the last pointer event, which is the only honest source: a laptop with a
/// touchscreen is both, and which one matters is whichever was used last. Controls use this to
/// decide whether hover is a real affordance and whether targets need to clear the touch floor.
/// </remarks>
public enum InputMode
{
    /// <summary>A mouse, trackpad or pen. Hover exists.</summary>
    Pointer,

    /// <summary>A finger. Hover does not exist, and 44px is the minimum target.</summary>
    Touch,
}

/// <summary>How a <see cref="Controls.Dropdown"/> presents its list.</summary>
public enum DropdownPresentation
{
    /// <summary>A sheet when the window is <see cref="FormFactor.Compact"/>, otherwise a popup.</summary>
    Auto,

    /// <summary>Always the anchored popup, whatever the window size.</summary>
    Popup,

    /// <summary>Always the bottom sheet, whatever the window size.</summary>
    Sheet,
}
