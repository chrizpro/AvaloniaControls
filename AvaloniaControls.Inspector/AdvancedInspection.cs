using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.VisualTree;

namespace AvaloniaControls.Inspector;

/// <summary>Supplies an application-defined, read-only section of diagnostic context.</summary>
public interface IInspectorContextProvider
{
    InspectorContextSection? Describe(Control selected);
}

public sealed record InspectorDependency(string From, string To, string Relationship);
public sealed record InspectorContextSection(string Name, IReadOnlyDictionary<string, string?> Values,
    IReadOnlyList<InspectorDependency>? Dependencies = null);

internal static class AdvancedInspection
{
    private const BindingFlags StorageFlags = BindingFlags.Instance | BindingFlags.NonPublic;
    private static readonly FieldInfo? ElementResources = typeof(StyledElement).GetField("_resources", StorageFlags);
    private static readonly FieldInfo? ElementStyles = typeof(StyledElement).GetField("_styles", StorageFlags);
    private static readonly FieldInfo? AppResources = typeof(Application).GetField("_resources", StorageFlags);
    private static readonly FieldInfo? AppStyles = typeof(Application).GetField("_styles", StorageFlags);
    private static readonly FieldInfo? StylesResources = typeof(Styles).GetField("_resources", StorageFlags);
    private static readonly FieldInfo? StyleResources = typeof(StyleBase).GetField("_resources", StorageFlags);
    private static readonly FieldInfo? IncludeDictionary = typeof(ResourceInclude).GetField("_loaded", StorageFlags);

    internal sealed record ContextReport(string Status, string Control, IReadOnlyList<InspectorContextSection> Sections,
        IReadOnlyList<string> Errors);

    public static ContextReport Context(Control target, InspectorOptions options)
    {
        var sections = new List<InspectorContextSection>();
        var bindings = AvaloniaPropertyRegistry.Instance.GetRegistered(target.GetType()).Distinct()
            .Select(property => (Property: property, Binding: LiveControlInspection.ReadBinding(target, property)))
            .Where(pair => pair.Binding?.Description is { Length: > 0 })
            .Take(16).Select(pair => new InspectorDependency(
                Limit(string.Join(" / ", new[] { pair.Binding!.SourceObjectType, pair.Binding.Description }.OfType<string>())),
                Limit($"{Describe(target)}.{pair.Property.Name}"), "Observed binding")).ToArray();
        if (bindings.Length > 0)
            sections.Add(new("Observed bindings", new Dictionary<string, string?>(), bindings));
        var errors = new List<string>();
        foreach (var provider in options.ContextProviders.Take(12))
        {
            try
            {
                if (provider.Describe(target) is { } section)
                    sections.Add(new(Limit(section.Name), section.Values.Take(32)
                        .Select(pair => (Key: Limit(pair.Key), Value: pair.Value == null ? null : Limit(pair.Value)))
                        .DistinctBy(pair => pair.Key).ToDictionary(pair => pair.Key, pair => pair.Value),
                        section.Dependencies?.Take(32).Select(edge =>
                            new InspectorDependency(Limit(edge.From), Limit(edge.To), Limit(edge.Relationship))).ToArray()));
            }
            catch (Exception error)
            {
                errors.Add($"{provider.GetType().Name}: {error.GetType().Name}");
            }
        }
        return new("ok", Describe(target), sections, errors);
    }

    public static object HitTest(Control target, double? x, double? y)
    {
        if (TopLevel.GetTopLevel(target) is not { } root)
            return LiveControlInspection.Error("control_detached", "The control is not attached to a top-level visual.");
        if ((x == null) != (y == null) || (x.HasValue && (!double.IsFinite(x.Value) || !double.IsFinite(y!.Value))))
            return LiveControlInspection.Error("invalid_request", "Supply both finite coordinates in top-level client space.");
        var point = x.HasValue ? new Point(x.Value, y!.Value)
            : target.TranslatePoint(new Point(target.Bounds.Width / 2, target.Bounds.Height / 2), root);
        if (point is not { } sample)
            return LiveControlInspection.Error("no_transform", "The selected control could not be transformed into top-level space.");

        var hit = root.InputHitTest(sample) as Visual;
        var ancestors = new[] { (Visual)target }.Concat(target.GetVisualAncestors()).Take(32);
        var layout = ancestors.Select(visual =>
        {
            var local = root.TranslatePoint(sample, visual);
            return new
            {
                node = Describe(visual), bounds = RectValue(visual.Bounds),
                desiredSize = visual is Layoutable item ? new { width = Finite(item.DesiredSize.Width), height = Finite(item.DesiredSize.Height) } : null,
                visual.IsVisible, visual.IsEffectivelyVisible, visual.ClipToBounds, visual.ZIndex,
                hasCustomClip = visual.Clip != null,
                sampleOutsideClippingBounds = visual.ClipToBounds && local is { } position && !new Rect(visual.Bounds.Size).Contains(position)
            };
        }).ToArray();
        return new
        {
            status = "ok", control = Describe(target), sample, target.IsHitTestVisible, target.IsEffectivelyEnabled,
            hit = hit == null ? null : Describe(hit),
            hitInsideTarget = hit != null && (ReferenceEquals(hit, target) || hit.GetVisualAncestors().Contains(target)),
            layout
        };
    }

    private sealed record ResourceCandidate(string Scope, string Provider, string? ValueType, string? AssetUri,
        string? Assembly, object? Scalar, bool Deferred);
    private sealed record ResourceOrigin(string? Uri, string? Assembly);

