using System.Globalization;
using Avalonia;
using Avalonia.Input;
using Avalonia.Media;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Provides rating. depth.</summary>
public partial class Rating
{
    /// <summary>Identifies the Precision property.</summary>
    public static readonly StyledProperty<double> PrecisionProperty = AvaloniaProperty.Register<Rating, double>(nameof(Precision), 1d,
        validate: value => double.IsFinite(value) && value > 0 && value <= 1);
    /// <summary>Identifies the HighlightSelectedOnly property.</summary>
    public static readonly StyledProperty<bool> HighlightSelectedOnlyProperty = AvaloniaProperty.Register<Rating, bool>(nameof(HighlightSelectedOnly));
    /// <summary>Identifies the EmptySymbolGeometry property.</summary>
    public static readonly StyledProperty<Geometry?> EmptySymbolGeometryProperty = AvaloniaProperty.Register<Rating, Geometry?>(nameof(EmptySymbolGeometry));
    /// <summary>Identifies the ValueTextFormatter property.</summary>
    public static readonly StyledProperty<Func<double, string>?> ValueTextFormatterProperty = AvaloniaProperty.Register<Rating, Func<double, string>?>(nameof(ValueTextFormatter));
    /// <summary>Identifies the HoverValue property.</summary>
    public static readonly DirectProperty<Rating, double?> HoverValueProperty = AvaloniaProperty.RegisterDirect<Rating, double?>(nameof(HoverValue), owner => owner.HoverValue);
    /// <summary>Smallest rating step, between zero and one. AllowHalf remains a compatibility shortcut when Precision is one.</summary>
    public double Precision { get => GetValue(PrecisionProperty); set => SetValue(PrecisionProperty, value); }
    /// <summary>Provides highlight selected only.</summary>
    public bool HighlightSelectedOnly { get => GetValue(HighlightSelectedOnlyProperty); set => SetValue(HighlightSelectedOnlyProperty, value); }
    /// <summary>Provides empty symbol geometry.</summary>
    public Geometry? EmptySymbolGeometry { get => GetValue(EmptySymbolGeometryProperty); set => SetValue(EmptySymbolGeometryProperty, value); }
    /// <summary>Provides value text formatter.</summary>
    public Func<double, string>? ValueTextFormatter { get => GetValue(ValueTextFormatterProperty); set => SetValue(ValueTextFormatterProperty, value); }
    /// <summary>Provides hover value.</summary>
    public double? HoverValue { get => _hoverValue; private set { if (SetAndRaise(HoverValueProperty, ref _hoverValue, value)) { HoverChanged?.Invoke(this, EventArgs.Empty); UpdateStars(); } } }
    /// <summary>Provides value text.</summary>
    public string ValueText => ValueTextFormatter?.Invoke(Value) ?? $"{Value.ToString("0.##", CultureInfo.CurrentCulture)} of {Maximum}";
    /// <summary>Provides hover changed.</summary>
    public event EventHandler? HoverChanged;
    private double? _hoverValue;
    private double RatingStep => Precision == 1 && AllowHalf ? 0.5 : Precision;

    private double RatingAt(Point point)
    {
        if (_stars is null) return Value;
        for (var i = 0; i < _stars.Children.Count; i++)
        {
            var bounds = _stars.Children[i].Bounds;
            if (point.X <= bounds.Right)
            {
                var fraction = Math.Clamp((point.X - bounds.Left) / Math.Max(1, bounds.Width), 0, 1);
                return Math.Clamp(Math.Ceiling((i + fraction) / RatingStep) * RatingStep, RatingStep, Maximum);
            }
        }
        return Maximum;
    }

    /// <summary>Provides on pointer moved.</summary>
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (!IsReadOnly && IsEffectivelyEnabled && _stars is not null) HoverValue = RatingAt(e.GetPosition(_stars));
    }
    /// <summary>Provides on pointer exited.</summary>
    protected override void OnPointerExited(PointerEventArgs e) { base.OnPointerExited(e); HoverValue = null; }
}
