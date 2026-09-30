using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Templates;

using AvaloniaControls.Kit.Adaptive;

namespace AvaloniaControls.Kit.Controls;

/// <summary>
/// A themed button with emphasis variants, a size ramp, optional icon, and a loading state that
/// suppresses activation.
/// </summary>
/// <remarks>
/// Derives from the built-in <see cref="Avalonia.Controls.Button"/>, so <c>Command</c>,
/// <c>CommandParameter</c>, <c>Click</c>, <c>ClickMode</c>, <c>IsDefault</c> and <c>IsCancel</c> all
/// behave exactly as consumers already expect.
/// </remarks>
[PseudoClasses(":filled", ":tonal", ":outlined", ":text", ":danger", ":danger-outlined",
    ":small", ":medium", ":large", ":loading", ":icon-only", ":has-icon", ":icon-right", ":pill", ":square",
    ":width-compact", ":width-medium", ":width-expanded", ":touch", ":pointer")]
public class Button : Avalonia.Controls.Button
{
    /// <summary>Defines the <see cref="Variant"/> property.</summary>
    public static readonly StyledProperty<ButtonVariant> VariantProperty =
        AvaloniaProperty.Register<Button, ButtonVariant>(nameof(Variant));

    /// <summary>Defines the <see cref="Size"/> property.</summary>
    public static readonly StyledProperty<ControlSize> SizeProperty =
        AvaloniaProperty.Register<Button, ControlSize>(nameof(Size), ControlSize.Medium);

    /// <summary>Defines the <see cref="Shape"/> property.</summary>
    public static readonly StyledProperty<ButtonShape> ShapeProperty =
        AvaloniaProperty.Register<Button, ButtonShape>(nameof(Shape));

    /// <summary>Defines the <see cref="Icon"/> property.</summary>
    public static readonly StyledProperty<object?> IconProperty =
        AvaloniaProperty.Register<Button, object?>(nameof(Icon));

    /// <summary>Defines the <see cref="IconTemplate"/> property.</summary>
    public static readonly StyledProperty<IDataTemplate?> IconTemplateProperty =
        AvaloniaProperty.Register<Button, IDataTemplate?>(nameof(IconTemplate));

    /// <summary>Defines the <see cref="IconPlacement"/> property.</summary>
    public static readonly StyledProperty<IconPlacement> IconPlacementProperty =
        AvaloniaProperty.Register<Button, IconPlacement>(nameof(IconPlacement));

    /// <summary>Defines the <see cref="IsLoading"/> property.</summary>
    public static readonly StyledProperty<bool> IsLoadingProperty =
        AvaloniaProperty.Register<Button, bool>(nameof(IsLoading));

    /// <summary>Defines the <see cref="IsFullWidth"/> property.</summary>
    public static readonly StyledProperty<bool> IsFullWidthProperty =
        AvaloniaProperty.Register<Button, bool>(nameof(IsFullWidth));

    /// <summary>How much visual weight the button carries. Defaults to <see cref="ButtonVariant.Filled"/>.</summary>
    public ButtonVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    /// <summary>Height, padding and type size of the button. Defaults to <see cref="ControlSize.Medium"/>.</summary>
    public ControlSize Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Corner treatment. Defaults to <see cref="ButtonShape.Rounded"/>.</summary>
    public ButtonShape Shape
    {
        get => GetValue(ShapeProperty);
        set => SetValue(ShapeProperty, value);
    }

    /// <summary>
    /// Content shown beside the label. Any object; a string renders as text, a <see cref="Control"/>
    /// renders as-is, anything else goes through <see cref="IconTemplate"/> or the app's data templates.
    /// </summary>
    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Template used to render <see cref="Icon"/>.</summary>
    public IDataTemplate? IconTemplate
    {
        get => GetValue(IconTemplateProperty);
        set => SetValue(IconTemplateProperty, value);
    }

    /// <summary>Which side of the label the icon sits on. Defaults to <see cref="Controls.IconPlacement.Left"/>.</summary>
    public IconPlacement IconPlacement
    {
        get => GetValue(IconPlacementProperty);
        set => SetValue(IconPlacementProperty, value);
    }

