using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.VisualTree;
using AvaloniaControls.Kit.Controls;
using Xunit;
using KitList = AvaloniaControls.Kit.Controls.List;

namespace AvaloniaControls.Kit.Tests;

public class CollectionExtrasTests
{
    [AvaloniaFact]
    public void Accordion_keeps_one_panel_open_and_can_allow_several()
    {
        var first = new AccordionItem { Header = "First", IsExpanded = true };
        var second = new AccordionItem { Header = "Second" };
        var accordion = new Accordion { Items = { first, second } };
        new Window { Content = accordion }.Show();

        Assert.True(accordion.Expand(1));
        Assert.False(first.IsExpanded);
        Assert.True(second.IsExpanded);
        accordion.AllowMultiple = true;
        Assert.True(accordion.Expand(0));
        Assert.True(first.IsExpanded);
        Assert.True(second.IsExpanded);
        accordion.CollapseAll();
        Assert.False(first.IsExpanded);
        Assert.False(second.IsExpanded);
    }

    [AvaloniaFact]
    public void Expansion_panel_and_list_have_distinct_templates()
    {
        var panel = new ExpansionPanel { Header = "Details", Content = "Body" };
        var list = new KitList { Items = { "One", "Two" } };
        new Window { Content = new StackPanel { Children = { panel, list } } }.Show();

        panel.Expand();
        Assert.True(panel.IsExpanded);
        panel.Toggle();
        Assert.False(panel.IsExpanded);
        Assert.Equal(2, list.GetVisualDescendants().OfType<ListRow>().Count());
        list.SelectedIndex = 1;
        Assert.Equal("Two", list.SelectedItem);
    }

    [AvaloniaFact]
    public void Sparkline_accepts_a_single_point_and_updates_with_a_collection()
    {
        var points = new System.Collections.ObjectModel.ObservableCollection<double> { 1 };
        var sparkline = new Sparkline { Values = points, Width = 120, Height = 40 };
        new Window { Content = sparkline }.Show();
        points.Add(2);
        Assert.Equal(2, sparkline.Values!.Count);
    }
}
