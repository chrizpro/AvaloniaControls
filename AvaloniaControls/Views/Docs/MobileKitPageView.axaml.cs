using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.ViewModels.Docs;
using KitButton = AvaloniaControls.Kit.Controls.Button;

namespace AvaloniaControls.Views.Docs;

public partial class MobileKitPageView : UserControl
{
    private static readonly string[] Projects = ["Atlas", "Borealis", "Cinder"];
    private int _undone;

    private void OnSlideConfirmed(object? sender, EventArgs e) => (DataContext as MobileKitPageViewModel)?.RecordPayment();

    public MobileKitPageView()
    {
        AvaloniaXamlLoader.Load(this);

        var stack = this.FindControl<NavigationStack>("Stack")!;
        var bar = this.FindControl<TopAppBar>("StackBar")!;
        var back = this.FindControl<KitButton>("StackBack")!;
        back.Command = stack.BackCommand;
        stack.Root = ProjectList(stack);
        stack.Navigated += (_, _) => bar.Content = stack.CurrentPage is Control { Tag: string title } ? title : "Projects";

        this.FindControl<KitButton>("DrawerToggle")!.Click += (_, _) => Update(vm => vm.IsDrawerOpen = !vm.IsDrawerOpen);
        this.FindControl<KitButton>("OpenActions")!.Click += (_, _) => Update(vm => vm.IsActionSheetOpen = true);

        // One handler on the sheet rather than one per row: a click bubbles up from whichever action
        // was pressed.
        this.FindControl<ActionSheet>("Actions")!.AddHandler(Avalonia.Controls.Button.ClickEvent, (_, e) =>
        {
            if (e.Source is ActionSheetItem { Content: string action })
            {
                Update(vm => vm.LastAction = $"Chose “{action}”.");
            }
        });

        var sections = this.FindControl<SectionedList>("Sections")!;
        Fill(sections, 3);
        sections.LoadMoreRequested += (_, _) =>
        {
            if (sections.ItemCount < 9) Fill(sections, 2);
        };
        this.FindControl<KitButton>("ClearList")!.Click += (_, _) => sections.Items.Clear();
        this.FindControl<KitButton>("ResetList")!.Click += (_, _) => { sections.Items.Clear(); Fill(sections, 3); };
        this.FindControl<KitButton>("RefillList")!.Click += (_, _) => Fill(sections, 3);

        var toasts = this.FindControl<ToastHost>("Toasts")!;
        this.FindControl<KitButton>("ToastInfo")!.Click += (_, _) => toasts.Show("Syncing over mobile data.");
        this.FindControl<KitButton>("ToastSuccess")!.Click += (_, _) => toasts.Show("Changes saved.", AlertSeverity.Success);
        this.FindControl<KitButton>("ToastUndo")!.Click += (_, _) => toasts.Show(
            "Conversation deleted.", AlertSeverity.Error, actionText: "Undo",
            action: () => toasts.Show($"Restored ({++_undone}).", AlertSeverity.Success));

        var chips = this.FindControl<WrapPanel>("InputChips")!;
        chips.AddHandler(Chip.RemovedEvent, (_, e) =>
        {
            if (e.Source is Chip chip) chips.Children.Remove(chip);
        });
    }

    /// <summary>Puts a toast up straight away, for the figure: a host with nothing in it is an empty rectangle.</summary>
    public void ShowSampleToasts()
    {
        var toasts = this.FindControl<ToastHost>("Toasts")!;
        toasts.Show("Changes saved.", AlertSeverity.Success, TimeSpan.Zero);
        toasts.Show("Conversation deleted.", AlertSeverity.Error, TimeSpan.Zero, "Undo");
    }

    private void Update(Action<MobileKitPageViewModel> change)
    {
        if (DataContext is MobileKitPageViewModel viewModel) change(viewModel);
    }

    private static Control ProjectList(NavigationStack stack)
    {
        var panel = new StackPanel { Margin = new Avalonia.Thickness(8, 12) };

        foreach (var project in Projects)
        {
            var row = new KitButton { Content = project, Variant = ButtonVariant.Text, IsFullWidth = true, HorizontalContentAlignment = HorizontalAlignment.Left };
            row.Click += (_, _) => stack.Push(Detail(stack, project, 1));
            panel.Children.Add(row);
        }

        return panel;
    }

    private static Control Detail(NavigationStack stack, string project, int level)
    {
        var deeper = new KitButton { Content = "Open a page deeper", Variant = ButtonVariant.Tonal };
        deeper.Click += (_, _) => stack.Push(Detail(stack, project, level + 1));

        return new StackPanel
        {
            Tag = level == 1 ? project : $"{project} · level {level}",
            Margin = new Avalonia.Thickness(20),
            Spacing = 12,
            Children =
            {
                new TextBlock { Text = project, FontSize = 22, FontWeight = Avalonia.Media.FontWeight.SemiBold },
                new TextBlock { Text = $"{level} page{(level == 1 ? "" : "s")} above the root. The back button, the system back gesture and Alt+Left all pop one.", TextWrapping = Avalonia.Media.TextWrapping.Wrap },
                deeper,
            },
        };
    }

    private static void Fill(SectionedList list, int count)
    {
        string[] names = ["Account", "Notifications", "Appearance", "Privacy", "Storage", "Labs", "Support", "Legal", "About"];

        for (var i = 0; i < count && list.ItemCount < names.Length; i++)
        {
            var name = names[list.ItemCount];
            list.Items.Add(new ListSection
            {
                Header = name,
                Items =
                {
                    new ListItem { Content = $"{name} settings", SupportingText = "Tap to change", Value = "On" },
                    new ListItem { Content = "Sync", SupportingText = "Every 15 minutes", Value = "Auto" },
                },
            });
        }
    }
}
