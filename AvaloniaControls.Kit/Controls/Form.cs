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

    private readonly List<FieldValidator> _fields = [];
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

    /// <summary>Clears every message and forgets that anything was touched, changed or submitted.</summary>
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

    internal void OnFieldValueChanged(FieldValidator field)
    {
        IsDirty = true;

        // A field that refers to another (a confirmation to its password) has to be re-checked when
        // the other one changes, or it keeps a message that is no longer true.
        foreach (var other in _fields.Where(f => !ReferenceEquals(f, field) && f.Error is not null))
        {
            if (Validation.Validation.GetRules(other.Control).OfType<MatchesRule>().Any())
            {
                other.Run(immediate: true);
            }
        }
    }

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

    /// <summary>The form to summarise. Defaults to the one this summary sits in.</summary>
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
