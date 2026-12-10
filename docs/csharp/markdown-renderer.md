# MarkdownRenderer Class

Turns a subset of markdown into Avalonia controls for the editor's preview.

**Namespace:** `AvaloniaControls.Kit.Text`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [MarkdownRenderer](/csharp/markdown-renderer)

```csharp
public static class MarkdownRenderer
```

## Remarks

A subset on purpose, and a small one: headings, emphasis, inline code, strikethrough, links, quotes, bullet and numbered lists, and fenced code. Tables, footnotes, nested lists and HTML are not handled, and the editor's documentation says so rather than letting a reader discover it. Rendering markdown fully is a library's worth of work, and pulling one in would put a parser dependency into a control library that currently has none. Colors and sizes are bound to the theme's resources rather than resolved once, so the preview follows a theme change like every other control does.

## Constructors

| Name | Description |
| --- | --- |
| `MarkdownRenderer()` | Initializes a new instance of the `MarkdownRenderer` class. |

## Methods

| Name | Description |
| --- | --- |
| `Render(string?, StyledElement)` | Builds the preview for markdown, themed from host. |

## See also

-[AvaloniaControls.Kit.Text namespace](/csharp/namespaces/text)
