using Avalonia;
using Avalonia.Controls;

namespace AvaloniaControls.Docs;

/// <summary>
/// One labelled row in a playground's options panel: a property name, an optional hint, and
/// whatever editor the page puts in the content slot.
/// </summary>
public class PropRow : ContentControl
{
    /// <summary>Defines the <see cref="Label"/> property.</summary>
    public static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<PropRow, string?>(nameof(Label));

    /// <summary>Defines the <see cref="Hint"/> property.</summary>
    public static readonly StyledProperty<string?> HintProperty =
        AvaloniaProperty.Register<PropRow, string?>(nameof(Hint));

    /// <summary>The property name, rendered in the code face so it reads as an identifier.</summary>
    public string? Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Optional note under the label.</summary>
    public string? Hint
    {
        get => GetValue(HintProperty);
        set => SetValue(HintProperty, value);
    }
}
