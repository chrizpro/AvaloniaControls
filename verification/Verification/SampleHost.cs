using Avalonia.Controls;
using Avalonia.Layout;
using K = global::AvaloniaControls.Kit.Controls;

namespace AvaloniaControls.Verification;

// Some exported controls are children of another component, not standalone surfaces.
public static class SampleHost
{
    public static Control Wrap(Control control)
    {
        return control switch
        {
            K.Tab tab => new K.Tabs { Items = { tab, new K.Tab { Header = "Sibling", Content = "Sibling page" } }, SelectedIndex = 0 },
            K.StepItem step => new K.Steps { Items = { step, new K.StepItem { Header = "Next", Content = "Next step" } } },
            K.TimelineItem item => new K.Timeline { Items = { item } },
            K.AccordionItem item => new K.Accordion { Items = { item } },
            K.TreeNode node => new K.Tree { Items = { node } },
            K.ListItem item => new K.List { Items = { item } },
            K.SegmentedControlItem item => new K.SegmentedControl { Items = { item, new K.SegmentedControlItem { Content = "Sibling" } } },
            K.BottomNavigationItem item => new K.BottomNavigation { Items = { item, new K.BottomNavigationItem { Content = "Sibling" } } },
            K.ColorSwatch swatch => new ListBox { Items = { swatch } },
            K.ContextMenu menu => new Button { Content = "Right-click / long-press for context menu", ContextMenu = menu },
            K.MenuItem item => new Menu { Items = { item } },
            _ => control
        };
    }
}
