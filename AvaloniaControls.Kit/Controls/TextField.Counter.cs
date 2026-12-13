using Avalonia;
using Avalonia.Controls;

namespace AvaloniaControls.Kit.Controls;

public partial class TextField
{
    /// <summary>Defines the <see cref="ShowCharacterCount"/> property.</summary>
    public static readonly StyledProperty<bool> ShowCharacterCountProperty =
        AvaloniaProperty.Register<TextField, bool>(nameof(ShowCharacterCount));

    /// <summary>Defines the <see cref="CharacterCountText"/> property.</summary>
    public static readonly DirectProperty<TextField, string> CharacterCountTextProperty =
        AvaloniaProperty.RegisterDirect<TextField, string>(nameof(CharacterCountText), o => o.CharacterCountText);

    private string _characterCountText = "";

    /// <summary>
    /// Shows how many characters have been typed under the field, at its right edge: "12 / 80" when
    /// <see cref="TextBox.MaxLength"/> is set, and just "12" when it is not.
    /// </summary>
    public bool ShowCharacterCount { get => GetValue(ShowCharacterCountProperty); set => SetValue(ShowCharacterCountProperty, value); }

    /// <summary>The text of the counter, such as "12 / 80".</summary>
    public string CharacterCountText { get => _characterCountText; private set => SetAndRaise(CharacterCountTextProperty, ref _characterCountText, value); }

    private void UpdateCounterProperty(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == ShowCharacterCountProperty || change.Property == TextProperty || change.Property == MaxLengthProperty)
        {
            var length = Text?.Length ?? 0;
            CharacterCountText = MaxLength > 0 ? $"{length} / {MaxLength}" : length.ToString(System.Globalization.CultureInfo.CurrentCulture);
            PseudoClasses.Set(":show-count", ShowCharacterCount);
            PseudoClasses.Set(":over-limit", MaxLength > 0 && length >= MaxLength);
        }
    }
}
