namespace AvaloniaControls.Kit.Controls;

/// <summary>Origin of an accepted edit.</summary>
public enum InputChangeSource
{
    /// <summary>Programmatic.</summary>
    Programmatic,
    /// <summary>Pointer.</summary>
    Pointer,
    /// <summary>Keyboard.</summary>
    Keyboard,
    /// <summary>Wheel.</summary>
    Wheel,
    /// <summary>Shortcut.</summary>
    Shortcut,
    /// <summary>Text.</summary>
    Text,
}

/// <summary>Machine-readable reason a picker request cannot be accepted.</summary>
public enum SelectionValidationReason
{
    /// <summary>None.</summary>
    None,
    /// <summary>Incomplete.</summary>
    Incomplete,
    /// <summary>InvalidText.</summary>
    InvalidText,
    /// <summary>BeforeMinimum.</summary>
    BeforeMinimum,
    /// <summary>AfterMaximum.</summary>
    AfterMaximum,
    /// <summary>Excluded.</summary>
    Excluded,
    /// <summary>InvalidRange.</summary>
    InvalidRange,
}

/// <summary>Validation feedback, independently of application-provided error text.</summary>
public sealed class SelectionValidationEventArgs(SelectionValidationReason reason, string? message) : EventArgs
{
    /// <summary>Provides reason.</summary>
    public SelectionValidationReason Reason { get; } = reason;
    /// <summary>Provides message.</summary>
    public string? Message { get; } = message;
}

/// <summary>A labeled, lazily computed picker shortcut. Null means clear.</summary>
public sealed record PickerShortcut<T>(string Label, Func<T?> GetValue, bool Accept = true) where T : struct;

/// <summary>Preview or acceptance context for a nullable picker value.</summary>
public sealed class PickerValueEventArgs<T>(T? previousValue, T? value, InputChangeSource source, string? shortcut = null) : EventArgs where T : struct
{
    /// <summary>Provides previous value.</summary>
    public T? PreviousValue { get; } = previousValue;
    /// <summary>Provides value.</summary>
    public T? Value { get; } = value;
    /// <summary>Provides source.</summary>
    public InputChangeSource Source { get; } = source;
    /// <summary>Provides shortcut.</summary>
    public string? Shortcut { get; } = shortcut;
}
