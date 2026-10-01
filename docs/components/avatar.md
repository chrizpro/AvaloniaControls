# Avatar

## Presentation and behavior options

Related design reference: [MUI Avatar API](https://mui.com/material-ui/api/avatar/). These options use Avalonia properties and templates rather than React slots.

<Example example="avatar-options" poster="/snapshots/fig-avatar-options-light.png" posterDark="/snapshots/fig-avatar-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<kit:Avatar Initials="AM" ImageStretch="Uniform" FallbackContent="●" />
```

`Source` takes precedence over `FallbackContent`, which takes precedence over `Initials`. Use `FallbackContentTemplate` for an avatar illustration or arbitrary view-model content. `ImageStretch` only affects the image; it does not change the avatar shape. Image loading remains application-owned: supply a decoded `IImage`, or switch to fallback content after a load failure.

<Api :rows="[
  { name: 'ImageStretch', type: 'Stretch', default: 'Stretch.UniformToFill', summary: 'Scaling applied to the avatar image.' },
  { name: 'FallbackContent', type: 'object?', default: 'null', summary: 'Content used instead of initials when there is no image.' },
  { name: 'FallbackContentTemplate', type: 'IDataTemplate?', default: 'null', summary: 'Template for fallback content.' },
]" />

A compact person or entity representation with image, initials fallback, shape and presence status.

```xml
<kit:Avatar Initials="CW" Status="Success" />
```

When `Source` is supplied it fills the avatar; `Initials` remains the lightweight fallback for unavailable images.

<Example example="avatar"
  poster="/snapshots/fig-avatar-light.png"
  posterDark="/snapshots/fig-avatar-dark.png"
  :height="500"
  caption="Change initials, shape, status and size in the live control." />

## API

<Api :rows="[
  { name: 'Source', type: 'IImage?', default: 'null', summary: 'Image shown when present.' },
  { name: 'Initials', type: 'string?', default: 'null', summary: 'Short textual fallback, normally one or two initials.' },
  { name: 'Size', type: 'ControlSize', default: 'Medium', summary: 'Small (30px), Medium (38px) or Large (46px).' },
  { name: 'Shape', type: 'AvatarShape', default: 'Circle', summary: 'Circle or rounded Square.' },
  { name: 'Status', type: 'AvatarStatus', default: 'None', summary: 'None, Success, Warning or Danger presence indicator.' },
]" />

## Styling

The fallback surface uses `KitBrushPrimarySubtle`; status dots use `KitBrushSuccess`, `KitBrushWarning` and `KitBrushDanger` and remain legible against `KitBrushSurface`.

