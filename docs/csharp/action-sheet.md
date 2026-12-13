# ActionSheet Class

A Sheet of actions that closes itself when one is chosen: the thumb-reachable answer to a context menu.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Sheet](/csharp/sheet) → [ActionSheet](/csharp/action-sheet)

```csharp
public class ActionSheet : Sheet
```

## Remarks

Fill it with ActionSheetItems; all sheet dismissal behavior is inherited.

## Constructors

| Name | Description |
| --- | --- |
| `ActionSheet()` | Initializes a new instance of the `ActionSheet` class. |

## Methods

| Name | Description |
| --- | --- |
| `protected virtual OnActionInvoked(ActionSheetItem)` | Raises ActionInvoked. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `ActionInvoked` | `ActionSheetInvokedEventArgs` | Occurs after an action item is invoked. |

## Inherited members

From [Sheet](/csharp/sheet): see the documentation for the members it declares.

## See also

- [ActionSheet component](/components/action-sheet)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
