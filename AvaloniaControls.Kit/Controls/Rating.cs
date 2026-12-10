using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace AvaloniaControls.Kit.Controls;

/// <summary>An accessible, keyboard-operable rating selector rendered as a row of stars.</summary>
[PseudoClasses(":small", ":medium", ":large", ":readonly")]
public partial class Rating : TemplatedControl
{
    /// <summary>Defines the <see cref="AllowClear"/> property.</summary>
    public static readonly StyledProperty<bool> AllowClearProperty = AvaloniaProperty.Register<Rating, bool>(nameof(AllowClear), true);
    /// <summary>Allows interaction to clear the rating to zero.</summary>
    public bool AllowClear { get => GetValue(AllowClearProperty); set => SetValue(AllowClearProperty, value); }

    /// <summary>Defines the <see cref="ToggleOnClick"/> property.</summary>
    public static readonly StyledProperty<bool> ToggleOnClickProperty = AvaloniaProperty.Register<Rating, bool>(nameof(ToggleOnClick), false);
    /// <summary>Clicking the selected rating clears it when AllowClear is enabled.</summary>
    public bool ToggleOnClick { get => GetValue(ToggleOnClickProperty); set => SetValue(ToggleOnClickProperty, value); }

    /// <summary>Defines the <see cref="ActiveBrush"/> property.</summary>
    public static readonly StyledProperty<IBrush?> ActiveBrushProperty = AvaloniaProperty.Register<Rating, IBrush?>(nameof(ActiveBrush), null);
    /// <summary>Custom brush for selected symbols.</summary>
    public IBrush? ActiveBrush { get => GetValue(ActiveBrushProperty); set => SetValue(ActiveBrushProperty, value); }

    /// <summary>Defines the <see cref="InactiveBrush"/> property.</summary>
    public static readonly StyledProperty<IBrush?> InactiveBrushProperty = AvaloniaProperty.Register<Rating, IBrush?>(nameof(InactiveBrush), null);
    /// <summary>Custom brush for unselected symbols.</summary>
    public IBrush? InactiveBrush { get => GetValue(InactiveBrushProperty); set => SetValue(InactiveBrushProperty, value); }

    /// <summary>Defines the <see cref="SymbolGeometry"/> property.</summary>
    public static readonly StyledProperty<Geometry?> SymbolGeometryProperty = AvaloniaProperty.Register<Rating, Geometry?>(nameof(SymbolGeometry), null);
    /// <summary>Custom vector geometry replacing the star.</summary>
    public Geometry? SymbolGeometry { get => GetValue(SymbolGeometryProperty); set => SetValue(SymbolGeometryProperty, value); }

    /// <summary>Defines the <see cref="Value"/> property.</summary>
    public static readonly StyledProperty<double> ValueProperty =
        AvaloniaProperty.Register<Rating, double>(nameof(Value), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay, coerce: CoerceValue);
    /// <summary>Defines the <see cref="Maximum"/> property.</summary>
    public static readonly StyledProperty<int> MaximumProperty =
        AvaloniaProperty.Register<Rating, int>(nameof(Maximum), 5, coerce: CoerceMaximum);
    /// <summary>Defines the <see cref="IsReadOnly"/> property.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AvaloniaProperty.Register<Rating, bool>(nameof(IsReadOnly));
    /// <summary>Defines the <see cref="Size"/> property.</summary>
    public static readonly StyledProperty<ControlSize> SizeProperty =
        AvaloniaProperty.Register<Rating, ControlSize>(nameof(Size), ControlSize.Medium);
    /// <summary>Defines the <see cref="CanRate"/> property.</summary>
    public static readonly StyledProperty<Func<double, bool>?> CanRateProperty =
        AvaloniaProperty.Register<Rating, Func<double, bool>?>(nameof(CanRate));

    /// <summary>The selected value, constrained from zero through <see cref="Maximum"/>.</summary>
    public double Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    /// <summary>Number of available rating steps. Defaults to five.</summary>
    public int Maximum { get => GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    /// <summary>Whether the control is display-only.</summary>
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }
    /// <summary>Visual size of the stars. Defaults to <see cref="ControlSize.Medium"/>.</summary>
    public ControlSize Size { get => GetValue(SizeProperty); set => SetValue(SizeProperty, value); }
    /// <summary>Composable policy for user and imperative rating requests.</summary>
    public Func<double, bool>? CanRate { get => GetValue(CanRateProperty); set => SetValue(CanRateProperty, value); }

    /// <summary>Raised after a rating request commits.</summary>
    public event EventHandler? RatingCommitted;

    /// <summary>Defines whether half ratings can be selected.</summary>
    public static readonly StyledProperty<bool> AllowHalfProperty = AvaloniaProperty.Register<Rating, bool>(nameof(AllowHalf));
    /// <summary>Allows half-star values and half-step keyboard changes.</summary>
    public bool AllowHalf { get => GetValue(AllowHalfProperty); set => SetValue(AllowHalfProperty, value); }

