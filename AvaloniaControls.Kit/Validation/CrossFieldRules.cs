using System.Globalization;
using Avalonia;
using Avalonia.Controls;

namespace AvaloniaControls.Kit.Validation;

/// <summary>How a <see cref="CompareRule"/> compares a field with another.</summary>
public enum ComparisonOperator
{
    /// <summary>Equal to the other field.</summary>
    Equal,

    /// <summary>Different from the other field.</summary>
    NotEqual,

    /// <summary>Greater than, or after, the other field.</summary>
    Greater,

    /// <summary>Greater than or equal to, or not before, the other field.</summary>
    GreaterOrEqual,

    /// <summary>Less than, or before, the other field.</summary>
    Less,

    /// <summary>Less than or equal to, or not after, the other field.</summary>
    LessOrEqual,
}

/// <summary>
/// The field must be filled in, but only when another field says so: a company name when the account is a
/// business, a reason when "Other" is chosen.
/// </summary>
/// <remarks>
/// Set <see cref="Other"/> and <see cref="OtherValue"/> for the common case, or <see cref="Condition"/> for any
/// other. With only <see cref="Other"/>, the field is required once that field has a value.
/// </remarks>
public sealed class RequiredIfRule : ValidationRule
{
    /// <summary>Defines the <see cref="Other"/> property.</summary>
    public static readonly StyledProperty<string?> OtherProperty = AvaloniaProperty.Register<RequiredIfRule, string?>(nameof(Other));

    /// <summary>Defines the <see cref="OtherValue"/> property.</summary>
    public static readonly StyledProperty<object?> OtherValueProperty = AvaloniaProperty.Register<RequiredIfRule, object?>(nameof(OtherValue));

    /// <summary>The name of the field this one depends on.</summary>
    public string? Other { get => GetValue(OtherProperty); set => SetValue(OtherProperty, value); }

    /// <summary>
    /// The value of <see cref="Other"/> that makes this field required. Text is compared without regard to case, so
    /// <c>Business</c> matches an enum member of that name. Unset, any value in the other field does.
    /// </summary>
    public object? OtherValue { get => GetValue(OtherValueProperty); set => SetValue(OtherValueProperty, value); }

    /// <summary>
    /// Decides whether the field is required, instead of <see cref="Other"/> and <see cref="OtherValue"/>. List the fields
    /// it reads in <c>Validation.DependsOn</c> to have this field checked when they change.
    /// </summary>
    public Func<ValidationContext, bool>? Condition { get; set; }

    /// <inheritdoc />
    public override IEnumerable<Control> GetDependencies(Control from) =>
        Other is { } name && Validation.FindField(from, name) is { } other ? [other] : [];

    /// <inheritdoc />
    protected override bool IsValid(ValidationContext context) => !Applies(context) || !IsEmpty(context.Value);

    /// <inheritdoc />
    protected override string DefaultMessage(ValidationContext context) =>
        context.Value is bool ? "{0} must be checked." : "{0} is required.";

    private bool Applies(ValidationContext context)
    {
        if (Condition is { } condition)
        {
            return condition(context);
        }

        if (Other is not { } name || context.FindField(name) is not { } other)
        {
            return false;
        }

        var value = Validation.ReadFieldValue(other);
        return OtherValue is null ? !IsEmpty(value) : SameValue(value, OtherValue);
    }

    internal static bool SameValue(object? actual, object? expected) =>
        Equals(actual, expected) ||
        string.Equals(
            Convert.ToString(actual, CultureInfo.InvariantCulture),
            Convert.ToString(expected, CultureInfo.InvariantCulture),
            StringComparison.OrdinalIgnoreCase);
}

/// <summary>
/// The value must stand in a relation to another field's: an end date after the start, a maximum no less than the
/// minimum, a new password different from the old one.
/// </summary>
/// <remarks>Passes when either field is empty, so whether they may be is for <see cref="RequiredRule"/> to say. Works with numbers, dates, times and text.</remarks>
public sealed class CompareRule : ValidationRule
{
    /// <summary>Defines the <see cref="Other"/> property.</summary>
    public static readonly StyledProperty<string?> OtherProperty = AvaloniaProperty.Register<CompareRule, string?>(nameof(Other));

