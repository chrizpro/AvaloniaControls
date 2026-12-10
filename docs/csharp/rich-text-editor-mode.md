# RichTextEditorMode Enum

Which panes a `RichTextEditor` shows.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [RichTextEditorMode](/csharp/rich-text-editor-mode)

```csharp
public enum RichTextEditorMode
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new RichTextEditor { Mode = RichTextEditorMode.Edit };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Edit` | 0 | The source only, for a field where the markdown itself is the point. |
| `Split` | 1 | Source and preview side by side, stacking when there is no room for two columns. The default. |
| `Preview` | 2 | The rendered result only. |

## Used by

- [`RichTextEditor.Mode`](/csharp/rich-text-editor)
