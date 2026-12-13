using System.Collections;
using System.Globalization;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;

namespace AvaloniaControls.Kit.Validation;

/// <summary>What a rule is given to judge: the value, the control it came from, and the field's name for messages.</summary>
/// <param name="Value">The field's current value: text for a text field, the selection for a dropdown, and so on.</param>
/// <param name="Control">The control being validated, for rules that look at other fields.</param>
/// <param name="FieldName">The field's name as messages use it.</param>
public sealed record ValidationContext(object? Value, Control Control, string FieldName)
{
    /// <summary>Finds another field by its <c>Name</c>, <c>Validation.Name</c> or label: in this form, or in the same XAML name scope.</summary>
    public Control? FindField(string name) => Validation.FindField(Control, name);

    /// <summary>The value of another field, or null when there is no field by that name.</summary>
    public object? GetValue(string name) => FindField(name) is { } other ? Validation.ReadFieldValue(other) : null;

    /// <summary>Whether another field has been filled in.</summary>
    public bool IsFilled(string name) => !ValidationRule.IsEmpty(GetValue(name));
}

/// <summary>
/// One check on one field. A rule passes values it has nothing to say about — <see cref="MinLengthRule"/>
/// passes an empty field — so that whether a field may be empty is <see cref="RequiredRule"/>'s
/// decision alone.
/// </summary>
/// <remarks>
/// Rules are <see cref="AvaloniaObject"/>s so that <see cref="Message"/> and their settings can be
/// bound, for a translated message or a limit that comes from the view model.
/// </remarks>
public abstract class ValidationRule : AvaloniaObject
{
    /// <summary>Defines the <see cref="Message"/> property.</summary>
    public static readonly StyledProperty<string?> MessageProperty =
        AvaloniaProperty.Register<ValidationRule, string?>(nameof(Message));

    /// <summary>
    /// The message shown when the rule fails. <c>{0}</c> is the field's name. Leave it unset for the
    /// rule's own wording.
    /// </summary>
    public string? Message
    {
        get => GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    /// <summary>Checks a value.</summary>
    /// <returns>Null when the value passes; the message when it does not.</returns>
    public string? Check(ValidationContext context) =>
        IsValid(context) ? null : string.Format(CultureInfo.CurrentCulture, Message ?? DefaultMessage(context), context.FieldName);

    /// <summary>
    /// The other fields this rule's answer depends on. When one of them changes, the field is checked again,
    /// so a message that is no longer true goes away and one that now is true appears.
    /// </summary>
    public virtual IEnumerable<Control> GetDependencies(Control from) => [];

    /// <summary>Whether the value passes.</summary>
    protected abstract bool IsValid(ValidationContext context);

    /// <summary>The wording used when <see cref="Message"/> is not set. <c>{0}</c> is the field's name.</summary>
    protected abstract string DefaultMessage(ValidationContext context);

    /// <summary>Whether a value counts as not filled in: null, blank text, unchecked, NaN or an empty collection.</summary>
    public static bool IsEmpty(object? value) => value switch
    {
        null => true,
        string text => string.IsNullOrWhiteSpace(text),
        bool flag => !flag,
        double number => double.IsNaN(number),
        ICollection collection => collection.Count == 0,
        IEnumerable sequence => !sequence.Cast<object?>().Any(),
        _ => false,
    };

    /// <summary>The value as text, for rules about text. Empty for null.</summary>
    protected static string Text(object? value) => Convert.ToString(value, CultureInfo.CurrentCulture) ?? string.Empty;
}

/// <summary>A rule that may need to wait: a server to say whether a name is taken, say.</summary>
/// <remarks>Runs only once the field's other rules pass, and a newer value cancels a check still waiting on an older one.</remarks>
public abstract class AsyncValidationRule : ValidationRule
{
    /// <summary>Defines the <see cref="Debounce"/> property.</summary>
    public static readonly StyledProperty<TimeSpan> DebounceProperty =
        AvaloniaProperty.Register<AsyncValidationRule, TimeSpan>(nameof(Debounce), TimeSpan.FromMilliseconds(400));

    /// <summary>How long the value has to stop changing before the check runs, so typing a name does not send a request per letter.</summary>
    public TimeSpan Debounce
    {
        get => GetValue(DebounceProperty);
        set => SetValue(DebounceProperty, value);
    }

    /// <summary>Checks a value.</summary>
    /// <returns>Null when the value passes; the message when it does not.</returns>
    public async Task<string?> CheckAsync(ValidationContext context, CancellationToken cancellation) =>
        await IsValidAsync(context, cancellation).ConfigureAwait(true)
            ? null
            : string.Format(CultureInfo.CurrentCulture, Message ?? DefaultMessage(context), context.FieldName);

