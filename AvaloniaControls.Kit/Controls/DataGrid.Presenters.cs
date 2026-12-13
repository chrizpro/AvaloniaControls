using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AvaloniaControls.Kit.Controls;

public sealed partial class DataGridHeadersPresenter
{
    private readonly List<(Control Child, DataGridColumn[] Columns, int Level, int RowSpan)> _spans = [];
    private int _levels = 1;
    private double _levelHeight = 40;
    internal override void Rebuild()
    {
        base.Rebuild(); _spans.Clear();
        if (Owner is null) return;
        var paths = Owner.GetHeaderPaths();
        var columns = VisibleColumns;
        _levels = columns.Select(column => paths.TryGetValue(column, out var path) ? path.Count + 1 : 1).DefaultIfEmpty(1).Max();
        for (var i = 0; i < columns.Count; i++)
        {
            var level = paths.TryGetValue(columns[i], out var path) ? path.Count : 0;
            _spans.Add((Children[i], [columns[i]], level, _levels - level));
        }
        for (var level = 0; level < _levels - 1; level++)
        {
            var i = 0;
            while (i < columns.Count)
            {
                if (!paths.TryGetValue(columns[i], out var path) || path.Count <= level) { i++; continue; }
                var group = path[level]; var start = i++;
                while (i < columns.Count && columns[i].FrozenPosition == columns[start].FrozenPosition && paths.TryGetValue(columns[i], out path) && path.Count > level && ReferenceEquals(path[level], group)) i++;
                var header = new DataGridColumnHeader { Content = group.Header, ContentTemplate = group.HeaderTemplate, HorizontalContentAlignment = HorizontalAlignment.Center };
                Children.Add(header);
                _spans.Add((header, columns.Skip(start).Take(i - start).ToArray(), level, 1));
            }
        }
        Sync(); InvalidateMeasure();
    }
    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        _levelHeight = 0;
        foreach (var span in _spans)
        {
            span.Child.Measure(new Size(span.Columns.Sum(c => c.ActualWidth), double.PositiveInfinity));
            _levelHeight = Math.Max(_levelHeight, span.Child.DesiredSize.Height);
        }
        return new Size(VisibleColumns.Sum(c => c.ActualWidth), _levelHeight * _levels);
    }
    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var slots = GetColumnSlots(finalSize.Width, finalSize.Height);
        foreach (var span in _spans)
        {
            var first = slots[span.Columns[0]];
            ArrangeCell(span.Child, span.Columns[0], new Rect(first.X, span.Level * _levelHeight, span.Columns.Sum(c => c.ActualWidth), span.RowSpan * _levelHeight));
        }
        return finalSize;
    }
}

/// <summary>Lazily presents expanded row details with the row item as DataContext.</summary>
public sealed class DataGridRowDetailsPresenter : ContentControl
{
    private DataGrid? _grid;
    private object? _item;
    private IDataTemplate? _template;
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(ContentControl);
    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _grid = this.FindAncestorOfType<DataGrid>();
        if (_grid is not null) _grid.FeatureStateChanged += StateChanged;
        UpdateDetails();
    }
    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_grid is not null) _grid.FeatureStateChanged -= StateChanged;
        _grid = null; _item = null; _template = null; Content = null;
        base.OnDetachedFromVisualTree(e);
    }
    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == DataContextProperty) UpdateDetails();
    }
    private void StateChanged(object? sender, EventArgs e) { UpdateDetails(); InvalidateArrange(); }
    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize) => base.MeasureOverride(new Size(Math.Min(availableSize.Width, _grid?.HorizontalViewport ?? availableSize.Width), availableSize.Height));
    private void UpdateDetails()
    {
        var visible = _grid is { RowDetailsTemplate: not null } && DataContext is { } item && _grid.IsRowExpanded(item);
        IsVisible = visible;
        if (!visible) { Content = null; _item = null; _template = null; return; }
        if (ReferenceEquals(_item, DataContext) && ReferenceEquals(_template, _grid!.RowDetailsTemplate)) return;
        _item = DataContext; _template = _grid!.RowDetailsTemplate;
        ContentTemplate = _template; Content = _item;
    }
    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        // Row details use the visible viewport rather than drifting with horizontal scrolling.
        var result = base.ArrangeOverride(finalSize);
        if (_grid is not null && this.GetVisualChildren().OfType<Control>().FirstOrDefault() is { } child)
            child.Arrange(new Rect(_grid.HorizontalOffset, 0, Math.Min(finalSize.Width, _grid.HorizontalViewport), finalSize.Height));
        return result;
    }
}

