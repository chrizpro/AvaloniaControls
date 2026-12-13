#if DEBUG
using Avalonia.Controls;
using Avalonia.VisualTree;
using AvaloniaControls.Inspector;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.ViewModels;

namespace AvaloniaControls.Diagnostics;

internal sealed class PlaygroundInspectorContext : IInspectorContextProvider
{
    public InspectorContextSection? Describe(Control selected)
    {
        var ancestors = selected.GetSelfAndVisualAncestors().OfType<Control>().ToArray();
        if (ancestors.OfType<NavigationStack>().FirstOrDefault() is { } stack)
        {
            static string Page(object? value) => value as string ?? value?.GetType().Name ?? "(none)";
            return new("Navigation stack", new Dictionary<string, string?>
            {
                ["Current page"] = Page(stack.CurrentPage),
                ["Depth"] = stack.Depth.ToString(),
                ["Can go back"] = stack.CanGoBack.ToString(),
                ["Back stack (root first)"] = string.Join(" / ", stack.Pages.Select(Page))
            }, [new(selected.GetType().Name, stack.GetType().Name, "Located inside this navigation stack")]);
        }

        var model = ancestors.Select(control => control.DataContext).OfType<MainViewModel>().FirstOrDefault();
        return model == null ? null : new("Playground navigation", new Dictionary<string, string?>
        {
            ["Current route"] = model.Current?.Route,
            ["Registered routes"] = string.Join(", ", model.Routes.Select(entry => entry.Route)),
            ["Selected DataContext"] = selected.DataContext?.GetType().Name
        }, [new(selected.GetType().Name, nameof(MainViewModel), "Playground view host")]);
    }
}
#endif
