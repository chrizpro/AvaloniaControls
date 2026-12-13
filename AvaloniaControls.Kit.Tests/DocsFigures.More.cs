using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.VisualTree;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.Kit.Primitives;
using Xunit;
using KitContextMenu = AvaloniaControls.Kit.Controls.ContextMenu;
using KitMenuItem = AvaloniaControls.Kit.Controls.MenuItem;
using KitMenuFlyoutPresenter = AvaloniaControls.Kit.Controls.MenuFlyoutPresenter;
using KitSplitButton = AvaloniaControls.Kit.Controls.SplitButton;
using KitList = AvaloniaControls.Kit.Controls.List;

namespace AvaloniaControls.Kit.Tests;

public partial class DocsFigures
{
    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Expansion_and_small_data(string theme)
    {
        Figure("accordion", theme, 720, () => Surface(new Accordion
        {
            Width = 500,
            ItemSpacing = 4,
            Items =
            {
                new AccordionItem { Header = "What is included?", Subtitle = "The essentials", IsExpanded = true, Content = "Every plan includes desktop, mobile and browser support." },
                new AccordionItem { Header = "Can I change plans?", Content = "Yes. Changes take effect at the next billing cycle." },
                new AccordionItem { Header = "Where is my data stored?", Content = "Choose your region when you create a workspace." },
            },
        }, 560));

        Figure("accordion-item", theme, 720, () => Column(
            Example("Compact, custom indicators", new AccordionItem { Header = "Advanced settings", Subtitle = "Optional controls", Content = "Compact spacing and helper text are enabled.", HeaderPadding = new Thickness(12, 6), ContentPadding = new Thickness(12, 4, 12, 8), ExpandIcon = "+", CollapseIcon = "−", IsExpanded = true, Width = 480 }),
            Example("Closed", new AccordionItem { Header = "More details", Content = "Hidden until expanded.", Width = 480 })));

        Figure("list", theme, 720, () => Surface(new KitList
        {
            Width = 500,
            Height = 224,
            Header = "Recent documents",
            IsDense = true,
            DividerInset = new Thickness(14, 0, 0, 0),
            Items =
            {
                new ListItem { Content = "Design review", LeadingContent = "◉", SupportingText = "Ada Lovelace", TrailingContent = "Today", IsSelected = true },
                new ListItem { Content = "Release notes", LeadingContent = "▤", SupportingText = "Grace Hopper", TrailingContent = "Yesterday" },
                new ListItem { Content = "Project brief", LeadingContent = "✎", SupportingText = "Alan Turing", TrailingContent = "Monday" },
            },
        }, 560));

        Figure("sparkline", theme, 720, () => Column(
            Example("Line", new Sparkline { Values = new double[] { 12, 18, 16, 25, 21, 29, 35, 31, 39, 44 }, Width = 260, Height = 65 }),
            Example("Area", new Sparkline { Values = new double[] { 8, 12, 10, 16, 15, 19, 24, 21, 29, 34 }, Kind = SparklineKind.Area, Width = 260, Height = 65 }),
            Example("Bar", new Sparkline { Values = new double[] { 8, 12, 10, 16, 15, 19, 24, 21, 29, 34 }, Kind = SparklineKind.Bar, Width = 260, Height = 65 })));
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Existing_standalone_components(string theme)
    {
        Figure("empty-state", theme, 720, () => Surface(new EmptyState
        {
            Icon = "▤", Title = "No projects yet", Description = "Create a project to organize your work.",
            Content = new AvaloniaControls.Kit.Controls.Button { Content = "Create project" },
        }, 460));

        Figure("page-indicator", theme, 720, () => Column(
            Example("Five pages, second selected", new PageIndicator { Count = 5, SelectedIndex = 1 }),
            Example("Compact dots", new PageIndicator { Count = 8, SelectedIndex = 5, DotSize = 6, Spacing = 5 })));
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Menus(string theme)
    {
        Figure("split-button", theme, 720, () => Column(
            Example("Variants", Row(16,
                new KitSplitButton { Content = "Save" },
                new KitSplitButton { Content = "Save", Variant = ButtonVariant.Tonal },
                new KitSplitButton { Content = "Save", Variant = ButtonVariant.Outlined })),
            Example("Sizes and an icon", Row(16,
                new KitSplitButton { Content = "Export", Size = ControlSize.Small, Variant = ButtonVariant.Outlined },
                new KitSplitButton { Content = "Export", Icon = "⇩", Variant = ButtonVariant.Outlined },
                new KitSplitButton { Content = "Export", Size = ControlSize.Large, Variant = ButtonVariant.Outlined }))));

        // A menu is a popup in use; here it is laid out in place under the button that opens it.
        Figure("split-button-menu", theme, 480, () => Column(6,
            new KitSplitButton { Content = "Save" },
            new KitMenuFlyoutPresenter
            {
                HorizontalAlignment = HorizontalAlignment.Left,
                Items =
                {
                    new KitMenuItem { Header = "Save as…", InputGesture = new KeyGesture(Key.S, KeyModifiers.Control | KeyModifiers.Shift) },
                    new KitMenuItem { Header = "Save a copy" },
                    new KitMenuItem { Header = "Save as template" },
                },
            }));

        Figure("context-menu", theme, 720, () => Row(
            Example("Icons, shortcuts and a separator", new KitContextMenu
            {
                HorizontalAlignment = HorizontalAlignment.Left,
                Items =
                {
                    new KitMenuItem { Header = "Cut", Icon = "✂", InputGesture = new KeyGesture(Key.X, KeyModifiers.Control) },
                    new KitMenuItem { Header = "Copy", Icon = "⧉", InputGesture = new KeyGesture(Key.C, KeyModifiers.Control) },
                    new KitMenuItem { Header = "Paste", Icon = "▤", InputGesture = new KeyGesture(Key.V, KeyModifiers.Control), IsEnabled = false },
                    new KitMenuItem { Header = "-" },
                    new KitMenuItem { Header = "Rename", Icon = "✎" },
                    new KitMenuItem { Header = "Move to", Icon = "↗", Items = { new KitMenuItem { Header = "Archive" } } },
                    new KitMenuItem { Header = "-" },
                    new KitMenuItem { Header = "Delete", Icon = "✕", IsDestructive = true },
                },
            }),
            Example("Checkable entries", new KitContextMenu
            {
                HorizontalAlignment = HorizontalAlignment.Left,
                Items =
                {
                    new KitMenuItem { Header = "Show grid", ToggleType = MenuItemToggleType.CheckBox, IsChecked = true },
                    new KitMenuItem { Header = "Snap to grid", ToggleType = MenuItemToggleType.CheckBox },
                    new KitMenuItem { Header = "-" },
                    new KitMenuItem { Header = "Small icons", ToggleType = MenuItemToggleType.Radio, GroupName = "size" },
                    new KitMenuItem { Header = "Large icons", ToggleType = MenuItemToggleType.Radio, GroupName = "size", IsChecked = true },
                },
            })));

        Figure("speed-dial", theme, 720, () => Row(
            Example("Opening up, with labels", Phone(new SpeedDial
            {
                IsOpen = true,
                Margin = new Thickness(20),
                Items =
                {
                    new SpeedDialAction { Icon = "▣", Content = "Photo" },
                    new SpeedDialAction { Icon = "▤", Content = "Document" },
                    new SpeedDialAction { Icon = "▭", Content = "Folder" },
                },
            }, 240, 340)),
            Example("Opening left", Phone(new SpeedDial
            {
                IsOpen = true,
                Direction = SpeedDialDirection.Left,
                Margin = new Thickness(20),
                Items = { new SpeedDialAction { Icon = "✎" }, new SpeedDialAction { Icon = "↗" }, new SpeedDialAction { Icon = "✕" } },
            }, 260, 340)),
            Example("Closed", Phone(new SpeedDial { Margin = new Thickness(20) }, 110, 340))));
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Wayfinding(string theme)
    {
        Figure("breadcrumb", theme, 720, () => Column(
            Example("A path", new Breadcrumb { ItemsSource = new[] { "Home", "Projects", "Atlas", "Designs" } }),
            Example("A chevron separator", new Breadcrumb { ItemsSource = new[] { "Settings", "Account", "Security" }, Separator = "›" }),
            Example("A long path with MaxItems=\"4\"", new Breadcrumb { ItemsSource = new[] { "Home", "Workspaces", "Design", "Projects", "Atlas", "Icons", "Arrows" }, MaxItems = 4 })));

        Steps Wizard(int at, bool error = false)
        {
            var steps = new Steps
            {
                IsLinear = false,
                Items =
                {
                    new StepItem { Header = "Account", Description = "Name and email", Content = Page("Your account", "Name and email address.") },
                    new StepItem { Header = "Plan", Description = "Seats and billing", Content = Page("Choose a plan", "Monthly or yearly.") },
                    new StepItem { Header = "Payment", Description = "Card details", HasError = error, Content = Page("Payment", "Card number and expiry.") },
                    new StepItem { Header = "Confirm", Content = Page("Confirm") },
                },
            };

            for (var i = 0; i < at; i++)
            {
                steps.Next();
            }

            return steps;
        }

        Figure("steps", theme, 820, () => Column(
            Example("Second step of four", Wizard(1)),
            Example("A rejected step", Wizard(2, error: true))), content =>
            {
                foreach (var steps in content.GetLogicalDescendants().OfType<Steps>())
                {
                    var target = steps.Items.Count > 0 && ((StepItem)steps.Items[2]!).HasError ? 2 : 1;
                    for (var i = steps.SelectedIndex; i < target; i++) steps.Next();
                }
            });
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Collections(string theme)
    {
        Figure("timeline-stepper", theme, 720, () => Column(
            Example("Across the page, on the second step", new Timeline
            {
                Mode = TimelineMode.Stepper, Orientation = Orientation.Horizontal, CurrentIndex = 1, Width = 640, HorizontalAlignment = HorizontalAlignment.Left,
                Items =
                {
                    new TimelineItem { Header = "Cart", Content = "Review items" },
                    new TimelineItem { Header = "Shipping", Content = "Where to?" },
                    new TimelineItem { Header = "Payment", Content = "Card or invoice" },
                    new TimelineItem { Header = "Confirm", Content = "One last look" },
                },
            }),
            Example("Down the page, with a step that needs attention", new Timeline
            {
                Mode = TimelineMode.Stepper, CurrentIndex = 2, Width = 320, HorizontalAlignment = HorizontalAlignment.Left, ItemSpacing = 14,
                Items =
                {
                    new TimelineItem { Header = "Account", Content = "Name and email" },
                    new TimelineItem { Header = "Plan", Content = "Seats and billing", HasError = true },
                    new TimelineItem { Header = "Payment", Content = "Add a card" },
                    new TimelineItem { Header = "Done" },
                },
            }),
            Example("All done", new Timeline
            {
                Mode = TimelineMode.Stepper, Orientation = Orientation.Horizontal, CurrentIndex = 3, Width = 640, HorizontalAlignment = HorizontalAlignment.Left,
                Items = { new TimelineItem { Header = "Order" }, new TimelineItem { Header = "Pack" }, new TimelineItem { Header = "Ship" } },
            })));

        Figure("timeline", theme, 760, () => Columns(2,
            Example("An order, with times", new Timeline
            {
                Items =
                {
                    new TimelineItem { Header = "Ordered", Time = "Mon 09:41", Content = "Two items, paid by card.", Variant = TimelineVariant.Success },
                    new TimelineItem { Header = "Packed", Time = "Mon 15:02", Content = "Left the Leeds warehouse.", Variant = TimelineVariant.Success },
                    new TimelineItem { Header = "Out for delivery", Time = "Today", Content = "Expected before 18:00." },
                    new TimelineItem { Header = "Delivered", Variant = TimelineVariant.Neutral, Content = "Not yet." },
                },
            }),
            Example("Markers and states", new Timeline
            {
                Items =
                {
                    new TimelineItem { Header = "Build passed", Marker = "✓", Variant = TimelineVariant.Success, Content = "412 tests in 38 s." },
                    new TimelineItem { Header = "Deploy slowed", Marker = "!", Variant = TimelineVariant.Warning, Content = "Canary at 2 % for 20 minutes." },
                    new TimelineItem { Header = "Rolled back", Marker = "✕", Variant = TimelineVariant.Danger, Content = "Error rate above threshold." },
                },
            })));

        Tree Files()
        {
            var tree = new Tree
            {
                Items =
                {
                    new TreeNode
                    {
                        Header = "src", Icon = "▭", IsExpanded = true,
                        Items =
                        {
                            new TreeNode { Header = "components", Icon = "▭", IsExpanded = true, Items = { new TreeNode { Header = "Button.cs", Icon = "▤" }, new TreeNode { Header = "Card.cs", Icon = "▤", IsSelected = true } } },
                            new TreeNode { Header = "themes", Icon = "▭", Items = { new TreeNode { Header = "Tokens.axaml" } } },
                            new TreeNode { Header = "Program.cs", Icon = "▤" },
                        },
                    },
                    new TreeNode { Header = "tests", Icon = "▭", Items = { new TreeNode { Header = "ButtonTests.cs" } } },
                    new TreeNode { Header = "README.md", Icon = "▤" },
                },
            };
            return tree;
        }

        Figure("tree", theme, 560, () => Surface(Files(), 420));

        Figure("pick-list", theme, 760, () => new PickList
        {
            Height = 280,
            SourceHeader = "Available columns",
            TargetHeader = "In the report",
            SourceItems = new ObservableCollection<string> { "Customer", "Region", "Placed", "Discount", "Channel" },
            TargetItems = new ObservableCollection<string> { "Order", "Total", "Status" },
        }, content =>
        {
            var lists = content.GetVisualDescendants().OfType<ListBox>().ToList();
            lists[0].SelectedItems?.Add("Region");
            lists[1].SelectedItems?.Add("Total");
        });

        Figure("file-upload", theme, 720, () => Columns(2,
            Example("Drop zone, with limits", Uploads(new FileUpload { Accept = ".png, .jpg, .pdf", MaxFileSize = 10 * 1024 * 1024 })),
            Example("Compact, one file", new FileUpload { IsCompact = true, AllowMultiple = false, BrowseText = "Attach a CV" })));
    }

    private static FileUpload Uploads(FileUpload upload)
    {
        upload.AddEntries([new FileUploadEntry("brief.pdf", 2_621_440), new FileUploadEntry("moodboard.png", 8_912_000), new FileUploadEntry("logo.png", 91_000)]);
        upload.Files[0].Status = FileUploadStatus.Complete;
        upload.Files[1].Status = FileUploadStatus.Uploading;
        upload.Files[1].Progress = 64;
        upload.Files[2].Error = "The server refused it.";
        upload.Files[2].Status = FileUploadStatus.Failed;
        return upload;
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Skeleton_figure(string theme)
    {
        Figure("skeleton", theme, 720, () => Columns(2,
            Example("A row of text", Column(10, new Skeleton { Height = 14, Width = 260, HorizontalAlignment = HorizontalAlignment.Left, IsAnimated = false }, new Skeleton { Height = 14, Width = 200, HorizontalAlignment = HorizontalAlignment.Left, IsAnimated = false }, new Skeleton { Height = 14, Width = 230, HorizontalAlignment = HorizontalAlignment.Left, IsAnimated = false })),
            Example("A person, loading", Row(12,
                new Skeleton { Width = 44, Height = 44, CornerRadius = new CornerRadius(22), IsAnimated = false },
                Column(8, new Skeleton { Height = 14, Width = 160, HorizontalAlignment = HorizontalAlignment.Left, IsAnimated = false }, new Skeleton { Height = 12, Width = 110, HorizontalAlignment = HorizontalAlignment.Left, IsAnimated = false })))));
    }
}
