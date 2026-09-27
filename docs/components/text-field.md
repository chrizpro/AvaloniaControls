# Text field

A single-line field with label, helper/error text, filled and outlined treatments, and the `ControlSize` ramp.

```xml
<kit:TextField Label="Name" Text="{Binding Name}" HelperText="Shown to your team" IsClearable="True" />
```

<Example example="text-field" poster="/snapshots/text-field-light.png" posterDark="/snapshots/text-field-dark.png" :height="360" caption="The same native editing, selection, IME and keyboard behavior is retained from Avalonia TextBox." />

## API

`TextField` exposes `Label`, `HelperText`, `ErrorText`, `Variant`, `Size`, and inherited `Text`, `Watermark`, `IsReadOnly`, and `IsEnabled` properties. Use `IsClearable` when clearing is a useful recovery action.

