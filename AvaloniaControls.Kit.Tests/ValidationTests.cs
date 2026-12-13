using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.Kit.Validation;
using Xunit;
using KitCheckBox = AvaloniaControls.Kit.Controls.CheckBox;
using V = AvaloniaControls.Kit.Validation.Validation;

namespace AvaloniaControls.Kit.Tests;

/// <summary>
/// Rules, when they run, where their messages go, and a form that gathers them. The interaction
/// modes are the part most worth pinning down: the difference between them is entirely about
/// timing, which nothing else would catch.
/// </summary>
public class ValidationTests
{
    private static Window Show(Control content)
    {
        var window = new Window { Width = 500, Height = 600, Content = content };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
    }

    private static TextField Field(string label, params ValidationRule[] rules) =>
        V.AddRules(new TextField { Label = label }, rules);

    // Moving focus away is how a text field commits its value.
    private static void Leave(Control field, Control elsewhere)
    {
        field.Focus();
        elsewhere.Focus();
        Dispatcher.UIThread.RunJobs();
    }

    [Fact]
    public void The_short_form_reads_every_rule_and_its_argument()
    {
        var rules = ValidationRuleCollection.Parse("required|email|min:8|max:40|range:1,10|matches:Password|url|pattern:\\d{5}");

        Assert.Collection(rules,
            r => Assert.IsType<RequiredRule>(r),
            r => Assert.IsType<EmailRule>(r),
            r => Assert.Equal(8, Assert.IsType<MinLengthRule>(r).Length),
            r => Assert.Equal(40, Assert.IsType<MaxLengthRule>(r).Length),
            r => Assert.Equal((1d, 10d), (((RangeRule)r).Minimum, ((RangeRule)r).Maximum)),
            r => Assert.Equal("Password", Assert.IsType<MatchesRule>(r).Other),
            r => Assert.IsType<UrlRule>(r),
            r => Assert.Equal("\\d{5}", Assert.IsType<PatternRule>(r).Pattern));

        Assert.Throws<FormatException>(() => ValidationRuleCollection.Parse("required|sometimes"));
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("   ", true)]
    [InlineData(false, true)]
    [InlineData(double.NaN, true)]
    [InlineData("x", false)]
    [InlineData(true, false)]
    [InlineData(0d, false)]
    public void Empty_means_nothing_was_given(object? value, bool empty) => Assert.Equal(empty, ValidationRule.IsEmpty(value));

    [Fact]
    public void Rules_pass_an_empty_value_and_leave_that_to_required()
    {
        var context = new ValidationContext("", new TextField(), "Code");

        Assert.Null(new MinLengthRule { Length = 5 }.Check(context));
        Assert.Null(new EmailRule().Check(context));
        Assert.Null(new PatternRule { Pattern = "\\d{5}" }.Check(context));
        Assert.Equal("Code is required.", new RequiredRule().Check(context));
    }

    [Theory]
    [InlineData("\\d{5}", "12345", true)]
    [InlineData("\\d{5}", "123456", false)]
    [InlineData("\\d{5}", "a12345", false)]
    public void A_pattern_has_to_match_the_whole_value(string pattern, string value, bool valid) =>
        Assert.Equal(valid, new PatternRule { Pattern = pattern }.Check(new ValidationContext(value, new TextField(), "Code")) is null);

    [Theory]
    [InlineData("ada@example.com", true)]
    [InlineData("ada@", false)]
    [InlineData("ada example.com", false)]
    public void Email_is_checked_for_shape(string value, bool valid) =>
        Assert.Equal(valid, new EmailRule().Check(new ValidationContext(value, new TextField(), "Email")) is null);

    [Fact]
    public void Range_reads_numbers_and_text_and_words_its_message_by_which_ends_are_set()
    {
        var rule = new RangeRule { Minimum = 1, Maximum = 10 };
        Assert.Null(rule.Check(new ValidationContext(4d, new TextField(), "Seats")));
        Assert.Null(rule.Check(new ValidationContext("7", new TextField(), "Seats")));
        Assert.Equal("Seats must be between 1 and 10.", rule.Check(new ValidationContext(12, new TextField(), "Seats")));
        Assert.Equal("Seats must be at least 1.", new RangeRule { Minimum = 1 }.Check(new ValidationContext(0, new TextField(), "Seats")));
    }

