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

    /// <summary>Raised after the reveal state changes.</summary>
    public event EventHandler? RevealChanged;

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(PasswordField);

    /// <summary>Creates a masked password field.</summary>
    public PasswordField() => UpdateMask();

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsPasswordRevealedProperty)
        {
            UpdateMask();
            OnRevealChanged();
        }
    }

    /// <summary>Toggles between masked and revealed display.</summary>
    public bool ToggleReveal() => IsPasswordRevealed ? Conceal() : Reveal();

    /// <summary>Shows the password text.</summary>
    public bool Reveal() { if (IsPasswordRevealed) return false; SetCurrentValue(IsPasswordRevealedProperty, true); return true; }

    /// <summary>Masks the password text.</summary>
    public bool Conceal() { if (!IsPasswordRevealed) return false; SetCurrentValue(IsPasswordRevealedProperty, false); return true; }

    /// <summary>Raises <see cref="RevealChanged"/>.</summary>
    protected virtual void OnRevealChanged() => RevealChanged?.Invoke(this, EventArgs.Empty);

    private void UpdateMask()
    {
        PasswordChar = IsPasswordRevealed ? '\0' : '•';
        PseudoClasses.Set(":revealed", IsPasswordRevealed);
    }
}

