# SheetConverters Class

Detent heights, derived from the space the sheet has to work with.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [SheetConverters](/csharp/sheet-converters)

```csharp
public static class SheetConverters
```

## Remarks

Fractions of the sheet's own bounds rather than fixed pixel heights: a half-height sheet on a 640pt tablet and on a 390pt phone are different numbers and the same idea.

## Constructors

| Name | Description |
| --- | --- |
| `SheetConverters()` | Initializes a new instance of the `SheetConverters` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `Half` | `IValueConverter` | Half the available height. |
| `Large` | `IValueConverter` | Most of the available height. |

## See also

-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
