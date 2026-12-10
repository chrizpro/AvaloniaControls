# Action Sheet

## Overview

`ActionSheet` is a `Sheet` of actions that closes itself when one is chosen: the thumb-reachable
answer to a context menu.

## Examples

<Example
  example="action-sheet"
  poster="/snapshots/fig-action-sheet-light.png"
  posterDark="/snapshots/fig-action-sheet-dark.png"
  :height="600"
  caption="Press Show actions, then choose one."
  phoneOnly />

```xml
<kit:ActionSheet Title="Design review.pdf" IsOpen="{Binding IsActionsOpen}">
    <StackPanel>
        <kit:ActionSheetItem Icon="↗" Content="Share" Command="{Binding ShareCommand}" />
        <kit:ActionSheetItem Icon="✎" Content="Rename" Command="{Binding RenameCommand}" />
        <kit:ActionSheetItem Icon="✕" Content="Delete" IsDestructive="True"
                             Command="{Binding DeleteCommand}" />
    </StackPanel>
</kit:ActionSheet>
```

It is a sheet in every other respect, so the scrim, the drag to dismiss, Escape and the detents are
inherited rather than redone. See [Sheet](/components/sheet) for those.

`ActionSheetItem` derives from `Button`, so `Command`, `CommandParameter` and `Click` behave as
expected. The command runs first and the sheet closes after it. Set `StaysOpen` on an item that
toggles something the user may want to press twice.

`ActionInvoked` reports the exact `ActionSheetItem` after its native button action runs. Override
`OnActionInvoked` when a specialized action sheet needs shared behavior; opening, closing,
cancellation, and close reasons are inherited from `Sheet`.

## Usage notes

### Not in this version

