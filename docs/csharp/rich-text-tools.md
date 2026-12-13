# RichTextTools Enum

Which formatting buttons a `RichTextEditor` offers.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [RichTextTools](/csharp/rich-text-tools)

```csharp
public enum RichTextTools
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new RichTextEditor { Tools = RichTextTools.None };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `None` | 0 | No toolbar. The keyboard shortcuts still work. |
| `Bold` | 1 | Bold, from Ctrl+B. |
| `Italic` | 2 | Italic, from Ctrl+I. |
| `Strikethrough` | 4 | Strikethrough. |
| `Code` | 8 | Inline code. |
| `Heading` | 16 | Second-level heading on the lines the selection touches. |
| `Quote` | 32 | Block quote. |
| `BulletList` | 64 | Bullet list. |
| `NumberedList` | 128 | Numbered list. |
| `Link` | 256 | Link, from Ctrl+K. |
| `All` | Bold | Italic | Strikethrough | Code | Heading | Quote | BulletList | NumberedList | Link | Everything. The default. |

## Used by

- [`RichTextEditor.Tools`](/csharp/rich-text-editor)
