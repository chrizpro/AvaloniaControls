using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using AvaloniaControls.Kit.Controls;

namespace AvaloniaControls.Kit.Validation;

/// <summary>When a field checks itself.</summary>
/// <remarks>Chooses when a field checks itself: eagerly, on every change, on commit, or only when asked.</remarks>
public enum ValidationMode
{
    /// <summary>
    /// Quiet while the first value is being entered, checked when it is committed (the field loses
    /// focus, or a choice is made), then re-checked on every change until it is valid again. The
    /// default, and the one that neither scolds half-typed input nor leaves a fixed error on screen.
    /// </summary>
    Eager,

    /// <summary>Checked on every change, from the first keystroke.</summary>
    Aggressive,

    /// <summary>Checked only when a value is committed: on losing focus, or when a choice is made.</summary>
    Lazy,

    /// <summary>Checked only when the form is submitted, or <c>Validate</c> is called.</summary>
    Passive,
}

/// <summary>A message about one field, as a <see cref="Form"/> lists it.</summary>
/// <param name="Field">The field's name.</param>
/// <param name="Message">What is wrong.</param>
/// <param name="Control">The control, to focus.</param>
public sealed record ValidationError(string Field, string Message, Control Control);

/// <summary>
/// Validation for any form control, as attached properties: rules, when they run, and where the
/// message goes.
/// </summary>
/// <remarks>
/// <para>
/// A field is anything with rules attached. Its value is read from the property that control is
/// for — <c>Text</c> on a text field, <c>SelectedItem</c> on a dropdown, <c>IsChecked</c> on a check
/// box, <c>Value</c> on a slider — or from <see cref="ValuePropertyProperty"/> when that is set.
/// </para>
/// <para>
/// A failed rule's message goes where the control already shows errors: <c>ErrorText</c> on the
/// controls that have one, set beneath any value you set yourself, so a server error you assign
/// still wins. Every field also gets the <c>invalid</c> class and a readable <c>Validation.Error</c>,
/// for a control that has nowhere of its own to show a message — pair it with a
/// <see cref="ValidationMessage"/>.
/// </para>
/// </remarks>
public static class Validation
{
    /// <summary>Defines the Validation.Rules attached property.</summary>
    public static readonly AttachedProperty<ValidationRuleCollection?> RulesProperty =
        AvaloniaProperty.RegisterAttached<Control, Control, ValidationRuleCollection?>("Rules");

    /// <summary>Defines the Validation.Rule attached property: rules in short form.</summary>
    public static readonly AttachedProperty<string?> RuleProperty =
        AvaloniaProperty.RegisterAttached<Control, Control, string?>("Rule");

    /// <summary>Defines the Validation.Mode attached property. Inherited, so set it once on a form.</summary>
    public static readonly AttachedProperty<ValidationMode> ModeProperty =
        AvaloniaProperty.RegisterAttached<Control, Control, ValidationMode>("Mode", ValidationMode.Eager, inherits: true);

    /// <summary>Defines the Validation.Name attached property: the field's name in messages.</summary>
    public static readonly AttachedProperty<string?> NameProperty =
        AvaloniaProperty.RegisterAttached<Control, Control, string?>("Name");

    /// <summary>Defines the Validation.ValueProperty attached property: which property holds the value, when the default guess is wrong.</summary>
    public static readonly AttachedProperty<AvaloniaProperty?> ValuePropertyProperty =
        AvaloniaProperty.RegisterAttached<Control, Control, AvaloniaProperty?>("ValueProperty");

    /// <summary>Defines the Validation.Error attached property: the current message, or null.</summary>
    public static readonly AttachedProperty<string?> ErrorProperty =
        AvaloniaProperty.RegisterAttached<Control, Control, string?>("Error");

    /// <summary>Defines the Validation.IsValidating attached property: true while an asynchronous rule is waiting.</summary>
    public static readonly AttachedProperty<bool> IsValidatingProperty =
        AvaloniaProperty.RegisterAttached<Control, Control, bool>("IsValidating");

    /// <summary>Defines the Validation.IsTouched attached property: true once the field has had focus and lost it.</summary>
    public static readonly AttachedProperty<bool> IsTouchedProperty =
        AvaloniaProperty.RegisterAttached<Control, Control, bool>("IsTouched");

