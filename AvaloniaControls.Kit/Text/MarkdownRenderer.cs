using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;

namespace AvaloniaControls.Kit.Text;

/// <summary>
/// Turns a subset of markdown into Avalonia controls for the editor's preview.
/// </summary>
/// <remarks>
/// <para>
/// A subset on purpose, and a small one: headings, emphasis, inline code, strikethrough, links,
/// quotes, bullet and numbered lists, and fenced code. Tables, footnotes, nested lists and HTML are
/// not handled, and the editor's documentation says so rather than letting a reader discover it.
/// Rendering markdown fully is a library's worth of work, and pulling one in would put a parser
/// dependency into a control library that currently has none.
/// </para>
/// <para>
/// Colours and sizes are bound to the theme's resources rather than resolved once, so the preview
/// follows a theme change like every other control does.
/// </para>
/// </remarks>
public static class MarkdownRenderer
{
    /// <summary>Builds the preview for <paramref name="markdown"/>, themed from <paramref name="host"/>.</summary>
    public static Control Render(string? markdown, StyledElement host)
    {
        var root = new StackPanel { Spacing = 10 };

        foreach (var block in Blocks(markdown ?? string.Empty, host))
        {
            root.Children.Add(block);
        }

        return root;
    }

    private static IEnumerable<Control> Blocks(string markdown, StyledElement host)
    {
        var lines = markdown.Replace("\r\n", "\n").Split('\n');
        var paragraph = new List<string>();
        var index = 0;

        while (index < lines.Length)
        {
            var line = lines[index];

            if (line.StartsWith("```", StringComparison.Ordinal))
            {
                foreach (var flushed in Flush(paragraph, host))
                {
                    yield return flushed;
                }

                var code = new List<string>();
                index++;

                while (index < lines.Length && !lines[index].StartsWith("```", StringComparison.Ordinal))
                {
                    code.Add(lines[index]);
                    index++;
                }

                index++;
                yield return CodeBlock(string.Join("\n", code), host);
                continue;
            }

            if (line.Length == 0)
            {
                foreach (var flushed in Flush(paragraph, host))
                {
                    yield return flushed;
                }

                index++;
                continue;
            }

            if (HeadingLevel(line) is { } level)
            {
                foreach (var flushed in Flush(paragraph, host))
                {
                    yield return flushed;
                }

                yield return Heading(line[(level + 1)..], level, host);
                index++;
                continue;
            }

            if (line.StartsWith("> ", StringComparison.Ordinal))
            {
                foreach (var flushed in Flush(paragraph, host))
                {
                    yield return flushed;
                }

                yield return Quote(line[2..], host);
                index++;
                continue;
            }

            if (IsBullet(line) || IsNumbered(line, out _))
            {
                foreach (var flushed in Flush(paragraph, host))
                {
                    yield return flushed;
                }

                var list = new StackPanel { Spacing = 4 };

                while (index < lines.Length && (IsBullet(lines[index]) || IsNumbered(lines[index], out _)))
                {
                    var current = lines[index];

                    if (IsNumbered(current, out var marker))
                    {
                        list.Children.Add(ListRow(marker, current[(marker.Length + 1)..], host));
                    }
                    else
                    {
                        list.Children.Add(ListRow("•", current[2..], host));
                    }

                    index++;
                }

                yield return list;
                continue;
            }

            paragraph.Add(line);
            index++;
        }

        foreach (var flushed in Flush(paragraph, host))
        {
            yield return flushed;
        }
    }

    private static IEnumerable<Control> Flush(List<string> paragraph, StyledElement host)
    {
        if (paragraph.Count == 0)
        {
            yield break;
        }

        var text = string.Join(" ", paragraph);
        paragraph.Clear();

        yield return Body(text, host);
    }

    private static int? HeadingLevel(string line)
    {
        var hashes = 0;

        while (hashes < line.Length && line[hashes] == '#')
        {
            hashes++;
        }

        return hashes is > 0 and <= 6 && hashes < line.Length && line[hashes] == ' ' ? hashes : null;
    }

    private static bool IsBullet(string line) =>
        line.StartsWith("- ", StringComparison.Ordinal) || line.StartsWith("* ", StringComparison.Ordinal);

    private static bool IsNumbered(string line, out string marker)
    {
        var digits = 0;

        while (digits < line.Length && char.IsAsciiDigit(line[digits]))
        {
            digits++;
        }

        if (digits > 0 && digits + 1 < line.Length && line[digits] == '.' && line[digits + 1] == ' ')
        {
            marker = line[..(digits + 1)];
            return true;
        }

        marker = string.Empty;
        return false;
    }

    private static Control Heading(string text, int level, StyledElement host)
    {
        var block = Inline(text, host);
        block.FontWeight = FontWeight.SemiBold;
        block.Bind(TextBlock.FontSizeProperty, host.GetResourceObservable(level switch
        {
            1 => "KitFontSize2Xl",
            2 => "KitFontSizeXl",
            _ => "KitFontSizeLg",
        }));

        return block;
    }