    /// <summary>Whether the value passes.</summary>
    protected abstract Task<bool> IsValidAsync(ValidationContext context, CancellationToken cancellation);

    /// <inheritdoc />
    protected sealed override bool IsValid(ValidationContext context) => true;
}

/// <summary>The field must be filled in: text that is not blank, a selection, a checked box, at least one file.</summary>
public sealed class RequiredRule : ValidationRule
{
    /// <inheritdoc />
    protected override bool IsValid(ValidationContext context) => !IsEmpty(context.Value);

    /// <inheritdoc />
    protected override string DefaultMessage(ValidationContext context) =>
        context.Value is bool ? "{0} must be checked." : "{0} is required.";
}

/// <summary>Text must be at least <see cref="Length"/> characters, or a collection hold at least that many items.</summary>
public sealed class MinLengthRule : ValidationRule
{
    /// <summary>Defines the <see cref="Length"/> property.</summary>
    public static readonly StyledProperty<int> LengthProperty = AvaloniaProperty.Register<MinLengthRule, int>(nameof(Length));

    /// <summary>The fewest characters, or items, allowed.</summary>
    public int Length { get => GetValue(LengthProperty); set => SetValue(LengthProperty, value); }

    /// <inheritdoc />
    protected override bool IsValid(ValidationContext context) =>
        IsEmpty(context.Value) || Count(context.Value) >= Length;

    /// <inheritdoc />
    protected override string DefaultMessage(ValidationContext context) =>
        context.Value is string ? $"{{0}} must be at least {Length} characters." : $"Choose at least {Length}.";

    internal static int Count(object? value) => value is ICollection collection ? collection.Count : Text(value).Length;
}

/// <summary>Text may be at most <see cref="Length"/> characters, or a collection hold at most that many items.</summary>
public sealed class MaxLengthRule : ValidationRule
{
    /// <summary>Defines the <see cref="Length"/> property.</summary>
    public static readonly StyledProperty<int> LengthProperty = AvaloniaProperty.Register<MaxLengthRule, int>(nameof(Length));

    /// <summary>The most characters, or items, allowed.</summary>
    public int Length { get => GetValue(LengthProperty); set => SetValue(LengthProperty, value); }

    /// <inheritdoc />
    protected override bool IsValid(ValidationContext context) =>
        IsEmpty(context.Value) || MinLengthRule.Count(context.Value) <= Length;

    /// <inheritdoc />
    protected override string DefaultMessage(ValidationContext context) =>
        context.Value is string ? $"{{0}} must be at most {Length} characters." : $"Choose at most {Length}.";
}

/// <summary>Text must match a regular expression, in full.</summary>
public sealed class PatternRule : ValidationRule
{
    /// <summary>Defines the <see cref="Pattern"/> property.</summary>
    public static readonly StyledProperty<string?> PatternProperty = AvaloniaProperty.Register<PatternRule, string?>(nameof(Pattern));

    /// <summary>The expression. It is anchored, so <c>\d{5}</c> means exactly five digits.</summary>
    public string? Pattern { get => GetValue(PatternProperty); set => SetValue(PatternProperty, value); }

    /// <inheritdoc />
    protected override bool IsValid(ValidationContext context) =>
        IsEmpty(context.Value) || string.IsNullOrEmpty(Pattern) ||
        Regex.IsMatch(Text(context.Value), $"^(?:{Pattern})$", RegexOptions.None, TimeSpan.FromSeconds(1));

    /// <inheritdoc />
    protected override string DefaultMessage(ValidationContext context) => "{0} is not in the expected format.";
}

/// <summary>Text must look like an email address: something, an @, a domain with a dot.</summary>
/// <remarks>Deliberately loose. The only real test of an address is sending to it.</remarks>
public sealed class EmailRule : ValidationRule
{
    private static readonly Regex Shape = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.None, TimeSpan.FromSeconds(1));

    /// <inheritdoc />
    protected override bool IsValid(ValidationContext context) => IsEmpty(context.Value) || Shape.IsMatch(Text(context.Value).Trim());

    /// <inheritdoc />
    protected override string DefaultMessage(ValidationContext context) => "Enter a complete email address.";
}

