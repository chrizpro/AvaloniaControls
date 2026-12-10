using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using AvaloniaControls.Kit.Validation;

namespace AvaloniaControls.Kit.Controls;

/// <summary>
/// Groups the fields inside it so they can be checked, submitted and reset together, and keeps
/// the list of what is wrong.
/// </summary>
/// <remarks>
/// A field joins the form it sits in by having <c>Validation.Rules</c>; there is nothing to register.
/// <see cref="SubmitCommand"/> checks every field, waits for asynchronous rules, and then either runs
/// <see cref="Command"/> or moves focus to the first field with a problem.
/// </remarks>
[PseudoClasses(":has-errors", ":submitted", ":validating")]
public class Form : ContentControl
{
    /// <summary>Defines the <see cref="Command"/> property.</summary>
    public static readonly StyledProperty<ICommand?> CommandProperty =
        AvaloniaProperty.Register<Form, ICommand?>(nameof(Command));

    /// <summary>Defines the <see cref="CommandParameter"/> property.</summary>
    public static readonly StyledProperty<object?> CommandParameterProperty =
        AvaloniaProperty.Register<Form, object?>(nameof(CommandParameter));

    /// <summary>Defines the <see cref="FocusFirstInvalid"/> property.</summary>
    public static readonly StyledProperty<bool> FocusFirstInvalidProperty =
        AvaloniaProperty.Register<Form, bool>(nameof(FocusFirstInvalid), true);

    /// <summary>Defines the <see cref="HasErrors"/> property.</summary>
    public static readonly DirectProperty<Form, bool> HasErrorsProperty =
        AvaloniaProperty.RegisterDirect<Form, bool>(nameof(HasErrors), o => o.HasErrors);

    /// <summary>Defines the <see cref="ErrorCount"/> property.</summary>
    public static readonly DirectProperty<Form, int> ErrorCountProperty =
        AvaloniaProperty.RegisterDirect<Form, int>(nameof(ErrorCount), o => o.ErrorCount);

    /// <summary>Defines the <see cref="HasSubmitted"/> property.</summary>
    public static readonly DirectProperty<Form, bool> HasSubmittedProperty =
        AvaloniaProperty.RegisterDirect<Form, bool>(nameof(HasSubmitted), o => o.HasSubmitted);

    /// <summary>Defines the <see cref="IsDirty"/> property.</summary>
    public static readonly DirectProperty<Form, bool> IsDirtyProperty =
        AvaloniaProperty.RegisterDirect<Form, bool>(nameof(IsDirty), o => o.IsDirty);

    /// <summary>Defines the <see cref="IsSubmitting"/> property.</summary>
    public static readonly DirectProperty<Form, bool> IsSubmittingProperty =
        AvaloniaProperty.RegisterDirect<Form, bool>(nameof(IsSubmitting), o => o.IsSubmitting);

    /// <summary>Defines the <see cref="IsValid"/> property.</summary>
    public static readonly DirectProperty<Form, bool> IsValidProperty =
        AvaloniaProperty.RegisterDirect<Form, bool>(nameof(IsValid), o => o.IsValid);

    /// <summary>Defines the <see cref="Problems"/> property.</summary>
    public static readonly DirectProperty<Form, IReadOnlyList<ValidationError>> ProblemsProperty =
        AvaloniaProperty.RegisterDirect<Form, IReadOnlyList<ValidationError>>(nameof(Problems), o => o.Problems);

    private readonly List<FieldValidator> _fields = [];
    private bool _isValid = true;
    private IReadOnlyList<ValidationError> _problems = [];
    private bool _hasErrors;
    private int _errorCount;
    private bool _hasSubmitted;
    private bool _isDirty;
    private bool _isSubmitting;

    /// <summary>Creates a <see cref="Form"/>.</summary>
    public Form()
    {
        SubmitCommand = new SubmitAction(this);
        ResetCommand = new DelegateCommand(Reset);
    }

    /// <summary>Raised when a submit finds every field valid, before <see cref="Command"/> runs.</summary>
    public event EventHandler? Submitted;

    /// <summary>Raised when a submit finds problems.</summary>
    public event EventHandler<IReadOnlyList<ValidationError>>? SubmitFailed;

