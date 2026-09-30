using Avalonia.Controls;
using Avalonia.Controls.Metadata;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A search-oriented <see cref="TextField"/> with a search glyph and clearable text by default.</summary>
[PseudoClasses(":search")]
public class SearchBar : TextField
{
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(SearchBar);

    /// <summary>Creates a clearable search field.</summary>
    public SearchBar()
    {
        Watermark = "Search";
        IsClearable = true;
        SubmitOnEnter = true;
        PseudoClasses.Set(":search", true);
    }
}

