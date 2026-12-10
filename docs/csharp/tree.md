# Tree Class

A hierarchy to browse and pick from: folders, an org chart, categories.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [TreeView](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TreeView) → [Tree](/csharp/tree)

```csharp
public class Tree : TreeView
```

## Remarks

Derives from Avalonia's TreeView, so selection, keyboard navigation (arrows to move, right and left to open and close) and TreeDataTemplate for data are the framework's.

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var tree = new Tree
{
    Items =
    {
        new TreeNode
        {
            Header = "src",
            Items = { new TreeNode { Header = "Program.cs" } },
        },
    },
};
```

## Constructors

| Name | Description |
| --- | --- |
| `Tree()` | Initializes a new instance of the `Tree` class. |

## Methods

| Name | Description |
| --- | --- |
| `CollapseAll()` | Closes every node. |
| `ExpandAll()` | Opens every node, loading children as they appear. |

## Inherited members

From [TreeView](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TreeView): see the documentation for the members it declares.

## See also

- [Tree component](/components/tree)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
