using KitCarousel = AvaloniaControls.Kit.Controls.Carousel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaControls.Kit.Controls;
using Xunit;
using KitButton = AvaloniaControls.Kit.Controls.Button;

namespace AvaloniaControls.Kit.Tests;

/// <summary>
/// The app-structure and input controls a phone screen is assembled from. What is covered is what
/// a figure cannot show: the back gesture reaching the stack, a swipe that does not eat the press of
/// a button inside the page, a queue that promotes the next toast.
/// </summary>
public class MobileKitTests
{
    private static Window Show(Control content, double width = 390, double height = 600)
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

    private static void Drag(Window window, Point from, Vector by)
    {
        window.MouseDown(from, MouseButton.Left);
        window.MouseMove(from + by / 2);
        window.MouseMove(from + by);
        window.MouseUp(from + by, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
    }

    [AvaloniaFact]
    public void Every_control_theme_resolves_and_applies()
    {
        foreach (var control in new Control[]
                 {
                     new NavigationStack(), new NavigationDrawer(), new Tabs(), new Tab(), new KitCarousel(), new SlideToConfirm(),
                     new Chip(), new SegmentedControl(), new SegmentedControlItem(), new OtpField(),
                     new DateTimeField(), new TimeField(), new ActionSheet(), new ActionSheetItem(),
                     new SectionedList(), new ListSection(), new EmptyState(), new ToastHost(), new ToastItem(),
                 })
        {
            Show(control);
            control.ApplyTemplate();

            Assert.True(control is TemplatedControl { Template: not null }, $"{control.GetType().Name} has no control theme.");
        }
    }

    [AvaloniaFact]
    public void Stack_pushes_pops_and_stops_at_the_root()
    {
        var stack = new NavigationStack { Root = "home" };
        Show(stack);

        Assert.Equal("home", stack.CurrentPage);
        Assert.False(stack.CanGoBack);
        Assert.False(stack.BackCommand.CanExecute(null));
        Assert.False(stack.Pop());

        stack.Push("detail");
        stack.Push("edit");
        Assert.Equal(3, stack.Depth);
        Assert.Equal("edit", stack.CurrentPage);
        Assert.Contains(":can-go-back", stack.Classes);

        stack.BackCommand.Execute(null);
        Assert.Equal("detail", stack.CurrentPage);

        stack.Push("edit");
        stack.PopToRoot();
        Assert.Equal("home", stack.CurrentPage);
        Assert.Equal(1, stack.Depth);
    }

    [AvaloniaFact]
    public void Stack_guard_rejects_navigation_before_it_mutates()
    {
        var stack = new NavigationStack { Root = "home" };
        stack.NavigationGuard = e => !Equals(e.ToPage, "locked");
        var completed = 0;
        stack.NavigationCompleted += (_, _) => completed++;

        Assert.False(stack.Push("locked"));
        Assert.Equal("home", stack.CurrentPage);
        Assert.True(stack.Push("detail"));
        Assert.Equal(1, completed);
    }

    [AvaloniaFact]
    public void The_platform_back_request_pops_and_is_left_alone_on_the_root()
    {
        var stack = new NavigationStack { Root = "home" };
        var window = Show(stack);
        stack.Push("detail");

        var first = new RoutedEventArgs(TopLevel.BackRequestedEvent);
        window.RaiseEvent(first);
        Assert.True(first.Handled);
        Assert.Equal("home", stack.CurrentPage);

        // Nothing left to pop: the request has to stay unhandled so the platform can leave the app.
        var second = new RoutedEventArgs(TopLevel.BackRequestedEvent);
        window.RaiseEvent(second);
        Assert.False(second.Handled);
    }

    [AvaloniaFact]
    public void Drawer_closes_from_its_scrim_unless_told_not_to()
    {
        var drawer = new NavigationDrawer { Content = new Border(), Drawer = new Border(), DrawerWidth = 200, IsOpen = true };
        var window = Show(drawer);
        var scrim = drawer.GetVisualDescendants().OfType<Border>().First(b => b.Name == "PART_Scrim");

        Press(window, scrim, new Point(300, 100));
        Assert.False(drawer.IsOpen);
        Assert.DoesNotContain(":open", drawer.Classes);

        drawer.IsDismissable = false;
        drawer.IsOpen = true;
        Dispatcher.UIThread.RunJobs();
        Press(window, scrim, new Point(300, 100));
        Assert.True(drawer.IsOpen);
    }

    [AvaloniaFact]
    public void Tabs_show_the_selected_content_and_move_on_a_swipe()
    {
        var clicks = 0;
        var button = new KitButton { Content = "Tap" };
        button.Click += (_, _) => clicks++;

        var tabs = new Tabs
        {
            Items =
            {
                new Tab { Header = "One", Content = new Border { Child = button } },
                new Tab { Header = "Two", Content = new TextBlock { Text = "second" } },
                new Tab { Header = "Three", Content = new TextBlock { Text = "third" } },
            },
        };
        var window = Show(tabs);
        Assert.Equal(0, tabs.SelectedIndex);

        // A press on a button inside the page is still a press: the swipe only takes over once the
        // pointer has clearly moved sideways.
        Press(window, button);
        Assert.Equal(1, clicks);

        Drag(window, new Point(300, 300), new Vector(-160, 4));
        Assert.Equal(1, tabs.SelectedIndex);

        Drag(window, new Point(100, 300), new Vector(160, 0));
        Assert.Equal(0, tabs.SelectedIndex);

        // There is nothing before the first tab.
        Drag(window, new Point(100, 300), new Vector(160, 0));
        Assert.Equal(0, tabs.SelectedIndex);

        // A mostly vertical drag is a scroll, not a swipe.
        Drag(window, new Point(300, 300), new Vector(-40, 160));
        Assert.Equal(0, tabs.SelectedIndex);

        Press(window, tabs.GetVisualDescendants().OfType<Tab>().ElementAt(2));
        Assert.Equal(2, tabs.SelectedIndex);
    }

    [AvaloniaFact]
    public void Carousel_moves_on_a_swipe_and_from_its_dots()
    {
        var pager = new KitCarousel { Items = { new Border(), new Border(), new Border() } };
        var window = Show(pager);

        Drag(window, new Point(300, 200), new Vector(-160, 0));
        Assert.Equal(1, pager.SelectedIndex);

        var dots = pager.GetVisualDescendants().OfType<PageIndicator>().Single();
        Assert.Equal(3, dots.Count);
        Assert.Equal(1, dots.SelectedIndex);

        Press(window, dots, new Point(dots.Bounds.Width - 12, dots.Bounds.Height / 2));
        Assert.Equal(2, pager.SelectedIndex);
    }

    [AvaloniaFact]
    public void Carousel_arrows_are_hidden_until_asked_for_and_stop_at_the_ends()
    {
        var carousel = new KitCarousel { Items = { new Border(), new Border() }, Width = 400, Height = 240 };
        var window = Show(carousel);
        var previous = carousel.GetVisualDescendants().OfType<Avalonia.Controls.Button>().Single(b => Equals(b.Content, "‹"));
        var next = carousel.GetVisualDescendants().OfType<Avalonia.Controls.Button>().Single(b => Equals(b.Content, "›"));

        Assert.False(previous.IsVisible);
        Assert.False(next.IsVisible);

        carousel.ShowArrows = true;
        Dispatcher.UIThread.RunJobs();
        Assert.True(next.IsVisible);
        Assert.False(previous.IsEnabled);

        Press(window, next);
        Assert.Equal(1, carousel.SelectedIndex);
        Assert.False(next.IsEnabled);
        Assert.True(previous.IsEnabled);
    }

    [AvaloniaFact]
    public void Carousel_autoplay_advances_wraps_and_respects_pause_and_reduced_motion()
    {
        var carousel = new KitCarousel { Items = { "One", "Two", "Three" }, AutoPlay = true, AutoPlayInterval = TimeSpan.FromSeconds(1) };
        Show(carousel);
        Assert.True(carousel.IsPlaying);

        Assert.True(carousel.AdvanceAutoPlay());
        Assert.Equal(1, carousel.SelectedIndex);
        carousel.SelectedIndex = 2;
        Assert.True(carousel.AdvanceAutoPlay());
        Assert.Equal(0, carousel.SelectedIndex);

        carousel.IsPaused = true;
        Assert.False(carousel.IsPlaying);
        carousel.IsPaused = false;
        Assert.True(carousel.IsPlaying);

        KitPreferences.SetReduceMotion(carousel, true);
        Assert.False(carousel.IsPlaying);
    }

    private sealed class CountingCommand(Action action) : System.Windows.Input.ICommand
    {
#pragma warning disable CS0067
        public event EventHandler? CanExecuteChanged;
#pragma warning restore CS0067
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => action();
    }

    private static (SlideToConfirm Control, Window Window, Point Thumb, double Travel) ShowSlider(Action<SlideToConfirm>? configure = null)
    {
        var slider = new SlideToConfirm { Content = "Slide to pay", ConfirmedContent = "Paid", Width = 300 };
        configure?.Invoke(slider);
        var window = Show(slider, 400, 200);
        var thumb = slider.GetVisualDescendants().OfType<Border>().Single(border => border.Name == "PART_Thumb");
        var center = thumb.TranslatePoint(new Point(thumb.Bounds.Width / 2, thumb.Bounds.Height / 2), window)!.Value;
        var track = slider.GetVisualDescendants().OfType<Border>().Single(border => border.Name == "PART_Track");
        return (slider, window, center, track.Bounds.Width - thumb.Bounds.Width - 8);
    }

    [AvaloniaFact]
    public void Slide_to_confirm_ignores_a_tap_and_springs_back_from_a_half_drag()
    {
        var (slider, window, thumb, travel) = ShowSlider();
        var confirmed = 0;
        slider.Confirmed += (_, _) => confirmed++;

        Press(window, slider.GetVisualDescendants().OfType<Border>().Single(border => border.Name == "PART_Thumb"));
        Assert.False(slider.IsConfirmed);

        Drag(window, thumb, new Vector(travel / 2, 0));
        Assert.False(slider.IsConfirmed);
        Assert.Equal(0, confirmed);
    }

    [AvaloniaFact]
    public void Slide_to_confirm_fires_once_at_the_end_when_no_hold_is_required()
    {
        var executed = 0;
        var (slider, window, thumb, travel) = ShowSlider(control =>
        {
            control.HoldDuration = TimeSpan.Zero;
            control.Command = new CountingCommand(() => executed++);
        });
        var confirmed = 0;
        slider.Confirmed += (_, _) => confirmed++;

        Drag(window, thumb, new Vector(travel + 20, 0));

        Assert.True(slider.IsConfirmed);
        Assert.Equal(1, confirmed);
        Assert.Equal(1, executed);

        // The track now says what was configured for the confirmed state, and says it visibly.
        var label = slider.GetVisualDescendants().OfType<Avalonia.Controls.Presenters.ContentPresenter>().Single(p => p.Name == "PART_Label");
        Assert.Equal("Paid", label.Content);
        Assert.Equal(1, label.Opacity);

        Assert.False(slider.Confirm());
        Assert.Equal(1, confirmed);
    }

    [AvaloniaFact]
    public void Slide_to_confirm_needs_the_hold_before_it_fires()
    {
        var (slider, window, thumb, travel) = ShowSlider(control => control.HoldDuration = TimeSpan.FromHours(1));

        Drag(window, thumb, new Vector(travel + 20, 0));

        Assert.False(slider.IsConfirmed);
    }

    [AvaloniaFact]
    public void Slide_to_confirm_confirms_from_the_keyboard_resets_and_honors_read_only()
    {
        var (slider, _, _, _) = ShowSlider();

        slider.IsReadOnly = true;
        Assert.False(slider.Confirm());
        slider.IsReadOnly = false;

        slider.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Enter });
        Assert.True(slider.IsConfirmed);

