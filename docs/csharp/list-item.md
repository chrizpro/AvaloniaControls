# ListItem Class

One row, with optional leading, supporting and trailing content and an optional value at the trailing edge. It is the row a List is made of, and it works equally well on its own.

**Namespace:** `AvaloniaControls.Kit.Controls`
**Assembly:** `AvaloniaControls.Kit`
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [ListBoxItem](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ListBoxItem) → [ListItem](/csharp/list-item)

```csharp
public class ListItem : ListBoxItem
```

## Remarks

In a `List` the row is selectable, takes its density and divider from the list, and is created for each item. On its own it is a presentation row: set `IsSelected` yourself, or call `Select()`, and it adds no selection or click behavior of its own. A settings screen is a column of these with a `Value` on each.

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var row = new ListItem
{
    Content = "Appearance",
    SupportingText = "Use your device preference.",
    Value = "System",
};
row.SelectionChanged += (_, _) => Update(row.IsSelected);
```

## Constructors

| Name | Description |
| --- | --- |
| `ListItem()` | Initializes a new instance of the `ListItem` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ValueProperty` | `StyledProperty<string?>` | Identifies the `Value` property. |
| `ValueContentProperty` | `StyledProperty<object?>` | Identifies the `ValueContent` property. |
| `LeadingContentProperty` | `StyledProperty<object?>` | Identifies the `LeadingContent` property. |
| `SupportingTextProperty` | `StyledProperty<string?>` | Identifies the `SupportingText` property. |
| `TrailingContentProperty` | `StyledProperty<object?>` | Identifies the `TrailingContent` property. |
| `HasDividerProperty` | `StyledProperty<bool>` | Identifies the `HasDivider` property. |
| `IsDenseProperty` | `StyledProperty<bool>` | Identifies the `IsDense` property. |
| `DisableGuttersProperty` | `StyledProperty<bool>` | Identifies the `DisableGutters` property. |
| `DividerInsetProperty` | `StyledProperty<Thickness>` | Identifies the `DividerInset` property. |
| `LeadingContentTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `LeadingContentTemplate` property. |
| `TrailingContentTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `TrailingContentTemplate` property. |
| `ValueContentTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `ValueContentTemplate` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `DisableGutters` | `bool` | Gets or sets removes horizontal padding, normally inherited from List. |
| `DividerInset` | `Thickness` | Gets or sets insets the bottom rule, normally inherited from List. |
| `HasDivider` | `bool` | Gets or sets whether the row has a bottom rule. Usually managed by List. |
| `IsDense` | `bool` | Gets or sets compact spacing, normally inherited from List. |
| `LeadingContent` | `object?` | Gets or sets icon or other content before the main text. |
| `LeadingContentTemplate` | `IDataTemplate?` | Gets or sets template for leading content. |
| `SupportingText` | `string?` | Gets or sets optional line under the main content. |
| `TrailingContent` | `object?` | Gets or sets metadata or an action after the main text. |
| `TrailingContentTemplate` | `IDataTemplate?` | Gets or sets template for trailing content, such as a secondary action. |
| `Value` | `string?` | Gets or sets a short value at the trailing edge, such as the current setting. TrailingContent and ValueContent take its place when set. |
| `ValueContent` | `object?` | Gets or sets custom content in place of the text Value, such as a switch. |
| `ValueContentTemplate` | `IDataTemplate?` | Gets or sets template for ValueContent. |

## Methods

| Name | Description |
| --- | --- |
| `Deselect()` | Clears selection while preserving its binding. |
| `protected virtual OnSelectionChanged()` | Raises SelectionChanged. |
| `Select()` | Selects the item while preserving its binding. |
| `ToggleSelection()` | Toggles selection. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `SelectionChanged` | `EventArgs` | Occurs after the selection state changes. |

## Inherited members

From `ListBoxItem`: `IsSelected`, which binds two-way. From `ContentControl`: `Content` and `ContentTemplate`.

## See also

- [List and ListItem component](/components/list)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
