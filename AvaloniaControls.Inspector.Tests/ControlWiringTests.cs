using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace AvaloniaControls.Inspector.Tests;

public class ControlWiringTests
{
    private int _handlerCalls;

    [AvaloniaFact]
    public async Task Shows_and_resolves_handler_and_command_metadata_without_invoking_either()
    {
        var vm = new ViewModel();
        var button = new Button { Name = "SaveButton", DataContext = vm };
        EventHandler<RoutedEventArgs> handler = OnSaveClick;
        button.AddHandler(Button.ClickEvent, handler, RoutingStrategies.Bubble, handledEventsToo: true);
        button.Bind(Button.CommandProperty, new Binding(nameof(ViewModel.Save)));
        var sources = new List<SourceLocation>();
        var window = new Window { Content = button };
        window.Show();
        using var attachment = window.AttachInspector(new InspectorOptions
        {
            EnableMcp = true,
            OpenSource = sources.Add
        });
        try
        {
            Dispatcher.UIThread.RunJobs();
            var canExecuteReads = vm.Save.CanExecuteCalls;
            var response = await LiveInspectorTests.Request(new { selector = "#SaveButton" });
            var wiring = response.GetProperty("wiring");
            Assert.True(wiring.GetProperty("instanceHandlersAvailable").GetBoolean());
            var click = Assert.Single(wiring.GetProperty("handlers").EnumerateArray(),
                row => row.GetProperty("event").GetString() == "Button.Click");
            Assert.Equal(nameof(OnSaveClick), click.GetProperty("method").GetString());
            Assert.True(click.GetProperty("handledEventsToo").GetBoolean());
            Assert.Equal("Bubble", click.GetProperty("routes").GetString());
            var command = Assert.Single(wiring.GetProperty("commands").EnumerateArray(),
                row => row.GetProperty("property").GetString() == "Command");
            Assert.True(command.GetProperty("hasCommand").GetBoolean());
            Assert.Contains(nameof(ViewModel.Save), command.GetProperty("binding").GetProperty("description").GetString()!);

            window.OpenInspector();
            var inspector = Assert.Single(window.OwnedWindows.OfType<InspectorWindow>());
            var tree = Assert.Single(inspector.GetVisualDescendants().OfType<TreeView>());
            tree.SelectedItem = Assert.IsType<ControlNode>(tree.Items[0]).Children.Single();
            var tabs = Assert.Single(inspector.GetVisualDescendants().OfType<TabControl>(),
                tab => tab.Items.OfType<TabItem>().Any(item => Equals(item.Header, "Handlers & commands")));
            tabs.SelectedItem = tabs.Items.OfType<TabItem>().Single(item => Equals(item.Header, "Handlers & commands"));
            Dispatcher.UIThread.RunJobs();
            var wiringList = Assert.Single(inspector.GetVisualDescendants().OfType<ListBox>(),
                list => Avalonia.Automation.AutomationProperties.GetName(list) == "Handlers and commands");
            wiringList.SelectedItem = Assert.Single(wiringList.Items,
                row => row?.ToString()?.Contains(nameof(OnSaveClick), StringComparison.Ordinal) == true);

            Click(inspector, "Open handler source");
            Assert.EndsWith("ControlWiringTests.cs", Assert.Single(sources).FilePath);
            Assert.Equal(canExecuteReads, vm.Save.CanExecuteCalls);
            Assert.Equal(0, vm.Save.ExecuteCalls);
            Assert.Equal(0, _handlerCalls);

            button.RemoveHandler(Button.ClickEvent, handler);
            Click(inspector, "Refresh wiring");
            Assert.DoesNotContain(wiringList.Items,
                row => row?.ToString()?.Contains(nameof(OnSaveClick), StringComparison.Ordinal) == true);
        }
        finally
        {
            window.Close();
        }
    }

    private async void OnSaveClick(object? sender, RoutedEventArgs args)
    {
        await Task.Yield();
        _handlerCalls++;
    }

    private static void Click(Window window, string label) =>
        Assert.Single(window.GetVisualDescendants().OfType<Button>(), button => Equals(button.Content, label))
            .RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

    private sealed class ViewModel
    {
        public GuardedCommand Save { get; } = new();
    }

    private sealed class GuardedCommand : ICommand
    {
        public int CanExecuteCalls { get; private set; }
        public int ExecuteCalls { get; private set; }
        public event EventHandler? CanExecuteChanged { add { } remove { } }

        public bool CanExecute(object? parameter)
        {
            CanExecuteCalls++;
            return true;
        }

        public void Execute(object? parameter) => ExecuteCalls++;
    }
}
