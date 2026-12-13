# Sheet Class

A panel that rises from the bottom edge over a scrim, dismissed by dragging it down, tapping outside it, or pressing Escape.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Sheet](/csharp/sheet)
**Derived:** `ActionSheet`, `SelectionSheet`

```csharp
public class Sheet : ContentControl
```

## Remarks

Where to put one. A sheet fills its own parent, so it belongs as the last child of a Panel or Grid wrapping the page — not nested inside the content it covers. It does not move itself into the window's overlay layer: doing that would mean pulling the control out of the tree you declared it in, which severs the DataContext it inherits and the bindings that depend on it. &lt;Panel&gt; &lt;local:PageContent /&gt; &lt;kit:Sheet IsOpen="{Binding IsFilterOpen}" Title="Filters"&gt;...&lt;/kit:Sheet&gt; &lt;/Panel&gt; Dragging. Only the handle at the top drags the sheet; the content below it scrolls independently. That split is deliberate — deciding, mid-gesture, whether a downward drag over a scrollable list means "scroll the list" or "close the sheet" needs a gesture layer that can arbitrate between the two, and this control does not pretend to have one.

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var sheet = new Sheet
{
    Title = "Filters",
    Detent = SheetDetent.Half,
    Content = new TextBlock { Text = "Choose filters" },
};

sheet.Closed += (_, _) => System.Diagnostics.Debug.WriteLine("Sheet closed");
sheet.Open();
```

## Constructors

| Name | Description |
| --- | --- |
| `Sheet()` | Initializes a new instance of the `Sheet` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `IsOpenProperty` | `StyledProperty<bool>` | Identifies the `IsOpen` property. |
| `TitleProperty` | `StyledProperty<string?>` | Identifies the `Title` property. |
| `DetentProperty` | `StyledProperty<SheetDetent>` | Identifies the `Detent` property. |
| `ShowHandleProperty` | `StyledProperty<bool>` | Identifies the `ShowHandle` property. |
| `IsDismissableProperty` | `StyledProperty<bool>` | Identifies the `IsDismissable` property. |
| `TrapFocusProperty` | `StyledProperty<bool>` | Identifies the TrapFocus property. |
| `RestoreFocusProperty` | `StyledProperty<bool>` | Identifies the RestoreFocus property. |
| `InitialFocusControlProperty` | `StyledProperty<Control?>` | Identifies the InitialFocusControl property. |
| `FinalFocusControlProperty` | `StyledProperty<Control?>` | Identifies the FinalFocusControl property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Detent` | `SheetDetent` | Gets or sets how tall the sheet rests. |
| `FinalFocusControl` | `Control?` | Optional focus target when the surface closes. |
| `InitialFocusControl` | `Control?` | Optional first focus target inside the open surface. |
| `IsDismissable` | `bool` | Gets or sets whether the scrim, a downward drag and Escape all close the sheet. The default is `true`. |
| `IsOpen` | `bool` | Gets or sets whether the sheet is up. |
| `RestoreFocus` | `bool` | Returns focus to the trigger or FinalFocusControl when closed. |
| `ShowHandle` | `bool` | Gets or sets the grab handle at the top. The default is `true`. |
| `Title` | `string?` | Gets or sets the caption above the content. |
| `TrapFocus` | `bool` | Cycles Tab and Shift+Tab within the open surface. |

## Methods

| Name | Description |
| --- | --- |
| `Close(SheetCloseReason)` | Closes the sheet, whatever IsDismissable says. |
| `protected virtual OnClosed(SheetClosedEventArgs)` | Raises both close completion events. |
| `protected virtual OnClosing(SheetClosingEventArgs)` | Raises Closing. |
| `protected virtual OnOpened()` | Raises Opened. |
| `protected virtual OnOpening(CancelEventArgs)` | Raises Opening. |
| `Open()` | Opens the sheet. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Closed` | `EventArgs` | Occurs once the sheet has finished closing. |
| `ClosedDetailed` | `SheetClosedEventArgs` | Occurs after closing with the dismissal reason. |
| `Closing` | `SheetClosingEventArgs` | Occurs before closing. |
| `Opened` | `EventArgs` | Occurs once the sheet is up. |
| `Opening` | `CancelEventArgs` | Occurs before opening. |

## Inherited members

From [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl): see the documentation for the members it declares.

## See also

- [Sheet component](/components/sheet)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
