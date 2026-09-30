using System.ComponentModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A transient, non-blocking message with an optional action.</summary>
[TemplatePart("PART_ActionButton", typeof(Avalonia.Controls.Button))]
[PseudoClasses(":open", ":has-action")]
public class Snackbar : ContentControl
{
    /// <summary>Defines the <see cref="IsOpen"/> property.</summary>
    public static readonly StyledProperty<bool> IsOpenProperty = AvaloniaProperty.Register<Snackbar, bool>(nameof(IsOpen), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    /// <summary>Defines the <see cref="ActionText"/> property.</summary>
    public static readonly StyledProperty<string?> ActionTextProperty = AvaloniaProperty.Register<Snackbar, string?>(nameof(ActionText));
    /// <summary>Defines the <see cref="ActionCommand"/> property.</summary>
    public static readonly StyledProperty<System.Windows.Input.ICommand?> ActionCommandProperty = AvaloniaProperty.Register<Snackbar, System.Windows.Input.ICommand?>(nameof(ActionCommand));
    /// <summary>Defines the <see cref="ActionCommandParameter"/> property.</summary>
    public static readonly StyledProperty<object?> ActionCommandParameterProperty = AvaloniaProperty.Register<Snackbar, object?>(nameof(ActionCommandParameter));
    /// <summary>Defines the <see cref="DismissOnAction"/> property.</summary>
    public static readonly StyledProperty<bool> DismissOnActionProperty = AvaloniaProperty.Register<Snackbar, bool>(nameof(DismissOnAction), true);
    /// <summary>Defines the <see cref="ActionInvoked"/> event.</summary>
    public static readonly RoutedEvent<RoutedEventArgs> ActionInvokedEvent = RoutedEvent.Register<Snackbar, RoutedEventArgs>(nameof(ActionInvoked), RoutingStrategies.Bubble);

    private Avalonia.Controls.Button? _actionButton;
    private bool _knownOpen;
    private bool _changingOpen;

    /// <summary>Gets or sets whether the message is shown.</summary>
    public bool IsOpen { get => GetValue(IsOpenProperty); set => SetValue(IsOpenProperty, value); }
    /// <summary>Gets or sets the optional action caption.</summary>
    public string? ActionText { get => GetValue(ActionTextProperty); set => SetValue(ActionTextProperty, value); }
    /// <summary>Gets or sets the command run by the optional action.</summary>
    public System.Windows.Input.ICommand? ActionCommand { get => GetValue(ActionCommandProperty); set => SetValue(ActionCommandProperty, value); }
    /// <summary>Gets or sets the parameter passed to <see cref="ActionCommand"/>.</summary>
    public object? ActionCommandParameter { get => GetValue(ActionCommandParameterProperty); set => SetValue(ActionCommandParameterProperty, value); }
    /// <summary>Whether a successful action closes the snackbar.</summary>
    public bool DismissOnAction { get => GetValue(DismissOnActionProperty); set => SetValue(DismissOnActionProperty, value); }
    /// <summary>Raised after the optional action is invoked.</summary>
    public event EventHandler<RoutedEventArgs> ActionInvoked { add => AddHandler(ActionInvokedEvent, value); remove => RemoveHandler(ActionInvokedEvent, value); }
    /// <summary>Raised before opening. Set Cancel to keep the snackbar closed.</summary>
    public event EventHandler<CancelEventArgs>? Opening;
    /// <summary>Raised after opening.</summary>
    public event EventHandler? Opened;
    /// <summary>Raised before closing. Set Cancel to keep the snackbar open.</summary>
    public event EventHandler<CancelEventArgs>? Closing;
    /// <summary>Raised after closing.</summary>
    public event EventHandler? Closed;

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Snackbar);

    /// <summary>Creates a closed snackbar.</summary>
    public Snackbar() => UpdatePseudoClasses();

    /// <summary>Opens the snackbar, returning false when opening is canceled.</summary>
    public bool Open() { if (IsOpen) return true; SetCurrentValue(IsOpenProperty, true); return IsOpen; }

    /// <summary>Closes the snackbar, returning false when already closed or closing is canceled.</summary>
    public bool Close() { if (!IsOpen) return false; SetCurrentValue(IsOpenProperty, false); return !IsOpen; }

    /// <summary>Runs the optional action. Returns false when its command cannot execute.</summary>
    public bool InvokeAction()
    {
        var command = ActionCommand;
        var parameter = ActionCommandParameter;
        if (command is not null && !command.CanExecute(parameter)) return false;
        command?.Execute(parameter);
        OnActionInvoked();
        if (DismissOnAction) Close();
        return true;
    }

    /// <summary>Raises the action event. Override to add reusable action behavior.</summary>
    protected virtual void OnActionInvoked() => RaiseEvent(new RoutedEventArgs(ActionInvokedEvent));
    /// <summary>Raises <see cref="Opening"/>.</summary>
    protected virtual void OnOpening(CancelEventArgs e) => Opening?.Invoke(this, e);
    /// <summary>Raises <see cref="Opened"/>.</summary>
    protected virtual void OnOpened() => Opened?.Invoke(this, EventArgs.Empty);
    /// <summary>Raises <see cref="Closing"/>.</summary>
    protected virtual void OnClosing(CancelEventArgs e) => Closing?.Invoke(this, e);
    /// <summary>Raises <see cref="Closed"/>.</summary>
    protected virtual void OnClosed() => Closed?.Invoke(this, EventArgs.Empty);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_actionButton is not null) _actionButton.Click -= OnActionClick;
        base.OnApplyTemplate(e);
        _actionButton = e.NameScope.Find<Avalonia.Controls.Button>("PART_ActionButton");
        if (_actionButton is not null) _actionButton.Click += OnActionClick;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsOpenProperty || change.Property == ActionTextProperty) UpdatePseudoClasses();
        if (change.Property == IsOpenProperty) ApplyOpenState();
    }

    private void OnActionClick(object? sender, RoutedEventArgs e)
    {
        if (InvokeAction()) e.Handled = true;
    }

    private void ApplyOpenState()
    {
        if (_changingOpen || IsOpen == _knownOpen) return;
        var args = new CancelEventArgs();
        if (IsOpen) OnOpening(args); else OnClosing(args);
        if (args.Cancel)
        {
            _changingOpen = true;
            SetCurrentValue(IsOpenProperty, _knownOpen);
            _changingOpen = false;
            return;
        }

        _knownOpen = IsOpen;
        if (IsOpen) OnOpened(); else OnClosed();
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":open", IsOpen);
        PseudoClasses.Set(":has-action", !string.IsNullOrWhiteSpace(ActionText));
    }
}