    /// <summary>
    /// Shows a spinner in place of the icon and dims the label. While set, the button will not
    /// raise <see cref="Avalonia.Controls.Button.Click"/> or execute its command, so callers do not
    /// have to guard against double submission.
    /// </summary>
    public bool IsLoading
    {
        get => GetValue(IsLoadingProperty);
        set => SetValue(IsLoadingProperty, value);
    }

    /// <summary>Stretches the button across the width offered by its parent.</summary>
    public bool IsFullWidth
    {
        get => GetValue(IsFullWidthProperty);
        set => SetValue(IsFullWidthProperty, value);
    }

    /// <summary>Tracks window width and input modality so the template can respond to both.</summary>
    private readonly AdaptiveWatcher _adaptive;

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Button);

    /// <summary>Creates a <see cref="Button"/>.</summary>
    public Button()
    {
        _adaptive = new AdaptiveWatcher(this, UpdatePseudoClasses);
        UpdatePseudoClasses();
    }

    /// <summary>Whether <see cref="Invoke"/> can activate the button right now.</summary>
    public bool CanInvoke => IsEffectivelyEnabled && !IsLoading && (Command?.CanExecute(CommandParameter) ?? true);

    /// <summary>Activates the button through the same click and command path as pointer or keyboard input.</summary>
    public bool Invoke()
    {
        if (!CanInvoke) return false;
        OnClick();
        return true;
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _adaptive.Attach();
        UpdatePseudoClasses();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _adaptive.Detach();
    }

    /// <inheritdoc />
    protected override void OnClick()
    {
        // Swallow the activation entirely rather than only skipping the command, so the Click event
        // and the command stay consistent with each other.
        if (IsLoading)
        {
            return;
        }

        base.OnClick();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (AdaptiveWatcher.IsAdaptiveProperty(change.Property))
        {
            _adaptive.Refresh();
        }

        if (change.Property == VariantProperty ||
            change.Property == SizeProperty ||
            change.Property == ShapeProperty ||
            change.Property == IsLoadingProperty ||
            change.Property == IconProperty ||
            change.Property == IconPlacementProperty ||
            change.Property == ContentProperty)
        {
            UpdatePseudoClasses();
        }

        if (change.Property == IsFullWidthProperty)
        {
            HorizontalAlignment = IsFullWidth
                ? Avalonia.Layout.HorizontalAlignment.Stretch
                : Avalonia.Layout.HorizontalAlignment.Left;
        }
    }

    private void UpdatePseudoClasses()
    {

        PseudoClasses.Set(":width-compact", _adaptive.FormFactor == FormFactor.Compact);
        PseudoClasses.Set(":width-medium", _adaptive.FormFactor == FormFactor.Medium);
        PseudoClasses.Set(":width-expanded", _adaptive.FormFactor == FormFactor.Expanded);

        PseudoClasses.Set(":touch", _adaptive.IsTouch);
        PseudoClasses.Set(":pointer", !_adaptive.IsTouch);
        PseudoClasses.Set(":filled", Variant == ButtonVariant.Filled);
        PseudoClasses.Set(":tonal", Variant == ButtonVariant.Tonal);
        PseudoClasses.Set(":outlined", Variant == ButtonVariant.Outlined);
        PseudoClasses.Set(":text", Variant == ButtonVariant.Text);
        PseudoClasses.Set(":danger", Variant == ButtonVariant.Danger);
        PseudoClasses.Set(":danger-outlined", Variant == ButtonVariant.DangerOutlined);

        PseudoClasses.Set(":small", Size == ControlSize.Small);
        PseudoClasses.Set(":medium", Size == ControlSize.Medium);
        PseudoClasses.Set(":large", Size == ControlSize.Large);

        PseudoClasses.Set(":pill", Shape == ButtonShape.Pill);
        PseudoClasses.Set(":square", Shape == ButtonShape.Square);

        PseudoClasses.Set(":loading", IsLoading);

        var hasIcon = Icon is not null || IsLoading;
        var hasContent = Content is not null && Content is not string { Length: 0 };
        PseudoClasses.Set(":has-icon", hasIcon);
        PseudoClasses.Set(":icon-only", hasIcon && !hasContent);
        PseudoClasses.Set(":icon-right", IconPlacement == IconPlacement.Right);
    }
}
