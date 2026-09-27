using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A compact count or status label used to annotate another element.</summary>
[PseudoClasses(":dot")]
public class Badge : ContentControl
{
    /// <summary>Defines the <see cref="IsDot"/> property.</summary>
    public static readonly StyledProperty<bool> IsDotProperty = AvaloniaProperty.Register<Badge, bool>(nameof(IsDot));

    /// <summary>Gets or sets whether this badge is rendered as a content-free status dot.</summary>
    public bool IsDot { get => GetValue(IsDotProperty); set => SetValue(IsDotProperty, value); }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Badge);

    /// <summary>Creates a content badge.</summary>
    public Badge() => UpdatePseudoClasses();

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsDotProperty) UpdatePseudoClasses();
    }

    private void UpdatePseudoClasses() => PseudoClasses.Set(":dot", IsDot);
}