/// <summary>Text must be an absolute http or https address.</summary>
public sealed class UrlRule : ValidationRule
{
    /// <inheritdoc />
    protected override bool IsValid(ValidationContext context) =>
        IsEmpty(context.Value) ||
        Uri.TryCreate(Text(context.Value).Trim(), UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https";

    /// <inheritdoc />
    protected override string DefaultMessage(ValidationContext context) => "Enter a full web address, starting with https://.";
}

/// <summary>A number must lie between <see cref="Minimum"/> and <see cref="Maximum"/>, inclusive.</summary>
public sealed class RangeRule : ValidationRule
{
    /// <summary>Defines the <see cref="Minimum"/> property.</summary>
    public static readonly StyledProperty<double> MinimumProperty = AvaloniaProperty.Register<RangeRule, double>(nameof(Minimum), double.NegativeInfinity);

    /// <summary>Defines the <see cref="Maximum"/> property.</summary>
    public static readonly StyledProperty<double> MaximumProperty = AvaloniaProperty.Register<RangeRule, double>(nameof(Maximum), double.PositiveInfinity);

    /// <summary>The smallest value allowed.</summary>
    public double Minimum { get => GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }

    /// <summary>The largest value allowed.</summary>
    public double Maximum { get => GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }

    /// <inheritdoc />
    protected override bool IsValid(ValidationContext context)
    {
        if (IsEmpty(context.Value))
        {
            return true;
        }

        var number = context.Value switch
        {
            IConvertible convertible and not string => convertible.ToDouble(CultureInfo.CurrentCulture),
            _ => double.TryParse(Text(context.Value), NumberStyles.Float, CultureInfo.CurrentCulture, out var parsed) ? parsed : double.NaN,
        };

        return number >= Minimum && number <= Maximum;
    }

    /// <inheritdoc />
    protected override string DefaultMessage(ValidationContext context) =>
        (double.IsNegativeInfinity(Minimum), double.IsPositiveInfinity(Maximum)) switch
        {
            (true, false) => $"{{0}} must be {Maximum.ToString(CultureInfo.CurrentCulture)} or less.",
            (false, true) => $"{{0}} must be at least {Minimum.ToString(CultureInfo.CurrentCulture)}.",
            _ => $"{{0}} must be between {Minimum.ToString(CultureInfo.CurrentCulture)} and {Maximum.ToString(CultureInfo.CurrentCulture)}.",
        };
}

/// <summary>The value must equal another field's: a password and its confirmation.</summary>
public sealed class MatchesRule : ValidationRule
{
    /// <summary>Defines the <see cref="Other"/> property.</summary>
    public static readonly StyledProperty<string?> OtherProperty = AvaloniaProperty.Register<MatchesRule, string?>(nameof(Other));

    /// <summary>The <c>Name</c> of the other control, found in the same XAML name scope.</summary>
    public string? Other { get => GetValue(OtherProperty); set => SetValue(OtherProperty, value); }

    /// <summary>Finds the control this rule compares against, from the one being validated.</summary>
    public Control? FindOther(Control from) => Other is null ? null : Validation.FindField(from, Other);

    /// <inheritdoc />
    public override IEnumerable<Control> GetDependencies(Control from) => FindOther(from) is { } other ? [other] : [];

    /// <inheritdoc />
    protected override bool IsValid(ValidationContext context)
    {
        var other = FindOther(context.Control);

        return other is null || Equals(Validation.ReadValue(other), context.Value) ||
               IsEmpty(other is null ? null : Validation.ReadValue(other)) && IsEmpty(context.Value);
    }

    /// <inheritdoc />
    protected override string DefaultMessage(ValidationContext context) => $"{{0}} does not match {Other}.";
}

/// <summary>A rule written as a function, for the check nothing else covers.</summary>
public sealed class CustomRule : ValidationRule
{
    /// <summary>Creates an empty rule; set <see cref="Predicate"/>.</summary>
    public CustomRule()
    {
    }

    /// <summary>Creates a rule from a predicate and a message.</summary>
    public CustomRule(Func<object?, bool> predicate, string message)
    {
        Predicate = predicate;
        Message = message;
    }

    /// <summary>Creates a rule that can look at other fields. List them in <c>Validation.DependsOn</c> to have this field checked when they change.</summary>
    public static CustomRule WithContext(Func<ValidationContext, bool> predicate, string message) =>
        new() { ContextPredicate = predicate, Message = message };

    /// <summary>Returns true when the value passes.</summary>
    public Func<object?, bool>? Predicate { get; set; }

    /// <summary>Returns true when the value passes, given the whole context: the value, and a way to read other fields. Used instead of <see cref="Predicate"/> when set.</summary>
    public Func<ValidationContext, bool>? ContextPredicate { get; set; }

