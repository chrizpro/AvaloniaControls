using System.Reflection;
using System.Text;
using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

var assembly = typeof(AvaloniaControls.Kit.Controls.Button).Assembly;
var types = assembly.GetExportedTypes().Where(t => !t.IsAbstract && !t.ContainsGenericParameters &&
    (typeof(Control).IsAssignableFrom(t) || typeof(FlyoutBase).IsAssignableFrom(t)))
    .OrderBy(t => t.Name).ToArray();
var properties = types.SelectMany(t => t.GetProperties(BindingFlags.Public | BindingFlags.Instance)
    .Where(p => p.GetIndexParameters().Length == 0 && p.GetMethod?.IsPublic == true)
    .Select(p => (Component: t, Property: p))).ToArray();
if (args.Contains("--template-info"))
{
    var resultType = typeof(Avalonia.Controls.Templates.IControlTemplate).GetInterfaces().SelectMany(i => i.GetMethods()).Concat(typeof(Avalonia.Controls.Templates.IControlTemplate).GetMethods()).First(m => m.Name == "Build").ReturnType;
    Console.WriteLine(resultType);
    foreach (var ctor in resultType.GetConstructors()) Console.WriteLine(ctor);
    foreach (var prop in resultType.GetProperties()) Console.WriteLine(prop);
    return;
}
if (args.Contains("--inventory"))
{
    foreach (var group in properties.Where(x => x.Property.SetMethod?.IsPublic == true)
        .GroupBy(x => x.Property.PropertyType).OrderByDescending(x => x.Count()))
        Console.WriteLine($"{group.Count(),5} {group.Key} [{string.Join(", ", group.Select(x => x.Property.Name).Distinct().Take(6))}]");
    return;
}
var root = args.FirstOrDefault() ?? Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../"));
var pages = Path.Combine(root, "Verification", "Pages");
var checklist = Path.Combine(root, "checklists");
Directory.CreateDirectory(pages);
Directory.CreateDirectory(checklist);
var catalog = new StringBuilder("// Generated catalog; edit page files freely. Regeneration is explicit.\nnamespace AvaloniaControls.Verification;\npublic static class ComponentCatalog\n{\n    public static IReadOnlyList<ComponentDefinition> All { get; } = new ComponentDefinition[]\n    {\n");
var nullability = new NullabilityInfoContext();
var unsupported = new SortedSet<string>();
var propertyCount = 0;
var caseCount = 0;
foreach (var type in types)
{
    var name = type.Name;
    var code = new StringBuilder($"// Editable consumer examples for {type.FullName}.\n// Generated once from the installed NuGet API. Regeneration overwrites this file.\n#nullable enable\n#pragma warning disable CS0618, CS8625, CS8600, CS8601, CS8602, CS8603, CS8604\nusing Avalonia;\nusing Avalonia.Controls;\nusing AvaloniaControls.Verification;\nnamespace AvaloniaControls.Verification.Pages;\npublic static class {name}Cases\n{{\n    public static object Create()\n    {{\n        var control = new {TypeName(type)}();\n        SampleSetup.Initialize(control);\n        return control;\n    }}\n    public static IEnumerable<VerificationCase> Cases()\n    {{\n");
    code.AppendLine("        yield return new(\"Default\", \"Default\", \"Scenario\", \"Interact with the seeded default control. Verify appearance, keyboard focus, and pointer/touch behavior.\", \"SampleSetup.Initialize(control);\", _ => { }, o => o);");
    var rows = new StringBuilder($"# {name} property checklist\n\nExamples: [editable C#](../Verification/Pages/{name}Cases.cs). Shared data: [SampleSetup](../Verification/SampleSetup.cs).\n\nEach box records a manual result. A written example is not proof of correct behavior. Keep platform results separate.\n\n| Property | Declared by | Exercise | Desktop | Browser | Android | iOS | Notes / issue |\n| --- | --- | --- | --- | --- | --- | --- | --- |\n");
    var componentProperties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
        .Where(p => p.GetIndexParameters().Length == 0 && p.GetMethod?.IsPublic == true)
        .GroupBy(p => p.Name).Select(g => g.First())
        .OrderBy(p => p.DeclaringType?.Assembly == assembly ? 0 : 1).ThenBy(p => p.Name);
    foreach (var property in componentProperties)
    {
        propertyCount++;
        var inherited = property.DeclaringType?.Assembly != assembly;
        var initOnly = property.Name == "Name" || property.SetMethod?.ReturnParameter.GetRequiredCustomModifiers().Any(t => t.FullName == "System.Runtime.CompilerServices.IsExternalInit") == true;
        var expressions = property.SetMethod?.IsPublic == true
            ? Expressions(property.PropertyType, property.Name, type).ToArray() : [];
        var mode = expressions.Length > 0 ? "Assignment" : property.SetMethod?.IsPublic == true ? "Missing" : "Observe";
        if (initOnly) mode = "Initialization";
        if (mode == "Missing") unsupported.Add($"{type.Name}.{property.Name}: {property.PropertyType}");
        if (mode is "Assignment" or "Initialization" && (Nullable.GetUnderlyingType(property.PropertyType) is not null ||
            !property.PropertyType.IsValueType && nullability.Create(property).WriteState == NullabilityState.Nullable))
            expressions = expressions.Concat(["null"]).Distinct().ToArray();
        if (expressions.Length == 0) expressions = [""];
        foreach (var expression in expressions)
        {
            caseCount++;
            var id = $"{property.Name}/{Array.IndexOf(expressions, expression)}";
            var statement = mode == "Assignment" ? $"(({TypeName(type)})o).{property.Name} = {expression};" : "";
            if (property.Name == "Mapping" && expression != "null" && type.Name == "Slider")
                statement = $"(({TypeName(type)})o).Minimum = 1; " + statement;
            if (mode == "Assignment" && property.Name == "ItemsSource" &&
                (typeof(ItemsControl).IsAssignableFrom(type) || typeof(MenuFlyout).IsAssignableFrom(type)) && expression != "null")
                statement = $"(({TypeName(type)})o).ItemsSource = null; (({TypeName(type)})o).Items.Clear(); " + statement;
            var shown = mode == "Assignment" ? $"control.{property.Name} = {expression.Replace(")o", ")control")};" : mode == "Initialization" ? $"new {type.Name} {{ {property.Name} = {expression} }};" : $"var observed = control.{property.Name};";
            if (statement.Contains(".Items.Clear()")) shown = "control.ItemsSource = null; control.Items.Clear(); " + shown;
            if (property.Name == "Mapping" && expression != "null" && type.Name == "Slider") shown = "control.Minimum = 1; " + shown;
            var expectation = mode == "Observe"
                ? "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable."
                : "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.";
            var initializer = initOnly ? $", () => SampleSetup.Prepared(new {TypeName(type)} {{ {property.Name} = {expression} }})" : "";
            code.AppendLine($"\n        // {property.DeclaringType?.Name}.{property.Name}\n        yield return new(\n            {Quote(id)}, {Quote(property.Name)}, {Quote((inherited ? "Inherited " : "Kit ") + mode)},\n            {Quote(expectation)},\n            {Quote(shown)},\n            o => {{ {statement} }},\n            o => (({TypeName(type)})o).{property.Name}{initializer});");
        }
        rows.AppendLine($"| `{property.Name}` | `{property.DeclaringType?.Name}` | {mode}, {expressions.Length} example(s) | [ ] | [ ] | [ ] | [ ] | |");
    }
    code.AppendLine("    }\n    public static void WireEvents(object instance, Action<string> log)\n    {\n        var control = (" + TypeName(type) + ")instance;");
    foreach (var evt in type.GetEvents(BindingFlags.Public | BindingFlags.Instance).Where(e => e.AddMethod?.IsPublic == true &&
        (e.DeclaringType?.Assembly == assembly || e.Name is "Click" or "SelectionChanged" or "TextChanged" or "ValueChanged" or "GotFocus" or "LostFocus")))
    {
        if (evt.EventHandlerType?.GetMethod("Invoke") is { } invoke && invoke.ReturnType == typeof(void))
        {
            var parameters = string.Join(", ", Enumerable.Range(0, invoke.GetParameters().Length).Select(i => "arg" + i));
            code.AppendLine($"        control.{evt.Name} += ({parameters}) => log({Quote(evt.Name)});");
        }
    }
    code.AppendLine("    }\n}");
    File.WriteAllText(Path.Combine(pages, $"{name}Cases.cs"), code.ToString());
    File.WriteAllText(Path.Combine(checklist, $"{name}.md"), rows.ToString());
    catalog.AppendLine($"        new({Quote(name)}, typeof({TypeName(type)}), Pages.{name}Cases.Create, Pages.{name}Cases.Cases, Pages.{name}Cases.WireEvents),");
}
catalog.AppendLine("    };\n}");
File.WriteAllText(Path.Combine(root, "Verification", "ComponentCatalog.cs"), catalog.ToString());
Console.WriteLine($"Generated {types.Length} pages, {propertyCount} property entries, {caseCount} examples.");
if (unsupported.Count > 0)
{
    Console.WriteLine("Values still need sample expressions:");
    foreach (var item in unsupported) Console.WriteLine(item);
    Environment.ExitCode = 1;
}

