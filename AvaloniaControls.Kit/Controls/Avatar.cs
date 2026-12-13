using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Media;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A person or entity representation with image, initials fallback, and optional presence status.</summary>
[PseudoClasses(":small", ":medium", ":large", ":circle", ":square", ":has-source", ":has-fallback", ":has-status", ":status-success", ":status-warning", ":status-danger", ":tone-1", ":tone-2", ":tone-3", ":tone-4")]
public class Avatar : ContentControl
{
    /// <summary>Defines the <see cref="ImageStretch"/> property.</summary>
    public static readonly StyledProperty<Stretch> ImageStretchProperty = AvaloniaProperty.Register<Avatar, Stretch>(nameof(ImageStretch), Stretch.UniformToFill);
    /// <summary>Scaling applied to the avatar image.</summary>
    public Stretch ImageStretch { get => GetValue(ImageStretchProperty); set => SetValue(ImageStretchProperty, value); }

    /// <summary>Defines the <see cref="FallbackContent"/> property.</summary>
    public static readonly StyledProperty<object?> FallbackContentProperty = AvaloniaProperty.Register<Avatar, object?>(nameof(FallbackContent), null);
    /// <summary>Content used instead of initials when there is no image.</summary>
    public object? FallbackContent { get => GetValue(FallbackContentProperty); set => SetValue(FallbackContentProperty, value); }

    /// <summary>Defines the <see cref="FallbackContentTemplate"/> property.</summary>
    public static readonly StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> FallbackContentTemplateProperty = AvaloniaProperty.Register<Avatar, Avalonia.Controls.Templates.IDataTemplate?>(nameof(FallbackContentTemplate), null);
    /// <summary>Template for fallback content.</summary>
    public Avalonia.Controls.Templates.IDataTemplate? FallbackContentTemplate { get => GetValue(FallbackContentTemplateProperty); set => SetValue(FallbackContentTemplateProperty, value); }

    /// <summary>Defines the <see cref="Source"/> property.</summary>
    public static readonly StyledProperty<IImage?> SourceProperty = AvaloniaProperty.Register<Avatar, IImage?>(nameof(Source));
    /// <summary>Defines the <see cref="Initials"/> property.</summary>
    public static readonly StyledProperty<string?> InitialsProperty = AvaloniaProperty.Register<Avatar, string?>(nameof(Initials));
    /// <summary>Defines the <see cref="Size"/> property.</summary>
    public static readonly StyledProperty<ControlSize> SizeProperty = AvaloniaProperty.Register<Avatar, ControlSize>(nameof(Size), ControlSize.Medium);
    /// <summary>Defines the <see cref="Diameter"/> property.</summary>
    public static readonly StyledProperty<double> DiameterProperty = AvaloniaProperty.Register<Avatar, double>(nameof(Diameter), double.NaN);
    /// <summary>Defines the <see cref="AutoColor"/> property.</summary>
    public static readonly StyledProperty<bool> AutoColorProperty = AvaloniaProperty.Register<Avatar, bool>(nameof(AutoColor));
    /// <summary>Defines the <see cref="ColorSeed"/> property.</summary>
    public static readonly StyledProperty<string?> ColorSeedProperty = AvaloniaProperty.Register<Avatar, string?>(nameof(ColorSeed));
    /// <summary>Defines the <see cref="Shape"/> property.</summary>
    public static readonly StyledProperty<AvatarShape> ShapeProperty = AvaloniaProperty.Register<Avatar, AvatarShape>(nameof(Shape), AvatarShape.Circle);
    /// <summary>Defines the <see cref="Status"/> property.</summary>
    public static readonly StyledProperty<AvatarStatus> StatusProperty = AvaloniaProperty.Register<Avatar, AvatarStatus>(nameof(Status));

