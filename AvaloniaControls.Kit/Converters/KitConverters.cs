using Avalonia;
using Avalonia.Data.Converters;

namespace AvaloniaControls.Kit.Converters;

/// <summary>Small converters used by the control themes.</summary>
public static class KitConverters
{
    /// <summary>
    /// Turns a child's bounds into a left margin, so an element outside that child can be lined up
    /// with it.
    /// </summary>
    /// <remarks>
    /// The slider's value bubble uses this to follow the thumb. The alternative — putting the
    /// bubble inside the thumb's own template — makes the bubble part of the thumb's desired size,
    /// and <c>Track</c> positions the thumb from that size, so a wide bubble would shorten the
    /// travel of the slider it is reporting on.
    /// </remarks>
    public static readonly IValueConverter RectToLeftMargin =
        new FuncValueConverter<Rect, Thickness>(rect => new Thickness(rect.X, 0, 0, 0));

    /// <summary>The same, for a vertical track.</summary>
    public static readonly IValueConverter RectToTopMargin =
        new FuncValueConverter<Rect, Thickness>(rect => new Thickness(0, rect.Y, 0, 0));
}