    /// <summary>What is wrong, in the order the fields appear.</summary>
    public ObservableCollection<ValidationError> Errors { get; } = [];

    /// <summary>Checks everything and, if it passes, runs <see cref="Command"/>. Bind the submit button to it.</summary>
    public ICommand SubmitCommand { get; }

    /// <summary>Clears every message and forgets what was touched. Bind a cancel or clear button to it.</summary>
    public ICommand ResetCommand { get; }

    /// <summary>Run with <see cref="CommandParameter"/> when a submit finds every field valid.</summary>
    public ICommand? Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>Passed to <see cref="Command"/>.</summary>
    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    /// <summary>Whether a failed submit moves focus to the first field with a problem.</summary>
    public bool FocusFirstInvalid
    {
        get => GetValue(FocusFirstInvalidProperty);
        set => SetValue(FocusFirstInvalidProperty, value);
    }

    /// <summary>Whether any field shows a message.</summary>
    public bool HasErrors
    {
        get => _hasErrors;
        private set => SetAndRaise(HasErrorsProperty, ref _hasErrors, value);
    }

    /// <summary>How many fields show a message.</summary>
    public int ErrorCount
    {
        get => _errorCount;
        private set => SetAndRaise(ErrorCountProperty, ref _errorCount, value);
    }

    /// <summary>Whether a submit has been attempted. After one, every field re-checks as it changes.</summary>
    public bool HasSubmitted
    {
        get => _hasSubmitted;
        private set => SetAndRaise(HasSubmittedProperty, ref _hasSubmitted, value);
    }

    /// <summary>Whether any field's value has changed: the cue to ask before leaving.</summary>
    public bool IsDirty
    {
        get => _isDirty;
        private set => SetAndRaise(IsDirtyProperty, ref _isDirty, value);
    }

    /// <summary>Whether a submit is waiting on asynchronous rules.</summary>
    public bool IsSubmitting
    {
        get => _isSubmitting;
        private set => SetAndRaise(IsSubmittingProperty, ref _isSubmitting, value);
    }

    /// <summary>
    /// Whether every field passes its synchronous rules right now, whether or not any message is showing. Unlike
    /// <see cref="HasErrors"/>, it is false for a form whose required fields are still empty: bind a Submit button's
    /// <c>IsEnabled</c> to it. Asynchronous rules are not counted; a message from <see cref="SetError"/> is.
    /// </summary>
    public bool IsValid
    {
        get => _isValid;
        private set => SetAndRaise(IsValidProperty, ref _isValid, value);
    }

    /// <summary>
    /// Everything wrong right now, in the order the fields appear, including the problems no field is showing yet. <see cref="Errors"/>
    /// is only what is on screen.
    /// </summary>
    public IReadOnlyList<ValidationError> Problems
    {
        get => _problems;
        private set => SetAndRaise(ProblemsProperty, ref _problems, value);
    }

    /// <summary>The fields whose value differs from what it was when the form was loaded, or last <see cref="Reset()"/>.</summary>
    public IReadOnlyList<Control> DirtyFields => _fields.Where(f => Validation.Validation.GetIsDirty(f.Control)).Select(f => f.Control).ToList();

    /// <summary>The fields that have had focus and lost it.</summary>
    public IReadOnlyList<Control> TouchedFields => _fields.Where(f => Validation.Validation.GetIsTouched(f.Control)).Select(f => f.Control).ToList();

    /// <summary>The fields in this form, in the order they appear.</summary>
    public IReadOnlyList<Control> Fields => _fields.Select(entry => entry.Control).ToList();

    /// <summary>Checks every field's synchronous rules now and shows the results.</summary>
    /// <returns>Whether every field passes.</returns>
    public bool Validate()
    {
        var valid = true;

        foreach (var field in _fields.ToList())
        {
            valid &= field.Run(immediate: true);
        }

        return valid;
    }

    /// <summary>Checks every field, waiting for asynchronous rules, and shows the results.</summary>
    public async Task<bool> ValidateAsync()
    {
        var results = await Task.WhenAll(_fields.ToList().Select(field => field.RunAsync()));
        return results.All(valid => valid);
    }

