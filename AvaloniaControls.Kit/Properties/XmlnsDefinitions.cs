using Avalonia.Metadata;

// One XAML namespace for the whole library, so consumers write a single prefix:
//   xmlns:kit="https://schemas.avaloniacontrols.dev/kit"
[assembly: XmlnsDefinition(KitXmlns.Uri, "AvaloniaControls.Kit.Controls")]
[assembly: XmlnsDefinition(KitXmlns.Uri, "AvaloniaControls.Kit.Primitives")]
[assembly: XmlnsDefinition(KitXmlns.Uri, "AvaloniaControls.Kit.Adaptive")]
[assembly: XmlnsDefinition(KitXmlns.Uri, "AvaloniaControls.Kit.Converters")]
[assembly: XmlnsDefinition(KitXmlns.Uri, "AvaloniaControls.Kit.Themes")]
[assembly: XmlnsDefinition(KitXmlns.Uri, "AvaloniaControls.Kit.Validation")]
[assembly: XmlnsPrefix(KitXmlns.Uri, "kit")]

/// <summary>The XAML namespace URI exposed by AvaloniaControls.Kit.</summary>
public static class KitXmlns
{
    /// <summary>The XAML namespace URI exposed by AvaloniaControls.Kit.</summary>
    public const string Uri = "https://schemas.avaloniacontrols.dev/kit";
}
