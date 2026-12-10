using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using AvaloniaControls.Kit.Adaptive;

namespace AvaloniaControls.Kit.Controls;

/// <summary>
/// Chooses a color three ways at once: a saturation and brightness square with a hue strip, a hex
/// field, and a palette of swatches. All of them edit the one <see cref="Color"/>.
/// </summary>
/// <remarks>
/// Avalonia's own color picker ships in a separate package. This library references only the core
/// one, so this is built from the core's <see cref="HsvColor"/> and nothing else.
/// </remarks>
[TemplatePart("PART_Hex", typeof(TextBox))]
[TemplatePart("PART_Palette", typeof(ColorPalette))]
public partial class ColorPicker : TemplatedControl
{
    /// <summary>Defines the <see cref="Color"/> property.</summary>
    public static readonly StyledProperty<Color> ColorProperty =
        AvaloniaProperty.Register<ColorPicker, Color>(nameof(Color), Color.FromRgb(0x5B, 0x4B, 0xD6),
            defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    /// <summary>Defines the <see cref="Hue"/> property.</summary>
    public static readonly StyledProperty<double> HueProperty =
        AvaloniaProperty.Register<ColorPicker, double>(nameof(Hue), coerce: (_, v) => Math.Clamp(v, 0, 360));

    /// <summary>Defines the <see cref="Saturation"/> property.</summary>
    public static readonly StyledProperty<double> SaturationProperty =
        AvaloniaProperty.Register<ColorPicker, double>(nameof(Saturation), coerce: (_, v) => Math.Clamp(v, 0, 1));

    /// <summary>Defines the <see cref="Brightness"/> property.</summary>
    public static readonly StyledProperty<double> BrightnessProperty =
        AvaloniaProperty.Register<ColorPicker, double>(nameof(Brightness), coerce: (_, v) => Math.Clamp(v, 0, 1));

    /// <summary>Defines the <see cref="Alpha"/> property.</summary>
    public static readonly StyledProperty<double> AlphaProperty =
        AvaloniaProperty.Register<ColorPicker, double>(nameof(Alpha), 1d, coerce: (_, v) => Math.Clamp(v, 0, 1));

    /// <summary>Defines the <see cref="HexText"/> property.</summary>
    public static readonly StyledProperty<string?> HexTextProperty =
        AvaloniaProperty.Register<ColorPicker, string?>(nameof(HexText));

    /// <summary>Defines the <see cref="IsAlphaEnabled"/> property.</summary>
    public static readonly StyledProperty<bool> IsAlphaEnabledProperty =
        AvaloniaProperty.Register<ColorPicker, bool>(nameof(IsAlphaEnabled));

    /// <summary>Defines the <see cref="ShowSpectrum"/> property.</summary>
    public static readonly StyledProperty<bool> ShowSpectrumProperty =
        AvaloniaProperty.Register<ColorPicker, bool>(nameof(ShowSpectrum), true);

    /// <summary>Defines the <see cref="ShowHex"/> property.</summary>
    public static readonly StyledProperty<bool> ShowHexProperty =
        AvaloniaProperty.Register<ColorPicker, bool>(nameof(ShowHex), true);

    /// <summary>Defines the <see cref="ShowPalette"/> property.</summary>
    public static readonly StyledProperty<bool> ShowPaletteProperty =
        AvaloniaProperty.Register<ColorPicker, bool>(nameof(ShowPalette), true);

    /// <summary>Defines the <see cref="Palette"/> property.</summary>
    public static readonly StyledProperty<IEnumerable<Color>> PaletteProperty =
        AvaloniaProperty.Register<ColorPicker, IEnumerable<Color>>(nameof(Palette), ColorPalette.DefaultColors);

    /// <summary>Defines the <see cref="PreviewBrush"/> property.</summary>
    public static readonly DirectProperty<ColorPicker, IBrush> PreviewBrushProperty =
        AvaloniaProperty.RegisterDirect<ColorPicker, IBrush>(nameof(PreviewBrush), o => o.PreviewBrush);

    /// <summary>Defines the <see cref="OpaqueColor"/> property.</summary>
    public static readonly DirectProperty<ColorPicker, Color> OpaqueColorProperty =
        AvaloniaProperty.RegisterDirect<ColorPicker, Color>(nameof(OpaqueColor), o => o.OpaqueColor);

    /// <summary>Defines the <see cref="CanSelectColor"/> property.</summary>
    public static readonly StyledProperty<Func<Color, bool>?> CanSelectColorProperty =
        AvaloniaProperty.Register<ColorPicker, Func<Color, bool>?>(nameof(CanSelectColor));

    private TextBox? _hex;
    private ColorPalette? _palette;
    private IBrush _previewBrush = Brushes.Transparent;
    private Color _opaqueColor;
    private bool _syncing;

    /// <summary>Creates a <see cref="ColorPicker"/>.</summary>
    public ColorPicker()
    {
        ReadOnlyInput.Install(this, () => IsReadOnly);
        FromColor(writeHex: true);
    }

    /// <summary>Raised when <see cref="Color"/> changes, whichever part of the picker changed it.</summary>
    public event EventHandler? ColorChanged;
    /// <summary>Raised after an imperative color request commits.</summary>
    public event EventHandler? ColorCommitted;

    /// <summary>The chosen color. Binds two-way.</summary>
    public Color Color
    {
        get => GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    /// <summary>Hue of the color, in degrees from 0 to 360.</summary>
    public double Hue
    {
        get => GetValue(HueProperty);
        set => SetValue(HueProperty, value);
    }

    /// <summary>Saturation of the color, from 0 to 1.</summary>
    public double Saturation
    {
        get => GetValue(SaturationProperty);
        set => SetValue(SaturationProperty, value);
    }

    /// <summary>Brightness of the color (the V of HSV), from 0 to 1.</summary>
    public double Brightness
    {
        get => GetValue(BrightnessProperty);
        set => SetValue(BrightnessProperty, value);
    }

    /// <summary>Opacity of the color, from 0 to 1. Stays at 1 unless <see cref="IsAlphaEnabled"/>.</summary>
    public double Alpha
    {
        get => GetValue(AlphaProperty);
        set => SetValue(AlphaProperty, value);
    }

    /// <summary>The color as <c>#RRGGBB</c>, or <c>#AARRGGBB</c> when alpha is enabled. Editing it edits the color.</summary>
    public string? HexText
    {
        get => GetValue(HexTextProperty);
        set => SetValue(HexTextProperty, value);
    }

    /// <summary>Adds an opacity strip, and keeps the alpha channel of the color.</summary>
    public bool IsAlphaEnabled
    {
        get => GetValue(IsAlphaEnabledProperty);
        set => SetValue(IsAlphaEnabledProperty, value);
    }

    /// <summary>Whether the saturation and brightness square, and the strips beside it, are shown.</summary>
    public bool ShowSpectrum
    {
        get => GetValue(ShowSpectrumProperty);
        set => SetValue(ShowSpectrumProperty, value);
    }

    /// <summary>Whether the hex field is shown.</summary>
    public bool ShowHex
    {
        get => GetValue(ShowHexProperty);
        set => SetValue(ShowHexProperty, value);
    }

    /// <summary>Whether the swatches are shown.</summary>
    public bool ShowPalette
    {
        get => GetValue(ShowPaletteProperty);
        set => SetValue(ShowPaletteProperty, value);
    }

    /// <summary>The swatches offered. Defaults to <see cref="ColorPalette.DefaultColors"/>.</summary>
    public IEnumerable<Color> Palette
    {
        get => GetValue(PaletteProperty);
        set => SetValue(PaletteProperty, value);
    }

    /// <summary>A brush of the current color, for the preview.</summary>
    public IBrush PreviewBrush
    {
        get => _previewBrush;
        private set => SetAndRaise(PreviewBrushProperty, ref _previewBrush, value);
    }

    /// <summary>The current color at full opacity: what the opacity strip fades from.</summary>
    public Color OpaqueColor
    {
        get => _opaqueColor;
        private set => SetAndRaise(OpaqueColorProperty, ref _opaqueColor, value);
    }

    /// <summary>Composable policy for imperative color requests.</summary>
    public Func<Color, bool>? CanSelectColor
    {
        get => GetValue(CanSelectColorProperty);
        set => SetValue(CanSelectColorProperty, value);
    }

    /// <summary>Requests a color while preserving the binding.</summary>
    public bool SetColor(Color color)
    {
        if (IsReadOnly || !IsEffectivelyEnabled || color == Color || CanSelectColor?.Invoke(color) == false) return false;
        SetCurrentValue(ColorProperty, color);
        OnColorCommitted();
        return true;
    }

    /// <summary>Parses and commits a hex color.</summary>
    public bool CommitHex(string? text)
    {
        if (!TryParseHex(text, out var color)) return false;
        return SetColor(color);
    }

    /// <summary>Raises <see cref="ColorCommitted"/>.</summary>
    protected virtual void OnColorCommitted() => ColorCommitted?.Invoke(this, EventArgs.Empty);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_hex is not null) _hex.PropertyChanged -= OnHexBoxChanged;
        if (_palette is not null) _palette.SelectionChanged -= OnPaletteChanged;

        base.OnApplyTemplate(e);
        _hex = e.NameScope.Find<TextBox>("PART_Hex");
        _palette = e.NameScope.Find<ColorPalette>("PART_Palette");

        if (_hex is not null)
        {
            _hex.Text = HexText;
            _hex.IsReadOnly = IsReadOnly;
            _hex.PropertyChanged += OnHexBoxChanged;
        }

        if (_palette is not null)
        {
            _palette.SelectedColor = Color;
            _palette.SelectionChanged += OnPaletteChanged;
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IsReadOnlyProperty && _hex is not null) _hex.SetCurrentValue(TextBox.IsReadOnlyProperty, IsReadOnly);

        if (_syncing)
        {
            return;
        }

        if (change.Property == ColorProperty)
        {
            FromColor(writeHex: true);
        }
        else if (change.Property == HueProperty || change.Property == SaturationProperty ||
                 change.Property == BrightnessProperty || change.Property == AlphaProperty)
        {
            FromComponents();
        }
        else if (change.Property == HexTextProperty)
        {
            FromHex();
        }
        else if (change.Property == IsAlphaEnabledProperty)
        {
            // Turning alpha off makes the color opaque; either way the hex gains or loses two digits.
            if (!IsAlphaEnabled && Color.A != 255)
            {
                SetCurrentValue(ColorProperty, Color.FromRgb(Color.R, Color.G, Color.B));
            }
            else
            {
                FromColor(writeHex: true);
            }
        }
    }

