using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace AvaloniaControls.Inspector.Tests;

public class DeepInspectionTests
{
    [AvaloniaFact]
    public void Nested_data_context_objects_and_collections_can_be_opened_edited_and_left()
    {
        var order = new Order();
        var text = new TextBlock { DataContext = order };
        using var session = new InspectionSession(text);
        session.Select(text);
        var customer = session.GetState().Single(row => row.Name == nameof(Order.Customer));
        Assert.True(customer.CanInspect);
        Assert.False(session.GetState().Single(row => row.Name == nameof(Order.Number)).CanInspect);

        Assert.True(session.InspectState(customer));
        Assert.Equal(["Order", "Customer"], session.StatePath);
        var name = session.GetState().Single(row => row.Name == nameof(Customer.Name));
        Assert.True(session.TryEditState(name, "Grace", out var error), error);
        Assert.Equal("Grace", order.Customer.Name);
        var watch = Assert.IsType<InspectionWatch>(session.PinState(session.GetState().Single(row => row.Name == nameof(Customer.Name))));
        order.Customer.Name = "Ada";
        Assert.Equal("Ada", watch.Value);

        Assert.True(session.InspectState(session.GetState().Single(row => row.Name == nameof(Customer.Address))));
        Assert.Equal("Leeds", session.GetState().Single(row => row.Name == nameof(Address.City)).Value);
        session.StateBack();
        Assert.Equal(["Order", "Customer"], session.StatePath);
        session.StateBack();
        Assert.Equal(["Order"], session.StatePath);

        Assert.True(session.InspectState(session.GetState().Single(row => row.Name == nameof(Order.Tags))));
        var items = session.GetState();
        Assert.Equal(["[0]", "[1]"], items.Select(row => row.Name));
        Assert.Equal("gift", items[1].Value);
        Assert.All(items, row => Assert.False(row.CanEdit));

        text.DataContext = new Order();
        Assert.Equal(["Order"], session.StatePath);
    }

