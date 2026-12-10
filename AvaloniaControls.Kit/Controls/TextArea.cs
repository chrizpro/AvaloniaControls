using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia;
using Avalonia.Media;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A multiline <see cref="TextField"/> with the same label, validation and supporting-text contract.</summary>
[PseudoClasses(":multiline")]
public class TextArea : TextField
{
    /// <summary>Identifies the AutoSize property.</summary>
    public static readonly StyledProperty<bool> AutoSizeProperty = AvaloniaProperty.Register<TextArea, bool>(nameof(AutoSize));
    /// <summary>Identifies the MinRows property.</summary>
    public static readonly StyledProperty<int> MinRowsProperty = AvaloniaProperty.Register<TextArea, int>(nameof(MinRows), 3, coerce: (_, value) => Math.Max(1, value));
    /// <summary>Identifies the MaxRows property.</summary>
    public static readonly StyledProperty<int> MaxRowsProperty = AvaloniaProperty.Register<TextArea, int>(nameof(MaxRows), 10, coerce: (_, value) => Math.Max(1, value));
    /// <summary>Provides auto size.</summary>
    public bool AutoSize { get => GetValue(AutoSizeProperty); set => SetValue(AutoSizeProperty, value); }
    /// <summary>Provides min rows.</summary>
    public int MinRows { get => GetValue(MinRowsProperty); set => SetValue(MinRowsProperty, value); }
    /// <summary>Provides max rows.</summary>
    public int MaxRows { get => GetValue(MaxRowsProperty); set => SetValue(MaxRowsProperty, value); }
    private readonly TextBlock _measuringText = new();

    /// <summary>Provides measure override.</summary>
    protected override Size MeasureOverride(Size availableSize)
    {
        if (!AutoSize) return base.MeasureOverride(availableSize);
        var line = double.IsFinite(LineHeight) && LineHeight > 0 ? LineHeight : FontSize * 1.4;
        var chrome = Padding.Top + Padding.Bottom + BorderThickness.Top + BorderThickness.Bottom;
        var supporting = (!string.IsNullOrWhiteSpace(Label) ? 24 : 0) +
            (ReserveHelperSpace || !string.IsNullOrWhiteSpace(HelperText) || !string.IsNullOrWhiteSpace(ErrorText) ? 24 : 0);
        _measuringText.Text = string.IsNullOrEmpty(Text) ? " " : Text;
        _measuringText.FontFamily = FontFamily;
        _measuringText.FontSize = FontSize;
        _measuringText.FontWeight = FontWeight;
        _measuringText.FontStyle = FontStyle;
        _measuringText.LineHeight = line;
        _measuringText.TextWrapping = TextWrapping;
        _measuringText.Measure(new Size(Math.Max(1, availableSize.Width - Padding.Left - Padding.Right - 8), double.PositiveInfinity));
        var height = Math.Clamp(_measuringText.DesiredSize.Height, MinRows * line, Math.Max(MinRows, MaxRows) * line) + chrome + supporting;
        var measured = base.MeasureOverride(new Size(availableSize.Width, height));
        return new Size(measured.Width, Math.Min(height, availableSize.Height));
    }

    /// <summary>Provides on property changed.</summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == AutoSizeProperty || change.Property == MinRowsProperty || change.Property == MaxRowsProperty || change.Property == TextProperty || change.Property == FontSizeProperty) InvalidateMeasure();
    }
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(TextArea);

    /// <summary>Creates a multiline text area.</summary>
    public TextArea()
    {
        AcceptsReturn = true;
        TextWrapping = Avalonia.Media.TextWrapping.Wrap;
        PseudoClasses.Set(":multiline", true);
    }
}

