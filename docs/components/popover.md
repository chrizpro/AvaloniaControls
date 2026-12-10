# Popover

## Overview

A Kit facade over Avalonia Flyout. Native placement, collision handling and light dismissal remain responsible for the popup surface.

## Examples

<Example example="composition-examples" poster="/images/advanced-examples.svg" :height="760" caption="Run the example to try these features." />

## Usage notes

See the [Advanced controls guide](/guide/advanced-controls) for interaction contracts, application responsibilities and remaining gaps.

## API

### Properties

| Property|Type|Default|Description |
| --- | --- | --- | --- |
| Content | object? | null | Native flyout content. |
| Placement | PlacementMode | Bottom | Placement relative to the target. |

### Methods

| Method|Returns|Description |
| --- | --- | --- |
| OpenFor(target) | void | Show at a control. |

### Events

| Event|Arguments|Description |
| --- | --- | --- |
| OpenedForTarget | EventArgs | Native flyout opened. |
| CloseRequested | CancelEventArgs | Cancelable close request. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Popover`. Entries written as `Popover:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Popover:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| Kit surface, foreground, primary and outline resources | Shared colors used by the composed/native controls. |
