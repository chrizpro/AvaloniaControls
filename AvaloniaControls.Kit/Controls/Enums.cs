namespace AvaloniaControls.Kit.Controls;

/// <summary>Visual emphasis of a <see cref="Button"/>, from most to least prominent.</summary>
public enum ButtonVariant
{
    /// <summary>Solid primary fill. The single highest-emphasis action on a screen.</summary>
    Filled,

    /// <summary>Soft primary tint. Secondary actions that still need to read as primary-coloured.</summary>
    Tonal,

    /// <summary>Transparent fill with an outline. Neutral secondary actions.</summary>
    Outlined,

    /// <summary>No fill, no outline. Tertiary or inline actions.</summary>
    Text,

    /// <summary>Solid danger fill, for destructive confirmation.</summary>
    Danger,

    /// <summary>Outlined in the danger colour, for destructive actions that are not the focus.</summary>
    DangerOutlined,
}

/// <summary>Size ramp shared by the interactive controls.</summary>
public enum ControlSize
{
    /// <summary>Compact. Dense toolbars and tables.</summary>
    Small,

    /// <summary>The default.</summary>
    Medium,

    /// <summary>Roomy, and tall enough to clear the 44px touch-target floor on mobile.</summary>
    Large,
}

/// <summary>Which side of a button's text its icon sits on.</summary>
public enum IconPlacement
{
    /// <summary>Before the text.</summary>
    Left,

    /// <summary>After the text.</summary>
    Right,
}

/// <summary>Corner treatment for a <see cref="Button"/>.</summary>
public enum ButtonShape
{
    /// <summary>Rounded corners from the <c>KitRadiusMd</c> token.</summary>
    Rounded,

    /// <summary>Fully rounded ends.</summary>
    Pill,

    /// <summary>Square corners.</summary>
    Square,
}

/// <summary>Surface treatment of a <see cref="Card"/>.</summary>
public enum CardVariant
{
    /// <summary>Raised surface with a drop shadow driven by <see cref="Card.Elevation"/>.</summary>
    Elevated,

    /// <summary>Flat surface with a border and no shadow.</summary>
    Outlined,

    /// <summary>Tinted surface with neither border nor shadow.</summary>
    Filled,
}

/// <summary>Where a <see cref="Card"/>'s media sits relative to its body.</summary>
public enum CardMediaPlacement
{
    /// <summary>Above the header, bleeding to the card's edges.</summary>
    Top,

    /// <summary>To the left of the body, for list-style cards.</summary>
    Left,

    /// <summary>To the right of the body.</summary>
    Right,

    /// <summary>Below the body, above the footer.</summary>
    Bottom,
}

/// <summary>Horizontal arrangement of a <see cref="Card"/>'s action strip.</summary>
public enum CardActionsAlignment
{
    /// <summary>Packed to the leading edge.</summary>
    Start,

    /// <summary>Centred.</summary>
    Center,

    /// <summary>Packed to the trailing edge. The default, matching platform dialog convention.</summary>
    End,

    /// <summary>Stretched to fill the available width.</summary>
    Stretch,
}

/// <summary>Field treatment for a <see cref="Dropdown"/>.</summary>
public enum FieldVariant
{
    /// <summary>Transparent fill with an outline.</summary>
    Outlined,

    /// <summary>Tinted fill with no outline until focused.</summary>
    Filled,
}

/// <summary>Outline shape of an <see cref="Avatar"/>.</summary>
public enum AvatarShape
{
    /// <summary>A circular avatar.</summary>
    Circle,

    /// <summary>A rounded-square avatar.</summary>
    Square,
}

/// <summary>Optional presence indicator on an <see cref="Avatar"/>.</summary>
public enum AvatarStatus
{
    /// <summary>No status indicator.</summary>
    None,

    /// <summary>Available or successful.</summary>
    Success,

    /// <summary>Away or needs attention.</summary>
    Warning,

    /// <summary>Unavailable or in an error state.</summary>
    Danger,
}

/// <summary>Semantic meaning and visual treatment of an <see cref="Alert"/>.</summary>
public enum AlertSeverity
{
    /// <summary>Neutral informational message.</summary>
    Info,

    /// <summary>Successful outcome.</summary>
    Success,

    /// <summary>Condition requiring attention.</summary>
    Warning,

    /// <summary>Error or destructive condition.</summary>
    Error,
}