    /// <summary>Formats a color the way <see cref="HexText"/> does.</summary>
    public static string ToHex(Color color, bool withAlpha) => withAlpha
        ? $"#{color.A:X2}{color.R:X2}{color.G:X2}{color.B:X2}"
        : $"#{color.R:X2}{color.G:X2}{color.B:X2}";

    /// <summary>Reads <c>RGB</c>, <c>RRGGBB</c> or <c>AARRGGBB</c>, with or without the leading hash.</summary>
    public static bool TryParseHex(string? text, out Color color)
    {
        color = default;
        var digits = text?.Trim().TrimStart('#') ?? string.Empty;

        return digits.Length is 3 or 6 or 8 && digits.All(Uri.IsHexDigit) && Color.TryParse("#" + digits, out color);
    }

    // The color was set from outside, by a swatch, or by the hex field: take the square and the
    // strips to it.
    private void FromColor(bool writeHex)
    {
        _syncing = true;

        try
        {
            var color = Color;

            if (!IsAlphaEnabled && color.A != 255)
            {
                color = Color.FromRgb(color.R, color.G, color.B);
                SetCurrentValue(ColorProperty, color);
            }

            // If the square already describes this color, it is left alone. Converting back from RGB
            // would lose the hue of a gray and the saturation of black, and the thumb would jump.
            if (Compose() != color)
            {
                var hsv = color.ToHsv();

                if (hsv.S > 0 && hsv.V > 0)
                {
                    SetCurrentValue(HueProperty, hsv.H);
                }

                SetCurrentValue(SaturationProperty, hsv.S);
                SetCurrentValue(BrightnessProperty, hsv.V);
                SetCurrentValue(AlphaProperty, color.A / 255d);
            }

            Publish(color, writeHex);
        }
        finally
        {
            _syncing = false;
        }

        ColorChanged?.Invoke(this, EventArgs.Empty);
    }

