using Avalonia.Controls;
using Avalonia.Controls.Metadata;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A multiline <see cref="TextField"/> with the same label, validation and supporting-text contract.</summary>
[PseudoClasses(":multiline")]
public class TextArea : TextField
{
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(TextArea);

    /// <summary>Creates a multiline text area.</summary>
    public TextArea()
    {
        AcceptsReturn = true;
        TextWrapping = Avalonia.Media.TextWrapping.Wrap;
        MinHeight = 112;
        PseudoClasses.Set(":multiline", true);
    }
}


