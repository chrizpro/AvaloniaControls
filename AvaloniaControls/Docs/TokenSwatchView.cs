using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Controls;

namespace AvaloniaControls.Docs;

/// <summary>
/// Shows the live value of a design token.
/// </summary>
/// <remarks>
/// A control rather than a value converter on purpose. A converter would resolve the resource once
/// and hand back a fixed brush, so the swatches would not follow a theme switch - which is exactly
/// what this page exists to demonstrate. Subscribing to the resource observable keeps each swatch
/// tracking its token, including through a consumer's override.
/// </remarks>
public class TokenSwatchView : TemplatedControl
{
    /// <summary>Defines the <see cref="TokenKey"/> property.</summary>
    public static readonly StyledProperty<string?> TokenKeyProperty =
        AvaloniaProperty.Register<TokenSwatchView, string?>(nameof(TokenKey));

    /// <summary>Defines the <see cref="Description"/> property.</summary>
    public static readonly StyledProperty<string?> DescriptionProperty =
        AvaloniaProperty.Register<TokenSwatchView, string?>(nameof(Description));

    /// <summary>Defines the <see cref="Swatch"/> property.</summary>
    public static readonly StyledProperty<IBrush?> SwatchProperty =
        AvaloniaProperty.Register<TokenSwatchView, IBrush?>(nameof(Swatch));

    /// <summary>The resource key to display.</summary>
    public string? TokenKey
    {
        get => GetValue(TokenKeyProperty);
        set => SetValue(TokenKeyProperty, value);
    }

    /// <summary>What the token is for.</summary>
    public string? Description
    {
        get => GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    /// <summary>The resolved brush, tracked live. Set by this control, read by its template.</summary>
    public IBrush? Swatch
    {
        get => GetValue(SwatchProperty);
        set => SetValue(SwatchProperty, value);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == TokenKeyProperty)
        {
            Rebind();
        }
    }

    /// <inheritdoc />
    protected override void OnAttachedToLogicalTree(Avalonia.LogicalTree.LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        Rebind();
    }

    private void Rebind()
    {
        if (TokenKey is not { Length: > 0 } key)
        {
            Swatch = null;
            return;
        }

        this.Bind(SwatchProperty, this.GetResourceObservable(key));
    }
}
