using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Layout;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Stages typed column constraints; Apply replaces the accepted filter, Clear removes it.</summary>
public class ColumnFilterEditor : UserControl
{
    /// <summary>Identifies column property.</summary>
    public static readonly StyledProperty<DataGridColumn?> ColumnProperty = AvaloniaProperty.Register<ColumnFilterEditor, DataGridColumn?>(nameof(Column));
    /// <summary>Provides column.</summary>
    public DataGridColumn? Column { get => GetValue(ColumnProperty); set => SetValue(ColumnProperty, value); }
    /// <summary>Provides column filter editor.</summary>
    public event EventHandler? Applied;
    /// <summary>Provides column filter editor.</summary>
    public event EventHandler? Cleared;
    private readonly StackPanel _rules = new() { Spacing = 8 };
    private readonly ComboBox _join = new() { ItemsSource = Enum.GetValues<FilterJoin>(), SelectedIndex = 0, MinWidth = 100 };
    private readonly TextBlock _error = new() { TextWrapping = Avalonia.Media.TextWrapping.Wrap };
    private readonly List<RuleEditor> _editors = [];
    /// <summary>Provides column filter editor.</summary>
    public ColumnFilterEditor()
    {
        var body = new StackPanel { Spacing = 8, Margin = new Thickness(12), MinWidth = 280 };
        body.Children.Add(new TextBlock { Text = "Match constraints" }); body.Children.Add(_join); body.Children.Add(_rules); body.Children.Add(_error);
        var actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
        var add = new Button { Content = "Add rule" }; var apply = new Button { Content = "Apply" }; var clear = new Button { Content = "Clear" };
        add.Click += (_, _) => { if (Column is { } column && _editors.Count < 16) AddRule(column, null); };
        apply.Click += (_, _) => Apply(); clear.Click += (_, _) => Clear();
        actions.Children.Add(add); actions.Children.Add(apply); actions.Children.Add(clear); body.Children.Add(actions); Content = body;
        Avalonia.Automation.AutomationProperties.SetName(_join, "Combine constraints with AND or OR");
        Avalonia.Automation.AutomationProperties.SetLiveSetting(_error, Avalonia.Automation.AutomationLiveSetting.Polite);
    }
    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property != ColumnProperty) return;
        _rules.Children.Clear(); _editors.Clear(); _error.Text = null;
        if (Column is not { } column) return;
        _join.SelectedItem = column.FilterCriteria?.Join ?? FilterJoin.And;
        foreach (var rule in column.FilterCriteria?.Rules ?? []) AddRule(column, rule);
        if (_editors.Count == 0) AddRule(column, null);
    }
    private void AddRule(DataGridColumn column, FilterRule? rule)
    {
        var editor = new RuleEditor(column, rule); var row = new StackPanel { Spacing = 4 };
        var remove = new Button { Content = "Remove rule" }; remove.Click += (_, _) => { _editors.Remove(editor); _rules.Children.Remove(row); };
        row.Children.Add(editor); row.Children.Add(remove); _editors.Add(editor); _rules.Children.Add(row);
    }
    /// <summary>Provides apply.</summary>
    public bool Apply()
    {
        if (!IsEffectivelyEnabled || Column is not { } column) return false;
        try
        {
            var criteria = new ColumnFilter(_join.SelectedItem is FilterJoin join ? join : FilterJoin.And, _editors.Select(editor => editor.Read()).ToArray());
            if (criteria.Validate() is { } error) { _error.Text = error; return false; }
            column.SetCurrentValue(DataGridColumn.FilterCriteriaProperty, criteria.Rules.Count == 0 ? null : criteria);
            _error.Text = null; Applied?.Invoke(this, EventArgs.Empty); return true;
        }
        catch (Exception error) when (error is FormatException or OverflowException or ArgumentException) { _error.Text = error.Message; return false; }
    }
    /// <summary>Provides clear.</summary>
    public void Clear()
    {
        if (!IsEffectivelyEnabled || Column is not { } column) return;
        column.SetCurrentValue(DataGridColumn.FilterCriteriaProperty, null); _rules.Children.Clear(); _editors.Clear(); AddRule(column, null); _error.Text = null; Cleared?.Invoke(this, EventArgs.Empty);
    }
    private sealed class RuleEditor : StackPanel
    {
        private readonly DataGridColumn _column;
        private readonly ComboBox _operation, _choices;
        private readonly TextField _value = new(), _upper = new();
        internal RuleEditor(DataGridColumn column, FilterRule? rule)
        {
            _column = column; Spacing = 4;
            var choices = column.FilterChoices ?? (column.FilterValueKind == FilterValueKind.Boolean ? new[] { new FilterChoice("True", new(FilterValueKind.Boolean, Boolean: true)), new FilterChoice("False", new(FilterValueKind.Boolean, Boolean: false)) } : null);
            var operations = choices is not null ? new[] { FilterOperator.Equal, FilterOperator.NotEqual, FilterOperator.IsEmpty, FilterOperator.IsNotEmpty } : Enum.GetValues<FilterOperator>().Where(op => column.FilterValueKind == FilterValueKind.Text || op is not (FilterOperator.Contains or FilterOperator.StartsWith or FilterOperator.EndsWith)).ToArray();
            _operation = new ComboBox { ItemsSource = operations, SelectedItem = rule?.Operator ?? (column.FilterValueKind == FilterValueKind.Text && choices is null ? FilterOperator.Contains : FilterOperator.Equal) };
            _choices = new ComboBox { ItemsSource = choices, ItemTemplate = new FuncDataTemplate<FilterChoice>((choice, _) => new TextBlock { Text = choice?.Label }), IsVisible = choices is not null };
            _choices.SelectedItem = choices?.FirstOrDefault(choice => choice.Value == rule?.Value) ?? choices?.FirstOrDefault();
            _value.Watermark = column.FilterValueKind switch { FilterValueKind.Date => "yyyy-MM-dd", FilterValueKind.Timestamp => "ISO timestamp with offset", FilterValueKind.Time => "hh:mm:ss", FilterValueKind.Number => "Number (decimal point: .)", _ => "Value" };
            _upper.Watermark = "Inclusive upper bound"; _value.Text = OperandText(rule?.Value); _upper.Text = OperandText(rule?.UpperBound);
            _value.IsVisible = choices is null; Children.Add(_operation); Children.Add(_choices); Children.Add(_value); Children.Add(_upper);
            _operation.SelectionChanged += (_, _) => UpdateVisibility(); UpdateVisibility();
            Avalonia.Automation.AutomationProperties.SetName(_operation, "Filter comparison");
            Avalonia.Automation.AutomationProperties.SetName(_choices, "Filter value");
            Avalonia.Automation.AutomationProperties.SetName(_value, "Filter value or lower bound"); Avalonia.Automation.AutomationProperties.SetName(_upper, "Filter upper bound");
        }
        private void UpdateVisibility()
        {
            var op = _operation.SelectedItem is FilterOperator operation ? operation : FilterOperator.Equal;
            var needsValue = op is not (FilterOperator.IsEmpty or FilterOperator.IsNotEmpty);
            _value.IsVisible = needsValue && _choices.ItemsSource is null; _choices.IsVisible = needsValue && _choices.ItemsSource is not null; _upper.IsVisible = op == FilterOperator.Between;
        }
        private static string OperandText(FilterValue? value) => value?.Text ?? value?.Number?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? value?.Boolean?.ToString() ?? "";
        internal FilterRule Read()
        {
            var op = _operation.SelectedItem is FilterOperator operation ? operation : FilterOperator.Equal;
            if (op is FilterOperator.IsEmpty or FilterOperator.IsNotEmpty) return new(op);
            var value = _choices.SelectedItem is FilterChoice choice ? choice.Value : FilterValue.Parse(_column.FilterValueKind, _value.Text ?? "");
            return new(op, value, op == FilterOperator.Between ? FilterValue.Parse(_column.FilterValueKind, _upper.Text ?? "") : null);
        }
    }
}
