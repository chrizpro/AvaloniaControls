using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.Kit.Validation;
using Xunit;
using V = AvaloniaControls.Kit.Validation.Validation;

namespace AvaloniaControls.Kit.Tests;

public partial class DocsFigures
{
    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Validation_rule_figures(string theme)
    {
        // Each built-in rule failing, with the wording it uses when you give it none.
        Figure("validation-rules", theme, 780, () =>
        {
            var password = new TextField { IsPassword = true, Name = "Password", Label = "Password", Text = "correct horse" };
            var confirm = Checked(new TextField { IsPassword = true, Label = "Confirm password", Text = "correct hose" }, "matches:Password");
            var pair = Column(10, password, confirm);
            var scope = new NameScope();
            scope.Register("Password", password);
            NameScope.SetNameScope(pair, scope);

            return Columns(2,
                Example("required", Checked(new TextField { Label = "Name" }, "required")),
                Example("min:8", Checked(new TextField { Label = "Password", Text = "short" }, "min:8")),
                Example("max:10", Checked(new TextField { Label = "Nickname", Text = "far too long for this" }, "max:10")),
                Example("pattern:\\d{5}", Checked(new TextField { Label = "ZIP code", Text = "1234" }, "pattern:\\d{5}")),
                Example("email", Checked(new TextField { Label = "Email", Text = "ada@" }, "email")),
                Example("url", Checked(new TextField { Label = "Website", Text = "example.com" }, "url")),
                Example("range:16,130", Checked(new NumericField { Label = "Age", Maximum = 130, Value = 12 }, "range:16,130")),
                Example("matches:Password", pair));
        });

        // Where a message comes from: the rule, your wording, the field's name, or your own ErrorText.
        Figure("validation-messages", theme, 780, () => Columns(2,
            Example("The rule's own wording", Checked(new TextField { Label = "Email" }, "required")),
            Example("Message=\"…\" on the rule", Validated(
                V.AddRules(new TextField { Label = "Email" }, new RequiredRule { Message = "Tell us where to send the receipt." }))),
            Example("Validation.Name, when there is no Label", Validated(
                V.AddRules(Named(new TextField { Watermark = "Street and number" }, "Delivery address"), new RequiredRule()))),
            Example("Your ErrorText sits above the rules", Checked(
                new TextField { Label = "Email", Text = "ada@", ErrorText = "That address is already registered." }, "email"))));

        // The result of an asynchronous check: a name the server says is taken, and one it says is free.
        Figure("validation-async", theme, 780, () => Columns(2,
            Example("Taken", Validated(AsyncName("ada", free: false))),
            Example("Free", Validated(AsyncName("lovelace", free: true)))));
    }

    // For a field whose rules were added in code: Checked would replace them with its own short form.
    private static T Validated<T>(T control) where T : Control
    {
        Avalonia.Threading.Dispatcher.UIThread.Post(() => V.Validate(control));
        return control;
    }

    private static T Named<T>(T control, string name) where T : Control
    {
        V.SetName(control, name);
        return control;
    }

    private static TextField AsyncName(string text, bool free) =>
        V.AddRules(
            new TextField { Label = "Username", Text = text, HelperText = "Checked against the server as you type." },
            new CustomAsyncRule((_, _) => Task.FromResult(free), "{0} is taken.") { Debounce = TimeSpan.Zero });
}