        Assert.True(slider.Reset());
        Assert.False(slider.IsConfirmed);
    }

    [AvaloniaFact]
    public void Tabs_policy_and_carousel_looping_apply_to_intent_methods()
    {
        var tabs = new Tabs { Items = { "One", "Two", "Three" }, CanSelectIndex = index => index != 1 };
        Assert.False(tabs.SelectIndex(1));
        Assert.True(tabs.SelectIndex(2));

        var pager = new KitCarousel { Items = { "One", "Two", "Three" }, IsLooping = true, SelectedIndex = 2 };
        Assert.True(pager.MoveNext());
        Assert.Equal(0, pager.SelectedIndex);
        Assert.True(pager.MovePrevious());
        Assert.Equal(2, pager.SelectedIndex);
    }

    [AvaloniaFact]
    public void Chip_toggles_only_when_selectable_and_removing_is_not_a_toggle()
    {
        var removed = 0;
        var chip = new Chip { Content = "Design", IsRemovable = true };
        chip.Removed += (_, _) => removed++;
        var window = Show(new StackPanel { Children = { chip } });

        Press(window, chip, new Point(14, chip.Bounds.Height / 2));
        Assert.True(chip.IsChecked);

        Press(window, chip.GetVisualDescendants().OfType<Avalonia.Controls.Button>().Single());
        Assert.Equal(1, removed);
        Assert.True(chip.IsChecked);

        chip.IsSelectable = false;
        Press(window, chip, new Point(14, chip.Bounds.Height / 2));
        Assert.True(chip.IsChecked);
    }

    [AvaloniaFact]
    public void Segmented_control_selects_the_pressed_segment()
    {
        var control = new SegmentedControl { ItemsSource = new[] { "Day", "Week", "Month" }, SelectedIndex = 0 };
        var window = Show(control);

        Press(window, control.GetVisualDescendants().OfType<SegmentedControlItem>().ElementAt(2));

        Assert.Equal("Month", control.SelectedItem);
    }

    [AvaloniaFact]
    public void Mobile_selection_and_refresh_intents_are_policy_aware()
    {
        var segmented = new SegmentedControl { ItemsSource = new[] { "Day", "Week", "Month" }, CanSelectIndex = i => i != 1 };
        Assert.False(segmented.SelectIndex(1));
        Assert.True(segmented.SelectIndex(2));

        var refresh = new PullToRefresh();
        var completed = 0;
        refresh.RefreshCompleted += (_, _) => completed++;
        Assert.True(refresh.RequestRefresh());
        Assert.True(refresh.CompleteRefresh());
        Assert.Equal(1, completed);
    }

    [AvaloniaFact]
    public void Swipe_and_drawer_intent_methods_share_their_state()
    {
        var row = new SwipeActionRow { CanRevealSide = side => side != SwipeRevealSide.Leading };
        Assert.False(row.RevealLeading());
        Assert.True(row.RevealTrailing());
        Assert.True(row.CloseActions());

        var drawer = new NavigationDrawer();
        drawer.Opening += (_, e) => e.Cancel = true;
        Assert.False(drawer.Open());

        var commanded = new NavigationDrawer();
        Assert.True(commanded.OpenCommand.CanExecute(null));
        commanded.OpenCommand.Execute(null);
        Assert.True(commanded.IsOpen);
        Assert.True(commanded.CloseCommand.CanExecute(null));
        Assert.True(commanded.Toggle());
        Assert.False(commanded.IsOpen);
    }

    [AvaloniaFact]
    public void Step_buttons_step_inside_the_bounds_and_disable_the_button_at_each_end()
    {
        var field = new NumericField { ShowStepButtons = true, IsTextEditable = false, Minimum = 1, Maximum = 3, Value = 2, FormatString = "0" };
        var window = Show(new StackPanel { Children = { field } });
        var buttons = field.GetVisualDescendants().OfType<Avalonia.Controls.Button>().ToList();
        var decrease = buttons.Single(button => Equals(button.Content, "−"));
        var increase = buttons.Single(button => Equals(button.Content, "+"));

        Press(window, increase);
        Assert.Equal(3, field.Value);
        Assert.Equal("3", field.Text);
        Assert.False(increase.IsEnabled);

        field.Increase();
        Assert.Equal(3, field.Value);

        field.Decrease();
        field.Decrease();
        field.Decrease();
        Assert.Equal(1, field.Value);
        Assert.False(decrease.IsEnabled);
        Assert.True(increase.IsEnabled);
    }

    [AvaloniaFact]
    public void A_numeric_field_without_step_buttons_has_none()
    {
        var field = new NumericField { Value = 2 };
        Show(new StackPanel { Children = { field } });

        Assert.DoesNotContain(field.GetVisualDescendants().OfType<Avalonia.Controls.Button>(), button => Equals(button.Content, "+"));
    }

    [AvaloniaFact]
    public void Numeric_policy_and_cancelable_event_run_before_commit()
    {
        var field = new NumericField { Minimum = 0, Maximum = 5, Value = 1, CanChangeValue = value => value != 3 };
        Assert.False(field.SetNumericValue(3));
        Assert.Equal(1, field.Value);

        field.ValueChanging += (_, e) => e.Cancel = e.NewValue == 4;
        Assert.False(field.SetNumericValue(4));
        Assert.True(field.SetNumericValue(5));
    }

    [AvaloniaFact]
    public void A_field_that_is_not_text_editable_ignores_typing_but_still_steps()
    {
        var field = new NumericField { ShowStepButtons = true, IsTextEditable = false, Minimum = 0, Maximum = 9, Value = 4, FormatString = "0" };
        Show(new StackPanel { Children = { field } });

        field.RaiseEvent(new Avalonia.Input.TextInputEventArgs { RoutedEvent = Avalonia.Input.InputElement.TextInputEvent, Text = "7" });

        Assert.Equal("4", field.Text);
        Assert.True(field.Increase());
        Assert.Equal(5, field.Value);
    }

    [AvaloniaFact]
    public void Otp_field_keeps_digits_cuts_to_length_and_reports_completion()
    {
        var completed = 0;
        var pin = new OtpField { Length = 4 };
        pin.Completed += (_, _) => completed++;
        Show(new StackPanel { Children = { pin } });

        // What a pasted code looks like.
        pin.Text = "12-3 4567";

        Assert.Equal("1234", pin.Text);
        Assert.True(pin.IsComplete);
        Assert.Equal(1, completed);
        Assert.Equal(["1", "2", "3", "4"], pin.Cells.Select(c => c.Text));

        pin.IsMasked = true;
        Assert.All(pin.Cells, cell => Assert.Equal("●", cell.Text));

        pin.Text = "12";
        Assert.Equal([true, true, false, false], pin.Cells.Select(c => c.IsFilled));
        Assert.DoesNotContain(":complete", pin.Classes);
    }

    [AvaloniaFact]
    public void Otp_field_supports_code_intent_methods()
    {
        var pin = new OtpField { Length = 4, HasError = true };
        var submitted = 0;
        pin.Submitted += (_, _) => submitted++;

        pin.SetCode("12-34");
        Assert.True(pin.TrySubmit());
        Assert.Equal(1, submitted);

        pin.ClearCode();
        Assert.Equal(string.Empty, pin.Text);
        Assert.False(pin.HasError);
        Assert.False(pin.TrySubmit());
    }

    [AvaloniaFact]
    public void Otp_field_types_into_the_next_box_wherever_it_was_pressed()
    {
        var pin = new OtpField { Length = 4, Text = "12" };
        var window = Show(new StackPanel { Children = { pin } });

        // Pressed on the first box, which in a plain text box would put the caret at the start.
        Press(window, pin, new Point(10, 20));
        window.KeyTextInput("9");
        Dispatcher.UIThread.RunJobs();

        Assert.Equal("129", pin.Text);
        Assert.True(pin.Cells[3].IsActive);
    }

    [AvaloniaFact]
    public void Date_and_time_fields_pass_their_value_through_and_prefer_the_error()
    {
        var date = new DateTimeField { Label = "Due", HelperText = "Optional" };
        var time = new TimeField { Is24Hour = true };
        Show(new StackPanel { Children = { date, time } });

        var picker = date.GetVisualDescendants().OfType<DatePicker>().Single();
        var chosen = new DateTimeOffset(2026, 3, 14, 0, 0, 0, TimeSpan.Zero);
        picker.SelectedDate = chosen;
        Assert.Equal(chosen, date.SelectedDate);

        date.SelectedDate = null;
        Assert.Null(picker.SelectedDate);

        Assert.Equal("Optional", date.SupportingText);
        date.ErrorText = "Pick a date";
        Assert.Equal("Pick a date", date.SupportingText);
        Assert.Contains(":error", date.Classes);

        var clock = time.GetVisualDescendants().OfType<TimePicker>().Single();
        Assert.Equal("24HourClock", clock.ClockIdentifier);
        time.SelectedTime = TimeSpan.FromHours(9);
        Assert.Equal(TimeSpan.FromHours(9), clock.SelectedTime);
    }

    [AvaloniaFact]
    public void Action_sheet_closes_when_an_action_is_chosen()
    {
        var ran = 0;
        var share = new ActionSheetItem { Content = "Share" };
        var pin = new ActionSheetItem { Content = "Pin", StaysOpen = true };
        share.Click += (_, _) => ran++;

        var sheet = new ActionSheet { Content = new StackPanel { Children = { share, pin } }, IsOpen = true };
        var window = Show(new Panel { Children = { sheet } });

        Press(window, pin);
        Assert.True(sheet.IsOpen);

        Press(window, share);
        Assert.Equal(1, ran);
        Assert.False(sheet.IsOpen);
    }

    [AvaloniaFact]
    public void Sectioned_list_asks_for_more_at_its_end_and_not_while_loading()
    {
        var requests = 0;
        var list = new SectionedList();
        list.LoadMoreRequested += (_, _) => requests++;

        for (var i = 0; i < 6; i++)
        {
            list.Items.Add(new ListSection { Header = $"Section {i}", Items = { new Border { Height = 200 } } });
        }

        Show(list);
        var scroll = list.GetVisualDescendants().OfType<ScrollViewer>().First();
        Assert.Equal(0, requests);

        scroll.Offset = new Vector(0, 300);
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(0, requests);

        scroll.ScrollToEnd();
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(1, requests);

        list.IsLoadingMore = true;
        scroll.Offset = new Vector(0, 300);
        Dispatcher.UIThread.RunJobs();
        scroll.ScrollToEnd();
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(1, requests);
        Assert.Contains(":loading-more", list.Classes);
    }

    [AvaloniaFact]
    public void Toasts_queue_past_the_limit_and_the_next_one_takes_a_freed_place()
    {
        var host = new ToastHost { MaxVisible = 2, Duration = TimeSpan.Zero };
        Show(new Panel { Children = { host } });

        var first = host.Show("One");
        host.Show("Two");
        var third = host.Show("Three");

        Assert.Equal(2, host.ItemCount);
        Assert.Equal(1, host.PendingCount);

        host.Dismiss(first);
        Assert.Equal(2, host.ItemCount);
        Assert.Equal(0, host.PendingCount);
        Assert.Contains(third, host.Items);

        host.Clear();
        Assert.Equal(0, host.ItemCount);
    }

    [AvaloniaFact]
    public void Toast_host_exposes_policy_and_dismissal_reason()
    {
        var host = new ToastHost { Duration = TimeSpan.Zero, CanShowToast = toast => !Equals(toast.Content, "duplicate") };
        ToastDismissReason? reason = null;
        host.ToastDismissed += (_, e) => reason = e.Reason;

        host.Show("duplicate");
        Assert.Equal(0, host.ItemCount);

        var toast = host.Show("saved");
        Assert.True(host.Dismiss(toast, ToastDismissReason.Programmatic));
        Assert.Equal(ToastDismissReason.Programmatic, reason);
    }

    [AvaloniaFact]
    public void A_toast_action_runs_and_takes_the_toast_with_it()
    {
        var undone = 0;
        var host = new ToastHost { Duration = TimeSpan.Zero };
        var window = Show(new Panel { Children = { host } });

        var toast = host.Show("Deleted", AlertSeverity.Warning, actionText: "Undo", action: () => undone++);
        Dispatcher.UIThread.RunJobs();
        Assert.Contains(":warning", toast.Classes);

        Press(window, toast.GetVisualDescendants().OfType<Avalonia.Controls.Button>().First(b => b.Name == "PART_ActionButton"));

        Assert.Equal(1, undone);
        Assert.Equal(0, host.ItemCount);
    }
}