    /// <summary>Defines the Validation.IsDirty attached property: true once the value has changed.</summary>
    public static readonly AttachedProperty<bool> IsDirtyProperty =
        AvaloniaProperty.RegisterAttached<Control, Control, bool>("IsDirty");

    /// <summary>Defines the Validation.IsValid attached property: whether the field passes its synchronous rules right now, shown or not.</summary>
    public static readonly AttachedProperty<bool> IsValidProperty =
        AvaloniaProperty.RegisterAttached<Control, Control, bool>("IsValid", true);

    /// <summary>Defines the Validation.DependsOn attached property: other fields this field's rules read.</summary>
    public static readonly AttachedProperty<string?> DependsOnProperty =
        AvaloniaProperty.RegisterAttached<Control, Control, string?>("DependsOn");

    private static readonly AttachedProperty<FieldValidator?> ValidatorProperty =
        AvaloniaProperty.RegisterAttached<Control, Control, FieldValidator?>("Validator");

    static Validation()
    {
        RulesProperty.Changed.AddClassHandler<Control>((control, _) => Ensure(control));
        RuleProperty.Changed.AddClassHandler<Control>((control, e) =>
        {
            var rules = GetRules(control);
            rules.Clear();
            rules.AddRange(ValidationRuleCollection.Parse(e.GetNewValue<string?>()));
        });
    }

    /// <summary>The field's rules, created on first use.</summary>
    public static ValidationRuleCollection GetRules(Control control)
    {
        if (control.GetValue(RulesProperty) is not { } rules)
        {
            rules = [];
            control.SetValue(RulesProperty, rules);
        }

        return rules;
    }

    /// <summary>Replaces the field's rules.</summary>
    public static void SetRules(Control control, ValidationRuleCollection? value) => control.SetValue(RulesProperty, value);

    /// <summary>Gets rules in short form.</summary>
    public static string? GetRule(Control control) => control.GetValue(RuleProperty);

    /// <summary>Sets rules in short form: <c>required|email|min:8</c>.</summary>
    public static void SetRule(Control control, string? value) => control.SetValue(RuleProperty, value);

    /// <summary>Gets when the field checks itself.</summary>
    public static ValidationMode GetMode(Control control) => control.GetValue(ModeProperty);

    /// <summary>Sets when the field, or every field inside this control, checks itself.</summary>
    public static void SetMode(Control control, ValidationMode value) => control.SetValue(ModeProperty, value);

    /// <summary>Gets the field's name in messages.</summary>
    public static string? GetName(Control control) => control.GetValue(NameProperty);

    /// <summary>Sets the field's name in messages. Without it, the control's <c>Label</c> is used.</summary>
    public static void SetName(Control control, string? value) => control.SetValue(NameProperty, value);

    /// <summary>Gets the property validated.</summary>
    public static AvaloniaProperty? GetValueProperty(Control control) => control.GetValue(ValuePropertyProperty);

    /// <summary>Sets the property validated, for a control the default guess does not know.</summary>
    public static void SetValueProperty(Control control, AvaloniaProperty? value) => control.SetValue(ValuePropertyProperty, value);

    /// <summary>The field's current message, or null when it is valid or has not been checked.</summary>
    public static string? GetError(Control control) => control.GetValue(ErrorProperty);

    /// <summary>Whether an asynchronous rule on the field is still waiting.</summary>
    public static bool GetIsValidating(Control control) => control.GetValue(IsValidatingProperty);

    /// <summary>Whether the field has had focus and lost it.</summary>
    public static bool GetIsTouched(Control control) => control.GetValue(IsTouchedProperty);

    /// <summary>Whether the field's value has changed.</summary>
    public static bool GetIsDirty(Control control) => control.GetValue(IsDirtyProperty);

    /// <summary>
    /// Whether the field passes its synchronous rules right now, without having shown anything. False for a required field
    /// that is still empty, while <see cref="GetError"/> is still null: use it to enable a Submit button.
    /// </summary>
    public static bool GetIsValid(Control control) => control.GetValue(IsValidProperty);

    /// <summary>Gets the other fields this field's rules read.</summary>
    public static string? GetDependsOn(Control control) => control.GetValue(DependsOnProperty);

    /// <summary>
    /// Names the other fields that a rule written as a function reads, separated by commas, so this field is checked again
    /// when one of them changes. The built-in rules that name another field need no help.
    /// </summary>
    public static void SetDependsOn(Control control, string? value) => control.SetValue(DependsOnProperty, value);

