using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AvaloniaControls.Kit.Controls;

/// <summary>
/// A button with a primary action and a menu of related ones behind a chevron: Save, with Save as
/// and Save a copy beside it.
/// </summary>
/// <remarks>
/// Derives from Avalonia's <see cref="Avalonia.Controls.SplitButton"/>, so <c>Command</c>,
/// <c>Click</c>, <c>Flyout</c> and the keyboard handling are the framework's. Give it a
/// <see cref="MenuFlyout"/> for a menu drawn in this library's style.
/// </remarks>
[PseudoClasses(":filled", ":tonal", ":outlined", ":small", ":large", ":has-icon")]
public class SplitButton : Avalonia.Controls.SplitButton
{
    /// <summary>Defines the <see cref="Variant"/> property.</summary>
    public static readonly StyledProperty<ButtonVariant> VariantProperty =
        AvaloniaProperty.Register<SplitButton, ButtonVariant>(nameof(Variant));

    /// <summary>Defines the <see cref="Size"/> property.</summary>
    public static readonly StyledProperty<ControlSize> SizeProperty =
        AvaloniaProperty.Register<SplitButton, ControlSize>(nameof(Size), ControlSize.Medium);

    /// <summary>Defines the <see cref="Icon"/> property.</summary>
    public static readonly StyledProperty<object?> IconProperty =
        AvaloniaProperty.Register<SplitButton, object?>(nameof(Icon));

    /// <summary>Creates a <see cref="SplitButton"/>.</summary>
    public SplitButton() => Sync();

    /// <summary>Emphasis: Filled (the default), Tonal or Outlined. Other button variants draw as Outlined.</summary>
    public ButtonVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    /// <summary>Height, padding and type size.</summary>
    public ControlSize Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Content shown before the label of the primary action.</summary>
    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(SplitButton);

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == VariantProperty || change.Property == SizeProperty || change.Property == IconProperty)
        {
            Sync();
        }
    }

    private void Sync()
    {
        PseudoClasses.Set(":filled", Variant == ButtonVariant.Filled);
        PseudoClasses.Set(":tonal", Variant == ButtonVariant.Tonal);
        PseudoClasses.Set(":outlined", Variant is not ButtonVariant.Filled and not ButtonVariant.Tonal);
        PseudoClasses.Set(":small", Size == ControlSize.Small);
        PseudoClasses.Set(":large", Size == ControlSize.Large);
        PseudoClasses.Set(":has-icon", Icon is not null);
    }
}

/// <summary>
/// A menu that opens where the pointer or finger asked for it: right-click, long press, or the menu
/// key. Assign it to any control's <c>ContextMenu</c>.
/// </summary>
/// <remarks>
/// Derives from Avalonia's <see cref="Avalonia.Controls.ContextMenu"/>, so opening, placement,
/// keyboard navigation and submenus are the framework's. Its items are this library's
/// <see cref="MenuItem"/>.
/// </remarks>
public class ContextMenu : Avalonia.Controls.ContextMenu
{
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(ContextMenu);

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) => new MenuItem();

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey) =>
        MenuItem.NeedsMenuContainer(item, out recycleKey);
}

/// <summary>A <see cref="Avalonia.Controls.MenuFlyout"/> drawn in this library's style: for a <see cref="SplitButton"/>, or any control's <c>Flyout</c>.</summary>
public class MenuFlyout : Avalonia.Controls.MenuFlyout
{
    /// <inheritdoc />
    protected override Control CreatePresenter() => new MenuFlyoutPresenter
    {
        ItemsSource = Items,
        ItemTemplate = ItemTemplate,
    };
}

/// <summary>The panel a <see cref="MenuFlyout"/> shows its items in.</summary>
public class MenuFlyoutPresenter : Avalonia.Controls.MenuFlyoutPresenter
{
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(MenuFlyoutPresenter);

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) => new MenuItem();

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey) =>
        MenuItem.NeedsMenuContainer(item, out recycleKey);
}

