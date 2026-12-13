using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;

namespace AvaloniaControls.Kit.Primitives;

/// <summary>Shape of a skeleton placeholder.</summary>
public enum SkeletonVariant
{
    /// <summary>A rectangle with theme-rounded corners.</summary>
    Rounded,
    /// <summary>A rectangle with square corners.</summary>
    Rectangular,
    /// <summary>An ellipse; use equal width and height for a circle.</summary>
    Circular,
}

/// <summary>
/// A shimmering placeholder block, used to sketch the shape of content that has not loaded yet.
/// <see cref="Controls.Card"/> composes several of these to mirror its own slot layout while
/// <see cref="Controls.Card.IsLoading"/> is set.
/// </summary>
[PseudoClasses(":rectangular", ":circular", ":animated")]
public partial class Skeleton : ContentControl
{
    /// <summary>Creates a rounded skeleton.</summary>
    public Skeleton() => UpdateState();
    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == KitPreferences.ReduceMotionProperty || change.Property == AnimationProperty || change.Property == VariantProperty || change.Property == IsAnimatedProperty) UpdateState();
    }
    private void UpdateState()
    {
        PseudoClasses.Set(":rectangular", Variant == SkeletonVariant.Rectangular);
        PseudoClasses.Set(":circular", Variant == SkeletonVariant.Circular);
        PseudoClasses.Set(":animated", Animation == SkeletonAnimation.Wave && IsAnimated && !KitPreferences.GetReduceMotion(this));
        PseudoClasses.Set(":pulse", Animation == SkeletonAnimation.Pulse && IsAnimated && !KitPreferences.GetReduceMotion(this));
    }
    /// <summary>Defines the <see cref="Variant"/> property.</summary>
    public static readonly StyledProperty<SkeletonVariant> VariantProperty = AvaloniaProperty.Register<Skeleton, SkeletonVariant>(nameof(Variant), SkeletonVariant.Rounded);
    /// <summary>Placeholder shape: Rounded, Rectangular, or Circular.</summary>
    public SkeletonVariant Variant { get => GetValue(VariantProperty); set => SetValue(VariantProperty, value); }

    /// <summary>Defines the <see cref="IsAnimated"/> property.</summary>
    public static readonly StyledProperty<bool> IsAnimatedProperty =
        AvaloniaProperty.Register<Skeleton, bool>(nameof(IsAnimated), true);

    /// <summary>
    /// Whether the shimmer sweep runs. Set to <see langword="false"/> for a static gray block -
    /// worth doing when many skeletons are on screen at once, or to respect a reduced-motion setting.
    /// </summary>
    public bool IsAnimated
    {
        get => GetValue(IsAnimatedProperty);
        set => SetValue(IsAnimatedProperty, value);
    }

    static Skeleton()
    {
        // A skeleton is decorative: it must never take focus or be reachable by tab.
        FocusableProperty.OverrideDefaultValue<Skeleton>(false);
    }
}

