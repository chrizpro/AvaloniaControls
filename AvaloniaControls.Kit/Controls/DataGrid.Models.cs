using System.ComponentModel;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls.Templates;

namespace AvaloniaControls.Kit.Controls;

/// <summary>The edge at which a column remains during horizontal scrolling.</summary>
public enum DataGridFrozenPosition
{
    /// <summary>Scroll normally.</summary>
    None,
    /// <summary>Pin to the left edge.</summary>
    Left,
    /// <summary>Pin to the right edge.</summary>
    Right,
}
/// <summary>A built-in row-selection control.</summary>
public enum DataGridSelectionControl
{
    /// <summary>Ordinary cell content.</summary>
    None,
    /// <summary>Checkboxes with a current-page select-all header.</summary>
    CheckBox,
    /// <summary>Radio buttons selecting one row.</summary>
    RadioButton,
}
/// <summary>A spanning header above referenced columns or nested groups.</summary>
public sealed class DataGridColumnGroup : AvaloniaObject
{
    /// <summary>Defines the header content.</summary>
    public static readonly StyledProperty<object?> HeaderProperty = AvaloniaProperty.Register<DataGridColumnGroup, object?>(nameof(Header));
    /// <summary>Spanning header content.</summary>
    public object? Header { get => GetValue(HeaderProperty); set => SetValue(HeaderProperty, value); }
    /// <summary>Defines a reusable template for group header data.</summary>
    public static readonly StyledProperty<IDataTemplate?> HeaderTemplateProperty = AvaloniaProperty.Register<DataGridColumnGroup, IDataTemplate?>(nameof(HeaderTemplate));
    /// <summary>Builds custom header controls separately for each visible span.</summary>
    public IDataTemplate? HeaderTemplate { get => GetValue(HeaderTemplateProperty); set => SetValue(HeaderTemplateProperty, value); }
    /// <summary>Columns referenced from DataGrid.Columns.</summary>
    public AvaloniaList<DataGridColumn> Columns { get; } = [];
    /// <summary>Nested header groups.</summary>
    public AvaloniaList<DataGridColumnGroup> Groups { get; } = [];
}
/// <summary>A single-cell draft. Editor templates bind Value rather than mutate the row.</summary>
public sealed class DataGridEditContext : AvaloniaObject
{
    private readonly DataGrid _grid;
    internal DataGridEditContext(DataGrid grid, object item, DataGridColumn column, object? value)
    { _grid = grid; Item = item; Column = column; OriginalValue = value; Value = value; }
    /// <summary>Defines the two-way draft.</summary>
    public static readonly StyledProperty<object?> ValueProperty = AvaloniaProperty.Register<DataGridEditContext, object?>(nameof(Value), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    /// <summary>Defines validation feedback.</summary>
    public static readonly StyledProperty<string?> ErrorTextProperty = AvaloniaProperty.Register<DataGridEditContext, string?>(nameof(ErrorText));
    /// <summary>The row item.</summary>
    public object Item { get; }
    /// <summary>The edited column.</summary>
    public DataGridColumn Column { get; }
    /// <summary>The value before editing.</summary>
    public object? OriginalValue { get; }
    /// <summary>Staged value; changing it never calls the column setter.</summary>
    public object? Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    /// <summary>Validation message on a rejected commit.</summary>
    public string? ErrorText { get => GetValue(ErrorTextProperty); set => SetValue(ErrorTextProperty, value); }
    /// <summary>Commits this context if it is still active.</summary>
    public bool Commit() => ReferenceEquals(_grid.EditContext, this) && _grid.CommitEdit();
    /// <summary>Cancels this context if it is still active.</summary>
    public bool Cancel() => ReferenceEquals(_grid.EditContext, this) && _grid.CancelEdit();
}
/// <summary>Cell edit event. Starting/committing handlers can cancel the operation.</summary>
public sealed class DataGridCellEditEventArgs(DataGridEditContext context) : CancelEventArgs
{
    /// <summary>The row, column, draft, original value, and error feedback.</summary>
    public DataGridEditContext Context { get; } = context;
}

public partial class DataGridColumn
{
    /// <summary>Defines freezing.</summary>
    public static readonly StyledProperty<DataGridFrozenPosition> FrozenPositionProperty = AvaloniaProperty.Register<DataGridColumn, DataGridFrozenPosition>(nameof(FrozenPosition));
    /// <summary>Defines edit permission.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty = AvaloniaProperty.Register<DataGridColumn, bool>(nameof(IsReadOnly), true);
    /// <summary>Defines the draft editor template.</summary>
    public static readonly StyledProperty<IDataTemplate?> EditTemplateProperty = AvaloniaProperty.Register<DataGridColumn, IDataTemplate?>(nameof(EditTemplate));
    /// <summary>Defines custom leaf-header content.</summary>
    public static readonly StyledProperty<IDataTemplate?> HeaderTemplateProperty = AvaloniaProperty.Register<DataGridColumn, IDataTemplate?>(nameof(HeaderTemplate));
    /// <summary>Defines row expansion affordance.</summary>
    public static readonly StyledProperty<bool> IsRowExpanderProperty = AvaloniaProperty.Register<DataGridColumn, bool>(nameof(IsRowExpander));
    /// <summary>Defines a selection control.</summary>
    public static readonly StyledProperty<DataGridSelectionControl> SelectionControlProperty = AvaloniaProperty.Register<DataGridColumn, DataGridSelectionControl>(nameof(SelectionControl));
    /// <summary>Left, Right, or None; column order is preserved within each region.</summary>
    public DataGridFrozenPosition FrozenPosition { get => GetValue(FrozenPositionProperty); set => SetValue(FrozenPositionProperty, value); }
    /// <summary>Blocks editing. A ValueSetter is also required for writable cells.</summary>
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }
    /// <summary>Editor with DataGridEditContext as DataContext; null uses a text field.</summary>
    public IDataTemplate? EditTemplate { get => GetValue(EditTemplateProperty); set => SetValue(EditTemplateProperty, value); }
    /// <summary>Builds a header from Header data, leaving sorting and resizing intact.</summary>
    public IDataTemplate? HeaderTemplate { get => GetValue(HeaderTemplateProperty); set => SetValue(HeaderTemplateProperty, value); }
    /// <summary>Displays a details toggle instead of ordinary cell content.</summary>
    public bool IsRowExpander { get => GetValue(IsRowExpanderProperty); set => SetValue(IsRowExpanderProperty, value); }
    /// <summary>Selection checkbox/radio, independent of boolean fields in the row model.</summary>
    public DataGridSelectionControl SelectionControl { get => GetValue(SelectionControlProperty); set => SetValue(SelectionControlProperty, value); }
    /// <summary>Writes a validated draft. Explicit callback avoids reflection on trimmed applications.</summary>
    public Action<object, object?>? ValueSetter { get; set; }
    /// <summary>Returns an error message, or null to accept the proposed row/value pair.</summary>
    public Func<object, object?, string?>? EditValidator { get; set; }
}
