using Avalonia;
using Avalonia.Data.Converters;

namespace AvaloniaControls.Docs;

/// <summary>Small converters used by the playground shell.</summary>
public static class DocsConverters
{
    /// <summary>
    /// Padding around the hosted page: roomy when the application is standing on its own, tight
    /// when it is an example embedded in a documentation section that supplies its own spacing.
    /// </summary>
    public static readonly IValueConverter ContentMargin =
        new FuncValueConverter<bool, Thickness>(focused => focused ? new Thickness(14) : new Thickness(20));

    /// <summary>Turns a checkbox into an orientation: across the page when checked, down it when not.</summary>
    public static readonly IValueConverter HorizontalWhenTrue =
        new FuncValueConverter<bool, Avalonia.Layout.Orientation>(horizontal => horizontal ? Avalonia.Layout.Orientation.Horizontal : Avalonia.Layout.Orientation.Vertical);
}