    /// <summary>
    /// Finds another field by name: in the same <see cref="Form"/>, matching its <c>Name</c>, <see cref="NameProperty"/> or label
    /// without regard to case, or else any control of that <c>Name</c> in the same XAML name scope.
    /// </summary>
    public static Control? FindField(Control from, string name)
    {
        if (from.FindLogicalAncestorOfType<Form>() is { } form)
        {
            // A field the form knows, or any control in it by name: the one read may have no rules of its own.
            if (form.GetField(name) is { } field)
            {
                return field;
            }

            if (form.GetLogicalDescendants().OfType<Control>().FirstOrDefault(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase)) is { } named)
            {
                return named;
            }
        }

        for (var element = (StyledElement?)from; element is not null; element = element.Parent)
        {
            if (NameScope.GetNameScope(element)?.Find<Control>(name) is { } found)
            {
                return found;
            }
        }

        return null;
    }

    /// <summary>The name a field goes by in messages: its <see cref="NameProperty"/>, its label, or its <c>Name</c>.</summary>
    public static string DisplayName(Control control) =>
        GetName(control)
        ?? (AvaloniaPropertyRegistry.Instance.FindRegistered(control, "Label") is { } label ? control.GetValue(label) as string : null)
        ?? (string.IsNullOrEmpty(control.Name) ? null : control.Name)
        ?? "This field";

    /// <summary>Adds rules to a field from code.</summary>
    public static T AddRules<T>(T control, params ValidationRule[] rules) where T : Control
    {
        GetRules(control).AddRange(rules);
        return control;
    }

    /// <summary>Checks a field's rules now, whatever its mode, and shows the result. Asynchronous rules are started but not awaited.</summary>
    /// <returns>Whether the synchronous rules pass.</returns>
    public static bool Validate(Control control) => Ensure(control)?.Run(immediate: true) ?? true;

    /// <summary>Checks a field's rules now, waiting for any asynchronous ones, and shows the result.</summary>
    public static Task<bool> ValidateAsync(Control control) => Ensure(control)?.RunAsync() ?? Task.FromResult(true);

    /// <summary>Clears a field's message and forgets that it was touched or changed. Its current value becomes the one it is compared with from now on.</summary>
    public static void Reset(Control control) => control.GetValue(ValidatorProperty)?.Reset();

    /// <summary>The value a field is judged on.</summary>
    public static object? ReadValue(Control control) =>
        ResolveValueProperty(control) is { } property ? control.GetValue(property) : null;

    /// <summary>Which property holds a control's value: the override if set, otherwise the one its type is for.</summary>
    public static AvaloniaProperty? ResolveValueProperty(Control control) => GetValueProperty(control) ?? control switch
    {
        Autocomplete => Autocomplete.SelectedItemProperty,
        TreeSelect => TreeSelect.SelectedKeyProperty,
        Controls.Slider { IsRange: true } => Controls.Slider.RangeProperty,
        DateRangeField => DateRangeField.ValueProperty,
        TimeRangeField => TimeRangeField.ValueProperty,
        DateTimeRangeField => DateTimeRangeField.ValueProperty,
        NumericField => NumericField.ValueProperty,
        RichTextEditor => RichTextEditor.TextProperty,
        TextBox => TextBox.TextProperty,
        FileUpload => null,
        PickList => PickList.TargetItemsProperty,
        DateTimeField => DateTimeField.SelectedDateProperty,
        TimeField => TimeField.SelectedTimeProperty,
        ColorField => ColorField.ColorProperty,
        Rating => Rating.ValueProperty,
        ToggleButton => ToggleButton.IsCheckedProperty,
        RangeBase => RangeBase.ValueProperty,
        SelectingItemsControl => SelectingItemsControl.SelectedItemProperty,
        _ => null,
    };

    internal static object? ReadFieldValue(Control control) =>
        GetValueProperty(control) is not null ? ReadValue(control) : control switch
        {
            FileUpload upload => upload.Files,
            DateRangeField { Value.Start: null, Value.End: null } => null,
            TimeRangeField { Value.Start: null, Value.End: null } => null,
            DateTimeRangeField { Value.Start: null, Value.End: null } => null,
            Autocomplete { IsMultiple: true } select => select.SelectedItems,
            TreeSelect { SelectionMode: not HierarchySelectionMode.Single } tree => tree.Model.SelectedKeys,
            _ => ReadValue(control),
        };

    internal static FieldValidator? GetValidator(Control control) => control.GetValue(ValidatorProperty);

    private static FieldValidator? Ensure(Control control)
    {
        if (control.GetValue(RulesProperty) is null)
        {
            return null;
        }

        if (control.GetValue(ValidatorProperty) is not { } validator)
        {
            validator = new FieldValidator(control);
            control.SetValue(ValidatorProperty, validator);
        }

        return validator;
    }
}

