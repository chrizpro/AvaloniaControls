using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Styling;
using AvaloniaControls.Kit.Controls;

namespace AvaloniaControls.Kit.Primitives;

/// <summary>
/// A <see cref="Sheet"/> holding a single-select list, used by <see cref="Dropdown"/> in place of
/// its popup when the window is too narrow for one.
/// </summary>
/// <remarks>
/// <para>
/// A popup anchored under a 38px field is a fine way to choose from a list with a mouse and a
/// hostile one with a thumb: the rows are small, they land under the hand, and a long list runs off
/// the bottom of a phone. The sheet answers all three — full-width rows sized for a finger, near the
/// bottom of the screen where the thumb already is, and scrolling in its own right.
/// </para>
/// <para>
/// Unlike a <see cref="Sheet"/> declared in a page, this one is put into the window's
/// <see cref="OverlayLayer"/> by <see cref="Show"/>. It can be: it is created in code and owns no
/// bindings to a <c>DataContext</c> it would lose on the way.
/// </para>
/// </remarks>
[TemplatePart("PART_Items", typeof(ListBox))]
public class SelectionSheet : Sheet
{
    /// <summary>Defines the <see cref="ItemsSource"/> property.</summary>
    public static readonly StyledProperty<System.Collections.IEnumerable?> ItemsSourceProperty =
        AvaloniaProperty.Register<SelectionSheet, System.Collections.IEnumerable?>(nameof(ItemsSource));

    /// <summary>Defines the <see cref="ItemTemplate"/> property.</summary>
    public static readonly StyledProperty<IDataTemplate?> ItemTemplateProperty =
        AvaloniaProperty.Register<SelectionSheet, IDataTemplate?>(nameof(ItemTemplate));

    /// <summary>Defines the <see cref="SelectedItem"/> property.</summary>
    public static readonly StyledProperty<object?> SelectedItemProperty =
        AvaloniaProperty.Register<SelectionSheet, object?>(
            nameof(SelectedItem), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    private readonly ListBox _items;

    private OverlayLayer? _overlay;

    /// <summary>Creates a <see cref="SelectionSheet"/>.</summary>
    /// <remarks>
    /// The list is built here rather than declared in the control theme. A theme setter cannot hand
    /// each sheet its own <c>Content</c> instance, and putting the list in a template of its own
    /// would mean copying the whole Sheet template — scrim, panel, handle, animation — to add one
    /// child to it.
    /// </remarks>
    public SelectionSheet()
    {
        _items = new ListBox
        {
            Name = "PART_Items",
            Background = Avalonia.Media.Brushes.Transparent,
            BorderThickness = default,
            Padding = default,
        };

        ScrollViewer.SetHorizontalScrollBarVisibility(_items, ScrollBarVisibility.Disabled);

        _items.SelectionChanged += (_, _) =>
        {
            // A sheet is a modal choice: picking is the whole interaction, so it commits and
            // dismisses rather than waiting for a confirm button nobody would press.
            if (_items.SelectedItem is null || !IsOpen)
            {
                return;
            }

            SetCurrentValue(SelectedItemProperty, _items.SelectedItem);
            SelectionCommitted?.Invoke(this, EventArgs.Empty);
            Close();
        };

        Content = _items;
    }

    /// <summary>The items to choose from.</summary>
    public System.Collections.IEnumerable? ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    /// <summary>Template used to render each item.</summary>
    public IDataTemplate? ItemTemplate
    {
        get => GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    /// <summary>The chosen item.</summary>
    public object? SelectedItem
    {
        get => GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    /// <summary>Raised when an item is chosen, before the sheet closes.</summary>
    public event EventHandler? SelectionCommitted;

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(SelectionSheet);

    /// <summary>
    /// Shows the sheet in the window containing <paramref name="anchor"/>. Returns false when there
    /// is no overlay layer to put it in, which is the caller's cue to fall back to a popup.
    /// </summary>
    public bool Show(Visual anchor)
    {
        if (OverlayLayer.GetOverlayLayer(anchor) is not { } overlay)
        {
            return false;
        }

        // OverlayLayer is a Canvas: it arranges each child at its own desired size rather than
        // stretching it, so a sheet that wants to cover the window has to be told the window's size
        // and keep up with it. Without this the scrim is a small box in the top-left corner.
        _overlay = overlay;
        _overlay.PropertyChanged += OnOverlayPropertyChanged;
        MatchOverlayBounds();

        overlay.Children.Add(this);
        Closed += OnClosedRemoveFromOverlay;
        IsOpen = true;

        return true;
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        // Resolved from the theme rather than hard-coded, so a consumer overriding the row theme
        // reaches the sheet's rows too.
        if (this.TryFindResource("KitSheetItemTheme", out var theme) && theme is ControlTheme rows)
        {
            _items.ItemContainerTheme = rows;
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == ItemsSourceProperty)
        {
            _items.ItemsSource = ItemsSource;
        }
        else if (change.Property == ItemTemplateProperty)
        {
            _items.ItemTemplate = ItemTemplate;
        }
        else if (change.Property == SelectedItemProperty)
        {
            _items.SelectedItem = SelectedItem;
        }
    }

    private void OnClosedRemoveFromOverlay(object? sender, EventArgs e)
    {
        Closed -= OnClosedRemoveFromOverlay;

        if (_overlay is null)
        {
            return;
        }

        _overlay.PropertyChanged -= OnOverlayPropertyChanged;
        _overlay.Children.Remove(this);
        _overlay = null;
    }

    private void OnOverlayPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == BoundsProperty)
        {
            MatchOverlayBounds();
        }
    }

    private void MatchOverlayBounds()
    {
        if (_overlay is null)
        {
            return;
        }

        Width = _overlay.Bounds.Width;
        Height = _overlay.Bounds.Height;
    }
}
