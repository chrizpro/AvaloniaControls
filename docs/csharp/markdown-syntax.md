# MarkdownSyntax Class

Applies and removes markdown syntax around a selection.

**Namespace:** `AvaloniaControls.Kit.Text`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [MarkdownSyntax](/csharp/markdown-syntax)

```csharp
public static class MarkdownSyntax
```

## Remarks

Pure string work, deliberately kept away from the control. Every formatting command in the editor is one call into here, so the behavior that is easy to get wrong — toggling a marker back off, expanding an empty selection to the word under the caret, prefixing several lines at once — can be tested without a UI. Every method is total: an out-of-range selection is clamped rather than throwing, because the caller is a text box whose selection moves independently of the text it is handed.

## Constructors

| Name | Description |
| --- | --- |
| `MarkdownSyntax()` | Initializes a new instance of the `MarkdownSyntax` class. |

## Methods

| Name | Description |
| --- | --- |
| `InsertLink(string?, int, int, string?)` | Turns the selection into a link. |
| `ToggleOrderedList(string?, int, int)` | Numbers every line the selection touches, or removes the numbering when it is already there. |
| `TogglePrefix(string?, int, int, string)` | Puts prefix at the start of every line the selection touches, or removes it from all of them when every line already has it. |
| `ToggleWrap(string?, int, int, string)` | Wraps the selection in marker, or unwraps it if it is already wrapped. |

## See also

-[AvaloniaControls.Kit.Text namespace](/csharp/namespaces/text)
