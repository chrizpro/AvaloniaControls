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
/// Behaviour that is invisible in a snapshot: pseudo-class wiring, suppressed activation, and the
/// interaction between a card's own click and the controls it hosts.
/// </summary>
public class BehaviourTests
{
    [AvaloniaFact]
    public void Every_control_theme_resolves_and_applies()
    {
        foreach (var control in new Control[]
                 {
                     new KitButton(), new KitCheckBox(), new KitRadioButton(), new Card(), new Dropdown(), new ProgressRing(),
                     new Skeleton(), new Rating(), new Avatar(), new Alert(), new TextField(), new TextArea(),
                     new PasswordField(), new SearchBar(), new NumericField(), new Switch(), new SegmentedButton(),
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
}