    // The square or a strip moved: the color follows.
    private void FromComponents()
    {
        var color = Compose();
        _syncing = true;

        try
        {
            SetCurrentValue(ColorProperty, color);
            Publish(color, writeHex: true);
        }
        finally
        {
            _syncing = false;
        }

        ColorChanged?.Invoke(this, EventArgs.Empty);
    }

    // Half-typed hex is not a color yet and is simply waited on. When it does parse, the text is
    // left as typed: rewriting "#abc" to "#AABBCC" under the caret would fight the person typing.
    private void FromHex()
    {
        if (!TryParseHex(HexText, out var color) || color == Color)
        {
            return;
        }

        _syncing = true;
        SetCurrentValue(ColorProperty, color);
        _syncing = false;
        FromColor(writeHex: false);
    }

    private Color Compose() =>
        new HsvColor(IsAlphaEnabled ? Alpha : 1, Hue, Saturation, Brightness).ToRgb();

    private void Publish(Color color, bool writeHex)
    {
        PreviewBrush = new ImmutableSolidColorBrush(color);
        OpaqueColor = Color.FromRgb(color.R, color.G, color.B);

        if (writeHex)
        {
            SetCurrentValue(HexTextProperty, ToHex(color, IsAlphaEnabled));

            if (_hex is not null && _hex.Text != HexText)
            {
                _hex.Text = HexText;
            }
        }

        if (_palette is not null && _palette.SelectedColor != color)
        {
            _palette.SelectedColor = color;
        }
    }

    private void OnHexBoxChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == TextBox.TextProperty && !_syncing && _hex is not null && _hex.Text != HexText)
        {
            if (IsReadOnly || !IsEffectivelyEnabled) _hex.SetCurrentValue(TextBox.TextProperty, HexText);
            else if (!TryParseHex(_hex.Text, out var parsed) || CanSelectColor?.Invoke(parsed) != false)
                SetCurrentValue(HexTextProperty, _hex.Text);
        }
    }

    private void OnPaletteChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (!_syncing && _palette?.SelectedColor is { } color && color != Color)
        {
            SetColor(color);
        }
    }
}

/// <summary>A field that shows a color and its hex value, and opens a <see cref="ColorPicker"/> to change it.</summary>
/// <remarks>
/// The picker opens in a popup under the field, or in a sheet when the window is compact — the same
/// switch <see cref="Dropdown"/> makes, for the same reason.
/// </remarks>
[TemplatePart("PART_Button", typeof(Avalonia.Controls.Button))]
[TemplatePart("PART_Popup", typeof(Popup))]
[TemplatePart("PART_Picker", typeof(ColorPicker))]
public partial class ColorField : PickerField
{
    /// <summary>Defines the <see cref="Color"/> property.</summary>
    public static readonly StyledProperty<Color> ColorProperty =
        ColorPicker.ColorProperty.AddOwner<ColorField>();

