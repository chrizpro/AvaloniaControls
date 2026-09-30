using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.ViewModels.Docs;
using Xunit;
using KitButton = AvaloniaControls.Kit.Controls.Button;

namespace AvaloniaControls.Kit.Tests;

public partial class DocsFigures
{
    private static Control Rows(params string[] rows)
    {
        var panel = Column(0);

        foreach (var row in rows)
        {
            panel.Children.Add(new Border { Padding = new Thickness(16, 12), Child = Text(row) });
        }

        return panel;
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void App_bars(string theme)
    {
        Figure("top-app-bar", theme, 720, () => Column(16,
            Example("Title only", Surface(new TopAppBar { Content = "Inbox" }, 420)),
            Example("Back and actions", Surface(new TopAppBar { Content = "Design review", NavigationContent = Text("‹", 26), Actions = Row(18, Text("☆", 18), Text("⋮", 18)) }, 420)),
            Example("Elevated over scrolled content", Surface(new TopAppBar { Content = "Messages", IsElevated = true, NavigationContent = Text("☰", 18), Actions = Text("⌕", 18) }, 420))));

        Figure("bottom-navigation", theme, 720, () => Column(16,
            Example("Four destinations, one with a badge", Surface(new BottomNavigation
            {
                SelectedIndex = 0,
                Items =
                {
                    new BottomNavigationItem { Icon = "⌂", Label = "Home" },
                    new BottomNavigationItem { Icon = "✉", Label = "Inbox", Badge = "3" },
                    new BottomNavigationItem { Icon = "☆", Label = "Saved" },
                    new BottomNavigationItem { Icon = "☻", Label = "Profile" },
                },
            }, 420)),
            Example("Three destinations", Surface(new BottomNavigation
            {
                SelectedIndex = 1,
                Items =
                {
                    new BottomNavigationItem { Icon = "◷", Label = "Today" },
                    new BottomNavigationItem { Icon = "▦", Label = "Calendar" },
                    new BottomNavigationItem { Icon = "✓", Label = "Tasks", Badge = "12" },
                },
            }, 420))));

        Figure("floating-action-button", theme, 720, () => Row(
            Example("Extended", Phone(new FloatingActionButton { Icon = "＋", Content = "Compose", HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(20) }, 240, 280)),
            Example("Collapsed to its icon", Phone(new FloatingActionButton { Icon = "＋", Content = "Compose", IsExtended = false, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(20) }, 240, 280))));

        Figure("swipe-action-row", theme, 560, () => Column(16,
            Example("At rest", Surface(Swipe(SwipeRevealSide.None), 440)),
            Example("Leading actions revealed", Surface(Swipe(SwipeRevealSide.Leading), 440)),
            Example("Trailing actions revealed", Surface(Swipe(SwipeRevealSide.Trailing), 440))));

        Figure("pull-to-refresh", theme, 720, () => Row(
            Example("At rest", Phone(new PullToRefresh { Content = Rows("Design review", "Budget sign-off", "Team lunch") }, 260, 240)),
            Example("Refreshing", Phone(new PullToRefresh { IsRefreshing = true, Content = Rows("Design review", "Budget sign-off", "Team lunch") }, 260, 240))));
    }

    private static SwipeActionRow Swipe(SwipeRevealSide side) => new()
    {
        RevealSide = side,
        LeadingActions = new Border { Padding = new Thickness(18, 0), Child = Text("Read", bold: true), VerticalAlignment = VerticalAlignment.Center },
        TrailingActions = new Border { Padding = new Thickness(18, 0), Child = Text("Delete", bold: true), VerticalAlignment = VerticalAlignment.Center },
        Content = Column(2, Text("Design review", bold: true), Text("The latest mobile screens are ready.", 12, muted: true)),
    };

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void App_structure(string theme)
    {
        Figure("navigation-stack", theme, 720, () => Row(
            Example("The root", Phone(new NavigationStack { Root = Page("Projects", "Atlas", "Borealis", "Cinder") }, 260, 300)),
            Example("Two pages deep: CanGoBack", Phone(Stacked(), 260, 300))));

        Figure("navigation-drawer", theme, 720, () => Row(
            Example("Closed", Phone(new NavigationDrawer { DrawerWidth = 200, Drawer = DrawerContent(), Content = Page("Home", "Three things changed since yesterday.") }, 260, 340)),
            Example("Open", Phone(new NavigationDrawer { DrawerWidth = 200, IsOpen = true, Drawer = DrawerContent(), Content = Page("Home", "Three things changed since yesterday.") }, 260, 340))));

        Figure("tabs", theme, 720, () => Row(
            Example("Three tabs", Phone(new Tabs
            {
                Items =
                {
                    new Tab { Header = "Overview", Content = Page("Overview", "Swipe sideways, or press a tab.") },
                    new Tab { Header = "Activity", Content = Page("Activity") },
                    new Tab { Header = "Files", Content = Page("Files") },
                },
            }, 300, 260)),
            Example("Two tabs, second selected", Phone(new Tabs
            {
                SelectedIndex = 1,
                Items =
                {
                    new Tab { Header = "Following", Content = Page("Following") },
                    new Tab { Header = "For you", Content = Page("For you", "Picked from what you read.") },
                },
            }, 300, 260))));

        Figure("pager", theme, 720, () => Row(
            Example("Pages with their dots", Phone(new Pager
            {
                Items =
                {
                    Onboarding("✦", "Plan the week", "Drop tasks onto days and see what fits."),
                    Onboarding("✉", "Stay in the loop", "Mentions and reviews in one inbox."),
                    Onboarding("✓", "Ship it", "Swipe between these pages."),
                },
            }, 280, 300)),
            Example("PageIndicator on its own", Column(20,
                new PageIndicator { Count = 3, SelectedIndex = 0, HorizontalAlignment = HorizontalAlignment.Left },
                new PageIndicator { Count = 5, SelectedIndex = 2, HorizontalAlignment = HorizontalAlignment.Left },
                new PageIndicator { Count = 5, SelectedIndex = 4, DotSize = 10, Spacing = 10, HorizontalAlignment = HorizontalAlignment.Left }))));

        Figure("action-sheet", theme, 420, () => Phone(new Panel
        {
            Children =
            {
                Page("Files", "Design review.pdf", "Budget.xlsx", "Roadmap.key"),
                new ActionSheet
                {
                    Title = "Design review.pdf", IsOpen = true,
                    Content = Column(0,
                        new ActionSheetItem { Icon = "↗", Content = "Share" },
                        new ActionSheetItem { Icon = "✎", Content = "Rename" },
                        new ActionSheetItem { Icon = "☆", Content = "Add to saved" },
                        new ActionSheetItem { Icon = "✕", Content = "Delete", IsDestructive = true }),
                },
            },
        }, 340, 480));

        Figure("sectioned-list", theme, 720, () => Row(
            Example("Sections, loading more", Phone(new SectionedList
            {
                IsLoadingMore = true,
                Items =
                {
                    new ListSection { Header = "ACCOUNT", Items = { new Border { Padding = new Thickness(16, 12), Child = Text("Profile") }, new Border { Padding = new Thickness(16, 12), Child = Text("Security") } } },
                    new ListSection { Header = "NOTIFICATIONS", Footer = "Quiet hours apply to every device.", Items = { new Border { Padding = new Thickness(16, 12), Child = Text("Mentions") }, new Border { Padding = new Thickness(16, 12), Child = Text("Quiet hours") } } },
                },
            }, 300, 420)),
            Example("Nothing to show: EmptyState", Phone(new SectionedList
            {
                EmptyContent = new EmptyState { Icon = "✉", Title = "No messages", Description = "New conversations appear here." },
            }, 300, 420))));

        Figure("empty-state", theme, 720, () => Row(
            Example("Title and description", new EmptyState { Icon = "☁", Title = "You are offline", Description = "Check the connection and try again." }),
            Example("With an action", new EmptyState { Icon = "⌕", Title = "No results", Description = "Nothing matched “borealis”.", Content = new KitButton { Content = "Clear search", Variant = ButtonVariant.Tonal } })));

        Figure("toast-host", theme, 480, () => Phone(Toasts(), 400, 300), null);
    }

    private static NavigationStack Stacked()
    {
        var stack = new NavigationStack { Root = Page("Projects", "Atlas", "Borealis", "Cinder") };
        stack.Push(Page("Borealis", "12 open tasks · 3 reviews"));
        stack.Push(Page("Review #41", "Pop returns to Borealis, then to Projects."));
        return stack;
    }

    private static Control DrawerContent() => new StackPanel
    {
        Margin = new Thickness(0, 20, 0, 0),
        Children = { new Border { Padding = new Thickness(20, 0, 0, 12), Child = Text("Workspace", 18, bold: true) }, Rows("Home", "Inbox", "Saved", "Settings") },
    };

    private static Control Onboarding(string icon, string title, string description) => new StackPanel
    {
        Spacing = 8,
        Margin = new Thickness(24),
        VerticalAlignment = VerticalAlignment.Center,
        Children = { Text(icon, 32), Text(title, 18, bold: true), Text(description, muted: true) },
    };

    private static Control Toasts()
    {
        var host = new ToastHost { Duration = TimeSpan.Zero };
        host.Show("Syncing over mobile data.");
        host.Show("Changes saved.", AlertSeverity.Success);
        host.Show("Conversation deleted.", AlertSeverity.Error, actionText: "Undo");
        return new Panel { Children = { Page("Inbox", "Three toasts at once, newest last."), host } };
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Data_grid(string theme)
    {
        var orders = new DataGridPageViewModel().Orders;

        DataGrid Grid(Action<DataGrid>? configure = null)
        {
            var grid = new DataGrid
            {
                ItemsSource = orders,
                Height = 330,
                Columns =
                {
                    new DataGridColumn { Header = "Order", ValueSelector = o => ((OrderRow)o).Id, Width = 88 },
                    new DataGridColumn { Header = "Customer", ValueSelector = o => ((OrderRow)o).Customer, Flex = 2 },
                    new DataGridColumn { Header = "Region", ValueSelector = o => ((OrderRow)o).Region },
                    new DataGridColumn { Header = "Placed", ValueSelector = o => ((OrderRow)o).Placed, Format = "d MMM yyyy", Width = 112 },
                    new DataGridColumn { Header = "Total", ValueSelector = o => ((OrderRow)o).Total, Format = "N2", Alignment = HorizontalAlignment.Right, Width = 96 },
                    new DataGridColumn { Header = "Status", ValueSelector = o => ((OrderRow)o).Status, Width = 96 },
                },
            };

            configure?.Invoke(grid);
            return grid;
        }

        Figure("data-grid-basics", theme, 760, () => Grid(g => g.IsStriped = true),
            content => ((DataGrid)content).Sort(((DataGrid)content).Columns[4], DataGridSortDirection.Descending));

        Figure("data-grid-columns", theme, 760, () => Grid(g => g.GridLines = DataGridLines.All));

        Figure("data-grid-selection", theme, 760, () => Grid(g => g.SelectionMode = DataGridSelectionMode.Multiple),
            content =>
            {
                var grid = (DataGrid)content;
                grid.SelectedItems.Add(orders[1]);
                grid.SelectedItems.Add(orders[2]);
                grid.SelectedItems.Add(orders[4]);
            });

        Figure("data-grid-paging", theme, 760, () => Grid(g => { g.PageSize = 6; g.Height = double.NaN; }));

        Figure("data-grid-states", theme, 760, () => Columns(2,
            Example("Nothing matches the filter", Grid(g => { g.FilterText = "zzz"; g.Height = 200; g.EmptyContent = "No orders match that search"; })),
            Example("Loading", Grid(g => { g.IsLoading = true; g.Height = 200; }))));
    }
}