    /// <summary>Checks every field and, if all pass, raises <see cref="Submitted"/> and runs <see cref="Command"/>.</summary>
    /// <returns>Whether the form was submitted.</returns>
    public async Task<bool> SubmitAsync()
    {
        if (IsSubmitting)
        {
            return false;
        }

        HasSubmitted = true;
        IsSubmitting = true;
        UpdatePseudoClasses();

        try
        {
            if (!await ValidateAsync())
            {
                if (FocusFirstInvalid && Errors.FirstOrDefault() is { } first)
                {
                    first.Control.Focus();
                    first.Control.BringIntoView();
                }

                SubmitFailed?.Invoke(this, Errors.ToList());
                return false;
            }

            Submitted?.Invoke(this, EventArgs.Empty);

            if (Command?.CanExecute(CommandParameter) == true)
            {
                Command.Execute(CommandParameter);
            }

            return true;
        }
        finally
        {
            IsSubmitting = false;
            UpdatePseudoClasses();
        }
    }

    /// <summary>
    /// Finds a field by name: its <c>Name</c>, its <c>Validation.Name</c> or its label, without regard to case.
    /// </summary>
    /// <returns>The control, or null when no field in this form has that name.</returns>
    public Control? GetField(string name)
    {
        var fields = _fields.Select(f => f.Control).ToList();

        return fields.FirstOrDefault(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase))
               ?? fields.FirstOrDefault(c => string.Equals(Validation.Validation.GetName(c), name, StringComparison.OrdinalIgnoreCase))
               ?? fields.FirstOrDefault(c => string.Equals(LabelOf(c), name, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>The value of the named field, or null when there is no such field.</summary>
    public object? GetValue(string name) => GetField(name) is { } field ? Validation.Validation.ReadFieldValue(field) : null;

    /// <summary>
    /// Every field value by name, for sending to a server. A field is keyed by its <c>Name</c>, or failing that its
    /// <c>Validation.Name</c> or label; a field with none of them is left out.
    /// </summary>
    /// <param name="dirtyOnly">Only the fields that changed, for an update that sends only what is different.</param>
    public IReadOnlyDictionary<string, object?> GetValues(bool dirtyOnly = false)
    {
        var values = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

        foreach (var field in _fields.Select(f => f.Control))
        {
            var key = field.Name is { Length: > 0 } name ? name : Validation.Validation.GetName(field) ?? LabelOf(field);

            if (key is not null && (!dirtyOnly || Validation.Validation.GetIsDirty(field)))
            {
                values[key] = Validation.Validation.ReadFieldValue(field);
            }
        }

        return values;
    }

    /// <summary>Sets the named field to a value, as if the user had. Nothing happens when there is no such field.</summary>
    /// <returns>Whether a field was found.</returns>
    public bool SetValue(string name, object? value)
    {
        if (GetField(name) is not { } field || Validation.Validation.ResolveValueProperty(field) is not { } property)
        {
            return false;
        }

        field.SetCurrentValue(property, value);
        return true;
    }

    /// <summary>Checks one field now, whatever its mode, and shows the result.</summary>
    /// <returns>Whether it passes; true when there is no such field.</returns>
    public bool Validate(string name) => GetField(name) is not { } field || Validation.Validation.Validate(field);

    /// <summary>Checks one field now, waiting for asynchronous rules, and shows the result.</summary>
    public Task<bool> ValidateAsync(string name) =>
        GetField(name) is { } field ? Validation.Validation.ValidateAsync(field) : Task.FromResult(true);

    /// <summary>
    /// Puts a message on the named field: the answer from a server that the name is taken, say. It shows where the field's
    /// own messages show, counts against <see cref="IsValid"/> and <see cref="SubmitAsync"/>, and goes away when the
    /// value of the field changes.
    /// </summary>
    /// <returns>Whether a field was found.</returns>
    public bool SetError(string name, string message)
    {
        if (GetField(name) is not { } field || Validation.Validation.GetValidator(field) is not { } validator)
        {
            return false;
        }

        validator.SetServerError(message);
        return true;
    }

    /// <summary>
    /// Puts a message on each named field, as <see cref="SetError"/> does, and moves focus to the first of them when
    /// <see cref="FocusFirstInvalid"/> is on. Names that match no field are skipped.
    /// </summary>
    /// <returns>How many fields were given a message.</returns>
    public int SetErrors(IEnumerable<KeyValuePair<string, string>> errors)
    {
        var applied = new List<Control>();

        foreach (var (name, message) in errors)
        {
            if (SetError(name, message) && GetField(name) is { } field)
            {
                applied.Add(field);
            }
        }

        if (FocusFirstInvalid && _fields.Select(f => f.Control).FirstOrDefault(applied.Contains) is { } first)
        {
            first.Focus();
            first.BringIntoView();
        }

        return applied.Count;
    }

    /// <summary>Takes away a message put on the field with <see cref="SetError"/>.</summary>
    public void ClearError(string name)
    {
        if (GetField(name) is { } field && Validation.Validation.GetValidator(field) is { } validator)
        {
            validator.SetServerError(null);
        }
    }

    /// <summary>Takes away every message put on a field with <see cref="SetError"/>.</summary>
    public void ClearErrors()
    {
        foreach (var field in _fields.ToList().Where(f => f.HasServerError))
        {
            field.SetServerError(null);
        }
    }

    /// <summary>
    /// Sets the named fields to these values and takes them as the new starting point: nothing is dirty, touched or
    /// submitted afterwards. The way to fill a form from a loaded record. Names that match no field are skipped.
    /// </summary>
    public void Reset(IReadOnlyDictionary<string, object?> values)
    {
        foreach (var (name, value) in values)
        {
            if (GetField(name) is { } field && Validation.Validation.GetValidator(field) is { } validator)
            {
                validator.SetValueAsBaseline(value);
            }
        }

        Reset();
    }

    /// <summary>
    /// Puts every field back to the value it had at the starting point and clears every message and flag: the Cancel
    /// button. The starting point is when the form loaded, or the last <see cref="Reset()"/>. A field that holds a list
    /// edited in place (files, a pick list) keeps its contents.
    /// </summary>
    public void Restore()
    {
        foreach (var field in _fields.ToList())
        {
            field.Restore();
        }

        HasSubmitted = false;
        IsDirty = false;
        Rebuild();
    }

    /// <summary>Puts the named fields back to their starting values, and clears their messages and flags.</summary>
    public void Restore(params string[] names)
    {
        foreach (var name in names)
        {
            if (GetField(name) is { } field && Validation.Validation.GetValidator(field) is { } validator)
            {
                validator.Restore();
            }
        }

        IsDirty = _fields.Any(f => Validation.Validation.GetIsDirty(f.Control));
        Rebuild();
    }

    /// <summary>Puts only the fields that changed back to their starting values.</summary>
    public void RestoreDirty()
    {
        foreach (var field in _fields.ToList().Where(f => Validation.Validation.GetIsDirty(f.Control)))
        {
            field.Restore();
        }

        IsDirty = false;
        Rebuild();
    }

    /// <summary>
    /// Clears every message and forgets that anything was touched, changed or submitted. The values stay, and become
    /// the starting point that <see cref="DirtyFields"/> and <see cref="Restore()"/> refer to: call it after loading data or saving.
    /// </summary>
    public void Reset()
    {
        foreach (var field in _fields.ToList())
        {
            field.Reset();
        }

        HasSubmitted = false;
        IsDirty = false;
        Rebuild();
    }

    internal void Register(FieldValidator field)
    {
        if (_fields.Contains(field))
        {
            return;
        }

        _fields.Add(field);
        _fields.Sort((a, b) => DocumentOrder(a.Control, b.Control));
        Rebuild();
    }

    internal void Unregister(FieldValidator field)
    {
        if (_fields.Remove(field))
        {
            Rebuild();
        }
    }

    internal void OnFieldErrorChanged(FieldValidator field) => Rebuild();

    internal void OnFieldValidityChanged() => RefreshValidity();

    internal void OnFieldValueChanged(FieldValidator field)
    {
        IsDirty = _fields.Any(f => Validation.Validation.GetIsDirty(f.Control));

        // A field that refers to another (a confirmation to its password, an end date to its start) has to be
        // re-checked when the other one changes, or it keeps a message that is no longer true.
        foreach (var other in _fields.Where(f => !ReferenceEquals(f, field) && f.DependsOn(field.Control)).ToList())
        {
            other.OnDependencyChanged();
        }
    }

    private void RefreshValidity()
    {
        var problems = new List<ValidationError>();

        foreach (var field in _fields)
        {
            if ((field.Error ?? field.SilentError) is { } message)
            {
                problems.Add(new ValidationError(field.FieldName, message, field.Control));
            }
        }

        Problems = problems;
        IsValid = problems.Count == 0;
    }

    private static string? LabelOf(Control control) =>
        AvaloniaPropertyRegistry.Instance.FindRegistered(control, "Label") is { } label ? control.GetValue(label) as string : null;

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Form);

    private void Rebuild()
    {
        Errors.Clear();

        foreach (var field in _fields)
        {
            if (field.Error is { } message)
            {
                Errors.Add(new ValidationError(field.FieldName, message, field.Control));
            }
        }

        ErrorCount = Errors.Count;
        HasErrors = Errors.Count > 0;
        RefreshValidity();
        UpdatePseudoClasses();
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":has-errors", HasErrors);
        PseudoClasses.Set(":submitted", HasSubmitted);
        PseudoClasses.Set(":validating", IsSubmitting);
    }