    /// <summary>Defines the <see cref="IsAlphaEnabled"/> property.</summary>
    public static readonly StyledProperty<bool> IsAlphaEnabledProperty =
        ColorPicker.IsAlphaEnabledProperty.AddOwner<ColorField>();

    /// <summary>Defines the <see cref="Palette"/> property.</summary>
    public static readonly StyledProperty<IEnumerable<Color>> PaletteProperty =
        ColorPicker.PaletteProperty.AddOwner<ColorField>();

    /// <summary>Defines the <see cref="IsOpen"/> property.</summary>
    public static readonly StyledProperty<bool> IsOpenProperty =
        AvaloniaProperty.Register<ColorField, bool>(nameof(IsOpen), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    /// <summary>Defines the <see cref="PreviewBrush"/> property.</summary>
    public static readonly DirectProperty<ColorField, IBrush> PreviewBrushProperty =
        AvaloniaProperty.RegisterDirect<ColorField, IBrush>(nameof(PreviewBrush), o => o.PreviewBrush);

    /// <summary>Defines the <see cref="HexText"/> property.</summary>
    public static readonly DirectProperty<ColorField, string> HexTextProperty =
        AvaloniaProperty.RegisterDirect<ColorField, string>(nameof(HexText), o => o.HexText);

    private Avalonia.Controls.Button? _button;
    private Popup? _popup;
    private ColorPicker? _picker;
    private Sheet? _sheet;
    private IBrush _previewBrush = Brushes.Transparent;
    private string _hexText = string.Empty;
    private bool _knownOpen;

    /// <summary>Creates a <see cref="ColorField"/>.</summary>
    public ColorField()
    {
        Publish();
    }

    /// <summary>The chosen color. Binds two-way.</summary>
    public Color Color
    {
        get => GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    /// <summary>Offers an opacity strip, and keeps the alpha channel of the color.</summary>
    public bool IsAlphaEnabled
    {
        get => GetValue(IsAlphaEnabledProperty);
        set => SetValue(IsAlphaEnabledProperty, value);
    }

    /// <summary>The swatches offered in the picker.</summary>
    public IEnumerable<Color> Palette
    {
        get => GetValue(PaletteProperty);
        set => SetValue(PaletteProperty, value);
    }

    /// <summary>Whether the picker is showing. Binds two-way.</summary>
    public bool IsOpen
    {
        get => GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    /// <summary>A brush of the current color, for the swatch in the field.</summary>
    public IBrush PreviewBrush
    {
        get => _previewBrush;
        private set => SetAndRaise(PreviewBrushProperty, ref _previewBrush, value);
    }

    /// <summary>The current color as the field writes it.</summary>
    public string HexText
    {
        get => _hexText;
        private set => SetAndRaise(HexTextProperty, ref _hexText, value);
    }

    /// <summary>Whether the picker would open in a sheet rather than a popup right now.</summary>
    public bool UsesSheet => KitAdaptive.ResolveFormFactor(this) == FormFactor.Compact;

    /// <summary>Raised after the picker opens.</summary>
    public event EventHandler? Opened;
    /// <summary>Raised after the picker closes.</summary>
    public event EventHandler? Closed;

    /// <summary>Opens the adaptive picker presentation.</summary>
    public bool Open() { if (IsReadOnly || !IsEffectivelyEnabled) return false; if (IsOpen) return true; SetCurrentValue(IsOpenProperty, true); return IsOpen; }

    /// <summary>Closes the picker presentation.</summary>
    public bool Close() { if (!IsOpen) return false; SetCurrentValue(IsOpenProperty, false); return !IsOpen; }

    /// <summary>Clears the selected color to transparent.</summary>
    public void ClearColor() { if (!IsReadOnly && IsEffectivelyEnabled) SetCurrentValue(ColorProperty, Colors.Transparent); }

    /// <summary>Raises <see cref="Opened"/>.</summary>
    protected virtual void OnOpened() => Opened?.Invoke(this, EventArgs.Empty);
    /// <summary>Raises <see cref="Closed"/>.</summary>
    protected virtual void OnClosed() => Closed?.Invoke(this, EventArgs.Empty);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_button is not null) _button.Click -= OnButtonClick;
        if (_popup is not null) _popup.Closed -= OnPopupClosed;
        if (_picker is not null) _picker.ColorChanged -= OnPickerColorChanged;

        base.OnApplyTemplate(e);
        _button = e.NameScope.Find<Avalonia.Controls.Button>("PART_Button");
        _popup = e.NameScope.Find<Popup>("PART_Popup");
        _picker = e.NameScope.Find<ColorPicker>("PART_Picker");

        if (_button is not null) _button.Click += OnButtonClick;
        if (_popup is not null)
        {
            _popup.PlacementTarget = _button;
            _popup.Closed += OnPopupClosed;
        }

        if (_picker is not null) _picker.ColorChanged += OnPickerColorChanged;
        ApplyColorSessionTemplate(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == RequireConfirmationProperty || change.Property == KitPreferences.StringsProperty) UpdateColorSessionAppearance();
        if (change.Property == ColorProperty || change.Property == IsAlphaEnabledProperty)
        {
            Publish();
        }
        else if (change.Property == IsReadOnlyProperty && IsReadOnly) Close();
        else if (change.Property == IsOpenProperty)
        {
            if (IsOpen && (IsReadOnly || !IsEffectivelyEnabled)) { SetCurrentValue(IsOpenProperty, false); return; }
            if (IsOpen)
            {
                BeginColorSession();
                PresentPicker();
            }
            else
            {
                EndColorSession();
                HidePicker();
            }

            if (_knownOpen != IsOpen) { _knownOpen = IsOpen; if (IsOpen) OnOpened(); else OnClosed(); }
        }
    }

    private void OnButtonClick(object? sender, RoutedEventArgs e) { if (IsOpen) Close(); else Open(); }

    private void OnPopupClosed(object? sender, EventArgs e) => SetCurrentValue(IsOpenProperty, false);

    private void OnPickerColorChanged(object? sender, EventArgs e)
    {
        if (!_syncingFieldPicker && sender is ColorPicker picker && picker.Color != DraftColor) PreviewColor(picker.Color, InputChangeSource.Pointer);
    }

    private void PresentPicker()
    {
        if (UsesSheet)
        {
            var picker = new ColorPicker
            {
                IsAlphaEnabled = IsAlphaEnabled,
                Palette = Palette,
                Color = Color,
                Margin = new Thickness(16, 0, 16, 16),
            };
            picker.ColorChanged += OnPickerColorChanged;

            var sheetContent = new StackPanel(); sheetContent.Children.Add(picker);
            if (RequireConfirmation)
            {
                var actions = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 8, Margin = new Thickness(16) };
                var accept = new Button { Content = KitPreferences.GetStrings(this).Apply }; var cancel = new Button { Content = KitPreferences.GetStrings(this).Cancel };
                accept.Click += ColorAcceptClick; cancel.Click += ColorCancelClick; actions.Children.Add(accept); actions.Children.Add(cancel); sheetContent.Children.Add(actions);
            }
            var sheet = new Sheet { Title = Label ?? "Color", Content = sheetContent };
            sheet.Closed += (_, _) =>
            {
                _sheet = null;
                SetCurrentValue(IsOpenProperty, false);
                Focus();
            };

            // No overlay layer means no window to put a sheet in; the popup is the fallback.
            if (OverlaySheet.Show(sheet, this))
            {
                _sheet = sheet;
                return;
            }
        }

        if (_picker is not null)
        {
            _picker.IsAlphaEnabled = IsAlphaEnabled;
            _picker.Palette = Palette;
            _syncingFieldPicker = true;
            try { _picker.Color = Color; } finally { _syncingFieldPicker = false; }
        }

        if (_popup is not null)
        {
            _popup.IsOpen = true;
        }
    }

