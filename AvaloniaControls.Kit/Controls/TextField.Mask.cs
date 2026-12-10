using Avalonia;
using Avalonia.Controls;

namespace AvaloniaControls.Kit.Controls;

public partial class TextField
{
    /// <summary>Defines the <see cref="Mask"/> property.</summary>
    public static readonly StyledProperty<string?> MaskProperty = AvaloniaProperty.Register<TextField, string?>(nameof(Mask));

    /// <summary>Defines the <see cref="UnmaskedText"/> property.</summary>
    public static readonly DirectProperty<TextField, string> UnmaskedTextProperty =
        AvaloniaProperty.RegisterDirect<TextField, string>(nameof(UnmaskedText), o => o.UnmaskedText);

    private string _unmaskedText = "";
    private bool _applyingMask;

    /// <summary>
    /// A pattern the text is shaped to as it is typed or pasted, such as <c>(000) 000-0000</c> for a phone number or
    /// <c>0000 0000 0000 0000</c> for a card number. <c>0</c> takes a digit, <c>A</c> a letter and <c>*</c> a letter or digit.
    /// Every other character is shown as it is. <see cref="UnmaskedText"/> is what was typed, without them.
    /// </summary>
    /// <remarks>The caret follows the end of the text, so the mask suits entry that runs forward. Unset, nothing is changed.</remarks>
    public string? Mask { get => GetValue(MaskProperty); set => SetValue(MaskProperty, value); }

    /// <summary>The characters typed into a masked field, without the mask's own punctuation: <c>5551234567</c> for <c>(555) 123-4567</c>.</summary>
    public string UnmaskedText { get => _unmaskedText; private set => SetAndRaise(UnmaskedTextProperty, ref _unmaskedText, value); }

    private static bool IsSlot(char pattern) => pattern is '0' or 'A' or '*';

    private static bool Accepts(char pattern, char character) => pattern switch
    {
        '0' => char.IsDigit(character),
        'A' => char.IsLetter(character),
        _ => char.IsLetterOrDigit(character),
    };

    private void UpdateMaskProperty(AvaloniaPropertyChangedEventArgs change)
    {
        if (_applyingMask || (change.Property != TextProperty && change.Property != MaskProperty)) return;
        if (string.IsNullOrEmpty(Mask))
        {
            UnmaskedText = Text ?? "";
            return;
        }

        if (change.Property == MaskProperty && MaxLength == 0) SetCurrentValue(MaxLengthProperty, Mask.Length);

        var mask = Mask;
        var raw = new System.Text.StringBuilder();
        var text = Text ?? "";
        var at = 0;

        // Walk the pattern and the text together: a literal the person typed is consumed, one they did not is skipped,
        // and a character that does not fit its slot is dropped.
        foreach (var pattern in mask)
        {
            if (at >= text.Length) break;
            if (IsSlot(pattern))
            {
                while (at < text.Length && !Accepts(pattern, text[at])) at++;
                if (at < text.Length) raw.Append(text[at++]);
            }
            else if (text[at] == pattern)
            {
                at++;
            }
        }

        var shaped = Shape(mask, raw.ToString());
        UnmaskedText = raw.ToString();
        if (shaped == text) return;

        _applyingMask = true;
        try
        {
            SetCurrentValue(TextProperty, shaped);
            CaretIndex = shaped.Length;
        }
        finally
        {
            _applyingMask = false;
        }
    }

    // Literals are only written when more input follows them, so a trailing one never blocks a backspace.
    private static string Shape(string mask, string raw)
    {
        var shaped = new System.Text.StringBuilder();
        var used = 0;
        foreach (var pattern in mask)
        {
            if (used >= raw.Length) break;
            if (IsSlot(pattern)) shaped.Append(raw[used++]);
            else shaped.Append(pattern);
        }

        return shaped.ToString();
    }
}
