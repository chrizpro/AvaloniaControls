using Avalonia;
using Avalonia.Controls.Primitives;

namespace AvaloniaControls.Kit.Primitives;

/// <summary>
/// A shimmering placeholder block, used to sketch the shape of content that has not loaded yet.
/// <see cref="Controls.Card"/> composes several of these to mirror its own slot layout while
/// <see cref="Controls.Card.IsLoading"/> is set.
/// </summary>
public class Skeleton : TemplatedControl
{
    /// <summary>Defines the <see cref="IsAnimated"/> property.</summary>
    public static readonly StyledProperty<bool> IsAnimatedProperty =
        AvaloniaProperty.Register<Skeleton, bool>(nameof(IsAnimated), true);

    /// <summary>
    /// Whether the shimmer sweep runs. Set to <see langword="false"/> for a static grey block -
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
