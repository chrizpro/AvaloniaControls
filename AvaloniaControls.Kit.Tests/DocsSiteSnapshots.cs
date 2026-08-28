using Avalonia.Headless.XUnit;
using AvaloniaControls.ViewModels;
using AvaloniaControls.Views;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

/// <summary>
/// Renders the documentation site itself. Catches the failures that only show up once the controls
/// are composed into real pages - an unresolved style, a page that throws on construction, a layout
/// that collapses.
/// </summary>
public class DocsSiteSnapshots
{
    [AvaloniaTheory]
    [InlineData("Overview", "Light")]
    [InlineData("Theming", "Light")]
    [InlineData("Theming", "Dark")]
    [InlineData("Button", "Light")]
    [InlineData("Button", "Dark")]
    [InlineData("Card", "Light")]
    [InlineData("Card", "Dark")]
    [InlineData("Dropdown", "Light")]
    public void Page(string page, string theme)
    {
        var viewModel = new MainViewModel { IsDarkTheme = theme == "Dark" };
        var item = viewModel.Sections
            .SelectMany(section => section.Items)
            .Single(navItem => navItem.Title == page);

        viewModel.SelectCommand.Execute(item);

        SnapshotHarness.Capture(
            $"site-{page.ToLowerInvariant()}-{theme.ToLowerInvariant()}",
            theme,
            1280,
            900,
            new MainView { DataContext = viewModel });
    }

    /// <summary>The narrow layout that the mobile heads and a resized browser window land on.</summary>
    [AvaloniaFact]
    public void NarrowLayout()
    {
        var viewModel = new MainViewModel();
        var item = viewModel.Sections.SelectMany(s => s.Items).Single(i => i.Title == "Button");
        viewModel.SelectCommand.Execute(item);

        SnapshotHarness.Capture("site-button-narrow", "Light", 430, 900, new MainView { DataContext = viewModel });
    }
}