    /// <summary>Image rendered when present; initials and content remain fallbacks.</summary>
    public IImage? Source { get => GetValue(SourceProperty); set => SetValue(SourceProperty, value); }
    /// <summary>Short textual fallback, usually one or two initials.</summary>
    public string? Initials { get => GetValue(InitialsProperty); set => SetValue(InitialsProperty, value); }
    /// <summary>Diameter and type scale. Defaults to <see cref="ControlSize.Medium"/>.</summary>
    public ControlSize Size { get => GetValue(SizeProperty); set => SetValue(SizeProperty, value); }
    /// <summary>
    /// An exact width and height in pixels, with the text scaled to fit, for sizes between and beyond small, medium and large.
    /// Not a number, the default, uses <see cref="Size"/>.
    /// </summary>
    public double Diameter { get => GetValue(DiameterProperty); set => SetValue(DiameterProperty, value); }
    /// <summary>
    /// Picks the background and text colors from the person, so a list of people without photos is not a row of identical
    /// circles. The same name always gets the same color.
    /// </summary>
    public bool AutoColor { get => GetValue(AutoColorProperty); set => SetValue(AutoColorProperty, value); }
    /// <summary>What <see cref="AutoColor"/> chooses from, such as a full name or an id. Unset, it uses <see cref="Initials"/>.</summary>
    public string? ColorSeed { get => GetValue(ColorSeedProperty); set => SetValue(ColorSeedProperty, value); }
    /// <summary>Circle or rounded-square presentation.</summary>
    public AvatarShape Shape { get => GetValue(ShapeProperty); set => SetValue(ShapeProperty, value); }
    /// <summary>Optional presence indicator.</summary>
    public AvatarStatus Status { get => GetValue(StatusProperty); set => SetValue(StatusProperty, value); }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Avatar);

    /// <summary>Creates an avatar.</summary>
    public Avatar() => UpdatePseudoClasses();

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property is var property && (property == SourceProperty || property == SizeProperty || property == ShapeProperty || property == StatusProperty || property == FallbackContentProperty ||
            property == AutoColorProperty || property == ColorSeedProperty || property == InitialsProperty))
        {
            UpdatePseudoClasses();
        }

        if (change.Property == DiameterProperty)
        {
            ApplyDiameter();
        }
    }

    private void ApplyDiameter()
    {
        if (double.IsNaN(Diameter) || Diameter <= 0) return;
        SetValue(WidthProperty, Diameter);
        SetValue(HeightProperty, Diameter);
        SetValue(FontSizeProperty, Math.Max(9, Math.Round(Diameter * 0.38)));
    }

    // Five tones from the theme, chosen by a hash that is the same on every run and every machine, which
    // string.GetHashCode is not.
    private int Tone()
    {
        var seed = ColorSeed ?? Initials;
        if (!AutoColor || string.IsNullOrEmpty(seed)) return 0;
        var hash = 17;
        foreach (var character in seed) hash = unchecked(hash * 31 + character);
        return Math.Abs(hash % 5);
    }

    private void UpdatePseudoClasses()
    {
        var tone = Tone();
        for (var i = 1; i <= 4; i++) PseudoClasses.Set($":tone-{i}", tone == i);
        PseudoClasses.Set(":small", Size == ControlSize.Small);
        PseudoClasses.Set(":medium", Size == ControlSize.Medium);
        PseudoClasses.Set(":large", Size == ControlSize.Large);
        PseudoClasses.Set(":circle", Shape == AvatarShape.Circle);
        PseudoClasses.Set(":square", Shape == AvatarShape.Square);
        PseudoClasses.Set(":has-source", Source is not null);
        PseudoClasses.Set(":has-fallback", FallbackContent is not null);
        PseudoClasses.Set(":has-status", Status != AvatarStatus.None);
        PseudoClasses.Set(":status-success", Status == AvatarStatus.Success);
        PseudoClasses.Set(":status-warning", Status == AvatarStatus.Warning);
        PseudoClasses.Set(":status-danger", Status == AvatarStatus.Danger);
    }
}


