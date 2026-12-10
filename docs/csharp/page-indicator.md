# PageIndicator Class

A row of dots, one per page, with the current one marked. Pressing a dot selects its page.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [PageIndicator](/csharp/page-indicator)

```csharp
public class PageIndicator : Control
```

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var dots = new PageIndicator
{
    Count = 5,
    SelectedIndex = 1,
    DotSize = 8,
};
```

## Constructors

| Name | Description |
| --- | --- |
| `PageIndicator()` | Initializes a new instance of the `PageIndicator` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CountProperty` | `StyledProperty<int>` | Identifies the `Count` property. |
| `SelectedIndexProperty` | `StyledProperty<int>` | Identifies the `SelectedIndex` property. |
| `DotSizeProperty` | `StyledProperty<double>` | Identifies the `DotSize` property. |
| `SpacingProperty` | `StyledProperty<double>` | Identifies the `Spacing` property. |
| `CanSelectIndexProperty` | `StyledProperty<Func<int, bool>?>` | Identifies the `CanSelectIndex` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CanSelectIndex` | `Func<int, bool>?` | Gets or sets the composable policy for pointer and imperative selection. |
| `Count` | `int` | Gets or sets how many pages there are. |
| `DotSize` | `double` | Gets or sets the diameter of a dot. The default is `8`. |
| `SelectedIndex` | `int` | Gets or sets the current page. |
| `Spacing` | `double` | Gets or sets the gap between dots. The default is `8`. |

## Methods

| Name | Description |
| --- | --- |
| `protected virtual OnSelectionCommitted(IndexSelectionChangedEventArgs)` | Raises SelectionCommitted. |
| `SelectIndex(int)` | Selects an index through the policy. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `SelectionCommitted` | `IndexSelectionChangedEventArgs` | Occurs after a page dot is selected through the control. |

## Inherited members

From [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control): see the documentation for the members it declares.

## See also

- [PageIndicator component](/components/page-indicator)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
