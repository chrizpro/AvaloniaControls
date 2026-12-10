# Skeleton

## Overview

A shimmering placeholder block, used to sketch the shape of content that has not loaded yet. Card composes several of these to mirror its own slot layout while IsLoading is set.

## Examples

### Presentation and behavior options


<Example example="skeleton-options" poster="/snapshots/fig-skeleton-options-light.png" posterDark="/snapshots/fig-skeleton-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<kit:Skeleton Width="64" Height="64" Variant="Circular" IsAnimated="False" />
```

`Variant` supports Rounded (the existing default), Rectangular (square corners), and Circular. Supply equal width and height for a circle. `IsAnimated=false` keeps the placeholder static, including when the shape changes; bind it to your application’s reduced-motion preference. Skeleton remains decorative and non-focusable.

A decorative placeholder that preserves layout while content is loading. Match each block to the
shape of the content it replaces; a skeleton should make the eventual page feel stable, not generic.

```xml
<StackPanel Orientation="Horizontal" Spacing="12">
  <kit:Skeleton Width="44" Height="44" CornerRadius="22" />
  <StackPanel Spacing="8">
    <kit:Skeleton Width="200" Height="14" />
    <kit:Skeleton Width="130" Height="12" />
  </StackPanel>
</StackPanel>
```

<Example example="skeleton" poster="/snapshots/fig-skeleton-light.png" posterDark="/snapshots/fig-skeleton-dark.png" :height="360" caption="Text lines and a person-shaped loading placeholder." />

Skeletons are not focusable and should not duplicate accessible names from hidden content. Replace
the whole placeholder group when data arrives. Set `IsAnimated="False"` for dense pages, static
figures, or when your application exposes a reduced-motion preference.

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CornerRadius` | `CornerRadius` | `—` | Inherited shape; use half the size for circles. |
| `IsAnimated` | `bool` | `true` | Runs the shimmer sweep when enabled. |
| `Variant` | [`SkeletonVariant`](/csharp/skeleton-variant) | `SkeletonVariant.Rounded` | Placeholder shape: Rounded, Rectangular, or Circular. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| — | — | No component-specific public methods. Standard Avalonia methods remain available. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| — | — | No component-specific public events. Standard Avalonia input and lifecycle events remain available. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Skeleton`. Entries written as `Skeleton:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Skeleton:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


Use the properties above for presentation options and [theme tokens](/guide/theming) for application-wide appearance.

| Token or style target | Purpose |
| --- | --- |
| `Skeleton` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `Skeleton:animated` | State selector maintained by the control; use it in styles to customize that state. |
| `Skeleton:circular` | State selector maintained by the control; use it in styles to customize that state. |
| `Skeleton:rectangular` | State selector maintained by the control; use it in styles to customize that state. |
