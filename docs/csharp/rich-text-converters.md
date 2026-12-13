# RichTextConverters Class

One converter per toolbar button, each answering "is my flag set?".

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [RichTextConverters](/csharp/rich-text-converters)

```csharp
public static class RichTextConverters
```

## Remarks

A converter apiece rather than one taking a parameter: a style setter cannot pass a ConverterParameter, and the alternative — a bool property on the control for every tool — would put nine derived properties on the public surface to serve nine template bindings.

## Constructors

| Name | Description |
| --- | --- |
| `RichTextConverters()` | Initializes a new instance of the `RichTextConverters` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `Bold` | `IValueConverter` | True when the bold button is switched on. |
| `Italic` | `IValueConverter` | True when the italic button is switched on. |
| `Strikethrough` | `IValueConverter` | True when the strikethrough button is switched on. |
| `Code` | `IValueConverter` | True when the code button is switched on. |
| `Heading` | `IValueConverter` | True when the heading button is switched on. |
| `Quote` | `IValueConverter` | True when the quote button is switched on. |
| `BulletList` | `IValueConverter` | True when the bullet-list button is switched on. |
| `NumberedList` | `IValueConverter` | True when the numbered-list button is switched on. |
| `Link` | `IValueConverter` | True when the link button is switched on. |

## See also

-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
