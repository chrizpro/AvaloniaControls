# DataGridCellsPanel Class

Lays one child out per visible column, at the widths the owning DataGrid settled on. The header and every row share it, which is what keeps them aligned.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [Panel](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Panel) → [DataGridCellsPanel](/csharp/data-grid-cells-panel)
**Derived:** `DataGridCellsPresenter`, `DataGridHeadersPresenter`

```csharp
public abstract class DataGridCellsPanel : Panel
```

## Constructors

| Name | Description |
| --- | --- |
| `DataGridCellsPanel()` | Initializes a new instance of the `DataGridCellsPanel` class. |

## Methods

| Name | Description |
| --- | --- |
| `protected abstract CreateCell(DataGridColumn)` | Builds the child for a column. |
| `protected abstract SyncCell(Control, DataGrid, bool)` | Pushes grid-wide appearance to one child. |

## Inherited members

From [Panel](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Panel): see the documentation for the members it declares.

## See also

-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
