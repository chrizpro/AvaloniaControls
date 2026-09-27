using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;

namespace AvaloniaControls.Kit.Controls;

/// <summary>An in-tree modal dialog surface. Place it last in a panel so it renders over page content.</summary>
[TemplatePart("PART_CloseButton", typeof(Avalonia.Controls.Button))]
[PseudoClasses(":open", ":has-title", ":dismissible")]
public class Dialog : ContentControl
{
    /// <summary>Defines the <see cref="IsOpen"/> property.</summary>
    public static readonly StyledProperty<bool> IsOpenProperty = AvaloniaProperty.Register<Dialog, bool>(nameof(IsOpen), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    /// <summary>Defines the <see cref="Title"/> property.</summary>
    public static readonly StyledProperty<string?> TitleProperty = AvaloniaProperty.Register<Dialog, string?>(nameof(Title));
    /// <summary>Defines the <see cref="IsDismissible"/> property.</summary>
    public static readonly StyledProperty<bool> IsDismissibleProperty = AvaloniaProperty.Register<Dialog, bool>(nameof(IsDismissible), true);
    /// <summary>Defines the <see cref="Dismissed"/> event.</summary>
    public static readonly RoutedEvent<RoutedEventArgs> DismissedEvent = RoutedEvent.Register<Dialog, RoutedEventArgs>(nameof(Dismissed), RoutingStrategies.Bubble);

    private Avalonia.Controls.Button? _closeButton;

    /// <summary>Gets or sets whether the dialog is displayed.</summary>
    public bool IsOpen { get => GetValue(IsOpenProperty); set => SetValue(IsOpenProperty, value); }
    /// <summary>Gets or sets the optional heading.</summary>
    public string? Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    /// <summary>Gets or sets whether a close affordance is displayed.</summary>
    public bool IsDismissible { get => GetValue(IsDismissibleProperty); set => SetValue(IsDismissibleProperty, value); }
    /// <summary>Raised after this dialog is closed by its close action.</summary>
    public event EventHandler<RoutedEventArgs> Dismissed { add => AddHandler(DismissedEvent, value); remove => RemoveHandler(DismissedEvent, value); }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Dialog);

    /// <summary>Creates a closed dialog.</summary>
    public Dialog() => UpdatePseudoClasses();

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_closeButton is not null) _closeButton.Click -= Close;
        base.OnApplyTemplate(e);
        _closeButton = e.NameScope.Find<Avalonia.Controls.Button>("PART_CloseButton");
        if (_closeButton is not null) _closeButton.Click += Close;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsOpenProperty || change.Property == TitleProperty || change.Property == IsDismissibleProperty) UpdatePseudoClasses();
    }

    private void Close(object? sender, RoutedEventArgs e)
    {
        SetCurrentValue(IsOpenProperty, false);
        RaiseEvent(new RoutedEventArgs(DismissedEvent));
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":open", IsOpen);
        PseudoClasses.Set(":has-title", !string.IsNullOrWhiteSpace(Title));
        PseudoClasses.Set(":dismissible", IsDismissible);
    }
}

/// <summary>A <see cref="Dialog"/> used for confirmation and destructive decisions.</summary>
public class AlertDialog : Dialog
{
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(AlertDialog);
}