    [AvaloniaFact]
    public void Data_context_tab_opens_a_member_and_goes_back()
    {
        var (window, inspector) = Open(new TextBlock { Name = "Label", DataContext = new Order() });
        try
        {
            var tree = Assert.Single(inspector.GetVisualDescendants().OfType<TreeView>());
            tree.SelectedItem = tree.ItemsSource!.Cast<ControlNode>().SelectMany(Flatten).Single(node => node.Control.Name == "Label");
            SelectTab(inspector, "DataContext");
            var state = StateList(inspector);
            state.SelectedItem = state.Items.OfType<StateValue>().Single(row => row.Name == nameof(Order.Customer));
            PolishTests.Click(inspector, "Open");
            Dispatcher.UIThread.RunJobs();
            Assert.Contains(StateList(inspector).Items.OfType<StateValue>(), row => row.Name == nameof(Customer.Name));
            Assert.Contains(inspector.GetVisualDescendants().OfType<TextBlock>(), block => block.Text == "Order › Customer");
            PolishTests.Click(inspector, "Back");
            Dispatcher.UIThread.RunJobs();
            Assert.Contains(StateList(inspector).Items.OfType<StateValue>(), row => row.Name == nameof(Order.Customer));
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Open_popups_and_flyouts_appear_in_the_tree_and_can_be_picked()
    {
        var anchor = new Button { Name = "Anchor", Content = "Anchor" };
        var inPopup = new Border { Name = "InPopup", Width = 60, Height = 40, Background = Brushes.Red };
        var popup = new Popup { PlacementTarget = anchor, Child = inPopup };
        var menu = new Button { Name = "Menu", Content = "Menu", Flyout = new Flyout { Content = new TextBlock { Name = "FlyoutText", Text = "Hi" } } };
        var window = new Window { Width = 400, Height = 300, Content = new StackPanel { Children = { anchor, menu, popup } } };
        window.Show();
        popup.IsOpen = true;
        menu.Flyout!.ShowAt(menu);
        Dispatcher.UIThread.RunJobs();
        window.OpenInspector();
        var inspector = Assert.Single(window.OwnedWindows.OfType<InspectorWindow>());
        try
        {
            var tree = Assert.Single(inspector.GetVisualDescendants().OfType<TreeView>());
            IEnumerable<ControlNode> Nodes() => tree.ItemsSource!.Cast<ControlNode>().SelectMany(Flatten);
            Assert.Contains(Nodes(), node => node.Control == inPopup);
            Assert.Contains(Nodes(), node => node.Control.Name == "FlyoutText");
            var mode = Assert.Single(inspector.GetVisualDescendants().OfType<ComboBox>(), box => box.Items.Contains(InspectionTree.Visual));
            mode.SelectedItem = InspectionTree.Visual;
            Assert.Contains(Nodes(), node => node.Control == inPopup);
            Assert.Contains(Nodes(), node => node.Control.Name == "FlyoutText");

            var pick = Assert.Single(inspector.GetVisualDescendants().OfType<ToggleButton>(), b => Equals(b.Content, "Pick control"));
            pick.IsChecked = true;
            var root = Assert.IsAssignableFrom<TopLevel>(TopLevel.GetTopLevel(inPopup));
            var point = inPopup.TranslatePoint(new Point(10, 10), root)!.Value;
            // Hover first, as a person does: the picker's own highlight must not swallow the click.
            root.MouseMove(point);
            Dispatcher.UIThread.RunJobs();
            root.MouseDown(point, MouseButton.Left);
            root.MouseUp(point, MouseButton.Left);
            Dispatcher.UIThread.RunJobs();
            Assert.False(pick.IsChecked);
            Assert.Same(inPopup, (tree.SelectedItem as ControlNode)?.Control);

            popup.IsOpen = false;
            WorkbenchFeatureTests.WaitFor(() => !Nodes().Any(node => node.Control == inPopup));
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public async Task Screenshot_of_the_selected_control_goes_to_the_clipboard()
    {
        var card = new Border { Name = "Card", Width = 40, Height = 30, Background = Brushes.Red };
        var (window, inspector) = Open(new StackPanel { Children = { card } });
        try
        {
            var tree = Assert.Single(inspector.GetVisualDescendants().OfType<TreeView>());
            tree.SelectedItem = tree.ItemsSource!.Cast<ControlNode>().SelectMany(Flatten).Single(node => node.Control == card);
            var copy = tree.ContextMenu!.Items.OfType<MenuItem>().Single(item => Equals(item.Header, "Copy screenshot"));
            copy.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
            Dispatcher.UIThread.RunJobs();
            using var bitmap = Assert.IsAssignableFrom<Bitmap>(await inspector.Clipboard!.TryGetBitmapAsync());
            Assert.Equal(new PixelSize(40, 30), bitmap.PixelSize);
            var pixels = new byte[40 * 30 * 4];
            unsafe
            {
                fixed (byte* buffer = pixels)
                    bitmap.CopyPixels(new PixelRect(0, 0, 40, 30), (nint)buffer, pixels.Length, 40 * 4);
            }
            var center = (15 * 40 + 20) * 4;
            // Bgra8888: blue, green, red, alpha.
            Assert.Equal((0, 0, 255), (pixels[center], pixels[center + 1], pixels[center + 2]));
        }
        finally { window.Close(); }
    }

    private static (Window, InspectorWindow) Open(Control content)
    {
        var window = new Window { Content = content, Width = 400, Height = 300 };
        window.Show();
        window.OpenInspector();
        return (window, Assert.Single(window.OwnedWindows.OfType<InspectorWindow>()));
    }

    private static ListBox StateList(Window inspector) =>
        Assert.Single(inspector.GetVisualDescendants().OfType<ListBox>(), list => list.Items.OfType<StateValue>().Any());

    private static void SelectTab(Window inspector, string header)
    {
        var tabs = inspector.GetVisualDescendants().OfType<TabControl>().First(t => t.Items.OfType<TabItem>().Any(i => Equals(i.Header, header)));
        tabs.SelectedItem = tabs.Items.OfType<TabItem>().Single(i => Equals(i.Header, header));
        Dispatcher.UIThread.RunJobs();
        inspector.UpdateLayout();
    }

    private static IEnumerable<ControlNode> Flatten(ControlNode node) => new[] { node }.Concat(node.Children.SelectMany(Flatten));

    public sealed class Order
    {
        public int Number { get; set; } = 7;
        public Customer Customer { get; } = new();
        public List<string> Tags { get; } = ["new", "gift"];
    }

    public sealed class Customer : INotifyPropertyChanged
    {
        private string _name = "Ada";
        public event PropertyChangedEventHandler? PropertyChanged;
        public string Name { get => _name; set { _name = value; PropertyChanged?.Invoke(this, new(nameof(Name))); } }
        public Address Address { get; } = new();
    }

    public sealed class Address
    {
        public string City { get; set; } = "Leeds";
    }
}
