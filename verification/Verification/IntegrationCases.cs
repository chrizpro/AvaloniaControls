using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using K = global::AvaloniaControls.Kit.Controls;

namespace AvaloniaControls.Verification;

// Handwritten scenarios survive page regeneration. Add a scenario under any component's name.
public static class IntegrationCases
{
    public static IEnumerable<VerificationCase> For(string component)
    {
        if (component == "Button")
        {
            yield return new("Integration/disabled-command", "Command + IsEnabled", "Scenario", "The command rejects execution; clicking and keyboard activation must not execute it.",
                "control.Command = new SampleCommand(\"Disabled command\", enabled: false);", o => ((K.Button)o).Command = new SampleCommand("Disabled command", enabled: false), o => ((K.Button)o).IsEnabled);
            yield return new("Integration/loading-command", "IsLoading + Command", "Scenario", "Loading state must suppress clicks/command execution; inspect the spinner and label.",
                "control.IsLoading = true; control.Command = new SampleCommand(\"Loading\");", o => { var c = (K.Button)o; c.Command = new SampleCommand("Loading"); c.IsLoading = true; }, o => ((K.Button)o).IsLoading);
        }
        if (component == "Slider")
            yield return new("Integration/range", "IsRange + Value + UpperValue", "Scenario", "Drag both handles, use arrow keys, and confirm the range remains ordered.",
                "control.IsRange = true; control.Value = 20; control.UpperValue = 70;", o => { var c = (K.Slider)o; c.IsRange = true; c.Value = 20; c.UpperValue = 70; }, o => ((K.Slider)o).Range);
        if (component == "TextField")
            yield return new("Integration/two-way", "Text two-way binding", "Scenario", "Typing changes the model; inspect the live model value. Edit the sample to change the model from code.",
                "control.DataContext = new TextModel(); control.Bind(TextBox.TextProperty, new Binding(\"Text\") { Mode = BindingMode.TwoWay });", o => { var c = (K.TextField)o; c.DataContext = new TextModel(); c.Bind(TextBox.TextProperty, new Binding("Text") { Mode = BindingMode.TwoWay }); }, o => ((TextModel)((K.TextField)o).DataContext!).Text);
        if (component == "DataGrid")
            yield return new("Integration/paging-selection", "PageSize + SelectionMode + IsStriped", "Scenario", "Select rows, change pages, and inspect selection persistence and striping.",
                "control.PageSize = 2; control.SelectionMode = DataGridSelectionMode.Multiple; control.IsStriped = true;", o => { var c = (K.DataGrid)o; c.PageSize = 2; c.SelectionMode = K.DataGridSelectionMode.Multiple; c.IsStriped = true; }, o => ((K.DataGrid)o).SelectedItem);
        if (component == "Calendar")
            yield return new("Integration/date-range", "SelectionMode + RangeStart + RangeEnd", "Scenario", "Check the range highlight, then choose another range with pointer/touch and keyboard.",
                "control.SelectionMode = DateSelectionMode.Range; control.RangeStart = 2026-10-05; control.RangeEnd = 2026-10-09;", o => { var c = (K.Calendar)o; c.SelectionMode = K.DateSelectionMode.Range; c.RangeStart = new DateTimeOffset(2026, 10, 5, 0, 0, 0, TimeSpan.Zero); c.RangeEnd = c.RangeStart.Value.AddDays(4); }, o => ((K.Calendar)o).RangeEnd);
    }
    public sealed class TextModel : AvaloniaObject
    {
        public static readonly StyledProperty<string> TextProperty = AvaloniaProperty.Register<TextModel, string>(nameof(Text), "Edit this bound value");
        public string Text { get => GetValue(TextProperty); set => SetValue(TextProperty, value); }
    }
}
