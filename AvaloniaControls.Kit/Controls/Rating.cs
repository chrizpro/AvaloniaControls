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
public class Rating : TemplatedControl
{
    /// <summary>Defines the <see cref="Value"/> property.</summary>
    public static readonly StyledProperty<int> ValueProperty =
        AvaloniaProperty.Register<Rating, int>(nameof(Value), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay, coerce: CoerceValue);
    /// <summary>Defines the <see cref="Maximum"/> property.</summary>
    public static readonly StyledProperty<int> MaximumProperty =
        AvaloniaProperty.Register<Rating, int>(nameof(Maximum), 5, coerce: CoerceMaximum);
    /// <summary>Defines the <see cref="IsReadOnly"/> property.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AvaloniaProperty.Register<Rating, bool>(nameof(IsReadOnly));
    /// <summary>Defines the <see cref="Size"/> property.</summary>
    public static readonly StyledProperty<ControlSize> SizeProperty =
        AvaloniaProperty.Register<Rating, ControlSize>(nameof(Size), ControlSize.Medium);

    /// <summary>The selected value, constrained from zero through <see cref="Maximum"/>.</summary>
    public int Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    /// <summary>Number of available rating steps. Defaults to five.</summary>
    public int Maximum { get => GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    /// <summary>Whether the control is display-only.</summary>
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }
    /// <summary>Visual size of the stars. Defaults to <see cref="ControlSize.Medium"/>.</summary>
    public ControlSize Size { get => GetValue(SizeProperty); set => SetValue(SizeProperty, value); }

    private Panel? _stars;

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Rating);

    /// <summary>Creates a five-step rating control.</summary>
    public Rating()
    {
        Focusable = true;
        UpdatePseudoClasses();
    }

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
        if (change.Property == MaximumProperty && Value > Maximum)
        {
            SetCurrentValue(ValueProperty, Maximum);
        }
        if (change.Property == SizeProperty || change.Property == IsReadOnlyProperty)
        {
            UpdatePseudoClasses();
        }
        if (change.Property == ValueProperty || change.Property == MaximumProperty || change.Property == SizeProperty)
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
            SetCurrentValue(ValueProperty, Math.Clamp((int)(e.GetPosition(this).X / Math.Max(Bounds.Width / Maximum, 1)) + 1, 1, Maximum));
            e.Handled = true;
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
            Key.Left or Key.Down => Value - 1,
            Key.Right or Key.Up => Value + 1,
            Key.Home => 0,
            Key.End => Maximum,
            _ => Value,
        };
        if (value != Value)
        {
            SetCurrentValue(ValueProperty, Math.Clamp(value, 0, Maximum));
            e.Handled = true;
        }
    }

    private static int CoerceMaximum(AvaloniaObject _, int value) => Math.Max(1, value);
    private static int CoerceValue(AvaloniaObject owner, int value) => Math.Clamp(value, 0, ((Rating)owner).Maximum);
    private void UpdateStars()
    {
        if (_stars is null)
        {
            return;
        }

        _stars.Children.Clear();
        TryGetResource("KitBrushPrimary", ActualThemeVariant, out var filled);
        TryGetResource("KitBrushOutlineStrong", ActualThemeVariant, out var empty);
        var fontSize = Size switch { ControlSize.Small => 16, ControlSize.Large => 28, _ => 22 };
        for (var index = 1; index <= Maximum; index++)
        {
            _stars.Children.Add(new TextBlock
            {
                Text = "★",
                FontSize = fontSize,
                Foreground = (IBrush?)(index <= Value ? filled : empty),
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
            });
        }
    }
    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":small", Size == ControlSize.Small);
        PseudoClasses.Set(":medium", Size == ControlSize.Medium);
        PseudoClasses.Set(":large", Size == ControlSize.Large);
        PseudoClasses.Set(":readonly", IsReadOnly);
    }
}




