using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Media;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A person or entity representation with image, initials fallback, and optional presence status.</summary>
[PseudoClasses(":small", ":medium", ":large", ":circle", ":square", ":has-source", ":has-status", ":status-success", ":status-warning", ":status-danger")]
public class Avatar : ContentControl
{
    /// <summary>Defines the <see cref="Source"/> property.</summary>
    public static readonly StyledProperty<IImage?> SourceProperty = AvaloniaProperty.Register<Avatar, IImage?>(nameof(Source));
    /// <summary>Defines the <see cref="Initials"/> property.</summary>
    public static readonly StyledProperty<string?> InitialsProperty = AvaloniaProperty.Register<Avatar, string?>(nameof(Initials));
    /// <summary>Defines the <see cref="Size"/> property.</summary>
    public static readonly StyledProperty<ControlSize> SizeProperty = AvaloniaProperty.Register<Avatar, ControlSize>(nameof(Size), ControlSize.Medium);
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
        if (change.Property is var property && (property == SourceProperty || property == SizeProperty || property == ShapeProperty || property == StatusProperty))
        {
            UpdatePseudoClasses();
        }
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":small", Size == ControlSize.Small);
        PseudoClasses.Set(":medium", Size == ControlSize.Medium);
        PseudoClasses.Set(":large", Size == ControlSize.Large);
        PseudoClasses.Set(":circle", Shape == AvatarShape.Circle);
        PseudoClasses.Set(":square", Shape == AvatarShape.Square);
        PseudoClasses.Set(":has-source", Source is not null);
        PseudoClasses.Set(":has-status", Status != AvatarStatus.None);
        PseudoClasses.Set(":status-success", Status == AvatarStatus.Success);
        PseudoClasses.Set(":status-warning", Status == AvatarStatus.Warning);
        PseudoClasses.Set(":status-danger", Status == AvatarStatus.Danger);
    }
}


