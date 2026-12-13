# Context Menu and Menu Flyout

## Overview

`ContextMenu` opens at the user's point of intent; `MenuFlyout` opens from an explicit button or
flyout host. Both use the same `MenuItem`, including icons, shortcuts, check/radio state, submenus
and destructive styling.

## Examples

```xml
<Border ContextMenuOpening="OnOpening">
  <Border.ContextMenu>
    <kit:ContextMenu>
      <kit:MenuItem Header="Copy" Icon="⧉" InputGesture="Ctrl+C"
                    Command="{Binding CopyCommand}" />
      <kit:MenuItem Header="-" />
      <kit:MenuItem Header="Delete" IsDestructive="True"
                    Command="{Binding DeleteCommand}" />
    </kit:ContextMenu>
  </Border.ContextMenu>
</Border>
```

<Example example="context-menu" poster="/snapshots/fig-context-menu-light.png" posterDark="/snapshots/fig-context-menu-dark.png" :height="480" caption="Right-click or press and hold the surface in the live example." />

A header of `-` is rendered as a separator. Nest `MenuItem` values for a submenu. All normal
Avalonia menu properties remain available: `Command`, `CommandParameter`, `Icon`, `InputGesture`,
`ToggleType`, `GroupName`, `IsChecked` and `StaysOpenOnClick`.

`ContextMenu`, `MenuFlyout`, their presenter, and `MenuItem` derive from Avalonia's corresponding
classes. That preserves keyboard navigation, placement, opening/closing events and data-driven
`ItemsSource` composition while leaving every template replaceable.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `ItemsSource` | `IEnumerable?` | `null` | Inherited from ItemsControl. |
| `ItemTemplate` | `IDataTemplate?` | `null` | Inherited from ItemsControl. |
| `MenuFlyout.ItemsSource` | `IEnumerable?` | `null` | Data items used to build the menu. |
| `MenuFlyout.ItemTemplate` | `IDataTemplate?` | `null` | Template used to present menu items. |
| `MenuItem.Command` | `ICommand?` | `null` | Action executed when the menu item is invoked. |
| `MenuItem.CommandParameter` | `object?` | `null` | Value passed to Command when the action runs. |
| `MenuItem.GestureText` | `string?` | `—` | InputGesture as the menu writes it, such as Ctrl+S. |
| `MenuItem.IsChecked` | `bool` | `false` | Current checked state of a selectable menu item. |
| `MenuItem.IsDestructive` | `bool` | `false` | Marks an entry that deletes or cannot be undone. |
| `MenuItem.ItemsSource` | `IEnumerable?` | `null` | Inherited from ItemsControl. |
| `MenuItem.ItemTemplate` | `IDataTemplate?` | `null` | Inherited from ItemsControl. |
| `MenuItem.SelectedIndex` | `int` | `—` | Inherited from SelectingItemsControl. |
| `MenuItem.SelectedItem` | `object?` | `—` | Inherited from SelectingItemsControl. |
| `SelectedIndex` | `int` | `—` | Inherited from SelectingItemsControl. |
| `SelectedItem` | `object?` | `—` | Inherited from SelectingItemsControl. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| — | — | No component-specific public methods. Standard Avalonia methods remain available. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `SelectionChanged` | `SelectionChangedEventArgs` | Inherited from SelectingItemsControl. |
| `MenuItem.Click` | `RoutedEventArgs` | Raised when the button is activated by pointer, keyboard, or its invocation method. |
| `MenuItem.SelectionChanged` | `SelectionChangedEventArgs` | Inherited from SelectingItemsControl. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|ContextMenuandMenuFlyout`. Entries written as `ContextMenuandMenuFlyout:state` are selector forms: append the pseudo-class to the type selector, such as `kit|ContextMenuandMenuFlyout:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `ContextMenu`, `MenuFlyoutPresenter`, `MenuItem` | Style these visual controls or replace their control themes. MenuFlyout uses MenuFlyoutPresenter to display its items. |
| `KitBorderThin` | Border Thin theme metric. |
| `KitBrushDangerText` | Danger Text brush from the active theme. |
| `KitBrushDisabledForeground` | Disabled Foreground brush from the active theme. |
| `KitBrushForeground` | Foreground brush from the active theme. |
| `KitBrushForegroundMuted` | Foreground Muted brush from the active theme. |
| `KitBrushForegroundSubtle` | Foreground Subtle brush from the active theme. |
| `KitBrushHover` | Hover brush from the active theme. |
| `KitBrushOutline` | Outline brush from the active theme. |
| `KitBrushPopupBackground` | Popup Background brush from the active theme. |
| `KitBrushPopupBorder` | Popup Border brush from the active theme. |
| `KitBrushPressed` | Pressed brush from the active theme. |
| `KitFontSizeMd` | Font Size Md theme metric. |
| `KitFontSizeSm` | Font Size Sm theme metric. |
| `KitRadiusMd` | Radius Md theme metric. |
| `KitRadiusSm` | Radius Sm theme metric. |
| `KitShadow3` | Shadow3 theme metric. |
| `MenuItem:destructive` | State selector maintained by the control; use it in styles to customize that state. |
