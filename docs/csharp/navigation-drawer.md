# NavigationDrawer Class

A panel that slides in from the leading edge over a scrim, for top-level destinations.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [NavigationDrawer](/csharp/navigation-drawer)

```csharp
public class NavigationDrawer : ContentControl
```

## Constructors

| Name | Description |
| --- | --- |
| `NavigationDrawer()` | Initializes a new instance of the `NavigationDrawer` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `DrawerProperty` | `StyledProperty<object?>` | Identifies the `Drawer` property. |
| `DrawerTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `DrawerTemplate` property. |
| `IsOpenProperty` | `StyledProperty<bool>` | Identifies the `IsOpen` property. |
| `DrawerWidthProperty` | `StyledProperty<double>` | Identifies the `DrawerWidth` property. |
| `IsDismissableProperty` | `StyledProperty<bool>` | Identifies the `IsDismissable` property. |
| `TrapFocusProperty` | `StyledProperty<bool>` | Identifies the TrapFocus property. |
| `RestoreFocusProperty` | `StyledProperty<bool>` | Identifies the RestoreFocus property. |
| `InitialFocusControlProperty` | `StyledProperty<Control?>` | Identifies the InitialFocusControl property. |
| `FinalFocusControlProperty` | `StyledProperty<Control?>` | Identifies the FinalFocusControl property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CloseCommand` | `ICommand` | Closes the drawer from an MVVM command. |
| `Drawer` | `object?` | Gets or sets what the drawer holds. |
| `DrawerTemplate` | `IDataTemplate?` | Builds the drawer from Drawer when it is not a control. |
| `DrawerWidth` | `double` | Gets or sets the width of the drawer panel. The default is `288`. |
| `FinalFocusControl` | `Control?` | Optional focus target when the surface closes. |
| `InitialFocusControl` | `Control?` | Optional first focus target inside the open surface. |
| `IsDismissable` | `bool` | Gets or sets whether a press on the scrim, or Escape, closes the drawer. The default is `true`. |
| `IsOpen` | `bool` | Gets or sets whether the drawer is showing. |
| `OpenCommand` | `ICommand` | Opens the drawer from an MVVM command. |
| `RestoreFocus` | `bool` | Returns focus to the trigger or FinalFocusControl when closed. |
| `TrapFocus` | `bool` | Cycles Tab and Shift+Tab within the open surface. |

## Methods

| Name | Description |
| --- | --- |
| `Close()` | Closes the drawer regardless of IsDismissable. |
| `protected virtual OnClosed()` | Raises Closed. |
| `protected virtual OnClosing(CancelEventArgs)` | Raises Closing. |
| `protected virtual OnOpened()` | Raises Opened. |
| `protected virtual OnOpening(CancelEventArgs)` | Raises Opening. |
| `Open()` | Opens the drawer. |
| `Toggle()` | Opens or closes the drawer, preserving an existing IsOpen binding. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Closed` | `EventArgs` | Occurs after closing. |
| `Closing` | `CancelEventArgs` | Occurs when Closing. |
| `Opened` | `EventArgs` | Occurs after opening. |
| `Opening` | `CancelEventArgs` | Occurs before opening or closing. |

## Inherited members

From [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl): see the documentation for the members it declares.

## See also

- [NavigationDrawer component](/components/navigation-drawer)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