    private void HidePicker()
    {
        _sheet?.Close();

        if (_popup is not null)
        {
            _popup.IsOpen = false;
        }
    }

    private void Publish()
    {
        var color = Color;
        PreviewBrush = new ImmutableSolidColorBrush(color);
        HexText = ColorPicker.ToHex(color, IsAlphaEnabled);

        if (_picker is not null && _picker.Color != color)
        {
            _syncingFieldPicker = true;
            try { _picker.Color = color; } finally { _syncingFieldPicker = false; }
        }
    }
}

/// <summary>A wrapping grid of color swatches, one of which can be selected.</summary>
/// <remarks>Derives from <see cref="ListBox"/>; the items are <see cref="Color"/> values.</remarks>
public class ColorPalette : ListBox
{
    /// <summary>Defines the <see cref="SelectedColor"/> property.</summary>
    public static readonly StyledProperty<Color?> SelectedColorProperty =
        AvaloniaProperty.Register<ColorPalette, Color?>(nameof(SelectedColor), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    /// <summary>Creates a <see cref="ColorPalette"/> offering <see cref="DefaultColors"/>.</summary>
    public ColorPalette() => ItemsSource = DefaultColors;

    /// <summary>Sixteen colors that cover the wheel, plus black, gray and white.</summary>
    public static IReadOnlyList<Color> DefaultColors { get; } =
    [
        Color.FromRgb(0xE5, 0x39, 0x35), Color.FromRgb(0xD8, 0x1B, 0x60), Color.FromRgb(0x8E, 0x24, 0xAA),
        Color.FromRgb(0x5B, 0x4B, 0xD6), Color.FromRgb(0x39, 0x49, 0xAB), Color.FromRgb(0x1E, 0x88, 0xE5),
        Color.FromRgb(0x00, 0xAC, 0xC1), Color.FromRgb(0x00, 0x89, 0x7B), Color.FromRgb(0x43, 0xA0, 0x47),
        Color.FromRgb(0xC0, 0xCA, 0x33), Color.FromRgb(0xFD, 0xD8, 0x35), Color.FromRgb(0xFB, 0x8C, 0x00),
        Color.FromRgb(0x6D, 0x4C, 0x41), Color.FromRgb(0x16, 0x16, 0x1D), Color.FromRgb(0x9A, 0x9A, 0xAE),
        Color.FromRgb(0xFF, 0xFF, 0xFF),
    ];

    /// <summary>The selected swatch, or null when the current color is not one of them. Binds two-way.</summary>
    public Color? SelectedColor
    {
        get => GetValue(SelectedColorProperty);
        set => SetValue(SelectedColorProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(ColorPalette);

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) => new ColorSwatch();

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey) =>
        NeedsContainer<ColorSwatch>(item, out recycleKey);

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);