/// <summary>A grid-owned selection or expansion control that follows the row item on recycling.</summary>
public sealed class DataGridRowControl : ContentControl
{
    private readonly DataGridColumn? _column;
    private DataGrid? _grid;
    private bool _syncing;
    /// <summary>Creates a preview control.</summary>
    public DataGridRowControl() { }
    internal DataGridRowControl(DataGridColumn column) => _column = column;
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(ContentControl);
    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _grid = this.FindAncestorOfType<DataGrid>();
        if (_grid is not null) _grid.FeatureStateChanged += StateChanged;
        if (_column?.IsRowExpander == true)
        {
            var button = new Button { Variant = ButtonVariant.Text, Size = ControlSize.Small, Content = "›" };
            Avalonia.Automation.AutomationProperties.SetName(button, "Toggle row details");
            button.Click += (_, e) => { if (DataContext is { } item) _grid?.ToggleRowExpansion(item); e.Handled = true; };
            Content = button;
        }
        else
        {
            ToggleButton toggle = _column?.SelectionControl == DataGridSelectionControl.RadioButton ? new RadioButton() : new CheckBox();
            Avalonia.Automation.AutomationProperties.SetName(toggle, "Select row");
            toggle.PropertyChanged += (_, e) =>
            {
                if (!_syncing && e.Property == ToggleButton.IsCheckedProperty && DataContext is { } item)
                {
                    var selected = toggle.IsChecked == true;
                    if (_column?.SelectionControl == DataGridSelectionControl.RadioButton && selected) _grid?.ClearRowSelection();
                    _grid?.SetRowSelected(item, selected);
                }
            };
            Content = toggle;
        }
        UpdateState();
    }
    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_grid is not null) _grid.FeatureStateChanged -= StateChanged;
        _grid = null; Content = null;
        base.OnDetachedFromVisualTree(e);
    }
    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == DataContextProperty) UpdateState();
    }
    private void StateChanged(object? sender, EventArgs e) => UpdateState();
    private void UpdateState()
    {
        _syncing = true;
        try
        {
            if (Content is ToggleButton toggle)
            {
                toggle.IsEnabled = _grid is { SelectionMode: not DataGridSelectionMode.None };
                toggle.SetCurrentValue(ToggleButton.IsCheckedProperty, DataContext is { } item && _grid?.IsRowSelected(item) == true);
            }
            else if (Content is Button button)
            {
                button.IsEnabled = _grid?.RowDetailsTemplate is not null;
                button.Content = DataContext is { } item && _grid?.IsRowExpanded(item) == true ? "⌄" : "›";
            }
        }
        finally { _syncing = false; }
    }
}

