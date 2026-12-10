# SpeedDial Class

A floating action button that fans out a few related actions when pressed: New, with Photo, Document and Folder behind it.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [SpeedDial](/csharp/speed-dial)

```csharp
public class SpeedDial : ItemsControl
```

## Constructors

| Name | Description |
| --- | --- |
| `SpeedDial()` | Initializes a new instance of the `SpeedDial` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `IsOpenProperty` | `StyledProperty<bool>` | Identifies the `IsOpen` property. |
| `IconProperty` | `StyledProperty<object?>` | Identifies the `Icon` property. |
| `DirectionProperty` | `StyledProperty<SpeedDialDirection>` | Identifies the `Direction` property. |
| `CloseOnActionProperty` | `StyledProperty<bool>` | Identifies the `CloseOnAction` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CloseOnAction` | `bool` | Gets or sets whether choosing an action closes the dial. The default is `true`. |
| `Direction` | `SpeedDialDirection` | Gets or sets which way the actions open. |
| `Icon` | `object?` | Gets or sets what the main button shows. The default is `"+"`. |
| `IsOpen` | `bool` | Gets or sets whether the actions are showing. |

## Methods

| Name | Description |
| --- | --- |
| `Close()` | Closes the actions. |
| `Open()` | Opens the actions. |

## Inherited members

From [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl): see the documentation for the members it declares.

## See also

- [SpeedDial component](/components/speed-dial)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
