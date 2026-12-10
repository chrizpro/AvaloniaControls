using System.Reflection;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;

namespace AvaloniaControls.Inspector;

public sealed partial class InspectorWindow
{
    private readonly ListBox _wiring = new();
    private readonly TextBlock _wiringStatus = new() { TextWrapping = Avalonia.Media.TextWrapping.Wrap };
    private Button? _handlerSource;

    private sealed record WiringRow(string Name, string Target, string Details, MethodInfo? Method = null);

    private Control BuildWiring()
    {
        AutomationProperties.SetName(_wiring, "Handlers and commands");
        _wiring.ItemTemplate = RowTemplate<WiringRow>(row =>
        {
            var target = RowText(row.Target, "inspector-value");
            var details = RowText(row.Details, "inspector-muted");
            return new StackPanel { Spacing = 2, Children = { ValueRow(row.Name, target), details } };
        });

        _handlerSource = Action("Open handler source", OpenHandlerSource);
        _handlerSource.IsEnabled = false;
        _wiring.SelectionChanged += (_, _) =>
            _handlerSource.IsEnabled = _wiring.SelectedItem is WiringRow { Method: not null };

        var footer = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("*,Auto"), ColumnSpacing = 10, Margin = new Avalonia.Thickness(0, 8, 0, 0)
        };
        footer.Children.Add(StyleText(_wiringStatus, "inspector-muted"));
        Place(footer, Actions(Action("Refresh wiring", RefreshWiring), _handlerSource), column: 1);
        var view = new Grid { RowDefinitions = new RowDefinitions("*,Auto") };
        view.Children.Add(WithEmptyState(_wiring, "No handler or command wiring to show."));
        Place(view, footer, row: 1);
        return view;
    }

    private void RefreshWiring()
    {
        if (_closed || _handlerSource == null || _tabs.SelectedItem is not TabItem { Header: "Handlers & commands" }) return;

        var snapshot = _session.Selected is { } selected ? ControlWiring.Inspect(selected) : null;
        var rows = new List<WiringRow>();
        if (snapshot != null)
        {
            rows.AddRange(snapshot.Handlers.Select(handler => new WiringRow(handler.Event,
                $"{handler.DeclaringType}.{handler.Method}",
                $"Instance handler | {handler.Routes}" + (handler.HandledEventsToo ? " | Receives handled events" : ""),
                handler.SourceMethod)));
            rows.AddRange(snapshot.Commands.Select(command => new WiringRow(command.Property,
                command.Binding?.Description ?? command.CommandType ?? (command.HasCommand == false ? "Unassigned" : "Value unavailable"),
                string.Join(" | ", new[]
                {
                    "Command property", command.Source,
                    command.Binding?.Description != null ? command.CommandType : null,
                    command.Binding?.ErrorType is "Error" or "DataValidationError" ? command.Binding.ErrorType : null
                }.OfType<string>()))));
        }

        _wiringStatus.Text = snapshot switch
        {
            null => "Select a control to see its wiring.",
            { InstanceHandlersAvailable: false } => "Instance handler metadata is unavailable in this Avalonia runtime.",
            { Truncated: true } => "Showing the first 64 handlers and 16 command properties.",
            _ => "Instance routed handlers and registered command properties."
        };
        if (_wiring.ItemsSource is IEnumerable<WiringRow> existing && existing.SequenceEqual(rows)) return;
        var previous = _wiring.SelectedItem as WiringRow;
        _wiring.ItemsSource = rows;
        _wiring.SelectedItem = rows.FirstOrDefault(row => row == previous);
    }

    private void OpenHandlerSource()
    {
        if (_wiring.SelectedItem is not WiringRow { Method: { } method }) return;
        var resolution = _source.ResolveHandler(method);
        if (resolution.Location is not { } location)
        {
            _status.Text = resolution.Error;
            return;
        }

        _status.Text = _source.TryOpen(location, out var error)
            ? $"Opened {location.FilePath}:{location.Line}:{location.Column}" : error;
    }
}
