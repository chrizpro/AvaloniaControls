using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Threading;
using AvaloniaControls.Verification;

AppBuilder.Configure<App>().WithInterFont().UseSkia()
    .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
var failures = new List<string>();
var tested = 0;
var window = new Window { Width = 1000, Height = 700 };
window.Show();
var all = args.Contains("--all");
var selectedComponent = args.FirstOrDefault(a => a.StartsWith("--component="))?.Split('=')[1];
var selectedProperty = args.FirstOrDefault(a => a.StartsWith("--property="))?.Split('=')[1];
var packagedComponents = typeof(global::AvaloniaControls.Kit.Controls.Button).Assembly.GetExportedTypes()
    .Where(t => !t.IsAbstract && !t.ContainsGenericParameters && (typeof(Control).IsAssignableFrom(t) || typeof(FlyoutBase).IsAssignableFrom(t)));
foreach (var type in packagedComponents)
    if (!ComponentCatalog.All.Any(c => c.Type == type)) failures.Add($"COVERAGE {type.Name} has no component page.");
foreach (var component in ComponentCatalog.All.Where(c => selectedComponent is null || c.Name == selectedComponent))
{
    using var source = typeof(VerificationView).Assembly.GetManifestResourceStream("Source/" + component.Name + "Cases.cs");
    if (source is null) failures.Add($"SOURCE {component.Name} has no embedded source for the code viewer.");
    var examples = component.Cases().Concat(IntegrationCases.For(component.Name)).ToArray();
    var covered = examples.Select(e => e.Property).ToHashSet();
    foreach (var property in component.Type.GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(p => p.GetIndexParameters().Length == 0 && p.GetMethod?.IsPublic == true))
        if (!covered.Contains(property.Name)) failures.Add($"COVERAGE {component.Name}.{property.Name} has no written example.");
    foreach (var example in examples.Where(e => (all || !e.Kind.StartsWith("Inherited")) && (selectedProperty is null || e.Property == selectedProperty)))
    {
        object? instance = null;
        try
        {
            instance = example.CreateOverride?.Invoke() ?? component.Create();
            window.Content = instance is Control c ? new Grid { Children = { SampleHost.Wrap(c) } } : new Button { Content = "Flyout anchor" };
            example.Apply(instance);
            window.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            _ = example.Read(instance);
            tested++;
        }
        catch (Exception error) { failures.Add($"{component.Name}/{example.Id}: {error.GetBaseException().GetType().Name}: {error.GetBaseException().Message}"); }
        finally
        {
            if (instance is FlyoutBase flyout) flyout.Hide();
            if (instance is global::AvaloniaControls.Kit.Controls.Sheet sheet) sheet.IsOpen = false;
            if (instance is global::AvaloniaControls.Kit.Controls.Dialog dialog) dialog.IsOpen = false;
            window.Content = null;
            Dispatcher.UIThread.RunJobs();
        }
    }
    Console.WriteLine($"Checked {component.Name}; {tested} examples so far, {failures.Count} failures.");
}

foreach (var file in new[] { "IntegrationCases.cs", "SampleSetup.cs", "SampleData.cs" })
{
    using var source = typeof(VerificationView).Assembly.GetManifestResourceStream("Source/" + file);
    if (source is null) failures.Add($"SOURCE {file} is missing from the code viewer.");
}

// The same shared shell must also measure and render at desktop and phone widths.
if (selectedComponent is null)
{
    var output = Path.GetFullPath(Path.Combine("artifacts", "verification"));
    Directory.CreateDirectory(output);
    window.Content = new VerificationView();
    foreach (var width in new[] { 1000, 390 })
    {
        window.Width = width;
        window.UpdateLayout(); Dispatcher.UIThread.RunJobs();
        using var frame = window.CaptureRenderedFrame();
        if (frame is null) failures.Add("Shell did not render at width " + width);
        else frame.Save(Path.Combine(output, $"shell-{width}.png"));
    }
}
window.Close();
Console.WriteLine($"Checked {tested} example initializations and the public-property inventory; {failures.Count} failure(s).");
foreach (var failure in failures) Console.WriteLine(failure);
Environment.ExitCode = failures.Count == 0 ? 0 : 1;
