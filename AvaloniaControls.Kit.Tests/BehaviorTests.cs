using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Controls.Primitives;
using Avalonia.VisualTree;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.Kit.Primitives;
using Xunit;
using KitButton = AvaloniaControls.Kit.Controls.Button;
using KitCheckBox = AvaloniaControls.Kit.Controls.CheckBox;
using KitRadioButton = AvaloniaControls.Kit.Controls.RadioButton;

namespace AvaloniaControls.Kit.Tests;

/// <summary>
/// Behavior that is invisible in a snapshot: pseudo-class wiring, suppressed activation, and the
/// interaction between a card's own click and the controls it hosts.
/// </summary>
public class BehaviorTests
{
    [AvaloniaFact]
    public void Every_control_theme_resolves_and_applies()
    {
        foreach (var control in new Control[]
                 {
                     new KitButton(), new KitCheckBox(), new KitRadioButton(), new Card(), new Dropdown(), new Progress { Variant = ProgressVariant.Circular, IsIndeterminate = true },
                     new Skeleton(), new Rating(), new Avatar(), new Alert(), new TextField(), new TextArea(),
                     new TextField { IsPassword = true }, new SearchBar(), new NumericField(), new Switch(),
                     new TopAppBar(), new BottomNavigation(), new BottomNavigationItem(),
                     new FloatingActionButton(), new SwipeActionRow(), new PullToRefresh(),
                     new AvaloniaControls.Kit.Controls.DataGrid(), new DataGridRowsPresenter(), new DataGridRow(),
                     new DataGridCell(), new DataGridColumnHeader(),
                 })
        {
            var window = new Window { Content = control };
            window.Show();

            control.ApplyTemplate();

            // A control with no resolved ControlTheme keeps a null template and renders nothing.
            Assert.True(
                control is TemplatedControl { Template: not null },
                $"{control.GetType().Name} has no control theme.");
        }
    }

    [AvaloniaFact]
    public void Button_variant_and_size_drive_pseudo_classes()
    {
        var button = new KitButton { Variant = ButtonVariant.Outlined, Size = ControlSize.Large };

        Assert.Contains(":outlined", button.Classes);
        Assert.Contains(":large", button.Classes);
        Assert.DoesNotContain(":filled", button.Classes);

        button.Variant = ButtonVariant.Filled;

        Assert.Contains(":filled", button.Classes);
        Assert.DoesNotContain(":outlined", button.Classes);
    }

    [AvaloniaFact]
    public void Loading_button_raises_neither_click_nor_command()
    {
        var clicks = 0;
        var commandRuns = 0;
        var button = new KitButton
        {
            IsLoading = true,
            Command = new DelegateCommand(() => commandRuns++),
        };
        button.Click += (_, _) => clicks++;

        button.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
        InvokeClick(button);

        Assert.Equal(0, commandRuns);
        Assert.Equal(1, clicks); // only the event we raised by hand, never one from OnClick

        button.IsLoading = false;
        InvokeClick(button);

        Assert.Equal(1, commandRuns);
        Assert.Equal(2, clicks);
    }

    [AvaloniaFact]
    public void Icon_only_is_reported_only_when_there_is_no_content()
    {
        var button = new KitButton { Icon = "*" };
        Assert.Contains(":icon-only", button.Classes);

        button.Content = "Save";
        Assert.DoesNotContain(":icon-only", button.Classes);
        Assert.Contains(":has-icon", button.Classes);
    }

    [AvaloniaFact]
    public void Form_intent_methods_preserve_state_and_report_commits()
    {
        var clicks = 0;
        var button = new KitButton { Command = new DelegateCommand(() => clicks++) };
        Assert.True(button.Invoke());
        Assert.Equal(1, clicks);
        button.IsLoading = true;
        Assert.False(button.Invoke());

        var submitted = 0;
        var field = new TextField { Text = "query" };
        field.Submitted += (_, _) => submitted++;
        Assert.True(field.Submit());
        Assert.True(field.ClearText());
        Assert.Equal(1, submitted);

        var number = new NumericField { Minimum = 0, Maximum = 10, Value = 2, Step = 3 };
        Assert.True(number.Increase());
        Assert.Equal(5, number.Value);

        var password = new TextField { IsPassword = true };
        Assert.False(new TextField().Reveal());
        Assert.True(password.Reveal());
        Assert.True(password.Conceal());
    }