public partial class DataGridCell
{
    private DataGrid? _grid;
    private DataGridEditContext? _displayedEdit;
    private static readonly IDataTemplate DefaultEditor = new FuncDataTemplate<DataGridEditContext>((context, _) =>
    {
        var field = new TextField { MinWidth = 50 };
        if (context is null) return field;
        var syncing = false;
        void Update()
        {
            syncing = true;
            try { field.Text = Convert.ToString(context.Value, System.Globalization.CultureInfo.CurrentCulture); field.ErrorText = context.ErrorText; }
            finally { syncing = false; }
        }
        void ContextChanged(object? sender, AvaloniaPropertyChangedEventArgs e) => Update();
        Update();
        field.PropertyChanged += (_, e) => { if (!syncing && e.Property == TextField.TextProperty) context.Value = field.Text; };
        field.AttachedToVisualTree += (_, _) => context.PropertyChanged += ContextChanged;
        field.DetachedFromVisualTree += (_, _) => context.PropertyChanged -= ContextChanged;
        return field;
    });
    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _grid = this.FindAncestorOfType<DataGrid>();
        if (_grid is not null) _grid.FeatureStateChanged += EditStateChanged;
        AddHandler(KeyDownEvent, EditingKeyDown, RoutingStrategies.Tunnel);
        DoubleTapped += CellDoubleTapped;
        UpdateEditor();
    }
    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_grid is not null) _grid.FeatureStateChanged -= EditStateChanged;
        RemoveHandler(KeyDownEvent, EditingKeyDown);
        DoubleTapped -= CellDoubleTapped;
        _grid = null;
        if (_displayedEdit is not null)
        {
            _displayedEdit = null; ContentTemplate = Column?.CellTemplate;
            Content = _text is not null ? _text : DataContext;
        }
        base.OnDetachedFromVisualTree(e);
    }
    private void CellDoubleTapped(object? sender, TappedEventArgs e)
    {
        if (_grid is not null && Column is not null && DataContext is { } item && _grid.BeginEdit(item, Column)) e.Handled = true;
    }
    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.F2 && _grid is not null && Column is not null && DataContext is { } item && _grid.BeginEdit(item, Column)) e.Handled = true;
        base.OnKeyDown(e);
    }
    /// <inheritdoc />
    protected override void OnLostFocus(RoutedEventArgs e)
    {
        base.OnLostFocus(e);
        if (_grid?.CommitEditOnLostFocus != true || _displayedEdit is null) return;
        var grid = _grid; var context = _displayedEdit;
        Dispatcher.UIThread.Post(() =>
        {
            if (this.GetVisualDescendants().OfType<ComboBox>().Any(combo => combo.IsDropDownOpen)) return;
            var focused = TopLevel.GetTopLevel(grid)?.FocusManager?.GetFocusedElement() as Visual;
            if (ReferenceEquals(grid.EditContext, context) && focused?.FindAncestorOfType<DataGridCell>(includeSelf: true) != this) grid.CommitEdit();
        });
    }
    private void EditStateChanged(object? sender, EventArgs e) => UpdateEditor();
    /// <inheritdoc />
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if ((e.Source as Visual)?.GetSelfAndVisualAncestors().TakeWhile(ancestor => !ReferenceEquals(ancestor, this)).Any(ancestor => ancestor is Avalonia.Controls.Button or TextBox or ComboBox or Avalonia.Controls.CheckBox) == true) return;
        if (_grid is not null && DataContext is { } item && Column is { } column && _grid.CellAddress(item, column) is { } address && _displayedEdit is null)
            _grid.SetActiveCell(address.Row, address.Column, e.KeyModifiers.HasFlag(KeyModifiers.Shift));
    }
    private void UpdateEditor()
    {
        Focusable = true;
        var address = DataContext is { } item && Column is { } column ? _grid?.CellAddress(item, column) : null;
        PseudoClasses.Set(":active-cell", address is { } cell && _grid?.ActiveCell == cell);
        PseudoClasses.Set(":cell-selected", address is { } selected && _grid?.IsCellSelected(selected) == true);
        var context = _grid?.EditContext;
        if (context is not null && ReferenceEquals(context.Item, DataContext) && ReferenceEquals(context.Column, Column))
        {
            if (ReferenceEquals(_displayedEdit, context)) return;
            _displayedEdit = context; HorizontalContentAlignment = HorizontalAlignment.Stretch;
            ContentTemplate = Column?.EditTemplate ?? DefaultEditor; Content = context;
            Dispatcher.UIThread.Post(() =>
            {
                if (!ReferenceEquals(_displayedEdit, context)) return;
                this.GetVisualDescendants().OfType<Control>().FirstOrDefault(c => c.Focusable)?.Focus();
            });
        }
        else if (_displayedEdit is not null)
        {
            _displayedEdit = null;
            HorizontalContentAlignment = Column?.Alignment ?? HorizontalAlignment.Left;
            ContentTemplate = Column?.CellTemplate;
            Content = _text is not null ? _text : DataContext;
        }
    }
    private void EditingKeyDown(object? sender, KeyEventArgs e)
    {
        if (_displayedEdit is null || e.Handled) return;
        var source = e.Source as Visual;
        if (source?.FindAncestorOfType<ComboBox>(includeSelf: true) is { IsDropDownOpen: true }) return;
        if (e.Key == Key.Escape) { _grid?.CancelEdit(); e.Handled = true; }
        else if (e.Key == Key.Enter && source?.FindAncestorOfType<TextBox>(includeSelf: true) is not { AcceptsReturn: true })
        {
            var numeric = source?.FindAncestorOfType<NumericField>(includeSelf: true);
            if (numeric is null || numeric.CommitText()) _grid?.CommitEdit();
            e.Handled = true;
        }
    }
    internal bool FlushEditor(DataGridEditContext context)
    {
        if (!ReferenceEquals(_displayedEdit, context)) return true;
        foreach (var numeric in this.GetVisualDescendants().OfType<NumericField>().Where(field => !field.IsReadOnly && field.IsEffectivelyEnabled))
            if (!numeric.CommitText()) { context.ErrorText = "Enter a valid number."; return false; }
        foreach (var control in this.GetVisualDescendants().OfType<Control>())
        {
            if (Avalonia.Controls.DataValidationErrors.GetHasErrors(control)) { context.ErrorText = "Correct the editor's validation errors."; return false; }
            if (AvaloniaControls.Kit.Validation.Validation.GetIsValidating(control)) { context.ErrorText = "Validation is still running."; return false; }
            if (AvaloniaControls.Kit.Validation.Validation.GetError(control) is { Length: > 0 } message) { context.ErrorText = message; return false; }
        }
        return true;
    }
}