    private static Control Quote(string text, StyledElement host)
    {
        var block = Inline(text, host);
        block.Bind(TextBlock.ForegroundProperty, host.GetResourceObservable("KitBrushForegroundMuted"));

        var bar = new Border { Width = 3, CornerRadius = new CornerRadius(2) };
        bar.Bind(Border.BackgroundProperty, host.GetResourceObservable("KitBrushPrimarySubtle"));

        return new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 10,
            Children = { bar, block },
        };
    }

    private static Control ListRow(string marker, string text, StyledElement host)
    {
        var bullet = new TextBlock { Text = marker, MinWidth = 18 };
        bullet.Bind(TextBlock.ForegroundProperty, host.GetResourceObservable("KitBrushForegroundMuted"));

        var block = Inline(text, host);

        return new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 6,
            Children = { bullet, block },
        };
    }

    private static Control CodeBlock(string code, StyledElement host)
    {
        var block = new TextBlock
        {
            Text = code,
            FontFamily = new FontFamily("Consolas, Menlo, monospace"),
            TextWrapping = TextWrapping.NoWrap,
        };

        block.Bind(TextBlock.FontSizeProperty, host.GetResourceObservable("KitFontSizeSm"));
        block.Bind(TextBlock.ForegroundProperty, host.GetResourceObservable("KitBrushForeground"));

        var border = new Border { Padding = new Thickness(12, 10) };
        border.Bind(Border.BackgroundProperty, host.GetResourceObservable("KitBrushSurfaceSunken"));
        border.Bind(Border.CornerRadiusProperty, host.GetResourceObservable("KitRadiusMd"));
        border.Child = new ScrollViewer
        {
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
            VerticalScrollBarVisibility = ScrollBarVisibility.Disabled,
            Content = block,
        };

        return border;
    }

    private static TextBlock Body(string text, StyledElement host)
    {
        var block = Inline(text, host);
        block.Bind(TextBlock.FontSizeProperty, host.GetResourceObservable("KitFontSizeMd"));
        return block;
    }

    /// <summary>A text block whose inline runs carry the emphasis found in <paramref name="text"/>.</summary>
    private static TextBlock Inline(string text, StyledElement host)
    {
        var block = new TextBlock { TextWrapping = TextWrapping.Wrap };
        block.Bind(TextBlock.ForegroundProperty, host.GetResourceObservable("KitBrushForeground"));

        foreach (var run in InlineRuns(text, host))
        {
            block.Inlines?.Add(run);
        }

        return block;
    }

    private static IEnumerable<Inline> InlineRuns(string text, StyledElement host)
    {
        var buffer = new System.Text.StringBuilder();
        var index = 0;

        while (index < text.Length)
        {
            // Longest marker first, so ** is never mistaken for two separate * emphases.
            var matched =
                TryMarker(text, index, "**", out var boldEnd) ? ("**", boldEnd) :
                TryMarker(text, index, "~~", out var strikeEnd) ? ("~~", strikeEnd) :
                TryMarker(text, index, "`", out var codeEnd) ? ("`", codeEnd) :
                TryMarker(text, index, "*", out var italicEnd) ? ("*", italicEnd) :
                TryMarker(text, index, "_", out var underEnd) ? ("_", underEnd) :
                (null, -1);

            if (matched.Item1 is { } marker)
            {
                if (buffer.Length > 0)
                {
                    yield return new Run(buffer.ToString());
                    buffer.Clear();
                }

                var inner = text.Substring(index + marker.Length, matched.Item2 - index - marker.Length);
                yield return Styled(inner, marker, host);
                index = matched.Item2 + marker.Length;
                continue;
            }

            if (text[index] == '[' && LinkAt(text, index) is var (label, target, end) && end > index)
            {
                if (buffer.Length > 0)
                {
                    yield return new Run(buffer.ToString());
                    buffer.Clear();
                }

                var link = new Run(label) { TextDecorations = TextDecorations.Underline };
                link.Bind(Run.ForegroundProperty, host.GetResourceObservable("KitBrushPrimaryText"));

                // The target is not made clickable here. Opening a URL is the application's call,
                // not a preview's, and a control library that launches a browser on its own is a
                // surprise nobody asked for.
                _ = target;

                yield return link;
                index = end;
                continue;
            }

            buffer.Append(text[index]);
            index++;
        }

        if (buffer.Length > 0)
        {
            yield return new Run(buffer.ToString());
        }
    }

    private static Inline Styled(string inner, string marker, StyledElement host)
    {
        switch (marker)
        {
            case "**":
                return new Run(inner) { FontWeight = FontWeight.Bold };

            case "~~":
                return new Run(inner) { TextDecorations = TextDecorations.Strikethrough };

            case "`":
                var code = new Run(inner) { FontFamily = new FontFamily("Consolas, Menlo, monospace") };
                code.Bind(Run.ForegroundProperty, host.GetResourceObservable("KitBrushPrimaryText"));
                return code;

            default:
                return new Run(inner) { FontStyle = FontStyle.Italic };
        }
    }

    private static bool TryMarker(string text, int index, string marker, out int closing)
    {
        closing = -1;

        if (string.CompareOrdinal(text, index, marker, 0, marker.Length) != 0)
        {
            return false;
        }

        var search = text.IndexOf(marker, index + marker.Length, StringComparison.Ordinal);

        if (search < 0 || search == index + marker.Length)
        {
            return false;
        }

        closing = search;
        return true;
    }

    private static (string Label, string Target, int End) LinkAt(string text, int index)
    {
        var close = text.IndexOf(']', index);

        if (close < 0 || close + 1 >= text.Length || text[close + 1] != '(')
        {
            return (string.Empty, string.Empty, index);
        }

        var target = text.IndexOf(')', close + 2);

        if (target < 0)
        {
            return (string.Empty, string.Empty, index);
        }

        return (text[(index + 1)..close], text[(close + 2)..target], target + 1);
    }
}
