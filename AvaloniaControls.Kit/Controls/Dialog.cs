using System.ComponentModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Why a <see cref="Dialog"/> was asked to close.</summary>
public enum DialogCloseReason
{
    /// <summary>Application code requested the close.</summary>
    Programmatic,
    /// <summary>The close button was pressed.</summary>
    CloseButton,
    /// <summary>Escape was pressed.</summary>
    EscapeKey,
    /// <summary>The scrim outside the surface was pressed.</summary>
    ScrimPressed,
}

/// <summary>Cancelable arguments for a dialog opening.</summary>
public sealed class DialogOpeningEventArgs : CancelEventArgs;

/// <summary>Cancelable arguments for a dialog closing.</summary>
public sealed class DialogClosingEventArgs(DialogCloseReason reason) : CancelEventArgs
{
    /// <summary>Why the close was requested.</summary>
    public DialogCloseReason Reason { get; } = reason;
}

/// <summary>Arguments raised after a dialog closes.</summary>
public sealed class DialogClosedEventArgs(DialogCloseReason reason) : EventArgs
{
    /// <summary>Why the dialog closed.</summary>
    public DialogCloseReason Reason { get; } = reason;
}

/// <summary>An in-tree modal dialog surface. Place it last in a panel so it renders over page content.</summary>
[TemplatePart(PartScrim, typeof(Border))]
[TemplatePart(PartCloseButton, typeof(Avalonia.Controls.Button))]
[PseudoClasses(":open", ":has-title", ":has-header", ":has-footer", ":dismissible")]
public class Dialog : ContentControl
{
    /// <summary>The scrim template part.</summary>
    public const string PartScrim = "PART_Scrim";
    /// <summary>The close-button template part.</summary>
    public const string PartCloseButton = "PART_CloseButton";

    /// <summary>Defines the <see cref="IsOpen"/> property.</summary>
    public static readonly StyledProperty<bool> IsOpenProperty = AvaloniaProperty.Register<Dialog, bool>(nameof(IsOpen), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    /// <summary>Defines the <see cref="Title"/> property.</summary>
    public static readonly StyledProperty<string?> TitleProperty = AvaloniaProperty.Register<Dialog, string?>(nameof(Title));
    /// <summary>Defines the <see cref="Header"/> property.</summary>
    public static readonly StyledProperty<object?> HeaderProperty = AvaloniaProperty.Register<Dialog, object?>(nameof(Header));
    /// <summary>Defines the <see cref="HeaderTemplate"/> property.</summary>
    public static readonly StyledProperty<IDataTemplate?> HeaderTemplateProperty = AvaloniaProperty.Register<Dialog, IDataTemplate?>(nameof(HeaderTemplate));
    /// <summary>Defines the <see cref="Footer"/> property.</summary>
    public static readonly StyledProperty<object?> FooterProperty = AvaloniaProperty.Register<Dialog, object?>(nameof(Footer));
    /// <summary>Defines the <see cref="FooterTemplate"/> property.</summary>
    public static readonly StyledProperty<IDataTemplate?> FooterTemplateProperty = AvaloniaProperty.Register<Dialog, IDataTemplate?>(nameof(FooterTemplate));
    /// <summary>Defines the <see cref="IsDismissible"/> property.</summary>
    public static readonly StyledProperty<bool> IsDismissibleProperty = AvaloniaProperty.Register<Dialog, bool>(nameof(IsDismissible), true);
    /// <summary>Defines the legacy <see cref="Dismissed"/> event.</summary>
    public static readonly RoutedEvent<RoutedEventArgs> DismissedEvent = RoutedEvent.Register<Dialog, RoutedEventArgs>(nameof(Dismissed), RoutingStrategies.Bubble);

    private readonly DelegateCommand _closeCommand;
    private Avalonia.Controls.Button? _closeButton;
    private Border? _scrim;
    private bool _knownOpen;
    private bool _changingOpen;
    private DialogCloseReason _pendingCloseReason;

    /// <summary>Creates a closed dialog.</summary>
    public Dialog()
    {
        _closeCommand = new DelegateCommand(() => Close(DialogCloseReason.CloseButton), () => IsOpen && IsDismissible);
        UpdatePseudoClasses();
    }

    /// <summary>Gets or sets whether the dialog is displayed. Binds two-way.</summary>
    public bool IsOpen { get => GetValue(IsOpenProperty); set => SetValue(IsOpenProperty, value); }
    /// <summary>Gets or sets the optional text heading.</summary>
    public string? Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    /// <summary>Gets or sets content rendered in the header beside the optional title.</summary>
    public object? Header { get => GetValue(HeaderProperty); set => SetValue(HeaderProperty, value); }
    /// <summary>Gets or sets the template used to render <see cref="Header"/>.</summary>
    public IDataTemplate? HeaderTemplate { get => GetValue(HeaderTemplateProperty); set => SetValue(HeaderTemplateProperty, value); }
    /// <summary>Gets or sets content rendered below the dialog body.</summary>
    public object? Footer { get => GetValue(FooterProperty); set => SetValue(FooterProperty, value); }
    /// <summary>Gets or sets the template used to render <see cref="Footer"/>.</summary>
    public IDataTemplate? FooterTemplate { get => GetValue(FooterTemplateProperty); set => SetValue(FooterTemplateProperty, value); }
    /// <summary>Gets or sets whether the close button, Escape and the scrim may close the dialog.</summary>
    public bool IsDismissible { get => GetValue(IsDismissibleProperty); set => SetValue(IsDismissibleProperty, value); }
    /// <summary>A command for close affordances in custom templates.</summary>
    public ICommand CloseCommand => _closeCommand;

    /// <summary>Raised before the dialog opens. Set Cancel to keep it closed.</summary>
    public event EventHandler<DialogOpeningEventArgs>? Opening;
    /// <summary>Raised after the dialog opens.</summary>
    public event EventHandler? Opened;
    /// <summary>Raised before the dialog closes. Set Cancel to keep it open.</summary>
    public event EventHandler<DialogClosingEventArgs>? Closing;
    /// <summary>Raised after the dialog closes.</summary>
    public event EventHandler<DialogClosedEventArgs>? Closed;
    /// <summary>Raised after a dismiss affordance closes the dialog. Retained for compatibility.</summary>
    public event EventHandler<RoutedEventArgs> Dismissed { add => AddHandler(DismissedEvent, value); remove => RemoveHandler(DismissedEvent, value); }

    /// <summary>Opens the dialog. Returns false when opening is canceled.</summary>
    public bool Open()
    {
        if (IsOpen) return true;
        SetCurrentValue(IsOpenProperty, true);
        return IsOpen;
    }

    /// <summary>Requests that the dialog close. Returns false when it is closed or closing is canceled.</summary>
    public bool Close(DialogCloseReason reason = DialogCloseReason.Programmatic)
    {
        if (!IsOpen) return false;
        _pendingCloseReason = reason;
        SetCurrentValue(IsOpenProperty, false);
        return !IsOpen;
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Dialog);

    /// <summary>Raises <see cref="Opening"/>. Override to specialize the opening decision.</summary>
    protected virtual void OnOpening(DialogOpeningEventArgs e) => Opening?.Invoke(this, e);
    /// <summary>Raises <see cref="Opened"/>.</summary>
    protected virtual void OnOpened() => Opened?.Invoke(this, EventArgs.Empty);
    /// <summary>Raises <see cref="Closing"/>. Override to specialize the closing decision.</summary>
    protected virtual void OnClosing(DialogClosingEventArgs e) => Closing?.Invoke(this, e);
    /// <summary>Raises <see cref="Closed"/>.</summary>
    protected virtual void OnClosed(DialogClosedEventArgs e) => Closed?.Invoke(this, e);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_closeButton is not null) _closeButton.Click -= OnCloseClick;
        if (_scrim is not null) _scrim.PointerPressed -= OnScrimPressed;
        base.OnApplyTemplate(e);

