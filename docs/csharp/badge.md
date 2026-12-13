# Badge Class

A compact count or status label used to annotate another element.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Badge](/csharp/badge)

```csharp
public class Badge : ContentControl
```

## Remarks

Set Count for a number, which is capped at MaxCount and hides itself at zero; set Content for anything else; or set IsDot for a plain indicator.

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var unread = new Badge { Count = 120, MaxCount = 99 };
```

## Constructors

| Name | Description |
| --- | --- |
| `Badge()` | Initializes a new instance of the `Badge` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `IsInvisibleProperty` | `StyledProperty<bool>` | Identifies the `IsInvisible` property. |
| `CountFormatterProperty` | `StyledProperty<Func<int, string>?>` | Identifies the `CountFormatter` property. |
| `IsDotProperty` | `StyledProperty<bool>` | Identifies the `IsDot` property. |
| `VariantProperty` | `StyledProperty<BadgeVariant>` | Identifies the `Variant` property. |
| `CountProperty` | `StyledProperty<int?>` | Identifies the `Count` property. |
| `MaxCountProperty` | `StyledProperty<int>` | Identifies the `MaxCount` property. |
| `ShowZeroProperty` | `StyledProperty<bool>` | Identifies the `ShowZero` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Count` | `int?` | Gets or sets a number to show. |
| `CountFormatter` | `Func<int, string>?` | Gets or sets the optional formatter for counts, including values above MaxCount. The default is `null`. |
| `IsDot` | `bool` | Gets or sets whether this badge is rendered as a content-free status dot. |
| `IsInvisible` | `bool` | Gets or sets whether the badge is hidden. Hiding it does not change its count. The default is `false`. |
| `MaxCount` | `int` | Gets or sets the largest count shown exactly. The default is `99`. |
| `ShowZero` | `bool` | Gets or sets whether a Count of zero is shown rather than hidden. |
| `Variant` | `BadgeVariant` | Gets or sets the color treatment. |

## Methods

| Name | Description |
| --- | --- |
| `FormatCount(int, int)` | The text a Count is shown as: the number, or the cap followed by a plus. |

## Inherited members

From [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl): see the documentation for the members it declares.

## See also

- [Badge component](/components/badge)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
