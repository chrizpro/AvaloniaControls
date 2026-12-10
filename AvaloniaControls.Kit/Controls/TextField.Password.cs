using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Interactivity;

namespace AvaloniaControls.Kit.Controls;

public partial class TextField
{
    /// <summary>Defines the <see cref="IsPassword"/> property.</summary>
    public static readonly StyledProperty<bool> IsPasswordProperty =
        AvaloniaProperty.Register<TextField, bool>(nameof(IsPassword));

    /// <summary>Defines the <see cref="IsPasswordRevealed"/> property.</summary>
    public static readonly StyledProperty<bool> IsPasswordRevealedProperty =
        AvaloniaProperty.Register<TextField, bool>(nameof(IsPasswordRevealed), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Defines the <see cref="ShowRevealButton"/> property.</summary>
    public static readonly StyledProperty<bool> ShowRevealButtonProperty =
        AvaloniaProperty.Register<TextField, bool>(nameof(ShowRevealButton), true);

    private Avalonia.Controls.Button? _revealButton;
    private bool _maskApplied;

    /// <summary>
    /// Masks what is typed, as in a password box: the text shows as dots and cannot be copied out. A reveal button
    /// is shown at the end of the field unless <see cref="ShowRevealButton"/> is off.
    /// </summary>
    public bool IsPassword { get => GetValue(IsPasswordProperty); set => SetValue(IsPasswordProperty, value); }

    /// <summary>Whether a password field shows its text instead of masking it. Binds two-way, and the reveal button sets it.</summary>
    public bool IsPasswordRevealed { get => GetValue(IsPasswordRevealedProperty); set => SetValue(IsPasswordRevealedProperty, value); }

    /// <summary>Shows a Show and Hide button in a password field. Turn it off to reveal from your own control by binding <see cref="IsPasswordRevealed"/>.</summary>
    public bool ShowRevealButton { get => GetValue(ShowRevealButtonProperty); set => SetValue(ShowRevealButtonProperty, value); }

    /// <summary>Raised after the reveal state changes.</summary>
    public event EventHandler? RevealChanged;

    /// <summary>Toggles between masked and revealed display.</summary>
    public bool ToggleReveal() => IsPasswordRevealed ? Conceal() : Reveal();

    /// <summary>Shows the password text. False when the field is not a password field or already shows it.</summary>
    public bool Reveal()
    {
        if (!IsPassword || IsPasswordRevealed) return false;
        SetCurrentValue(IsPasswordRevealedProperty, true);
        return true;
    }

    /// <summary>Masks the password text. False when the field is not a password field or already masks it.</summary>
    public bool Conceal()
    {
        if (!IsPassword || !IsPasswordRevealed) return false;
        SetCurrentValue(IsPasswordRevealedProperty, false);
        return true;
    }

    /// <summary>Raises <see cref="RevealChanged"/>.</summary>
    protected virtual void OnRevealChanged() => RevealChanged?.Invoke(this, EventArgs.Empty);

    private void ApplyPasswordTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
    {
        if (_revealButton is not null) _revealButton.Click -= OnRevealClick;
        _revealButton = e.NameScope.Find<Avalonia.Controls.Button>("PART_RevealButton");
        if (_revealButton is not null) _revealButton.Click += OnRevealClick;
        UpdatePassword();
    }

    private void OnRevealClick(object? sender, RoutedEventArgs e)
    {
        if (!IsEffectivelyEnabled || IsReadOnly) return;
        ToggleReveal();
    }

    private void UpdatePasswordProperty(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == IsPasswordProperty || change.Property == IsPasswordRevealedProperty || change.Property == ShowRevealButtonProperty)
        {
            UpdatePassword();
            if (change.Property == IsPasswordRevealedProperty) OnRevealChanged();
        }
    }

    private void UpdatePassword()
    {
        // The mask is only set and cleared by this property, so a PasswordChar set directly is left alone.
        if (IsPassword)
        {
            PasswordChar = IsPasswordRevealed ? '\0' : '•';
            _maskApplied = true;
        }
        else if (_maskApplied)
        {
            PasswordChar = '\0';
            _maskApplied = false;
        }

        PseudoClasses.Set(":password", IsPassword);
        PseudoClasses.Set(":revealed", IsPassword && IsPasswordRevealed);
        PseudoClasses.Set(":reveal-button", IsPassword && ShowRevealButton);

        if (_revealButton is not null)
        {
            _revealButton.Content = IsPasswordRevealed ? "Hide" : "Show";
            AutomationProperties.SetName(_revealButton, IsPasswordRevealed ? "Hide password" : "Show password");
        }
    }
}
