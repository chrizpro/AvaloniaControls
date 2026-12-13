# DataGridColumnGroup Class

A spanning header above referenced columns or nested groups.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [DataGridColumnGroup](/csharp/data-grid-column-group)

```csharp
public sealed class DataGridColumnGroup : AvaloniaObject
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Columns` | `AvaloniaList<DataGridColumn>` | Columns referenced from DataGrid.Columns. |
| `Groups` | `AvaloniaList<DataGridColumnGroup>` | Nested header groups. |
| `Header` | `object?` | Spanning header content. |
| `HeaderTemplate` | `IDataTemplate?` | Builds custom header controls separately for each visible span. |


## Used by

- [`DataGridColumnGroup.Groups`](/csharp/data-grid-column-group)