static string Quote(string value) => JsonSerializer.Serialize(value);
static string TypeName(Type type) => type.IsArray ? TypeName(type.GetElementType()!) + "[]" : type.IsGenericType
    ? "global::" + type.GetGenericTypeDefinition().FullName!.Split('`')[0].Replace('+', '.') + "<" + string.Join(", ", type.GetGenericArguments().Select(TypeName)) + ">"
    : "global::" + type.FullName!.Replace('+', '.');

static IEnumerable<string> Expressions(Type type, string name, Type component)
{
    if (Nullable.GetUnderlyingType(type) is { } underlying) { foreach (var e in Expressions(underlying, name, component)) yield return e; yield break; }
    if (type.IsEnum) { foreach (var member in Enum.GetNames(type)) yield return $"{TypeName(type)}.{member}"; yield break; }
    if (type == typeof(bool)) { yield return "true"; yield return "false"; yield break; }
    if (type == typeof(string)) { yield return Quote(name.Contains("Format") ? "0.00" : name.Contains("Text") || name is "Markdown" ? "Sample text for " + name : name + " sample"); yield return "\"\""; yield break; }
    if (type == typeof(char)) { yield return "'*'"; yield break; }
    if (type == typeof(double))
    {
        yield return name == "Precision" ? "0.5d" : name == "KeyboardStep" && component.Name == "Compare" ? "0.1d" : name.Contains("Maximum") || name.StartsWith("Max") ? "800d" : name.Contains("Minimum") || name.StartsWith("Min") ? "0d" : name is "Width" ? "280d" : name is "Height" ? "160d" : name.Contains("FontSize") ? "22d" : name.Contains("Opacity") || name.Contains("Ratio") || name is "Position" ? "0.45d" : name.Contains("Angle") ? "35d" : "4d";
        yield break;
    }
    if (type == typeof(int)) { yield return name.Contains("Maximum") || name.StartsWith("Max") || name.Contains("Count") || name.Contains("PageSize") ? "10" : name.Contains("Minimum") || name.StartsWith("Min") || name.EndsWith("Index") ? "0" : "3"; yield break; }
    if (type == typeof(long)) { yield return name.StartsWith("Max") ? "1048576L" : "10L"; yield break; }
    if (type == typeof(object)) { yield return name is "DataContext" ? "new SampleRow(\"Beta\", 42, \"Group B\")" : name.Contains("Icon") ? "SampleData.Icon()" : "\"Beta\""; yield break; }
    if (type == typeof(DateTimeOffset)) { yield return name.Contains("Max") || name is "RangeEnd" ? "new DateTimeOffset(2030, 12, 31, 0, 0, 0, TimeSpan.Zero)" : name.Contains("Min") || name is "RangeStart" ? "new DateTimeOffset(2020, 1, 1, 0, 0, 0, TimeSpan.Zero)" : "new DateTimeOffset(2026, 10, 5, 0, 0, 0, TimeSpan.Zero)"; yield break; }
    if (type == typeof(TimeSpan)) { yield return name.Contains("Min") ? "TimeSpan.Zero" : name.Contains("Max") ? "TimeSpan.FromHours(23)" : name.Contains("Duration") || name.Contains("Delay") || name.Contains("Interval") ? "TimeSpan.FromMilliseconds(800)" : "TimeSpan.FromHours(10)"; yield break; }
    var full = type.FullName ?? "";
    string? expression = full switch
    {
        "Avalonia.Thickness" => "new Thickness(12)",
        "Avalonia.CornerRadius" => "new Avalonia.CornerRadius(16)",
        "Avalonia.Rect" => "new Avalonia.Rect(0, 0, 100, 50)",
        "Avalonia.RelativePoint" => "new Avalonia.RelativePoint(0.25, 0.75, Avalonia.RelativeUnit.Relative)",
        "Avalonia.Media.IBrush" => "Avalonia.Media.Brushes.Coral",
        "Avalonia.Media.Color" => "Avalonia.Media.Colors.Coral",
        "Avalonia.Media.FontFamily" => "new Avalonia.Media.FontFamily(\"monospace\")",
        "Avalonia.Media.FontWeight" => "Avalonia.Media.FontWeight.Bold",
        "Avalonia.Media.FontStretch" => "Avalonia.Media.FontStretch.Condensed",
        "Avalonia.Media.FontFeatureCollection" => "new Avalonia.Media.FontFeatureCollection { Avalonia.Media.FontFeature.Parse(\"tnum\") }",
        "Avalonia.Media.Geometry" => "Avalonia.Media.Geometry.Parse(\"M 0,0 L 24,0 L 12,24 Z\")",
        "Avalonia.Media.ITransform" => "new Avalonia.Media.RotateTransform(12)",
        "Avalonia.Media.IEffect" => "new Avalonia.Media.BlurEffect { Radius = 2 }",
        "Avalonia.Media.IImage" => "SampleData.Image()",
        "Avalonia.Animation.Transitions" => "new Avalonia.Animation.Transitions { new Avalonia.Animation.DoubleTransition { Property = Avalonia.Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } }",
        "Avalonia.Animation.IPageTransition" => "new Avalonia.Animation.CrossFade(TimeSpan.FromMilliseconds(350))",
        "Avalonia.Controls.IResourceDictionary" => "new Avalonia.Controls.ResourceDictionary { [\"VerificationAccent\"] = Avalonia.Media.Brushes.Coral }",
        "Avalonia.Controls.Templates.IDataTemplate" => "SampleData.ItemTemplate()",
        "Avalonia.Controls.Templates.IControlTemplate" => "SampleData.ControlTemplate((Avalonia.Controls.Primitives.TemplatedControl)o)",
        "Avalonia.Styling.ControlTheme" => name == "Theme" ? "SampleData.Theme((Avalonia.StyledElement)o)" : $"new Avalonia.Styling.ControlTheme(typeof({(name == "ItemContainerTheme" ? "Avalonia.Controls.Control" : TypeName(component))})) {{ Setters = {{ new Avalonia.Styling.Setter(Avalonia.Visual.OpacityProperty, 0.6d) }} }}",
        "Avalonia.Controls.ContextMenu" => "new Avalonia.Controls.ContextMenu { Items = { new Avalonia.Controls.MenuItem { Header = \"Context action\" } } }",
        "Avalonia.Controls.Primitives.FlyoutBase" => "new Avalonia.Controls.Flyout { Content = new Avalonia.Controls.TextBlock { Text = \"Flyout content\" } }",
        "Avalonia.Input.Cursor" => "new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand)",
        "Avalonia.Input.KeyGesture" => "new Avalonia.Input.KeyGesture(Avalonia.Input.Key.K, Avalonia.Input.KeyModifiers.Control)",
        "Avalonia.Data.IBinding" => "new Avalonia.Data.Binding(\"Name\")",
        "System.Windows.Input.ICommand" => $"new SampleCommand({Quote(name)})",
        "Avalonia.Controls.Control" or "Avalonia.Input.IInputElement" => "new Avalonia.Controls.TextBox { Text = \"Target control\" }",
        "Avalonia.Controls.ScrollViewer" => "new Avalonia.Controls.ScrollViewer { Content = new Avalonia.Controls.TextBlock { Text = new string('x', 200) } }",
        "Avalonia.Controls.Selection.ISelectionModel" => "new Avalonia.Controls.Selection.SelectionModel<object>()",
        "AvaloniaControls.Kit.Controls.ChartAxis" => "new global::AvaloniaControls.Kit.Controls.ChartAxis { Label = \"Value axis\" }",
        "AvaloniaControls.Kit.Controls.CategoryChartBase" => "new global::AvaloniaControls.Kit.Controls.BarChart { Values = new double[] { 2, 8, 5 } }",
        "AvaloniaControls.Kit.Controls.DataGridColumn" => "new global::AvaloniaControls.Kit.Controls.DataGridColumn { Header = \"Name\", Binding = new Avalonia.Data.Binding(\"Name\") }",
        "AvaloniaControls.Kit.Controls.HierarchyModel" => "SampleData.Hierarchy()",
        "AvaloniaControls.Kit.Controls.DataCollectionModel" => "SampleData.CollectionModel()",
        "AvaloniaControls.Kit.Controls.DateRange" => "new global::AvaloniaControls.Kit.Controls.DateRange(new DateTimeOffset(2026, 10, 5, 0, 0, 0, TimeSpan.Zero), new DateTimeOffset(2026, 10, 9, 0, 0, 0, TimeSpan.Zero))",
        "AvaloniaControls.Kit.Controls.TimeRange" => "new global::AvaloniaControls.Kit.Controls.TimeRange(TimeSpan.FromHours(9), TimeSpan.FromHours(17))",
        "AvaloniaControls.Kit.Controls.DateTimeRange" => "new global::AvaloniaControls.Kit.Controls.DateTimeRange(new DateTimeOffset(2026, 10, 5, 9, 0, 0, TimeSpan.Zero), new DateTimeOffset(2026, 10, 5, 17, 0, 0, TimeSpan.Zero))",
        "AvaloniaControls.Kit.Controls.ISliderScale" => "new global::AvaloniaControls.Kit.Controls.LogarithmicSliderScale()",
        "AvaloniaControls.Kit.Controls.IEditSession" => "new global::AvaloniaControls.Kit.Controls.EditSession<SampleRow>(new SampleRow(\"Alpha\", 25, \"Group A\"), row => row with { })",
        "AvaloniaControls.Kit.Controls.Form" => "SampleData.Form()",
        "System.Globalization.CultureInfo" => "System.Globalization.CultureInfo.GetCultureInfo(\"fr-FR\")",
        "System.Collections.IEnumerable" => component.Name == "ColorPalette" ? "new Avalonia.Media.Color[] { Avalonia.Media.Colors.Coral, Avalonia.Media.Colors.CornflowerBlue, Avalonia.Media.Colors.LimeGreen }" : component.Name == "MenuFlyout" ? "new Avalonia.Controls.MenuItem[] { new Avalonia.Controls.MenuItem { Header = \"First action\" }, new Avalonia.Controls.MenuItem { Header = \"Second action\" } }" : "SampleData.Rows()",
        "System.Collections.IList" => "new System.Collections.ArrayList { \"Alpha\", \"Beta\", \"Gamma\" }",
        "AvaloniaControls.Kit.Controls.ChartDataItem" => "new global::AvaloniaControls.Kit.Controls.ChartDataItem(\"series\", 0, \"Alpha\", 5, new Avalonia.Point(20, 20))",
        "AvaloniaControls.Kit.Controls.DataGridPage" => "SampleData.DataPage()",
        _ => null
    };
    if (expression is not null) { yield return expression; yield break; }
    if (type.IsGenericType)
    {
        var definition = type.GetGenericTypeDefinition().FullName;
        var arguments = type.GetGenericArguments();
        if (definition is "System.Collections.Generic.IReadOnlyList`1" or "System.Collections.Generic.IList`1" or "System.Collections.Generic.IEnumerable`1" or "Avalonia.Collections.AvaloniaList`1")
        {
            var itemType = arguments[0];
            var item = itemType.FullName switch
            {
                "AvaloniaControls.Kit.Controls.BoxPlotItem" => "new global::AvaloniaControls.Kit.Controls.BoxPlotItem(1, 3, 5, 7, 9)",
                "AvaloniaControls.Kit.Controls.HeatMapCell" => "new global::AvaloniaControls.Kit.Controls.HeatMapCell(0, 0, 5)",
                "AvaloniaControls.Kit.Controls.BubbleMapPoint" => "new global::AvaloniaControls.Kit.Controls.BubbleMapPoint(1, 2, 5)",
                "AvaloniaControls.Kit.Controls.ChartPoint" => "new global::AvaloniaControls.Kit.Controls.ChartPoint(1, 3)",
                "AvaloniaControls.Kit.Controls.ChartSeries" => "new global::AvaloniaControls.Kit.Controls.ChartSeries { Label = \"Series\", Values = new double[] { 2, 8, 5 } }",
                _ => Expressions(itemType, name, component).FirstOrDefault()
            };
            if (item is not null)
            {
                var items = itemType == typeof(double) ? "2d, 8d, 5d, 11d, 7d" : itemType == typeof(string) ? "\"Alpha\", \"Beta\", \"Gamma\"" : item;
                yield return $"new {(definition == "Avalonia.Collections.AvaloniaList`1" ? "global::Avalonia.Collections.AvaloniaList" : "global::System.Collections.Generic.List")}<{TypeName(itemType)}> {{ {items} }}";
            }
            yield break;
        }
        if (definition == "Avalonia.Controls.ITemplate`1")
        {
            if (arguments[0] == typeof(Panel)) yield return "new Avalonia.Controls.Templates.FuncTemplate<Avalonia.Controls.Panel?>(() => new Avalonia.Controls.WrapPanel())";
            else yield return "new Avalonia.Controls.Templates.FuncTemplate<Avalonia.Controls.Control>(() => new Avalonia.Controls.Border { BorderBrush = Avalonia.Media.Brushes.Coral, BorderThickness = new Thickness(2) })";
            yield break;
        }
        if (definition?.StartsWith("System.Func`") == true)
        {
            var result = arguments[^1];
            var resultExpression = result == typeof(bool) ? "false" : result == typeof(string) ? "\"Sample callback result\"" : result == typeof(object) ? "\"Sample item\"" : Expressions(result, name, component).FirstOrDefault();
            if (result.IsGenericType && result.GetGenericTypeDefinition() == typeof(Task<>))
            {
                var returnType = result.GetGenericArguments()[0];
                var returned = returnType == typeof(string) ? "(string?)null" : Expressions(returnType, name, component).FirstOrDefault();
                if (returned is not null) resultExpression = $"System.Threading.Tasks.Task.FromResult<{(returnType == typeof(string) ? "string?" : TypeName(returnType))}>({returned})";
            }
            if (resultExpression is not null) yield return $"({string.Join(", ", Enumerable.Range(0, arguments.Length - 1).Select(i => "arg" + i))}) => {resultExpression}";
            yield break;
        }
    }
    if (full == "Avalonia.Controls.Primitives.PopupPositioning.CustomPopupPlacementCallback") yield return "parameters => { parameters.Offset = new Avalonia.Point(12, 12); }";
}
