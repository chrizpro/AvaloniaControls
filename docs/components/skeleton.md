# Skeleton

## Presentation and behavior options

Related design reference: [MUI Skeleton API](https://mui.com/material-ui/api/skeleton/). These options use Avalonia properties and templates rather than React slots.

<Example example="skeleton-options" poster="/snapshots/fig-skeleton-options-light.png" posterDark="/snapshots/fig-skeleton-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<kit:Skeleton Width="64" Height="64" Variant="Circular" IsAnimated="False" />
```

`Variant` supports Rounded (the existing default), Rectangular (square corners), and Circular. Supply equal width and height for a circle. `IsAnimated=false` keeps the placeholder static, including when the shape changes; bind it to your application’s reduced-motion preference. Skeleton remains decorative and non-focusable.

<Api :rows="[
  { name: 'Variant', type: 'SkeletonVariant', default: 'SkeletonVariant.Rounded', summary: 'Placeholder shape: Rounded, Rectangular, or Circular.' },
]" />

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

## API

<Api :rows="[
  { name: 'IsAnimated', type: 'bool', default: 'true', summary: 'Runs the shimmer sweep when enabled.' },
  { name: 'Width / Height', type: 'double', summary: 'Inherited control dimensions defining the placeholder.' },
  { name: 'CornerRadius', type: 'CornerRadius', summary: 'Inherited shape; use half the size for circles.' },
]" />
