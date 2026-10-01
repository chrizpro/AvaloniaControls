using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A semantic in-context message with optional title and dismiss action.</summary>
[TemplatePart("PART_CloseButton", typeof(Avalonia.Controls.Button))]
[PseudoClasses(":info", ":success", ":warning", ":error", ":closable", ":dismissed", ":has-title", ":no-icon", ":custom-icon", ":has-action")]
public class Alert : ContentControl
{
    /// <summary>Defines the <see cref="ShowIcon"/> property.</summary>
    public static readonly StyledProperty<bool> ShowIconProperty = AvaloniaProperty.Register<Alert, bool>(nameof(ShowIcon), true);
    /// <summary>Whether severity or custom icons are shown.</summary>
    public bool ShowIcon { get => GetValue(ShowIconProperty); set => SetValue(ShowIconProperty, value); }

    /// <summary>Defines the <see cref="Icon"/> property.</summary>
    public static readonly StyledProperty<object?> IconProperty = AvaloniaProperty.Register<Alert, object?>(nameof(Icon), null);
    /// <summary>Custom icon replacing the severity glyph.</summary>
    public object? Icon { get => GetValue(IconProperty); set => SetValue(IconProperty, value); }

    /// <summary>Defines the <see cref="IconTemplate"/> property.</summary>
    public static readonly StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> IconTemplateProperty = AvaloniaProperty.Register<Alert, Avalonia.Controls.Templates.IDataTemplate?>(nameof(IconTemplate), null);
    /// <summary>Template for custom icon content.</summary>
    public Avalonia.Controls.Templates.IDataTemplate? IconTemplate { get => GetValue(IconTemplateProperty); set => SetValue(IconTemplateProperty, value); }

    /// <summary>Defines the <see cref="ActionContent"/> property.</summary>
    public static readonly StyledProperty<object?> ActionContentProperty = AvaloniaProperty.Register<Alert, object?>(nameof(ActionContent), null);
    /// <summary>Optional action displayed beside the message.</summary>
    public object? ActionContent { get => GetValue(ActionContentProperty); set => SetValue(ActionContentProperty, value); }

    /// <summary>Defines the <see cref="ActionContentTemplate"/> property.</summary>
    public static readonly StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> ActionContentTemplateProperty = AvaloniaProperty.Register<Alert, Avalonia.Controls.Templates.IDataTemplate?>(nameof(ActionContentTemplate), null);
    /// <summary>Template for action content.</summary>
    public Avalonia.Controls.Templates.IDataTemplate? ActionContentTemplate { get => GetValue(ActionContentTemplateProperty); set => SetValue(ActionContentTemplateProperty, value); }

    /// <summary>Defines the <see cref="CloseButtonText"/> property.</summary>
    public static readonly StyledProperty<string> CloseButtonTextProperty = AvaloniaProperty.Register<Alert, string>(nameof(CloseButtonText), "Dismiss");
    /// <summary>Accessible label for the close button.</summary>
    public string CloseButtonText { get => GetValue(CloseButtonTextProperty); set => SetValue(CloseButtonTextProperty, value); }

    /// <summary>Defines the <see cref="Severity"/> property.</summary>
    public static readonly StyledProperty<AlertSeverity> SeverityProperty =
        AvaloniaProperty.Register<Alert, AlertSeverity>(nameof(Severity));
    /// <summary>Defines the <see cref="Title"/> property.</summary>
    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<Alert, string?>(nameof(Title));
    /// <summary>Defines the <see cref="IsClosable"/> property.</summary>
    public static readonly StyledProperty<bool> IsClosableProperty =
        AvaloniaProperty.Register<Alert, bool>(nameof(IsClosable));
    /// <summary>Defines the <see cref="IsDismissed"/> property.</summary>
    public static readonly StyledProperty<bool> IsDismissedProperty =
        AvaloniaProperty.Register<Alert, bool>(nameof(IsDismissed), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    /// <summary>Defines the <see cref="Dismissed"/> event.</summary>
    public static readonly RoutedEvent<RoutedEventArgs> DismissedEvent =
        RoutedEvent.Register<Alert, RoutedEventArgs>(nameof(Dismissed), RoutingStrategies.Bubble);

    private Avalonia.Controls.Button? _closeButton;
    private bool _knownDismissed;
    private bool _changingDismissed;

    /// <summary>Semantic message meaning. Defaults to <see cref="AlertSeverity.Info"/>.</summary>
    public AlertSeverity Severity { get => GetValue(SeverityProperty); set => SetValue(SeverityProperty, value); }
    /// <summary>Optional heading displayed before the content.</summary>
    public string? Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    /// <summary>Whether the template exposes a close action.</summary>
    public bool IsClosable { get => GetValue(IsClosableProperty); set => SetValue(IsClosableProperty, value); }
    /// <summary>Whether this alert has been dismissed.</summary>
    public bool IsDismissed { get => GetValue(IsDismissedProperty); set => SetValue(IsDismissedProperty, value); }
    /// <summary>Raised when the close action dismisses the alert.</summary>
    public event EventHandler<RoutedEventArgs> Dismissed { add => AddHandler(DismissedEvent, value); remove => RemoveHandler(DismissedEvent, value); }
    /// <summary>Raised before dismissal. Set Cancel to keep the alert visible.</summary>
    public event EventHandler<CancelEventArgs>? Dismissing;
    /// <summary>Raised after a dismissed alert is restored.</summary>
    public event EventHandler? Restored;

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Alert);

