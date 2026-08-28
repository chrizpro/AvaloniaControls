using Avalonia;
using Avalonia.Data.Converters;

namespace AvaloniaControls.Kit.Primitives;

/// <summary>Converters used by the <see cref="ProgressRing"/> control theme.</summary>
public static class ProgressRingConverters
{
    /// <summary>
    /// Turns a stroke thickness into a uniform margin of half that thickness. An arc's stroke is
    /// centred on its geometry, so without this inset the outer half of the stroke is clipped by
    /// the progress ring's bounds.
    /// </summary>
    public static readonly IValueConverter HalfStrokeToMargin =
        new FuncValueConverter<double, Thickness>(stroke => new Thickness(stroke / 2));
}
