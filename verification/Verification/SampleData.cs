using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Styling;
using AvaloniaControls.Kit.Controls;
using K = global::AvaloniaControls.Kit.Controls;

namespace AvaloniaControls.Verification;

public sealed record SampleRow(string Name, double Amount, string Group)
{
    public override string ToString() => Name;
}

public sealed class SampleCommand(string name, bool enabled = true) : ICommand
{
    public event EventHandler? CanExecuteChanged { add { } remove { } }
    public bool CanExecute(object? parameter) => enabled;
    public void Execute(object? parameter) => SampleData.Log($"{name}.Execute({parameter ?? "null"})");
}

public static class SampleData
{
    public static Action<string> Log { get; set; } = _ => { };
    public static ObservableCollection<SampleRow> Rows() => [new("Alpha", 25, "Group A"), new("Beta", 42, "Group B"), new("Gamma", 18, "Group A"), new("Delta", 73, "Group B")];
    public static Control Icon() => new TextBlock { Text = "★", Foreground = Brushes.Coral };
    public static Control Pane(string text, IBrush brush) => new Border { Background = brush, Padding = new Thickness(20), Child = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap } };
    public static IDataTemplate ItemTemplate() => new FuncDataTemplate<object>((item, _) => new TextBlock { Text = $"Custom template: {item}", Margin = new Thickness(8), Foreground = Brushes.Coral });
    public static IControlTemplate ControlTemplate(TemplatedControl control) => new DecoratedTemplate(control.Template);
    public static ControlTheme Theme(StyledElement control) => new(control.StyleKey)
    {
        BasedOn = control.Theme ?? control.FindResource(control.StyleKey) as ControlTheme,
        Setters = { new Setter(Visual.OpacityProperty, 0.6d) }
    };
    private sealed class DecoratedTemplate(IControlTemplate? original) : IControlTemplate
    {
        public TemplateResult<Control> Build(TemplatedControl control)
        {
            var built = original?.Build(control);
            return new TemplateResult<Control>(new Border
            {
                BorderBrush = Brushes.Coral, BorderThickness = new Thickness(3), Padding = new Thickness(4),
                Child = built?.Result ?? new TextBlock { Text = "Consumer-provided template" }
            }, built?.NameScope ?? new NameScope());
        }
    }
    public static IImage Image() => new DrawingImage(new GeometryDrawing { Brush = Brushes.Coral, Geometry = Geometry.Parse("M0,0 L64,0 L64,64 L0,64 Z") });
    public static DataGridPage DataPage() => new(Rows().Cast<object>().ToArray(), 4);
    public static HierarchyModel Hierarchy()
    {
        var model = new HierarchyModel();
        var root = new HierarchyNode("root", "Root");
        root.Children.Add(new HierarchyNode("a", "Alpha")); root.Children.Add(new HierarchyNode("b", "Beta"));
        model.Roots.Add(root); model.ExpandedKeys.Add("root"); model.Refresh();
        return model;
    }
    public static DataCollectionModel CollectionModel() => new() { ItemsSource = Rows(), SearchTextSelector = item => ((SampleRow)item).Name, ValueSelector = (item, key) => key == "Amount" ? ((SampleRow)item).Amount : ((SampleRow)item).Name };
    public static K.Form Form()
    {
        var field = new K.TextField { Name = "Email", Label = "Email", Text = "invalid" };
        global::AvaloniaControls.Kit.Validation.Validation.SetRule(field, "required|email");
        var form = new K.Form { Content = new StackPanel { Spacing = 12, Children = { field, new K.ValidationSummary() } } };
        return form;
    }
}