    [AvaloniaFact]
    public void Display_and_selection_primitives_expose_useful_intent_methods()
    {
        var item = new ListItem();
        Assert.True(item.Select());
        Assert.True(item.ToggleSelection());

        var progress = new Progress { Maximum = 2 };
        var completed = 0;
        progress.Completed += (_, _) => completed++;
        Assert.True(progress.Increment(2));
        Assert.Equal(1, completed);

        var rating = new Rating { CanRate = value => value != 3 };
        Assert.False(rating.SetRating(3));
        Assert.True(rating.SetRating(4));
    }

    [AvaloniaFact]
    public void Card_click_requires_IsClickable()
    {
        var runs = 0;
        var card = new Card { Command = new DelegateCommand(() => runs++) };
        var press = Activator(card);

        press();
        Assert.Equal(0, runs);

        card.IsClickable = true;
        card.Focus();
        press();
        Assert.Equal(1, runs);
    }

    [AvaloniaFact]
    public void Card_is_a_tab_stop_only_when_interactive()
    {
        var card = new Card();
        Assert.False(card.Focusable);

        card.IsSelectable = true;
        Assert.True(card.Focusable);
        Assert.True(card.IsTabStop);

        card.IsSelectable = false;
        Assert.False(card.Focusable);
    }

    [AvaloniaFact]
    public void Card_selection_toggles_and_sets_the_pseudo_class()
    {
        var card = new Card { IsSelectable = true };
        var press = Activator(card);

        press();
        Assert.True(card.IsSelected);
        Assert.Contains(":selected", card.Classes);

        press();
        Assert.False(card.IsSelected);
    }