    // Fields register as they attach, which is not always top to bottom; sort them into the order
    // the logical tree has them, so "the first problem" is the one nearest the top.
    private static int DocumentOrder(Control a, Control b)
    {
        static List<int> Path(ILogical node)
        {
            var path = new List<int>();

            for (var current = node; current.LogicalParent is { } parent; current = parent)
            {
                var index = 0;

                while (index < parent.LogicalChildren.Count && !ReferenceEquals(parent.LogicalChildren[index], current))
                {
                    index++;
                }

                path.Insert(0, index);
            }

            return path;
        }

        var left = Path(a);
        var right = Path(b);

        for (var i = 0; i < Math.Min(left.Count, right.Count); i++)
        {
            if (left[i] != right[i])
            {
                return left[i].CompareTo(right[i]);
            }
        }

        return left.Count.CompareTo(right.Count);
    }

    private sealed class SubmitAction(Form form) : ICommand
    {
        public event EventHandler? CanExecuteChanged { add { } remove { } }

        public bool CanExecute(object? parameter) => true;

        public async void Execute(object? parameter) => await form.SubmitAsync();
    }
}

/// <summary>The list of a form's problems, each one a link to the field it is about.</summary>
/// <remarks>Shown once the form has been submitted, so it does not appear while the first field is still being typed.</remarks>
[PseudoClasses(":shown")]
public class ValidationSummary : TemplatedControl
{
    /// <summary>Defines the <see cref="Form"/> property.</summary>
    public static readonly StyledProperty<Form?> FormProperty =
        AvaloniaProperty.Register<ValidationSummary, Form?>(nameof(Form));

