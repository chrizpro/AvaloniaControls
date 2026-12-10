using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.Kit.Validation;
using Xunit;
using KitButton = AvaloniaControls.Kit.Controls.Button;
using KitCheckBox = AvaloniaControls.Kit.Controls.CheckBox;
using V = AvaloniaControls.Kit.Validation.Validation;

namespace AvaloniaControls.Kit.Tests;

public partial class DocsFigures
{
    private static T Ruled<T>(T control, string rules) where T : Control
    {
        V.SetRule(control, rules);
        return control;
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Validation_figures(string theme)
    {
        // The form as it looks after pressing Create account with half of it filled in.
        Figure("validation-form", theme, 520, () =>
        {
            var terms = Ruled(new KitCheckBox { Content = "I agree to the terms" }, "required");
            V.SetName(terms, "The terms");
            var password = Ruled(new TextField { IsPassword = true, Name = "Password", Label = "Password", Text = "short" }, "required|min:12");

            var panel = Column(14,
                new ValidationSummary(),
                Ruled(new TextField { Label = "Email", Text = "ada@" }, "required|email"),
                password,
                Ruled(new TextField { IsPassword = true, Label = "Confirm password" }, "required|matches:Password"),
                Column(4, terms, new ValidationMessage { For = terms }),
                new KitButton { Content = "Create account" });

            var scope = new NameScope();
            scope.Register("Password", password);
            NameScope.SetNameScope(panel, scope);
            return new Form { Content = panel };
        }, content => ((Form)content).SubmitCommand.Execute(null));

        // One email field through the Eager mode's life: what it says, and when.
        Figure("validation-eager", theme, 760, () => Columns(2,
            Example("Typing: nothing said yet", new TextField { Label = "Email", Text = "ada@exa" }),
            Example("Left with a mistake: checked", Checked(new TextField { Label = "Email", Text = "ada@exa" }, "required|email")),
            Example("Being fixed: rechecked as it changes", Checked(new TextField { Label = "Email", Text = "ada@example" }, "required|email")),
            Example("Fixed: the message goes at once", Checked(new TextField { Label = "Email", Text = "ada@example.com", HelperText = "We never share it." }, "required|email"))));

        // Rules on controls other than text: each shows the problem where it already shows errors.
        Figure("validation-controls", theme, 760, () => Columns(2,
            Example("Dropdown", Checked(new Dropdown { Label = "Country", PlaceholderText = "Choose one", ItemsSource = new[] { "Ireland", "Norway" } }, "required")),
            Example("Numeric field", Checked(new NumericField { Label = "Age", Maximum = 130, Value = 12 }, "range:16,130")),
            Example("Date field", Checked(new DateTimeField { Label = "Start date" }, "required")),
            Example("Check box, with a ValidationMessage", Tied(Checked(new KitCheckBox { Content = "I agree to the terms" }, "required"))),
            Example("OTP field", Checked(new OtpField { Length = 6, Text = "4821" }, "min:6")),
            Example("Numeric field with step buttons", Checked(new NumericField { ShowStepButtons = true, IsTextEditable = false, Maximum = 8, Value = 0, FormatString = "0" }, "range:1,8"))));
    }

    private static T Checked<T>(T control, string rules) where T : Control
    {
        Ruled(control, rules);
        Dispatcher.UIThread.Post(() => V.Validate(control));
        return control;
    }

    private static Control Tied(KitCheckBox box) => Column(4, box, new ValidationMessage { For = box });
}