    [AvaloniaFact]
    public void Card_chevron_toggles_expansion_without_running_the_card_command()
    {
        var runs = 0;
        var card = new Card
        {
            IsClickable = true,
            IsExpandable = true,
            ExpandedContent = "detail",
            Command = new DelegateCommand(() => runs++),
        };

        var window = new Window { Content = card };
        window.Show();
        card.ApplyTemplate();

        var chevron = card.GetVisualDescendants().OfType<Avalonia.Controls.Button>()
            .Single(b => b.Name == "PART_ExpandToggle");

        var expanded = 0;
        card.Expanded += (_, _) => expanded++;

        chevron.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));

        Assert.True(card.IsExpanded);
        Assert.Equal(1, expanded);
        Assert.Equal(0, runs);
    }

    [AvaloniaFact]
    public void Card_expansion_can_be_canceled()
    {
        var card = new Card { IsExpandable = true };
        card.Expanding += (_, e) => e.Cancel = true;

        Assert.False(card.Expand());
        Assert.False(card.IsExpanded);
    }

    [AvaloniaFact]
    public void Alert_closing_can_be_canceled_and_it_can_open_again()
    {
        var alert = new Alert();
        Assert.True(alert.IsOpen);
        EventHandler<System.ComponentModel.CancelEventArgs> cancel = (_, e) => e.Cancel = true;
        alert.Closing += cancel;

        Assert.False(alert.Close());
        Assert.True(alert.IsOpen);
        alert.Closing -= cancel;
        Assert.True(alert.Close());
        Assert.False(alert.IsOpen);

        var opened = 0;
        alert.Opened += (_, _) => opened++;
        Assert.True(alert.Open());
        Assert.Equal(1, opened);
    }

    [AvaloniaFact]
    public void Alert_close_button_reports_its_reason_and_inline_alerts_can_hide_themselves()
    {
        var alert = new Alert { IsClosable = true };
        AlertCloseReason? seen = null;
        alert.Closing += (_, e) => seen = ((AlertClosingEventArgs)e).Reason;

        Assert.True(alert.Close(AlertCloseReason.CloseButton));
        Assert.Equal(AlertCloseReason.CloseButton, seen);
        Assert.Equal(AlertCloseReason.CloseButton, alert.LastCloseReason);
        Assert.Equal(AlertPresentation.Inline, alert.Presentation);
    }

    [AvaloniaFact]
    public void Snackbar_action_uses_its_parameter_and_closes_by_default()
    {
        object? received = null;
        var snackbar = new Alert
        {
            Presentation = AlertPresentation.Snackbar,
            IsOpen = false,
            ActionCommandParameter = "message-42",
            ActionCommand = new ParameterCommand(value => received = value),
        };

        Assert.True(snackbar.Open());
        Assert.True(snackbar.InvokeAction());
        Assert.Equal("message-42", received);
        Assert.False(snackbar.IsOpen);
    }

    [AvaloniaFact]
    public void Dropdown_error_text_takes_over_from_helper_text()
    {
        var dropdown = new Dropdown { HelperText = "Optional" };
        Assert.Contains(":has-helper", dropdown.Classes);
        Assert.DoesNotContain(":error", dropdown.Classes);

        dropdown.ErrorText = "Required";
        Assert.Contains(":error", dropdown.Classes);
    }

    [AvaloniaFact]
    public void Dropdown_is_clearable_only_while_something_is_selected()
    {
        var dropdown = new Dropdown { ItemsSource = new[] { "a", "b" }, IsClearable = true };
        Assert.DoesNotContain(":clearable", dropdown.Classes);

        dropdown.SelectedIndex = 1;
        Assert.Contains(":clearable", dropdown.Classes);

        dropdown.ClearSelection();
        Assert.Null(dropdown.SelectedItem);
        Assert.DoesNotContain(":clearable", dropdown.Classes);
    }

    [AvaloniaFact]
    public void Dropdown_policy_rejects_a_selection_and_keeps_the_last_commit()
    {
        var dropdown = new Dropdown
        {
            ItemsSource = new[] { "active", "archived" },
            CanSelectItem = item => !Equals(item, "archived"),
        };
        var committed = new List<object?>();
        dropdown.SelectionCommitted += (_, e) => committed.Add(e.Item);

        dropdown.SelectedIndex = 0;
        dropdown.SelectedIndex = 1;

        Assert.Equal("active", dropdown.SelectedItem);
        Assert.Equal(["active"], committed);
    }

    [AvaloniaFact]
    public void Dialog_methods_share_a_cancelable_lifecycle_with_close_reasons()
    {
        var dialog = new AvaloniaControls.Kit.Controls.Dialog();
        var opened = 0;
        DialogCloseReason? reason = null;
        dialog.Opened += (_, _) => opened++;
        dialog.Closed += (_, e) => reason = e.Reason;

        Assert.True(dialog.Open());
        Assert.Equal(1, opened);
        Assert.True(dialog.Close(DialogCloseReason.CloseButton));
        Assert.Equal(DialogCloseReason.CloseButton, reason);

        dialog.Open();
        dialog.Closing += Cancel;
        Assert.False(dialog.Close());
        Assert.True(dialog.IsOpen);

        static void Cancel(object? sender, DialogClosingEventArgs e) => e.Cancel = true;
    }

    [AvaloniaFact]
    public void Card_elevation_is_clamped_to_the_shadow_ramp()
    {
        var card = new Card { Elevation = 9 };
        Assert.Equal(4, card.Elevation);
        Assert.Contains(":elev-4", card.Classes);

        card.Elevation = -3;
        Assert.Equal(0, card.Elevation);
    }

    private static void InvokeClick(KitButton button)
    {
        // OnClick is what both the pointer and the keyboard paths funnel through.
        typeof(Avalonia.Controls.Button)
            .GetMethod("OnClick", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .Invoke(button, null);
    }

    /// <summary>Puts the card in a window once, then returns a delegate that presses Enter on it.</summary>
    private static Action Activator(Card card)
    {
        var window = new Window { Content = card };
        window.Show();
        card.Focus();

        return () => card.RaiseEvent(new KeyEventArgs
        {
            RoutedEvent = InputElement.KeyDownEvent,
            Key = Key.Enter,
        });
    }

    private sealed class DelegateCommand(Action action) : System.Windows.Input.ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter) => action();
    }

    private sealed class ParameterCommand(Action<object?> action) : System.Windows.Input.ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter) => action(parameter);
    }
}