    /// <summary>Defines the <see cref="ShowBeforeSubmit"/> property.</summary>
    public static readonly StyledProperty<bool> ShowBeforeSubmitProperty =
        AvaloniaProperty.Register<ValidationSummary, bool>(nameof(ShowBeforeSubmit));

    /// <summary>Defines the <see cref="Title"/> property.</summary>
    public static readonly DirectProperty<ValidationSummary, string> TitleProperty =
        AvaloniaProperty.RegisterDirect<ValidationSummary, string>(nameof(Title), o => o.Title);

    /// <summary>Defines the <see cref="Errors"/> property.</summary>
    public static readonly DirectProperty<ValidationSummary, IReadOnlyList<ValidationError>> ErrorsProperty =
        AvaloniaProperty.RegisterDirect<ValidationSummary, IReadOnlyList<ValidationError>>(nameof(Errors), o => o.Errors);

    private Form? _watched;
    private string _title = string.Empty;
    private IReadOnlyList<ValidationError> _errors = [];

    /// <summary>Creates a <see cref="ValidationSummary"/>.</summary>
    public ValidationSummary() => AddHandler(Avalonia.Controls.Button.ClickEvent, OnLinkClick, RoutingStrategies.Bubble);

    /// <summary>The form to summarize. Defaults to the one this summary sits in.</summary>
    public Form? Form
    {
        get => GetValue(FormProperty);
        set => SetValue(FormProperty, value);
    }

