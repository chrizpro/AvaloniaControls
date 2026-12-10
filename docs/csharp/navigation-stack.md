# NavigationStack Class

A stack of pages with push and pop, a slide between them, and the platform back gesture wired to Pop.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [NavigationStack](/csharp/navigation-stack)

```csharp
public class NavigationStack : TemplatedControl
```

## Remarks

A page is any object: a control is shown as it is, anything else goes through PageTemplate or the application's data templates, so a stack of view models works without the stack knowing what a view is.

## Constructors

| Name | Description |
| --- | --- |
| `NavigationStack()` | Initializes a new instance of the `NavigationStack` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `RootProperty` | `StyledProperty<object?>` | Identifies the `Root` property. |
| `PageTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `PageTemplate` property. |
| `CurrentPageProperty` | `DirectProperty<NavigationStack, object?>` | Identifies the `CurrentPage` property. |
| `DepthProperty` | `DirectProperty<NavigationStack, int>` | Identifies the `Depth` property. |
| `CanGoBackProperty` | `DirectProperty<NavigationStack, bool>` | Identifies the `CanGoBack` property. |
| `NavigationGuardProperty` | `StyledProperty<Func<NavigationStackEventArgs, bool>?>` | Identifies the `NavigationGuard` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `BackCommand` | `ICommand` | Pops one page. |
| `CanGoBack` | `bool` | Gets whether there is a page under the current one. |
| `CurrentPage` | `object?` | Gets the page on top of the stack. |
| `Depth` | `int` | Gets how many pages are stacked, the root included. |
| `NavigationGuard` | `Func<NavigationStackEventArgs, bool>?` | Gets or sets the composable policy evaluated before method-driven navigation. |
| `Pages` | `IReadOnlyList<object>` | Gets the stacked pages, root first. |
| `PageTemplate` | `IDataTemplate?` | Builds the view for a page that is not already a control. |
| `Root` | `object?` | Gets or sets the first page. |

## Methods

| Name | Description |
| --- | --- |
| `protected virtual OnNavigated(NavigationStackEventArgs)` | Raises the detailed and compatibility completion events. |
| `protected virtual OnNavigating(NavigationStackEventArgs)` | Raises Navigating. |
| `Pop()` | Removes the top page. |
| `PopToRoot()` | Removes every page above the root. |
| `Push(object)` | Puts a page on top of the stack. |
| `Replace(object)` | Swaps the top page for another without growing the stack. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Navigated` | `EventArgs` | Occurs after the page on top changes. |
| `Navigating` | `NavigationStackEventArgs` | Occurs before a method-driven stack mutation. |
| `NavigationCompleted` | `NavigationStackEventArgs` | Occurs after a stack mutation with its source, destination, and operation. |

## Inherited members

From [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl): see the documentation for the members it declares.

## See also

- [NavigationStack component](/components/navigation-stack)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
