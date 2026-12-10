using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

/// <summary>
/// Measures how much of each Kit control's own public surface the test project mentions, and writes
/// the gaps to <c>artifacts/coverage/property-coverage.md</c>.
/// </summary>
/// <remarks>
/// This is a name-based heuristic, not line coverage: a property counts as touched when some test
/// file mentions both the control type and the property name. It over-reports (a mention is not an
/// assertion) but never under-reports, so every gap it lists is a real gap. Properties inherited
/// from Avalonia are excluded — only what the Kit itself declares is audited.
/// </remarks>
public class PropertyCoverageAudit
{
    [Fact]
    public void Report_untested_public_surface()
    {
        var testDirectory = TestSourceDirectory();
        var sources = Directory.GetFiles(testDirectory, "*.cs")
            .Where(f => !f.EndsWith("PropertyCoverageAudit.cs"))
            .Select(f => (File: Path.GetFileName(f), Text: File.ReadAllText(f)))
            .ToArray();

        var controls = typeof(Controls.Button).Assembly.GetExportedTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false }
                        && typeof(Control).IsAssignableFrom(t))
            .OrderBy(t => t.Name)
            .ToArray();

        var report = new StringBuilder("# Property coverage (name-based)\n\n");
        var totalProps = 0;
        var totalMissing = 0;
        var rows = new List<(string Control, int Props, int Missing, string[] MissingNames)>();

        foreach (var type in controls)
        {
            var filesForType = sources.Where(s => Regex.IsMatch(s.Text, $@"\b{Regex.Escape(Strip(type))}\b")).ToArray();
            var props = type
                .GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(p => p.GetIndexParameters().Length == 0 && p.GetMethod?.IsPublic == true)
                .Select(p => p.Name)
                .Distinct()
                .ToArray();
            if (props.Length == 0)
            {
                continue;
            }

            var missing = props
                .Where(name => !filesForType.Any(f => Regex.IsMatch(f.Text, $@"\b{Regex.Escape(name)}\b")))
                .ToArray();
            rows.Add((type.Name, props.Length, missing.Length, missing));
            totalProps += props.Length;
            totalMissing += missing.Length;
        }

        report.AppendLine($"**{totalProps - totalMissing} of {totalProps}** declared properties are mentioned in a test that also mentions their control.\n");
        report.AppendLine("| Control | Properties | Untouched |");
        report.AppendLine("| --- | ---: | --- |");
        foreach (var row in rows.OrderByDescending(r => r.Missing).ThenBy(r => r.Control))
        {
            report.AppendLine($"| {row.Control} | {row.Props} | {(row.Missing == 0 ? "-" : $"{row.Missing}: " + string.Join(", ", row.MissingNames))} |");
        }

        var output = Path.Combine(testDirectory, "..", "artifacts", "coverage");
        Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output, "property-coverage.md"), report.ToString());
        Assert.True(totalProps > 0);
    }

    private static string Strip(Type type) => type.Name;

    private static string TestSourceDirectory([System.Runtime.CompilerServices.CallerFilePath] string? path = null) =>
        Path.GetDirectoryName(path)!;
}
