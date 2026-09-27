using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A themed single-line text field with label, supporting text, validation and a clear affordance.</summary>
[TemplatePart("PART_ClearButton", typeof(Avalonia.Controls.Button))]
[PseudoClasses(":field-outlined", ":field-filled", ":small", ":medium", ":large", ":error", ":has-label", ":has-helper", ":clearable", ":has-text")]
public class TextField : TextBox
{
    /// <summary>Defines the <see cref="Variant"/> property.</summary>
    public static readonly StyledProperty<FieldVariant> VariantProperty = AvaloniaProperty.Register<TextField, FieldVariant>(nameof(Variant));
    /// <summary>Defines the <see cref="Size"/> property.</summary>
    public static readonly StyledProperty<ControlSize> SizeProperty = AvaloniaProperty.Register<TextField, ControlSize>(nameof(Size), ControlSize.Medium);
    /// <summary>Defines the <see cref="Label"/> property.</summary>
    public static readonly StyledProperty<string?> LabelProperty = AvaloniaProperty.Register<TextField, string?>(nameof(Label));
    /// <summary>Defines the <see cref="HelperText"/> property.</summary>
    public static readonly StyledProperty<string?> HelperTextProperty = AvaloniaProperty.Register<TextField, string?>(nameof(HelperText));
    /// <summary>Defines the <see cref="ErrorText"/> property.</summary>
    public static readonly StyledProperty<string?> ErrorTextProperty = AvaloniaProperty.Register<TextField, string?>(nameof(ErrorText));
    /// <summary>Defines the <see cref="IsClearable"/> property.</summary>
    public static readonly StyledProperty<bool> IsClearableProperty = AvaloniaProperty.Register<TextField, bool>(nameof(IsClearable));

    /// <summary>Outlined or filled treatment.</summary>
    public FieldVariant Variant { get => GetValue(VariantProperty); set => SetValue(VariantProperty, value); }
    /// <summary>Shared control size ramp.</summary>
    public ControlSize Size { get => GetValue(SizeProperty); set => SetValue(SizeProperty, value); }
    /// <summary>Caption displayed above the entry surface.</summary>
    public string? Label { get => GetValue(LabelProperty); set => SetValue(LabelProperty, value); }
    /// <summary>Supporting text displayed below the surface unless an error is present.</summary>
    public string? HelperText { get => GetValue(HelperTextProperty); set => SetValue(HelperTextProperty, value); }
    /// <summary>Validation text which replaces <see cref="HelperText"/>.</summary>
    public string? ErrorText { get => GetValue(ErrorTextProperty); set => SetValue(ErrorTextProperty, value); }
    /// <summary>Shows a clear action while text is present.</summary>
    public bool IsClearable { get => GetValue(IsClearableProperty); set => SetValue(IsClearableProperty, value); }

    private Avalonia.Controls.Button? _clearButton;

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(TextField);

    /// <summary>Creates a single-line text field.</summary>
    public TextField() => UpdatePseudoClasses();

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_clearButton is not null) _clearButton.Click -= ClearButtonClick;
        base.OnApplyTemplate(e);
        _clearButton = e.NameScope.Find<Avalonia.Controls.Button>("PART_ClearButton");
        if (_clearButton is not null) _clearButton.Click += ClearButtonClick;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property is var property && (property == VariantProperty || property == SizeProperty || property == LabelProperty || property == HelperTextProperty || property == ErrorTextProperty || property == IsClearableProperty || property == TextProperty)) UpdatePseudoClasses();
    }

    /// <summary>Clears the current text.</summary>
    public void ClearText() => SetCurrentValue(TextProperty, string.Empty);

    private void ClearButtonClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => ClearText();

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":field-outlined", Variant == FieldVariant.Outlined);
        PseudoClasses.Set(":field-filled", Variant == FieldVariant.Filled);
        PseudoClasses.Set(":small", Size == ControlSize.Small);
        PseudoClasses.Set(":medium", Size == ControlSize.Medium);
        PseudoClasses.Set(":large", Size == ControlSize.Large);
        PseudoClasses.Set(":error", !string.IsNullOrWhiteSpace(ErrorText));
        PseudoClasses.Set(":has-label", !string.IsNullOrWhiteSpace(Label));
        PseudoClasses.Set(":has-helper", !string.IsNullOrWhiteSpace(ErrorText) || !string.IsNullOrWhiteSpace(HelperText));
        PseudoClasses.Set(":clearable", IsClearable && !string.IsNullOrEmpty(Text));
        PseudoClasses.Set(":has-text", !string.IsNullOrEmpty(Text));
    }
}


