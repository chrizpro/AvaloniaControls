using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Color treatment of a <see cref="Badge"/>.</summary>
public enum BadgeVariant
{
    /// <summary>Solid danger fill: unread counts and errors. The default.</summary>
    Danger,

    /// <summary>Solid primary fill: new or highlighted items.</summary>
    Primary,

    /// <summary>Subtle neutral fill: counts that inform rather than demand attention.</summary>
    Neutral,

    /// <summary>Solid success fill: online, complete, passing.</summary>
    Success,

    /// <summary>Solid warning fill: pending or degraded.</summary>
    Warning,
}

/// <summary>A compact count or status label used to annotate another element.</summary>
/// <remarks>
/// Set <see cref="Count"/> for a number, which is capped at <see cref="MaxCount"/> and hides itself
/// at zero; set <c>Content</c> for anything else; or set <see cref="IsDot"/> for a plain indicator.
/// </remarks>
[PseudoClasses(":dot", ":danger", ":primary", ":neutral", ":success", ":warning", ":hidden", ":subtle", ":outline")]
public class Badge : ContentControl
{
    /// <summary>Defines the <see cref="IsInvisible"/> property.</summary>
    public static readonly StyledProperty<bool> IsInvisibleProperty = AvaloniaProperty.Register<Badge, bool>(nameof(IsInvisible), false);
    /// <summary>Hides the badge without changing its count.</summary>
    public bool IsInvisible { get => GetValue(IsInvisibleProperty); set => SetValue(IsInvisibleProperty, value); }

    /// <summary>Defines the <see cref="CountFormatter"/> property.</summary>
    public static readonly StyledProperty<Func<int, string>?> CountFormatterProperty = AvaloniaProperty.Register<Badge, Func<int, string>?>(nameof(CountFormatter), null);
    /// <summary>Optional formatter for counts, including values above MaxCount.</summary>
    public Func<int, string>? CountFormatter { get => GetValue(CountFormatterProperty); set => SetValue(CountFormatterProperty, value); }

    /// <summary>Defines the <see cref="IsDot"/> property.</summary>
    public static readonly StyledProperty<bool> IsDotProperty = AvaloniaProperty.Register<Badge, bool>(nameof(IsDot));

    /// <summary>Defines the <see cref="Appearance"/> property.</summary>
    public static readonly StyledProperty<Appearance> AppearanceProperty = AvaloniaProperty.Register<Badge, Appearance>(nameof(Appearance), Appearance.Solid);

    /// <summary>
    /// How the <see cref="Variant"/> color is used: <see cref="Appearance.Solid"/>, the default, fills the badge;
    /// <see cref="Appearance.Subtle"/> tints it with the color in the text; and <see cref="Appearance.Outline"/> draws a border and the text.
    /// A dot is always solid.
    /// </summary>
    public Appearance Appearance { get => GetValue(AppearanceProperty); set => SetValue(AppearanceProperty, value); }

    /// <summary>Defines the <see cref="Variant"/> property.</summary>
    public static readonly StyledProperty<BadgeVariant> VariantProperty = AvaloniaProperty.Register<Badge, BadgeVariant>(nameof(Variant));

    /// <summary>Defines the <see cref="Count"/> property.</summary>
    public static readonly StyledProperty<int?> CountProperty = AvaloniaProperty.Register<Badge, int?>(nameof(Count));

    /// <summary>Defines the <see cref="MaxCount"/> property.</summary>
    public static readonly StyledProperty<int> MaxCountProperty =
        AvaloniaProperty.Register<Badge, int>(nameof(MaxCount), 99, coerce: (_, v) => Math.Max(1, v));

    /// <summary>Defines the <see cref="ShowZero"/> property.</summary>
    public static readonly StyledProperty<bool> ShowZeroProperty = AvaloniaProperty.Register<Badge, bool>(nameof(ShowZero));

    /// <summary>Gets or sets whether this badge is rendered as a content-free status dot.</summary>
    public bool IsDot { get => GetValue(IsDotProperty); set => SetValue(IsDotProperty, value); }

    /// <summary>Gets or sets the color treatment. Defaults to <see cref="BadgeVariant.Danger"/>.</summary>
    public BadgeVariant Variant { get => GetValue(VariantProperty); set => SetValue(VariantProperty, value); }

    /// <summary>
    /// Gets or sets a number to show. Above <see cref="MaxCount"/> it reads as <c>99+</c>; at zero the
    /// badge hides unless <see cref="ShowZero"/> is set. Takes precedence over <c>Content</c>.
    /// </summary>
    public int? Count { get => GetValue(CountProperty); set => SetValue(CountProperty, value); }

    /// <summary>Gets or sets the largest count shown exactly. Defaults to 99.</summary>
    public int MaxCount { get => GetValue(MaxCountProperty); set => SetValue(MaxCountProperty, value); }

    /// <summary>Gets or sets whether a <see cref="Count"/> of zero is shown rather than hidden.</summary>
    public bool ShowZero { get => GetValue(ShowZeroProperty); set => SetValue(ShowZeroProperty, value); }

    /// <summary>The text a <see cref="Count"/> is shown as: the number, or the cap followed by a plus.</summary>
    public static string FormatCount(int count, int maxCount) =>
        count > maxCount ? maxCount.ToString(CultureInfo.CurrentCulture) + "+" : count.ToString(CultureInfo.CurrentCulture);

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Badge);

    /// <summary>Creates a content badge.</summary>
    public Badge() => Sync();

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IsDotProperty || change.Property == VariantProperty || change.Property == CountProperty ||
            change.Property == MaxCountProperty || change.Property == ShowZeroProperty || change.Property == IsInvisibleProperty || change.Property == CountFormatterProperty || change.Property == AppearanceProperty)
        {
            Sync();
        }
    }

    private void Sync()
    {
        if (Count is { } count && !IsDot)
        {
            SetCurrentValue(ContentProperty, CountFormatter?.Invoke(count) ?? FormatCount(count, MaxCount));
        }

        PseudoClasses.Set(":dot", IsDot);
        PseudoClasses.Set(":subtle", Appearance == Appearance.Subtle && !IsDot);
        PseudoClasses.Set(":outline", Appearance == Appearance.Outline && !IsDot);
        PseudoClasses.Set(":danger", Variant == BadgeVariant.Danger);
        PseudoClasses.Set(":primary", Variant == BadgeVariant.Primary);
        PseudoClasses.Set(":neutral", Variant == BadgeVariant.Neutral);
        PseudoClasses.Set(":success", Variant == BadgeVariant.Success);
        PseudoClasses.Set(":warning", Variant == BadgeVariant.Warning);

        // A zero count is usually "nothing to see", and a badge reading 0 is noise.
        PseudoClasses.Set(":hidden", IsInvisible || (Count is <= 0 && !ShowZero));
    }
}
