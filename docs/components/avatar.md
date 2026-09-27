# Avatar

A compact person or entity representation with image, initials fallback, shape and presence status.

```xml
<kit:Avatar Initials="CW" Status="Success" />
```

When `Source` is supplied it fills the avatar; `Initials` remains the lightweight fallback for unavailable images.

<Example example="avatar"
  poster="/snapshots/feedback-components-light.png"
  posterDark="/snapshots/feedback-components-dark.png"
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


