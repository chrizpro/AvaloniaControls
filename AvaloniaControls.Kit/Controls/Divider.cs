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

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == OrientationProperty || change.Property == LabelProperty) UpdatePseudoClasses();
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":horizontal", Orientation == Orientation.Horizontal);
        PseudoClasses.Set(":vertical", Orientation == Orientation.Vertical);
        PseudoClasses.Set(":has-label", Orientation == Orientation.Horizontal && !string.IsNullOrWhiteSpace(Label));
    }
}


