using Avalonia;

namespace AvaloniaControls.Kit;

/// <summary>Localized default action labels. Set KitPreferences.Strings on the application root.</summary>
public sealed record KitStrings(string Apply = "Apply", string Cancel = "Cancel", string Retry = "Retry", string Loading = "Loading…", string NoResults = "No results", string Remove = "Remove", string ExpandPath = "Show full path");

/// <summary>Inherited application preferences shared by control subtrees.</summary>
public static class KitPreferences
{
    /// <summary>Defines a subtree's reduced motion preference. Applications can forward their platform setting here.</summary>
    public static readonly AttachedProperty<bool> ReduceMotionProperty = AvaloniaProperty.RegisterAttached<StyledElement, bool>("ReduceMotion", typeof(KitPreferences), inherits: true);
    /// <summary>Defines localized default action labels for a subtree.</summary>
    public static readonly AttachedProperty<KitStrings> StringsProperty = AvaloniaProperty.RegisterAttached<StyledElement, KitStrings>("Strings", typeof(KitPreferences), new(), inherits: true);
    /// <summary>Gets the reduced motion preference.</summary>
    public static bool GetReduceMotion(StyledElement element) => element.GetValue(ReduceMotionProperty);
    /// <summary>Overrides the reduced motion preference for a subtree.</summary>
    public static void SetReduceMotion(StyledElement element, bool value) => element.SetValue(ReduceMotionProperty, value);
    /// <summary>Gets the localized default labels.</summary>
    public static KitStrings GetStrings(StyledElement element) => element.GetValue(StringsProperty);
    /// <summary>Sets localized default labels for a subtree.</summary>
    public static void SetStrings(StyledElement element, KitStrings value) => element.SetValue(StringsProperty, value);
}
