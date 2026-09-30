using Avalonia.Headless.XUnit;
using AvaloniaControls.ViewModels;
using AvaloniaControls.Views;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

/// <summary>
/// The embedded playground app: routing from the URL, and every playground actually rendering.
/// </summary>
public class PlaygroundAppTests
{
    [AvaloniaTheory]
    [InlineData("button", "Button")]
    [InlineData("checkbox", "Checkbox")]
    [InlineData("radio-button", "Radio button")]
    [InlineData("rating", "Rating")]
    [InlineData("avatar", "Avatar")]
    [InlineData("alert", "Alert")]
    [InlineData("forms", "Form controls")]
    [InlineData("feedback", "Lists and feedback")]
    [InlineData("mobile", "Mobile components")]
    [InlineData("graphs", "Graphs")]
    [InlineData("top-app-bar", "Top app bar")]
    [InlineData("bar-chart", "Bar chart")]
    [InlineData("pickers", "Dial and color")]
    [InlineData("color-picker", "Color picker")]
    [InlineData("mobile-kit", "App structure and inputs")]
    [InlineData("navigation-stack", "Navigation stack")]
    [InlineData("pin-field", "PIN field")]
    [InlineData("data-grid", "Data grid")]
    [InlineData("data-grid-paging", "Data grid paging")]
    [InlineData("card", "Card")]
    [InlineData("dropdown", "Dropdown")]
    [InlineData("DROPDOWN", "Dropdown")]
    public void Route_opens_the_matching_control(string route, string expected)
    {
        var viewModel = new MainViewModel();
        viewModel.Navigate(route);

        Assert.Equal(expected, viewModel.Current!.Title);
    }

    [AvaloniaFact]
    public void An_unknown_route_falls_back_rather_than_throwing()
    {
        // The route comes from a URL, so anyone can mistype it.
        var viewModel = new MainViewModel();
        viewModel.Navigate("nonsense");

        Assert.Equal("Button", viewModel.Current!.Title);
    }

    [AvaloniaTheory]
    [InlineData("button", "Light")]
    [InlineData("checkbox", "Light")]
    [InlineData("radio-button", "Dark")]
    [InlineData("rating", "Light")]
    [InlineData("avatar", "Light")]
    [InlineData("alert", "Dark")]
    [InlineData("forms", "Light")]
    [InlineData("feedback", "Dark")]
    [InlineData("mobile", "Light")]
    [InlineData("graphs", "Light")]
    [InlineData("pickers", "Light")]
    [InlineData("pickers", "Dark")]
    [InlineData("mobile-kit", "Light")]
    [InlineData("mobile-kit", "Dark")]
    [InlineData("data-grid", "Light")]
    [InlineData("data-grid", "Dark")]
    [InlineData("card", "Light")]
    [InlineData("card", "Dark")]
    [InlineData("dropdown", "Light")]
    public void Playground_renders(string route, string theme)
    {
        var viewModel = new MainViewModel();
        viewModel.Navigate(route);
        viewModel.ApplyTheme(theme == "Dark");

        SnapshotHarness.Capture(
            $"playground-{route}-{theme.ToLowerInvariant()}",
            theme,
            1000,
            620,
            new MainView { DataContext = viewModel });
    }
}