    [Fact]
    public void A_custom_message_takes_the_field_name()
    {
        var rule = new RequiredRule { Message = "Tell us your {0}, please." };
        Assert.Equal("Tell us your name, please.", rule.Check(new ValidationContext(null, new TextField(), "name")));
    }

    [AvaloniaFact]
    public void The_message_goes_into_ErrorText_beneath_a_value_set_by_hand()
    {
        var email = Field("Email", new RequiredRule(), new EmailRule());
        Show(new StackPanel { Children = { email } });

        V.Validate(email);
        Assert.Equal("Email is required.", email.ErrorText);
        Assert.Contains("invalid", email.Classes);

        // A message the application sets itself — from a server, say — wins over the rules'.
        email.ErrorText = "That address is already registered.";
        email.Text = "ada@";
        V.Validate(email);
        Assert.Equal("That address is already registered.", email.ErrorText);

        email.ClearValue(TextField.ErrorTextProperty);
        Assert.Equal("Enter a complete email address.", email.ErrorText);

        email.Text = "ada@example.com";
        V.Validate(email);
        Assert.Null(email.ErrorText);
        Assert.DoesNotContain("invalid", email.Classes);
    }

    private sealed class ErrorVm : System.ComponentModel.INotifyPropertyChanged
    {
        private string? _error;

        public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;

        public string? Error
        {
            get => _error;
            set { _error = value; PropertyChanged?.Invoke(this, new(nameof(Error))); }
        }
    }

    [AvaloniaFact]
    public void An_ErrorText_bound_to_a_view_model_does_not_hide_the_rules_while_it_is_empty()
    {
        var vm = new ErrorVm();
        var email = new TextField { Label = "Email", DataContext = vm };
        email.Bind(TextField.ErrorTextProperty, new Avalonia.Data.Binding(nameof(ErrorVm.Error)));
        V.SetRule(email, "required|email");
        Show(new StackPanel { Children = { email } });

        // The binding has written null; the rules' message still has to show.
        V.Validate(email);
        Assert.Equal("Email is required.", email.ErrorText);

        // A server message replaces it...
        vm.Error = "That address is already registered.";
        Assert.Equal("That address is already registered.", email.ErrorText);

        // ...and when the server message is cleared, the rules' message is still true.
        vm.Error = null;
        Assert.Equal("Email is required.", email.ErrorText);

        // Fixing the field takes the rules' message away, and leaves the binding's empty value.
        email.Text = "ada@example.com";
        V.Validate(email);
        Assert.True(string.IsNullOrEmpty(email.ErrorText));

        // A later server message is still the application's to set and clear.
        vm.Error = "Rejected.";
        Assert.Equal("Rejected.", email.ErrorText);
        vm.Error = null;
        Assert.True(string.IsNullOrEmpty(email.ErrorText));
    }

    [AvaloniaFact]
    public void Eager_waits_for_the_field_to_be_left_then_follows_every_change()
    {
        var email = Field("Email", new EmailRule());
        var other = new TextField();
        Show(new StackPanel { Children = { email, other } });

        email.Text = "ada@";
        Assert.Null(V.GetError(email));

        Leave(email, other);
        Assert.NotNull(V.GetError(email));

        // Now that it has said something, it says when it is fixed straight away.
        email.Text = "ada@example.com";
        Assert.Null(V.GetError(email));
    }

    [AvaloniaFact]
    public void An_empty_field_tabbed_through_is_not_an_error_yet()
    {
        var name = Field("Name", new RequiredRule());
        var other = new TextField();
        Show(new StackPanel { Children = { name, other } });

        Leave(name, other);

        Assert.True(V.GetIsTouched(name));
        Assert.Null(V.GetError(name));
    }

    [AvaloniaFact]
    public void The_rich_text_editor_is_judged_on_its_text_and_treated_like_typing()
    {
        var notes = new RichTextEditor { Label = "Notes" };
        V.SetRule(notes, "required|min:10");
        Show(notes);

        Assert.False(V.Validate(notes));
        notes.Text = "short";
        Assert.Equal("Notes must be at least 10 characters.", V.GetError(notes));

        notes.Text = "long enough to pass";
        Assert.Null(V.GetError(notes));
    }

