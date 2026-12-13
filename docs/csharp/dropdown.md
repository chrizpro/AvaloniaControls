# Dropdown Class



**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl) → [ComboBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ComboBox) → [Dropdown](/csharp/dropdown)

```csharp
public class Dropdown : ComboBox
```

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var country = new Dropdown
{
    Label = "Country",
    ItemsSource = new[] { "Canada", "France", "Japan" },
    IsClearable = true,
};

country.SelectionCommitted += (_, _) => System.Diagnostics.Debug.WriteLine(country.SelectedItem);
country.Open();
```

## Constructors

| Name | Description |
| --- | --- |
| `Dropdown()` | Initializes a new instance of the `Dropdown` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `VariantProperty` | `StyledProperty<FieldVariant>` | Identifies the `Variant` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. |
| `HelperTextProperty` | `StyledProperty<string?>` | Identifies the `HelperText` property. |
| `ErrorTextProperty` | `StyledProperty<string?>` | Identifies the `ErrorText` property. |
| `IconProperty` | `StyledProperty<object?>` | Identifies the `Icon` property. |
| `IconTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `IconTemplate` property. |
| `IsClearableProperty` | `StyledProperty<bool>` | Identifies the `IsClearable` property. |
| `PresentationProperty` | `StyledProperty<DropdownPresentation>` | Identifies the `Presentation` property. |
| `SheetTitleProperty` | `StyledProperty<string?>` | Identifies the `SheetTitle` property. |
| `IsLoadingProperty` | `StyledProperty<bool>` | Identifies the `IsLoading` property. |
| `CanSelectItemProperty` | `StyledProperty<Func<object, bool>?>` | Identifies the `CanSelectItem` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the IsReadOnly property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CanSelectItem` | `Func<object, bool>?` | Gets or sets an optional per-instance rule that decides whether an item can be committed. |
| `ErrorText` | `string?` | Gets or sets the validation message. |
| `HelperText` | `string?` | Gets or sets the guidance rendered below the field. |
| `Icon` | `object?` | Gets or sets the leading adornment inside the field. |
| `IconTemplate` | `IDataTemplate?` | Gets or sets the template used to render Icon. |
| `IsClearable` | `bool` | Gets or sets whether a clear button is shown while something is selected. The button resets the selection. |
| `IsLoading` | `bool` | Gets or sets whether the chevron is replaced by a progress ring and the field stops accepting input, for while the item source is being fetched. |
| `IsReadOnly` | `bool` | Prevents user edits while allowing application bindings to update the displayed value. |
| `Label` | `string?` | Gets or sets the caption rendered above the field. |
| `Presentation` | `DropdownPresentation` | Gets or sets how the list is presented. |
| `SheetTitle` | `string?` | Gets or sets the caption at the top of the sheet. |
| `Size` | `ControlSize` | Gets or sets the height, padding and type size. The default is `ControlSize.Medium`. |
| `UsesSheet` | `bool` | Gets whether this dropdown would open a sheet rather than a popup right now. |
| `Variant` | `FieldVariant` | Gets or sets the field treatment. |

## Methods

| Name | Description |
| --- | --- |
| `protected virtual CanCommitSelection(object)` | Decides whether an item can be committed. |
| `ClearSelection()` | Clears the current selection without replacing its bindings. |
| `Close()` | Closes the popup or compact sheet. |
| `protected virtual OnClosed()` | Raises Closed. |
| `protected virtual OnOpened()` | Raises Opened. |
| `protected virtual OnSelectionCommitted(DropdownSelectionEventArgs)` | Raises SelectionCommitted. |
| `Open()` | Opens the popup or compact sheet. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Closed` | `EventArgs` | Occurs when either popup or sheet presentation closes. |
| `Opened` | `EventArgs` | Occurs when either popup or sheet presentation opens. |
| `SelectionCommitted` | `DropdownSelectionEventArgs` | Occurs after an allowed selection is committed or cleared. |

## Inherited members

From [ComboBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ComboBox): see the documentation for the members it declares.

## See also

- [Dropdown component](/components/dropdown)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
