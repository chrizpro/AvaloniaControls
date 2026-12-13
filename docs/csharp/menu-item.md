# MenuItem Class

One entry in a ContextMenu or MenuFlyout. A header of - makes a separator.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → … → [Avalonia.Controls.MenuItem](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_MenuItem) → [MenuItem](/csharp/menu-item)

```csharp
public class MenuItem : Avalonia.Controls.MenuItem
```

## Constructors

| Name | Description |
| --- | --- |
| `MenuItem()` | Initializes a new instance of the `MenuItem` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `IsDestructiveProperty` | `StyledProperty<bool>` | Identifies the `IsDestructive` property. |
| `GestureTextProperty` | `DirectProperty<MenuItem, string?>` | Identifies the `GestureText` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `GestureText` | `string?` | Gets the inputGesture as the menu writes it, such as Ctrl+S. |
| `IsDestructive` | `bool` | Marks an entry that deletes or cannot be undone. |

## Methods

| Name | Description |
| --- | --- |


## Inherited members

From [Avalonia.Controls.MenuItem](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_MenuItem): see the documentation for the members it declares.

## See also

-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