        if (container is ColorSwatch swatch && item is Color color)
        {
            swatch.Color = color;
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == SelectedItemProperty)
        {
            SetCurrentValue(SelectedColorProperty, SelectedItem as Color?);
        }
        else if (change.Property == SelectedColorProperty)
        {
            // A color that is not among the swatches selects nothing, rather than the nearest one.
            var match = SelectedColor is { } color && Items.OfType<Color>().Contains(color) ? (object)color : null;

            if (!Equals(SelectedItem, match))
            {
                SelectedItem = match;
            }
        }
    }
}

/// <summary>One swatch in a <see cref="ColorPalette"/>.</summary>
public class ColorSwatch : ListBoxItem
{
    /// <summary>Defines the <see cref="Color"/> property.</summary>
    public static readonly StyledProperty<Color> ColorProperty =
        AvaloniaProperty.Register<ColorSwatch, Color>(nameof(Color));

    /// <summary>Defines the <see cref="Fill"/> property.</summary>
    public static readonly DirectProperty<ColorSwatch, IBrush> FillProperty =
        AvaloniaProperty.RegisterDirect<ColorSwatch, IBrush>(nameof(Fill), o => o.Fill);

    private IBrush _fill = Brushes.Transparent;

    /// <summary>The color this swatch offers.</summary>
    public Color Color
    {
        get => GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    /// <summary>A brush of <see cref="Color"/>.</summary>
    public IBrush Fill
    {
        get => _fill;
        private set => SetAndRaise(FillProperty, ref _fill, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(ColorSwatch);

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == ColorProperty)
        {
            Fill = new ImmutableSolidColorBrush(Color);
        }
    }
}

/// <summary>The saturation and brightness square of a <see cref="ColorPicker"/>, for one hue.</summary>
public class ColorSpectrum : Control
{
    /// <summary>Defines the <see cref="Hue"/> property.</summary>
    public static readonly StyledProperty<double> HueProperty =
        AvaloniaProperty.Register<ColorSpectrum, double>(nameof(Hue));

    /// <summary>Defines the <see cref="Saturation"/> property.</summary>
    public static readonly StyledProperty<double> SaturationProperty =
        AvaloniaProperty.Register<ColorSpectrum, double>(nameof(Saturation),
            defaultBindingMode: Avalonia.Data.BindingMode.TwoWay, coerce: (_, v) => Math.Clamp(v, 0, 1));

    /// <summary>Defines the <see cref="Brightness"/> property.</summary>
    public static readonly StyledProperty<double> BrightnessProperty =
        AvaloniaProperty.Register<ColorSpectrum, double>(nameof(Brightness), 1d,
            defaultBindingMode: Avalonia.Data.BindingMode.TwoWay, coerce: (_, v) => Math.Clamp(v, 0, 1));

    private const double Corner = 10;
    private const double Thumb = 9;

    // White fading out left to right, then black fading in top to bottom, over the pure hue: the
    // standard construction of an HSV square.
    private static readonly IBrush WhiteFade = new ImmutableLinearGradientBrush(
        [new ImmutableGradientStop(0, Colors.White), new ImmutableGradientStop(1, Color.FromArgb(0, 255, 255, 255))],
        startPoint: new RelativePoint(0, 0, RelativeUnit.Relative), endPoint: new RelativePoint(1, 0, RelativeUnit.Relative));

    private static readonly IBrush BlackFade = new ImmutableLinearGradientBrush(
        [new ImmutableGradientStop(0, Color.FromArgb(0, 0, 0, 0)), new ImmutableGradientStop(1, Colors.Black)],
        startPoint: new RelativePoint(0, 0, RelativeUnit.Relative), endPoint: new RelativePoint(0, 1, RelativeUnit.Relative));

    private bool _dragging;

    static ColorSpectrum()
    {
        AffectsRender<ColorSpectrum>(HueProperty, SaturationProperty, BrightnessProperty);
        FocusableProperty.OverrideDefaultValue<ColorSpectrum>(true);
    }

    /// <summary>The hue the square is drawn for, in degrees.</summary>
    public double Hue
    {
        get => GetValue(HueProperty);
        set => SetValue(HueProperty, value);
    }