    [AvaloniaFact]
    public void Aggressive_checks_every_keystroke()
    {
        var code = Field("Code", new PatternRule { Pattern = "\\d{5}" });
        V.SetMode(code, ValidationMode.Aggressive);
        Show(new StackPanel { Children = { code } });

        code.Text = "12";
        Assert.NotNull(V.GetError(code));

        code.Text = "12345";
        Assert.Null(V.GetError(code));
    }

    [AvaloniaFact]
    public void Lazy_does_not_clear_its_message_until_the_field_is_left_again()
    {
        var email = Field("Email", new EmailRule());
        var other = new TextField();
        V.SetMode(email, ValidationMode.Lazy);
        Show(new StackPanel { Children = { email, other } });

        email.Text = "ada@";
        Leave(email, other);
        Assert.NotNull(V.GetError(email));

        email.Text = "ada@example.com";
        Assert.NotNull(V.GetError(email));

        Leave(email, other);
        Assert.Null(V.GetError(email));
    }

    [AvaloniaFact]
    public void Passive_waits_to_be_asked()
    {
        var email = Field("Email", new EmailRule());
        var other = new TextField();
        V.SetMode(email, ValidationMode.Passive);
        Show(new StackPanel { Children = { email, other } });

        email.Text = "ada@";
        Leave(email, other);
        Assert.Null(V.GetError(email));

        Assert.False(V.Validate(email));
        Assert.NotNull(V.GetError(email));
    }

    [AvaloniaFact]
    public void A_choice_is_checked_as_it_is_made_and_shown_by_a_validation_message()
    {
        var terms = new KitCheckBox { Content = "I agree to the terms" };
        V.SetRule(terms, "required");
        var message = new ValidationMessage { For = terms };
        Show(new StackPanel { Children = { terms, message } });

        terms.IsChecked = true;
        terms.IsChecked = false;

        Assert.Equal("This field must be checked.", V.GetError(terms));
        Assert.Equal("This field must be checked.", message.Text);
        Assert.True(message.IsVisible);

        terms.IsChecked = true;
        Assert.False(message.IsVisible);
    }

    [AvaloniaFact]
    public async Task A_form_submits_only_when_every_field_passes_and_points_at_the_first_problem()
    {
        var name = Field("Name", new RequiredRule());
        var email = Field("Email", new RequiredRule(), new EmailRule());
        var submitted = 0;
        var commandRuns = 0;
        var form = new Form
        {
            Command = new Run(() => commandRuns++),
            Content = new StackPanel { Children = { name, email, new ValidationSummary() } },
        };
        form.Submitted += (_, _) => submitted++;
        Show(form);

        Assert.Equal(2, form.Fields.Count);
        Assert.False(await form.SubmitAsync());
        Assert.True(form.HasSubmitted);
        Assert.Equal(["Name", "Email"], form.Errors.Select(e => e.Field));
        Assert.True(name.IsFocused);

        var summary = form.GetLogicalDescendants().OfType<ValidationSummary>().Single();
        Assert.True(summary.IsVisible);
        Assert.Equal("2 things need fixing", summary.Title);

        // After a submit, fields re-check as they change: fixing one updates the list at once.
        name.Text = "Ada";
        Assert.Single(form.Errors);

        email.Text = "ada@example.com";
        Assert.True(await form.SubmitAsync());
        Assert.Equal(1, submitted);
        Assert.Equal(1, commandRuns);
        Assert.False(summary.IsVisible);

        form.Reset();
        Assert.False(form.HasSubmitted);
        Assert.False(form.IsDirty);
    }

    [AvaloniaFact]
    public void A_confirmation_is_rechecked_when_the_field_it_matches_changes()
    {
        var password = new TextField { IsPassword = true, Name = "Password", Label = "Password" };
        var confirm = new TextField { IsPassword = true, Label = "Confirm password" };
        V.SetRule(confirm, "matches:Password");
        var scope = new NameScope();
        scope.Register("Password", password);
        var panel = new StackPanel { Children = { password, confirm } };
        NameScope.SetNameScope(panel, scope);
        Show(new Form { Content = panel });

        password.Text = "correct horse";
        confirm.Text = "correct hose";
        Assert.False(V.Validate(confirm));
        Assert.Equal("Confirm password does not match Password.", confirm.ErrorText);

        password.Text = "correct hose";
        Assert.Null(confirm.ErrorText);
    }

