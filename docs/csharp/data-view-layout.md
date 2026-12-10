# DataViewLayout Enum

Provides data view layout.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [DataViewLayout](/csharp/data-view-layout)

```csharp
public enum DataViewLayout
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new DataView { Layout = DataViewLayout.List };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `List` | 0 | A native virtualized vertical list. |
| `Tiles` | 1 | A wrapping tile layout; this mode is not virtualized. |

## Used by

- `DataView.Layout`