/// <summary>One entry in a <see cref="ContextMenu"/> or <see cref="MenuFlyout"/>. A header of <c>-</c> makes a separator.</summary>
[PseudoClasses(":destructive")]
public class MenuItem : Avalonia.Controls.MenuItem
{
    /// <summary>Defines the <see cref="IsDestructive"/> property.</summary>
    public static readonly StyledProperty<bool> IsDestructiveProperty =
        AvaloniaProperty.Register<MenuItem, bool>(nameof(IsDestructive));

    /// <summary>Defines the <see cref="GestureText"/> property.</summary>
    public static readonly DirectProperty<MenuItem, string?> GestureTextProperty =
        AvaloniaProperty.RegisterDirect<MenuItem, string?>(nameof(GestureText), o => o.GestureText);

    private string? _gestureText;

    /// <summary>Marks an entry that deletes or cannot be undone.</summary>
    public bool IsDestructive
    {
        get => GetValue(IsDestructiveProperty);
        set => SetValue(IsDestructiveProperty, value);
    }

    /// <summary><c>InputGesture</c> as the menu writes it, such as <c>Ctrl+S</c>.</summary>
    public string? GestureText
    {
        get => _gestureText;
        private set => SetAndRaise(GestureTextProperty, ref _gestureText, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(MenuItem);

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) => new MenuItem();

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey) =>
        NeedsMenuContainer(item, out recycleKey);

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IsDestructiveProperty)
        {
            PseudoClasses.Set(":destructive", IsDestructive);
        }
        else if (change.Property == InputGestureProperty)
        {
            GestureText = InputGesture?.ToString(null, System.Globalization.CultureInfo.CurrentCulture);
        }
    }

    // A menu item or a separator written directly into the menu is its own container; anything else
    // is data and gets one of these.
    internal static bool NeedsMenuContainer(object? item, out object? recycleKey)
    {
        recycleKey = null;

        if (item is Avalonia.Controls.MenuItem or Separator)
        {
            return false;
        }

        recycleKey = typeof(MenuItem);
        return true;
    }
}

/// <summary>Which way a <see cref="SpeedDial"/> opens its actions.</summary>
public enum SpeedDialDirection
{
    /// <summary>Above the button. The default, for a button in the bottom corner.</summary>
    Up,

    /// <summary>Below the button.</summary>
    Down,

    /// <summary>To the left of the button.</summary>
    Left,

    /// <summary>To the right of the button.</summary>
    Right,
}

