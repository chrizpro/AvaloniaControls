using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.Kit.Validation;
using Xunit;
using V = AvaloniaControls.Kit.Validation.Validation;

namespace AvaloniaControls.Kit.Tests;

/// <summary>The form's C# side: silent validity, dirty and touched fields, resets, server errors and rules that read other fields.</summary>
public class ValidationFromCodeTests
{
    private static (Form form, Window window) Host(params Control[] fields)
    {
        var panel = new StackPanel();
        foreach (var field in fields) panel.Children.Add(field);
        var form = new Form { Content = panel };
        var window = new Window { Width = 500, Height = 700, Content = form };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return (form, window);
    }

    private static TextField Text(string name, string? text = null, params ValidationRule[] rules) =>
        V.AddRules(new TextField { Name = name, Label = name, Text = text }, rules);

    [AvaloniaFact]
    public void A_form_knows_it_is_invalid_before_anything_is_shown()
    {
        var email = Text("Email", null, new RequiredRule(), new EmailRule());
        var (form, window) = Host(email);
        try
        {
            Assert.False(form.IsValid);
            Assert.False(form.HasErrors);
            Assert.Null(V.GetError(email));
            Assert.False(V.GetIsValid(email));
            Assert.Equal("Email", Assert.Single(form.Problems).Field);

            email.Text = "ada@example.com";
            Dispatcher.UIThread.RunJobs();
            Assert.True(form.IsValid);
            Assert.Empty(form.Problems);
            Assert.True(V.GetIsValid(email));
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Dirty_means_different_from_the_start_and_lists_the_fields()
    {
        var name = Text("Name", "Ada");
        var city = Text("City", "London");
        V.GetRules(name); V.GetRules(city);
        var (form, window) = Host(name, city);
        try
        {
            Assert.Empty(form.DirtyFields);
            name.Text = "Grace";
            Assert.Same(name, Assert.Single(form.DirtyFields));
            Assert.True(form.IsDirty);
            Assert.Equal("Grace", Assert.Single(form.GetValues(dirtyOnly: true)).Value);
            Assert.Equal(2, form.GetValues().Count);

            name.Text = "Ada";
            Assert.Empty(form.DirtyFields);
            Assert.False(form.IsDirty);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Touched_fields_are_listed()
    {
        var name = Text("Name", "Ada");
        var city = Text("City", "London");
        var (form, window) = Host(name, city);
        try
        {
            name.Focus();
            city.Focus();
            Dispatcher.UIThread.RunJobs();
            Assert.Same(name, Assert.Single(form.TouchedFields));
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Reset_keeps_values_and_makes_them_the_new_start()
    {
        var name = Text("Name", "Ada", new RequiredRule());
        var (form, window) = Host(name);
        try
        {
            name.Text = "Grace";
            Assert.True(form.IsDirty);
            form.Reset();
            Assert.False(form.IsDirty);
            Assert.Equal("Grace", name.Text);
            name.Text = "Ada";
            Assert.Same(name, Assert.Single(form.DirtyFields));
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Reset_with_values_fills_the_form_as_loaded_data()
    {
        var name = Text("Name", null, new RequiredRule());
        var (form, window) = Host(name);
        try
        {
            form.Reset(new Dictionary<string, object?> { ["name"] = "Ada", ["nobody"] = 1 });
            Assert.Equal("Ada", name.Text);
            Assert.False(form.IsDirty);
            Assert.True(form.IsValid);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Restore_puts_every_field_back_and_RestoreDirty_only_the_changed()
    {
        var name = Text("Name", "Ada");
        var city = Text("City", "London");
        var (form, window) = Host(name, city);
        try
        {
            name.Text = "Grace";
            city.Text = "Paris";
            form.Restore("Name");
            Assert.Equal("Ada", name.Text);
            Assert.Equal("Paris", city.Text);
            Assert.True(form.IsDirty);

            form.RestoreDirty();
            Assert.Equal("London", city.Text);
            Assert.False(form.IsDirty);

            name.Text = "X";
            city.Text = "Y";
            form.Restore();
            Assert.Equal(("Ada", "London"), (name.Text, city.Text));
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void A_server_error_shows_blocks_validity_and_goes_when_the_value_changes()
    {
        var email = Text("Email", "ada@example.com", new EmailRule());
        var (form, window) = Host(email);
        try
        {
            Assert.True(form.IsValid);
            Assert.True(form.SetError("email", "Already registered."));
            Assert.False(form.SetError("nobody", "x"));
            Assert.Equal("Already registered.", V.GetError(email));
            Assert.False(form.IsValid);
            Assert.True(form.HasErrors);

            Assert.False(form.Validate());
            Assert.Equal("Already registered.", V.GetError(email));

            email.Text = "ada@example.org";
            Dispatcher.UIThread.RunJobs();
            Assert.Null(V.GetError(email));
            Assert.True(form.IsValid);

            Assert.Equal(1, form.SetErrors(new Dictionary<string, string> { ["Email"] = "Taken.", ["nobody"] = "x" }));
            form.ClearErrors();
            Assert.Null(V.GetError(email));
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Fields_are_found_and_checked_by_name()
    {
        var code = Text("Code", "x", new MinLengthRule { Length = 3 });
        var (form, window) = Host(code);
        try
        {
            Assert.Same(code, form.GetField("CODE"));
            Assert.Equal("x", form.GetValue("Code"));
            Assert.True(form.SetValue("Code", "abcd"));
            Assert.Equal("abcd", code.Text);
            Assert.False(form.Validate("Code") == false);
            form.SetValue("Code", "a");
            Assert.False(form.Validate("Code"));
            Assert.True(form.Validate("missing"));
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Required_if_follows_the_other_field()
    {
        var type = Text("Type", "Personal");
        var company = Text("Company", null, new RequiredIfRule { Other = "Type", OtherValue = "Business" });
        var (form, window) = Host(type, company);
        try
        {
            Assert.True(form.IsValid);
            type.Text = "business";
            Dispatcher.UIThread.RunJobs();
            Assert.False(form.IsValid);
            Assert.Null(V.GetError(company));

            Assert.False(form.Validate());
            Assert.NotNull(V.GetError(company));

            // Once the other field changes back, the message that is no longer true goes.
            type.Text = "Personal";
            Dispatcher.UIThread.RunJobs();
            Assert.Null(V.GetError(company));
            Assert.True(form.IsValid);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Required_if_without_a_value_means_whenever_the_other_is_filled()
    {
        var phone = Text("Phone");
        var prefix = Text("Prefix", null, new RequiredIfRule { Other = "Phone" });
        var (form, window) = Host(phone, prefix);
        try
        {
            Assert.True(form.IsValid);
            phone.Text = "555";
            Assert.False(form.IsValid);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Compare_orders_numbers_and_dates_and_follows_the_other_field()
    {
        var min = new NumericField { Name = "Min", Label = "Min", Value = 10 };
        var max = V.AddRules(new NumericField { Name = "Max", Label = "Max", Value = 5 }, new CompareRule { Other = "Min", Operator = ComparisonOperator.GreaterOrEqual });
        var (form, window) = Host(min, max);
        try
        {
            Assert.False(form.IsValid);
            Assert.Contains("at least", form.Problems[0].Message);
            min.Value = 3;
            Dispatcher.UIThread.RunJobs();
            Assert.True(form.IsValid);
        }
        finally { window.Close(); }

        var start = new DateTimeField { Name = "Start", Label = "Start", SelectedDate = new DateTimeOffset(2026, 5, 10, 0, 0, 0, TimeSpan.Zero) };
        var end = V.AddRules(new DateTimeField { Name = "End", Label = "End", SelectedDate = new DateTimeOffset(2026, 5, 1, 0, 0, 0, TimeSpan.Zero) }, new CompareRule { Other = "Start", Operator = ComparisonOperator.Greater });
        var (dates, dateWindow) = Host(start, end);
        try
        {
            Assert.False(dates.IsValid);
            Assert.Equal("End must be after Start.", dates.Problems[0].Message);
        }
        finally { dateWindow.Close(); }
    }

    [AvaloniaFact]
    public void A_function_rule_can_read_other_fields_and_depends_on_them()
    {
        var total = Text("Total", "100");
        var parts = V.AddRules(Text("Parts", "40"),
            CustomRule.WithContext(c => c.GetValue("Total")?.ToString() == c.Value?.ToString(), "Parts must add up to the total."));
        V.SetDependsOn(parts, "Total");
        var (form, window) = Host(total, parts);
        try
        {
            Assert.False(form.IsValid);
            parts.Text = "100";
            Dispatcher.UIThread.RunJobs();
            Assert.True(form.IsValid);
            total.Text = "90";
            Dispatcher.UIThread.RunJobs();
            Assert.False(form.IsValid);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Short_forms_cover_the_new_rules()
    {
        var rules = ValidationRuleCollection.Parse("requiredif:Type,Business|after:Start|lte:Max");
        Assert.Equal("Type", Assert.IsType<RequiredIfRule>(rules[0]).Other);
        Assert.Equal("Business", ((RequiredIfRule)rules[0]).OtherValue);
        Assert.Equal(ComparisonOperator.Greater, Assert.IsType<CompareRule>(rules[1]).Operator);
        Assert.Equal(ComparisonOperator.LessOrEqual, Assert.IsType<CompareRule>(rules[2]).Operator);
    }
}
