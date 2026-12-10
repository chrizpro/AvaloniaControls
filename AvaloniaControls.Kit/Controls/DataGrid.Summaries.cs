using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Aligned summary cells using the same column widths and pinning as the data rows.</summary>
public sealed class DataGridSummaryCellsPresenter : DataGridCellsPanel
{
    /// <inheritdoc />
    protected override Control CreateCell(DataGridColumn column) => new DataGridCell
    {
        HorizontalContentAlignment = column.Alignment,
        Content = new TextBlock
        {
            Text = column.FormatAggregate((DataContext as DataGridSummaryContext)?.GetValue(column)),
            FontWeight = FontWeight.SemiBold,
        },
    };
    /// <inheritdoc />
    protected override void SyncCell(Control cell, DataGrid grid, bool divided) => (cell as DataGridCell)?.Sync(divided);
    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == DataContextProperty) Rebuild();
    }
}

/// <summary>Header/footer content held within the horizontal viewport.</summary>
public sealed class DataGridViewportPresenter : ContentControl
{
    private DataGrid? _grid;
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(ContentControl);
    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e); _grid = this.FindAncestorOfType<DataGrid>();
        if (_grid is not null) _grid.FeatureStateChanged += StateChanged;
    }
    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_grid is not null) _grid.FeatureStateChanged -= StateChanged;
        _grid = null; base.OnDetachedFromVisualTree(e);
    }
    private void StateChanged(object? sender, EventArgs e) => InvalidateArrange();
    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize) => base.MeasureOverride(new Size(Math.Min(availableSize.Width, _grid?.HorizontalViewport ?? availableSize.Width), availableSize.Height));
    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var result = base.ArrangeOverride(finalSize);
        if (_grid is not null && this.GetVisualChildren().OfType<Control>().FirstOrDefault() is { } child)
            child.Arrange(new Rect(_grid.HorizontalOffset, 0, Math.Min(finalSize.Width, _grid.HorizontalViewport), finalSize.Height));
        return result;
    }
}

/// <summary>Group headers or subtotals adjoining a data row. These never enter the selection model.</summary>
public sealed class DataGridGroupBoundaryPresenter : StackPanel
{
    /// <summary>Defines whether this presenter displays group footers.</summary>
    public static readonly StyledProperty<bool> IsFooterProperty = AvaloniaProperty.Register<DataGridGroupBoundaryPresenter, bool>(nameof(IsFooter));
    /// <summary>False shows headers; true shows subtotals.</summary>
    public bool IsFooter { get => GetValue(IsFooterProperty); set => SetValue(IsFooterProperty, value); }
    private DataGrid? _grid;
    private IReadOnlyList<DataGridRowGroup> _displayed = [];
    private object? _template;
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(StackPanel);
    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e); _grid = this.FindAncestorOfType<DataGrid>();
        if (_grid is not null) _grid.FeatureStateChanged += StateChanged;
        UpdateContent();
    }
    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_grid is not null) _grid.FeatureStateChanged -= StateChanged;
        _grid = null; Children.Clear(); _displayed = []; _template = null;
        base.OnDetachedFromVisualTree(e);
    }
    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == DataContextProperty || change.Property == IsFooterProperty) UpdateContent();
    }
    private void StateChanged(object? sender, EventArgs e) => UpdateContent();
    private void UpdateContent()
    {
        if (_grid is null) return;
        var groups = DataContext is { } item && (!IsFooter || _grid.ShowGroupFooters) ? _grid.GroupBoundaries(item, IsFooter) : [];
        var template = IsFooter ? _grid.GroupFooterTemplate : _grid.GroupHeaderTemplate;
        if (_displayed.SequenceEqual(groups) && ReferenceEquals(_template, template)) return;
        _displayed = groups; _template = template; Children.Clear();
        foreach (var group in groups)
        {
            Control content;
            if (template is not null)
                content = new DataGridViewportPresenter { Content = group, ContentTemplate = template, DataContext = group, Padding = new Thickness(12 + group.Level * 16, 8, 12, 8), HorizontalContentAlignment = HorizontalAlignment.Stretch };
            else if (IsFooter) content = DataGridSummaryPresenter.BuildSummary(group.Summary);
            else content = new DataGridViewportPresenter
            {
                DataContext = group, Padding = new Thickness(12 + group.Level * 16, 10, 12, 10),
                Content = new TextBlock { Text = $"{group.Header} ({group.Items.Count})", FontWeight = FontWeight.SemiBold },
            };
            var border = new Border { Child = content, BorderThickness = new Thickness(0, 1, 0, 1) };
            border.Bind(Border.BackgroundProperty, border.GetResourceObservable("KitBrushSurfaceSunken"));
            border.Bind(Border.BorderBrushProperty, border.GetResourceObservable("KitBrushOutline"));
            // Keep clicks in headers/subtotals out of the adjoining ListBoxItem selection handler.
            border.PointerPressed += (_, e) => e.Handled = true;
            Children.Add(border);
        }
    }
}

/// <summary>Table summaries held below the vertically scrolling data.</summary>
public sealed class DataGridSummaryPresenter : StackPanel
{
    private DataGrid? _grid;
    private IReadOnlyList<DataGridSummaryContext> _displayed = [];
    private object? _template;
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(StackPanel);
    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e); _grid = this.FindAncestorOfType<DataGrid>();
        if (_grid is not null) { _grid.SummariesChanged += StateChanged; _grid.FeatureStateChanged += StateChanged; }
        UpdateContent();
    }
    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_grid is not null) { _grid.SummariesChanged -= StateChanged; _grid.FeatureStateChanged -= StateChanged; }
        _grid = null; Children.Clear(); _displayed = []; _template = null;
        base.OnDetachedFromVisualTree(e);
    }
    private void StateChanged(object? sender, EventArgs e) => UpdateContent();
    private void UpdateContent()
    {
        if (_grid is null || ReferenceEquals(_displayed, _grid.Summaries) && ReferenceEquals(_template, _grid.SummaryTemplate)) return;
        _displayed = _grid.Summaries; _template = _grid.SummaryTemplate; Children.Clear();
        foreach (var summary in _displayed)
        {
            Control content = _grid.SummaryTemplate is { } template
                ? new DataGridViewportPresenter { Content = summary, DataContext = summary, ContentTemplate = template, Padding = new Thickness(12, 8), HorizontalContentAlignment = HorizontalAlignment.Stretch }
                : BuildSummary(summary);
            var border = new Border { Child = content, BorderThickness = new Thickness(0, 1, 0, 0) };
            border.Bind(Border.BackgroundProperty, border.GetResourceObservable("KitBrushSurfaceSunken"));
            border.Bind(Border.BorderBrushProperty, border.GetResourceObservable("KitBrushOutline"));
            Children.Add(border);
        }
    }
    internal static Control BuildSummary(DataGridSummaryContext summary)
    {
        var panel = new StackPanel { DataContext = summary };
        if (!string.IsNullOrEmpty(summary.Header))
            panel.Children.Add(new DataGridViewportPresenter
            {
                Padding = new Thickness(12, 6, 12, 0),
                Content = new TextBlock { Text = $"{summary.Header} · {summary.Items.Count} row(s)", FontWeight = FontWeight.SemiBold },
            });
        panel.Children.Add(new DataGridSummaryCellsPresenter());
        return panel;
    }
}