/// <summary>
/// A floating action button that fans out a few related actions when pressed: New, with Photo,
/// Document and Folder behind it.
/// </summary>
[TemplatePart("PART_Trigger", typeof(Avalonia.Controls.Button))]
[PseudoClasses(":open", ":up", ":down", ":left", ":right", ":horizontal")]
public partial class SpeedDial : ItemsControl
{
    /// <summary>Defines the <see cref="IsOpen"/> property.</summary>
    public static readonly StyledProperty<bool> IsOpenProperty =
        AvaloniaProperty.Register<SpeedDial, bool>(nameof(IsOpen), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    /// <summary>Defines the <see cref="Icon"/> property.</summary>
    public static readonly StyledProperty<object?> IconProperty =
        AvaloniaProperty.Register<SpeedDial, object?>(nameof(Icon), "+");

    /// <summary>Defines the <see cref="Direction"/> property.</summary>
    public static readonly StyledProperty<SpeedDialDirection> DirectionProperty =
        AvaloniaProperty.Register<SpeedDial, SpeedDialDirection>(nameof(Direction));

    /// <summary>Defines the <see cref="CloseOnAction"/> property.</summary>
    public static readonly StyledProperty<bool> CloseOnActionProperty =
        AvaloniaProperty.Register<SpeedDial, bool>(nameof(CloseOnAction), true);

    private Avalonia.Controls.Button? _trigger;

    /// <summary>Creates a <see cref="SpeedDial"/>.</summary>
    public SpeedDial()
    {
        InitializeDialDepth();
        AddHandler(Avalonia.Controls.Button.ClickEvent, OnActionClick, RoutingStrategies.Bubble);
        Sync();
    }

    /// <summary>Whether the actions are showing. Binds two-way.</summary>
    public bool IsOpen
    {
        get => GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    /// <summary>What the main button shows. It turns a quarter-turn-and-a-half while open, so a plus reads as a close.</summary>
    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Which way the actions open.</summary>
    public SpeedDialDirection Direction
    {
        get => GetValue(DirectionProperty);
        set => SetValue(DirectionProperty, value);
    }

    /// <summary>Whether choosing an action closes the dial.</summary>
    public bool CloseOnAction
    {
        get => GetValue(CloseOnActionProperty);
        set => SetValue(CloseOnActionProperty, value);
    }

    /// <summary>Opens the actions.</summary>
    public void Open() => SetCurrentValue(IsOpenProperty, true);

    /// <summary>Closes the actions.</summary>
    public void Close() => SetCurrentValue(IsOpenProperty, false);

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(SpeedDial);

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) => new SpeedDialAction();

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey) =>
        NeedsContainer<SpeedDialAction>(item, out recycleKey);

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        (container as SpeedDialAction)?.Sync(Direction);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _trigger = e.NameScope.Find<Avalonia.Controls.Button>("PART_Trigger");
        UpdateDialIcon();
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (!e.Handled && MoveActionFocus(e)) { e.Handled = true; return; }
        if (e.Key == Key.Escape && IsOpen)
        {
            Close();
            _trigger?.Focus();
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IconProperty || change.Property == OpenIconProperty || change.Property == IsOpenProperty) UpdateDialIcon();
        if (change.Property == IsOpenProperty || change.Property == DirectionProperty)
        {
            Sync();
        }
    }

    private void OnActionClick(object? sender, RoutedEventArgs e)
    {
        if (ReferenceEquals(e.Source, _trigger))
        {
            SetCurrentValue(IsOpenProperty, !IsOpen);
        }
        else if (e.Source is SpeedDialAction && CloseOnAction)
        {
            Close();
        }
    }

    private void Sync()
    {
        PseudoClasses.Set(":open", IsOpen);
        PseudoClasses.Set(":up", Direction == SpeedDialDirection.Up);
        PseudoClasses.Set(":down", Direction == SpeedDialDirection.Down);
        PseudoClasses.Set(":left", Direction == SpeedDialDirection.Left);
        PseudoClasses.Set(":right", Direction == SpeedDialDirection.Right);
        PseudoClasses.Set(":horizontal", Direction is SpeedDialDirection.Left or SpeedDialDirection.Right);

        foreach (var action in GetRealizedContainers().OfType<SpeedDialAction>().Concat(Items.OfType<SpeedDialAction>()).Distinct())
        {
            action.Sync(Direction);
        }
    }
}

/// <summary>One action of a <see cref="SpeedDial"/>: a small round button with a label beside it.</summary>
[PseudoClasses(":labeled")]
public class SpeedDialAction : Avalonia.Controls.Button
{
    /// <summary>Defines the <see cref="Icon"/> property.</summary>
    public static readonly StyledProperty<object?> IconProperty =
        AvaloniaProperty.Register<SpeedDialAction, object?>(nameof(Icon));

    /// <summary>The glyph in the round button.</summary>
    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(SpeedDialAction);

    // A label beside each button reads well in a column; in a row the labels would collide, so the
    // content is left to be a tooltip.
    internal void Sync(SpeedDialDirection direction) =>
        PseudoClasses.Set(":labeled", direction is SpeedDialDirection.Up or SpeedDialDirection.Down && Content is not null);
}
