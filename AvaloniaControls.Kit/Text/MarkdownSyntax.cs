using System.Text;

namespace AvaloniaControls.Kit.Text;

/// <summary>The result of a formatting command: new text, and where the selection should land.</summary>
public readonly record struct MarkdownEdit(string Text, int SelectionStart, int SelectionLength);

/// <summary>
/// Applies and removes markdown syntax around a selection.
/// </summary>
/// <remarks>
/// <para>
/// Pure string work, deliberately kept away from the control. Every formatting command in the editor
/// is one call into here, so the behaviour that is easy to get wrong — toggling a marker back off,
/// expanding an empty selection to the word under the caret, prefixing several lines at once — can
/// be tested without a UI.
/// </para>
/// <para>
/// Every method is total: an out-of-range selection is clamped rather than throwing, because the
/// caller is a text box whose selection moves independently of the text it is handed.
/// </para>
/// </remarks>
public static class MarkdownSyntax
{
    /// <summary>
    /// Wraps the selection in <paramref name="marker"/>, or unwraps it if it is already wrapped.
    /// </summary>
    /// <remarks>
    /// With an empty selection the word under the caret is used. With no word there either, the
    /// markers are inserted and the caret is left between them, ready to type into.
    /// </remarks>
    public static MarkdownEdit ToggleWrap(string? text, int start, int length, string marker)
    {
        var source = text ?? string.Empty;
        (start, length) = Clamp(source, start, length);

        if (length == 0)
        {
            (start, length) = WordAt(source, start);
        }

        var selected = source.Substring(start, length);

        // Markers just outside the selection count as wrapped too: double-clicking the word inside
        // **bold** selects only the word, and pressing bold again should still turn it off.
        if (Surrounds(source, start, length, marker))
        {
            var unwrapped = source
                .Remove(start + length, marker.Length)
                .Remove(start - marker.Length, marker.Length);

            return new MarkdownEdit(unwrapped, start - marker.Length, length);
        }

        if (selected.Length >= marker.Length * 2 &&
            selected.StartsWith(marker, StringComparison.Ordinal) &&
            selected.EndsWith(marker, StringComparison.Ordinal))
        {
            var inner = selected.Substring(marker.Length, selected.Length - (marker.Length * 2));
            return new MarkdownEdit(source.Remove(start, length).Insert(start, inner), start, inner.Length);
        }

        var wrapped = marker + selected + marker;

        return new MarkdownEdit(
            source.Remove(start, length).Insert(start, wrapped),
            start + marker.Length,
            selected.Length);
    }

    /// <summary>
    /// Puts <paramref name="prefix"/> at the start of every line the selection touches, or removes
    /// it from all of them when every line already has it.
    /// </summary>
    public static MarkdownEdit TogglePrefix(string? text, int start, int length, string prefix)
    {
        var source = text ?? string.Empty;
        (start, length) = Clamp(source, start, length);

        var from = LineStart(source, start);
        var to = LineEnd(source, start + length);
        var block = source.Substring(from, to - from);
        var lines = block.Split('\n');

        var allPrefixed = lines.All(line => StripPrefix(line, prefix) is not null);
        var rebuilt = new StringBuilder();

        for (var i = 0; i < lines.Length; i++)
        {
            if (i > 0)
            {
                rebuilt.Append('\n');
            }

            rebuilt.Append(allPrefixed ? StripPrefix(lines[i], prefix) : prefix + lines[i]);
        }

        var replaced = rebuilt.ToString();
        var result = source.Remove(from, block.Length).Insert(from, replaced);

        return new MarkdownEdit(result, from, replaced.Length);
    }

    /// <summary>
    /// Numbers every line the selection touches, or removes the numbering when it is already there.
    /// </summary>
    public static MarkdownEdit ToggleOrderedList(string? text, int start, int length)
    {
        var source = text ?? string.Empty;
        (start, length) = Clamp(source, start, length);

        var from = LineStart(source, start);
        var to = LineEnd(source, start + length);
        var block = source.Substring(from, to - from);
        var lines = block.Split('\n');

        var allNumbered = lines.All(line => StripNumber(line) is not null);
        var rebuilt = new StringBuilder();

        for (var i = 0; i < lines.Length; i++)
        {
            if (i > 0)
            {
                rebuilt.Append('\n');
            }

            rebuilt.Append(allNumbered ? StripNumber(lines[i]) : (i + 1) + ". " + lines[i]);
        }

        var replaced = rebuilt.ToString();
        var result = source.Remove(from, block.Length).Insert(from, replaced);

        return new MarkdownEdit(result, from, replaced.Length);
    }

    /// <summary>
    /// Turns the selection into a link. The selected text becomes the label, and with no URL yet the
    /// caret lands inside the empty parentheses, which is where the next thing typed belongs.
    /// </summary>
    public static MarkdownEdit InsertLink(string? text, int start, int length, string? url = null)
    {
        var source = text ?? string.Empty;
        (start, length) = Clamp(source, start, length);

        if (length == 0)
        {
            (start, length) = WordAt(source, start);
        }

        var label = length > 0 ? source.Substring(start, length) : "text";
        var target = url ?? string.Empty;
        var link = "[" + label + "](" + target + ")";
        var result = source.Remove(start, length).Insert(start, link);

        return string.IsNullOrEmpty(target)
            ? new MarkdownEdit(result, start + label.Length + 3, 0)
            : new MarkdownEdit(result, start, link.Length);
    }

    private static bool Surrounds(string text, int start, int length, string marker) =>
        start >= marker.Length &&
        start + length + marker.Length <= text.Length &&
        string.CompareOrdinal(text, start - marker.Length, marker, 0, marker.Length) == 0 &&
        string.CompareOrdinal(text, start + length, marker, 0, marker.Length) == 0;

    /// <summary>Returns the line without the prefix, or null when it does not have one.</summary>
    private static string? StripPrefix(string line, string prefix) =>
        line.StartsWith(prefix, StringComparison.Ordinal) ? line[prefix.Length..] : null;

    /// <summary>Returns the line without its "1. " style numbering, or null when it has none.</summary>
    private static string? StripNumber(string line)
    {
        var digits = 0;

        while (digits < line.Length && char.IsAsciiDigit(line[digits]))
        {
            digits++;
        }

        if (digits == 0 || digits + 1 >= line.Length || line[digits] != '.' || line[digits + 1] != ' ')
        {
            return null;
        }

        return line[(digits + 2)..];
    }

    private static (int Start, int Length) WordAt(string text, int caret)
    {
        if (text.Length == 0)
        {
            return (0, 0);
        }

        var start = Math.Clamp(caret, 0, text.Length);

        while (start > 0 && !char.IsWhiteSpace(text[start - 1]))
        {
            start--;
        }

        var end = Math.Clamp(caret, 0, text.Length);

        while (end < text.Length && !char.IsWhiteSpace(text[end]))
        {
            end++;
        }

        return (start, end - start);
    }

    private static int LineStart(string text, int index)
    {
        var i = Math.Clamp(index, 0, text.Length);

        while (i > 0 && text[i - 1] != '\n')
        {
            i--;
        }

        return i;
    }

    private static int LineEnd(string text, int index)
    {
        var i = Math.Clamp(index, 0, text.Length);

        while (i < text.Length && text[i] != '\n')
        {
            i++;
        }

        return i;
    }

    private static (int Start, int Length) Clamp(string text, int start, int length)
    {
        var clampedStart = Math.Clamp(start, 0, text.Length);
        var clampedLength = Math.Clamp(length, 0, text.Length - clampedStart);
        return (clampedStart, clampedLength);
    }
}
