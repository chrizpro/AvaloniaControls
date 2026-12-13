# Tree Grid

## Overview

Aligned grid columns over the shared hierarchy. Search keeps ancestor paths, sort applies among siblings, and expansion supports lazy children.

## Examples

<Example example="hierarchy-examples" poster="/snapshots/fig-tree-grid-light.png" posterDark="/snapshots/fig-tree-grid-dark.png" :height="800" caption="Expand a branch, search, tick a parent to include its children, and open Archive to load more." />

## Usage notes

See the [Data workflows guide](/guide/data-workflows) for code, selection/query contracts, what your app is responsible for, and known limits.

## API

### Properties

| Property|Type|Default|Description |
| --- | --- | --- | --- |
| Columns | AvaloniaList of DataGridColumn | hierarchy column | Additional selectors receive HierarchyNode. |
| Grid | DataGrid | composed grid | Native grid configuration and view-state APIs. |
| Grid.UseExternalFiltering | bool | true | Keep required ancestor rows visible. |
| Grid.UseExternalSorting | bool | true | Preserve hierarchical sibling sorting. |
| Model | HierarchyModel | private model | Shared hierarchy, expansion, selection and query. |

### Methods

| Method|Returns|Description |
| --- | --- | --- |
| Grid.CreateFilterEditor(column) | ColumnFilterEditor | Edit typed filters for a hierarchy column. |
| Grid.SaveViewState() | DataGridViewState | Save column order, filters, sorts and layout. |
| Model.Refresh() | void | Refresh loaded hierarchy after callback changes. |

### Events

| Event|Arguments|Description |
| --- | --- | --- |
| Model.Changed | EventArgs | Visible hierarchy or node state changed. |
| Grid.SortChanged | EventArgs | Native column sort changed. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|TreeGrid`. Entries written as `TreeGrid:state` are selector forms: append the pseudo-class to the type selector, such as `kit|TreeGrid:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target|Purpose |
| --- | --- |
| Native list, button, field and grid themes | Reuse the host theme and existing Kit tokens. |
| Control classes / external templates | Customize composition through templates and native control styles. |

