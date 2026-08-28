using Avalonia.Data.Converters;

namespace AvaloniaControls.Docs;

/// <summary>Small presentation-only converters used by the documentation shell.</summary>
public static class DocsConverters
{
    /// <summary>Label for the theme switch: it names the theme you would move to, not the current one.</summary>
    public static readonly IValueConverter ThemeLabel =
        new FuncValueConverter<bool, string>(isDark => isDark ? "Light mode" : "Dark mode");

    /// <summary>Turns a resource key into the text shown beside its swatch.</summary>
    public static readonly IValueConverter TrimKitPrefix =
        new FuncValueConverter<string?, string>(key => key?.Replace("KitBrush", string.Empty) ?? string.Empty);
}
