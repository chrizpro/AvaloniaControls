# Badge

## Overview

A compact count or status label used to annotate another element.

## Examples

### Presentation and behavior options


<Example example="badge-options" poster="/snapshots/fig-badge-options-light.png" posterDark="/snapshots/fig-badge-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<kit:Badge Count="{Binding UnreadCount}" IsInvisible="{Binding HideBadge}" />
```

`IsInvisible` hides the badge without losing its count; clearing it restores the normal zero-count rules. `CountFormatter` is a C# delegate called with the uncapped count; returning null falls back to normal `MaxCount` formatting. The formatter must be fast and side-effect free. Use inherited alignment and margin when overlaying a badge on another control.

A compact count or status adornment for a tab, a menu entry or an avatar.

```xml
<kit:Badge Count="{Binding UnreadCount}" />
<kit:Badge Content="New" Variant="Primary" />
<kit:Badge IsDot="True" Variant="Success" />
```

<Figure src="/snapshots/fig-badge-light.png" dark="/snapshots/fig-badge-dark.png" alt="Badges showing counts, color variants, dots, and badges beside labels" />

### Counts

`Count` is the property for a number. Past `MaxCount` it reads as `99+`, and at zero the badge hides
itself, because a badge reading 0 is noise. Set `ShowZero` when zero means something.

```xml
<kit:Badge Count="{Binding Notifications}" MaxCount="9" />
```

`Count` takes precedence over `Content`. Use `Content` for short words — `New`, `Beta` — and `IsDot`
for an indicator with no text at all.

### Variants

`Danger` is the default because an unread count is the common case. `Primary` marks something new,
`Neutral` a count that informs rather than demands, and `Success` and `Warning` a status.

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

### Appearance

<Figure src="/snapshots/fig-badge-appearance-light.png" dark="/snapshots/fig-badge-appearance-dark.png" alt="Badges and chips in the solid, subtle and outline appearances across the semantic colors" />

```xml
<kit:Badge Variant="Success" Appearance="Subtle" Content="Paid" />
<kit:Badge Variant="Danger" Appearance="Outline" Content="Overdue" />
```

`Appearance` is `Solid`, the default, `Subtle`, which tints the badge and colors the text, or `Outline`, which draws only a border and the text. A dot badge is always solid.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Appearance` | [`Appearance`](/csharp/appearance) | `Solid` | Solid fill, subtle tint or outline. |
| `Content` | `object?` | `null` | Inherited. Short text when Count is not set. |
| `Count` | `int?` | `null` | A number to show, capped at MaxCount and hidden at zero. |
| `CountFormatter` | `Func<int, string>?` | `null` | Optional formatter for counts, including values above MaxCount. |
| `IsDot` | `bool` | `false` | A small dot with no text. |
| `IsInvisible` | `bool` | `false` | Hides the badge without changing its count. |
| `MaxCount` | `int` | `99` | The largest count shown exactly; above it the badge reads 99+. |
| `ShowZero` | `bool` | `false` | Shows a count of zero rather than hiding. |
| `Variant` | [`BadgeVariant`](/csharp/badge-variant) | `Danger` | Danger, Primary, Neutral, Success or Warning. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `FormatCount(int count, int maxCount)` | `string` | The text a Count is shown as: the number, or the cap followed by a plus. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| — | — | No component-specific public events. Standard Avalonia input and lifecycle events remain available. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Badge`. Entries written as `Badge:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Badge:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `:subtle`, `:outline` | Pseudo-classes set from `Appearance`. |
| `Badge` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushDanger` | Danger brush from the active theme. |
| `KitBrushForeground` | Foreground brush from the active theme. |
| `KitBrushForegroundOnAccent` | Foreground On Accent brush from the active theme. |
| `KitBrushPrimary` | Primary brush from the active theme. |
| `KitBrushSuccess` | Success brush from the active theme. |
| `KitBrushSurfaceVariant` | Surface Variant brush from the active theme. |
| `KitBrushWarning` | Warning brush from the active theme. |
| `KitFontSizeXs` | Font Size Xs theme metric. |
| `Badge:danger` | State selector maintained by the control; use it in styles to customize that state. |
| `Badge:dot` | State selector maintained by the control; use it in styles to customize that state. |
| `Badge:hidden` | State selector maintained by the control; use it in styles to customize that state. |
| `Badge:neutral` | State selector maintained by the control; use it in styles to customize that state. |
| `Badge:primary` | State selector maintained by the control; use it in styles to customize that state. |
| `Badge:success` | State selector maintained by the control; use it in styles to customize that state. |
| `Badge:warning` | State selector maintained by the control; use it in styles to customize that state. |
