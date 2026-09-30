using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaControls.Kit.Controls;
using Xunit;
using KitContextMenu = AvaloniaControls.Kit.Controls.ContextMenu;
using KitMenuFlyout = AvaloniaControls.Kit.Controls.MenuFlyout;
using KitMenuItem = AvaloniaControls.Kit.Controls.MenuItem;
using KitSplitButton = AvaloniaControls.Kit.Controls.SplitButton;

namespace AvaloniaControls.Kit.Tests;

/// <summary>
/// Split button, menus, speed dial, breadcrumb, steps, timeline, tree, pick list and file upload:
/// the behaviour each adds to what it derives from.
/// </summary>
public class MoreComponentsTests
{
    private static Window Show(Control content, double width = 600, double height = 500)
    {
        var window = new Window { Width = width, Height = height, Content = content };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
    }

    private static void Press(Window window, Visual target, Point? at = null)
    {
        var point = target.TranslatePoint(at ?? new Point(target.Bounds.Width / 2, target.Bounds.Height / 2), window)!.Value;
        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
    }

    private sealed class Counter : System.Windows.Input.ICommand
    {
        public int Runs { get; private set; }

        public event EventHandler? CanExecuteChanged { add { } remove { } }

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter) => Runs++;
    }

    [AvaloniaFact]
    public void Every_control_theme_resolves_and_applies()
    {
        foreach (var control in new Control[]
                 {
                     new KitSplitButton(), new KitContextMenu(), new KitMenuItem(), new AvaloniaControls.Kit.Controls.MenuFlyoutPresenter(),
                     new SpeedDial(), new SpeedDialAction(), new Breadcrumb(), new BreadcrumbItem(), new Steps(), new StepItem(),
                     new Timeline(), new TimelineItem(), new Tree(), new TreeNode(), new PickList(), new FileUpload(),
                 })
        {
            Show(control);
            control.ApplyTemplate();

            Assert.True(control is TemplatedControl { Template: not null }, $"{control.GetType().Name} has no control theme.");
        }
    }

    [AvaloniaFact]
    public void Split_button_runs_its_command_once_and_opens_its_menu_from_the_chevron()
    {
        var command = new Counter();
        var flyout = new KitMenuFlyout { Items = { new KitMenuItem { Header = "Save as…" }, new KitMenuItem { Header = "Save a copy" } } };
        var button = new KitSplitButton { Content = "Save", Command = command, Flyout = flyout };
        var window = Show(new StackPanel { Margin = new Thickness(20), Children = { button } });

        Press(window, button.GetVisualDescendants().OfType<Avalonia.Controls.Button>().First(b => b.Name == "PART_PrimaryButton"));
        Assert.Equal(1, command.Runs);
        Assert.False(flyout.IsOpen);

        Press(window, button.GetVisualDescendants().OfType<Avalonia.Controls.Button>().First(b => b.Name == "PART_SecondaryButton"));
        Assert.True(flyout.IsOpen);
        Assert.Equal(1, command.Runs);

        // The menu is drawn by this library's presenter, not the application theme's.
        Assert.NotEmpty(window.GetVisualDescendants().OfType<AvaloniaControls.Kit.Controls.MenuFlyoutPresenter>()
            .Concat(TopLevel.GetTopLevel(button)!.GetVisualDescendants().OfType<AvaloniaControls.Kit.Controls.MenuFlyoutPresenter>())
            .Concat(OverlayLayer.GetOverlayLayer(button)?.GetVisualDescendants().OfType<AvaloniaControls.Kit.Controls.MenuFlyoutPresenter>() ?? []));
    }

    [AvaloniaFact]
    public void Split_button_variant_and_size_drive_pseudo_classes()
    {
        var button = new KitSplitButton { Variant = ButtonVariant.Tonal, Size = ControlSize.Small };
        Assert.Contains(":tonal", button.Classes);
        Assert.Contains(":small", button.Classes);

        button.Variant = ButtonVariant.Danger;
        Assert.Contains(":outlined", button.Classes);
    }

    [AvaloniaFact]
    public void Context_menu_wraps_data_in_its_own_menu_items()
    {
        var menu = new KitContextMenu { ItemsSource = new[] { "Cut", "Copy", "Paste" } };
        var target = new Border { Width = 200, Height = 100, Background = Avalonia.Media.Brushes.Transparent, ContextMenu = menu };
        Show(new StackPanel { Children = { target } });

        menu.Open(target);
        Dispatcher.UIThread.RunJobs();

        var items = menu.GetRealizedContainers().ToList();
        Assert.Equal(3, items.Count);
        Assert.All(items, item => Assert.IsType<KitMenuItem>(item));
        menu.Close();
    }

    [AvaloniaFact]
    public void Menu_item_reports_its_gesture_and_marks_destruction()
    {
        var item = new KitMenuItem { Header = "Delete", InputGesture = new KeyGesture(Key.Delete, KeyModifiers.Control), IsDestructive = true };

        Assert.Equal(new KeyGesture(Key.Delete, KeyModifiers.Control).ToString(null, System.Globalization.CultureInfo.CurrentCulture), item.GestureText);
        Assert.Contains(":destructive", item.Classes);
    }

    [AvaloniaFact]
    public void Speed_dial_opens_from_its_button_and_closes_when_an_action_is_chosen()
    {
        var chosen = 0;
        var photo = new SpeedDialAction { Icon = "▣", Content = "Photo" };
        photo.Click += (_, _) => chosen++;
        var dial = new SpeedDial { Items = { photo, new SpeedDialAction { Icon = "▤", Content = "Document" } } };
        var window = Show(new Panel { Children = { dial } });

        var trigger = dial.GetVisualDescendants().OfType<Avalonia.Controls.Button>().First(b => b.Name == "PART_Trigger");
        Press(window, trigger);
        Assert.True(dial.IsOpen);
        Assert.Contains(":labelled", photo.Classes);

        Press(window, photo);
        Assert.Equal(1, chosen);
        Assert.False(dial.IsOpen);

        dial.Direction = SpeedDialDirection.Left;
        Assert.Contains(":horizontal", dial.Classes);
        Assert.DoesNotContain(":labelled", photo.Classes);
    }

    [Theory]
    [InlineData(5, 0, false, -1, -1)]
    [InlineData(5, 5, false, -1, -1)]
    [InlineData(6, 4, false, 1, 3)]
    [InlineData(9, 3, false, 1, 7)]
    [InlineData(9, 3, true, -1, -1)]
    public void Breadcrumb_collapses_the_middle_past_max_items(int count, int max, bool expanded, int ellipsis, int tail)
    {
        Assert.Equal((ellipsis, tail), Breadcrumb.Collapse(count, max, expanded));
    }

    [AvaloniaFact]
    public void Breadcrumb_reports_every_crumb_but_the_current_page_and_expands_from_its_ellipsis()
    {
        var invoked = new List<object?>();
        var crumbs = new Breadcrumb { ItemsSource = new[] { "Home", "Projects", "Atlas", "Designs", "Icons" }, MaxItems = 3 };
        crumbs.ItemInvoked += (_, e) => invoked.Add(e.Item);
        var window = Show(new StackPanel { Children = { crumbs } });
        var items = crumbs.GetRealizedContainers().Cast<BreadcrumbItem>().ToList();

        Assert.Contains(":ellipsis", items[1].Classes);
        Assert.Contains(":collapsed", items[2].Classes);
        Assert.False(items[2].IsVisible);

        Press(window, items[0]);
        Press(window, items[4]);
        Assert.Equal(["Home"], invoked);

        Press(window, items[1]);
        Assert.True(crumbs.IsExpanded);
        Assert.DoesNotContain(":collapsed", items[2].Classes);
    }

    private static Steps Wizard() => new()
    {
        Items =
        {
            new StepItem { Header = "Account", Content = new TextBlock { Text = "1" } },
            new StepItem { Header = "Plan", Content = new TextBlock { Text = "2" } },
            new StepItem { Header = "Payment", Content = new TextBlock { Text = "3" } },
        },
    };

    [AvaloniaFact]
    public void Steps_move_in_order_and_remember_how_far_they_got()
    {
        var steps = Wizard();
        Show(steps);
        var items = steps.GetRealizedContainers().Cast<StepItem>().ToList();

        Assert.False(steps.CanGoBack);
        Assert.True(steps.NextCommand.CanExecute(null));

        steps.Next();
        steps.Next();
        Assert.Equal(2, steps.SelectedIndex);
        Assert.False(steps.CanGoNext);
        Assert.Contains(":complete", items[0].Classes);

        steps.Back();
        Assert.Equal(1, steps.SelectedIndex);
        Assert.Equal(2, steps.FurthestIndex);

        // Payment was already reached, so it can be revisited directly.
        steps.SelectedIndex = 2;
        Assert.Equal(2, steps.SelectedIndex);

        steps.Reset();
        Assert.Equal(0, steps.SelectedIndex);
        Assert.Equal(0, steps.FurthestIndex);
    }

    [AvaloniaFact]
    public void A_linear_task_refuses_to_skip_ahead_and_an_open_one_does_not()
    {
        var steps = Wizard();
        var window = Show(steps);
        var items = steps.GetRealizedContainers().Cast<StepItem>().ToList();

        Assert.Contains(":locked", items[2].Classes);
        Press(window, items[2], new Point(12, 12));
        Assert.Equal(0, steps.SelectedIndex);

        steps.IsLinear = false;
        Press(window, items[2], new Point(12, 12));
        Assert.Equal(2, steps.SelectedIndex);
    }

    [AvaloniaFact]
    public void Timeline_stops_its_line_at_the_last_entry_and_shows_times_only_when_there_are_some()
    {
        var first = new TimelineItem { Header = "Ordered", Content = "Order placed" };
        var last = new TimelineItem { Header = "Delivered" };
        var timeline = new Timeline { Items = { first, last } };
        Show(timeline);

        Assert.Contains(":last", last.Classes);
        Assert.DoesNotContain(":last", first.Classes);
        Assert.DoesNotContain(":timed", first.Classes);

        first.Time = "09:41";
        Assert.Contains(":timed", first.Classes);
        Assert.Contains(":timed", last.Classes);
    }

    [AvaloniaFact]
    public void Tree_indents_by_depth_and_expands_everything_on_request()
    {
        var leaf = new TreeNode { Header = "icons.svg" };
        var inner = new TreeNode { Header = "assets", Items = { leaf } };
        var root = new TreeNode { Header = "src", Items = { inner } };
        var tree = new Tree { Items = { root } };
        Show(tree);

        tree.ExpandAll();
        Dispatcher.UIThread.RunJobs();

        Assert.True(root.IsExpanded);
        Assert.True(inner.IsExpanded);
        Assert.Equal(0, root.Indent.Left);
        Assert.Equal(TreeNode.IndentPerLevel * 2, leaf.Indent.Left);

        tree.CollapseAll();
        Assert.False(root.IsExpanded);
    }

    [AvaloniaFact]
    public void Tree_wraps_data_in_its_own_nodes()
    {
        var tree = new Tree { ItemsSource = new[] { "One", "Two" } };
        Show(tree);

        Assert.All(tree.GetRealizedContainers(), node => Assert.IsType<TreeNode>(node));
    }

    [AvaloniaFact]
    public void Pick_list_moves_selected_items_across_and_reorders_the_chosen_ones()
    {
        var source = new ObservableCollection<string> { "Name", "Email", "Role", "Team" };
        var target = new ObservableCollection<string>();
        var moves = new List<PickListDirection>();
        var pick = new PickList { SourceItems = source, TargetItems = target };
        pick.Moved += (_, e) => moves.Add(e.Direction);
        Show(pick, 700, 400);

        var lists = pick.GetVisualDescendants().OfType<ListBox>().ToList();
        lists[0].SelectedItems!.Add("Email");
        lists[0].SelectedItems!.Add("Team");
        Assert.True(pick.MoveToTarget());
        Assert.Equal(["Email", "Team"], target);
        Assert.Equal(["Name", "Role"], source);

        lists[1].SelectedItems!.Clear();
        lists[1].SelectedItems!.Add("Team");
        Assert.True(pick.MoveUp());
        Assert.Equal(["Team", "Email"], target);
        Assert.False(pick.MoveUp());

        Assert.True(pick.MoveAllToSource());
        Assert.Empty(target);
        Assert.Equal(4, source.Count);
        Assert.Equal([PickListDirection.ToTarget, PickListDirection.Reorder, PickListDirection.ToSource], moves);
    }

    [AvaloniaFact]
    public void File_upload_checks_type_size_and_count_and_says_why_it_refused()
    {
        var refused = new List<(string, FileRejectionReason)>();
        var upload = new FileUpload { Accept = ".png, jpg", MaxFileSize = 1024 * 1024, MaxFiles = 2 };
        upload.FileRejected += (_, e) => refused.Add((e.Name, e.Reason));

        var added = upload.AddEntries(
        [
            new FileUploadEntry("photo.PNG", 2048),
            new FileUploadEntry("notes.txt", 10),
            new FileUploadEntry("huge.jpg", 5 * 1024 * 1024),
            new FileUploadEntry("second.jpg", 4096),
            new FileUploadEntry("third.jpg", 4096),
        ]);

        Assert.Equal(["photo.PNG", "second.jpg"], added.Select(e => e.Name));
        Assert.Equal(
            [("notes.txt", FileRejectionReason.FileType), ("huge.jpg", FileRejectionReason.TooLarge), ("third.jpg", FileRejectionReason.TooMany)],
            refused);
        Assert.Equal("PNG, JPG · up to 1 MB · 2 files at most", upload.Hint);
    }

    [AvaloniaFact]
    public void A_single_file_upload_replaces_its_file_and_rows_can_be_removed()
    {
        var upload = new FileUpload { AllowMultiple = false };
        upload.AddEntries([new FileUploadEntry("a.pdf", 1)]);
        upload.AddEntries([new FileUploadEntry("b.pdf", 1)]);

        Assert.Equal("b.pdf", Assert.Single(upload.Files).Name);

        upload.RemoveCommand.Execute(upload.Files[0]);
        Assert.Empty(upload.Files);
    }

    [AvaloniaFact]
    public void File_entries_describe_their_own_progress()
    {
        var entry = new FileUploadEntry("report.pdf", 2_621_440);
        Assert.Equal("2.5 MB", entry.StatusText);

        entry.Status = FileUploadStatus.Uploading;
        entry.Progress = 40;
        Assert.True(entry.IsUploading);
        Assert.Equal("2.5 MB · 40%", entry.StatusText);

        entry.Error = "The server refused it.";
        entry.Status = FileUploadStatus.Failed;
        Assert.True(entry.IsFailed);
        Assert.Equal("The server refused it.", entry.StatusText);
    }

    [Theory]
    [InlineData(512, "512 B")]
    [InlineData(1536, "1.5 KB")]
    [InlineData(250 * 1024 * 1024L, "250 MB")]
    public void File_sizes_read_the_way_people_write_them(long bytes, string expected)
    {
        Assert.Equal(expected.Replace(".", System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator), FileUpload.FormatSize(bytes));
    }
}