    /// <summary>Shows problems as they appear rather than only after a submit.</summary>
    public bool ShowBeforeSubmit
    {
        get => GetValue(ShowBeforeSubmitProperty);
        set => SetValue(ShowBeforeSubmitProperty, value);
    }

    /// <summary>The heading: how many things need fixing.</summary>
    public string Title
    {
        get => _title;
        private set => SetAndRaise(TitleProperty, ref _title, value);
    }

    /// <summary>The problems listed.</summary>
    public IReadOnlyList<ValidationError> Errors
    {
        get => _errors;
        private set => SetAndRaise(ErrorsProperty, ref _errors, value);
    }

    /// <inheritdoc />
    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        Watch(Form ?? this.FindLogicalAncestorOfType<Form>());
    }

    /// <inheritdoc />
    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromLogicalTree(e);
        Watch(null);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == FormProperty && ((ILogical)this).IsAttachedToLogicalTree)
        {
            Watch(Form ?? this.FindLogicalAncestorOfType<Form>());
        }
        else if (change.Property == ShowBeforeSubmitProperty)
        {
            Sync();
        }
    }

    private void Watch(Form? form)
    {
        if (_watched is not null)
        {
            _watched.Errors.CollectionChanged -= OnErrorsChanged;
            _watched.PropertyChanged -= OnFormPropertyChanged;
        }

        _watched = form;

        if (_watched is not null)
        {
            _watched.Errors.CollectionChanged += OnErrorsChanged;
            _watched.PropertyChanged += OnFormPropertyChanged;
        }

        Sync();
    }

    private void OnErrorsChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) => Sync();

    private void OnFormPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == Form.HasSubmittedProperty)
        {
            Sync();
        }
    }

    private void Sync()
    {
        Errors = _watched?.Errors.ToList() ?? [];
        Title = Errors.Count == 1 ? "1 thing needs fixing" : $"{Errors.Count} things need fixing";
        PseudoClasses.Set(":shown", Errors.Count > 0 && (ShowBeforeSubmit || _watched?.HasSubmitted == true));
    }

    private void OnLinkClick(object? sender, RoutedEventArgs e)
    {
        if (e.Source is Control { DataContext: ValidationError error })
        {
            error.Control.Focus();
            error.Control.BringIntoView();
            e.Handled = true;
        }
    }
}

/// <summary>Shows one field's message, for a control with nowhere of its own to show it: a check box, a switch, a chip group.</summary>
[PseudoClasses(":shown")]
public class ValidationMessage : TemplatedControl
{
    /// <summary>Defines the <see cref="For"/> property.</summary>
    public static readonly StyledProperty<Control?> ForProperty =
        AvaloniaProperty.Register<ValidationMessage, Control?>(nameof(For));

    /// <summary>Defines the <see cref="Text"/> property.</summary>
    public static readonly DirectProperty<ValidationMessage, string?> TextProperty =
        AvaloniaProperty.RegisterDirect<ValidationMessage, string?>(nameof(Text), o => o.Text);

    private Control? _watched;
    private string? _text;

    /// <summary>The field whose message this shows. In XAML, <c>{Binding #Terms}</c>.</summary>
    public Control? For
    {
        get => GetValue(ForProperty);
        set => SetValue(ForProperty, value);
    }

    /// <summary>The message shown.</summary>
    public string? Text
    {
        get => _text;
        private set => SetAndRaise(TextProperty, ref _text, value);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == ForProperty)
        {
            if (_watched is not null) _watched.PropertyChanged -= OnFieldChanged;
            _watched = For;
            if (_watched is not null) _watched.PropertyChanged += OnFieldChanged;
            Sync();
        }
    }

    private void OnFieldChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == Validation.Validation.ErrorProperty)
        {
            Sync();
        }
    }

    private void Sync()
    {
        Text = _watched is null ? null : Validation.Validation.GetError(_watched);
        PseudoClasses.Set(":shown", Text is not null);
    }
}
