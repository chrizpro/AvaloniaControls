using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A <see cref="TextField"/> that masks input and can reveal it on demand.</summary>
[PseudoClasses(":revealed")]
public class PasswordField : TextField
{
    /// <summary>Defines the <see cref="IsPasswordRevealed"/> property.</summary>
    public static readonly StyledProperty<bool> IsPasswordRevealedProperty = AvaloniaProperty.Register<PasswordField, bool>(nameof(IsPasswordRevealed));

    /// <summary>Whether the field displays its text instead of masking it.</summary>
    public bool IsPasswordRevealed { get => GetValue(IsPasswordRevealedProperty); set => SetValue(IsPasswordRevealedProperty, value); }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(PasswordField);

    /// <summary>Creates a masked password field.</summary>
    public PasswordField() => UpdateMask();

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsPasswordRevealedProperty) UpdateMask();
    }

    /// <summary>Toggles between masked and revealed display.</summary>
    public void ToggleReveal() => SetCurrentValue(IsPasswordRevealedProperty, !IsPasswordRevealed);

    private void UpdateMask()
    {
        PasswordChar = IsPasswordRevealed ? '\0' : '•';
        PseudoClasses.Set(":revealed", IsPasswordRevealed);
    }
}