    public static object Resource(Control target, string? key)
    {
        if (string.IsNullOrWhiteSpace(key) || key.Length > 200)
            return LiveControlInspection.Error("invalid_request", "Supply a resource key of 1 to 200 characters.");

        var inspected = new HashSet<object>(ReferenceEqualityComparer.Instance);
        var searched = new List<string>();
        var opaque = new List<string>();
        var theme = target.ActualThemeVariant;
        ResourceCandidate? candidate = null;
        for (IResourceHost? host = target; host != null && searched.Count < 32; host = (host as IStyleHost)?.StylingParent as IResourceHost)
        {
            var label = host is Visual visual ? Describe(visual) : host.GetType().Name;
            searched.Add(label);
            if (host is StyledElement styled)
                candidate = FromField(ElementResources, styled, label, "Resources") ?? FromField(ElementStyles, styled, label, "Styles");
            else if (host is Application app)
                candidate = FromField(AppResources, app, label, "Resources") ?? FromField(AppStyles, app, label, "Styles");
            else
                opaque.Add(label);
            if (candidate != null) break;
        }

        return new { status = "ok", key, theme = theme.ToString(), candidate, searched, opaqueProviders = opaque,
            confidence = opaque.Count > 0 ? "Partial: an earlier provider was opaque." : "Known dictionaries in lookup order." };

        ResourceCandidate? FromField(FieldInfo? storage, object owner, string scope, string path)
        {
            if (storage != null) return Find(storage.GetValue(owner) as IResourceNode, scope, path);
            opaque.Add($"{scope}/{path} (storage unavailable)");
            return null;
        }

        ResourceCandidate? Find(IResourceNode? provider, string scope, string path)
        {
            if (provider == null) return null;
            if (inspected.Count >= 256)
            {
                if (!opaque.Contains("Provider scan limit")) opaque.Add("Provider scan limit");
                return null;
            }
            if (!inspected.Add(provider)) return null;
            if (provider is ResourceDictionary dictionary)
            {
                if (dictionary.ContainsKey(key))
                {
                    // Enumerating the stored entries avoids invoking a deferred resource factory.
                    var raw = dictionary.FirstOrDefault(entry => Equals(entry.Key, key)).Value;
                    var origin = AssetOrigin(raw);
                    var deferred = raw is IDeferredContent;
                    return new(scope, path, raw?.GetType().FullName, origin?.Uri, origin?.Assembly,
                        LiveControlInspection.SafeScalar(raw), deferred);
                }

                for (var variant = theme; variant != null && variant != ThemeVariant.Default; variant = variant.InheritVariant)
                    if (dictionary.ThemeDictionaries.TryGetValue(variant, out var themed) &&
                        Find(themed, scope, $"{path}/Theme[{variant}]") is { } found) return found;
                if (dictionary.ThemeDictionaries.TryGetValue(ThemeVariant.Default, out var defaults) &&
                    Find(defaults, scope, $"{path}/Theme[Default]") is { } fallback) return fallback;
                for (var i = dictionary.MergedDictionaries.Count - 1; i >= 0; i--)
                    if (Find(dictionary.MergedDictionaries[i], scope, $"{path}/Merged[{i}]") is { } merged) return merged;
            }
            else if (provider is Styles styles)
            {
                if (FromField(StylesResources, styles, scope, $"{path}/Resources") is { } own) return own;
                for (var i = styles.Count - 1; i >= 0; i--)
                    if (Find(styles[i], scope, $"{path}[{i}]") is { } result) return result;
            }
            else if (provider is StyleBase style)
            {
                if (FromField(StyleResources, style, scope, $"{path}/Resources") is { } own) return own;
                var children = ((IStyle)style).Children;
                for (var i = 0; i < children.Count; i++)
                    if (Find(children[i], scope, $"{path}[{i}]") is { } child) return child;
            }
            else if (provider is StyleInclude include && ((IStyle)include).Children.FirstOrDefault() is { } loaded)
                return Find(loaded, scope, $"{path}/Include[{include.Source}]");
            else if (provider is ResourceInclude resources && IncludeDictionary?.GetValue(resources) is IResourceNode loadedResources)
                return Find(loadedResources, scope, $"{path}/Include[{resources.Source}]");
            else
                opaque.Add($"{scope}/{path} ({provider.GetType().Name})");
            return null;
        }
    }

    public static object? Asset(object? value) => AssetOrigin(value);

    private static ResourceOrigin? AssetOrigin(object? value)
    {
        var uri = value switch
        {
            Uri info => info,
            FontFamily family => family.Key?.Source,
            string text when text.StartsWith("avares://", StringComparison.OrdinalIgnoreCase)
                && Uri.TryCreate(text, UriKind.Absolute, out var parsed) => parsed,
            _ => null
        };
        return uri?.IsAbsoluteUri == true && uri.Scheme == "avares"
            ? new(uri.AbsoluteUri, uri.Host) : null;
    }

    private static string Describe(Visual visual) => visual is Control { Name: { Length: > 0 } name }
        ? Limit($"{visual.GetType().Name} #{name}") : visual.GetType().Name;
    private static string Limit(string value) => value.Length > 512 ? value[..512] : value;
    private static object RectValue(Rect rect) => new { x = Finite(rect.X), y = Finite(rect.Y), width = Finite(rect.Width), height = Finite(rect.Height) };
    private static double? Finite(double number) => double.IsFinite(number) ? number : null;
}
