# Avatar Groups, Badges and Button Groups

## Overview

AvatarGroup displays overlapping avatars with a surplus count. BadgeDecorator anchors a badge to content. ButtonGroup joins buttons with shared presentation.

## Examples

<Example example="composition-examples" poster="/images/advanced-examples.svg" :height="760" caption="Run the example to try these features." />

## Usage notes

See the [Advanced controls guide](/guide/advanced-controls) for interaction contracts, application responsibilities and remaining gaps.

## API

### Properties

| Property|Type|Default|Description |
| --- | --- | --- | --- |
| ChildContent / BadgeContent | object? | null | BadgeDecorator content and badge. |
| IsBadgeVisible | bool | true | Show the decorator badge. |
| Items / ItemsSource | collection / IEnumerable | empty / null | AvatarGroup or ButtonGroup members. |
| ItemTemplate | IDataTemplate? | null | Build group members from data. |
| MaxVisible | int | 4 | AvatarGroup visible member count. |
| Orientation | Orientation | Horizontal | ButtonGroup direction. |
| Overlap | double | 10 | AvatarGroup overlap. |
| Size / Variant | ControlSize / ButtonVariant | Medium / Outlined | Shared button presentation. |
| TotalCount | int? | null | AvatarGroup total when only some members are loaded. |

### Methods

| Method|Returns|Description |
| --- | --- | --- |
| — | — | No additional members. |

### Events

| Event|Arguments|Description |
| --- | --- | --- |
| — | — | No additional members. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|AvatarGroupsBadgesandButtonGroups`. Entries written as `AvatarGroupsBadgesandButtonGroups:state` are selector forms: append the pseudo-class to the type selector, such as `kit|AvatarGroupsBadgesandButtonGroups:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| Kit surface, foreground, primary and outline resources | Shared colors used by the composed/native controls. |