/// <summary>Watches one field: its value, its focus, and the rules on it.</summary>
internal sealed class FieldValidator
{
    private readonly Control _control;
    private readonly AvaloniaProperty? _errorText;
    private IDisposable? _errorOverride;

    // The message the rules want shown, and the one placed as a current value when a binding to a
    // null view-model value (which outranks the style-priority message) would otherwise hide it.
    private string? _applied;
    private string? _reasserted;
    private readonly HashSet<Control> _dependencies = [];
    private CancellationTokenSource? _pending;
    private Form? _form;

    // What the field held when it joined its form, or was last reset: what "changed" is measured against.
    private object? _baseline;
    private object? _baselineValue;
    private bool _hasBaseline;

    // A message the application put on the field, such as one from a server. It stays until the value changes.
    private string? _server;

    public FieldValidator(Control control)
    {
        _control = control;

        // Write into the control's own error slot when it has one, so the message appears where that
        // control already shows errors.
        _errorText = AvaloniaPropertyRegistry.Instance.FindRegistered(control, "ErrorText") is { PropertyType: var type } property && type == typeof(string)
            ? property
            : null;

        control.PropertyChanged += OnPropertyChanged;
        control.AddHandler(InputElement.LostFocusEvent, OnLostFocus, RoutingStrategies.Bubble, handledEventsToo: true);
        control.AttachedToLogicalTree += (_, _) => Join();
        control.DetachedFromLogicalTree += (_, _) => Leave();

        // These two edit their collections in place, so the property that holds the value never
        // changes; their own notifications are the signal that the value did.
        if (control is FileUpload upload)
        {
            upload.Files.CollectionChanged += (_, _) => OnValueChanged();
        }
        else if (control is PickList pickList)
        {
            pickList.Moved += (_, _) => OnValueChanged();
        }
        else if (control is Autocomplete select)
        {
            select.SelectedItems.CollectionChanged += (_, _) => { if (select.IsMultiple) OnValueChanged(); };
        }
        else if (control is TreeSelect tree)
        {
            tree.SelectionChanged += (_, _) => OnValueChanged();
        }

        if (((ILogical)control).IsAttachedToLogicalTree)
        {
            Join();
        }
    }

    public Control Control => _control;

    public string? Error => Validation.GetError(_control);

    public string FieldName => Validation.DisplayName(_control);

    // The message the synchronous rules have for the value as it is now, whether or not it is shown.
    public string? SilentError { get; private set; }

    public bool Run(bool immediate, bool startAsync = true)
    {
        var result = RunCore(immediate, startAsync);
        Refresh();
        return result;
    }

    private bool RunCore(bool immediate, bool startAsync)
    {
        _pending?.Cancel();

        var context = new ValidationContext(Validation.ReadFieldValue(_control), _control, FieldName);
        var rules = Validation.GetRules(_control).ToList();
        WatchDependencies();

        foreach (var rule in rules.Where(r => r is not AsyncValidationRule))
        {
            if (rule.Check(context) is { } message)
            {
                Show(message);
                return false;
            }
        }

        var asyncRules = rules.OfType<AsyncValidationRule>().ToList();
        Show(_server);

        if (_server is not null)
        {
            return false;
        }

        if (startAsync && asyncRules.Count > 0)
        {
            _ = RunAsyncRules(context, asyncRules, debounce: !immediate);
        }

        return true;
    }

    // Checks the synchronous rules without showing anything, so a form can know whether it is valid before
    // any field has been left.
    public void Refresh()
    {
        var context = new ValidationContext(Validation.ReadFieldValue(_control), _control, FieldName);
        SilentError = Validation.GetRules(_control).Where(r => r is not AsyncValidationRule).Select(r => r.Check(context)).FirstOrDefault(m => m is not null);
        _control.SetValue(Validation.IsValidProperty, SilentError is null && Error is null);
        WatchDependencies();
        _form?.OnFieldValidityChanged();
    }

