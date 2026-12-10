# Data Paginator

## Overview

A data-page footer with row counts, rows per page and first/previous/next/last actions. A null total supports datasets whose size is unknown.

## Examples

<Example example="composition-examples" poster="/images/advanced-examples.svg" :height="760" caption="Run the example to try these features." />

## Usage notes

See the [Advanced controls guide](/guide/advanced-controls) for interaction contracts, application responsibilities and remaining gaps.

## API

### Properties

| Property|Type|Default|Description |
| --- | --- | --- | --- |
| HasNextPage | bool | false | Whether next is available with an unknown total. |
| PageIndex | int | 0 | Zero-based page; binds two-way. |
| PageSize | int | 10 | Rows per page; binds two-way. |
| PageSizes | `ObservableCollection<int>` | 10, 25, 50, 100 | Available size choices. |
| TotalCount | int? | null | Known total, or null. |

### Methods

| Method|Returns|Description |
| --- | --- | --- |
| RequestPage(page) | bool | Request a permitted index through the user action contract. |

### Events

| Event|Arguments|Description |
| --- | --- | --- |
| PageRequested | EventArgs | User chose a page or size. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|DataPaginator`. Entries written as `DataPaginator:state` are selector forms: append the pseudo-class to the type selector, such as `kit|DataPaginator:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| Kit surface, foreground, primary and outline resources | Shared colors used by the composed/native controls. |