    /// <summary>Defines the <see cref="Operator"/> property.</summary>
    public static readonly StyledProperty<ComparisonOperator> OperatorProperty =
        AvaloniaProperty.Register<CompareRule, ComparisonOperator>(nameof(Operator), ComparisonOperator.Greater);

    /// <summary>The name of the field to compare against.</summary>
    public string? Other { get => GetValue(OtherProperty); set => SetValue(OtherProperty, value); }

    /// <summary>The relation this field must have to the other: <see cref="ComparisonOperator.Greater"/> means this field is greater than the other.</summary>
    public ComparisonOperator Operator { get => GetValue(OperatorProperty); set => SetValue(OperatorProperty, value); }

    /// <inheritdoc />
    public override IEnumerable<Control> GetDependencies(Control from) =>
        Other is { } name && Validation.FindField(from, name) is { } other ? [other] : [];

    /// <inheritdoc />
    protected override bool IsValid(ValidationContext context)
    {
        if (Other is not { } name || context.FindField(name) is not { } other)
        {
            return true;
        }

        var theirs = Validation.ReadFieldValue(other);

        if (IsEmpty(context.Value) || IsEmpty(theirs))
        {
            return true;
        }

        if (Operator is ComparisonOperator.Equal or ComparisonOperator.NotEqual)
        {
            var equal = Compare(context.Value, theirs) is { } order ? order == 0 : RequiredIfRule.SameValue(context.Value, theirs);
            return equal == (Operator == ComparisonOperator.Equal);
        }

        return Compare(context.Value, theirs) is not { } result || Operator switch
        {
            ComparisonOperator.Greater => result > 0,
            ComparisonOperator.GreaterOrEqual => result >= 0,
            ComparisonOperator.Less => result < 0,
            _ => result <= 0,
        };
    }

    /// <inheritdoc />
    protected override string DefaultMessage(ValidationContext context)
    {
        var other = Other is { } name && context.FindField(name) is { } control ? Validation.DisplayName(control) : Other;
        var temporal = context.Value is DateTime or DateTimeOffset or DateOnly or TimeOnly;

        return Operator switch
        {
            ComparisonOperator.Equal => $"{{0}} must match {other}.",
            ComparisonOperator.NotEqual => $"{{0}} must be different from {other}.",
            ComparisonOperator.Greater => temporal ? $"{{0}} must be after {other}." : $"{{0}} must be greater than {other}.",
            ComparisonOperator.GreaterOrEqual => temporal ? $"{{0}} must not be before {other}." : $"{{0}} must be at least {other}.",
            ComparisonOperator.Less => temporal ? $"{{0}} must be before {other}." : $"{{0}} must be less than {other}.",
            _ => temporal ? $"{{0}} must not be after {other}." : $"{{0}} must be at most {other}.",
        };
    }

    // Null when the two cannot be ordered, so that a mismatch of types is not reported as a failure.
    internal static int? Compare(object? left, object? right)
    {
        switch (left, right)
        {
            case (DateTimeOffset a, DateTime b): return a.CompareTo(new DateTimeOffset(b));
            case (DateTime a, DateTimeOffset b): return new DateTimeOffset(a).CompareTo(b);
            case (string a, string b): return string.Compare(a, b, StringComparison.CurrentCulture);
            case (IConvertible and not string and not DateTime, IConvertible and not string and not DateTime):
                try { return Convert.ToDouble(left, CultureInfo.InvariantCulture).CompareTo(Convert.ToDouble(right, CultureInfo.InvariantCulture)); }
                catch (Exception e) when (e is FormatException or InvalidCastException or OverflowException) { return null; }
        }

        return left is IComparable comparable && left.GetType() == right?.GetType() ? comparable.CompareTo(right) : null;
    }
}
