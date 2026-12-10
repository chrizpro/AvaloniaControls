# Breadcrumb

## Overview

The path from the root to the current page, each step a link back to it. The last crumb is the current page and is not a link.

## Examples

### Presentation and behavior options


<Example example="breadcrumb-options" poster="/snapshots/fig-breadcrumb-options-light.png" posterDark="/snapshots/fig-breadcrumb-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<kit:Breadcrumb MaxItems="3" CollapsedLabel="More" Separator="›"
                ItemsSource="{Binding CurrentPath}" />
```

`SeparatorTemplate` renders separator data without changing navigation behavior. `CollapsedLabel` replaces the ellipsis affordance and inherits into breadcrumb items. Clicking it still expands the hidden middle; it is not a navigation command. The current-page crumb remains non-navigating. Use `ItemTemplate` to customize the crumb content.

Shows the path from a root to the current page. Earlier crumbs navigate back; the final crumb names
the current location and is deliberately not interactive.

```xml
<kit:Breadcrumb ItemsSource="{Binding Path}"
                MaxItems="4"
                Command="{Binding NavigateToAncestorCommand}"
                ItemInvoked="OnCrumbInvoked" />
```

<Example example="breadcrumb" poster="/snapshots/fig-breadcrumb-light.png" posterDark="/snapshots/fig-breadcrumb-dark.png" :height="300" caption="Long paths collapse their middle while preserving the root and recent context." />

When the item count exceeds `MaxItems`, an ellipsis replaces the middle. Pressing it expands the
path in place. Bind `IsExpanded` if that disclosure state belongs to your view model. `Command`
receives the item; `ItemInvoked` also provides its original index.

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CollapsedLabel` | `string` | `…` | Label of the collapsed-middle expansion affordance. |
| `Command` | `ICommand?` | `null` | Runs with the invoked ancestor item. |
| `IsExpanded` | `bool` | `false` | Whether a collapsed path has been disclosed. |
| `ItemsSource` | `IEnumerable?` | `null` | Inherited from ItemsControl. |
| `ItemTemplate` | `IDataTemplate?` | `null` | Inherited from ItemsControl. |
| `MaxItems` | `int` | `0` | Visible item budget; zero never collapses. |
| `Separator` | `object?` | `/` | Content drawn between crumbs. |
| `SeparatorTemplate` | `IDataTemplate?` | `null` | Template used to render the separator. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Collapse(int count, int maxItems, bool expanded)` | `ValueTuple<int, int>` | Which crumbs a path of count shows, and which one stands for the hidden middle. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `ItemInvoked` | [`BreadcrumbEventArgs`](/csharp/breadcrumb-event-args) | Reports the ancestor item and its index. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Breadcrumb`. Entries written as `Breadcrumb:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Breadcrumb:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


Use the properties above for presentation options and [theme tokens](/guide/theming) for application-wide appearance.

| Token or style target | Purpose |
| --- | --- |
| `Breadcrumb` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
