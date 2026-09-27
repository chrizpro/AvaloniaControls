using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using AvaloniaControls.Kit.Primitives;

using AvaloniaControls.Kit.Adaptive;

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
    ":loading", ":error", ":has-label", ":has-helper", ":has-icon", ":clearable", ":has-value",
    ":width-compact", ":width-medium", ":width-expanded", ":touch", ":pointer", ":sheet")]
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

    /// <summary>Defines the <see cref="Presentation"/> property.</summary>
    public static readonly StyledProperty<DropdownPresentation> PresentationProperty =
        AvaloniaProperty.Register<Dropdown, DropdownPresentation>(nameof(Presentation));

    /// <summary>Defines the <see cref="SheetTitle"/> property.</summary>
    public static readonly StyledProperty<string?> SheetTitleProperty =
        AvaloniaProperty.Register<Dropdown, string?>(nameof(SheetTitle));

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
    /// item source is being fetched. It does not touch <c>IsEnabled</c>, so the
    /// caller keeps control of that.
    /// </summary>
    public bool IsLoading
    {
        get => GetValue(IsLoadingProperty);
        set => SetValue(IsLoadingProperty, value);
    }

    /// <summary>Tracks window width and input modality so the template can respond to both.</summary>
    private readonly AdaptiveWatcher _adaptive;

    private SelectionSheet? _sheet;

    /// <summary>
    /// How the list is presented. <see cref="DropdownPresentation.Auto"/> uses a bottom sheet in a
    /// <see cref="FormFactor.Compact"/> window and the anchored popup everywhere else.
    /// </summary>
    /// <remarks>
    /// The switch is on window width rather than on touch. A touchscreen laptop at full width has
    /// plenty of room for a popup, and pushing a sheet up over a desktop window because someone
    /// tapped instead of clicked would be a worse answer than the one it replaced.
    /// </remarks>
    public DropdownPresentation Presentation
    {
        get => GetValue(PresentationProperty);
        set => SetValue(PresentationProperty, value);
    }

    /// <summary>
    /// Caption at the top of the sheet. Falls back to <see cref="Label"/>, then to
    /// <c>PlaceholderText</c> — a sheet covers the field that explained itself, so it has to say
    /// what is being chosen.
    /// </summary>
    public string? SheetTitle
    {
        get => GetValue(SheetTitleProperty);
        set => SetValue(SheetTitleProperty, value);
    }

    /// <summary>Whether this dropdown would open a sheet rather than a popup right now.</summary>
    public bool UsesSheet => Presentation switch
    {
        DropdownPresentation.Sheet => true,
        DropdownPresentation.Popup => false,
        _ => _adaptive.FormFactor == FormFactor.Compact,
    };

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Dropdown);

    /// <summary>Creates a <see cref="Dropdown"/>.</summary>
    public Dropdown()
    {
        _adaptive = new AdaptiveWatcher(this, UpdatePseudoClasses);
        UpdatePseudoClasses();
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

        if (AdaptiveWatcher.IsAdaptiveProperty(change.Property))
        {
            _adaptive.Refresh();
        }

        // The base ComboBox has already opened its popup by the time this runs, so the sheet path
        // closes it again in the same frame rather than trying to stop it. Intercepting here rather
        // than in a pointer handler means every way of opening the list is covered: a tap, F4,
        // Alt+Down and the space bar all set this one property.
        if (change.Property == IsDropDownOpenProperty && IsDropDownOpen && UsesSheet)
        {
            SetCurrentValue(IsDropDownOpenProperty, false);
            ShowSheet();
        }

        if (change.Property == VariantProperty ||
            change.Property == SizeProperty ||
            change.Property == LabelProperty ||
            change.Property == HelperTextProperty ||
            change.Property == ErrorTextProperty ||
            change.Property == IconProperty ||
            change.Property == IsClearableProperty ||
            change.Property == IsLoadingProperty ||
            change.Property == PresentationProperty ||
            change.Property == SelectedItemProperty)
        {
            UpdatePseudoClasses();
        }
    }

    private void ShowSheet()
    {
        if (_sheet is not null)
        {
            return;
        }

        var sheet = new SelectionSheet
        {
            Title = SheetTitle ?? Label ?? PlaceholderText,
            ItemsSource = ItemsSource,
            ItemTemplate = ItemTemplate,
            SelectedItem = SelectedItem,
        };

        sheet.SelectionCommitted += (_, _) => SetCurrentValue(SelectedItemProperty, sheet.SelectedItem);
        sheet.Closed += (_, _) =>
        {
            _sheet = null;

            // Return focus to the field. Without this the focus ring is left on a control that no
            // longer exists and the next Tab starts over from the top of the window.
            Focus();
        };

        // No overlay layer means no window to put a sheet in, which happens in a design-time
        // preview. Falling back to the popup is better than opening nothing at all.
        if (!sheet.Show(this))
        {
            SetCurrentValue(IsDropDownOpenProperty, true);
            return;
        }

        _sheet = sheet;
    }

    private void UpdatePseudoClasses()
    {

        PseudoClasses.Set(":width-compact", _adaptive.FormFactor == FormFactor.Compact);
        PseudoClasses.Set(":width-medium", _adaptive.FormFactor == FormFactor.Medium);
        PseudoClasses.Set(":width-expanded", _adaptive.FormFactor == FormFactor.Expanded);

        PseudoClasses.Set(":touch", _adaptive.IsTouch);
        PseudoClasses.Set(":pointer", !_adaptive.IsTouch);
        PseudoClasses.Set(":sheet", UsesSheet);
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
