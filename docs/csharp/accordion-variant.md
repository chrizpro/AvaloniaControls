# AccordionVariant Enum

How the panels of an `Accordion` are drawn.

**Namespace:** `AvaloniaControls.Kit.Controls`
**Assembly:** `AvaloniaControls.Kit`
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [AccordionVariant](/csharp/accordion-variant)

```csharp
public enum AccordionVariant
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Accordion { Variant = AccordionVariant.Plain };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Outlined` | 0 | Each panel is a bordered card. The default. |
| `Plain` | 1 | No card: a thin rule under each panel, so the accordion sits quietly in the page. |
| `Filled` | 2 | Each panel is a tinted card with no border. |

## Used by

- [`Accordion.Variant`](/csharp/accordion)
- [`AccordionItem.Variant`](/csharp/accordion-item)
