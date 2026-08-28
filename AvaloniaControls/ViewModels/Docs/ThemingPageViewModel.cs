using System.Collections.Generic;

namespace AvaloniaControls.ViewModels.Docs;

/// <summary>One design token, rendered by a <see cref="AvaloniaControls.Docs.TokenSwatchView"/>.</summary>
public sealed record DesignToken(string Key, string Description);

/// <summary>
/// The theming page. The swatches are bound by resource key rather than by literal colour, so this
/// page shows whatever a consumer has overridden rather than a snapshot of the defaults.
/// </summary>
public class ThemingPageViewModel : ViewModelBase
{
    public IReadOnlyList<DesignToken> SurfaceTokens { get; } =
    [
        new DesignToken("KitBrushSurface", "Page background"),
        new DesignToken("KitBrushSurfaceRaised", "Cards, popups, anything lifted off the page"),
        new DesignToken("KitBrushSurfaceSunken", "Wells and inset areas"),
        new DesignToken("KitBrushSurfaceVariant", "Tinted fills and filled fields"),
        new DesignToken("KitBrushOutline", "Hairline borders"),
        new DesignToken("KitBrushOutlineStrong", "Borders that need to carry weight"),
    ];

    public IReadOnlyList<DesignToken> ForegroundTokens { get; } =
    [
        new DesignToken("KitBrushForeground", "Body and heading text"),
        new DesignToken("KitBrushForegroundMuted", "Secondary text"),
        new DesignToken("KitBrushForegroundSubtle", "Placeholders and captions"),
        new DesignToken("KitBrushForegroundOnAccent", "Text on a filled accent surface"),
    ];

    public IReadOnlyList<DesignToken> AccentTokens { get; } =
    [
        new DesignToken("KitBrushPrimary", "Filled buttons, active borders"),
        new DesignToken("KitBrushPrimaryHover", "Hover step"),
        new DesignToken("KitBrushPrimaryPressed", "Pressed step"),
        new DesignToken("KitBrushPrimarySubtle", "Tonal fills, selected rows"),
        new DesignToken("KitBrushPrimaryText", "Accent-coloured text and outlines"),
        new DesignToken("KitBrushDanger", "Destructive fills"),
        new DesignToken("KitBrushDangerSubtle", "Destructive tints"),
        new DesignToken("KitBrushDangerText", "Error messages"),
        new DesignToken("KitBrushSuccess", "Confirmation"),
        new DesignToken("KitBrushWarning", "Caution"),
    ];

    public IReadOnlyList<DesignToken> StateTokens { get; } =
    [
        new DesignToken("KitBrushHover", "Neutral hover overlay"),
        new DesignToken("KitBrushPressed", "Neutral pressed overlay"),
        new DesignToken("KitBrushFocusRing", "Keyboard focus"),
        new DesignToken("KitBrushSelectionRing", "Selected card"),
        new DesignToken("KitBrushDisabledBackground", "Disabled fill"),
        new DesignToken("KitBrushDisabledForeground", "Disabled text"),
        new DesignToken("KitBrushScrim", "Busy overlay"),
        new DesignToken("KitBrushSkeletonBase", "Loading placeholder"),
    ];

    public string OverrideExample { get; } =
        """
        <Application.Resources>
            <ResourceDictionary>
                <ResourceDictionary.ThemeDictionaries>
                    <ResourceDictionary x:Key="Light">
                        <SolidColorBrush x:Key="KitBrushPrimary" Color="#FF0E7C66" />
                        <SolidColorBrush x:Key="KitBrushPrimaryHover" Color="#FF0B6754" />
                        <SolidColorBrush x:Key="KitBrushPrimaryText" Color="#FF0B6754" />
                    </ResourceDictionary>
                    <ResourceDictionary x:Key="Dark">
                        <SolidColorBrush x:Key="KitBrushPrimary" Color="#FF2AA189" />
                        <SolidColorBrush x:Key="KitBrushPrimaryHover" Color="#FF3FB89F" />
                        <SolidColorBrush x:Key="KitBrushPrimaryText" Color="#FF3FB89F" />
                    </ResourceDictionary>
                </ResourceDictionary.ThemeDictionaries>
            </ResourceDictionary>
        </Application.Resources>
        """;
}
