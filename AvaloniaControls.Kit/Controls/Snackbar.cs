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
    /// <summary>Defines the <see cref="ActionInvoked"/> event.</summary>
    public static readonly RoutedEvent<RoutedEventArgs> ActionInvokedEvent = RoutedEvent.Register<Snackbar, RoutedEventArgs>(nameof(ActionInvoked), RoutingStrategies.Bubble);

    private Avalonia.Controls.Button? _actionButton;

    /// <summary>Gets or sets whether the message is shown.</summary>
    public bool IsOpen { get => GetValue(IsOpenProperty); set => SetValue(IsOpenProperty, value); }
    /// <summary>Gets or sets the optional action caption.</summary>
    public string? ActionText { get => GetValue(ActionTextProperty); set => SetValue(ActionTextProperty, value); }
    /// <summary>Gets or sets the command run by the optional action.</summary>
    public System.Windows.Input.ICommand? ActionCommand { get => GetValue(ActionCommandProperty); set => SetValue(ActionCommandProperty, value); }
    /// <summary>Raised after the optional action is invoked.</summary>
    public event EventHandler<RoutedEventArgs> ActionInvoked { add => AddHandler(ActionInvokedEvent, value); remove => RemoveHandler(ActionInvokedEvent, value); }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Snackbar);

    /// <summary>Creates a closed snackbar.</summary>
    public Snackbar() => UpdatePseudoClasses();

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_actionButton is not null) _actionButton.Click -= InvokeAction;
        base.OnApplyTemplate(e);
        _actionButton = e.NameScope.Find<Avalonia.Controls.Button>("PART_ActionButton");
        if (_actionButton is not null) _actionButton.Click += InvokeAction;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsOpenProperty || change.Property == ActionTextProperty) UpdatePseudoClasses();
    }

    private void InvokeAction(object? sender, RoutedEventArgs e)
    {
        if (ActionCommand?.CanExecute(null) == true) ActionCommand.Execute(null);
        RaiseEvent(new RoutedEventArgs(ActionInvokedEvent));
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":open", IsOpen);
        PseudoClasses.Set(":has-action", !string.IsNullOrWhiteSpace(ActionText));
    }
}

