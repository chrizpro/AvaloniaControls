# Tree

A hierarchical selection control styled for files, categories and nested navigation. It derives
from Avalonia `TreeView`, so data templates, selection and keyboard behavior remain familiar.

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

## API

<Api :rows="[
  { name: 'TreeNode.Icon', type: 'object?', default: 'null', summary: 'Content before the node header.' },
  { name: 'TreeNode.Indent', type: 'Thickness', summary: 'Read-only nesting inset calculated by the tree.' },
  { name: 'IsExpanded / IsSelected', type: 'bool', summary: 'Inherited TreeViewItem state.' },
]" />

<Api kind="methods" :rows="[
  { name: 'ExpandAll()', type: 'void', summary: 'Recursively opens every realized TreeNode.' },
  { name: 'CollapseAll()', type: 'void', summary: 'Recursively closes every TreeNode.' },
]" />
