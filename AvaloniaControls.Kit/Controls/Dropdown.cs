using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;

namespace AvaloniaControls.Kit.Controls;

/// <summary>
/// A themed single-select dropdown with an optional label, helper text and error text, a size ramp,
/// two field treatments, a leading icon, a clear button and a loading state.
/// </summary>
/// <remarks>
/// Derives from <see cref="ComboBox"/>, so item binding, selection, popup placement, keyboard
/// navigation and virtualization are the framework's rather than a reimplementation. Only the
/// template changes. Type-ahead search and multi-select are not in this version.
/// </remarks>
[TemplatePart("PART_ClearButton", typeof(Avalonia.Controls.Button))]
[PseudoClasses(":field-outlined", ":field-filled", ":small", ":medium", ":large",
    ":loading", ":error", ":has-label", ":has-helper", ":has-icon", ":clearable", ":has-value")]
public class Dropdown : ComboBox
{
    /// <summary>Defines the <see cref="Variant"/> property.</summary>
    public static readonly StyledProperty<FieldVariant> VariantProperty =
        AvaloniaProperty.Register<Dropdown, FieldVariant>(nameof(Variant));

    /// <summary>Defines the <see cref="Size"/> property.</summary>
    public static readonly StyledProperty<ControlSize> SizeProperty =
        AvaloniaProperty.Register<Dropdown, ControlSize>(nameof(Size), ControlSize.Medium);

    /// <summary>Defines the <see cref="Label"/> property.</summary>
    public static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<Dropdown, string?>(nameof(Label));

    /// <summary>Defines the <see cref="HelperText"/> property.</summary>
    public static readonly StyledProperty<string?> HelperTextProperty =
        AvaloniaProperty.Register<Dropdown, string?>(nameof(HelperText));

    /// <summary>Defines the <see cref="ErrorText"/> property.</summary>
    public static readonly StyledProperty<string?> ErrorTextProperty =
        AvaloniaProperty.Register<Dropdown, string?>(nameof(ErrorText));

    /// <summary>Defines the <see cref="Icon"/> property.</summary>
    public static readonly StyledProperty<object?> IconProperty =
        AvaloniaProperty.Register<Dropdown, object?>(nameof(Icon));

    /// <summary>Defines the <see cref="IconTemplate"/> property.</summary>
    public static readonly StyledProperty<IDataTemplate?> IconTemplateProperty =
        AvaloniaProperty.Register<Dropdown, IDataTemplate?>(nameof(IconTemplate));

    /// <summary>Defines the <see cref="IsClearable"/> property.</summary>
    public static readonly StyledProperty<bool> IsClearableProperty =
        AvaloniaProperty.Register<Dropdown, bool>(nameof(IsClearable));

    /// <summary>Defines the <see cref="IsLoading"/> property.</summary>
    public static readonly StyledProperty<bool> IsLoadingProperty =
        AvaloniaProperty.Register<Dropdown, bool>(nameof(IsLoading));

    /// <summary>Field treatment. Defaults to <see cref="FieldVariant.Outlined"/>.</summary>
    public FieldVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    /// <summary>Height, padding and type size. Defaults to <see cref="ControlSize.Medium"/>.</summary>
    public ControlSize Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Caption rendered above the field.</summary>
    public string? Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Guidance rendered below the field. Replaced by <see cref="ErrorText"/> when that is set.</summary>
    public string? HelperText
    {
        get => GetValue(HelperTextProperty);
        set => SetValue(HelperTextProperty, value);
    }

    /// <summary>
    /// Validation message. Setting it to a non-empty value puts the field into its error
    /// appearance and takes the place of <see cref="HelperText"/>.
    /// </summary>
    public string? ErrorText
    {
        get => GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    /// <summary>Leading adornment inside the field.</summary>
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

    /// <summary>Shows a clear button while something is selected, resetting the selection.</summary>
    public bool IsClearable
    {
        get => GetValue(IsClearableProperty);
        set => SetValue(IsClearableProperty, value);
    }

    /// <summary>
    /// Swaps the chevron for a progress ring and stops the field accepting input, for while the
    /// item source is being fetched. It does not touch <see cref="InputElement.IsEnabled"/>, so the
    /// caller keeps control of that.
    /// </summary>
    public bool IsLoading
    {
        get => GetValue(IsLoadingProperty);
        set => SetValue(IsLoadingProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Dropdown);

    /// <summary>Creates a <see cref="Dropdown"/>.</summary>
    public Dropdown()
    {
        UpdatePseudoClasses();
    }

    /// <summary>Clears the current selection.</summary>
    public void ClearSelection()
    {
        SelectedItem = null;
        SelectedIndex = -1;
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        if (e.NameScope.Find<Avalonia.Controls.Button>("PART_ClearButton") is { } clear)
        {
            clear.Click += (_, args) =>
            {
                ClearSelection();

                // Without this the click continues into the ComboBox and opens the popup, which is
                // the opposite of what someone pressing "clear" wants.
                args.Handled = true;
            };
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == VariantProperty ||
            change.Property == SizeProperty ||
            change.Property == LabelProperty ||
            change.Property == HelperTextProperty ||
            change.Property == ErrorTextProperty ||
            change.Property == IconProperty ||
            change.Property == IsClearableProperty ||
            change.Property == IsLoadingProperty ||
            change.Property == SelectedItemProperty)
        {
            UpdatePseudoClasses();
        }
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":field-outlined", Variant == FieldVariant.Outlined);
        PseudoClasses.Set(":field-filled", Variant == FieldVariant.Filled);

        PseudoClasses.Set(":small", Size == ControlSize.Small);
        PseudoClasses.Set(":medium", Size == ControlSize.Medium);
        PseudoClasses.Set(":large", Size == ControlSize.Large);

        var hasError = !string.IsNullOrEmpty(ErrorText);
        PseudoClasses.Set(":error", hasError);
        PseudoClasses.Set(":has-label", !string.IsNullOrEmpty(Label));
        PseudoClasses.Set(":has-helper", hasError || !string.IsNullOrEmpty(HelperText));
        PseudoClasses.Set(":has-icon", Icon is not null);
        PseudoClasses.Set(":loading", IsLoading);
        PseudoClasses.Set(":has-value", SelectedItem is not null);
        PseudoClasses.Set(":clearable", IsClearable && SelectedItem is not null && !IsLoading);
    }
}
