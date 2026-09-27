# Text fields

The Phase 1 field family shares labels, helper/error text, filled and outlined treatments, and the `ControlSize` ramp.

```xml
<kit:TextField Label="Name" Text="{Binding Name}" HelperText="Shown to your team" IsClearable="True" />
<kit:TextArea Label="Notes" Text="{Binding Notes}" />
<kit:PasswordField Label="Password" Text="{Binding Password}" />
<kit:SearchBar Text="{Binding Query}" />
```

<Example example="forms" poster="/snapshots/form-controls-light.png" posterDark="/snapshots/form-controls-dark.png" :height="720" caption="The same native editing, selection, IME and keyboard behavior is retained from Avalonia TextBox." />

## API

`TextField`, `TextArea`, `PasswordField`, and `SearchBar` all expose `Label`, `HelperText`, `ErrorText`, `Variant`, `Size`, and the inherited `Text`, `Watermark`, `IsReadOnly`, and `IsEnabled` properties. `TextArea` enables multiline input; `PasswordField` adds `IsPasswordRevealed`; `SearchBar` is clearable by default.


