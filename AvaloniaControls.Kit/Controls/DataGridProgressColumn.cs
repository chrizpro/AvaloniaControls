using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Layout;

namespace AvaloniaControls.Kit.Controls;

/// <summary>
/// A <see cref="DataGrid"/> column that shows each row's number as a <see cref="Progress"/>: a bar,
/// ring, gauge or row of segments instead of text.
/// </summary>
/// <remarks>
/// It is an ordinary column with a ready-made <see cref="DataGridColumn.CellTemplate"/>, so sorting,
/// resizing, hiding and pinning work as they do for any other column, and sorting and searching use
/// the number from <c>Binding</c>. Reach for a hand-written template when a cell needs more than a
/// progress indicator.
/// </remarks>
public sealed class DataGridProgressColumn : DataGridColumn
{
    /// <summary>Creates a column that draws each value as a linear progress bar with its percentage.</summary>
    public DataGridProgressColumn()
    {
        CellTemplate = new FuncDataTemplate<object>((item, _) => BuildCell(item), supportsRecycling: false);
        Alignment = HorizontalAlignment.Stretch;
    }

    /// <summary>Which look to draw in each cell. Linear by default.</summary>
    public ProgressVariant Variant { get; set; } = ProgressVariant.Linear;

    /// <summary>The value that counts as empty. Zero by default.</summary>
    public double Minimum { get; set; }

    /// <summary>The value that counts as full. One hundred by default.</summary>
    public double Maximum { get; set; } = 100;

    /// <summary>Whether each cell also shows its percentage. True by default.</summary>
    public bool ShowValue { get; set; } = true;

    /// <summary>Composite format for the percentage, such as <c>"{0:0}%"</c>.</summary>
    public string ValueFormat { get; set; } = "{0:0}%";

    /// <summary>Size of a circular or gauge cell. 28 by default, which fits a normal row.</summary>
    public double Diameter { get; set; } = 28;

    /// <summary>Number of segments in a segmented cell. Five by default.</summary>
    public int SegmentCount { get; set; } = 5;

    private Control BuildCell(object? item)
    {
        var progress = new Progress
        {
            Variant = Variant,
            Minimum = Minimum,
            Maximum = Maximum,
            ValueFormat = ValueFormat,
            Diameter = Diameter,
            SegmentCount = SegmentCount,
            VerticalAlignment = VerticalAlignment.Center,
            ShowValue = ShowValue && Variant is ProgressVariant.Circular or ProgressVariant.Gauge,
        };

        // The number comes from the same place sorting reads it: the column's binding, evaluated against
        // the row's item, or its selector.
        if (item is not null && ValueSelector is { } selector)
        {
            progress.Value = ToDouble(selector(item));
        }
        else if (Binding is { } binding)
        {
            progress.Bind(Progress.ValueProperty, binding);
        }

        if (Variant is ProgressVariant.Circular or ProgressVariant.Gauge)
        {
            progress.HorizontalAlignment = HorizontalAlignment.Left;
            return progress;
        }

        // A bar and its percentage sit side by side so a row stays one line tall.
        progress.HorizontalAlignment = HorizontalAlignment.Stretch;
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), ColumnSpacing = 10 };
        grid.Children.Add(progress);

        if (ShowValue)
        {
            var text = new TextBlock { VerticalAlignment = VerticalAlignment.Center, MinWidth = 36, TextAlignment = Avalonia.Media.TextAlignment.Right };
            text.Text = progress.ValueText;
            progress.PropertyChanged += (_, change) =>
            {
                if (change.Property == Progress.ValueTextProperty) text.Text = progress.ValueText;
            };
            Grid.SetColumn(text, 1);
            grid.Children.Add(text);
        }

        return grid;
    }

    private static double ToDouble(object? value) => value switch
    {
        null => 0,
        double d => d,
        IConvertible convertible => convertible.ToDouble(CultureInfo.InvariantCulture),
        _ => 0,
    };
}
