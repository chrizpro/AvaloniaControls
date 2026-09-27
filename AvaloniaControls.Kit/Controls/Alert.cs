using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A semantic in-context message with optional title and dismiss action.</summary>
[TemplatePart("PART_CloseButton", typeof(Avalonia.Controls.Button))]
[PseudoClasses(":info", ":success", ":warning", ":error", ":closable", ":dismissed", ":has-title")]
public class Alert : ContentControl
{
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

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Alert);

    /// <summary>Creates an informational alert.</summary>
    public Alert() => UpdatePseudoClasses();

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_closeButton is not null)
        {
            _closeButton.Click -= Close;
        }
        base.OnApplyTemplate(e);
        _closeButton = e.NameScope.Find<Avalonia.Controls.Button>("PART_CloseButton");
        if (_closeButton is not null)
        {
            _closeButton.Click += Close;
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == SeverityProperty || change.Property == TitleProperty || change.Property == IsClosableProperty || change.Property == IsDismissedProperty)
        {
            UpdatePseudoClasses();
        }
    }

    private void Close(object? sender, RoutedEventArgs e)
    {
        SetCurrentValue(IsDismissedProperty, true);
        RaiseEvent(new RoutedEventArgs(DismissedEvent));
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
    }
}