    /// <summary>Horizontal position of the thumb, from 0 to 1. Binds two-way.</summary>
    public double Saturation
    {
        get => GetValue(SaturationProperty);
        set => SetValue(SaturationProperty, value);
    }

    /// <summary>Vertical position of the thumb, 1 at the top. Binds two-way.</summary>
    public double Brightness
    {
        get => GetValue(BrightnessProperty);
        set => SetValue(BrightnessProperty, value);
    }

    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        var rect = new Rect(Bounds.Size);
        context.DrawRectangle(new ImmutableSolidColorBrush(new HsvColor(1, Hue, 1, 1).ToRgb()), null, rect, Corner, Corner);
        context.DrawRectangle(WhiteFade, null, rect, Corner, Corner);
        context.DrawRectangle(BlackFade, null, rect, Corner, Corner);

        var center = new Point(Saturation * rect.Width, (1 - Brightness) * rect.Height);
        var current = new HsvColor(1, Hue, Saturation, Brightness).ToRgb();

        // A dark ring outside a white one, so the thumb reads on every color it can be over.
        context.DrawEllipse(null, new Pen(new ImmutableSolidColorBrush(Color.FromArgb(90, 0, 0, 0)), 1), center, Thumb + 1.5, Thumb + 1.5);
        context.DrawEllipse(new ImmutableSolidColorBrush(current), new Pen(Brushes.White, 3), center, Thumb, Thumb);
    }

    /// <inheritdoc />
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            Focus();
            _dragging = true;
            e.Pointer.Capture(this);
            MoveTo(e.GetPosition(this));
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);

        if (_dragging)
        {
            MoveTo(e.GetPosition(this));
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);

        if (_dragging)
        {
            _dragging = false;
            e.Pointer.Capture(null);
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        _dragging = false;
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        var step = e.KeyModifiers.HasFlag(KeyModifiers.Shift) ? 0.1 : 0.02;

        switch (e.Key)
        {
            case Key.Left: SetCurrentValue(SaturationProperty, Saturation - step); break;
            case Key.Right: SetCurrentValue(SaturationProperty, Saturation + step); break;
            case Key.Up: SetCurrentValue(BrightnessProperty, Brightness + step); break;
            case Key.Down: SetCurrentValue(BrightnessProperty, Brightness - step); break;
            default: return;
        }

        e.Handled = true;
    }

    private void MoveTo(Point point)
    {
        if (Bounds.Width <= 0 || Bounds.Height <= 0)
        {
            return;
        }

        SetCurrentValue(SaturationProperty, point.X / Bounds.Width);
        SetCurrentValue(BrightnessProperty, 1 - point.Y / Bounds.Height);
    }
}

/// <summary>What a <see cref="ColorTrack"/> draws along its length.</summary>
public enum ColorTrackKind
{
    /// <summary>The color wheel, red to red.</summary>
    Hue,

    /// <summary>One color, from transparent to opaque over a chequerboard.</summary>
    Alpha,
}

/// <summary>A strip with a thumb: the hue and opacity sliders of a <see cref="ColorPicker"/>.</summary>
public class ColorTrack : Control
{
    /// <summary>Defines the <see cref="Kind"/> property.</summary>
    public static readonly StyledProperty<ColorTrackKind> KindProperty =
        AvaloniaProperty.Register<ColorTrack, ColorTrackKind>(nameof(Kind));

