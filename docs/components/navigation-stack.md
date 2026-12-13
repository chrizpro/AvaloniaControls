# Navigation Stack

## Overview

`NavigationStack` holds a stack of pages: push one to go forward, pop to come back, with a slide
between them. It is the piece every phone app otherwise writes for itself.

## Examples

<Example
  example="navigation-stack"
  poster="/snapshots/fig-navigation-stack-light.png"
  posterDark="/snapshots/fig-navigation-stack-dark.png"
  :height="600"
  caption="Open a project, go a level deeper, then come back with the bar button."
  phoneOnly />

```xml
<kit:NavigationStack x:Name="Stack">
    <views:ProjectListView />
</kit:NavigationStack>
```

```csharp
Stack.Push(new ProjectDetailViewModel(project));   // forward
Stack.Pop();                                       // back
BackButton.Command = Stack.BackCommand;            // disables itself on the root
```

A page is any object. A control is shown as it is; anything else goes through `PageTemplate` or the
data templates of the application, so a stack of view models works without the stack knowing what a
view is.

### Guarding navigation

Set `NavigationGuard` for a screen-level rule, such as refusing to leave an invalid editor. It sees
the operation, source, destination, and current depth before mutation. `Navigating` provides the
same cancelable decision as an event; derived stacks can override `OnNavigating`.

Every mutation method returns whether it committed. `NavigationCompleted` carries the detailed
operation while the original `Navigated` event remains as a simple compatibility notification.

### Going back

Three things pop a page, and they are all the same call:

- `BackCommand`, for the button in a `TopAppBar`. It reports `CanExecute` as false on the root, so
  the button disables itself.
- The platform back request, which is how the Android back button and back gesture arrive. The
  stack claims it only when there is a page to pop, so on the root it still leaves the application.
- Alt+Left, and the browser-back key, while focus is inside the stack.

## Usage notes

### Not in this version

An interactive edge swipe that drags the page back under the finger. The slide is a transition that
runs to completion, not a gesture that follows the pointer.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `BackCommand` | `ICommand` | `—` | Pops one page. Bind a back button to it; it disables itself on the root. |
| `CanGoBack` | `bool` | `—` | Whether there is a page under the current one. |
| `CurrentPage` | `object?` | `—` | The page on top. |
| `Depth` | `int` | `—` | How many pages are stacked, the root included. |
| `NavigationGuard` | `Func<`[`NavigationStackEventArgs`](/csharp/navigation-stack-event-args)`, bool>?` | `null` | Composable policy evaluated before method-driven navigation. |
| `Pages` | `IReadOnlyList<object>` | `—` | The stacked pages, root first. |
| `PageTemplate` | `IDataTemplate?` | `null` | Builds the view for a page that is not already a control. |
| `Root` | `object?` | `null` | The first page, and the XAML content. Setting it discards everything stacked above. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Pop()` | `bool` | Removes the top page. Returns false on the root. |
| `PopToRoot()` | `bool` | Removes every page above the root. |
| `Push(object page)` | `bool` | Puts a page on top and reports whether navigation committed. |
| `Replace(object page)` | `bool` | Swaps the top page without growing the stack. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Navigated` | `EventArgs` | The page on top changed. |
| `Navigating` | [`NavigationStackEventArgs`](/csharp/navigation-stack-event-args) | Raised before a method-driven stack mutation. |
| `NavigationCompleted` | [`NavigationStackEventArgs`](/csharp/navigation-stack-event-args) | Detailed notification after a stack mutation. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|NavigationStack`. Entries written as `NavigationStack:state` are selector forms: append the pseudo-class to the type selector, such as `kit|NavigationStack:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `NavigationStack` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushSurface` | Surface brush from the active theme. |
| `NavigationStack:can-go-back` | State selector maintained by the control; use it in styles to customize that state. |
