# Tree Selection and Hierarchy

## Overview

Choose nested values with stable keys. TreeSelect supplies a popup field; HierarchicalTree supplies the searchable list; both use HierarchyModel.

## Examples

<Example example="hierarchy-examples" poster="/snapshots/fig-tree-select-light.png" posterDark="/snapshots/fig-tree-select-dark.png" :height="800" caption="Open the field, search, tick a parent to include its children, and open Archive to load more." />

## Usage notes

See the [Data workflows guide](/guide/data-workflows) for code, selection/query contracts, what your app is responsible for, and known limits.

## API

### Properties

| Property|Type|Default|Description |
| --- | --- | --- | --- |
| ErrorText | string? | null | External validation message. |
| ExpandedKeys (model) | key collection | empty | Saved expansion independent of search. |
| IsReadOnly | bool | false | Prevent user selection changes. |
| LoadChildrenAsync (node) | async callback | null | Load lazy children with a cancellation token. |
| Model | HierarchyModel | private model | Shared nodes, query, expansion and selection. |
| Placeholder | string | Choose a node | Text when no value is selected. |
| SelectedKey | object? | null | Two-way single-selection value. |
| SelectedKeys / ExcludedKeys (model) | key collections | empty | Included nodes and excluded subtree roots. |
| SelectionMode | HierarchySelectionMode | Single | Single, independent, leaf or subtree selection. |

### Methods

| Method|Returns|Description |
| --- | --- | --- |
| Model.CancelLoads() | void | Cancel pending child requests. |
| Model.Dispose() | void | Cancel loading and release observed nodes. |
| Model.LoadChildrenAsync(node) | Task of bool | Load or retry children. |
| Model.Refresh() | void | Rebuild visible rows after callback/policy changes. |
| Model.Select(node, selected) | bool | Apply the explicit selection policy. |
| Model.SetExpandedAsync(node, expanded) | Task of bool | Expand/collapse; load lazy children when needed. |

### Events

| Event|Arguments|Description |
| --- | --- | --- |
| TreeSelect.SelectionChanged | EventArgs | Key-based selection changed. |
| HierarchicalTree.NodeInvoked | HierarchyNodeEventArgs | A user selection was accepted. |
| Model.Changed | EventArgs | Hierarchy, query, loading or selection changed. |
| Model.SelectionChanged | EventArgs | Included or excluded keys changed. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|TreeSelectionandHierarchy`. Entries written as `TreeSelectionandHierarchy:state` are selector forms: append the pseudo-class to the type selector, such as `kit|TreeSelectionandHierarchy:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target|Purpose |
| --- | --- |
| Native list, button, field and grid themes | Reuse the host theme and existing Kit tokens. |
| Control classes / external templates | Customize composition through templates and native control styles. |