    /// <summary>Defines the <see cref="Value"/> property.</summary>
    public static readonly StyledProperty<double> ValueProperty =
        AvaloniaProperty.Register<ColorTrack, double>(nameof(Value), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    /// <summary>Defines the <see cref="Maximum"/> property.</summary>
    public static readonly StyledProperty<double> MaximumProperty =
        AvaloniaProperty.Register<ColorTrack, double>(nameof(Maximum), 1d);

    /// <summary>Defines the <see cref="Color"/> property.</summary>
    public static readonly StyledProperty<Color> ColorProperty =
        AvaloniaProperty.Register<ColorTrack, Color>(nameof(Color), Colors.Black);

    private static readonly IBrush HueBrush = new ImmutableLinearGradientBrush(
        Enumerable.Range(0, 7).Select(i => new ImmutableGradientStop(i / 6d, new HsvColor(1, i * 60 % 360, 1, 1).ToRgb())).ToArray(),
        startPoint: new RelativePoint(0, 0, RelativeUnit.Relative), endPoint: new RelativePoint(1, 0, RelativeUnit.Relative));

    private static readonly IBrush CheckLight = new ImmutableSolidColorBrush(Color.FromRgb(0xFF, 0xFF, 0xFF));
    private static readonly IBrush CheckDark = new ImmutableSolidColorBrush(Color.FromRgb(0xC8, 0xC8, 0xD0));
    private static readonly IPen ThumbEdge = new ImmutablePen(new ImmutableSolidColorBrush(Color.FromArgb(90, 0, 0, 0)), 1);

    private bool _dragging;

    static ColorTrack()
    {
        AffectsRender<ColorTrack>(KindProperty, ValueProperty, MaximumProperty, ColorProperty);
        FocusableProperty.OverrideDefaultValue<ColorTrack>(true);
    }

    /// <summary>Whether this is a hue strip or an opacity strip.</summary>
    public ColorTrackKind Kind
    {
        get => GetValue(KindProperty);
        set => SetValue(KindProperty, value);
    }

    /// <summary>Position of the thumb, from 0 to <see cref="Maximum"/>. Binds two-way.</summary>
    public double Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>The value at the far end: 360 for a hue in degrees, 1 for an opacity.</summary>
    public double Maximum
    {
        get => GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    /// <summary>The color an opacity strip fades in.</summary>
    public Color Color
    {
        get => GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        var height = Bounds.Height;
        var radius = height / 2;
        var bar = new Rect(0, 3, Bounds.Width, Math.Max(0, height - 6));
        var corner = bar.Height / 2;

        if (Kind == ColorTrackKind.Alpha)
        {
            using (context.PushClip(new RoundedRect(bar, corner)))
            {
                var cell = bar.Height / 2;
                context.FillRectangle(CheckLight, bar);

                for (var i = 0; i * cell < bar.Width; i++)
                {
                    context.FillRectangle(CheckDark, new Rect(i * cell, bar.Y + (i % 2) * cell, cell, cell));
                }
            }

            var fade = new ImmutableLinearGradientBrush(
                [new ImmutableGradientStop(0, Color.FromArgb(0, Color.R, Color.G, Color.B)), new ImmutableGradientStop(1, Color.FromRgb(Color.R, Color.G, Color.B))],
                startPoint: new RelativePoint(0, 0, RelativeUnit.Relative), endPoint: new RelativePoint(1, 0, RelativeUnit.Relative));
            context.DrawRectangle(fade, null, bar, corner, corner);
        }
        else
        {
            context.DrawRectangle(HueBrush, null, bar, corner, corner);
        }

        var x = radius + Fraction * Math.Max(0, Bounds.Width - height);
        var center = new Point(x, radius);
        context.DrawEllipse(Brushes.White, ThumbEdge, center, radius - 0.5, radius - 0.5);
        context.DrawEllipse(new ImmutableSolidColorBrush(Kind == ColorTrackKind.Hue ? new HsvColor(1, Fraction * 360, 1, 1).ToRgb() : Color), null, center, radius - 4, radius - 4);
    }

    /// <inheritdoc />
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            Focus();
            _dragging = true;
            e.Pointer.Capture(this);
            MoveTo(e.GetPosition(this).X);
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);

        if (_dragging)
        {
            MoveTo(e.GetPosition(this).X);
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);

        if (_dragging)
        {
            _dragging = false;
            e.Pointer.Capture(null);
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        _dragging = false;
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        var step = Maximum * (e.KeyModifiers.HasFlag(KeyModifiers.Shift) ? 0.1 : 0.02);

        if (e.Key is Key.Left or Key.Down)
        {
            SetCurrentValue(ValueProperty, Math.Clamp(Value - step, 0, Maximum));
            e.Handled = true;
        }
        else if (e.Key is Key.Right or Key.Up)
        {
            SetCurrentValue(ValueProperty, Math.Clamp(Value + step, 0, Maximum));
            e.Handled = true;
        }
    }

    private double Fraction => Maximum > 0 ? Math.Clamp(Value / Maximum, 0, 1) : 0;

    private void MoveTo(double x)
    {
        // The thumb travels between the rounded ends, so its center never leaves the strip.
        var travel = Bounds.Width - Bounds.Height;

        if (travel > 0)
        {
            SetCurrentValue(ValueProperty, Math.Clamp((x - Bounds.Height / 2) / travel, 0, 1) * Maximum);
        }
    }
}

/// <summary>Puts a <see cref="Sheet"/> created in code into the window's overlay layer, sized to cover it.</summary>
internal static class OverlaySheet
{
    /// <returns>False when there is no overlay layer to put the sheet in.</returns>
    public static bool Show(Sheet sheet, Visual anchor)
    {
        if (OverlayLayer.GetOverlayLayer(anchor) is not { } overlay)
        {
            return false;
        }

        // The overlay layer is a canvas: it gives each child its desired size rather than stretching
        // it, so a sheet that is to cover the window is told the window's size and kept up with it.
        void Match()
        {
            sheet.Width = overlay.Bounds.Width;
            sheet.Height = overlay.Bounds.Height;
        }

        void OnOverlayChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
        {
            if (e.Property == Visual.BoundsProperty)
            {
                Match();
            }
        }

        void OnClosed(object? sender, EventArgs e)
        {
            sheet.Closed -= OnClosed;
            overlay.PropertyChanged -= OnOverlayChanged;
            overlay.Children.Remove(sheet);
        }

        overlay.PropertyChanged += OnOverlayChanged;
        Match();
        overlay.Children.Add(sheet);
        sheet.Closed += OnClosed;
        sheet.IsOpen = true;
        return true;
    }
}
