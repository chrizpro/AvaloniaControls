# Tree

## Overview

A hierarchical selection control styled for files, categories and nested navigation. It derives
from Avalonia `TreeView`, so data templates, selection and keyboard behavior remain familiar.

## Examples

```xml
<kit:Tree x:Name="Files" SelectedItem="{Binding SelectedNode}">
  <kit:TreeNode Header="src" Icon="▭" IsExpanded="True">
    <kit:TreeNode Header="Program.cs" Icon="▤" />
    <kit:TreeNode Header="Themes" Icon="▭">
      <kit:TreeNode Header="Tokens.axaml" Icon="▤" />
    </kit:TreeNode>
  </kit:TreeNode>
</kit:Tree>
```

<Example example="tree" poster="/snapshots/fig-tree-light.png" posterDark="/snapshots/fig-tree-dark.png" :height="480" caption="Nested nodes plus explicit Expand all and Collapse all behavior." />

For view-model data, set `ItemsSource` and use a hierarchical tree data template. Use `TreeNode`
when declaring a small static hierarchy directly in XAML.

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `ItemsSource` | `IEnumerable?` | `null` | Inherited from ItemsControl. |
| `ItemTemplate` | `IDataTemplate?` | `null` | Inherited from ItemsControl. |
| `SelectedItem` | `object?` | `—` | Inherited from TreeView. |
| `SelectedItems` | `IList` | `—` | Inherited from TreeView. |
| `TreeNode.Icon` | `object?` | `null` | A glyph before the header. |
| `TreeNode.Indent` | `Thickness` | `—` | The indent for this node's depth in the tree. |
| `TreeNode.ItemsSource` | `IEnumerable?` | `null` | Inherited from ItemsControl. |
| `TreeNode.ItemTemplate` | `IDataTemplate?` | `null` | Inherited from ItemsControl. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `CollapseAll()` | `void` | Recursively closes every TreeNode. |
| `ExpandAll()` | `void` | Recursively opens every realized TreeNode. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `SelectionChanged` | `SelectionChangedEventArgs` | Inherited from TreeView. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Tree`. Entries written as `Tree:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Tree:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `Tree`, `TreeNode` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushDisabledForeground` | Disabled Foreground brush from the active theme. |
| `KitBrushFocusRing` | Focus Ring brush from the active theme. |
| `KitBrushForeground` | Foreground brush from the active theme. |
| `KitBrushForegroundMuted` | Foreground Muted brush from the active theme. |
| `KitBrushHover` | Hover brush from the active theme. |
| `KitBrushPrimarySubtle` | Primary Subtle brush from the active theme. |
| `KitBrushPrimaryText` | Primary Text brush from the active theme. |
| `KitFontSizeMd` | Font Size Md theme metric. |
| `KitRadiusSm` | Radius Sm theme metric. |
| `KitTreeChevron` | Tree Chevron theme metric. |
| `TreeNode:has-icon` | State selector maintained by the control; use it in styles to customize that state. |
