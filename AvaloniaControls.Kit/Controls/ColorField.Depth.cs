using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Provides color field. depth.</summary>
public partial class ColorField
{
    /// <summary>Identifies the RequireConfirmation property.</summary>
    public static readonly StyledProperty<bool> RequireConfirmationProperty = AvaloniaProperty.Register<ColorField, bool>(nameof(RequireConfirmation));
    /// <summary>Identifies the CanSelectColor property.</summary>
    public static readonly StyledProperty<Func<Color, bool>?> CanSelectColorProperty = AvaloniaProperty.Register<ColorField, Func<Color, bool>?>(nameof(CanSelectColor));
    /// <summary>Identifies the DraftColor property.</summary>
    public static readonly DirectProperty<ColorField, Color> DraftColorProperty = AvaloniaProperty.RegisterDirect<ColorField, Color>(nameof(DraftColor), field => field.DraftColor);
    /// <summary>Provides require confirmation.</summary>
    public bool RequireConfirmation { get => GetValue(RequireConfirmationProperty); set => SetValue(RequireConfirmationProperty, value); }
    /// <summary>Provides can select color.</summary>
    public Func<Color, bool>? CanSelectColor { get => GetValue(CanSelectColorProperty); set => SetValue(CanSelectColorProperty, value); }
    /// <summary>Provides draft color.</summary>
    public Color DraftColor { get => _draftColor; private set => SetAndRaise(DraftColorProperty, ref _draftColor, value); }
    /// <summary>Provides preview changed.</summary>
    public event EventHandler<PickerValueEventArgs<Color>>? PreviewChanged;
    /// <summary>Provides accepted.</summary>
    public event EventHandler<PickerValueEventArgs<Color>>? Accepted;
    /// <summary>Provides canceled.</summary>
    public event EventHandler? Canceled;
    private Color _draftColor, _sessionStart;
    private InputChangeSource _colorSource;
    private bool _colorSession, _syncingFieldPicker;
    private Avalonia.Controls.Button? _colorAccept, _colorCancel;
    private void BeginColorSession() { _sessionStart = Color; DraftColor = Color; _colorSession = true; }
    /// <summary>Provides preview color.</summary>
    public bool PreviewColor(Color color, InputChangeSource source = InputChangeSource.Programmatic)
    {
        if (IsReadOnly || !IsEffectivelyEnabled) return false;
        if (!_colorSession) BeginColorSession();
        var previous = DraftColor; DraftColor = color; _colorSource = source;
        if (CanSelectColor?.Invoke(color) == false) { ReportSelectionError("This color is unavailable."); return false; }
        ReportSelectionError(null);
        if (!RequireConfirmation) SetCurrentValue(ColorProperty, color);
        PreviewChanged?.Invoke(this, new(previous, color, source)); return true;
    }
    /// <summary>Provides accept color.</summary>
    public bool AcceptColor()
    {
        if (!_colorSession || IsReadOnly || !IsEffectivelyEnabled || CanSelectColor?.Invoke(DraftColor) == false) return false;
        var previous = _sessionStart; _colorSession = false;
        SetCurrentValue(ColorProperty, DraftColor); ReportSelectionError(null);
        Accepted?.Invoke(this, new(previous, Color, _colorSource)); Close(); return true;
    }
    /// <summary>Provides cancel color.</summary>
    public bool CancelColor()
    {
        if (!_colorSession) return false;
        _colorSession = false; DraftColor = _sessionStart;
        if (!RequireConfirmation) SetCurrentValue(ColorProperty, _sessionStart);
        ReportSelectionError(null); Canceled?.Invoke(this, EventArgs.Empty); Close(); return true;
    }
    private void EndColorSession()
    {
        if (!_colorSession) return;
        if (RequireConfirmation) CancelColor();
        else { _colorSession = false; if (_sessionStart != Color) Accepted?.Invoke(this, new(_sessionStart, Color, _colorSource)); }
    }
    private void ApplyColorSessionTemplate(TemplateAppliedEventArgs e)
    {
        if (_colorAccept is not null) _colorAccept.Click -= ColorAcceptClick;
        if (_colorCancel is not null) _colorCancel.Click -= ColorCancelClick;
        _colorAccept = e.NameScope.Find<Avalonia.Controls.Button>("PART_ColorAccept");
        _colorCancel = e.NameScope.Find<Avalonia.Controls.Button>("PART_ColorCancel");
        if (_colorAccept is not null) _colorAccept.Click += ColorAcceptClick;
        if (_colorCancel is not null) _colorCancel.Click += ColorCancelClick;
        UpdateColorSessionAppearance();
    }
    private void ColorAcceptClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e) { AcceptColor(); e.Handled = true; }
    private void ColorCancelClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e) { CancelColor(); e.Handled = true; }
    private void UpdateColorSessionAppearance()
    {
        PseudoClasses.Set(":confirmation", RequireConfirmation);
        var strings = KitPreferences.GetStrings(this);
        if (_colorAccept is not null) _colorAccept.Content = strings.Apply;
        if (_colorCancel is not null) _colorCancel.Content = strings.Cancel;
    }
}