    public bool DependsOn(Control other) => GetDependencies().Contains(other);

    public IEnumerable<Control> GetDependencies()
    {
        foreach (var rule in Validation.GetRules(_control).ToList())
        {
            foreach (var other in rule.GetDependencies(_control))
            {
                yield return other;
            }
        }

        foreach (var name in (Validation.GetDependsOn(_control) ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (Validation.FindField(_control, name) is { } other)
            {
                yield return other;
            }
        }
    }

    // A field this one reads has changed. Say so only if this one is already saying something, or the form
    // has been submitted; otherwise just keep its validity up to date.
    public void OnDependencyChanged()
    {
        if (Error is not null || _form?.HasSubmitted == true)
        {
            Run(immediate: true);
        }
        else
        {
            Refresh();
        }
    }

    public void SetServerError(string? message)
    {
        _server = string.IsNullOrEmpty(message) ? null : message;
        Show(_server);
        Refresh();
    }

    public bool HasServerError => _server is not null;

    // The value as a form reports it: collections that are edited in place are copied, so that a later edit
    // is a difference from this and not the same object.
    private static object? Snapshot(object? value) =>
        value is string || value is not System.Collections.IEnumerable sequence ? value : sequence.Cast<object?>().ToList();

    private static bool SameValue(object? left, object? right) =>
        left is not string && right is not string && left is System.Collections.IEnumerable a && right is System.Collections.IEnumerable b
            ? a.Cast<object?>().SequenceEqual(b.Cast<object?>())
            : Equals(left, right);

    // Takes the value as it is now as the one a field is compared with.
    private void Rebaseline()
    {
        _baseline = Snapshot(Validation.ReadFieldValue(_control));
        _baselineValue = Validation.ReadValue(_control);
        _hasBaseline = true;
    }

    // Puts the value back as it was at the baseline. Only a value held in a property can be put back; a
    // collection that is edited in place (files, a pick list) is left as it is.
    public void Restore()
    {
        if (_hasBaseline && Validation.ResolveValueProperty(_control) is { } property &&
            _baselineValue is not (System.Collections.IEnumerable and not string))
        {
            _control.SetCurrentValue(property, _baselineValue);
        }

        Reset();
    }

    // Sets the value, and makes it the baseline: the way a form is filled from a loaded record.
    public void SetValueAsBaseline(object? value)
    {
        if (Validation.ResolveValueProperty(_control) is { } property)
        {
            _control.SetCurrentValue(property, value);
        }

        Reset();
    }

    public async Task<bool> RunAsync()
    {
        // The synchronous rules only: the asynchronous ones are started below, once, and awaited.
        if (!Run(immediate: true, startAsync: false))
        {
            return false;
        }

        var context = new ValidationContext(Validation.ReadFieldValue(_control), _control, FieldName);
        var asyncRules = Validation.GetRules(_control).OfType<AsyncValidationRule>().ToList();
        return asyncRules.Count == 0 || await RunAsyncRules(context, asyncRules, debounce: false);
    }

    public void Reset()
    {
        _pending?.Cancel();
        _server = null;
        Rebaseline();
        _control.SetValue(Validation.IsTouchedProperty, false);
        _control.SetValue(Validation.IsDirtyProperty, false);
        _control.SetValue(Validation.IsValidatingProperty, false);
        Show(null);
        Refresh();
    }

    private async Task<bool> RunAsyncRules(ValidationContext context, List<AsyncValidationRule> rules, bool debounce)
    {
        _pending?.Cancel();
        var cancellation = new CancellationTokenSource();
        _pending = cancellation;
        _control.SetValue(Validation.IsValidatingProperty, true);

        try
        {
            foreach (var rule in rules)
            {
                if (debounce && rule.Debounce > TimeSpan.Zero)
                {
                    await Task.Delay(rule.Debounce, cancellation.Token);
                }

                if (await rule.CheckAsync(context, cancellation.Token) is { } message)
                {
                    if (!cancellation.IsCancellationRequested)
                    {
                        Show(message);
                    }

                    return false;
                }
            }

            return !cancellation.IsCancellationRequested;
        }
        catch (OperationCanceledException)
        {
            return false;
        }
        finally
        {
            if (ReferenceEquals(_pending, cancellation))
            {
                _control.SetValue(Validation.IsValidatingProperty, false);
            }
        }
    }

    // A field that reads another (a confirmation field, a date after another) has to hear about changes to it,
    // or it keeps a message that is no longer true. The other may have no rules and so never say anything itself.
    private void WatchDependencies()
    {
        foreach (var other in GetDependencies())
        {
            if (_dependencies.Add(other))
            {
                other.PropertyChanged += (_, e) =>
                {
                    if (e.Property == Validation.ResolveValueProperty(other))
                    {
                        OnDependencyChanged();
                    }
                };
            }
        }
    }

    private void OnPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == Validation.ResolveValueProperty(_control))
        {
            OnValueChanged();
        }
        else if (e.Property == _errorText && _applied is not null && string.IsNullOrEmpty(e.NewValue as string))
        {
            // The application's ErrorText just went empty — a view model clearing a server message —
            // while the rules still have something to say.
            Reassert();
        }
    }

    // A message the application sets wins over the rules'. An *empty* one does not: a binding to a
    // property that is usually null would otherwise hide every rule message on the field. The rule
    // message is then written as a current value, which the binding replaces the next time it has
    // something to say.
    private void Reassert()
    {
        if (_errorText is null || _applied is null || !string.IsNullOrEmpty(_control.GetValue(_errorText) as string))
        {
            return;
        }

        _control.SetCurrentValue(_errorText, _applied);
        _reasserted = _applied;
    }

    private void Release()
    {
        // Only take back what this validator put there: if the application's own message has
        // replaced it since, that message is not ours to clear.
        if (_errorText is not null && _reasserted is not null && _control.GetValue(_errorText) as string == _reasserted)
        {
            _control.SetCurrentValue(_errorText, null);
        }

        _reasserted = null;
    }

    private void OnValueChanged()
    {
        _control.SetValue(Validation.IsDirtyProperty, !_hasBaseline || !SameValue(_baseline, Validation.ReadFieldValue(_control)));

        // A message from the server was about the old value.
        if (_server is not null)
        {
            _server = null;
            Show(null);
        }

        // A choice — a selection, a checked box, a slider let go — is committed as it is made; text
        // is committed when the field is left.
        var committed = _control is not (TextBox or RichTextEditor);
        var hasError = Error is not null;
        var submitted = _form?.HasSubmitted == true;

        var run = Validation.GetMode(_control) switch
        {
            ValidationMode.Aggressive => true,
            ValidationMode.Eager => hasError || committed || submitted,
            ValidationMode.Lazy => committed || submitted && hasError,
            _ => false,
        };

        if (run)
        {
            Run(immediate: false);
        }
        else
        {
            Refresh();
        }

        _form?.OnFieldValueChanged(this);
    }

    private void OnLostFocus(object? sender, RoutedEventArgs e)
    {
        // Focus moving between parts of one control (a date picker's wheels) is not leaving it.
        if (_control.IsKeyboardFocusWithin)
        {
            return;
        }

        _control.SetValue(Validation.IsTouchedProperty, true);

        // Tabbing through an untouched empty field is not a mistake yet; leaving one that was
        // changed, or that already shows an error, is the moment to check it.
        if (Validation.GetMode(_control) != ValidationMode.Passive && (Validation.GetIsDirty(_control) || Error is not null))
        {
            Run(immediate: false);
        }
    }

    private void Show(string? message)
    {
        if (Error == message)
        {
            return;
        }

        _control.SetValue(Validation.ErrorProperty, message);
        _control.Classes.Set("invalid", message is not null);

        _errorOverride?.Dispose();
        _errorOverride = null;
        _applied = message;

        if (_errorText is not null)
        {
            if (message is not null)
            {
                _errorOverride = _control.SetValue(_errorText, message, BindingPriority.Style);
                Reassert();
            }
            else
            {
                Release();
            }
        }
        else
        {
            DataValidationErrors.SetErrors(_control, message is null ? null : [message]);
        }

        _form?.OnFieldErrorChanged(this);
    }

    private void Join()
    {
        Leave();
        _form = _control.FindLogicalAncestorOfType<Form>();

        if (!_hasBaseline)
        {
            Rebaseline();
        }

        _form?.Register(this);
        Refresh();
    }

    private void Leave()
    {
        _form?.Unregister(this);
        _form = null;
    }
}
