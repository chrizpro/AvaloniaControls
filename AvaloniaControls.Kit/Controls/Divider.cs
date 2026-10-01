using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A visual separator for groups of related content.</summary>
[PseudoClasses(":horizontal", ":vertical", ":has-label")]
public class Divider : TemplatedControl
{
    /// <summary>Defines the <see cref="LineThickness"/> property.</summary>
    public static readonly StyledProperty<double> LineThicknessProperty = AvaloniaProperty.Register<Divider, double>(nameof(LineThickness), 1d, coerce: (_, value) => double.IsFinite(value) ? Math.Max(0, value) : 0);
    /// <summary>Thickness of the separator in device-independent pixels.</summary>
    public double LineThickness { get => GetValue(LineThicknessProperty); set => SetValue(LineThicknessProperty, value); }

    /// <summary>Defines the <see cref="LabelAlignment"/> property.</summary>
    public static readonly StyledProperty<HorizontalAlignment> LabelAlignmentProperty = AvaloniaProperty.Register<Divider, HorizontalAlignment>(nameof(LabelAlignment), HorizontalAlignment.Center);
    /// <summary>Positions the label at the left, center, or right of the line.</summary>
    public HorizontalAlignment LabelAlignment { get => GetValue(LabelAlignmentProperty); set => SetValue(LabelAlignmentProperty, value); }

    /// <summary>Defines the <see cref="Orientation"/> property.</summary>
    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<Divider, Orientation>(nameof(Orientation));

    /// <summary>Defines the <see cref="Label"/> property.</summary>
    public static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<Divider, string?>(nameof(Label));

    /// <summary>Gets or sets whether the divider runs horizontally or vertically.</summary>
    public Orientation Orientation { get => GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }

    /// <summary>
    /// Gets or sets text shown in a break in the middle of a horizontal divider, such as <c>OR</c>
    /// between two sign-in methods or a date between two days of messages.
    /// </summary>
    public string? Label { get => GetValue(LabelProperty); set => SetValue(LabelProperty, value); }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Divider);

    /// <summary>Creates a horizontal divider.</summary>
    public Divider() => UpdatePseudoClasses();

    private Grid? _labelGrid;
    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _labelGrid = e.NameScope.Find<Grid>("PART_LabelGrid");
        UpdateLabelAlignment();
    }
    private void UpdateLabelAlignment()
    {
        if (_labelGrid is null) return;
        _labelGrid.ColumnDefinitions[0].Width = LabelAlignment == HorizontalAlignment.Left ? new GridLength(0) : new GridLength(1, GridUnitType.Star);
        _labelGrid.ColumnDefinitions[2].Width = LabelAlignment == HorizontalAlignment.Right ? new GridLength(0) : new GridLength(1, GridUnitType.Star);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == LabelAlignmentProperty) UpdateLabelAlignment();
        if (change.Property == OrientationProperty || change.Property == LabelProperty) UpdatePseudoClasses();
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":horizontal", Orientation == Orientation.Horizontal);
        PseudoClasses.Set(":vertical", Orientation == Orientation.Vertical);
        PseudoClasses.Set(":has-label", Orientation == Orientation.Horizontal && !string.IsNullOrWhiteSpace(Label));
    }
}