        _closeButton = e.NameScope.Find<Avalonia.Controls.Button>(PartCloseButton);
        _scrim = e.NameScope.Find<Border>(PartScrim);
        if (_closeButton is not null) _closeButton.Click += OnCloseClick;
        if (_scrim is not null) _scrim.PointerPressed += OnScrimPressed;
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Key == Key.Escape && IsOpen && IsDismissible && Close(DialogCloseReason.EscapeKey)) e.Handled = true;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsOpenProperty) ApplyOpenState();

        if (change.Property == IsOpenProperty || change.Property == TitleProperty ||
            change.Property == HeaderProperty || change.Property == FooterProperty ||
            change.Property == IsDismissibleProperty)
        {
            UpdatePseudoClasses();
        }
    }

    private void ApplyOpenState()
    {
        if (_changingOpen || IsOpen == _knownOpen) return;

        if (IsOpen)
        {
            var args = new DialogOpeningEventArgs();
            OnOpening(args);
            if (args.Cancel) { RestoreOpenState(false); return; }

            _knownOpen = true;
            _closeCommand.RaiseCanExecuteChanged();
            OnOpened();
            return;
        }

        var reason = _pendingCloseReason;
        _pendingCloseReason = DialogCloseReason.Programmatic;
        var closing = new DialogClosingEventArgs(reason);
        OnClosing(closing);
        if (closing.Cancel) { RestoreOpenState(true); return; }

        _knownOpen = false;
        _closeCommand.RaiseCanExecuteChanged();
        OnClosed(new DialogClosedEventArgs(reason));
        if (reason != DialogCloseReason.Programmatic) RaiseEvent(new RoutedEventArgs(DismissedEvent));
    }

    private void RestoreOpenState(bool value)
    {
        _changingOpen = true;
        SetCurrentValue(IsOpenProperty, value);
        _changingOpen = false;
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e)
    {
        if (IsDismissible && Close(DialogCloseReason.CloseButton)) e.Handled = true;
    }

    private void OnScrimPressed(object? sender, PointerPressedEventArgs e)
    {
        if (IsDismissible && ReferenceEquals(e.Source, _scrim) && Close(DialogCloseReason.ScrimPressed)) e.Handled = true;
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":open", IsOpen);
        PseudoClasses.Set(":has-title", !string.IsNullOrWhiteSpace(Title));
        PseudoClasses.Set(":has-header", Header is not null);
        PseudoClasses.Set(":has-footer", Footer is not null);
        PseudoClasses.Set(":dismissible", IsDismissible);
    }
}

/// <summary>A <see cref="Dialog"/> used for confirmation and destructive decisions.</summary>
public class AlertDialog : Dialog
{
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(AlertDialog);
}