    [AvaloniaFact]
    public async Task An_async_rule_runs_after_the_others_and_reports_while_it_waits()
    {
        var gate = new TaskCompletionSource<bool>();
        var username = Field("Username", new RequiredRule(), new CustomAsyncRule((_, _) => gate.Task, "{0} is taken.") { Debounce = TimeSpan.Zero });
        Show(new StackPanel { Children = { username } });

        username.Text = "ada";
        var check = V.ValidateAsync(username);

        Assert.True(V.GetIsValidating(username));
        gate.SetResult(false);

        Assert.False(await check);
        Assert.False(V.GetIsValidating(username));
        Assert.Equal("Username is taken.", username.ErrorText);
    }

    [AvaloniaFact]
    public async Task Validating_a_field_asks_an_async_rule_once()
    {
        var calls = 0;
        var username = Field("Username", new CustomAsyncRule((_, _) => { calls++; return Task.FromResult(true); }, "{0} is taken.") { Debounce = TimeSpan.Zero });
        username.Text = "ada";
        Show(new StackPanel { Children = { username } });

        Assert.True(await V.ValidateAsync(username));
        Assert.Equal(1, calls);
    }

    [AvaloniaFact]
    public void Collections_and_other_controls_are_read_from_the_property_they_are_for()
    {
        var upload = new FileUpload();
        V.SetRule(upload, "required");
        var columns = new PickList { SourceItems = new ObservableCollection<string> { "A" }, TargetItems = new ObservableCollection<string>() };
        V.AddRules(columns, new MinLengthRule { Length = 1, Message = "Choose at least one column." });
        Show(new StackPanel { Children = { upload, columns } });

        Assert.False(V.Validate(upload));
        upload.AddEntries([new FileUploadEntry("brief.pdf", 10)]);
        Assert.True(V.Validate(upload));

        Assert.True(V.Validate(columns));
        columns.TargetItems!.Add("A");
        Assert.True(V.Validate(columns));
    }

    [AvaloniaFact]
    public void A_pick_list_is_rechecked_as_items_move_across()
    {
        var columns = new PickList
        {
            SourceItems = new ObservableCollection<string> { "Customer", "Region" },
            TargetItems = new ObservableCollection<string>(),
        };
        V.AddRules(columns, new RequiredRule { Message = "Choose at least one column." });
        Show(columns);

        Assert.False(V.Validate(columns));
        Assert.Equal("Choose at least one column.", V.GetError(columns));

        columns.MoveAllToTarget();
        Assert.Null(V.GetError(columns));
        Assert.True(V.GetIsDirty(columns));
    }

    [AvaloniaFact]
    public async Task The_documented_xaml_compiles_and_behaves()
    {
        var view = new RecipeSamples.ValidationSampleView();
        Show(view);
        T Find<T>(string name) where T : Control => view.FindControl<T>(name)!;

        var form = Find<Form>("SignUp");
        var email = Find<TextField>("Email");
        var zipCode = Find<TextField>("zipCode");
        var terms = Find<KitCheckBox>("Terms");

        // An attached property can be bound to like any other: nothing is waiting, so nothing shows.
        Assert.False(Find<TextBlock>("Checking").IsVisible);

        Assert.Equal(5, form.Fields.Count);
        Assert.Equal(2, V.GetRules(email).Count);

        zipCode.Text = "12";
        Assert.Equal("ZIP code is not in the expected format.", zipCode.ErrorText);

        Find<Avalonia.Controls.Button>("Submit").Command!.Execute(null);
        await Task.Yield();
        Dispatcher.UIThread.RunJobs();

        Assert.True(form.HasSubmitted);
        Assert.Contains(form.Errors, e => e.Field == "The terms" && e.Message == "The terms must be checked.");

        email.Text = "nope";
        Assert.Equal("That is not an email address.", email.ErrorText);

        Find<TextField>("Password").Text = "correct horse battery";
        Find<TextField>("Confirm").Text = "correct horse battery";
        Assert.Null(Find<TextField>("Confirm").ErrorText);
        Assert.Contains("invalid", terms.Classes);
    }

    private sealed class Run(Action action) : System.Windows.Input.ICommand
    {
        public event EventHandler? CanExecuteChanged { add { } remove { } }

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter) => action();
    }
}
