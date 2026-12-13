# Markdown helpers

**Namespace:** `AvaloniaControls.Kit.Text`

Use these existing public helpers to build a small editor toolbar or a code-created preview without
subclassing a component.

## MarkdownSyntax and MarkdownEdit

`MarkdownSyntax` is a static class. Each operation returns a new
`MarkdownEdit(string Text, int SelectionStart, int SelectionLength)`, a readonly record struct.
It does not modify an editor for you.

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Text;

var editor = new TextBox { Text = "hello", SelectionStart = 0, SelectionEnd = 5 };
var edit = MarkdownSyntax.ToggleWrap(
    editor.Text, editor.SelectionStart,
    editor.SelectionEnd - editor.SelectionStart, "**");

editor.Text = edit.Text;
editor.SelectionStart = edit.SelectionStart;
editor.SelectionEnd = edit.SelectionStart + edit.SelectionLength;
```

If `Text` is bound, apply the returned text through the owning view model instead of replacing its
binding with a local property assignment. Preserve the returned selection in the view.

| Method | Operation |
| --- | --- |
| `ToggleWrap(text, start, length, marker)` | Add or remove surrounding markers, such as `**` or `*`. |
| `TogglePrefix(text, start, length, prefix)` | Toggle a prefix on selected lines, such as `> `. |
| `ToggleOrderedList(text, start, length)` | Toggle numbered list prefixes. |
| `InsertLink(text, start, length, url = null)` | Insert link syntax, returning the resulting selection. |

Text arguments accept null, and selection ranges are clamped. These are text-edit operations,
not a full Markdown document model.

## MarkdownRenderer

`MarkdownRenderer.Render(string? markdown, StyledElement host)` returns an Avalonia `Control`.
The host supplies theme-resource lookup context.

```csharp
var previewHost = new ContentControl();
// Attach the host to your themed view before rendering.
previewHost.Content = MarkdownRenderer.Render("# Notes\n\nHello **world**.", previewHost);
```

Rendering creates controls, so run it on the UI thread. Re-render when the source text changes.
The renderer supports a lightweight subset including headings, emphasis, inline and fenced code,
links, quotes, and lists; it is not a full Markdown/HTML engine. Do not assume support for tables,
footnotes, or nested lists.

See [Rich Text Editor](/components/rich-text-editor) for the ready-made editing component.
