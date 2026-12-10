using Avalonia;
using Avalonia.Controls;

namespace AvaloniaControls.Kit.Primitives;

/// <summary>The visual motion of a loading placeholder.</summary>
public enum SkeletonAnimation
{
    /// <summary>A moving highlight band.</summary>
    Wave,
    /// <summary>A gentle opacity pulse.</summary>
    Pulse,
    /// <summary>No animation.</summary>
    None,
}
public partial class Skeleton
{
    /// <summary>Defines the placeholder animation.</summary>
    public static readonly StyledProperty<SkeletonAnimation> AnimationProperty = AvaloniaProperty.Register<Skeleton, SkeletonAnimation>(nameof(Animation));
    /// <summary>Wave, pulse, or static presentation. Reduced motion disables both animated modes.</summary>
    public SkeletonAnimation Animation { get => GetValue(AnimationProperty); set => SetValue(AnimationProperty, value); }
    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var size = base.MeasureOverride(availableSize);
        if (Content is not Control content) return size;
        content.Measure(availableSize);
        return new(Math.Max(size.Width, content.DesiredSize.Width), Math.Max(size.Height, content.DesiredSize.Height));
    }
}