    /// <summary>Creates an informational alert.</summary>
    public Alert() => UpdatePseudoClasses();

    /// <summary>Dismisses the alert. Returns false when dismissal is canceled.</summary>
    public bool Dismiss()
    {
        if (IsDismissed) return true;
        SetCurrentValue(IsDismissedProperty, true);
        return IsDismissed;
    }

    /// <summary>Makes a dismissed alert visible again.</summary>
    public bool Restore()
    {
        if (!IsDismissed) return false;
        SetCurrentValue(IsDismissedProperty, false);
        return !IsDismissed;
    }

    /// <summary>Raises <see cref="Dismissing"/>. Override to apply a reusable dismissal policy.</summary>
    protected virtual void OnDismissing(CancelEventArgs e) => Dismissing?.Invoke(this, e);

    /// <summary>Raises <see cref="Dismissed"/>.</summary>
    protected virtual void OnDismissed() => RaiseEvent(new RoutedEventArgs(DismissedEvent));

    /// <summary>Raises <see cref="Restored"/>.</summary>
    protected virtual void OnRestored() => Restored?.Invoke(this, EventArgs.Empty);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_closeButton is not null)
        {
            _closeButton.Click -= OnCloseClick;
        }
        base.OnApplyTemplate(e);
        _closeButton = e.NameScope.Find<Avalonia.Controls.Button>("PART_CloseButton");
        if (_closeButton is not null)
        {
            _closeButton.Click += OnCloseClick;
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == SeverityProperty || change.Property == TitleProperty || change.Property == IsClosableProperty || change.Property == IsDismissedProperty || change.Property == ShowIconProperty || change.Property == IconProperty || change.Property == ActionContentProperty)
        {
            UpdatePseudoClasses();
        }

        if (change.Property == IsDismissedProperty) ApplyDismissedState();
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e)
    {
        if (Dismiss()) e.Handled = true;
    }

    private void ApplyDismissedState()
    {
        if (_changingDismissed || IsDismissed == _knownDismissed) return;

        if (IsDismissed)
        {
            var args = new CancelEventArgs();
            OnDismissing(args);
            if (args.Cancel)
            {
                _changingDismissed = true;
                SetCurrentValue(IsDismissedProperty, false);
                _changingDismissed = false;
                return;
            }

            _knownDismissed = true;
            OnDismissed();
        }
        else
        {
            _knownDismissed = false;
            OnRestored();
        }
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":info", Severity == AlertSeverity.Info);
        PseudoClasses.Set(":success", Severity == AlertSeverity.Success);
        PseudoClasses.Set(":warning", Severity == AlertSeverity.Warning);
        PseudoClasses.Set(":error", Severity == AlertSeverity.Error);
        PseudoClasses.Set(":closable", IsClosable);
        PseudoClasses.Set(":dismissed", IsDismissed);
        PseudoClasses.Set(":has-title", !string.IsNullOrWhiteSpace(Title));
        PseudoClasses.Set(":no-icon", !ShowIcon);
        PseudoClasses.Set(":custom-icon", Icon is not null);
        PseudoClasses.Set(":has-action", ActionContent is not null);
    }
}



