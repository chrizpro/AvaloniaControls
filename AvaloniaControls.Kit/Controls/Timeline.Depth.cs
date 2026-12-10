using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Controls.Primitives;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Provides timeline. depth.</summary>
public enum TimelineAlignment
{
    /// <summary>Right.</summary>
    Right,
    /// <summary>Left.</summary>
    Left,
    /// <summary>Alternate.</summary>
    Alternate,
    /// <summary>AlternateReverse.</summary>
    AlternateReverse,
}
/// <summary>Provides timeline. depth.</summary>
public partial class Timeline
{
    /// <summary>Identifies the Alignment property.</summary>
    public static readonly StyledProperty<TimelineAlignment> AlignmentProperty = AvaloniaProperty.Register<Timeline, TimelineAlignment>(nameof(Alignment));
    /// <summary>Provides alignment.</summary>
    public TimelineAlignment Alignment { get => GetValue(AlignmentProperty); set => SetValue(AlignmentProperty, value); }
}
/// <summary>Provides timeline. depth.</summary>
public partial class TimelineItem
{
    private Grid? _timelineLayout;
    private Grid? _markerGrid;
    private bool _horizontalLayout;
    private TimelineAlignment _timelineAlignment;
    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    { base.OnApplyTemplate(e); _timelineLayout = e.NameScope.Find<Grid>("PART_TimelineLayout"); _markerGrid = e.NameScope.Find<Grid>("PART_MarkerGrid"); UpdateTimelineLayout(); }
    private void UpdateTimelineLayout(bool horizontal) { _horizontalLayout = horizontal; UpdateTimelineLayout(); }
    private void UpdateTimelineLayout()
    {
        if (_timelineLayout is null) return;

        // A stepper across the page is one column of two rows: the marker and its line, then the text.
        // Marker and line share a row, the line filling what the marker leaves.
        if (_horizontalLayout)
        {
            _timelineLayout.ColumnDefinitions = new ColumnDefinitions("*");
            _timelineLayout.RowDefinitions = new RowDefinitions("Auto,Auto");
            if (_markerGrid is not null) { _markerGrid.ColumnDefinitions = new ColumnDefinitions("Auto,*"); _markerGrid.RowDefinitions = new RowDefinitions("Auto"); }
            return;
        }

        _timelineLayout.RowDefinitions = new RowDefinitions();
        if (_markerGrid is not null) { _markerGrid.ColumnDefinitions = new ColumnDefinitions(); _markerGrid.RowDefinitions = new RowDefinitions("Auto,*"); }
        _timelineLayout.ColumnDefinitions = new ColumnDefinitions(_timelineAlignment is TimelineAlignment.Alternate or TimelineAlignment.AlternateReverse ? "*,Auto,*" : _timelineAlignment == TimelineAlignment.Left ? "*,Auto,Auto" : "Auto,Auto,*");
    }
    /// <summary>Identifies the OppositeContent property.</summary>
    public static readonly StyledProperty<object?> OppositeContentProperty = AvaloniaProperty.Register<TimelineItem, object?>(nameof(OppositeContent));
    /// <summary>Identifies the OppositeContentTemplate property.</summary>
    public static readonly StyledProperty<IDataTemplate?> OppositeContentTemplateProperty = AvaloniaProperty.Register<TimelineItem, IDataTemplate?>(nameof(OppositeContentTemplate));
    /// <summary>Provides opposite content.</summary>
    public object? OppositeContent { get => GetValue(OppositeContentProperty); set => SetValue(OppositeContentProperty, value); }
    /// <summary>Provides opposite content template.</summary>
    public IDataTemplate? OppositeContentTemplate { get => GetValue(OppositeContentTemplateProperty); set => SetValue(OppositeContentTemplateProperty, value); }
    private void UpdateOpposite() => PseudoClasses.Set(":has-opposite", OppositeContent is not null);
    internal void SyncPosition(int index, TimelineAlignment alignment)
    {
        _timelineAlignment = alignment; UpdateTimelineLayout();
        PseudoClasses.Set(":alternate", alignment is TimelineAlignment.Alternate or TimelineAlignment.AlternateReverse);
        PseudoClasses.Set(":left", alignment == TimelineAlignment.Left || alignment == TimelineAlignment.Alternate && index % 2 == 1 || alignment == TimelineAlignment.AlternateReverse && index % 2 == 0);
    }
}