Opening from a long press. The sheet is opened by setting `IsOpen`; wiring that to a press-and-hold on
a row is left to the screen.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `ActionSheet.FinalFocusControl` | `Control?` | `null` | Focus target after closing. |
| `ActionSheet.InitialFocusControl` | `Control?` | `null` | First focus target inside the open surface. |
| `ActionSheet.RestoreFocus` | `bool` | `true` | Restores focus after closing. |
| `ActionSheet.TrapFocus` | `bool` | `true` | Cycles keyboard focus within the open surface. |
| `ActionSheetItem.Command` | `ICommand?` | `null` | Inherited from Button. |
| `ActionSheetItem.CommandParameter` | `object?` | `null` | Inherited from Button. |
| `ActionSheetItem.Content` | `object?` | `null` | Inherited from ContentControl. |
| `ActionSheetItem.Icon` | `object?` | `null` | Content shown before the label. |
| `ActionSheetItem.IsDestructive` | `bool` | `false` | Marks an action that deletes or cannot be undone. |
| `ActionSheetItem.StaysOpen` | `bool` | `false` | Keeps the sheet open after this action runs. |
| `Content` | `object?` | `null` | Inherited from ContentControl. |
| `Detent` | [`SheetDetent`](/csharp/sheet-detent) | `Content` | Inherited from Sheet. |
| `IsDismissable` | `bool` | `true` | Whether the scrim, a downward drag and Escape all close the sheet. Turn it off for a sheet the person must answer rather than leave, and give them a button that closes it. |
| `IsOpen` | `bool` | `false` | Inherited from Sheet. |
| `ShowHandle` | `bool` | `true` | The grab handle at the top. It is the drag affordance, so hide it only with reason. |
| `Title` | `string?` | `null` | Inherited from Sheet. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Close(SheetCloseReason reason = Programmatic)` | `bool` | Closes the sheet, whatever IsDismissable says. |
| `Open()` | `bool` | Opens the sheet. Returns false when opening is canceled. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `ActionInvoked` | [`ActionSheetInvokedEventArgs`](/csharp/action-sheet-invoked-event-args) | Raised after an action item is invoked. |
| `Closed` | `EventArgs` | Raised once the sheet has finished closing. |
| `Opened` | `EventArgs` | Raised once the sheet is up. |
| `Opening` | `CancelEventArgs` | Raised before opening. Set Cancel to keep the sheet closed. |
| `Closing` | [`SheetClosingEventArgs`](/csharp/sheet-closing-event-args) | Raised before closing. Set Cancel to keep the sheet open. |
| `ClosedDetailed` | [`SheetClosedEventArgs`](/csharp/sheet-closed-event-args) | Raised after closing with the dismissal reason. |
| `ActionSheetItem.Click` | `RoutedEventArgs` | Inherited from Button. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|ActionSheet`. Entries written as `:state` or `ActionSheet:state` are selector forms: append the pseudo-class to the type selector, such as `kit|ActionSheet:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.

| Token or style target | Purpose |
| --- | --- |
| `ActionSheet`, `ActionSheetItem` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBorderThin` | Border Thin theme metric. |
| `KitBrushDanger` | Danger brush from the active theme. |
| `KitBrushDangerHover` | Danger Hover brush from the active theme. |
| `KitBrushDangerPressed` | Danger Pressed brush from the active theme. |
| `KitBrushDangerSubtle` | Danger Subtle brush from the active theme. |
| `KitBrushDangerText` | Danger Text brush from the active theme. |
| `KitBrushDisabledBackground` | Disabled Background brush from the active theme. |
| `KitBrushDisabledForeground` | Disabled Foreground brush from the active theme. |
| `KitBrushDisabledOutline` | Disabled Outline brush from the active theme. |
| `KitBrushFocusRing` | Focus Ring brush from the active theme. |
| `KitBrushForeground` | Foreground brush from the active theme. |
| `KitBrushForegroundOnAccent` | Foreground On Accent brush from the active theme. |
| `KitBrushHover` | Hover brush from the active theme. |
| `KitBrushOutlineStrong` | Outline Strong brush from the active theme. |
| `KitBrushPopupBackground` | Popup Background brush from the active theme. |
| `KitBrushPopupBorder` | Popup Border brush from the active theme. |
| `KitBrushPressed` | Pressed brush from the active theme. |
| `KitBrushPrimary` | Primary brush from the active theme. |
| `KitBrushPrimaryHover` | Primary Hover brush from the active theme. |
| `KitBrushPrimaryPressed` | Primary Pressed brush from the active theme. |
| `KitBrushPrimarySubtle` | Primary Subtle brush from the active theme. |
| `KitBrushPrimarySubtleHover` | Primary Subtle Hover brush from the active theme. |
| `KitBrushPrimarySubtlePressed` | Primary Subtle Pressed brush from the active theme. |
| `KitBrushPrimaryText` | Primary Text brush from the active theme. |
| `KitBrushScrim` | Scrim brush from the active theme. |
| `KitControlHeightLg` | Control Height Lg theme metric. |
| `KitControlHeightMd` | Control Height Md theme metric. |
| `KitControlHeightSm` | Control Height Sm theme metric. |
| `KitFontSizeLg` | Font Size Lg theme metric. |
| `KitFontSizeMd` | Font Size Md theme metric. |
| `KitFontSizeSm` | Font Size Sm theme metric. |
| `KitIconSizeLg` | Icon Size Lg theme metric. |
| `KitIconSizeMd` | Icon Size Md theme metric. |
| `KitIconSizeSm` | Icon Size Sm theme metric. |
| `KitPaddingComfortable` | Padding Comfortable theme metric. |
| `KitPaddingCompact` | Padding Compact theme metric. |
| `KitPaddingDefault` | Padding Default theme metric. |
| `KitRadiusLg` | Radius Lg theme metric. |
| `KitRadiusMd` | Radius Md theme metric. |
| `KitRadiusNone` | Radius None theme metric. |
| `KitRadiusPill` | Radius Pill theme metric. |
| `KitRadiusSm` | Radius Sm theme metric. |
| `KitShadow0` | Shadow0 theme metric. |
| `KitShadow1` | Shadow1 theme metric. |
| `KitShadow2` | Shadow2 theme metric. |
| `KitShadow3` | Shadow3 theme metric. |
| `KitShadow4` | Shadow4 theme metric. |
| `KitSheetTheme` | ControlTheme resource used by this component. |
| `KitTouchTargetMin` | Touch Target Min theme metric. |
| `ActionSheet:detent-content` | State selector maintained by the control; use it in styles to customize that state. |
| `ActionSheet:detent-half` | State selector maintained by the control; use it in styles to customize that state. |
| `ActionSheet:detent-large` | State selector maintained by the control; use it in styles to customize that state. |
| `ActionSheet:dragging` | State selector maintained by the control; use it in styles to customize that state. |
| `ActionSheet:has-title` | State selector maintained by the control; use it in styles to customize that state. |
| `ActionSheet:open` | State selector maintained by the control; use it in styles to customize that state. |
| `ActionSheetItem:destructive` | State selector maintained by the control; use it in styles to customize that state. |
| `ActionSheetItem:has-icon` | State selector maintained by the control; use it in styles to customize that state. |
