using Avalonia.Data.Converters;

namespace AvaloniaControls.Kit.Controls;

/// <summary>
/// One converter per toolbar button, each answering "is my flag set?".
/// </summary>
/// <remarks>
/// A converter apiece rather than one taking a parameter: a style setter cannot pass a
/// <c>ConverterParameter</c>, and the alternative — a bool property on the control for every tool —
/// would put nine derived properties on the public surface to serve nine template bindings.
/// </remarks>
public static class RichTextConverters
{
    /// <summary>True when the bold button is switched on.</summary>
    public static readonly IValueConverter Bold = For(RichTextTools.Bold);

    /// <summary>True when the italic button is switched on.</summary>
    public static readonly IValueConverter Italic = For(RichTextTools.Italic);

    /// <summary>True when the strikethrough button is switched on.</summary>
    public static readonly IValueConverter Strikethrough = For(RichTextTools.Strikethrough);

    /// <summary>True when the code button is switched on.</summary>
    public static readonly IValueConverter Code = For(RichTextTools.Code);

    /// <summary>True when the heading button is switched on.</summary>
    public static readonly IValueConverter Heading = For(RichTextTools.Heading);

    /// <summary>True when the quote button is switched on.</summary>
    public static readonly IValueConverter Quote = For(RichTextTools.Quote);

    /// <summary>True when the bullet-list button is switched on.</summary>
    public static readonly IValueConverter BulletList = For(RichTextTools.BulletList);

    /// <summary>True when the numbered-list button is switched on.</summary>
    public static readonly IValueConverter NumberedList = For(RichTextTools.NumberedList);

    /// <summary>True when the link button is switched on.</summary>
    public static readonly IValueConverter Link = For(RichTextTools.Link);

    private static IValueConverter For(RichTextTools tool) =>
        new FuncValueConverter<RichTextTools, bool>(tools => tools.HasFlag(tool));
}
