# ActionSheetItem Class

One action in an ActionSheet: a full-width, touch-height row.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Button](/csharp/button) → [ActionSheetItem](/csharp/action-sheet-item)

```csharp
public class ActionSheetItem : Avalonia.Controls.Button
```

## Constructors

| Name | Description |
| --- | --- |
| `ActionSheetItem()` | Initializes a new instance of the `ActionSheetItem` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `IconProperty` | `StyledProperty<object?>` | Identifies the `Icon` property. |
| `IsDestructiveProperty` | `StyledProperty<bool>` | Identifies the `IsDestructive` property. |
| `StaysOpenProperty` | `StyledProperty<bool>` | Identifies the `StaysOpen` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Icon` | `object?` | Gets or sets the content shown before the label. |
| `IsDestructive` | `bool` | Marks an action that deletes or cannot be undone. |
| `StaysOpen` | `bool` | Keeps the sheet open after this action runs. |

## Inherited members

From [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button): see the documentation for the members it declares.

## See also

-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
