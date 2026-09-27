using Avalonia.Data.Converters;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Detent heights, derived from the space the sheet has to work with.</summary>
/// <remarks>
/// Fractions of the sheet's own bounds rather than fixed pixel heights: a half-height sheet on a
/// 640pt tablet and on a 390pt phone are different numbers and the same idea.
/// </remarks>
public static class SheetConverters
{
    /// <summary>Half the available height.</summary>
    public static readonly IValueConverter Half =
        new FuncValueConverter<double, double>(available => available * 0.5);

    /// <summary>
    /// Most of the available height. Not all of it — a sheet that reaches the top edge stops
    /// reading as a sheet and starts reading as a page that failed to navigate.
    /// </summary>
    public static readonly IValueConverter Large =
        new FuncValueConverter<double, double>(available => available * 0.92);
}