    private Panel? _stars;

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Rating);

    /// <summary>Creates a five-step rating control.</summary>
    public Rating()
    {
        Focusable = true;
        UpdatePseudoClasses();
    }

    /// <summary>Requests a rating between zero and <see cref="Maximum"/>.</summary>
    public bool SetRating(double value)
    {
        var requested = CoerceValue(this, value);
        if (IsReadOnly || !IsEffectivelyEnabled || (!AllowClear && requested == 0) || requested == Value || CanRate?.Invoke(requested) == false) return false;
        SetCurrentValue(ValueProperty, requested);
        OnRatingCommitted();
        return true;
    }

    /// <summary>Clears the rating to zero.</summary>
    public bool ClearRating() => SetRating(0);

    /// <summary>Raises <see cref="RatingCommitted"/>.</summary>
    protected virtual void OnRatingCommitted() => RatingCommitted?.Invoke(this, EventArgs.Empty);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _stars = e.NameScope.Find<Panel>("PART_Stars");
        UpdateStars();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == AllowHalfProperty || change.Property == PrecisionProperty) CoerceValue(ValueProperty);
        if (change.Property == IsReadOnlyProperty && IsReadOnly) HoverValue = null;
        if (change.Property == MaximumProperty && Value > Maximum)
        {
            SetCurrentValue(ValueProperty, Maximum);
        }
        if (change.Property == SizeProperty || change.Property == IsReadOnlyProperty)
        {
            UpdatePseudoClasses();
        }
        if (change.Property == ValueProperty || change.Property == MaximumProperty || change.Property == SizeProperty || change.Property == ActiveBrushProperty || change.Property == InactiveBrushProperty || change.Property == SymbolGeometryProperty || change.Property == EmptySymbolGeometryProperty || change.Property == HighlightSelectedOnlyProperty)
        {
            UpdateStars();
        }
    }

    /// <inheritdoc />
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!IsReadOnly && IsEnabled && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            if (_stars is null || _stars.Children.Count == 0) return;
            var point = e.GetPosition(_stars);
            var last = _stars.Children[^1];
            if (point.X < 0 || point.X > last.Bounds.Right) return;
            var requested = RatingAt(point);
            e.Handled = SetRating(ToggleOnClick && AllowClear && requested == Value ? 0 : requested);
        }
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (IsReadOnly || !IsEnabled)
        {
            return;
        }
        var value = e.Key switch
        {
            Key.Left or Key.Down => Value - RatingStep,
            Key.Right or Key.Up => Value + RatingStep,
            Key.Home => 0,
            Key.End => Maximum,
            _ => Value,
        };
        if (value != Value)
        {
            e.Handled = SetRating(value);
        }
    }

    private static int CoerceMaximum(AvaloniaObject _, int value) => Math.Max(1, value);
    private static double CoerceValue(AvaloniaObject owner, double value)
    {
        var rating = (Rating)owner;
        if (!double.IsFinite(value)) return 0;
        var step = rating.RatingStep;
        return Math.Clamp(Math.Round(value / step, MidpointRounding.AwayFromZero) * step, 0, rating.Maximum);
    }
    private void UpdateStars()
    {
        if (_stars is null)
        {
            return;
        }

        _stars.Children.Clear();
        var displayed = HoverValue ?? Value;
        var size = Size switch { ControlSize.Small => 16, ControlSize.Large => 28, _ => 22 };

        for (var index = 1; index <= Maximum; index++)
        {
            // A drawn star rather than a glyph: the glyph depends on a fallback font that a
            // WebAssembly build does not have, and the brush was read once, so it neither drew in
            // every environment nor followed a theme change. The resource binding does both.
            var star = new Avalonia.Controls.Shapes.Path
            {
                Data = index <= displayed && (!HighlightSelectedOnly || index == Math.Ceiling(displayed)) ? SymbolGeometry ?? StarGeometry : EmptySymbolGeometry ?? SymbolGeometry ?? StarGeometry,
                Stretch = Stretch.Uniform,
                Width = size,
                Height = size,
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
            };

            var active = index <= displayed && (!HighlightSelectedOnly || index == Math.Ceiling(displayed));
            var brush = active ? ActiveBrush : InactiveBrush;
            if (brush is not null) star.Fill = brush;
            else star.Bind(Avalonia.Controls.Shapes.Shape.FillProperty, star.GetResourceObservable(active ? "KitBrushPrimary" : "KitBrushOutlineStrong"));
            if (index - 1 < displayed && displayed < index)
            {
                var selected = new Avalonia.Controls.Shapes.Path
                {
                    Data = SymbolGeometry ?? StarGeometry, Stretch = Stretch.Uniform, Width = size, Height = size,
                    Clip = new RectangleGeometry(new Rect(0, 0, size * (displayed - index + 1), size)),
                };
                if (ActiveBrush is not null) selected.Fill = ActiveBrush;
                else selected.Bind(Avalonia.Controls.Shapes.Shape.FillProperty, selected.GetResourceObservable("KitBrushPrimary"));
                _stars.Children.Add(new Panel { Width = size, Height = size, Children = { star, selected } });
            }
            else _stars.Children.Add(star);
        }
    }

    private static readonly Geometry StarGeometry =
        Geometry.Parse("M 12,1.5 L 15.1,8.3 L 22.5,9 L 16.9,14 L 18.5,21.3 L 12,17.5 L 5.5,21.3 L 7.1,14 L 1.5,9 L 8.9,8.3 Z");

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":small", Size == ControlSize.Small);
        PseudoClasses.Set(":medium", Size == ControlSize.Medium);
        PseudoClasses.Set(":large", Size == ControlSize.Large);
        PseudoClasses.Set(":readonly", IsReadOnly);
    }
}