    /// <inheritdoc />
    protected override bool IsValid(ValidationContext context) =>
        ContextPredicate is { } withContext ? withContext(context) : Predicate?.Invoke(context.Value) ?? true;

    /// <inheritdoc />
    protected override string DefaultMessage(ValidationContext context) => "{0} is not valid.";
}

/// <summary>An asynchronous rule written as a function: the "is this name taken" check.</summary>
public sealed class CustomAsyncRule : AsyncValidationRule
{
    /// <summary>Creates an empty rule; set <see cref="Predicate"/>.</summary>
    public CustomAsyncRule()
    {
    }

    /// <summary>Creates a rule from an asynchronous predicate and a message.</summary>
    public CustomAsyncRule(Func<object?, CancellationToken, Task<bool>> predicate, string message)
    {
        Predicate = predicate;
        Message = message;
    }

    /// <summary>Completes with true when the value passes.</summary>
    public Func<object?, CancellationToken, Task<bool>>? Predicate { get; set; }

    /// <inheritdoc />
    protected override Task<bool> IsValidAsync(ValidationContext context, CancellationToken cancellation) =>
        Predicate?.Invoke(context.Value, cancellation) ?? Task.FromResult(true);

    /// <inheritdoc />
    protected override string DefaultMessage(ValidationContext context) => "{0} is not available.";
}

/// <summary>The rules on one field, in the order they are checked. The first to fail supplies the message.</summary>
public sealed class ValidationRuleCollection : AvaloniaList<ValidationRule>
{
    /// <summary>
    /// Reads the short form used by <c>Validation.Rule</c>: rules separated by <c>|</c>, arguments
    /// after a colon. <c>required|email|min:8|max:40|range:1,10|matches:Password|url|pattern:\d{5}</c>, and the rules that look at
    /// another field: <c>requiredif:Type,Business</c>, <c>after:Start</c> (also <c>gt</c>, <c>gte</c>, <c>lt</c>, <c>lte</c>, <c>before</c>).
    /// </summary>
    /// <remarks>A pattern containing <c>|</c> cannot be written this way; use a <see cref="PatternRule"/> element.</remarks>
    public static IReadOnlyList<ValidationRule> Parse(string? text)
    {
        var rules = new List<ValidationRule>();

        foreach (var part in (text ?? string.Empty).Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var colon = part.IndexOf(':');
            var name = (colon < 0 ? part : part[..colon]).Trim().ToLowerInvariant();
            var argument = colon < 0 ? string.Empty : part[(colon + 1)..].Trim();

            int Int() => int.Parse(argument, CultureInfo.InvariantCulture);

            rules.Add(name switch
            {
                "required" => new RequiredRule(),
                "email" => new EmailRule(),
                "url" => new UrlRule(),
                "min" or "minlength" => new MinLengthRule { Length = Int() },
                "max" or "maxlength" => new MaxLengthRule { Length = Int() },
                "pattern" or "regex" => new PatternRule { Pattern = argument },
                "matches" or "confirmed" => new MatchesRule { Other = argument },
                "range" or "between" => Range(argument),
                "requiredif" or "required_if" => RequiredIf(argument),
                "gt" or "after" => new CompareRule { Other = argument, Operator = ComparisonOperator.Greater },
                "gte" => new CompareRule { Other = argument, Operator = ComparisonOperator.GreaterOrEqual },
                "lt" or "before" => new CompareRule { Other = argument, Operator = ComparisonOperator.Less },
                "lte" => new CompareRule { Other = argument, Operator = ComparisonOperator.LessOrEqual },
                _ => throw new FormatException($"Unknown validation rule '{name}' in '{text}'."),
            });
        }

        return rules;
    }

    private static RequiredIfRule RequiredIf(string argument)
    {
        var parts = argument.Split(',', 2, StringSplitOptions.TrimEntries);
        return new RequiredIfRule { Other = parts[0], OtherValue = parts.Length > 1 ? parts[1] : null };
    }

    private static RangeRule Range(string argument)
    {
        var bounds = argument.Split(',', StringSplitOptions.TrimEntries);
        var rule = new RangeRule();

        if (bounds.Length > 0 && bounds[0].Length > 0) rule.Minimum = double.Parse(bounds[0], CultureInfo.InvariantCulture);
        if (bounds.Length > 1 && bounds[1].Length > 0) rule.Maximum = double.Parse(bounds[1], CultureInfo.InvariantCulture);

        return rule;
    }
}
