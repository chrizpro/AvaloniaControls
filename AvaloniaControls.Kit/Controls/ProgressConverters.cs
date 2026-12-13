using Avalonia;
using Avalonia.Data.Converters;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Converters used by the <see cref="Progress"/> control theme.</summary>
public static class ProgressConverters
{
    /// <summary>
    /// Turns a stroke thickness into a uniform margin of half that thickness. An arc's stroke is
    /// centered on its geometry, so without this inset the outer half of the stroke is clipped by
    /// the control's bounds.
    /// </summary>
    public static readonly IValueConverter HalfStrokeToMargin =
        new FuncValueConverter<double, Thickness>(stroke => new Thickness(stroke / 2));
}
