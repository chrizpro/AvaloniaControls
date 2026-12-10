# MeterItem Class

One labeled share of a `MeterGroup`.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [MeterItem](/csharp/meter-item)

```csharp
public sealed class MeterItem : AvaloniaObject
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Brush` | `IBrush?` | The color of the segment and its legend dot. Unset, the group picks the next color from its palette. |
| `Label` | `string?` | What the share is, such as "Documents". Shown in the legend. |
| `Value` | `double` | How much of the whole this is, in the same unit as the group's `Maximum`. Negative values count as zero. |


## Used by

- [`MeterItem.brush`](/csharp/meter-item)
- [`MeterGroup.Items`](/csharp/meter-group)
